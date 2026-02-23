import { Component, OnInit } from '@angular/core';
import { CommonModule, DatePipe, CurrencyPipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';

import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import {
    PurchaseOrderService,
    SupplierDto,
    PurchaseOrderDto,
    CreatePurchaseOrderLineRequest,
} from '../../core/services/purchase-order.service';
import { InventoryService, ProductDto, LocationDto } from '../../core/services/inventory.service';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { ConfirmDialog } from '../../core/components/confirm-dialog/confirm-dialog';
import { StatusCountPipe } from '../../core/pipes/status-count.pipe';

@Component({
    selector: 'app-purchase-orders',
    standalone: true,
    imports: [
        CommonModule, DatePipe, CurrencyPipe,
        FormsModule, ReactiveFormsModule,
        MatButtonModule, MatIconModule,
        MatFormFieldModule, MatInputModule, MatSelectModule,
        MatProgressSpinnerModule, MatTooltipModule,
        MatSnackBarModule, MatDialogModule,
        StatusCountPipe,
    ],
    templateUrl: './purchase-orders.html',
    styleUrl: './purchase-orders.scss'
})
export class PurchaseOrdersComponent implements OnInit {
    // Data
    suppliers: SupplierDto[] = [];
    purchaseOrders: PurchaseOrderDto[] = [];
    products: ProductDto[] = [];
    locations: LocationDto[] = [];

    // Supplier form
    supplierForm!: FormGroup;
    supplierLoading = false;
    showSupplierForm = false;

    // PO form
    poForm!: FormGroup;
    showPoForm = false;
    poLoading = false;

    // Receive state
    receivingId: string | null = null;

    // Expanded row
    expandedPoId: string | null = null;

    constructor(
        private poService: PurchaseOrderService,
        private inventoryService: InventoryService,
        private fb: FormBuilder,
        private snackBar: MatSnackBar,
        private dialog: MatDialog
    ) { }

    ngOnInit() {
        this.supplierForm = this.fb.group({
            name: ['', Validators.required],
            contactEmail: [''],
            phone: [''],
            address: [''],
        });

        this.poForm = this.fb.group({
            supplierId: ['', Validators.required],
            expectedDeliveryDate: [''],
            notes: [''],
            lines: this.fb.array([]),
        });

        this.load();
    }

    load() {
        this.poService.getSuppliers().subscribe(s => this.suppliers = s);
        this.poService.getPurchaseOrders().subscribe(p => this.purchaseOrders = p);
        this.inventoryService.getProducts().subscribe(p => this.products = p);
        this.inventoryService.getLocations().subscribe(l => this.locations = l);
    }

    get lines(): FormArray {
        return this.poForm.get('lines') as FormArray;
    }

    addLine() {
        this.lines.push(this.fb.group({
            productId: ['', Validators.required],
            locationId: ['', Validators.required],
            orderedQuantity: [1, [Validators.required, Validators.min(1)]],
            unitCost: [0, [Validators.required, Validators.min(0)]],
            notes: [''],
        }));
    }

    removeLine(i: number) { this.lines.removeAt(i); }

    onCreateSupplier() {
        if (this.supplierForm.invalid) return;
        this.supplierLoading = true;
        this.poService.createSupplier(this.supplierForm.value).subscribe({
            next: () => {
                this.supplierLoading = false;
                this.snackBar.open('✓ Supplier created!', 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
                this.supplierForm.reset();
                this.showSupplierForm = false;
                this.poService.getSuppliers().subscribe(s => this.suppliers = s);
            },
            error: (err) => {
                this.supplierLoading = false;
                this.snackBar.open(err?.error?.message || 'Failed to create supplier.', 'Dismiss', { duration: 4000 });
            }
        });
    }

    onCreatePO() {
        if (this.poForm.invalid || this.lines.length === 0) return;
        this.poLoading = true;
        const v = this.poForm.value;
        this.poService.createPurchaseOrder({
            supplierId: v.supplierId,
            expectedDeliveryDate: v.expectedDeliveryDate || undefined,
            notes: v.notes || undefined,
            lines: v.lines as CreatePurchaseOrderLineRequest[]
        }).subscribe({
            next: () => {
                this.poLoading = false;
                this.snackBar.open('✓ Purchase Order created!', 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
                this.poForm.reset();
                this.lines.clear();
                this.showPoForm = false;
                this.poService.getPurchaseOrders().subscribe(p => this.purchaseOrders = p);
            },
            error: (err) => {
                this.poLoading = false;
                this.snackBar.open(err?.error?.message || 'Failed to create PO.', 'Dismiss', { duration: 4000 });
            }
        });
    }

    receivePO(po: PurchaseOrderDto) {
        const ref = this.dialog.open(ConfirmDialog, {
            data: {
                title: 'Receive Purchase Order',
                message: `Receive all ${po.lines.length} line item(s) from <b>${po.supplierName}</b>? This will add stock to your inventory.`,
                confirmLabel: 'Receive Stock',
                isDestructive: false,
            }
        });
        ref.afterClosed().subscribe(confirmed => {
            if (!confirmed) return;
            this.receivingId = po.id;
            this.poService.receivePurchaseOrder(po.id).subscribe({
                next: () => {
                    this.receivingId = null;
                    this.snackBar.open('✓ Stock received! Inventory updated.', 'Dismiss', { duration: 4000, panelClass: 'snack-success' });
                    this.poService.getPurchaseOrders().subscribe(p => this.purchaseOrders = p);
                },
                error: (err) => {
                    this.receivingId = null;
                    this.snackBar.open(err?.error?.message || 'Failed to receive PO.', 'Dismiss', { duration: 4000 });
                }
            });
        });
    }

    toggleExpand(id: string) {
        this.expandedPoId = this.expandedPoId === id ? null : id;
    }

    getStatusClass(status: string): string {
        switch (status) {
            case 'Draft': return 'badge badge-amber';
            case 'Confirmed': return 'badge badge-blue';
            case 'Received': return 'badge badge-green';
            case 'Cancelled': return 'badge badge-red';
            default: return 'badge';
        }
    }

    totalCost(po: PurchaseOrderDto): number {
        return po.lines.reduce((sum, l) => sum + l.orderedQuantity * l.unitCost, 0);
    }
}
