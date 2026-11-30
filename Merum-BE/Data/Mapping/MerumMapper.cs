using Merum_BE.Data.Models;
using Merum_BE.DTO;

namespace Merum_BE.Data.Mapping;

public static class MerumMapper
{
    public static BaseLocationDTO ToDto(LocationEntity source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new BaseLocationDTO
        {
            Id = source.Id,
            Title = source.Title,
            Name = source.Name,
            City = source.City,
            Area = source.Area,
            Altitude = source.Altitude,
            Year = source.Year,
            Orientation = source.Orientation,
            Grade = source.Grade,
            GrapeVarietyEntityIds = source.GrapeVarietyEntityIds,
            CultivationMode = source.CultivationMode,
            LineDistance = source.LineDistance,
            PlantationMethod = source.PlantationMethod,
            SoilType = source.SoilType,
            Latitude = source.Latitude,
            Longitude = source.Longitude
        };
    }

    public static List<BaseLocationDTO> ToLocationDtos(IEnumerable<LocationEntity> sources)
        => sources.Select(ToDto).ToList();

    public static GrapeVarietyDTO ToDto(GrapeVarietyEntity source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new GrapeVarietyDTO
        {
            Id = source.Id,
            Name = source.Name
        };
    }

    public static List<GrapeVarietyDTO> ToGrapeVarietyDtos(IEnumerable<GrapeVarietyEntity> sources)
        => sources.Select(ToDto).ToList();

    public static WineDTO ToDto(WineEntity source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new WineDTO
        {
            Id = source.Id,
            Name = source.Name,
            Year = source.Year,
            Description = source.Description,
            RelativeDens = source.RelativeDens,
            TotalAlc = source.TotalAlc,
            RealAlc = source.RealAlc,
            TotalExtract = source.TotalExtract,
            TotalAcid = source.TotalAcid,
            VolatileAcid = source.VolatileAcid,
            TotalSDiox = source.TotalSDiox,
            FreeSDiox = source.FreeSDiox,
            Ph = source.Ph,
            TotalSugar = source.TotalSugar,
            SugarFreeExtract = source.SugarFreeExtract,
            TitratableAcid = source.TitratableAcid,
            PicturePath = source.PicturePath,
            Quantity = source.Quantity,
            ArchivedFlag = source.ArchivedFlag,
            Location = source.LocationEntity == null ? null : ToDto(source.LocationEntity),
            GrapeVariety = source.GrapeVarietyEntity == null ? null : ToDto(source.GrapeVarietyEntity)
        };
    }

    public static List<WineDTO> ToWineDtos(IEnumerable<WineEntity> sources)
        => sources.Select(ToDto).ToList();

    public static WineEntity ToEntity(AddWineDTO source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new WineEntity
        {
            Name = source.Name,
            Year = source.Year,
            Description = source.Description,
            LocationEntityId = source.LocationEntityId,
            GrapeVarietyEntityId = source.GrapeVarietyEntityId,
            RelativeDens = source.RelativeDens,
            TotalAlc = source.TotalAlc,
            RealAlc = source.RealAlc,
            TotalExtract = source.TotalExtract,
            TotalAcid = source.TotalAcid,
            VolatileAcid = source.VolatileAcid,
            TotalSDiox = source.TotalSDiox,
            FreeSDiox = source.FreeSDiox,
            Ph = source.Ph,
            TotalSugar = source.TotalSugar,
            SugarFreeExtract = source.SugarFreeExtract,
            TitratableAcid = source.TitratableAcid,
            PicturePath = source.PicturePath,
            Quantity = source.Quantity,
            ArchivedFlag = source.ArchivedFlag,
            LocationEntity = null!,
            GrapeVarietyEntity = null!
        };
    }

    public static void ApplyUpdate(UpdateWineDTO source, WineEntity target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);

        target.Name = source.Name;
        target.Year = source.Year;
        target.Description = source.Description;
        target.LocationEntityId = source.LocationEntityId;
        target.GrapeVarietyEntityId = source.GrapeVarietyEntityId;
        target.RelativeDens = source.RelativeDens;
        target.TotalAlc = source.TotalAlc;
        target.RealAlc = source.RealAlc;
        target.TotalExtract = source.TotalExtract;
        target.TotalAcid = source.TotalAcid;
        target.VolatileAcid = source.VolatileAcid;
        target.TotalSDiox = source.TotalSDiox;
        target.FreeSDiox = source.FreeSDiox;
        target.Ph = source.Ph;
        target.TotalSugar = source.TotalSugar;
        target.SugarFreeExtract = source.SugarFreeExtract;
        target.TitratableAcid = source.TitratableAcid;
        target.PicturePath = source.PicturePath;
        target.Quantity = source.Quantity;
        target.ArchivedFlag = source.ArchivedFlag;
    }

    public static BaseEbikeTourDTO ToDto(EbikeTourEntity source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new BaseEbikeTourDTO
        {
            Name = source.Name,
            Description = source.Description,
            Stops = source.Stops,
            PicturePath = source.PicturePath,
            DistanceKm = source.DistanceKm,
            Duration = source.Duration,
            Difficulty = source.Difficulty,
            ElevationGain = source.ElevationGain,
            ElevationLoss = source.ElevationLoss
        };
    }

    public static List<BaseEbikeTourDTO> ToEbikeTourDtos(IEnumerable<EbikeTourEntity> sources)
        => sources.Select(ToDto).ToList();
}
