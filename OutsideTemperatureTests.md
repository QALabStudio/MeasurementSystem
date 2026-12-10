# Testfall – OutsideTemperature

**Testare:** Amin Heidarpour
**Testdatum:** 2026-12-11
**Testverktyg:** Postman
**Branch:** feature/outside-temperature

## API-adress

https://localhost:7287/api/measurements/outside/temperature

---

## TC01 – Giltig temperaturmätning

### Syfte
Verifiera att en giltig utomhustemperatur accepteras,
lagras och kan hämtas från API:et med rätt värde,
mätenhet och tidpunkt.

### Förutsättningar
- API:et är startat.
- Postman är tillgängligt.
- Relay är avstängd.
- Ingen tidigare mätning finns lagrad.

### Testdata

```json
{
    "deviceId": "temp-outside-01",
    "type": "temperature",
    "location": "outside",
    "value": -5.5,
    "unit": "°C",
    "timestamp": "2026-12-04 08:15 +01:00"
}
```

### Genomförandesteg

1. Öppna Postman.
2. Välj HTTP-metoden POST.
3. Ange API-adressen.
4. Välj Body → raw → JSON.
5. Klistra in testdata.
6. Klicka på Send.
7. Kontrollera statuskoden.
8. Byt HTTP-metod till GET.
9. Välj Body → none.
10. Klicka på Send och kontrollera svaret.

### Förväntat resultat

- POST returnerar 200 OK.
- GET returnerar 200 OK.
- Temperaturmätningen har lagrats korrekt.
- Negativ temperatur accepteras.
- Värde, mätenhet och tidpunkt stämmer med testdata.

Förväntat GET-svar:

```json
{
    "deviceId": "temp-outside-01",
    "type": "temperature",
    "location": "outside",
    "value": -5.5,
    "unit": "°C",
    "timestamp": "2026-12-04T08:15:00+01:00"
}
```

### Faktiskt resultat

POST returnerade 200 OK.
GET returnerade 200 OK med temperaturvärdet -5.5 °C
och korrekt tidpunkt.
Mätningen lagrades och kunde hämtas från API:et.

### Teststatus

Godkänt

---

## TC02 – Ogiltig temperaturmätning

### Syfte
Verifiera att en temperaturmätning med felaktig
mätenhet avvisas och inte förändrar den senaste
giltiga mätningen.

### Förutsättningar
- API:et är startat.
- Postman är tillgängligt.
- Relay är avstängd.
- TC01 har genomförts och godkänts.
- Den giltiga mätningen på -5.5 °C finns lagrad.

### Testdata

```json
{
    "deviceId": "temp-outside-01",
    "type": "temperature",
    "location": "outside",
    "value": 20,
    "unit": "hPa",
    "timestamp": "2026-12-04 08:15 +01:00"
}
```

### Genomförandesteg

1. Öppna Postman.
2. Välj HTTP-metoden POST.
3. Ange API-adressen.
4. Välj Body → raw → JSON.
5. Klistra in testdata med felaktig mätenhet.
6. Klicka på Send.
7. Kontrollera statuskoden och felmeddelandet.
8. Byt HTTP-metod till GET.
9. Välj Body → none.
10. Klicka på Send och kontrollera att den tidigare
    giltiga mätningen finns kvar.

### Förväntat resultat

- POST returnerar 400 Bad Request.
- Ett begripligt felmeddelande visas.
- Den ogiltiga mätningen sparas inte.
- GET returnerar 200 OK.
- Den tidigare giltiga mätningen är oförändrad.

Förväntat GET-svar:

```json
{
    "deviceId": "temp-outside-01",
    "type": "temperature",
    "location": "outside",
    "value": -5.5,
    "unit": "°C",
    "timestamp": "2026-12-04T08:15:00+01:00"
}
```

### Faktiskt resultat

POST returnerade 400 Bad Request eftersom
mätenheten var felaktig.
GET returnerade 200 OK med den tidigare giltiga
mätningen på -5.5 °C.
Den ogiltiga mätningen förändrade inte lagringen.

### Teststatus

Godkänt