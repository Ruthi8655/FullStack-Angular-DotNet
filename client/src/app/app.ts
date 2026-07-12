import { RouterOutlet } from '@angular/router';
import { NavbarComponent } from './components/navbar/navbar'; 
import { Component } from '@angular/core';
import { Router, NavigationEnd } from '@angular/router'; // ייבוא הראוטר
import { filter } from 'rxjs/operators';

@Component({ 
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, NavbarComponent],
  template: `
    <app-navbar></app-navbar>
    <div class="container mt-4">
      <router-outlet></router-outlet>
    </div>
  `
 })
export class AppComponent {
  showNavbar: boolean = true;

  constructor(private router: Router) {
    // מאזין לשינויי נתיב ומחביא את ה-Navbar אם אנחנו בדף הבית
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe((event: any) => {
      this.showNavbar = event.url !== '/' && event.url !== '';
    });
  }
}