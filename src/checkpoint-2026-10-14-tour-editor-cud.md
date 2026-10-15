# CHECKPOINT — Tour editor CUD (paused 2026-10-14)

Status: PAUSED to set up agile work management. Resume from "Suggested order" below.

## Decisions so far
- 1 member = 1 room per trip → unique (TripId, GroupMemberId), DEFERRABLE INITIALLY DEFERRED.
- Primary quota = min(10, ceil(members/20)); enforce on promotion with group row `FOR UPDATE`. Open: grandfather on shrink? who can promote (owner?).
- Concurrency: optimistic per-entity (`xmin`) + tour row `FOR UPDATE` + `changesetId` idempotency table; 409 + client rebase. Live presence/push later (Phase 7 SignalR), never replaces conflict detection. Silent FIFO rejected (= last-write-wins).
- Editor save = one atomic `PATCH api/Tour/{GroupId}/{TourId}` changeset mirroring client DraftSlice; accept client `crypto.randomUUID()` ids. Chunk only along trip boundaries if over op cap.
- Role levels mirror client `UserAccessRight`: Owner (tour+trips), Primary (rooms), Member (read). `[RequireAccess]` attribute, default = Primary (fail loud). OPEN: confirm primary = rooms only.
- No per-trip/per-room PUT yet (second-real-use rule).

## Bugs found in scan — backend
1. CRITICAL `SqlViewGroupQueryProvider.GetCmd`: UserId filter commented out → any user passes any group; scope gets random MemberId. Fix: `GetMembership(groupId, userId)` single row + IsOwner.
2. CRITICAL `GroupScopeInterceptor`: no `SavingChangesAsync` override → async saves skip GroupId stamping/guard. Remove `SavedChangesAsync`.
3. CRITICAL `MemberRoom`: AlternateKey (GroupId, GroupMemberId) = 1 room per group; shadow nullable TripId never set. Rework: TripId column, FK (GroupId,TripId,RoomId)→Room(GroupId,TripId,Id).
4. CRITICAL `GetRoomQueryHandler`: missing TripId filter.
5. CRITICAL `AppMemberRole` PRIMARY=0 → default is PRIMARY. Use PRIMARY=1, PARTICIPANT=2 + data migration.
6. Exception handlers: General registered before NotFound → NotFound returns 500; NotFound mapped 403 → 404.
7. `GroupAuthorBehavior` non-member → InvalidOperationException (500) → NotFoundException.
8. Behavior order: validation runs before group admission → register GroupAuthor first.
9. `GroupService.RemoveMemberFromGroup` deletes by memberId only (IDOR).
10. Commented `[HttpPut("/{TourId:guid}")]` leading slash drops {GroupId}.
Minor: GetTours CreatedTo `>=`; GetTrip "dateTo" sorts DateFrom; GetGroupWithId ignores GroupId; add unique Members(GroupId, UserId); TourAccess_.cs unused; Room Capacity CHECK 1..10.

## Bugs found — client (tour.editor.store / draft-slice)
- Sets (`deleted`, `memberIds`) serialize to `{}` → IsModified digest blind, localStorage restore breaks.
- `mergeGroup` uses for…in on Set → deleted rooms never removed.
- `removeManyFrom` `new Set(...source.deleted)` → set of chars.
- `loadAllTrips`/`loadAllRooms` expand: pageSize/pageNumber swapped.
- localStorage keys global, not per tour; localStorage in onInit breaks SSR.
- `inferScopeTrip` writes derived `allocs` into TripsDraft.updated → false trip edits.

## Suggested order (resume here)
1. Backend bugs 1,2,5,6,7,8 (no schema).
2. MemberRoom migration (3) + GetRoom filter (4).
3. Role levels in behavior/provider.
4. SaveTourCommand changeset + handler + PATCH endpoint.
5. Client fixes + DraftSlice→DTO mapper + save.
