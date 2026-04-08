import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { SoftwareItem, CreateSoftwareDto, UpdateSoftwareDto } from '../models/software-item.model';

@Injectable({
  providedIn: 'root'
})
export class SoftwareService {
  private apiUrl = `${environment.apiBaseUrl}/api/software`;

  constructor(private http: HttpClient) {}

  getAll(labName?: string, status?: string): Observable<SoftwareItem[]> {
    let params = new HttpParams();
    if (labName) params = params.set('labName', labName);
    if (status) params = params.set('status', status);
    
    return this.http.get<SoftwareItem[]>(this.apiUrl, { params });
  }

  getById(id: string): Observable<SoftwareItem> {
    return this.http.get<SoftwareItem>(`${this.apiUrl}/${id}`);
  }

  create(dto: CreateSoftwareDto): Observable<SoftwareItem> {
    return this.http.post<SoftwareItem>(this.apiUrl, dto);
  }

  update(id: string, dto: UpdateSoftwareDto): Observable<SoftwareItem> {
    return this.http.put<SoftwareItem>(`${this.apiUrl}/${id}`, dto);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
