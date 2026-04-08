import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatChipsModule } from '@angular/material/chips';

@Component({
  selector: 'app-status-badge',
  standalone: true,
  imports: [CommonModule, MatChipsModule],
  template: `
    <mat-chip-row [style.background-color]="getColor()" style="color: white; font-weight: 500;">
      {{ status }}
    </mat-chip-row>
  `,
  styles: [`
    mat-chip-row {
      min-height: 24px;
      padding: 4px 12px;
    }
  `]
})
export class StatusBadgeComponent {
  @Input() status: string = '';

  getColor(): string {
    switch (this.status) {
      case 'Active': return '#22c55e'; // Green 500
      case 'Expiring Soon': return '#f59e0b'; // Amber 500
      case 'Expired': return '#ef4444'; // Red 500
      default: return '#94a3b8'; // Slate 400
    }
  }
}
