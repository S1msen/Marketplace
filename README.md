# Marketplace

Denne mappen inneholder to prosjekter.

| Prosjekt | Mappe | Adresse (HTTP) |
|---|---|---|
| **MarketplaceApi** – REST-API med SQLite-database | `MarketplaceApi\MarketplaceApi` | http://localhost:5009 |
| **MarketplaceUI** – Blazor Web App (brukergrensesnitt) | `MarketplaceUI\MarketplaceUI` | http://localhost:5299 |

Brukergrensesnittet har ingen egen database og henter alle data fra API-et. Du angir adressen til API-et med innstillingen `MarketplaceApi:BaseUrl` i både `MarketplaceUI\MarketplaceUI\appsettings.json` og `MarketplaceUI\MarketplaceUI.Client\wwwroot\appsettings.json`.

## Krav

- .NET 10 SDK

## Oppstartsrekkefølge

Start **API-et først** og deretter **brukergrensesnittet**. Bruk to separate terminaler og velg profilen `http` for begge prosjektene.

### 1. Start API-et

```powershell
cd MarketplaceApi\MarketplaceApi
dotnet run --launch-profile http
```

API-et kjører på http://localhost:5009. Ved første oppstart opprettes SQLite-databasen `marketplace.db`, databasemigreringene kjøres og demodata legges inn.

Du finner API-dokumentasjonen og kan teste API-et i Scalar på http://localhost:5009/scalar

### 2. Start brukergrensesnittet

```powershell
cd MarketplaceUI\MarketplaceUI
dotnet run --launch-profile http
```

Åpne http://localhost:5299 i nettleseren.

Trykk `Ctrl+C` i hver terminal for å stoppe applikasjonene.

## Testbrukere

Alle testbrukerne har passordet **`MarketplaceDemo1!`**.

| E-postadresse | Roller |
|---|---|
| admin@brukt.no | Admin, User |
| ola@brukt.no | User |
| kari@brukt.no | User |
| per@brukt.no | User |

Logg inn i brukergrensesnittet med en av disse kontoene. Bruk `admin@brukt.no` for å se administrasjonssiden for kategorier.

## Tilbakestill databasen og legg inn demodata på nytt

Demodata legges bare inn når databasen er tom. Følg disse trinnene for å starte på nytt med et nytt sett demodata.

1. Stopp API-et (`Ctrl+C`).
2. Slett `MarketplaceApi\MarketplaceApi\marketplace.db`. Slett også `marketplace.db-shm` og `marketplace.db-wal` hvis de finnes i samme mappe.
3. Start API-et igjen. Databasen opprettes på nytt, og demodata legges inn igjen.

## Kjør API-testene

```powershell
cd MarketplaceApi
dotnet test .\MarketplaceApi.Tests\MarketplaceApi.Tests.csproj
```

Testene bruker en SQLite-database i arbeidsminnet og påvirker ikke `marketplace.db`. API-et trenger ikke å kjøre under testene.
