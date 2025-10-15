# 🌦️ Weather App

Full-stack demo app with .NET 8 backend and two frontends — React and Angular.

## Structure
- `/backend` — ASP.NET Core Web API
- `/frontend-react` — React + Vite + TypeScript
- `/frontend-angular` — Angular 20 + TypeScript

## 🔑 Configuration

Before running the backend, create a copy of the example file:
WeatherApi/appsettings.example.json
And then add your own API keys from OpenWeather
```json
"OpenWeather": {
  "ApiKey2.5": "YOUR_KEY_HERE",
  "ApiKey3.0": "YOUR_KEY_HERE"
}
```

## Setup

### Backend .NET
- cd backend
- dotnet run

### Frontend React
- cd frontend-react
- npm install
- npm run dev

### Frontend Angular
- cd frontend-angular
- npm install
- ng serve