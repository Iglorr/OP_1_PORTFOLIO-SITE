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

We hebben eigen routes, geen standaard `MapIdentityApi`-routes:

- `POST /api/auth/register`: ontvangt `email` en `password`. `UserManager` maakt het account en geeft altijd de rol Gast. Succes: 201; ongeldige of dubbele registratie: 400.
- `POST /api/auth/login`: ontvangt `email` en `password`. `SignInManager` controleert de gegevens en geeft bij succes 200 met een HttpOnly-authenticatiecookie. Verkeerde inloggegevens: 401.

Open de routes in Swagger, kies **Try it out** en vul je eigen e-mailadres en wachtwoord in. Het wachtwoord moet minimaal zes tekens bevatten, met een hoofdletter, kleine letter, cijfer en speciaal teken. Gebruik voor Gast, Editor en Admin verschillende accounts. De browser bewaart de cookie na login en stuurt deze bij volgende aanvragen mee. Voor een anonieme controle gebruik je een nieuw privévenster. Wissel van gebruiker door opnieuw in te loggen.

De GET-routes voor projecten en blogposts zijn publiek. Alleen Editor **of** Admin mag POST, PUT en DELETE gebruiken. Dit staat expliciet in de policy `CanWrite`. Zonder aanmelding geeft een schrijfactie 401; met alleen Gast 403. De API controleert dit voordat de handler wordt uitgevoerd. De registratie-DTO bevat geen rolveld, dus een bezoeker kan zichzelf geen Admin maken.

### Lokaal Editor en Admin toekennen

Registreer de accounts eerst via Swagger. Voer daarna vanuit `backend/coreApi` in een tweede terminal uit, met de e-mailadressen die je zelf hebt geregistreerd:

```powershell
dotnet run --no-build -- --assign-role true --email editor@example.test --role Editor
dotnet run --no-build -- --assign-role true --email admin@example.test --role Admin
```

Dit is een lokaal beheercommando, geen publiek endpoint. Het werkt alleen in Development (standaard via het launch-profiel). `RoleSetup` vervangt de bestaande rol en vernieuwt de security stamp. **Log na een rolwijziging opnieuw in**, omdat de bestaande cookie nog de oude rol bevat. Om iemand terug te zetten gebruik je `--role Gast`. Er staan geen standaardaccounts of wachtwoorden in de repository.

De aanmelding gebruikt een Identity-cookie. Hieronder staat hoe deze lokaal werkt en wat vóór deployment nog nodig is.

## React starten en beheren

Start de API vanuit `backend/coreApi` met `dotnet run --launch-profile http`. Start daarnaast vanuit `react_frontend`:

```powershell
npm install
npm run dev
```

Open het adres dat Vite toont en klik op **Inloggen**. Gebruik een bestaand Identity-account of maak via **Registreren** een Gast-account aan. Rollen toekennen gaat met het lokale commando hierboven. Admin en Editor kunnen op **Beheer** projecten en blogs toevoegen, wijzigen en verwijderen. Gast krijgt een melding dat beheerrechten ontbreken.

De projecten- en blogpagina halen hun inhoud uit de API. De projecten hebben twee filters: Personal en School. De pagina begint met Personal; de knoppen wisselen tussen de twee categorieën. Gebruik in de database precies `personal` of `school` als categorie. Elk project en iedere blog heeft een eigen detailpagina. Blogbronnen zijn uitklapbaar. Nieuwe database-inhoud wordt bij het openen van de pagina opgehaald; er is geen kopie van de oude JSON-lijst nodig.

Het contactformulier valideert voornaam, achternaam, e-mailadres en bericht. Bij geldige invoer maakt het een `mailto`-link met de ingevulde gegevens. De bezoeker verstuurt het bericht zelf vanuit een mailprogramma; de API verstuurt geen e-mail. Het woord van de dag komt via `fetch` uit `https://wordoftheday.freeapi.me/`, met laadstatus, foutmelding en een knop om opnieuw op te halen.

`Login.jsx` verstuurt het inlogformulier. `App.jsx` onthoudt de aangemelde gebruiker. `Beheer.jsx` toont de beheeronderdelen; `ProjectBeheer.jsx` en `BlogBeheer.jsx` bevatten de formulieren. `api.js` verstuurt de aanvragen en verwerkt foutmeldingen.

Twee extra API-routes ondersteunen dit: `GET /api/auth/me` geeft het e-mailadres en de rollen van de aangemelde gebruiker; `POST /api/auth/logout` verwijdert de cookie. Beide vereisen een aanmelding. Na herladen controleert React de cookie opnieuw via `/me`.

De Vite-proxy stuurt `/api` lokaal naar `http://localhost:5229`. Herstart Vite na een wijziging in `vite.config.js`. Deze proxy geldt voor `npm run dev`; bij publiceren moet `/api` ook naar de backend worden doorgestuurd. De bestaande GitHub Pages-workflow publiceert nog de oude `frontend`-map. GitHub Pages kan de .NET-API en SQL Server niet draaien; de React-versie wordt met deze wijziging nog niet online gepubliceerd.

Controleer de React-code vanuit `react_frontend` met `npm run lint` en `npm run build`. De build staat daarna in `dist`. Gebruik voor lokaal testen met de API `npm run dev`.

Een snelle browsercontrole: open Home en wissel de introkaart; filter de projecten en open een detailpagina; lees een blog en klap de bronnen open; probeer het contactformulier eerst leeg en daarna ingevuld; bekijk het woord van de dag. Log daarna als Admin of Editor in, voeg een project/blog toe, wijzig het en controleer de publieke pagina. Verwijder alleen je eigen testitems. Log uit en controleer dat `/beheer` weer naar inloggen stuurt.

## Cookies en CSRF (opdracht 5)

### Hoe het nu lokaal werkt

Na een geslaagde login geeft Identity de browser de cookie `Portfolio.Auth`. Bij volgende API-aanvragen stuurt de browser deze mee. De API herkent daarmee de gebruiker en controleert bij schrijfacties de rol via `CanWrite`. Na verversen vraagt React via `/api/auth/me` de gebruiker en rollen opnieuw op. Uitloggen verwijdert de cookie.

In `Program.cs` staat `HttpOnly = true`: JavaScript kan de inlogcookie niet uitlezen. `SameSite = Strict` beperkt het meesturen van de cookie bij aanvragen vanuit een andere site. Het wachtwoord wordt alleen bij registratie en login verstuurd; we bewaren geen wachtwoorden of inlogtokens in `localStorage` of `sessionStorage`.

React roept relatieve `/api`-adressen aan met `credentials: 'same-origin'`. De Vite-proxy stuurt die aanvragen door naar de backend op poort 5229. Voor de browser blijven ze op dezelfde oorsprong als de frontend: hetzelfde schema, dezelfde host en dezelfde poort. Daarom is lokaal geen aparte CORS-configuratie nodig.

### Wat CSRF betekent

Bij CSRF probeert een andere website de browser van een ingelogde gebruiker ongewenst een actie te laten uitvoeren. Omdat de browser cookies automatisch kan meesturen, is alleen controleren of iemand is ingelogd niet genoeg. `HttpOnly` voorkomt het uitlezen van de cookie, maar voorkomt zo'n aanvraag niet. `SameSite=Strict` beperkt dit risico, maar vervangt geen volledige CSRF-aanpak.

Onze eigen JSON-endpoints controleren momenteel geen antiforgery-token. Vóór deployment voegen we die controle toe aan acties die gegevens of de aanmelding veranderen. React haalt dan een antiforgery-token op en stuurt het mee in een afgesproken header. De API controleert het vóór uitvoering en weigert een ontbrekend of ongeldig token. Dit token is iets anders dan de inlogcookie. Zie [Microsoft Learn: CSRF-beveiliging](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0).

### Controleren vóór deployment

- Gebruik HTTPS voor frontend en API. Stel voor de inlogcookie `SecurePolicy = CookieSecurePolicy.Always` in en behoud `HttpOnly`. Dit wordt nu nog niet expliciet ingesteld; lokaal gebruiken we het HTTP-profiel.
- Houd frontend en API bij voorkeur op dezelfde oorsprong met een reverse proxy voor `/api`. De Vite-proxy werkt alleen tijdens lokaal ontwikkelen.
- Gebruik bij aparte oorsprongen `credentials: 'include'` en sta in CORS alleen de exacte frontend-oorsprong toe, met credentials. Een wildcard `*` kan niet samen met credentials. CORS vervangt geen CSRF-beveiliging. Zie [Microsoft Learn: CORS](https://learn.microsoft.com/en-us/aspnet/core/security/cors?view=aspnetcore-10.0).
- Controleer of de hosting ook cross-site is. Alleen dan kan `SameSite=None` nodig zijn; daarbij is `Secure` verplicht. Een andere poort of subdomein betekent niet automatisch een andere site. Zie [Microsoft Learn: SameSite-cookies](https://learn.microsoft.com/en-us/aspnet/core/security/samesite?view=aspnetcore-10.0).
- Test de cookie-instellingen, login, herladen, logout en rollen op de uiteindelijke adressen. Controleer ook dat een schrijfactie met een ontbrekend of ongeldig antiforgery-token wordt geweigerd.

## Tests uitvoeren

De tests zijn verdeeld over `AuthTests.cs` (accounts en rollen), `ProjectTests.cs` (projecten) en `BlogpostTests.cs` (blogposts). `PortfolioApiFactory.cs` regelt de gedeelde voorbereiding, zoals de testserver, tijdelijke database en testaccounts. Iedere testklasse krijgt een eigen testdatabase.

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
