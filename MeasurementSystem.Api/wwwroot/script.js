const API_URLS = {
    insideTemperature: "YOUR_INSIDE_TEMP_GET_URL",
    outsideTemperature: "https://localhost:7287/api/measurements/outside/temperature",
    insideHumidity: "https://localhost:7287/api/measurements/inside/humidity"
};

async function fetchMeasurement(url, valueId, timeId, statusId, unit) {
    const valueElement = document.getElementById(valueId);
    const timeElement = document.getElementById(timeId);
    const statusElement = document.getElementById(statusId);

    try {
        const response = await fetch(url);

        if (response.status === 404) {
            valueElement.textContent = "-- " + unit;
            timeElement.textContent = "No measurement available";
            statusElement.textContent = "No data";
            return;
        }

        if (!response.ok) {
            throw new Error("API error: " + response.status);
        }

        const data = await response.json();

        if (data.value == null || data.timestamp == null) {
            throw new Error("Invalid measurement response");
        }

        valueElement.textContent = data.value + " " + unit;

        timeElement.textContent =
            "Last measured: " +
            new Date(data.timestamp).toLocaleString();

        statusElement.textContent = "Connected";
        statusElement.className = "text-success small";

    } catch (error) {
        valueElement.textContent = "-- " + unit;
        timeElement.textContent = "Measurement unavailable";
        statusElement.textContent = "API connection failed";
        statusElement.className = "text-danger small";

        console.error(error);
    }
}

function updateDashboard() {

    fetchMeasurement(
        API_URLS.insideTemperature,
        "insideTemp",
        "insideTempTime",
        "insideTempStatus",
        "°C"
    );

    fetchMeasurement(
        API_URLS.outsideTemperature,
        "outsideTemp",
        "outsideTempTime",
        "outsideTempStatus",
        "°C"
    );

    fetchMeasurement(
        API_URLS.insideHumidity,
        "insideHumidity",
        "insideHumidityTime",
        "insideHumidityStatus",
        "%"
    );
}

// Initial load
updateDashboard();

// Refresh every 10 seconds
setInterval(updateDashboard, 10000);

