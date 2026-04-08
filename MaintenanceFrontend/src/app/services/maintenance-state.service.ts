import { Injectable, signal, computed } from '@angular/core';
import { HardwareItem } from '../models/hardware-item.model';
import { SoftwareItem } from '../models/software-item.model';
import { HardwareService } from './hardware.service';
import { SoftwareService } from './software.service';
import { finalize } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class MaintenanceStateService {
  // Signals
  private _hardwareList = signal<HardwareItem[]>([]);
  private _softwareList = signal<SoftwareItem[]>([]);
  private _loading = signal<boolean>(false);
  private _error = signal<string | null>(null);

  // Public Signals (Read-only)
  hardwareList = computed(() => this._hardwareList());
  softwareList = computed(() => this._softwareList());
  loading = computed(() => this._loading());
  error = computed(() => this._error());

  constructor(
    private hardwareService: HardwareService,
    private softwareService: SoftwareService
  ) {}

  loadHardware(filters?: { labName?: string, status?: string, equipmentType?: string }) {
    this._loading.set(true);
    this.hardwareService.getAll(filters?.labName, filters?.status, filters?.equipmentType)
      .pipe(finalize(() => this._loading.set(false)))
      .subscribe({
        next: (items: HardwareItem[]) => this._hardwareList.set(items),
        error: (err: any) => {
          // Error handling is also covered by interceptor, but we can set it here if needed
          // The interceptor will set the global error signal
        }
      });
  }

  loadSoftware(filters?: { labName?: string, status?: string }) {
    this._loading.set(true);
    this.softwareService.getAll(filters?.labName, filters?.status)
      .pipe(finalize(() => this._loading.set(false)))
      .subscribe({
        next: (items: SoftwareItem[]) => this._softwareList.set(items),
        error: (err: any) => {}
      });
  }

  setError(message: string | null) {
    this._error.set(message);
  }

  clearError() {
    this._error.set(null);
  }
}
