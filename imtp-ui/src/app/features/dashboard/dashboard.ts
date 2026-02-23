import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { InventoryLotDto, InventoryService } from '../../core/services/inventory.service';
import { AdjustmentService } from '../../core/services/adjustment.service';
import { BarcodeScannerComponent } from '../../core/components/barcode-scanner/barcode-scanner';
import { PurchaseOrderService } from '../../core/services/purchase-order.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.scss'],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatTableModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatTooltipModule,
    MatDialogModule,
    MatSnackBarModule,
    BarcodeScannerComponent
  ],
})
export class DashboardComponent implements OnInit {
  // Search
  productId = '';
  locationId = '';
  loading = false;
  error = '';
  isGlobalView = true;

  // Global Data
  globalMetrics: any = null;

  // Item Data
  inventory: any = null;
  summary: any = null;
  forecast: any = null;
  recentTransactions: any[] = [];
  lots: InventoryLotDto[] = [];
  displayedColumns = ['date', 'type', 'change', 'before', 'after', 'source'];
  lotColumns = ['lotNumber', 'serialNumber', 'quantity', 'expiryDate'];

  // Quick Action panels
  activePanel: 'add' | 'deduct' | 'reserve' | 'release' | null = null;
  actionForm!: FormGroup;
  actionLoading = false;
  actionResult: string | null = null;
  actionError: string | null = null;

  constructor(
    private inventoryService: InventoryService,
    private purchaseOrderService: PurchaseOrderService,
    private fb: FormBuilder,
    private snackBar: MatSnackBar,
    private dialog: MatDialog
  ) { }

  ngOnInit() {
    this.actionForm = this.fb.group({
      quantity: [1, [Validators.required, Validators.min(1)]],
      sourceSystem: ['Dashboard-UI', Validators.required],
      reason: [''],
      lotNumber: [''],
      serialNumber: [''],
      expiryDate: [''],
      manufactureDate: ['']
    });

    this.loadGlobalDashboard();
  }

  loadGlobalDashboard() {
    this.isGlobalView = true;
    this.loading = true;
    this.inventoryService.getGlobalMetrics().subscribe({
      next: (res) => { this.globalMetrics = res; this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  loadDashboard() {
    if (!this.productId || !this.locationId) {
      this.loadGlobalDashboard();
      return;
    }

    this.isGlobalView = false;
    this.loading = true;
    this.error = '';
    this.inventory = null;
    this.summary = null;
    this.forecast = null;
    this.recentTransactions = [];

    const today = new Date();
    const past30 = new Date();
    past30.setDate(today.getDate() - 30);
    const from = past30.toISOString();
    const to = today.toISOString();

    this.inventoryService.getInventory(this.productId, this.locationId).subscribe({
      next: (res) => { this.inventory = res; this.loading = false; },
      error: (err) => { this.error = 'Failed to load inventory. Check your Product & Location IDs.'; this.loading = false; },
    });

    this.inventoryService.getLots(this.productId, this.locationId).subscribe({
      next: (res) => { this.lots = res || []; },
      error: () => { this.lots = []; }
    });

    this.inventoryService.getSummary(this.productId, this.locationId, from, to).subscribe({
      next: (res) => { this.summary = res; },
      error: () => { },
    });

    this.inventoryService.getForecast(this.productId, this.locationId, 30).subscribe({
      next: (res) => { this.forecast = res; },
      error: () => { },
    });

    this.inventoryService.getMovement(this.productId, this.locationId, from, to).subscribe({
      next: (res: any[]) => { this.recentTransactions = (res || []).slice(0, 10); },
      error: () => { },
    });
  }


  openPanel(panel: 'add' | 'deduct' | 'reserve' | 'release') {
    this.activePanel = this.activePanel === panel ? null : panel;
    this.actionResult = null;
    this.actionError = null;
    this.actionForm.reset({
      quantity: 1,
      sourceSystem: 'Dashboard-UI',
      reason: '',
      lotNumber: '',
      serialNumber: '',
      expiryDate: '',
      manufactureDate: ''
    });
  }

  openScanner() {
    const dialogRef = this.dialog.open(BarcodeScannerComponent, {
      width: '500px',
      disableClose: true
    });

    dialogRef.afterClosed().subscribe((scannedBarcode: string | null) => {
      if (!scannedBarcode) return; // User closed without scanning

      this.loading = true;
      this.inventoryService.getProductByBarcode(scannedBarcode).subscribe({
        next: (product) => {
          this.productId = product.id;
          this.snackBar.open(`✓ Barcode recognized: ${product.name}`, 'Dismiss', { duration: 3000, panelClass: 'snack-success' });

          // Auto-load exactly that product
          // (Assume we don't have location yet, rely on user or default)
          if (!this.locationId) {
            // Let the user know they still need a location if missing
            this.snackBar.open(`Barcode loaded. Please select a Location ID to see stock.`, 'Ok', { duration: 4000 });
            this.loading = false;
          } else {
            this.loadDashboard();
          }
        },
        error: (err) => {
          this.loading = false;
          this.error = `No product found for barcode: ${scannedBarcode}`;
          this.snackBar.open('Barcode not recognized', 'Dismiss', { duration: 3000, panelClass: 'snack-error' });
        }
      });
    });
  }

  runAutoReorder() {
    this.actionLoading = true;
    this.purchaseOrderService.triggerAutoReorder().subscribe({
      next: (res) => {
        this.actionLoading = false;

        let msg = res.purchaseOrdersCreated > 0
          ? `Created ${res.purchaseOrdersCreated} POs for ${res.itemsReordered} items.`
          : 'No items required reordering at this time.';

        this.snackBar.open(msg, 'Dismiss', { duration: 5000, panelClass: 'snack-success' });

        if (res.purchaseOrdersCreated > 0) {
          this.loadGlobalDashboard(); // Refresh metrics if we reordered
        }
      },
      error: (err) => {
        this.actionLoading = false;
        this.snackBar.open(err?.error?.message || 'Auto-Reorder failed.', 'Dismiss', { duration: 5000, panelClass: 'snack-error' });
      }
    });
  }

  closePanel() {
    this.activePanel = null;
    this.actionResult = null;
    this.actionError = null;
  }

  submitAction() {
    if (!this.productId || !this.locationId) {
      this.actionError = 'Please set Product ID and Location ID first.';
      return;
    }
    if (this.actionForm.invalid) return;

    this.actionLoading = true;
    this.actionResult = null;
    this.actionError = null;

    const sourceReferenceId = crypto.randomUUID();
    const { quantity, sourceSystem, lotNumber, serialNumber, expiryDate, manufactureDate } = this.actionForm.value;

    const req: any = {
      productId: this.productId,
      locationId: this.locationId,
      quantity,
      sourceReferenceId,
      sourceSystem,
    };

    // Attach Lot fields if they were filled out
    if (lotNumber) req.lotNumber = lotNumber;
    if (serialNumber) req.serialNumber = serialNumber;
    if (expiryDate) req.expiryDate = expiryDate;
    if (manufactureDate) req.manufactureDate = manufactureDate;

    const action$ =
      this.activePanel === 'add' ? this.inventoryService.addStock(req) :
        this.activePanel === 'deduct' ? this.inventoryService.deductStock(req) :
          this.activePanel === 'reserve' ? this.inventoryService.reserveStock(req) :
            this.inventoryService.releaseReservation(req);

    action$.subscribe({
      next: (res: any) => {
        this.actionLoading = false;
        this.actionResult = `Operation successful. New available quantity: ${res.newAvailableQuantity ?? '—'}`;
        this.snackBar.open('✓ Operation completed', 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
        this.loadDashboard();
      },
      error: (err) => {
        this.actionLoading = false;
        this.actionError = err?.error?.message || 'Operation failed. Please try again.';
      },
    });
  }

  getTransactionBadgeClass(type: string): string {
    const t = (type || '').toLowerCase();
    if (t.includes('add') || t.includes('return') || t.includes('import') || t.includes('release')) return 'badge badge-green';
    if (t.includes('deduct') || t.includes('order')) return 'badge badge-red';
    if (t.includes('reserve')) return 'badge badge-amber';
    if (t.includes('adjust')) return 'badge badge-purple';
    return 'badge badge-grey';
  }

  getStockStatusClass(): string {
    if (!this.inventory) return '';
    return this.inventory.availableQuantity < 10 ? 'status-critical' : 'status-healthy';
  }

  get panelTitle(): string {
    const titles: any = { add: 'Add Stock', deduct: 'Deduct Stock', reserve: 'Reserve Stock', release: 'Release Reservation' };
    return this.activePanel ? titles[this.activePanel] : '';
  }

  get panelIcon(): string {
    const icons: any = { add: 'add_circle', deduct: 'remove_circle', reserve: 'lock', release: 'lock_open' };
    return this.activePanel ? icons[this.activePanel] : '';
  }

  isExpiringSoon(dateStr: string | null | undefined): boolean {
    if (!dateStr) return false;
    const expiry = new Date(dateStr);
    const today = new Date();
    const diffTime = expiry.getTime() - today.getTime();
    const diffDays = diffTime / (1000 * 3600 * 24);
    return diffDays <= 30; // Alert if expiring in 30 days or less (or already expired)
  }
}
