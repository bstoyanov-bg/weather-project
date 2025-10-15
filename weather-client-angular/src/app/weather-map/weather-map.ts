import { Component, AfterViewInit, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import * as L from 'leaflet';
import 'leaflet/dist/leaflet.css';

const markerIcon = L.icon({
  iconUrl: 'https://unpkg.com/leaflet@1.7/dist/images/marker-icon.png',
  iconSize: [25, 41],
  iconAnchor: [12, 41]
});

@Component({
  selector: 'app-weather-map',
  standalone: true,
  templateUrl: './weather-map.html',
  styleUrls: ['./weather-map.css'],
})
export class WeatherMapComponent implements AfterViewInit {
  private map!: L.Map;
  private marker!: L.Marker;

  position = signal<[number, number]>([42.6977, 23.3219]); // Default Coordinates for Sofia
  weather = signal<WeatherData | null>(null);
  loading = signal(false);
  error = signal<string | null>(null);

  // Hardcoded the Url
  private apiBaseUrl = 'http://localhost:5000';

  constructor(private http: HttpClient) {}

  ngAfterViewInit(): void {
    this.initMap();
  }

  private initMap() {
    const [lat, lon] = this.position();
    this.map = L.map('map').setView([lat, lon], 8);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap',
    }).addTo(this.map);

    this.marker = L.marker([lat, lon], { icon: markerIcon }).addTo(this.map);

    // ✅ Клик на картата
    this.map.on('click', (e: L.LeafletMouseEvent) => {
      const { lat, lng } = e.latlng;
      this.marker.setLatLng([lat, lng]);
      this.position.set([lat, lng]);
      this.fetchWeather(lat, lng);
    });

    // ✅ Геолокация при старт
    if (navigator.geolocation) {
      navigator.geolocation.getCurrentPosition(
        (pos) => {
          const { latitude, longitude } = pos.coords;
          this.map.setView([latitude, longitude], 8);
          this.marker.setLatLng([latitude, longitude]);
          this.position.set([latitude, longitude]);
          this.fetchWeather(latitude, longitude);
        },
        () => this.fetchWeather(lat, lon) // fallback
      );
    } else {
      this.fetchWeather(lat, lon);
    }
  }

  private fetchWeather(lat: number, lon: number) {
    this.loading.set(true);
    this.error.set(null);

    this.http
      .get<WeatherData>(`${this.apiBaseUrl}/weather?lat=${lat}&lon=${lon}`)
      .subscribe({
        next: (data) => {
          this.weather.set(data);
          this.loading.set(false);
        },
        error: (err) => {
          if (err.status === 400) {
            this.error.set('⚠️ Invalid coordinates. Please select a valid location on the map.');
          } else {
            this.error.set(`⚠️ API error: ${err.status || err.message}`);
          }
          this.weather.set(null);
          this.loading.set(false);
        },
      });
  }
}