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
import { SoftwareService } from '../../services/software.service';
import { StatusBadgeComponent } from '../shared/status-badge/status-badge.component';
import { ConfirmDialogComponent } from '../shared/confirm-dialog/confirm-dialog.component';
import { LAB_NAMES, STATUSES } from '../../constants/maintenance.constants';

@Component({
  selector: 'app-software-list',
  standalone: true,
  imports: [
    CommonModule, MatTableModule, MatButtonModule, MatIconModule, MatSelectModule,
    MatFormFieldModule, MatDialogModule, MatSnackBarModule, MatProgressSpinnerModule,
    FormsModule, StatusBadgeComponent
  ],
  template: `
    <div class="list-container">
      <div class="header-actions">
        <h1>Software Inventory</h1>
        <button mat-raised-button color="primary" (click)="addNew()">
          <mat-icon>add</mat-icon> Add New Software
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

      <table mat-table [dataSource]="state.softwareList()" class="mat-elevation-z2">
        <ng-container matColumnDef="softwareName">
          <th mat-header-cell *matHeaderCellDef> Software Name </th>
          <td mat-cell *matCellDef="let element"> {{element.softwareName}} </td>
        </ng-container>

        <ng-container matColumnDef="labName">
          <th mat-header-cell *matHeaderCellDef> Lab </th>
          <td mat-cell *matCellDef="let element"> {{element.labName}} </td>
        </ng-container>

        <ng-container matColumnDef="version">
          <th mat-header-cell *matHeaderCellDef> Version </th>
          <td mat-cell *matCellDef="let element"> {{element.version || 'N/A'}} </td>
        </ng-container>

        <ng-container matColumnDef="licenseKey">
          <th mat-header-cell *matHeaderCellDef> License Key </th>
          <td mat-cell *matCellDef="let element"> <code>{{element.licenseKey}}</code> </td>
        </ng-container>

        <ng-container matColumnDef="installationDate">
          <th mat-header-cell *matHeaderCellDef> Installed </th>
          <td mat-cell *matCellDef="let element"> {{element.installationDate | date}} </td>
        </ng-container>

        <ng-container matColumnDef="expiryDate">
          <th mat-header-cell *matHeaderCellDef> Expiry </th>
          <td mat-cell *matCellDef="let element"> {{element.expiryDate | date}} </td>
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
    code { font-family: monospace; background: #e2e8f0; padding: 2px 4px; border-radius: 4px; }
  `]
})
export class SoftwareListComponent implements OnInit {
  state = inject(MaintenanceStateService);
  softwareService = inject(SoftwareService);
  router = inject(Router);
  dialog = inject(MatDialog);
  snackBar = inject(MatSnackBar);

  displayedColumns: string[] = ['softwareName', 'labName', 'version', 'licenseKey', 'installationDate', 'expiryDate', 'status', 'actions'];
  
  labOptions = LAB_NAMES;
  statusOptions = STATUSES;

  filters: { labName?: string, status?: string } = {};

  constructor() {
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
    this.state.loadSoftware(this.filters);
  }

  addNew(): void {
    this.router.navigate(['/maintenance/software/new']);
  }

  edit(id: string): void {
    this.router.navigate(['/maintenance/software', id]);
  }

  delete(id: string): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Delete Software', message: 'Are you sure you want to delete this software license?' }
    });

    dialogRef.afterClosed().subscribe((confirmed: boolean | undefined) => {
      if (confirmed) {
        this.softwareService.delete(id).subscribe({
          next: () => {
            this.snackBar.open('Software deleted.', 'OK', { duration: 3000 });
            this.onFilterChange();
          },
          error: (err: any) => {}
        });
      }
    });
  }
}
