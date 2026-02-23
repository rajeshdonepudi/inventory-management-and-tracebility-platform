import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { FormsModule } from '@angular/forms';
import { SalesOrderService, SalesOrder, CreateSalesOrderRequest, SalesOrderItemDto } from './services/sales-order.service';

@Component({
    selector: 'app-sales-orders',
    standalone: true,
    imports: [
        CommonModule,
        MatCardModule,
        MatTableModule,
        MatButtonModule,
        MatIconModule,
        MatTabsModule,
        MatFormFieldModule,
        MatInputModule,
        MatSnackBarModule,
        MatChipsModule,
        MatDividerModule,
        FormsModule
    ],
    templateUrl: './sales-orders.component.html',
    styleUrls: ['./sales-orders.component.scss']
})
export class SalesOrdersComponent implements OnInit {
    orders: SalesOrder[] = [];
    displayedColumns = ['externalOrderId', 'customerId', 'status', 'createdAt', 'fulfilledAt', 'items', 'actions'];
    isLoading = true;

    // New Order Form
    newOrder: CreateSalesOrderRequest = {
        externalOrderId: '',
        customerId: '',
        items: []
    };

    newItem: SalesOrderItemDto = {
        productId: '',
        locationId: '',
        quantity: 1,
        unitPrice: 0
    };

    constructor(private salesOrderService: SalesOrderService, private snackBar: MatSnackBar) { }

    ngOnInit() {
        this.loadOrders();
    }

    loadOrders() {
        this.isLoading = true;
        this.salesOrderService.getOrders().subscribe({
            next: (data) => {
                this.orders = data;
                this.isLoading = false;
            },
            error: (err) => {
                console.error(err);
                this.snackBar.open('Failed to load orders', 'Close', { duration: 3000 });
                this.isLoading = false;
            }
        });
    }

    addItem() {
        if (!this.newItem.productId || !this.newItem.locationId || this.newItem.quantity <= 0) {
            this.snackBar.open('Please fill out Product ID, Location ID, and Quantity', 'Close', { duration: 3000 });
            return;
        }
        this.newOrder.items.push({ ...this.newItem });
        this.newItem.productId = '';
        this.newItem.quantity = 1;
    }

    removeItem(index: number) {
        this.newOrder.items.splice(index, 1);
    }

    createOrder() {
        if (!this.newOrder.externalOrderId || !this.newOrder.customerId) {
            this.snackBar.open('External Order ID and Customer ID are required.', 'Close', { duration: 3000 });
            return;
        }
        if (this.newOrder.items.length === 0) {
            this.snackBar.open('Add at least one item.', 'Close', { duration: 3000 });
            return;
        }

        this.salesOrderService.createOrder(this.newOrder).subscribe({
            next: () => {
                this.snackBar.open('Order Created Successfully! Stock is Reserved.', 'Close', { duration: 3000 });
                this.newOrder = { externalOrderId: '', customerId: '', items: [] };
                this.loadOrders();
            },
            error: (err) => {
                this.snackBar.open(err.error?.message || 'Failed to create order. You likely lack available stock.', 'Close', { duration: 5000 });
            }
        });
    }

    fulfillOrder(orderId: string) {
        this.salesOrderService.fulfillOrder(orderId).subscribe({
            next: () => {
                this.snackBar.open('Order Fulfilled Successfully! Stock physically deducted.', 'Close', { duration: 3000 });
                this.loadOrders();
            },
            error: (err) => {
                this.snackBar.open(err.error?.message || 'Failed to fulfill order.', 'Close', { duration: 5000 });
            }
        });
    }

    getStatusLabel(status: number): string {
        switch (status) {
            case 1: return 'Draft';
            case 2: return 'Reserved';
            case 3: return 'Fulfilled';
            case 4: return 'Cancelled';
            default: return 'Unknown';
        }
    }

    getStatusColor(status: number): string {
        switch (status) {
            case 1: return 'warn'; // Draft
            case 2: return 'accent'; // Reserved
            case 3: return 'primary'; // Fulfilled
            default: return 'warn';
        }
    }
}
