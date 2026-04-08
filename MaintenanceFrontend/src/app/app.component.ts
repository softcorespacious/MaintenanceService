import { Component } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    RouterOutlet, RouterLink, RouterLinkActive, CommonModule,
    MatSidenavModule, MatToolbarModule, MatListModule, MatIconModule, MatButtonModule
  ],
  template: `
    <mat-toolbar color="primary" class="app-toolbar">
      <button mat-icon-button (click)="sidenav.toggle()">
        <mat-icon>menu</mat-icon>
      </button>
      <span>e-Administration — Maintenance Module</span>
    </mat-toolbar>

    <mat-sidenav-container class="app-container">
      <mat-sidenav #sidenav mode="side" opened class="app-sidenav">
        <mat-nav-list>
          <div class="sidenav-header">
            <h3>Inventory Management</h3>
          </div>
          <a mat-list-item routerLink="/maintenance/hardware" routerLinkActive="active-link">
            <mat-icon matListItemIcon>computer</mat-icon>
            <span matListItemTitle>Hardware Inventory</span>
          </a>
          <a mat-list-item routerLink="/maintenance/software" routerLinkActive="active-link">
            <mat-icon matListItemIcon>history_edu</mat-icon>
            <span matListItemTitle>Software Inventory</span>
          </a>
        </mat-nav-list>
      </mat-sidenav>

      <mat-sidenav-content class="app-content">
        <div class="page-wrapper">
          <router-outlet></router-outlet>
        </div>
      </mat-sidenav-content>
    </mat-sidenav-container>
  `,
  styles: [`
    .app-container { height: calc(100vh - 64px); }
    .app-toolbar { position: relative; z-index: 10; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }
    .app-sidenav { width: 280px; background: #fcfcfc; border-right: 1px solid #e2e8f0; }
    .sidenav-header { padding: 1.5rem 1rem 0.5rem; }
    .sidenav-header h3 { margin: 0; font-size: 0.85rem; text-transform: uppercase; color: #64748b; letter-spacing: 0.05rem; }
    .active-link { background-color: #f1f5f9; color: #3b82f6 !important; border-left: 4px solid #3b82f6; }
    .app-content { background-color: #f8fafc; overflow-y: auto; }
    .page-wrapper { padding: 2rem; max-width: 1400px; margin: 0 auto; }
  `]
})
export class AppComponent {}
