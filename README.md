# Planner

Aplicație locală Blazor Web App pe .NET 10, cu EF Core și PostgreSQL.

## Pornire locală

Proiectul folosește baza de date PostgreSQL existentă `planner` și schemele `planner` și `picklists`. Rulează comenzile din directorul proiectului.

1. Configurează conexiunea în User Secrets. La solicitarea din PowerShell, introdu șirul de conexiune Npgsql, cu hostul, portul, baza, utilizatorul și parola PostgreSQL.

   ```powershell
   $plannerSecret = Read-Host 'Șirul de conexiune PostgreSQL' -AsSecureString
   $plannerConnection = [pscredential]::new('Planner', $plannerSecret).GetNetworkCredential().Password
   $plannerJson = @{ 'ConnectionStrings:Planner' = $plannerConnection } | ConvertTo-Json -Compress
   [regex]::Replace($plannerJson, '[^\u0000-\u007f]', {
       param($character)
       '\u{0:x4}' -f [int][char]$character.Value
   }) | dotnet user-secrets set
   Remove-Variable -Name plannerSecret, plannerConnection, plannerJson
   ```

   Exemplu de format cu valori de înlocuit.
   `Host=localhost;Port=5432;Database=planner;Username=UTILIZATOR;Password=PAROLA`

2. Creează contul înainte de prima pornire. Comanda cere numele de utilizator și parola în terminal. Coloana `password` din `planner.users` va conține hashul parolei.

   ```powershell
   dotnet run -- --configure-user
   ```

3. Pornește aplicația cu `dotnet run` și deschide [Planner](http://localhost:5185).

Contul PostgreSQL folosit de aplicație are nevoie de acces la schema `planner`. Configurarea contului Planner folosește drepturi de citire și inserare pe `planner.users` și acces la secvența ID-ului.

## Date locale

Atașamentele încărcate se salvează în `App_Data/attachments`, în directorul aplicației. PostgreSQL păstrează numele, tipul și identificatorul fișierului.

Scripturile din `Database` conțin modificările aplicate schemei locale pentru checklistul de deploy și generarea ID-urilor în `client_notes`.

## Pornire cu Docker

1. Pornește Docker Desktop în modul Linux containers. Copiază `.env.example` în `.env` și setează `PLANNER_CONNECTION_STRING` cu accesul la baza Planner. Pentru PostgreSQL pe calculatorul cu Docker Desktop, folosește `host.docker.internal` în câmpul `Host`. Pentru o bază pe alt server, folosește adresa acelui server.
2. Din directorul proiectului, rulează `docker compose up --build -d` și deschide [Planner](http://localhost:5185). Dacă portul este ocupat, schimbă `PLANNER_PORT` în `.env`.
3. Dacă baza are deja un cont Planner, folosește acel cont. Pentru a configura primul cont, rulează `docker compose run --rm planner --configure-user`.

Compose montează `App_Data/attachments` în container, astfel încât aplicația Docker să folosească atașamentele existente. Poți alege un alt director cu `PLANNER_ATTACHMENTS_DIR`. Contul `app` din container are nevoie de acces la acel director. Cheile de sesiune sunt păstrate în volumul Docker `data-protection`.

Configurația Compose implicită este pentru rulare locală prin HTTP și publică portul doar pe `127.0.0.1`. Pentru un server, setează `PLANNER_ENVIRONMENT=Production` și configurează accesul prin HTTPS conform secțiunii Deploy.

## Deploy

Generează pachetul Release din directorul proiectului.

```powershell
dotnet publish -c Release -p:UseAppHost=false -o bin/deploy/Planner
```

Serverul are nevoie de ASP.NET Core Runtime 10. Configurează procesul în mediul `Production` și pornește `dotnet Planner.dll` din directorul publicat.

- Setează `ConnectionStrings__Planner` prin configurația securizată a hostului. Baza trebuie să conțină schemele `planner` și `picklists`, inclusiv nomenclatoarele și conturile necesare. Verifică scripturile numerotate din `Database` pe o copie a bazei înainte de aplicare. Ele actualizează o schemă existentă.
- Setează `Planner__AttachmentsPath` la un director persistent din afara directorului publicat, cu acces de citire și scriere pentru proces. La mutarea unei instalări, copiază fișierele din `App_Data/attachments` în acest director cu numele lor originale. Salvează baza PostgreSQL și atașamentele în același backup.
- Configurează HTTPS pe server. Dacă folosești un reverse proxy, configurează transmiterea schemei HTTPS prin proxy-ul de încredere și transmiterea conexiunilor WebSocket folosite de Blazor. Configurează persistența cheilor ASP.NET Core Data Protection pentru contul serviciului.
- Verifică în mediul de test autentificarea, dashboardul, crearea unui task și încărcarea și descărcarea unui atașament înainte de mutarea pe serverul final.
