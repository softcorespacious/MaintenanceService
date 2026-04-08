import { Component, OnInit, inject, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { FormsModule } from '@angular/forms';

import { MaintenanceStateService } from '../../services/maintenance-state.service';
import { HardwareService } from '../../services/hardware.service';
import { StatusBadgeComponent } from '../shared/status-badge/status-badge.component';
import { ConfirmDialogComponent } from '../shared/confirm-dialog/confirm-dialog.component';
import { HardwareItem } from '../../models/hardware-item.model';
import { LAB_NAMES, EQUIPMENT_TYPES, STATUSES, CONDITIONS } from '../../constants/maintenance.constants';

@Component({
  selector: 'app-hardware-list',
  standalone: true,
  imports: [
    CommonModule, MatTableModule, MatButtonModule, MatIconModule, MatSelectModule,
    MatFormFieldModule, MatDialogModule, MatSnackBarModule, MatProgressSpinnerModule,
    FormsModule, StatusBadgeComponent
  ],
  template: `
    <div class="list-container">
      <div class="header-actions">
        <h1>Hardware Inventory</h1>
        <button mat-raised-button color="primary" (click)="addNew()">
          <mat-icon>add</mat-icon> Add New Hardware
        </button>
      </div>

      <div class="filter-bar">
        <mat-form-field appearance="outline">
          <mat-label>Lab Name</mat-label>
          <mat-select [(ngModel)]="filters.labName" (selectionChange)="onFilterChange()">
            <mat-option [value]="undefined">All Labs</mat-option>
            <mat-option *ngFor="let lab of labOptions" [value]="lab">{{ lab }}</mat-option>
          </mat-select>
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Type</mat-label>
          <mat-select [(ngModel)]="filters.equipmentType" (selectionChange)="onFilterChange()">
            <mat-option [value]="undefined">All Types</mat-option>
            <mat-option *ngFor="let type of typeOptions" [value]="type">{{ type }}</mat-option>
          </mat-select>
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Status</mat-label>
          <mat-select [(ngModel)]="filters.status" (selectionChange)="onFilterChange()">
            <mat-option [value]="undefined">All Statuses</mat-option>
            <mat-option *ngFor="let status of statusOptions" [value]="status">{{ status }}</mat-option>
          </mat-select>
        </mat-form-field>
      </div>

      <div class="table-overlay" *ngIf="state.loading()">
        <mat-spinner diameter="40"></mat-spinner>
      </div>

      <table mat-table [dataSource]="state.hardwareList()" class="mat-elevation-z2">
        <ng-container matColumnDef="equipmentId">
          <th mat-header-cell *matHeaderCellDef> Equipment ID </th>
          <td mat-cell *matCellDef="let element"> {{element.equipmentId}} </td>
        </ng-container>

        <ng-container matColumnDef="equipmentType">
          <th mat-header-cell *matHeaderCellDef> Type </th>
          <td mat-cell *matCellDef="let element"> {{element.equipmentType}} </td>
        </ng-container>

        <ng-container matColumnDef="labName">
          <th mat-header-cell *matHeaderCellDef> Lab </th>
          <td mat-cell *matCellDef="let element"> {{element.labName}} </td>
        </ng-container>

        <ng-container matColumnDef="brand">
          <th mat-header-cell *matHeaderCellDef> Brand </th>
          <td mat-cell *matCellDef="let element"> {{element.brand || 'N/A'}} </td>
        </ng-container>

        <ng-container matColumnDef="condition">
          <th mat-header-cell *matHeaderCellDef> Condition </th>
          <td mat-cell *matCellDef="let element">
            <mat-form-field appearance="fill" class="inline-select">
              <mat-select [value]="element.condition" (selectionChange)="updateCondition(element.id, $event.value)">
                <mat-option *ngFor="let cond of conditionOptions" [value]="cond">{{ cond }}</mat-option>
              </mat-select>
            </mat-form-field>
          </td>
        </ng-container>

        <ng-container matColumnDef="warrantyExpiry">
          <th mat-header-cell *matHeaderCellDef> Warranty Expiry </th>
          <td mat-cell *matCellDef="let element"> {{element.warrantyExpiry | date}} </td>
        </ng-container>

        <ng-container matColumnDef="status">
          <th mat-header-cell *matHeaderCellDef> Status </th>
          <td mat-cell *matCellDef="let element">
            <app-status-badge [status]="element.status"></app-status-badge>
          </td>
        </ng-container>

        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef> Actions </th>
          <td mat-cell *matCellDef="let element">
            <button mat-icon-button color="primary" (click)="edit(element.id)">
              <mat-icon>edit</mat-icon>
            </button>
            <button mat-icon-button color="warn" (click)="delete(element.id)">
              <mat-icon>delete</mat-icon>
            </button>
          </td>
        </ng-container>

        <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
        <tr mat-row *matRowDef="let row; columns: displayedColumns;"></tr>
      </table>
    </div>
  `,
  styles: [`
    .list-container { position: relative; }
    .header-actions { display: flex; justify-content: space-between; align-items: center; margin-bottom: 2rem; }
    .header-actions h1 { margin: 0; }
    .filter-bar { display: flex; gap: 1rem; margin-bottom: 1.5rem; }
    table { width: 100%; border-radius: 8px; overflow: hidden; }
    .table-overlay { position: absolute; top: 0; left: 0; right: 0; bottom: 0; background: rgba(255,255,255,0.7); display: flex; justify-content: center; align-items: center; z-index: 10; }
    .inline-select { width: 120px; font-size: 0.85rem; }
    ::ng-deep .inline-select .mat-mdc-text-field-wrapper { padding: 4px 8px; }
  `]
})
export class HardwareListComponent implements OnInit {
  state = inject(MaintenanceStateService);
  hardwareService = inject(HardwareService);
  router = inject(Router);
  dialog = inject(MatDialog);
  snackBar = inject(MatSnackBar);

  displayedColumns: string[] = ['equipmentId', 'equipmentType', 'labName', 'brand', 'condition', 'warrantyExpiry', 'status', 'actions'];
  
  // Constants from backend
  labOptions = LAB_NAMES;
  typeOptions = EQUIPMENT_TYPES;
  statusOptions = STATUSES;
  conditionOptions = CONDITIONS;

  filters: { labName?: string, equipmentType?: string, status?: string } = {};

  constructor() {
    // React to global error state
    effect(() => {
      const error = this.state.error();
      if (error) {
        this.snackBar.open(error, 'Close', { duration: 5000 });
        this.state.clearError();
      }
    });
  }

  ngOnInit(): void {
    this.onFilterChange();
  }

  onFilterChange(): void {
    this.state.loadHardware(this.filters);
  }

  addNew(): void {
    this.router.navigate(['/maintenance/hardware/new']);
  }

  edit(id: string): void {
    this.router.navigate(['/maintenance/hardware', id]);
  }

  delete(id: string): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Delete Hardware', message: 'Are you sure you want to delete this equipment? This action cannot be undone.' }
    });

    dialogRef.afterClosed().subscribe((confirmed: boolean) => {
      if (confirmed) {
        this.hardwareService.delete(id).subscribe({
          next: () => {
            this.snackBar.open('Hardware deleted successfully.', 'OK', { duration: 3000 });
            this.onFilterChange();
          },
          error: (err: any) => {}
        });
      }
    });
  }

  updateCondition(id: string, condition: string): void {
    this.hardwareService.updateCondition(id, condition).subscribe({
      next: () => {
        this.snackBar.open('Condition updated.', 'OK', { duration: 2000 });
        this.onFilterChange();
      },
      error: (err: any) => {}
    });
  }
}
