import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface StockMovementItem {
    transactionType: string;
    quantityChange: number;
    beforeQuantity: number;
    afterQuantity: number;
    sourceReferenceId: string;
    sourceSystem: string;
    reason?: string;
    createdAt: string;
    createdBy: string;
}

export interface StockSummary {
    totalInflow: number;
    totalOutflow: number;
    netChange: number;
    openingStock: number;
    closingStock: number;
}

@Injectable({
    providedIn: 'root',
})
export class ReportingService {
    private baseUrl = `${environment.apiUrl}/inventory`;

    constructor(private http: HttpClient) { }

    getMovementReport(
        productId: string,
        locationId: string,
        from: string,
        to: string
    ): Observable<StockMovementItem[]> {
        return this.http.get<StockMovementItem[]>(`${this.baseUrl}/report/movement`, {
            params: { productId, locationId, from, to },
        });
    }

    getSummaryReport(
        productId: string,
        locationId: string,
        from: string,
        to: string
    ): Observable<StockSummary> {
        return this.http.get<StockSummary>(`${this.baseUrl}/report/summary`, {
            params: { productId, locationId, from, to },
        });
    }
}
