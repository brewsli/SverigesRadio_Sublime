# SverigesRadio Humor Programs MVC App

## Översikt
Detta är en .NET 8 MVC-applikation som konsumerar Sveriges Radios öppna API.

Applikationen visar:  
- Program i kategorin Humor  
- Endast program med poddar  
- Endast program som inte är arkiverade  
- Program grupperade per kanal  
- De tre senaste poddavsnitten per program  

## Arkitektur
Lösningen är uppdelad i tre delar:

**Controllers**  
Hanterar HTTP-flödet och returnerar ViewModels.

**Application (Services)**  
Innehåller affärslogik.  
- Hämtar data från klienten  
- Grupperar program per kanal  
- Mappar DTO:er till ViewModels  

**Infrastructure**  
- Klient som hanterar HTTP-anrop mot Sveriges Radio  
- Extensions för konfiguration och dependency injection  

## Designval
- Fel från API:t kastas i klienten och hanteras i service-lagret.  
- IMemoryCache används för att minska antalet anrop mot SR:s API.  
- Endast de fält som används i applikationen modelleras i DTO:erna.  
- Fokus har varit tydlig struktur och separation of concerns snarare än UI-design.  

## Förenklingar
- Ingen avancerad retry- eller rate limiting-strategi är implementerad.  
  - Eftersom anropen cachas i IMemoryCache reduceras dock antalet anrop mot SR:s API, vilket i detta fall kan ses som någon sorts rate limiting.  
- IMemoryCache används istället för ett externt cachepaket.
- Pagination hanteras inte. I Det här fallet behövs det inte då mängden program/poddavsnitt var begränsade.  
- Med mer tid hade jag infört rate limiting och retries med t.ex. Polly.  
