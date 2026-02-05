import { AfterViewInit, Component, Input } from '@angular/core';
import L from 'leaflet';

@Component({
  selector: 'app-map',
  standalone: true,
  imports: [],
  template: `<div id="map" style="height: 300px; border-radius: 10px;"></div>`,
  styleUrl: './map.component.css'
})
export class MapComponent implements AfterViewInit {
  private map!: L.Map;

  // You can pass latitude/longitude from your Address object
  @Input() lat: number = 25.2048; // Default Dubai Lat
  @Input() lng: number = 55.2708; // Default Dubai Lng

  ngAfterViewInit(): void {
    this.initMap();
  }


  private initMap(): void {
    this.map = L.map('map').setView([this.lat, this.lng], 13);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '© OpenStreetMap contributors'
    }).addTo(this.map);

    // Add a marker for the delivery point
    const icon = L.icon({
      iconUrl: 'assets/images/svg/location.svg', // Use your existing icon
      iconSize: [32, 32],
      iconAnchor: [16, 32]
    });

    L.marker([this.lat, this.lng], { icon }).addTo(this.map)
      .bindPopup('Your Delivery Location')
      .openPopup();
  }
}
