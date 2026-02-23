import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';

import { InventoryService, HistoricalInventoryResult } from '../../../core/services/inventory.service';

@Component({
  selector: 'app-inventory-view',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatTabsModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    MatTooltipModule,
    MatDatepickerModule,
    MatNativeDateModule,
  ],
  templateUrl: './inventory-view.html',
  styleUrls: ['./inventory-view.scss'],
})
export class InventoryViewComponent {
  // Current stock lookup
  productId = '';
  locationId = '';
  inventory: any = null;
  lookupLoading = false;
  lookupError = '';

  // Historical view
  historicalDate = new Date();
  historicalResult: HistoricalInventoryResult | null = null;
  historicalLoading = false;
  historicalError = '';

  // Tab forms
  addForm!: FormGroup;
  deductForm!: FormGroup;
  reserveForm!: FormGroup;
  releaseForm!: FormGroup;

  // Bulk import
  bulkForm!: FormGroup;

  // Per-tab state
  tabState: Record<string, { loading: boolean; result: string | null; error: string | null }> = {
    add: { loading: false, result: null, error: null },
    deduct: { loading: false, result: null, error: null },
    reserve: { loading: false, result: null, error: null },
    release: { loading: false, result: null, error: null },
    bulk: { loading: false, result: null, error: null },
  };

  bulkOperationOptions = [
    { value: 1, label: 'Add (1)' },
    { value: 2, label: 'Deduct (2)' },
  ];

  constructor(private inventoryService: InventoryService, private fb: FormBuilder) {
    const baseFields = {
      productId: ['', Validators.required],
      locationId: ['', Validators.required],
      quantity: [1, [Validators.required, Validators.min(1)]],
      sourceSystem: ['IMTP-UI', Validators.required],
      correlationId: [''],
    };

    this.addForm = this.fb.group(baseFields);
    this.deductForm = this.fb.group(baseFields);
    this.reserveForm = this.fb.group(baseFields);
    this.releaseForm = this.fb.group(baseFields);

    this.bulkForm = this.fb.group({
      sourceSystem: ['IMTP-UI', Validators.required],
      correlationId: [''],
      items: this.fb.array([this.newBulkItem()]),
    });
  }

  get bulkItems(): FormArray {
    return this.bulkForm.get('items') as FormArray;
  }

  newBulkItem(): FormGroup {
    return this.fb.group({
      productId: ['', Validators.required],
      locationId: ['', Validators.required],
      quantity: [1, [Validators.required, Validators.min(1)]],
      operation: [1, Validators.required],
    });
  }

  addBulkItem() { this.bulkItems.push(this.newBulkItem()); }
  removeBulkItem(i: number) { if (this.bulkItems.length > 1) this.bulkItems.removeAt(i); }

  lookupInventory() {
    if (!this.productId || !this.locationId) return;
    this.lookupLoading = true;
    this.lookupError = '';
    this.inventory = null;

    this.inventoryService.getInventory(this.productId, this.locationId).subscribe({
      next: (res) => { this.inventory = res; this.lookupLoading = false; },
      error: () => { this.lookupError = 'Not found. Check your IDs.'; this.lookupLoading = false; },
    });
  }

  submit(tab: string, form: FormGroup, action$: any) {
    if (form.invalid) return;
    this.tabState[tab] = { loading: true, result: null, error: null };

    action$.subscribe({
      next: (res: any) => {
        this.tabState[tab] = {
          loading: false,
          result: `Success! New available quantity: ${res.newAvailableQuantity ?? '—'}`,
          error: null,
        };
        this.lookupInventory();
      },
      error: (err: any) => {
        this.tabState[tab] = {
          loading: false,
          result: null,
          error: err?.error?.message || 'Operation failed.',
        };
      },
    });
  }

  onAdd() { this.submit('add', this.addForm, this.inventoryService.addStock({ ...this.addForm.value, sourceReferenceId: crypto.randomUUID() })); }
  onDeduct() { this.submit('deduct', this.deductForm, this.inventoryService.deductStock({ ...this.deductForm.value, sourceReferenceId: crypto.randomUUID() })); }
  onReserve() { this.submit('reserve', this.reserveForm, this.inventoryService.reserveStock({ ...this.reserveForm.value, sourceReferenceId: crypto.randomUUID() })); }
  onRelease() { this.submit('release', this.releaseForm, this.inventoryService.releaseReservation({ ...this.releaseForm.value, sourceReferenceId: crypto.randomUUID() })); }

  lookupHistoricalInventory() {
    if (!this.productId || !this.locationId || !this.historicalDate) return;
    this.historicalLoading = true;
    this.historicalError = '';
    this.historicalResult = null;

    const isoDate = this.historicalDate.toISOString();

    this.inventoryService.getHistoricalInventory(this.productId, this.locationId, isoDate).subscribe({
      next: (res) => {
        this.historicalResult = res;
        this.historicalLoading = false;
      },
      error: (err) => {
        this.historicalError = err?.error?.message || 'Failed to load historical inventory.';
        this.historicalLoading = false;
      },
    });
  }

  onBulkImport() {
    if (this.bulkForm.invalid) return;
    this.tabState['bulk'] = { loading: true, result: null, error: null };
    const { sourceSystem, correlationId, items } = this.bulkForm.value;
    const req = { batchReferenceId: crypto.randomUUID(), sourceSystem, correlationId, items };

    this.inventoryService.bulkImport(req).subscribe({
      next: () => {
        this.tabState['bulk'] = { loading: false, result: 'Bulk import completed successfully.', error: null };
      },
      error: (err: any) => {
        this.tabState['bulk'] = { loading: false, result: null, error: err?.error?.message || 'Bulk import failed.' };
      },
    });
  }

  getStockPct(): number {
    if (!this.inventory) return 0;
    const total = this.inventory.availableQuantity + this.inventory.reservedQuantity;
    if (total === 0) return 0;
    return Math.round((this.inventory.availableQuantity / total) * 100);
  }
}
