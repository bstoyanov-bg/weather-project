import { Component } from '@angular/core';
import { WeatherMapComponent } from './weather-map/weather-map';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [WeatherMapComponent],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App {
}
