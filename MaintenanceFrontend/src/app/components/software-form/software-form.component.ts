import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl, ValidationErrors } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { SoftwareService } from '../../services/software.service';
import { SoftwareItem, CreateSoftwareDto, UpdateSoftwareDto } from '../../models/software-item.model';
import { LAB_NAMES } from '../../constants/maintenance.constants';

@Component({
  selector: 'app-software-form',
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
        <h1>{{ isEditMode ? 'Edit' : 'New' }} Software</h1>
      </div>

      <div class="loading-overlay" *ngIf="loading">
        <mat-spinner diameter="40"></mat-spinner>
      </div>

      <form [formGroup]="form" (ngSubmit)="submit()" class="mat-elevation-z2">
        <mat-form-field appearance="outline" class="full-width">
          <mat-label>Software Name</mat-label>
          <input matInput formControlName="softwareName">
          <mat-error *ngIf="form.get('softwareName')?.hasError('required')">Required</mat-error>
        </mat-form-field>

        <div class="form-row">
          <mat-form-field appearance="outline" class="flex-1">
            <mat-label>Lab Name</mat-label>
            <mat-select formControlName="labName">
              <mat-option *ngFor="let lab of labOptions" [value]="lab">{{ lab }}</mat-option>
            </mat-select>
            <mat-error *ngIf="form.get('labName')?.hasError('required')">Required</mat-error>
          </mat-form-field>

          <mat-form-field appearance="outline" class="flex-1">
            <mat-label>Version</mat-label>
            <input matInput formControlName="version">
            <mat-error *ngIf="form.get('version')?.hasError('required')">Required</mat-error>
          </mat-form-field>
        </div>

        <mat-form-field appearance="outline" class="full-width">
          <mat-label>License Key</mat-label>
          <input matInput formControlName="licenseKey">
          <mat-error *ngIf="form.get('licenseKey')?.hasError('required')">Required</mat-error>
        </mat-form-field>

        <div class="form-row">
          <mat-form-field appearance="outline" class="flex-1">
            <mat-label>Installation Date</mat-label>
            <input matInput [matDatepicker]="installPicker" formControlName="installationDate">
            <mat-datepicker-toggle matIconSuffix [for]="installPicker"></mat-datepicker-toggle>
            <mat-datepicker #installPicker></mat-datepicker>
            <mat-error *ngIf="form.get('installationDate')?.hasError('required')">Required</mat-error>
          </mat-form-field>

          <mat-form-field appearance="outline" class="flex-1">
            <mat-label>Expiry Date</mat-label>
            <input matInput [matDatepicker]="expiryPicker" formControlName="expiryDate">
            <mat-datepicker-toggle matIconSuffix [for]="expiryPicker"></mat-datepicker-toggle>
            <mat-datepicker #expiryPicker></mat-datepicker>
            <mat-error *ngIf="form.get('expiryDate')?.hasError('required')">Required</mat-error>
            <mat-error *ngIf="form.hasError('dateRange')">Expiry date must be after installation date</mat-error>
          </mat-form-field>
        </div>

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
    .full-width { width: 100%; }
    .form-actions { display: flex; justify-content: flex-end; gap: 1rem; margin-top: 2rem; }
    .loading-overlay { position: absolute; top: 0; left: 0; right: 0; bottom: 0; background: rgba(255,255,255,0.7); display: flex; justify-content: center; align-items: center; z-index: 10; border-radius: 8px; }
  `]
})
export class SoftwareFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private softwareService = inject(SoftwareService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);

  form: FormGroup = this.fb.group({
    softwareName: ['', Validators.required],
    labName: ['', Validators.required],
    version: ['', Validators.required],
    licenseKey: ['', Validators.required],
    installationDate: [null, Validators.required],
    expiryDate: [null, Validators.required]
  }, { validators: this.dateRangeValidator });

  isEditMode = false;
  itemId?: string;
  loading = false;
  labOptions = LAB_NAMES;

  ngOnInit(): void {
    this.itemId = this.route.snapshot.params['id'];
    if (this.itemId) {
      this.isEditMode = true;
      this.loadItem(this.itemId);
    }
  }

  dateRangeValidator(control: AbstractControl): ValidationErrors | null {
    const install = control.get('installationDate')?.value;
    const expiry = control.get('expiryDate')?.value;
    if (install && expiry && new Date(expiry) <= new Date(install)) {
      return { dateRange: true };
    }
    return null;
  }

  loadItem(id: string): void {
    this.loading = true;
    this.softwareService.getById(id).subscribe({
      next: (item: SoftwareItem) => {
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
      this.softwareService.update(this.itemId, val as UpdateSoftwareDto).subscribe({
        next: () => this.onSuccess('updated'),
        error: () => (this.loading = false)
      });
    } else {
      this.softwareService.create(val as CreateSoftwareDto).subscribe({
        next: () => this.onSuccess('created'),
        error: () => (this.loading = false)
      });
    }
  }

  onSuccess(action: string): void {
    this.snackBar.open(`Software ${action} successfully.`, 'OK', { duration: 3000 });
    this.router.navigate(['/maintenance/software']);
  }

  cancel(): void {
    this.router.navigate(['/maintenance/software']);
  }
}
