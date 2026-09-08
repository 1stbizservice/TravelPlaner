export interface PageDto<EntityDto> {
    pageNumber: number,
    pageSize: number,
    total: number,
    payload: EntityDto[]
}
export type EntityConvert<TEntity, EntityDto> = (payloadElement: EntityDto) => TEntity
