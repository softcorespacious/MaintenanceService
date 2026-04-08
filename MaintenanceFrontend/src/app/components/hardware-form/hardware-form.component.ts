import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { HardwareService } from '../../services/hardware.service';
import { MaintenanceStateService } from '../../services/maintenance-state.service';
import { HardwareItem, CreateHardwareDto, UpdateHardwareDto } from '../../models/hardware-item.model';
import { LAB_NAMES, EQUIPMENT_TYPES, CONDITIONS } from '../../constants/maintenance.constants';

@Component({
  selector: 'app-hardware-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule,
    MatSelectModule, MatDatepickerModule, MatButtonModule, MatSnackBarModule,
    MatIconModule, MatProgressSpinnerModule
  ],
  template: `
    <div class="form-container">
      <div class="form-header">
        <button mat-icon-button (click)="cancel()">
          <mat-icon>arrow_back</mat-icon>
        </button>
        <h1>{{ isEditMode ? 'Edit' : 'New' }} Hardware</h1>
      </div>

      <div class="loading-overlay" *ngIf="loading">
        <mat-spinner diameter="40"></mat-spinner>
      </div>

      <form [formGroup]="form" (ngSubmit)="submit()" class="mat-elevation-z2">
        <div class="form-row">
          <mat-form-field appearance="outline" class="flex-2">
            <mat-label>Equipment ID</mat-label>
            <input matInput formControlName="equipmentId" placeholder="e.g., PC-LAB-A-01">
            <mat-error *ngIf="form.get('equipmentId')?.hasError('required')">Required</mat-error>
          </mat-form-field>

          <mat-form-field appearance="outline" class="flex-1">
            <mat-label>Type</mat-label>
            <mat-select formControlName="equipmentType">
              <mat-option *ngFor="let type of typeOptions" [value]="type">{{ type }}</mat-option>
            </mat-select>
            <mat-error *ngIf="form.get('equipmentType')?.hasError('required')">Required</mat-error>
          </mat-form-field>
        </div>

        <div class="form-row">
          <mat-form-field appearance="outline" class="flex-1">
            <mat-label>Lab Name</mat-label>
            <mat-select formControlName="labName">
              <mat-option *ngFor="let lab of labOptions" [value]="lab">{{ lab }}</mat-option>
            </mat-select>
            <mat-error *ngIf="form.get('labName')?.hasError('required')">Required</mat-error>
          </mat-form-field>

          <mat-form-field appearance="outline" class="flex-1">
            <mat-label>Brand</mat-label>
            <input matInput formControlName="brand">
            <mat-error *ngIf="form.get('brand')?.hasError('required')">Required</mat-error>
          </mat-form-field>
        </div>

        <div class="form-row">
          <mat-form-field appearance="outline" class="flex-1">
            <mat-label>Purchase Date</mat-label>
            <input matInput [matDatepicker]="purchasePicker" formControlName="purchaseDate">
            <mat-datepicker-toggle matIconSuffix [for]="purchasePicker"></mat-datepicker-toggle>
            <mat-datepicker #purchasePicker></mat-datepicker>
          </mat-form-field>

          <mat-form-field appearance="outline" class="flex-1">
            <mat-label>Warranty Expiry</mat-label>
            <input matInput [matDatepicker]="expiryPicker" formControlName="warrantyExpiry">
            <mat-datepicker-toggle matIconSuffix [for]="expiryPicker"></mat-datepicker-toggle>
            <mat-datepicker #expiryPicker></mat-datepicker>
            <mat-error *ngIf="form.get('warrantyExpiry')?.hasError('required')">Required</mat-error>
          </mat-form-field>
        </div>

        <mat-form-field appearance="outline" class="full-width">
          <mat-label>Condition</mat-label>
          <mat-select formControlName="condition">
            <mat-option *ngFor="let cond of conditionOptions" [value]="cond">{{ cond }}</mat-option>
          </mat-select>
        </mat-form-field>

        <div class="form-actions">
          <button mat-button type="button" (click)="cancel()">Cancel</button>
          <button mat-raised-button color="primary" type="submit" [disabled]="form.invalid || loading">
            {{ isEditMode ? 'Update' : 'Create' }}
          </button>
        </div>
      </form>
    </div>
  `,
  styles: [`
    .form-container { max-width: 800px; margin: 0 auto; position: relative; }
    .form-header { display: flex; align-items: center; gap: 1rem; margin-bottom: 2rem; }
    .form-header h1 { margin: 0; }
    form { background: white; padding: 2.5rem; border-radius: 8px; display: flex; flex-direction: column; gap: 1rem; }
    .form-row { display: flex; gap: 1.5rem; }
    .flex-1 { flex: 1; }
    .flex-2 { flex: 2; }
    .full-width { width: 100%; }
    .form-actions { display: flex; justify-content: flex-end; gap: 1rem; margin-top: 2rem; }
    .loading-overlay { position: absolute; top: 0; left: 0; right: 0; bottom: 0; background: rgba(255,255,255,0.7); display: flex; justify-content: center; align-items: center; z-index: 10; border-radius: 8px; }
  `]
})
export class HardwareFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private hardwareService = inject(HardwareService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);
  private state = inject(MaintenanceStateService);

  form: FormGroup = this.fb.group({
    equipmentId: ['', Validators.required],
    equipmentType: ['', Validators.required],
    labName: ['', Validators.required],
    brand: ['', Validators.required],
    purchaseDate: [null],
    warrantyExpiry: [null, Validators.required],
    condition: ['Good', Validators.required]
  });

  isEditMode = false;
  itemId?: string;
  loading = false;

  labOptions = LAB_NAMES;
  typeOptions = EQUIPMENT_TYPES;
  conditionOptions = CONDITIONS;

  constructor() {}

  ngOnInit(): void {
    this.itemId = this.route.snapshot.params['id'];
    if (this.itemId) {
      this.isEditMode = true;
      this.loadItem(this.itemId);
    }
  }

  loadItem(id: string): void {
    this.loading = true;
    this.hardwareService.getById(id).subscribe({
      next: (item: HardwareItem) => {
        this.form.patchValue(item);
        this.loading = false;
      },
      error: (err: any) => (this.loading = false)
    });
  }

  submit(): void {
    if (this.form.invalid) return;

    this.loading = true;
    const val = this.form.value;

    if (this.isEditMode && this.itemId) {
      this.hardwareService.update(this.itemId, val as UpdateHardwareDto).subscribe({
        next: () => this.onSuccess('updated'),
        error: () => (this.loading = false)
      });
    } else {
      this.hardwareService.create(val as CreateHardwareDto).subscribe({
        next: () => this.onSuccess('created'),
        error: () => (this.loading = false)
      });
    }
  }

  onSuccess(action: string): void {
    this.snackBar.open(`Hardware ${action} successfully.`, 'OK', { duration: 3000 });
    this.router.navigate(['/maintenance/hardware']);
  }

  cancel(): void {
    this.router.navigate(['/maintenance/hardware']);
  }
}
