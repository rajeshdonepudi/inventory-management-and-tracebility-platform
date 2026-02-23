import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';

import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';

import {
    InventoryService,
    InventoryValuationDto,
    InventoryValuationLineDto,
    LowStockAlertDto
} from '../../../core/services/inventory.service';

@Component({
    selector: 'app-product-dashboard',
    standalone: true,
    imports: [
        CommonModule,
        MatCardModule,
        MatIconModule,
        MatTableModule,
        MatProgressSpinnerModule,
        MatTooltipModule
    ],
    templateUrl: './product-dashboard.html',
    styleUrl: './product-dashboard.scss'
})
export class ProductDashboardComponent implements OnInit {
    private inventoryService = inject(InventoryService);

    valuationLoading = false;
    valuationData: InventoryValuationDto | null = null;
    topValuedProducts: InventoryValuationLineDto[] = [];

    alertsLoading = false;
    lowStockAlerts: LowStockAlertDto[] = [];

    // Table columns
    topValueColumns = ['rank', 'name', 'sku', 'qty', 'value'];
    alertColumns = ['name', 'location', 'qty', 'threshold'];

    ngOnInit(): void {
        this.loadValuation();
        this.loadAlerts();
    }

    loadValuation(): void {
        this.valuationLoading = true;
        this.inventoryService.getValuation().subscribe({
            next: (data) => {
                this.valuationData = data;
                // Sort lines by totalValue desc, take top 5
                this.topValuedProducts = (data.lines || [])
                    .sort((a, b) => b.totalValue - a.totalValue)
                    .slice(0, 5);
                this.valuationLoading = false;
            },
            error: () => {
                this.valuationLoading = false;
            }
        });
    }

    loadAlerts(): void {
        this.alertsLoading = true;
        this.inventoryService.getLowStockAlerts(10).subscribe({
            next: (data) => {
                this.lowStockAlerts = data || [];
                this.alertsLoading = false;
            },
            error: () => {
                this.alertsLoading = false;
            }
        });
    }
}
