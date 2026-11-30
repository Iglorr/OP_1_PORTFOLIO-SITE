# Portfolio — Lior Resida

- Studentnummer: 25149946
- E-mail: 25149946@student.hhs.nl
- Repository: [OP_1_PORTFOLIO-SITE](https://github.com/Iglorr/OP_1_PORTFOLIO-SITE)
- Website: [Portfolio](https://iglorr.github.io/OP_1_PORTFOLIO-SITE/)

## Opbouw

De backend gebruikt **.NET 10**, **Minimal API** en **EF Core met SQL Server**. Je kunt projecten en blogposts ophalen, toevoegen, wijzigen en verwijderen.

De code is ingedeeld in verticale slices, zoals in les 6. Elke handeling heeft een eigen map met een endpoint, handler en de benodigde DTO's. Het endpoint ontvangt de aanvraag, de handler voert de handeling uit en de DTO's bepalen de invoer en uitvoer.

```text
frontend/                 De website: HTML, CSS en JavaScript
backend/coreApi/
├── Domain/               Datamodellen
├── Data/                 PortfolioDBContext voor de database
├── Features/Projects/    Handelingen voor projecten
├── Features/Blogposts/   Handelingen voor blogposts
├── Features/Auth/       Eigen registratie en cookie-login
├── Migrations/           Wijzigingen aan de database
└── Program.cs            Services en routes registreren
```

## Project ophalen

Je hebt Git, de .NET 10 SDK en SQL Server nodig. Voor onderstaande opstelling gebruik je Docker Desktop met Linux-containers. Voer de opdrachten uit in PowerShell.

```powershell
git clone https://github.com/Iglorr/OP_1_PORTFOLIO-SITE.git
cd OP_1_PORTFOLIO-SITE/backend/coreApi
dotnet restore
```

## SQL Server instellen

Start Docker Desktop. Maak eenmalig een SQL Server-container aan. Kies een wachtwoord van minimaal acht tekens met hoofdletters, kleine letters, cijfers en een speciaal teken.

```powershell
$sqlPassword = Read-Host 'Kies een SQL Server-wachtwoord'
docker run --name portfolio-sqlserver -e ACCEPT_EULA=Y -e "MSSQL_SA_PASSWORD=$sqlPassword" -p 127.0.0.1:1434:1433 -v portfolio-sql-data:/var/opt/mssql -d mcr.microsoft.com/mssql/server:2022-latest
```

Wacht tot SQL Server klaar is met opstarten. Met `docker logs portfolio-sqlserver` kun je de status bekijken. Bij een volgende sessie start je dezelfde container met `docker start portfolio-sqlserver`.

Heb je al SQL Server op poort 1434? Sla het aanmaken over en gebruik die server. Vul dan met `$sqlPassword = Read-Host 'SQL Server-wachtwoord'` het bestaande wachtwoord in.

Stel vanuit `backend/coreApi` de verbinding in:

```powershell
dotnet user-secrets set 'ConnectionStrings:PortfolioDB' "Server=tcp:127.0.0.1,1434;Database=PortfolioDb;User Id=sa;Password=$sqlPassword;Encrypt=True;TrustServerCertificate=True"
Remove-Variable sqlPassword
```

Pas het adres en de poort aan als jouw server ergens anders draait. Het wachtwoord wordt lokaal opgeslagen via user secrets en komt niet in Git. Deze verbindingsinstellingen zijn bedoeld voor lokaal ontwikkelen.

## Database aanmaken

We gebruiken EF Core-migraties. Installeer de EF-tool als je die nog niet hebt:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.14
```

Heb je de tool al? Controleer met `dotnet ef --version`. Gebruik zo nodig `dotnet tool update --global dotnet-ef --version 10.0.14`.

Voer daarna vanuit `backend/coreApi` uit:

```powershell
dotnet ef database update -- --environment Development
```

Dit maakt `PortfolioDb` en de tabellen aan met de migraties uit de repository. Je hoeft de database niet zelf vooraf aan te maken.

## Applicatie starten

Zorg dat SQL Server draait en voer vanuit `backend/coreApi` uit:

```powershell
dotnet run
```

Open [Swagger](http://localhost:5229/swagger) om de tien endpoints onder `/api/projects` en `/api/blogposts` te testen. Als je poort afwijkt, gebruik je het adres uit de terminal met `/swagger` erachter.

Gebruik POST om gegevens toe te voegen en GET om ze op te halen. PUT wijzigt een item en DELETE verwijdert het. Een nieuwe database is nog leeg. Stop de API met `Ctrl+C`; de opgeslagen gegevens blijven in SQL Server staan.

De frontend open je via `frontend/index.html` met Live Server in VS Code, of via de websitelink bovenaan. GitHub Pages host de frontend; de API en SQL Server draaien afzonderlijk.

## Accounts en rollen (les 7 en 8)

ASP.NET Core Identity bewaart gebruikers en gehashte wachtwoorden via EF Core. `User` erft van `IdentityUser` en `PortfolioDBContext` van `IdentityDbContext<User>`. De migratie `AddIdentity` voegt de Identity-tabellen toe. Het eerdere commando `dotnet ef database update -- --environment Development` past ook deze migratie toe. Bij het starten worden de rollen Gast, Editor en Admin aangemaakt als ze nog ontbreken.

We hebben twee eigen routes, geen standaard `MapIdentityApi`-routes:

- `POST /api/auth/register`: ontvangt `email` en `password`. `UserManager` maakt het account en geeft altijd de rol Gast. Succes: 201; ongeldige of dubbele registratie: 400.
- `POST /api/auth/login`: ontvangt `email` en `password`. `SignInManager` controleert de gegevens en geeft bij succes 200 met een HttpOnly-authenticatiecookie. Verkeerde inloggegevens: 401.

Open de routes in Swagger, kies **Try it out** en vul je eigen e-mailadres en wachtwoord in. Het wachtwoord moet minimaal zes tekens bevatten, met een hoofdletter, kleine letter, cijfer en speciaal teken. Gebruik voor Gast, Editor en Admin verschillende accounts. De browser bewaart de cookie na login en stuurt deze bij volgende aanvragen mee. Voor een anonieme controle gebruik je een nieuw privévenster. Wissel van gebruiker door opnieuw in te loggen.

Alle GET-routes zijn publiek. Alleen Editor **of** Admin mag POST, PUT en DELETE gebruiken. Dit staat expliciet in de policy `CanWrite`. Zonder aanmelding geeft een schrijfactie 401; met alleen Gast 403. De API controleert dit voordat de handler wordt uitgevoerd. De registratie-DTO bevat geen rolveld, dus een bezoeker kan zichzelf geen Admin maken.

### Lokaal Editor en Admin toekennen

Registreer de accounts eerst via Swagger. Voer daarna vanuit `backend/coreApi` in een tweede terminal uit, met de e-mailadressen die je zelf hebt geregistreerd:

```powershell
dotnet run --no-build -- --assign-role true --email editor@example.test --role Editor
dotnet run --no-build -- --assign-role true --email admin@example.test --role Admin
```

Dit is een lokaal beheercommando, geen publiek endpoint. Het werkt alleen in Development (standaard via het launch-profiel). `RoleSetup` vervangt de bestaande rol en vernieuwt de security stamp. **Log na een rolwijziging opnieuw in**, omdat de bestaande cookie nog de oude rol bevat. Om iemand terug te zetten gebruik je `--role Gast`. Er staan geen standaardaccounts of wachtwoorden in de repository.

De cookie gebruikt SameSite=Strict. Deze opdracht gebruikt Swagger op dezelfde oorsprong als de API. Voor een latere SPA gebruiken we bij voorkeur dezelfde oorsprong/proxy; een afzonderlijke oorsprong vraagt later een bewuste CORS- en CSRF-inrichting. Die frontend is geen onderdeel van deze opdracht.

## Tests uitvoeren

`Portfolio.slnx` bevat de API en het afzonderlijke xUnit-project `OP_1_PORTFOLIO-SITE.UnitTests`. Ondanks de bestaande mapnaam zijn dit **HTTP-integratietests**: requests lopen via `WebApplicationFactory` door de echte routes, validatie, Identity, handlers en EF Core naar SQL Server.

Start SQL Server en stel de eerder beschreven user secret in. Voer vanuit de hoofdmap uit:

```powershell
dotnet test
```

De SQL-gebruiker moet een testdatabase kunnen aanmaken en verwijderen. De tests gebruiken dezelfde server, maar een nieuwe database met de naam `PortfolioTests_<unieke code>`. Alle migraties worden daarop toegepast. Na afloop wordt alleen die eigen testdatabase verwijderd; `PortfolioDb` blijft behouden. Testaccounts krijgen tijdens de uitvoering willekeurige wachtwoorden.

De tests controleren alle tien CRUD-routes, registratie, login, publieke GET, beide toegestane rollen, 401/403, ongeldige invoer, onbekende ids en opnieuw inloggen na een rolwijziging. POST, PUT en DELETE worden ook gecontroleerd op hun effect op de gegevens. Arrange, Act en Assert staan bij de teststappen.

## Bronnen

- Les 6: verticale slices, handlers en DTO's.
- Les 7 en 8: Identity, rollen, cookie-login en xUnit (Arrange, Act, Assert).
- [Microsoft Learn: rollen en autorisatie](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles?view=aspnetcore-10.0).
- [Microsoft Learn: cookie-authenticatie bij API-endpoints](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/api-endpoint-auth?view=aspnetcore-10.0).
