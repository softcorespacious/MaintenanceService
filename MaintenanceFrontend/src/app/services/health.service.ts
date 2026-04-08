import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class HealthService {
  private apiUrl = `${environment.apiBaseUrl}/api/maintenance/health`;

  constructor(private http: HttpClient) {}

  getHealth() {
    return this.http.get<{status: string, service: string, timestamp: string}>(this.apiUrl);
  }
}
