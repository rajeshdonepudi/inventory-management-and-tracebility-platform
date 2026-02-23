import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';

import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { AdjustmentService } from '../../core/services/adjustment.service';
import { InventoryService, ProductDto, LocationDto } from '../../core/services/inventory.service';

interface AdjustmentRecord {
    id: string;
    productId: string;
    locationId: string;
    quantity: number;
    reason: string;
    requestedBy: string;
    status: 'Pending' | 'Approved' | 'Rejected';
    createdAt: Date;
}

@Component({
    selector: 'app-adjustments',
    standalone: true,
    imports: [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        MatFormFieldModule,
        MatInputModule,
        MatButtonModule,
        MatIconModule,
        MatTabsModule,
        MatProgressSpinnerModule,
        MatTooltipModule,
        MatSelectModule,
        MatSnackBarModule,
    ],
    templateUrl: './adjustments.html',
    styleUrls: ['./adjustments.scss'],
})
export class AdjustmentsComponent implements OnInit {
    // Create adjustment
    createForm!: FormGroup;
    createLoading = false;
    createResult: string | null = null;
    createError: string | null = null;

    // Approve/Reject
    approveId = '';
    approveLoading = false;
    approveError: string | null = null;
    approveResult: string | null = null;

    rejectForm!: FormGroup;
    rejectLoading = false;
    rejectError: string | null = null;
    rejectResult: string | null = null;

    // Session log of created adjustments
    sessionAdjustments: AdjustmentRecord[] = [];

    // Transfer Stock
    transferForm!: FormGroup;
    transferLoading = false;
    transferResult: string | null = null;
    transferError: string | null = null;

    // For Transfer dropdowns
    products: ProductDto[] = [];
    locations: LocationDto[] = [];

    constructor(
        private adjustmentService: AdjustmentService,
        private inventoryService: InventoryService,
        private snackBar: MatSnackBar,
        private fb: FormBuilder
    ) { }

    ngOnInit() {
        this.createForm = this.fb.group({
            productId: ['', Validators.required],
            locationId: ['', Validators.required],
            quantity: [0, Validators.required],
            reason: ['', Validators.required],
            requestedBy: ['', Validators.required],
        });

        this.rejectForm = this.fb.group({
            id: ['', Validators.required],
            rejectedBy: ['', Validators.required],
            rejectionReason: ['', Validators.required],
        });

        this.transferForm = this.fb.group({
            productId: ['', Validators.required],
            sourceLocationId: ['', Validators.required],
            destinationLocationId: ['', Validators.required],
            quantity: [1, [Validators.required, Validators.min(1)]],
            reason: [''],
        });

        // Load dropdowns
        this.inventoryService.getProducts().subscribe(p => this.products = p);
        this.inventoryService.getLocations().subscribe(l => this.locations = l);
    }

    onCreate() {
        if (this.createForm.invalid) return;
        this.createLoading = true;
        this.createResult = null;
        this.createError = null;

        this.adjustmentService.createAdjustment(this.createForm.value).subscribe({
            next: (res) => {
                this.createLoading = false;
                this.createResult = `Adjustment created. ID: ${res.adjustmentId}`;
                this.sessionAdjustments.unshift({
                    id: res.adjustmentId,
                    ...this.createForm.value,
                    status: 'Pending',
                    createdAt: new Date(),
                });
                this.createForm.reset({ quantity: 0 });
            },
            error: (err) => {
                this.createLoading = false;
                this.createError = err?.error?.message || 'Failed to create adjustment.';
            },
        });
    }

    onApprove() {
        if (!this.approveId.trim()) return;
        this.approveLoading = true;
        this.approveResult = null;
        this.approveError = null;

        this.adjustmentService.approveAdjustment(this.approveId.trim()).subscribe({
            next: () => {
                this.approveLoading = false;
                this.approveResult = `Adjustment ${this.approveId} approved successfully.`;
                const rec = this.sessionAdjustments.find(a => a.id === this.approveId.trim());
                if (rec) rec.status = 'Approved';
                this.approveId = '';
            },
            error: (err) => {
                this.approveLoading = false;
                this.approveError = err?.error?.message || 'Approval failed.';
            },
        });
    }

    onReject() {
        if (this.rejectForm.invalid) return;
        this.rejectLoading = true;
        this.rejectResult = null;
        this.rejectError = null;

        const { id, rejectedBy, rejectionReason } = this.rejectForm.value;
        this.adjustmentService.rejectAdjustment(id, { rejectedBy, rejectionReason }).subscribe({
            next: () => {
                this.rejectLoading = false;
                this.rejectResult = `Adjustment ${id} rejected.`;
                const rec = this.sessionAdjustments.find(a => a.id === id);
                if (rec) rec.status = 'Rejected';
                this.rejectForm.reset();
            },
            error: (err) => {
                this.rejectLoading = false;
                this.rejectError = err?.error?.message || 'Rejection failed.';
            },
        });
    }

    getStatusClass(status: string): string {
        if (status === 'Approved') return 'badge badge-green';
        if (status === 'Rejected') return 'badge badge-red';
        return 'badge badge-amber';
    }

    onTransfer() {
        if (this.transferForm.invalid) return;
        const v = this.transferForm.value;

        if (v.sourceLocationId === v.destinationLocationId) {
            this.transferError = 'Source and destination locations must be different.';
            return;
        }

        this.transferLoading = true;
        this.transferResult = null;
        this.transferError = null;

        this.inventoryService.transferStock({
            productId: v.productId,
            sourceLocationId: v.sourceLocationId,
            destinationLocationId: v.destinationLocationId,
            quantity: v.quantity,
            reason: v.reason,
        }).subscribe({
            next: (res) => {
                this.transferLoading = false;
                this.transferResult = res.message;
                this.snackBar.open(`✓ Stock transferred successfully!`, 'Dismiss', { duration: 4000, panelClass: 'snack-success' });
                this.transferForm.patchValue({ quantity: 1, reason: '' });
            },
            error: (err) => {
                this.transferLoading = false;
                this.transferError = err?.error?.message || 'Transfer failed. Please try again.';
            },
        });
    }
}
