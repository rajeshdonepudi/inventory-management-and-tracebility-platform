import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface SupplierDto {
    id: string;
    name: string;
    contactEmail?: string;
    phone?: string;
    address?: string;
    isActive: boolean;
    createdAt: string;
}

export interface CreateSupplierRequest {
    name: string;
    contactEmail?: string;
    phone?: string;
    address?: string;
}

export interface PurchaseOrderLineDto {
    id: string;
    productId: string;
    productName: string;
    sku: string;
    locationId: string;
    locationName: string;
    orderedQuantity: number;
    receivedQuantity: number;
    unitCost: number;
    notes?: string;
}

export interface PurchaseOrderDto {
    id: string;
    supplierId: string;
    supplierName: string;
    status: 'Draft' | 'Confirmed' | 'Received' | 'Cancelled';
    expectedDeliveryDate?: string;
    notes?: string;
    createdAt: string;
    createdBy: string;
    lines: PurchaseOrderLineDto[];
}

export interface CreatePurchaseOrderLineRequest {
    productId: string;
    locationId: string;
    orderedQuantity: number;
    unitCost: number;
    notes?: string;
}

export interface CreatePurchaseOrderRequest {
    supplierId: string;
    expectedDeliveryDate?: string;
    notes?: string;
    lines: CreatePurchaseOrderLineRequest[];
}

@Injectable({ providedIn: 'root' })
export class PurchaseOrderService {
    private readonly baseUrl = `${environment.apiUrl}`;

    constructor(private http: HttpClient) { }

    // Suppliers
    getSuppliers(): Observable<SupplierDto[]> {
        return this.http.get<SupplierDto[]>(`${this.baseUrl}/suppliers`);
    }

    createSupplier(req: CreateSupplierRequest): Observable<{ id: string; message: string }> {
        return this.http.post<any>(`${this.baseUrl}/suppliers`, req);
    }

    // Purchase Orders
    getPurchaseOrders(): Observable<PurchaseOrderDto[]> {
        return this.http.get<PurchaseOrderDto[]>(`${this.baseUrl}/purchase-orders`);
    }

    createPurchaseOrder(req: CreatePurchaseOrderRequest): Observable<{ id: string; message: string }> {
        return this.http.post<any>(`${this.baseUrl}/purchase-orders`, req);
    }

    receivePurchaseOrder(id: string): Observable<{ success: boolean; message: string }> {
        return this.http.post<any>(`${this.baseUrl}/purchase-orders/${id}/receive`, {});
    }

    triggerAutoReorder(): Observable<{ purchaseOrdersCreated: number, itemsReordered: number, messages: string[] }> {
        return this.http.post<any>(`${this.baseUrl}/purchase-orders/auto-reorder`, {});
    }
}
