import { useCallback, useEffect, useState } from "react";
import { MapContainer, TileLayer, Marker, useMapEvents } from "react-leaflet";
import L from "leaflet";
import type { LeafletMouseEvent } from "leaflet";
import "leaflet/dist/leaflet.css";
import type { WeatherData } from "./Models/WeatherDataModel";

const markerIcon = new L.Icon({
  iconUrl: "https://unpkg.com/leaflet@1.7/dist/images/marker-icon.png",
  iconSize: [25, 41],
  iconAnchor: [12, 41],
});

export default function WeatherMap() {
  const [position, setPosition] = useState<[number, number]>([42.6977, 23.3219]); // Default Coordinates for Sofia
  const [weather, setWeather] = useState<WeatherData | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const apiBaseUrl = import.meta.env.VITE_API_BASE_URL;

  const fetchWeather = useCallback(async (lat: number, lon: number) => {
  try {
    setLoading(true);
    setError(null);

    const res = await fetch(`${apiBaseUrl}/weather?lat=${lat}&lon=${lon}`);

    if (!res.ok) {
       if (res.status === 400) {
          throw new Error("Invalid coordinates. Please select a valid location on the map.");
        } else if (res.status === 502) {
          throw new Error("Server error: could not fetch weather data from OpenWeather.");
        } else {
          throw new Error(`Unexpected API error (${res.status})`);
        }
      }

    const data: WeatherData = await res.json();
      setWeather(data);
    } catch (err: unknown) {
      if (err instanceof Error) setError(err.message);
      else setError(String(err));
      setWeather(null);
    } finally {
      setLoading(false);
    }
  }, [apiBaseUrl]);

  useEffect(() => {
    if (navigator.geolocation) {
      navigator.geolocation.getCurrentPosition(
        (pos) => {
          const { latitude, longitude } = pos.coords;
          setPosition([latitude, longitude]);
          fetchWeather(latitude, longitude);
        },
        () => fetchWeather(...position) // fallback
      );
    } else {
      fetchWeather(...position);
    }
  }, [fetchWeather, position]);

  // Marker click handler
  function LocationMarker() {
    useMapEvents({
      click(e: LeafletMouseEvent) {
        setPosition([e.latlng.lat, e.latlng.lng]);
        fetchWeather(e.latlng.lat, e.latlng.lng);
      },
    });
    return <Marker position={position} icon={markerIcon} />;
  }

  return (
    <div className="flex flex-col items-center p-4">
      <h1 className="text-2xl font-bold mb-4">🌤️ Weather Viewer</h1>

      <MapContainer center={position} zoom={8} style={{ height: "400px", width: "100%" }}>
        <TileLayer
          attribution='&copy; <a href="https://www.openstreetmap.org/">OpenStreetMap</a>'
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
        />
        <LocationMarker />
      </MapContainer>

      <div className="mt-4 p-4 w-full max-w-md bg-gray-50 shadow rounded-lg text-center">
        {loading && (
          <div className="flex justify-center my-2">
            <div className="w-8 h-8 border-4 border-blue-400 border-dashed rounded-full animate-spin"></div>
          </div>
        )}

        {error && (
          <div className="text-red-600 font-semibold my-2">⚠️ {error}</div>
        )}

        {weather && !error && (
          <div className="transition-all duration-200 ease-in-out">
            <h2 className="text-xl font-semibold mb-2">📍 {weather.city}</h2>
            <p>🕒 Timezone: {weather.timezone} - {weather.timezoneOffset}</p>
            <p>🌡️ Temp: {weather.temperature}°C</p>
            <p>💧 Humidity: {weather.humidity}%</p>
            <p>💨 Wind: {weather.windSpeed} m/s</p>
            <p>{weather.description}</p>
            {weather.icon && (
              <img
                src={`https://openweathermap.org/img/wn/${weather.icon}@2x.png`}
                alt={weather.description}
                className="mx-auto"
              />
            )}
          </div>
        )}
      </div>
    </div>
  );
}
