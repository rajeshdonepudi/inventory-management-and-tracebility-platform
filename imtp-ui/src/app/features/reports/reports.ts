import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';

import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';

import { MatSelectModule } from '@angular/material/select';
import { MatTooltipModule } from '@angular/material/tooltip';

import { ReportingService, StockMovementItem, StockSummary } from '../../core/services/reporting.service';
import { InventoryService, InventoryValuationDto } from '../../core/services/inventory.service';

@Component({
    selector: 'app-reports',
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
        MatTableModule,
        MatSelectModule,
        MatTooltipModule,
    ],
    templateUrl: './reports.html',
    styleUrls: ['./reports.scss'],
})
export class ReportsComponent implements OnInit {
    filterForm!: FormGroup;
    loading = false;
    error = '';

    movementData: StockMovementItem[] = [];
    summaryData: StockSummary | null = null;

    movementColumns = ['date', 'type', 'change', 'before', 'after', 'source', 'reason'];

    constructor(
        private reportingService: ReportingService,
        private inventoryService: InventoryService,
        private fb: FormBuilder
    ) { }

    // Valuation
    valuation: InventoryValuationDto | null = null;
    valuationLoading = false;
    valuationError = '';
    valuationColumns = ['product', 'sku', 'location', 'qty', 'avgCost', 'totalValue'];

    ngOnInit() {
        const today = new Date();
        const past30 = new Date();
        past30.setDate(today.getDate() - 30);

        this.filterForm = this.fb.group({
            productId: ['', Validators.required],
            locationId: ['', Validators.required],
            from: [past30.toISOString().slice(0, 10), Validators.required],
            to: [today.toISOString().slice(0, 10), Validators.required],
        });

        // Load valuation on page init
        this.loadValuation();
    }

    loadValuation() {
        this.valuationLoading = true;
        this.valuationError = '';
        this.inventoryService.getValuation().subscribe({
            next: (v) => { this.valuation = v; this.valuationLoading = false; },
            error: () => { this.valuationError = 'Failed to load valuation.'; this.valuationLoading = false; }
        });
    }

    runReport() {
        if (this.filterForm.invalid) return;
        this.loading = true;
        this.error = '';
        this.movementData = [];
        this.summaryData = null;

        const { productId, locationId, from, to } = this.filterForm.value;
        const fromISO = new Date(from).toISOString();
        const toISO = new Date(to + 'T23:59:59').toISOString();

        this.reportingService.getMovementReport(productId, locationId, fromISO, toISO).subscribe({
            next: (res) => { this.movementData = res || []; this.loading = false; },
            error: (err) => { this.error = err?.error?.message || 'Failed to load movement report.'; this.loading = false; },
        });

        this.reportingService.getSummaryReport(productId, locationId, fromISO, toISO).subscribe({
            next: (res) => { this.summaryData = res; },
            error: () => { },
        });
    }

    getTypeBadge(type: string): string {
        const t = (type || '').toLowerCase();
        if (t.includes('add') || t.includes('return') || t.includes('import') || t.includes('release') || t.includes('purchaseorderreceipt') || t.includes('transferin')) return 'badge badge-green';
        if (t.includes('deduct') || t.includes('order') || t.includes('transferout')) return 'badge badge-red';
        if (t.includes('reserve')) return 'badge badge-amber';
        if (t.includes('adjust')) return 'badge badge-purple';
        return 'badge badge-grey';
    }
}
