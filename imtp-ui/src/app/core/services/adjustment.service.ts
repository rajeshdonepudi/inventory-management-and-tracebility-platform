import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface CreateAdjustmentRequest {
    productId: string;
    locationId: string;
    quantity: number;
    reason: string;
    requestedBy: string;
}

export interface RejectAdjustmentRequest {
    rejectedBy: string;
    rejectionReason: string;
}

export interface AdjustmentResponse {
    adjustmentId: string;
}

@Injectable({
    providedIn: 'root',
})
export class AdjustmentService {
    private baseUrl = `${environment.apiUrl}/inventory`;

    constructor(private http: HttpClient) { }

    createAdjustment(req: CreateAdjustmentRequest): Observable<AdjustmentResponse> {
        return this.http.post<AdjustmentResponse>(`${this.baseUrl}/adjustment`, req);
    }

    approveAdjustment(id: string): Observable<{ success: boolean }> {
        return this.http.post<any>(`${this.baseUrl}/adjustment/${id}/approve`, {});
    }

    rejectAdjustment(id: string, req: RejectAdjustmentRequest): Observable<{ success: boolean }> {
        return this.http.post<any>(`${this.baseUrl}/adjustment/${id}/reject`, req);
    }
}
