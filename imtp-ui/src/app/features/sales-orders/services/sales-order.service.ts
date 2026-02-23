import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

export interface SalesOrderItemDto {
    productId: string;
    locationId: string;
    quantity: number;
    unitPrice?: number;
}

export interface CreateSalesOrderRequest {
    externalOrderId: string;
    customerId: string;
    items: SalesOrderItemDto[];
}

export interface SalesOrder {
    id: string;
    externalOrderId: string;
    customerId: string;
    status: number; // 1=Draft, 2=Reserved, 3=Fulfilled, 4=Cancelled
    createdAt: string;
    fulfilledAt: string | null;
    items: any[];
}

@Injectable({
    providedIn: 'root'
})
export class SalesOrderService {
    private baseUrl = `${environment.apiUrl}/salesorders`;

    constructor(private http: HttpClient) { }

    getOrders(): Observable<SalesOrder[]> {
        return this.http.get<SalesOrder[]>(this.baseUrl);
    }

    createOrder(request: CreateSalesOrderRequest): Observable<{ success: boolean; salesOrderId: string }> {
        return this.http.post<{ success: boolean; salesOrderId: string }>(this.baseUrl, request);
    }

    fulfillOrder(id: string): Observable<{ success: boolean }> {
        return this.http.post<{ success: boolean }>(`${this.baseUrl}/${id}/fulfill`, {});
    }
}
