# Testfall: luftfuktighet inomhus

Ansvarig: Valentina
Endpoint: `POST` och `GET /api/measurements/inside/humidity`
Verktyg: `humidity.http` i Visual Studio

## TC01: Giltig mätning

**Syfte:** En giltig mätning accepteras, sparas och kan hämtas.

**Förutsättningar och testdata:** API:et är startat.

```json
{ "deviceId": "sensor-1", "value": 45, "unit": "%",
  "timestamp": "2026-12-16T10:00:00+01:00",
  "type": "humidity", "location": "inside" }
```

**Steg:**
1. Skicka POST med testdata.
2. Skicka GET.

**Förväntat resultat:** POST ger 200. GET ger 200 med samma värde, enhet och tidpunkt.

**Faktiskt resultat:** POST gav 200 OK. GET fungerade.

**Godkänt:** Ja

## TC02: Värde utanför intervallet

**Syfte:** Ett värde över 100 avvisas och ändrar inte den senast giltiga mätningen.

**Förutsättningar och testdata:** TC01 är utfört. Samma data, men `"value": 150`.

**Steg:**
1. Skicka POST.
2. Skicka GET.

**Förväntat resultat:** POST ger 400 med felmeddelande. GET visar fortfarande 45.

**Faktiskt resultat:** POST gav 400 Bad Request. GET efter felet: _fyll i_

**Godkänt:** _fyll i_

## TC03: Värde saknas

**Syfte:** En mätning utan `value` avvisas och sparas inte.

**Förutsättningar och testdata:** API:et är startat. Samma data som i TC01, men utan `value`.

**Steg:**
1. Skicka POST.
2. Skicka GET.

**Förväntat resultat:** POST ger 400. Inget värde sparas.

**Faktiskt resultat före rättning:** POST gav 200 OK och GET visade `"value": 0`. **Underkänt.**

**Rättning:** `Value` ändrades till `decimal?` och tjänsten kontrollerar att värdet finns.

Faktiskt resultat vid omtest

Godkänt