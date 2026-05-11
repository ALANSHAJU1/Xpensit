import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { Navbar } from './components/navbar/navbar';
import { Sidebar } from './components/sidebar/sidebar';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, Sidebar, CommonModule, Navbar],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {

  showLayout = true;
  isSidebarCollapsed = false;

  constructor(private router: Router) {

    this.router.events.subscribe(event => {
      if (event instanceof NavigationEnd) {

        const url = event.url.toLowerCase();

        // 🔥 Hide layout for ALL auth pages
        this.showLayout = !(
          url.includes('login') ||
          url.includes('signup') ||
          url.includes('forgot-password') ||
          url.includes('reset-password')
        );
      }
    });
  }

  toggleSidebar(state: boolean) {
    this.isSidebarCollapsed = state;
  }
}