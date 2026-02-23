import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface CustomerDto {
    id: string;
    name: string;
    email?: string;
    phone?: string;
    address?: string;
    isActive: boolean;
    createdAt: string;
}

export interface SupplierDto {
    id: string;
    name: string;
    contactEmail?: string;
    phone?: string;
    address?: string;
    isActive: boolean;
    createdAt: string;
}

export interface CustomerScorecardDto {
    customerId: string;
    customerName: string;
    totalSalesOrders: number;
    completedOrders: number;
    lifetimeValue: number;
    lastOrderDate?: string;
}

export interface SupplierScorecardDto {
    supplierId: string;
    supplierName: string;
    totalPurchaseOrders: number;
    fulfilledOrders: number;
    activeDraftOrders: number;
    totalSpend: number;
    reliabilityScore: number;
}

@Injectable({ providedIn: 'root' })
export class CrmService {
    private readonly baseUrl = `${environment.apiUrl}/crm`;

    constructor(private http: HttpClient) { }

    getCustomers(): Observable<CustomerDto[]> {
        return this.http.get<CustomerDto[]>(`${this.baseUrl}/customers`);
    }

    createCustomer(req: Partial<CustomerDto>): Observable<CustomerDto> {
        return this.http.post<CustomerDto>(`${this.baseUrl}/customers`, req);
    }

    getCustomerScorecard(id: string): Observable<CustomerScorecardDto> {
        return this.http.get<CustomerScorecardDto>(`${this.baseUrl}/customers/${id}/scorecard`);
    }

    getSuppliers(): Observable<SupplierDto[]> {
        return this.http.get<SupplierDto[]>(`${this.baseUrl}/suppliers`);
    }

    createSupplier(req: Partial<SupplierDto>): Observable<SupplierDto> {
        return this.http.post<SupplierDto>(`${this.baseUrl}/suppliers`, req);
    }

    getSupplierScorecard(id: string): Observable<SupplierScorecardDto> {
        return this.http.get<SupplierScorecardDto>(`${this.baseUrl}/suppliers/${id}/scorecard`);
    }
}
