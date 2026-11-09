import {Room, RoomAllocation, RoomMember, Tour, TourStatus, Trip} from "../cldomain/tour.model";
import {DraftSlice, DraftSliceService, emptyDraft} from "./shared/draft-slice/draft-slice";
import {computed, inject} from "@angular/core";
import {
    patchState,
    signalStore,
    withComputed,
    withFeature,
    withHooks,
    withMethods,
    withProps,
    withState
} from "@ngrx/signals";
import {TourStore} from "./tour.store";
import {rxMethod} from "@ngrx/signals/rxjs-interop";
import {catchError, delay, distinctUntilChanged, EMPTY, expand, filter, last, of, pipe, switchMap, tap} from "rxjs";
import {CalculateNextPage, CalculateTotalPages} from "../../../utils/helpers/pages";
import {RosterStore} from "./members-roster.store";
import {GroupMember} from "../cldomain/group.model";
import {TripRepo, TripSortCategory} from "../cldomain/trip.repo";
import {EntityId} from "@ngrx/signals/entities";
import {isEqual} from "lodash";
import {AppMemberRole} from "../../../api/generated-client";
import {byProp} from "../../../utils/helpers/sort";
import {withSelection} from "./selection.feature-store";
import {SelectionService} from "./shared/selection/selection-service";
import {translate} from "@jsverse/transloco";
import {withMemberMoves} from "../cldomain/tour.service";
import {normStr} from "../../../utils/helpers/strings";
import moment from "moment";
import {withSaveSelected} from "./save-selected.feature-store";
import {DefaultPageSize, DefaultRoomsPageSize} from "../../../utils/constants/numbers";

type LoadStatus = 'loading' | 'idle' | 'error';
export type EditorRight = 'all' | 'rooms' | 'none';
interface TourEditorState {
    Name: string, Status: TourStatus, selectedTripId: string
    , RoomFilter: {RoomPageNumber: number, RoomFilterValue: string}
    , TripFilter: {TripSort: TripSortCategory, TripName: string}
    , TripsDraft: DraftSlice<Trip>
    , TripsBase: Record<string, Trip>
    , TripsBaseLoadStatus: LoadStatus
    , TripsBaseTotal: number

    , RoomsDraft: Record<string, DraftSlice<Room>>
    , RoomsBase: Record<string, Record<string, Room>>
    , RoomsBaseLoadStatus: Record<string, LoadStatus>
    , RoomsBaseTotal: Record<string, number>
    , OriginalState: EditorCheckState
    , selectedRoomIds: Set<string> //rooms
    , Processing: boolean
}
const initTourEditorState: TourEditorState = {
    Name: '', Status: TourStatus.Planning, TripsDraft: emptyDraft<Trip>(), RoomsDraft: {'': emptyDraft<Room>()}
    , TripsBaseLoadStatus: 'idle'
    , TripsBaseTotal: 0, TripsBase: {}
    , selectedTripId: ''
    , RoomsBase: {}, RoomsBaseTotal: {}, RoomsBaseLoadStatus: {}
    , RoomFilter: {RoomPageNumber: 1, RoomFilterValue: ''}
    , TripFilter: {TripSort: TripSortCategory.DateFromAsc, TripName: ''}
    , OriginalState : {name: '',  status: TourStatus.Planning }
    , selectedRoomIds : new Set<string>
    , Processing: false
}


export const TourEditorStore = signalStore(
    withState(initTourEditorState),
    withProps((store)=> ({
        sliceService: inject(DraftSliceService),
        selectionService: inject(SelectionService),
    })),
    withComputed((store
                  , tourStore = inject(TourStore)
                  , rosterStore = inject(RosterStore)
    )=> ({
        CurrentTourId: computed(()=> tourStore.selectedEntityId()),
        CurrentTour: computed(()=> tourStore.selectedEntity()),
        GroupRosters: computed<Record<string, GroupMember>>(()=>{
            const groupId = tourStore.GroupId();
            return (groupId ? rosterStore.Members()[groupId] : {}) ?? {};
        }),
        UserAccessRight : computed<EditorRight>(()=> {
            const user = rosterStore.UserMember();
            if (user.isOwner) return 'all';
            if (user.role === AppMemberRole.PRIMARY) return 'rooms';
            return 'none'
        }),
        GroupId: computed(()=> tourStore.GroupId()),
        MergedTrips: computed(()=> store.sliceService.merge(store.TripsDraft(), Object.values(store.TripsBase() ?? {}))

        )
        , //ko add qua 50trips

        MergedRooms: computed(()=> {
            const baseRooms = store.RoomsBase();
            const draftRooms = store.RoomsDraft();
            return store.sliceService.mergeGroup(draftRooms, baseRooms);
        }),
        IsModified: computed(()=> {
            const checkData : EditorCheckState = {
                name: store.Name(), status: store.Status()
            };
            const original: EditorCheckState = store.OriginalState();
            console.log(`check data ${JSON.stringify(original)}`)
            console.log(`original data ${JSON.stringify(checkData)}`)

            let editedRooms = Object.values( store.RoomsDraft()).filter(dr=> dr.deleted.length !== 0 || !isEqual(dr.added, {}) || !isEqual(dr.updated, {}));
            let editedTrips = store.TripsDraft();
            console.log(`rooms draft ${JSON.stringify(editedRooms)}`)
            console.log(`trips draft ${JSON.stringify(editedTrips)}`)
            return !isEqual(checkData, original)
                    || editedRooms.length !==0
                    || editedTrips.deleted.length !== 0
                    || !isEqual(editedTrips.updated, {})
                    || !isEqual(editedTrips.added, {})
                ;
        })
    })),
    withProps((store)=> ({
        retrieveMemberById: (memberId: string) => store.GroupRosters()[memberId],
        getTripById: (id: string) => store.MergedTrips().find(t=> t.id === id)
    })),
    withComputed(store=>({
        ScopeRoomsBase: computed(()=> {
            const tripId = store.selectedTripId();
            return Object.values(store.RoomsBase()[tripId] ?? {});
        }),
        ScopeRoomsDraft: computed<DraftSlice<Room>>(()=> {
            const tripId = store.selectedTripId();
            return  store.RoomsDraft()[tripId] ?? emptyDraft<Room>()
        }),
        ScopeMergedRoomsRecord: computed(()=>  store.MergedRooms()[store.selectedTripId()]),
        ScopeMergedRooms: computed(()=> {
            const raw = store.MergedRooms()[store.selectedTripId()];
            const array = Object.values(raw ?? {})
            return array;
        }),
    })),

    withComputed((store)=> ({
        SelectedTrip: computed(()=> {
            const index = store.MergedTrips().findIndex(t => t.id === store.selectedTripId());
            if (index === -1) return  null;

            return {...store.MergedTrips()[index], index};
        }),
        FilteredTrips: computed(()=> {
            const sortBy = store.TripFilter().TripSort;
            const filterName = store.TripFilter().TripName;
            const rooms = store.MergedRooms();

            let trips : Trip[] = store.MergedTrips().map(t=> {
                const roomsLoaded = store.RoomsBaseLoadStatus()[t.id] === 'idle'
                const tripAdded =  !!store.TripsDraft().added[t.id];
                const useCurrentRoomsCount = roomsLoaded || tripAdded;
                const tripRooms = Object.values(rooms[t.id] ?? {});
                const roomCount = useCurrentRoomsCount ?  tripRooms.length : t.allocs.roomCount;
                const memberCount = useCurrentRoomsCount ?  tripRooms.reduce((acc, curr)=> acc += curr.memberIds.length, 0)
                    : t.allocs.memberCount;
                return {...t, allocs: {tripId: t.id, roomCount, memberCount }}
            });
            if (filterName) trips = trips.filter(t=> t.location.toLowerCase().includes(filterName.toLowerCase()));

            switch (sortBy) {
                case TripSortCategory.DateFromDesc:
                    trips.sort(byProp('dateFrom', -1))
                    break;
                case TripSortCategory.DateToAsc:
                    trips.sort(byProp('dateTo'))
                    break;
                case TripSortCategory.DateToDesc:
                    trips.sort(byProp('dateTo', -1))
                    break;
                case TripSortCategory.NotAllocatedAsc:

                    trips.sort((a, b) => b.allocs.memberCount - a.allocs.memberCount)
                    break;
                case TripSortCategory.NotAllocatedDesc:
                    trips.sort((a, b) => a.allocs.memberCount - b.allocs.memberCount)
                    break;
                default:
                    trips.sort(byProp('dateFrom'))
                    break;
            }

            return trips;
        }),
        ScopeFilteredRooms: computed(()=> {
            const roomsFilter = store.RoomFilter();
            const value = roomsFilter.RoomFilterValue;
            if (!value) return store.ScopeMergedRooms();


            return store.ScopeMergedRooms().filter(r=>
               r.name.toLowerCase().includes(roomsFilter.RoomFilterValue)
                || [...r.memberIds].some(id => store.retrieveMemberById(id).name.includes(roomsFilter.RoomFilterValue))
            )
        }),
        ScopeUnassignedMembers: computed<RoomMember[]>(()=> {
            const groups = store.ScopeMergedRooms();
            const rosters = store.GroupRosters();
            const unassignedIds = new Set(Object.keys(rosters));
            if (groups.length > 0) {
                for (const group of groups) {
                    for (const id of group.memberIds) {
                        unassignedIds.delete(id);
                        if (unassignedIds.size === 0) return []
                    }
                }
            }
            return Array.from(unassignedIds, id => ({...rosters[id], roomName: ''}));
        }),
        ScopeAssignedMembers: computed<RoomMember[]>(()=> {
            const groups = store.ScopeMergedRooms();
            const rosters = store.GroupRosters();
            return groups.flatMap(r=> [...r.memberIds].map(id=> ({
                ...rosters[id], roomName: r.name
            })))
        }),

        TotalTrips: computed(()=> store.MergedTrips().length),

        //merge server page with draft slice, scoped by selected tripId

    })),

    withComputed(store => ({
        TourSummary: computed<TourSummary>(()=> {
            const trips = store.MergedTrips();
            let firstTripDateFrom: Date | undefined = undefined;
            let lastTripDateTo: Date | undefined = undefined;
            if (trips.length !== 0) {
                firstTripDateFrom = trips[0].dateFrom;
                firstTripDateFrom = trips.reduce((acc, curr) => curr.dateFrom.getTime() < acc.getTime() ? curr.dateFrom : acc, firstTripDateFrom)
                lastTripDateTo = trips[0].dateTo;
                lastTripDateTo = trips.reduce((acc, curr) => curr.dateFrom.getTime() < acc.getTime() ? curr.dateFrom : acc, lastTripDateTo)
            }
            const tripRooms = store.MergedRooms();
            return {
                dateFrom: firstTripDateFrom,
                dateTo: lastTripDateTo,
                tripsCount: trips.length,
                roomsCount: Object.values(tripRooms).reduce((acc,curr)=> acc+= Object.keys(curr).length, 0),
                unassignedCount: store.ScopeUnassignedMembers().length
            }
        }),
        TripSummary: computed(()=>{
            const roomCount = store.ScopeMergedRooms().length;
            const assignedCount = store.ScopeMergedRooms().reduce((acc, curr)=> acc+= curr.memberIds.length, 0)
            const unassignedCount = store.ScopeUnassignedMembers().length;
            const added = Object.keys(store.ScopeRoomsDraft().added ).length;
            const updated = Object.keys(store.ScopeRoomsDraft().updated ).length;
            const deleted = store.ScopeRoomsDraft().deleted.length;
            return {
                roomCount, assignedCount, unassignedCount, added, updated, deleted
            }
        }),
        ScopePagedRooms: computed(()=> {
            const roomPageNumber = store.RoomFilter().RoomPageNumber;
            return store.sliceService
                .page( store.ScopeFilteredRooms(), roomPageNumber, DefaultPageSize);
        })
    })),
    withFeature(store =>
        {
            const ScopePagedRoomIds = computed(()=> new Set(store.ScopePagedRooms().map(r=> r.id)));
            const ScopeMergedRoomIds = computed(()=> new Set(Object.keys(store.ScopeMergedRoomsRecord())));
            return  withSelection(ScopeMergedRoomIds, ScopePagedRoomIds, store.selectedRoomIds, (selectedIds)=>patchState(store, {selectedRoomIds: selectedIds}) )
        }
    ),

    withMethods((store,  tripRepo = inject(TripRepo))=> ({
        loadAllTrips: rxMethod<EntityId| null>(pipe(
            distinctUntilChanged(isEqual),
            filter(tourId => tourId !== null && tourId !== '' && store.TripsBaseLoadStatus() !== 'loading'),
            tap(_=> patchState(store, {TripsBaseLoadStatus: 'loading'})),
            switchMap((tourId: string) =>{
                const groupId =  store.GroupId();
                return tripRepo.loadTrips(tourId, groupId,DefaultPageSize
                    , 1, []).pipe(
                    expand(page => {
                        let totalPages =  CalculateTotalPages(page.pageSize, page.total);
                        let nextPage = CalculateNextPage(page.pageNumber, totalPages);
                        return page.pageNumber < totalPages ? tripRepo.loadTrips(tourId, groupId, DefaultPageSize,nextPage, []) : EMPTY
                    }),
                    tap(page => {
                        const trips = page.payload.map<Trip>(t=> tripRepo.TripEntityConvert(t))
                        const roomsDraft : Record<string, DraftSlice<Room>> = Object.fromEntries(trips.map(t => [t.id, emptyDraft<Room>()]))
                        patchState(store, {
                            TripsBaseTotal: page.total
                            , TripsBase:  Object.fromEntries(trips.map(t=> [t.id, t]))
                            , RoomsDraft: { ...roomsDraft, ...store.RoomsDraft() }
                        });

                    }),
                    last(null, null),
                    tap(()=> {
                        patchState(store, {TripsBaseLoadStatus: 'idle'})
                    }),
                    catchError(err=> {
                        console.log(err);
                        patchState(store, {TripsBaseLoadStatus: 'error'});
                        return EMPTY;
                    })

                )

            })
        )),
        loadAllRooms: rxMethod<string>(pipe(
            filter((tripId: string) =>
                     tripId !== '' && store.RoomsBaseLoadStatus()[tripId] !== 'loading'
            ),
            distinctUntilChanged(isEqual),
            tap(tripId => patchState(store, {RoomsBaseLoadStatus: {...store.RoomsBaseLoadStatus(), [tripId]: 'loading' }})),
            switchMap((tripId: string) =>{
                const groupId =  store.GroupId();
                return tripRepo.loadRooms (tripId, groupId,DefaultRoomsPageSize, 1, []).pipe(
                    expand(page => {
                        let totalPages =  CalculateTotalPages(page.pageSize, page.total);
                        let nextPage = CalculateNextPage(page.pageNumber, totalPages);
                        return page.pageNumber < totalPages ? tripRepo.loadRooms(tripId, groupId, DefaultRoomsPageSize,nextPage, []) : EMPTY
                    }),
                    tap(page => {
                        const rooms = page.payload.map<Room>(t=> ({id: t.id, name: t.name, memberIds: t.memberIds}));
                        const roomsRecord = Object.fromEntries(rooms.map(r=> [r.id, r]))
                        const currentRooms = page.pageNumber === 1 ? {} : store.RoomsBase()[tripId];
                        patchState(store, {
                            RoomsBaseTotal: {...store.RoomsBaseTotal(), [tripId]: page.total}
                            , RoomsBase: {...store.RoomsBase(), [tripId]: {...currentRooms, ...roomsRecord }}
                        });
                    }),
                    last(null, null),
                    tap(()=> {
                        patchState(store, {RoomsBaseLoadStatus: {...store.RoomsBaseLoadStatus(), [tripId]: 'idle' }})
                    }),
                    catchError(err=> {
                        patchState(store, {RoomsBaseLoadStatus: {...store.RoomsBaseLoadStatus(), [tripId]: 'error' }})
                        return EMPTY;
                    })

                )

            })
        )),

        inferTour: rxMethod<Tour | null>(pipe(
            filter(tour=> tour !== null),
            distinctUntilChanged(isEqual),
            tap((tour: Tour)=> {
                patchState(store, {Name: tour.name, Status: tour.status})
                const checkData : EditorCheckState = {
                    name: tour.name, status: tour.status

                }
                patchState(store, {OriginalState: checkData})
            }),

        )),

    })),
    withMethods((store) => ({
        addTrip: (trip: Trip) => {
            const tripId = crypto.randomUUID();
            patchState(store, (state)=> ({TripsDraft: store.sliceService.addTo(state.TripsDraft, {...trip, id: tripId})}))
        },
        newTrip: ()=>{
            const lastTrip = store.MergedTrips().sort(byProp('dateTo', -1))[0];
            const id = crypto.randomUUID();
            const newTrip: Trip = {id , location: ''
                , dateFrom: lastTrip.dateTo
                , dateTo: moment(lastTrip.dateTo).add(1, 'day').toDate()
                , allocs: {tripId: id, roomCount: 0, memberCount: 0}

            }
            patchState(store, (state)=> ({
                TripsDraft: store.sliceService.addTo(state.TripsDraft, newTrip), selectedTripId: newTrip.id
                , RoomsDraft: {...store.RoomsDraft(), [id]: emptyDraft<Room>()}
            }))
            return newTrip;

        },
        duplicateTrip: ()=> {
          const selectedTripId = store.selectedTripId();
          const selectedTrip = store.getTripById(selectedTripId);
          if (!selectedTrip) return;
          const newTripId =  crypto.randomUUID();
          const newTrip = {...selectedTrip, id: newTripId, location: selectedTrip.location + ' (copy)'}
          patchState(store, (state)=> ({
              TripsDraft: store.sliceService.addTo(state.TripsDraft, newTrip),
              RoomsDraft: {...store.RoomsDraft(), [newTripId]: emptyDraft<Room>() },
              selectedTripId: newTripId
          }))
        },
        updateTrip: (trip: Partial<Trip> & { id: string }) => {
            patchState(store, state => ({ TripsDraft: store.sliceService.updateIn(state.TripsDraft, trip) }))
        },
        deleteTrip: (id: string) => {
            const roomsDraft =  {...store.RoomsDraft()};
            delete roomsDraft[id];
            const  {[id]: _1, ...roomsBase} = store.RoomsBase()
            const  {[id]: _2, ...roomsBaseTotal} = store.RoomsBaseTotal()
            const {[id]: _3, ...roomsLoadStatus} = store.RoomsBaseLoadStatus()
            const {[id]: _4, ...tripsBase} = store.TripsBase();
            patchState(store, state => ({
                TripsDraft: store.sliceService.removeFrom(state.TripsDraft, id), TripsBase: tripsBase, TripsBaseTotal: store.TripsBaseTotal()-1, TripsBaseLoadStatus: undefined,
                RoomsDraft: roomsDraft, RoomFilter: initTourEditorState.RoomFilter, RoomsBase: roomsBase, RoomsBaseTotal: roomsBaseTotal, RoomsBaseLoadStatus: roomsLoadStatus,
                selectedTripId: '', Processing: true
            }))
            return of(true).pipe(
                delay(1000),
                tap(()=> {
                    patchState(store, {Processing: false})
                })
            );

        },
        selectTrip: (tripId: string) => {
            patchState(store, {selectedTripId: tripId})
        },
        addRoom: (name: string) => {
            if (name === '') {
                name = `${translate('tour.detail.rooms.add.prefix')} ${store.ScopeMergedRooms().length + 1}`
            }
            const room : Room = {id: crypto.randomUUID(), name: name, memberIds: new Array<string>}
            const tripId = store.selectedTripId();
            patchState(store, {
                RoomsDraft: {...store.RoomsDraft(), [tripId]: store.sliceService.addTo(store.ScopeRoomsDraft(), room) }
            })
        },
        removeRoom: (id: string) => {
            const tripId = store.selectedTripId();
            patchState(store, {
                RoomsDraft: {...store.RoomsDraft(), [tripId]: store.sliceService.removeFrom(store.ScopeRoomsDraft(), id) }
            })
        },
        removeSelectedRooms: ()=> {
            const tripId = store.selectedTripId();
            const selectedRooms = store.effectiveSelected();
            const newDraft = store.sliceService.removeManyFrom(store.ScopeRoomsDraft(), selectedRooms);
            patchState(store, {
                RoomsDraft: {...store.RoomsDraft(), [tripId]: newDraft }
            })
        },
        updateRoom: (id: string, updatedName: string) => {
            const tripId = store.selectedTripId();
            patchState(store, {
                RoomsDraft: {...store.RoomsDraft(), [tripId]: store.sliceService.updateIn(store.ScopeRoomsDraft(), {id: id, name: updatedName}) }
            })
        },
        removeRoomMember: (roomId: string, ids: string[]) => {
            const tripId = store.selectedTripId();

            const memberIds = store.ScopeMergedRoomsRecord()[roomId].memberIds.filter(m=> !ids.includes(m));
            patchState(store, {
                RoomsDraft: {...store.RoomsDraft(), [tripId]:  store.sliceService.updateIn(store.ScopeRoomsDraft(), {id: roomId, memberIds: memberIds}) }
            })
        },
        addRoomMembers: (roomId: string, ids: Array<string>) => {
            const tripId = store.selectedTripId();
            const room : Room = {...store.ScopeMergedRoomsRecord()[roomId]};
            const membersSet= new Set(room.memberIds).union(new Set(ids));
            room.memberIds = [...membersSet];
            const patches = withMemberMoves(store.ScopeMergedRooms(), [room]);
            patchState(store, {
                RoomsDraft: {...store.RoomsDraft(), [tripId]: store.sliceService.upsertManyIn(store.ScopeRoomsDraft(), patches, store.ScopeRoomsBase())}
            })
        },
        assignRoomMember: (roomId: string, id: string) => {
            const tripId = store.selectedTripId();
            const room : Room = {...store.ScopeMergedRoomsRecord()[roomId]};
            room.memberIds = room.memberIds.filter(m => m!=id);
            const patches = withMemberMoves(store.ScopeMergedRooms(), [room]);
            patchState(store, {
                RoomsDraft: {...store.RoomsDraft(), [tripId]: store.sliceService.upsertManyIn(store.ScopeRoomsDraft(), patches, store.ScopeRoomsBase())}
            })
        },

        upsertRooms: (rooms: Room[]) => {
            const tripId = store.selectedTripId();
            const patches = withMemberMoves(store.ScopeMergedRooms(), rooms);
            patchState(store, {
                RoomsDraft: {...store.RoomsDraft(), [tripId]: store.sliceService.upsertManyIn(store.ScopeRoomsDraft(), patches, store.ScopeRoomsBase())}
            })

        },
        toRoomPage: (pageNumber: number)=> {
            patchState(store, {RoomFilter: {...store.RoomFilter(), RoomPageNumber: pageNumber}})
        },

        setRoomNameFilter: (name: string) => {
            patchState(store, { RoomFilter: {...store.RoomFilter(), RoomFilterValue: name, RoomPageNumber: 1} })
        },

        setTourName: (name: string) => {
            patchState(store, {Name: name})
        },
        setTourStatus: (status: TourStatus) => {
            patchState(store, {Status: status})
        },

        setTripFilter: (sort?: TripSortCategory, name?: string) => {
            const filter = {...store.TripFilter()};
            filter.TripSort = sort ?? filter.TripSort;
            filter.TripName = name ?? filter.TripName;
            patchState(store, {TripFilter: filter});
            if (store.FilteredTrips().length === 0) patchState(store, {selectedTripId: undefined})
        }


    })),
    withHooks({
       onInit: (store) => {
           store.loadAllTrips(store.CurrentTourId);
           store.loadAllRooms(store.selectedTripId);
           store.inferTour(store.CurrentTour);
           const tourId =store.CurrentTourId();
           if (tourId) {
               console.log('loading from localStorage')
               const tripJson = localStorage.getItem(`tripsDraftOf${tourId}`);
               const roomJson = localStorage.getItem(`roomsDraftOf${tourId}`);
               console.log(`saved rooms draft json ${roomJson}`)
               if (tripJson) {
                   try {
                       const tripsDraft = JSON.parse(tripJson) as DraftSlice<Trip>;
                       patchState(store, {TripsDraft: tripsDraft})
                   } catch (e) {
                       console.log(e)
                   }
               }
               if (roomJson) {
                   try {
                       const roomsDraft =  JSON.parse(roomJson) as Record<string, DraftSlice<Room>>;
                       patchState(store, {RoomsDraft: roomsDraft})
                   } catch (e) {
                       console.log(e)
                   }
               }
           }



       },
        onDestroy: (store) => {
            const tourId = store.CurrentTourId();
            if (!tourId) return;
            if (store.IsModified()) {
                const tripsDraft = store.TripsDraft();
                const tripJson = JSON.stringify(tripsDraft);
                const roomsDraft = store.RoomsDraft();
                const roomJson = JSON.stringify(roomsDraft);
                console.log('before save room draft', roomJson)
                localStorage.setItem(`tripsDraftOf${tourId}`, tripJson);
                localStorage.setItem(`roomsDraftOf${tourId}`, roomJson);
                return;;
            }
            localStorage.removeItem(`tripsDraftOf${tourId}`);
            localStorage.removeItem(`roomsDraftOf${tourId}`);




        }
    })
);


export type TourSummary = {
    dateFrom?: Date, dateTo?: Date, tripsCount: number, roomsCount: number, unassignedCount: number
}
type EditorCheckState = {
    name: string
    status: TourStatus

}
