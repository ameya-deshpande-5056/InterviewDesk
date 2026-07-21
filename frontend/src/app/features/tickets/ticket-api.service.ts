import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../../core/config/api-base-url';
import {
  AttachmentUploadResponse,
  PagedResult,
  ReferenceItem,
  SaveTicketRequest,
  TicketDetails,
  TicketListItem,
  TicketStatus,
  UpdateTicketRequest
} from './ticket.models';

@Injectable({ providedIn: 'root' })
export class TicketApiService {
  private readonly apiBaseUrl = inject(API_BASE_URL);
  private readonly http = inject(HttpClient);

  getPage(pageNumber: number, pageSize: number, status: TicketStatus | null): Observable<PagedResult<TicketListItem>> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    if (status !== null) {
      params = params.set('status', status);
    }

    return this.http.get<PagedResult<TicketListItem>>(`${this.apiBaseUrl}/tickets`, { params });
  }

  getById(id: string): Observable<TicketDetails> {
    return this.http.get<TicketDetails>(`${this.apiBaseUrl}/tickets/${id}`);
  }

  getCategories(): Observable<ReferenceItem[]> {
    return this.http.get<ReferenceItem[]>(`${this.apiBaseUrl}/reference-data/categories`);
  }

  create(request: SaveTicketRequest): Observable<TicketDetails> {
    return this.http.post<TicketDetails>(`${this.apiBaseUrl}/tickets`, request);
  }

  update(id: string, request: UpdateTicketRequest): Observable<TicketDetails> {
    return this.http.put<TicketDetails>(`${this.apiBaseUrl}/tickets/${id}`, request);
  }

  changeStatus(id: string, status: TicketStatus, rowVersion: string): Observable<TicketDetails> {
    return this.http.patch<TicketDetails>(`${this.apiBaseUrl}/tickets/${id}/status`, { status, rowVersion });
  }

  delete(id: string, rowVersion: string): Observable<void> {
    const params = new HttpParams().set('rowVersion', rowVersion);
    return this.http.delete<void>(`${this.apiBaseUrl}/tickets/${id}`, { params });
  }

  upload(id: string, file: File): Observable<AttachmentUploadResponse> {
    const body = new FormData();
    body.append('file', file);
    return this.http.post<AttachmentUploadResponse>(`${this.apiBaseUrl}/tickets/${id}/attachments`, body);
  }
}
