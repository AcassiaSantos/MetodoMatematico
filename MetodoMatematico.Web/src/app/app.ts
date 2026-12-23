import { Component, signal } from '@angular/core';
import {
  Router,
  RouterLink,
  RouterOutlet,
  NavigationEnd
} from '@angular/router';
import { AvisosComponent } from './core/avisos.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, AvisosComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  isHome = signal(true);

  constructor(private router: Router) {
    this.router.events.subscribe(event => {
      if (event instanceof NavigationEnd) {
        const url = event.urlAfterRedirects.split(/[?#]/)[0];
        this.isHome.set(url === '/' || url === '');
      }
    });
  }
}