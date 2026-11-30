# AutoMapper to Manual Mapping Comparison Report

Status: Baseline captured before manual mapping changes

Date: 2026-11-30

Branch: `manual-mapping-experiment`

## Purpose

This report records repeatable functionality and performance checks for the mapping implementation currently used by Merum. The same tests should be re-run after manual mapping is implemented so that the before/after result is comparable.

## Baseline Environment

- OS: Windows
- .NET SDK: 9.0.311
- Target framework: `net9.0`
- AutoMapper package: `16.2.0`
- Test project: `Merum-BE.Tests`
- Build configuration: `Release`
- Workload: `MappingComparisonTests` filter

## Baseline Package Health

The baseline build reports two NU1903 advisories for `AutoMapper 16.2.0`:

- GHSA-6vhm-j9h7-f9gh
- GHSA-gpwp-5797-mjff

This is a known reason to consider removing or replacing AutoMapper, though the advisories do not alone prove runtime impact.

## Functionality Checks

The baseline test suite verifies:

1. Wine entity to `WineDTO` mapping.
2. Nested location and grape-variety mapping.
3. Mapping wine lists of locations and grape varieties.
4. Existing update DTO behavior applied in place to a wine entity.

All 4 mapping comparison tests passed on the baseline implementation.

These tests are intended to become part of the post-change acceptance criteria. The manual implementation must preserve:

- Scalar wine properties.
- `PicturePath`, `Quantity`, and `ArchivedFlag`.
- Nested location fields.
- Nested grape-variety fields.
- Collection ordering and counts.
- Explicit update behavior for tracked EF entities.

## Baseline Performance

The performance test maps 10,000 entities per operation. Nine samples are collected after warm-up. Garbage collection is forced before each sample and the median is reported.

Environment noise means the individual samples should not be treated as precise microbenchmarks. The median gives a stable local comparison.

| Operation | Baseline median | Samples, milliseconds |
|---|---:|---|
| Wine entity to DTO, 10,000 items | 16.565 ms | 16.565, 20.768, 18.603, 18.921, 20.760, 11.532, 9.792, 11.658, 13.752 |
| Location entity list to DTO, 10,000 items | 1.591 ms | 6.233, 1.591, 1.597, 3.414, 1.521, 1.228, 1.084, 1.468, 1.832 |
| Update DTO in-place, 10,000 updates | 8.510 ms | 23.031, 8.286, 8.510, 11.908, 7.682, 8.515, 7.562, 9.013, 8.285 |

The measured wine read operation and update operation were both much smaller than the total HTTP/database cost of a real request. Mapping is unlikely to dominate latency unless mapping occurs over very large collections or nested graphs.

## Baseline Test Command

```powershell
cd C:\Programming\Merum\Merum-BE
dotnet test .\Merum-BE.sln --configuration Release --filter 'FullyQualifiedName~MappingComparisonTests' --logger 'console;verbosity=detailed'
```

## Baseline Test Location

The comparison tests are in:

- `Merum-BE/Merum-BE.Tests/MappingComparisonTests.cs`

## After-Change Re-run Criteria

After manual mapping is implemented:

1. Run the same command without changing test parameters.
2. Confirm all functionality tests pass.
3. Record the median performance values in a post-change report section.
4. Calculate relative change:

```text
percent change = (after - baseline) / baseline * 100
```

5. Compare package restore/build warnings before and after.
6. Record whether code complexity, number of mapping files, and maintenance points were reduced.

No conclusion is being drawn from this baseline alone. A manual implementation should be accepted based on the complete functionality suite, maintainability, and package health, not only benchmark speed.

## Manual Mapping Results

Status: Manual mapping implementation captured

Date: 2026-11-30

All 4 mapping comparison tests passed. The full backend suite passed 8/8 tests.

The original package warning advisories disappeared after removing the `AutoMapper 16.2.0` package reference.

| Operation | Baseline median | Manual median | Change |
|---|---:|---:|---:|
| Wine entity to DTO, 10,000 items | 16.565 ms | 15.245 ms | -7.97% |
| Location entity list to DTO, 10,000 items | 1.591 ms | 2.776 ms | +74.48% |
| Update DTO in-place, 10,000 updates | 8.510 ms | 3.953 ms | -53.55% |

Manual wine and location samples:

- Wine read: 9.813, 8.343, 16.917, 18.000, 11.084, 19.785, 15.867, 15.245, 10.090 ms
- Location list: 5.240, 3.465, 2.776, 2.636, 2.458, 4.829, 2.763, 4.841, 2.633 ms
- Update in-place: 6.315, 4.941, 2.419, 4.348, 3.023, 4.572, 3.001, 3.340, 3.953 ms

## Interpretation

- Wine mapping was slightly faster with manual code: approximately 8% lower median.
- In-place update mapping was substantially faster: approximately 54% lower median.
- Location-list mapping was slower in this synthetic test: approximately 74% higher median.

The location-list difference is small in absolute terms: 1.185 ms for 10,000 items. It may also be affected by LINQ execution and local machine noise. It should not be interpreted as a real application bottleneck without endpoint-level measurement.

Overall, manual mapping did not reduce real functionality risk. The in-place update path became simpler and faster, wine mapping remained effectively neutral/slightly faster, and the location-list benchmark remained inexpensive.

## Manual Mapping Changes

- Added `Merum-BE/Data/Mapping/MerumMapper.cs`.
- Replaced repository `IMapper` dependencies with explicit `MerumMapper` calls.
- Removed `UnitOfWork`'s IMapper dependency and constructor parameter.
- Removed AutoMapper service registration.
- Removed the `AutoMapper 16.2.0` package reference.
- Retired both duplicate mapping profile files.
- Updated basic behavior tests and comparison tests to exercise manual mapping.

## Remaining Consideration

Manual mapping improves package health and update visibility. It adds explicit maintenance work whenever entity or DTO fields change. The synthetic benchmark should be repeated several times and, if needed, supplemented with HTTP/database endpoint measurements before deciding whether to deploy this experiment into the main branch.
