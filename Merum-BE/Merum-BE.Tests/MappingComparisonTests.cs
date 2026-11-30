using System.Diagnostics;
using AutoMapper;
using Merum_BE.Data;
using Merum_BE.Data.Models;
using Merum_BE.DTO;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit.Abstractions;

namespace Merum_BE.Tests;

public sealed class MappingComparisonTests
{
    private readonly ITestOutputHelper _output;

    public MappingComparisonTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void Baseline_Functionality_MapsWineAndNestedDtos()
    {
        var mapper = CreateMapper();
        var wine = CreateWine(42);

        var result = mapper.Map<WineDTO>(wine);

        Assert.Equal(wine.Id, result.Id);
        Assert.Equal(wine.Name, result.Name);
        Assert.Equal(wine.Year, result.Year);
        Assert.Equal(wine.PicturePath, result.PicturePath);
        Assert.Equal(wine.Quantity, result.Quantity);
        Assert.Equal(wine.ArchivedFlag, result.ArchivedFlag);
        Assert.Equal(wine.LocationEntity.Id, result.Location?.Id);
        Assert.Equal(wine.LocationEntity.Title, result.Location?.Title);
        Assert.Equal(wine.LocationEntity.City, result.Location?.City);
        Assert.Equal(wine.GrapeVarietyEntity.Id, result.GrapeVariety?.Id);
        Assert.Equal(wine.GrapeVarietyEntity.Name, result.GrapeVariety?.Name);
    }

    [Fact]
    public void Baseline_Functionality_MapsLocationAndGrapeVarietyCollections()
    {
        var mapper = CreateMapper();
        var locations = Enumerable.Range(1, 10).Select(i => new LocationEntity
        {
            Id = i,
            Title = $"Location {i}",
            Name = $"Name {i}",
            City = $"City {i}",
            Area = i,
            Latitude = i.ToString()
        }).ToList();
        var grapeVarieties = Enumerable.Range(1, 10).Select(i => new GrapeVarietyEntity
        {
            Id = i,
            Name = $"Grape {i}"
        }).ToList();

        var locationResults = mapper.Map<List<BaseLocationDTO>>(locations);
        var grapeResults = mapper.Map<List<GrapeVarietyDTO>>(grapeVarieties);

        Assert.Equal(10, locationResults.Count);
        Assert.Equal(10, grapeResults.Count);
        Assert.Equal(locations[9].Title, locationResults[9].Title);
        Assert.Equal(grapeVarieties[9].Name, grapeResults[9].Name);
    }

    [Fact]
    public void Baseline_Functionality_AutoMapperAppliesUpdateDtoInPlace()
    {
        var mapper = CreateMapper();
        var wine = CreateWine(7);
        var update = new UpdateWineDTO
        {
            Id = wine.Id,
            Name = "Updated name",
            Year = 2030,
            Description = "Updated description",
            LocationEntityId = 99,
            GrapeVarietyEntityId = 98,
            PicturePath = "/pics/updated.jpg",
            Quantity = 12,
            ArchivedFlag = true
        };

        mapper.Map(update, wine);

        Assert.Equal(update.Name, wine.Name);
        Assert.Equal(update.Year, wine.Year);
        Assert.Equal(update.Description, wine.Description);
        Assert.Equal(update.LocationEntityId, wine.LocationEntityId);
        Assert.Equal(update.GrapeVarietyEntityId, wine.GrapeVarietyEntityId);
        Assert.Equal(update.PicturePath, wine.PicturePath);
        Assert.Equal(update.Quantity, wine.Quantity);
        Assert.Equal(update.ArchivedFlag, wine.ArchivedFlag);
    }

    [Fact]
    public void Baseline_Performance_MapperOperations()
    {
        const int itemCount = 10_000;
        const int sampleCount = 9;

        var mapper = CreateMapper();
        var wines = Enumerable.Range(1, itemCount).Select(CreateWine).ToList();
        var locations = Enumerable.Range(1, itemCount).Select(i => new LocationEntity
        {
            Id = i,
            Title = $"Location {i}",
            Name = $"Name {i}",
            City = $"City {i}",
            Area = i,
            Latitude = i.ToString(),
            Longitude = i.ToString()
        }).ToList();
        var update = new UpdateWineDTO
        {
            Id = 1,
            Name = "Updated",
            Year = 2030,
            LocationEntityId = 1,
            GrapeVarietyEntityId = 1,
            PicturePath = "/pics/updated.jpg"
        };

        mapper.Map<WineDTO>(wines[0]);
        mapper.Map<List<BaseLocationDTO>>(locations.Take(1));
        mapper.Map(update, wines[0]);

        var wineReadSamples = Measure(sampleCount, () =>
        {
            foreach (var wine in wines)
            {
                _ = mapper.Map<WineDTO>(wine);
            }
        });

        var locationReadSamples = Measure(sampleCount, () =>
        {
            _ = mapper.Map<List<BaseLocationDTO>>(locations);
        });

        var updateSamples = Measure(sampleCount, () =>
        {
            foreach (var wine in wines)
            {
                mapper.Map(update, wine);
            }
        });

        var wineMedian = Median(wineReadSamples);
        var locationMedian = Median(locationReadSamples);
        var updateMedian = Median(updateSamples);

        _output.WriteLine($"WINE_READ_MS_MEDIAN={wineMedian:F3};SAMPLES={Format(wineReadSamples)}");
        _output.WriteLine($"LOCATION_LIST_MS_MEDIAN={locationMedian:F3};SAMPLES={Format(locationReadSamples)}");
        _output.WriteLine($"UPDATE_IN_PLACE_MS_MEDIAN={updateMedian:F3};SAMPLES={Format(updateSamples)}");

        Assert.True(wineMedian >= 0);
        Assert.True(locationMedian >= 0);
        Assert.True(updateMedian >= 0);
    }

    private static IMapper CreateMapper()
    {
        var configuration = new MapperConfiguration(
            options => options.AddProfile<Merum_BE.Data.MappingProfile>(),
            NullLoggerFactory.Instance);
        return configuration.CreateMapper();
    }

    private static WineEntity CreateWine(int id)
    {
        return new WineEntity
        {
            Id = id,
            Name = $"Wine {id}",
            Year = 2020 + (id % 10),
            Description = $"Description {id}",
            LocationEntityId = id,
            GrapeVarietyEntityId = id,
            LocationEntity = new LocationEntity
            {
                Id = id,
                Title = $"Location {id}",
                Name = $"Name {id}",
                City = $"City {id}",
                Area = id,
                Latitude = id.ToString(),
                Longitude = id.ToString()
            },
            GrapeVarietyEntity = new GrapeVarietyEntity
            {
                Id = id,
                Name = $"Grape {id}"
            },
            RelativeDens = 1.0f,
            TotalAlc = 13.5f,
            RealAlc = 12.5f,
            PicturePath = $"/pics/wine-{id}.jpg",
            Quantity = id % 100,
            ArchivedFlag = id % 2 == 0
        };
    }

    private static List<double> Measure(int sampleCount, Action operation)
    {
        var samples = new List<double>(sampleCount);
        for (var i = 0; i < sampleCount; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            var stopwatch = Stopwatch.StartNew();
            operation();
            stopwatch.Stop();
            samples.Add(stopwatch.Elapsed.TotalMilliseconds);
        }
        return samples;
    }

    private static double Median(IReadOnlyCollection<double> samples)
    {
        var ordered = samples.OrderBy(x => x).ToArray();
        return ordered[ordered.Length / 2];
    }

    private static string Format(IEnumerable<double> samples)
    {
        return string.Join(',', samples.Select(x => x.ToString("F3")));
    }
}
