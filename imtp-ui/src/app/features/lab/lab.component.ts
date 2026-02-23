import { Component, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InventoryService, InventoryResult } from '../../core/services/inventory.service';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Subject } from 'rxjs';

export interface TransactionResult {
    id: string;
    type: string;
    quantity: number;
    status: 'pending' | 'success' | 'error';
    statusCode?: number;
    message?: string;
    duration?: number;
}

@Component({
    selector: 'app-lab',
    standalone: true,
    imports: [CommonModule, FormsModule, MatIconModule, MatButtonModule, MatTooltipModule],
    templateUrl: './lab.component.html',
    styleUrls: ['./lab.component.scss']
})
export class LabComponent implements OnDestroy {
    token = '';
    productId = '';
    locationId = '';

    inventoryState: InventoryResult | null = null;
    isLoadingState = false;

    transactions: TransactionResult[] = [
        { id: '1', type: 'Deduct', quantity: 10, status: 'pending' },
        { id: '2', type: 'Deduct', quantity: 10, status: 'pending' },
        { id: '3', type: 'Deduct', quantity: 10, status: 'pending' }
    ];

    isFiring = false;
    isHelpOpen = false;

    private destroy$ = new Subject<void>();
    private readonly apiUrl = `${environment.apiUrl}/inventory`;

    constructor(private inventoryService: InventoryService, private http: HttpClient) {
        // Attempting to prepopulate token if available in local storage
        const storedToken = localStorage.getItem('token');
        if (storedToken) {
            this.token = storedToken;
        }
    }

    ngOnDestroy() {
        this.destroy$.next();
        this.destroy$.complete();
    }

    toggleHelp() {
        this.isHelpOpen = !this.isHelpOpen;
    }

    fetchInventory() {
        if (!this.productId || !this.locationId) {
            alert('Please fill out Product ID, and Location ID');
            return;
        }

        this.isLoadingState = true;
        this.inventoryService.getInventory(this.productId, this.locationId).subscribe({
            next: (res) => {
                this.inventoryState = res;
                this.isLoadingState = false;
            },
            error: (err) => {
                alert(`Failed to fetch: ${err.error?.message || err.message}`);
                this.isLoadingState = false;
            }
        });
    }

    addTransactionRow() {
        this.transactions.push({
            id: Date.now().toString(),
            type: 'Deduct',
            quantity: 1,
            status: 'pending'
        });
    }

    updateTransaction(id: string, field: keyof TransactionResult, value: any) {
        const tx = this.transactions.find(t => t.id === id);
        if (tx) {
            (tx as any)[field] = value;
            tx.status = 'pending';
            tx.statusCode = undefined;
            tx.message = undefined;
        }
    }

    removeTransaction(id: string) {
        this.transactions = this.transactions.filter(t => t.id !== id);
    }

    async fireConcurrentRequests() {
        if (!this.inventoryState || !this.token) {
            alert('Fetch inventory state first, and ensure you have a token!');
            return;
        }

        this.isFiring = true;

        // Reset statuses
        this.transactions.forEach(t => {
            t.status = 'pending';
            t.statusCode = undefined;
            t.message = undefined;
        });

        const runTimestamp = Date.now();

        // Fire all requests concurrently using Promise.all to mimic the tester app
        const promises = this.transactions.map(async (tx) => {
            const startTime = performance.now();
            try {
                const route = tx.type.toLowerCase();
                const payload = {
                    productId: this.productId,
                    locationId: this.locationId,
                    quantity: Number(tx.quantity),
                    sourceReferenceId: `TEST-CON-${runTimestamp}-${tx.id}`,
                    sourceSystem: "ConcurrencyTester",
                    correlationId: tx.id
                };

                // We use fetch here or HttpClient to pass the custom Bearer Token provided by the user (if any test scenarios need it).
                // Since the Angular app already attaches JWT interceptor, we might not strictly need the custom token UI, 
                // but to keep it parallel with tester we can use fetch/raw HTTP.
                const response = await fetch(`${this.apiUrl}/${route}`, {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'Authorization': `Bearer ${this.token}`
                    },
                    body: JSON.stringify(payload)
                });

                const data = await response.json().catch(() => null);
                const endTime = performance.now();

                if (response.ok) {
                    tx.status = 'success';
                    tx.statusCode = response.status;
                    tx.message = 'OK';
                    tx.duration = Math.round(endTime - startTime);
                } else {
                    tx.status = 'error';
                    tx.statusCode = response.status;
                    tx.message = data?.message || (data?.errors && Object.values(data.errors)[0] as string) || response.statusText;
                    tx.duration = Math.round(endTime - startTime);
                }
            } catch (error: any) {
                const endTime = performance.now();
                tx.status = 'error';
                tx.statusCode = 500;
                tx.message = error.message;
                tx.duration = Math.round(endTime - startTime);
            }
        });

        await Promise.all(promises);

        this.isFiring = false;
        setTimeout(() => this.fetchInventory(), 500);
    }
}
