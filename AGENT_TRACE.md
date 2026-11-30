# Agent Handoff Trace

Last updated: 2026-11-30

## Objective

Analyze the Merum monorepo, resolve the Angular 22 upgrade branch merge conflicts, verify the backend and frontend independently, and deploy the full stack with Docker Compose.

## Current State

- Branch: `angular-22-upgrade`
- Merge commit created: `27a43d4` (`Merge origin/angular-22-upgrade resolution`)
- Docker stack is running:
  - Frontend: http://localhost:4200
  - Backend: http://localhost:5000
  - Swagger: http://localhost:5000/swagger
  - SQL Server: `localhost:1433`
- Database container is healthy and backend migrations completed.
- Both frontend and Swagger currently respond with HTTP 200.

## Repository Structure Reviewed

- `Merum-BE/`: ASP.NET Core .NET 9 backend, EF Core, SQL Server, Identity, migrations, and static image files.
- `Merum-FE/`: Angular frontend upgraded to Angular 22.
- `docker-compose.yml`: SQL Server, backend, and frontend orchestration.
- `terraform/`: infrastructure configuration.
- Root `.gitignore`: ignores `.env` and temporary project folders.

## Git and Merge Work

The repository started on `angular-22-upgrade` after the user had attempted:

```powershell
git pull origin angular-22-upgrade
```

An active merge existed with unresolved conflicts in:

- `Merum-FE/angular.json`
- `Merum-FE/karma.conf.js`
- `Merum-FE/package-lock.json`
- `Merum-FE/package.json`
- `Merum-FE/src/app/app.component.spec.ts`

Resolution approach:

- Preserved the Angular 22 upgrade branch versions for the five conflicts because the user's active branch was an upgrade branch.
- Staged all resolved files.
- Confirmed no unresolved conflict markers remained with `git diff --check` and `git diff --name-only --diff-filter=U`.
- Committed the merge as `27a43d4`.

## Backend Verification

Ran independently from `Merum-BE`:

```powershell
dotnet restore .\Merum-BE.sln
dotnet build .\Merum-BE.sln --configuration Release --no-restore
dotnet test .\Merum-BE.sln --configuration Release --no-build --no-restore
```

Results:

- Restore succeeded.
- Build succeeded.
- Tests: 5 total, 5 passed, 0 failed.
- The build reports NU1903 warnings for `AutoMapper 16.2.0`, with references to known high-severity advisories.

## Frontend Verification

The upgrade requires a newer Node runtime. The original environment had Node `22.17.1`, which Angular 22 rejected because it requires at least `22.22.3`, `24.15.0`, or `26.0.0`.

Installed Node LTS `26.13.1` with:

```powershell
winget install --id OpenJS.NodeJS.LTS --exact --accept-package-agreements --accept-source-agreements
```

Ran independently:

```powershell
cd Merum-FE
npm ci --legacy-peer-deps
npm run build
```

The Angular 22 production build passed.

npm also reports 9 moderate dependency vulnerabilities. They are not the immediate deployment blocker.

## Docker Issues Fixed

### Frontend Node mismatch

The frontend Dockerfile originally used `node:20`. It was changed to `node:24` because Angular 22 requires a supported modern Node runtime.

The Dockerfile now uses:

```dockerfile
FROM node:24 AS build
RUN npm ci --legacy-peer-deps
```

The legacy peer-dependency flag was needed because npm initially reported conflicts between the Angular 22 packages and the installed package set.

### Compose case mismatch and startup ordering

`docker-compose.yml` was updated to use the actual `Merum-FE` directory rather than lowercase `merum-fe`.

SQL Server startup ordering was improved with a healthcheck and a backend dependency condition:

- SQL Server healthcheck uses `/opt/mssql-tools18/bin/sqlcmd`.
- Backend waits for `db` to become healthy.
- Obsolete Compose `version: '3.9'` syntax was removed.

## Local Environment Configuration

A root `.env` file was created for the Docker deployment and is ignored by Git.

It supplies:

- `SA_PASSWORD`
- `DB_CONNECTION_STRING`

Do not print or commit those credentials. To rebuild after environment changes:

```powershell
cd C:\Programming\Merum
docker compose up --build --detach
```

## Docker Deployment

The final deployment command completed successfully:

```powershell
docker compose up --build --detach
```

Final service status:

- `merum-db-1`: healthy
- `merum-backend-1`: running on port 5000
- `merum-frontend-1`: running on port 4200

Verification:

```powershell
Invoke-WebRequest http://localhost:4200/ -UseBasicParsing
Invoke-WebRequest http://localhost:5000/swagger/index.html -UseBasicParsing
docker compose ps
```

Both URLs returned HTTP 200.

## Uncommitted Changes

At handoff, the working tree contains only:

- `Merum-FE/Dockerfile`
- `docker-compose.yml`

Both deployment fixes are intentional and have not been committed.

## Known Warnings / Follow-up Work

1. Commit the Dockerfile and Compose changes if they belong to the upgrade branch.
2. Investigate `AutoMapper 16.2.0` NU1903 vulnerabilities and upgrade only after confirming compatibility.
3. Investigate the 9 moderate npm vulnerabilities; prefer `npm audit` with a package-specific review rather than an immediate forced update.
4. Persist ASP.NET Data Protection keys outside the container for long-term container restarts.
5. Consider adding a Docker-specific API URL strategy if browser API calls are deployed beyond `localhost`.
6. Remove or replace obsolete/old warning noise once package maintenance is complete.

## Useful Recovery Commands

Stop services:

```powershell
docker compose down
```

Stop and remove all local project volumes, including SQL data:

```powershell
docker compose down --volumes
```

Rebuild and start:

```powershell
docker compose up --build --detach
```

View logs:

```powershell
docker compose logs --tail=100 backend
docker compose logs --tail=100 db
docker compose logs --tail=100 frontend
docker compose ps
```

## Manual Mapping Experiment

Created branch:

- `manual-mapping-experiment`
- Created from `angular-22-upgrade`
- Baseline commit: `6bed3a6`

The baseline comparison infrastructure is now available:

- `MAPPING_COMPARISON_REPORT.md`
- `Merum-BE/Merum-BE.Tests/MappingComparisonTests.cs`

The baseline test command is:

```powershell
cd C:\Programming\Merum\Merum-BE
dotnet test .\Merum-BE.sln --configuration Release --filter 'FullyQualifiedName~MappingComparisonTests' --logger 'console;verbosity=detailed'
```

Baseline results:

- 4 mapping comparison tests passed.
- Wine read median: 16.565 ms for 10,000 operations.
- Location-list mapping median: 1.591 ms for 10,000 operations.
- In-place update mapping median: 8.510 ms for 10,000 operations.
- AutoMapper 16.2.0 still reports NU1903 package vulnerability warnings.

Next agent: implement manual mapping on this branch only, preserving the comparison tests. Do not remove or rewrite the baseline tests. After implementation, re-run the exact command and append before/after medians to `MAPPING_COMPARISON_REPORT.md`.

## Manual Mapping Implementation Status

Implemented on `manual-mapping-experiment`:

- Added explicit `Merum_BE.Data.Mapping.MerumMapper` for wine, location, grape-variety, and e-bike-tour DTOs.
- Replaced repository IMapper usage and UnitOfWork mapper dependency.
- Removed AutoMapper service registration and package reference.
- Retired duplicate mapping profile files.
- Updated functional and performance comparison tests.

Post-change verification:

- Mapping comparison: 4/4 passed.
- Full backend suite: 8/8 passed.
- Wine mapping median: 15.245 ms, down 7.97% from baseline.
- Location-list median: 2.776 ms, up 74.48% from baseline but only 1.185 ms in absolute difference.
- In-place update median: 3.953 ms, down 53.55% from baseline.
- No NU1903 AutoMapper advisories remain.

See `MAPPING_COMPARISON_REPORT.md` for detailed before/after samples and interpretation.
