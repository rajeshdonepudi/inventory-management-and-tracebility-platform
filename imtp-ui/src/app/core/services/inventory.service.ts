import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface GlobalMetricsDto {
  totalProducts: number;
  totalLocations: number;
  totalStockUnits: number;
  lowStockItems: number;
}

export interface InventoryForecastDto {
  currentQuantity: number;
  averageDailyConsumption: number;
  daysOfSupply: number;
  estimatedStockoutDate: string | null;
}

export interface AddStockRequest {
  productId: string;
  locationId: string;
  quantity: number;
  sourceReferenceId: string;
  sourceSystem: string;
  correlationId?: string;
  lotNumber?: string;
  serialNumber?: string;
  expiryDate?: string;
  manufactureDate?: string;
}

export interface DeductStockRequest {
  productId: string;
  locationId: string;
  quantity: number;
  sourceReferenceId: string;
  sourceSystem: string;
  correlationId?: string;
  lotNumber?: string;
}

export interface InventoryLotDto {
  id: string;
  inventoryItemId: string;
  lotNumber?: string;
  serialNumber?: string;
  quantity: number;
  expiryDate?: string;
  manufactureDate?: string;
}

export interface ReserveStockRequest {
  productId: string;
  locationId: string;
  quantity: number;
  sourceReferenceId: string;
  sourceSystem: string;
  correlationId?: string;
  rowVersion?: string;
}

export interface ReleaseReservationRequest {
  productId: string;
  locationId: string;
  quantity: number;
  sourceReferenceId: string;
  sourceSystem: string;
  correlationId?: string;
}

export interface TransferStockRequest {
  productId: string;
  sourceLocationId: string;
  destinationLocationId: string;
  quantity: number;
  reason?: string;
}

export interface TransferStockResponse {
  success: boolean;
  message: string;
  sourceTransactionId: string;
  destinationTransactionId: string;
}

export interface BulkImportItem {
  productId: string;
  locationId: string;
  quantity: number;
  operation: number;
}

export interface BulkImportRequest {
  batchReferenceId: string;
  sourceSystem: string;
  correlationId?: string;
  items: BulkImportItem[];
}

export interface InventoryResult {
  availableQuantity: number;
  reservedQuantity: number;
  rowVersion?: string;
}

export interface HistoricalInventoryResult {
  productId: string;
  locationId: string;
  requestedDate: string;
  historicalAvailableQuantity: number;
  totalNetInflowPriorToDate: number;
  totalNetOutflowPriorToDate: number;
}

export interface LowStockAlertDto {
  productId: string;
  productName: string;
  sku: string;
  locationId: string;
  locationName: string;
  locationCode: string;
  availableQuantity: number;
  threshold: number;
}

export interface ProductDto {
  id: string;
  name: string;
  sku: string;
  barcode?: string;
  isActive: boolean;
}

export interface LocationDto {
  id: string;
  name: string;
  code: string;
}

export interface CreateProductRequest {
  name: string;
  sku: string;
  barcode?: string;
}

export interface CreateLocationRequest {
  name: string;
  code: string;
}

@Injectable({
  providedIn: 'root',
})
export class InventoryService {
  private baseUrl = `${environment.apiUrl}/inventory`;
  private productsUrl = `${environment.apiUrl}/products`;
  private locationsUrl = `${environment.apiUrl}/locations`;

  constructor(private http: HttpClient) { }

  getInventory(productId: string, locationId: string): Observable<InventoryResult> {
    return this.http.get<InventoryResult>(`${this.baseUrl}/${productId}/${locationId}`);
  }

  getLots(productId: string, locationId: string): Observable<InventoryLotDto[]> {
    return this.http.get<InventoryLotDto[]>(`${this.baseUrl}/${productId}/${locationId}/lots`);
  }

  addStock(req: AddStockRequest): Observable<{ success: boolean; newAvailableQuantity: number }> {
    return this.http.post<any>(`${this.baseUrl}/add`, req);
  }

  reserveStock(req: ReserveStockRequest): Observable<{ success: boolean; newAvailableQuantity: number }> {
    return this.http.post<any>(`${this.baseUrl}/reserve`, req);
  }

  releaseReservation(req: ReserveStockRequest): Observable<{ success: boolean; newAvailableQuantity: number }> {
    return this.http.post<any>(`${this.baseUrl}/release`, req);
  }

  fulfillReservation(req: ReserveStockRequest): Observable<{ success: boolean; newAvailableQuantity: number }> {
    return this.http.post<any>(`${this.baseUrl}/fulfill`, req);
  }

  deductStock(req: DeductStockRequest): Observable<{ success: boolean; newAvailableQuantity: number }> {
    return this.http.post<any>(`${this.baseUrl}/deduct`, req);
  }

  bulkImport(req: BulkImportRequest): Observable<{ success: boolean }> {
    return this.http.post<any>(`${this.baseUrl}/bulk-import`, req);
  }

  getMovement(productId: string, locationId: string, from: string, to: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/report/movement`, {
      params: { productId, locationId, from, to },
    });
  }

  getSummary(productId: string, locationId: string, from: string, to: string): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/report/summary`, {
      params: { productId, locationId, from, to },
    });
  }

  getHistoricalInventory(productId: string, locationId: string, date: string): Observable<HistoricalInventoryResult> {
    return this.http.get<HistoricalInventoryResult>(`${this.baseUrl}/history`, {
      params: { productId, locationId, date },
    });
  }

  // ── Products ──────────────────────────────────────────────────
  getProducts(): Observable<ProductDto[]> {
    return this.http.get<ProductDto[]>(this.productsUrl);
  }

  getProductByBarcode(barcode: string): Observable<ProductDto> {
    return this.http.get<ProductDto>(`${this.productsUrl}/barcode/${barcode}`);
  }

  createProduct(req: CreateProductRequest): Observable<{ id: string; message: string }> {
    return this.http.post<any>(this.productsUrl, req);
  }

  deleteProduct(id: string): Observable<{ message: string }> {
    return this.http.delete<any>(`${this.productsUrl}/${id}`);
  }

  bulkDeleteProducts(ids: string[]): Observable<{ message: string }> {
    return this.http.post<any>(`${this.productsUrl}/delete-bulk`, ids);
  }

  // ── Locations ─────────────────────────────────────────────────
  getLocations(): Observable<LocationDto[]> {
    return this.http.get<LocationDto[]>(this.locationsUrl);
  }

  createLocation(req: CreateLocationRequest): Observable<{ id: string; message: string }> {
    return this.http.post<any>(this.locationsUrl, req);
  }

  // ── Stock Transfer ────────────────────────────────────
  transferStock(req: TransferStockRequest): Observable<TransferStockResponse> {
    return this.http.post<TransferStockResponse>(`${this.baseUrl}/transfer`, req);
  }

  // ── Low Stock Alerts ──────────────────────────────────────────
  getLowStockAlerts(threshold = 10): Observable<LowStockAlertDto[]> {
    return this.http.get<LowStockAlertDto[]>(`${this.baseUrl}/alerts/low-stock`, {
      params: { threshold: threshold.toString() }
    });
  }

  // ── Insights & Forecasting ────────────────────────────────────
  getGlobalMetrics(): Observable<GlobalMetricsDto> {
    return this.http.get<GlobalMetricsDto>(`${this.baseUrl}/metrics/global`);
  }

  getForecast(productId: string, locationId: string, historyDays = 30): Observable<InventoryForecastDto> {
    return this.http.get<InventoryForecastDto>(`${this.baseUrl}/report/forecast`, {
      params: { productId, locationId, historyDays: historyDays.toString() }
    });
  }

  // ── Financial Valuation ───────────────────────────────────────
  getValuation(): Observable<InventoryValuationDto> {
    return this.http.get<InventoryValuationDto>(`${this.baseUrl}/valuation`);
  }
}

export interface InventoryValuationLineDto {
  productId: string;
  productName: string;
  sku: string;
  locationId: string;
  locationName: string;
  availableQuantity: number;
  averageUnitCost: number;
  totalValue: number;
}

export interface InventoryValuationDto {
  grandTotalValue: number;
  totalSkus: number;
  totalUnits: number;
  lines: InventoryValuationLineDto[];
}
