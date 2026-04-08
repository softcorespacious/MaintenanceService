import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { HardwareItem, CreateHardwareDto, UpdateHardwareDto } from '../models/hardware-item.model';

@Injectable({
  providedIn: 'root'
})
export class HardwareService {
  private apiUrl = `${environment.apiBaseUrl}/api/hardware`;

  constructor(private http: HttpClient) {}

  getAll(labName?: string, status?: string, equipmentType?: string): Observable<HardwareItem[]> {
    let params = new HttpParams();
    if (labName) params = params.set('labName', labName);
    if (status) params = params.set('status', status);
    if (equipmentType) params = params.set('equipmentType', equipmentType);
    
    return this.http.get<HardwareItem[]>(this.apiUrl, { params });
  }

  getById(id: string): Observable<HardwareItem> {
    return this.http.get<HardwareItem>(`${this.apiUrl}/${id}`);
  }

  create(dto: CreateHardwareDto): Observable<HardwareItem> {
    return this.http.post<HardwareItem>(this.apiUrl, dto);
  }

  update(id: string, dto: UpdateHardwareDto): Observable<HardwareItem> {
    return this.http.put<HardwareItem>(`${this.apiUrl}/${id}`, dto);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  updateCondition(id: string, condition: string): Observable<HardwareItem> {
    return this.http.patch<HardwareItem>(`${this.apiUrl}/${id}/condition`, { condition });
  }
}
