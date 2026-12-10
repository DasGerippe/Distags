using Distags.Contracts;
using Distags.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace Distags.Core.Projection;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class LevelProjector
{
    public static partial IQueryable<LevelDto> SelectDto(this IQueryable<Level> levels);

    public static partial IQueryable<OfficialLevelDto> SelectDto(this IQueryable<OfficialLevel> officialLevels);

    public static partial IQueryable<WorkshopLevelDto> SelectDto(this IQueryable<WorkshopLevel> workshopLevels);

    [MapperIgnoreTarget(nameof(LevelDto.Identifier))]
    [MapDerivedType<OfficialLevel, OfficialLevelDto>]
    [MapDerivedType<WorkshopLevel, WorkshopLevelDto>]
    private static partial LevelDto ProjectLevel(Level level);

    [MapperIgnoreTarget(nameof(LevelDto.Identifier))]
    private static partial OfficialLevelDto ProjectOfficialLevel(OfficialLevel level);

    [MapperIgnoreTarget(nameof(LevelDto.Identifier))]
    private static partial WorkshopLevelDto ProjectWorkshopLevel(WorkshopLevel level);

    private static string ProjectTag(Tag tag) => tag.Name;
}
