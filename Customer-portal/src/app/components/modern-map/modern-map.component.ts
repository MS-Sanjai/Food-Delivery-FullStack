import { Component, AfterViewInit, Input } from '@angular/core';
import * as maplibregl from 'maplibre-gl';

@Component({
  selector: 'app-modern-map',
  standalone: true,
  template: `<div id="map" class="map-frame"></div>`,
  styles: [`.map-frame { height: 400px; width: 50%; border-radius: 15px; border: 1px solid #ddd; box-shadow: 0 4px 10px rgba(0,0,0,0.1); }`]
})
export class ModernMapComponent implements AfterViewInit {
  // Replace this with the key you get from MapTiler
  readonly MAPTILER_KEY = '3OFYoGlXb8oOZ53rCOmN';

  @Input() lat: number = 25.27845; // Default: Dubai
  @Input() lng: number = 55.34555;

  ngAfterViewInit() {
    const map = new maplibregl.Map({
      container: 'map',
      // Using the high-quality MapTiler Streets style
      style: `https://api.maptiler.com/maps/openstreetmap/style.json?key=3OFYoGlXb8oOZ53rCOmN`,
      center: [this.lng, this.lat], // Remember: Longitude first!
      zoom: 14
    });

    // Add professional navigation buttons
    map.addControl(new maplibregl.NavigationControl(), 'top-right');

    // Add a custom marker for the delivery/restaurant
    const marker = new maplibregl.Marker({ color: '#ff4d4d' })
      .setLngLat([this.lng, this.lat])
      .addTo(map);

    // Optional: Add a popup
    marker.setPopup(new maplibregl.Popup({ offset: 25 })
      .setHTML('<h6>Your Order is Here!</h6>'));
  }
}