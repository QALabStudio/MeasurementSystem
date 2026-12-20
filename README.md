# MeasurementSystem

Gemensamt API och dashboard för mätdata (temperatur, luftfuktighet, lufttryck).

## Gruppmedlemmar och ansvarsområden
- Amin: utomhustemperatur
- Valentina: luftfuktighet inomhus

## Starta backend och dashboard
**Backend:** öppna lösningen i Visual Studio och starta projektet `MeasurementSystem.Api` med profilen **https**.

**Dashboard:** [hur den startas]

## Endpoints
| Mätområde | Metod | Adress |
|---|---|---|
| Utomhustemperatur | POST, GET | /api/measurements/outside/temperature |
| Inomhustemperatur | POST, GET | /api/measurements/inside/temperature |
| Luftfuktighet inomhus | POST, GET | /api/measurements/inside/humidity |
| Lufttryck inomhus | POST, GET | /api/measurements/inside/pressure |

## Systemöversikt
Relay-applikation → POST till API:et → validering → lagring i minnet → GET → dashboard.

## Valideringsregler för luftfuktighet
- `deviceId` måste anges.
- `value` måste anges och ligga mellan 0 och 100 (gränserna ingår).
- `unit` måste vara `%`.
- `timestamp` måste ha tidszon.
- Felaktig indata ger 400 och sparas inte. Om ingen mätning finns ger GET 404.

## Tekniska val
- ASP.NET Core Minimal API, uppdelat i moduler (Endpoints, Services, Repositories, Models).
- Den senaste mätningen lagras i minnet.
- [Dashboardens uppdateringsintervall och motivering]

## Användning av AI
AI användes som stöd för kod, felsökning och testfall. Resultatet kontrollerades med manuella anrop i `humidity.http`. Ett fel hittades (saknat `value` sparades som 0) och rättades.

## Kända begränsningar
- Data sparas inte vid omstart.

## Testfall
Se testfallsbeskrivningarna i repositoryt (mappen `docs`).