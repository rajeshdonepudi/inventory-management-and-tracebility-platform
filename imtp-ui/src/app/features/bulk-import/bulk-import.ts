import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';

import { InventoryService, BulkImportItem } from '../../core/services/inventory.service';

@Component({
    selector: 'app-bulk-import',
    standalone: true,
    imports: [
        CommonModule, ReactiveFormsModule, FormsModule,
        MatCardModule, MatFormFieldModule, MatInputModule, MatButtonModule,
        MatIconModule, MatSelectModule, MatTableModule,
        MatProgressSpinnerModule, MatSnackBarModule, MatTooltipModule,
    ],
    templateUrl: './bulk-import.html',
    styleUrl: './bulk-import.scss',
})
export class BulkImportComponent implements OnInit {
    private inventoryService = inject(InventoryService);
    private fb = inject(FormBuilder);
    private snackBar = inject(MatSnackBar);

    // Row builder
    rowForm!: FormGroup;
    batchItems: BulkImportItem[] = [];
    itemColumns = ['productId', 'locationId', 'quantity', 'operation', 'remove'];

    // JSON input
    jsonInput = '';
    jsonError = '';

    // Submission
    submitting = false;
    lastResult: { batchId: string; count: number } | null = null;

    ngOnInit(): void {
        this.rowForm = this.fb.group({
            productId: ['', Validators.required],
            locationId: ['', Validators.required],
            quantity: [1, [Validators.required, Validators.min(1)]],
            operation: [1, Validators.required], // 1=Add, 2=Deduct
        });
    }

    addRow(): void {
        if (this.rowForm.invalid) return;
        this.batchItems = [...this.batchItems, { ...this.rowForm.value }];
        this.rowForm.patchValue({ productId: '', locationId: '', quantity: 1 });
    }

    removeRow(index: number): void {
        this.batchItems = this.batchItems.filter((_, i) => i !== index);
    }

    loadJson(): void {
        this.jsonError = '';
        try {
            const parsed = JSON.parse(this.jsonInput);
            if (!Array.isArray(parsed)) { this.jsonError = 'JSON must be an array.'; return; }
            this.batchItems = parsed;
        } catch {
            this.jsonError = 'Invalid JSON format.';
        }
    }

    operationLabel(op: number): string {
        return op === 1 ? 'Add' : 'Deduct';
    }

    submit(): void {
        if (this.batchItems.length === 0) return;
        this.submitting = true;
        const batchId = crypto.randomUUID();

        this.inventoryService.bulkImport({
            batchReferenceId: batchId,
            sourceSystem: 'IMTP-UI',
            correlationId: crypto.randomUUID(),
            items: this.batchItems
        }).subscribe({
            next: () => {
                this.submitting = false;
                this.lastResult = { batchId, count: this.batchItems.length };
                this.batchItems = [];
                this.jsonInput = '';
                this.snackBar.open(`✓ Bulk import complete — ${this.lastResult.count} items processed`, 'Dismiss', {
                    duration: 5000, panelClass: 'snack-success'
                });
            },
            error: (err: any) => {
                this.submitting = false;
                this.snackBar.open(err?.error?.message || 'Bulk import failed.', 'Dismiss', {
                    duration: 5000, panelClass: 'snack-error'
                });
            }
        });
    }

    get totalItems(): number { return this.batchItems.length; }
    get addCount(): number { return this.batchItems.filter(i => i.operation === 1).length; }
    get deductCount(): number { return this.batchItems.filter(i => i.operation === 2).length; }
}
