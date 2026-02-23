import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Clipboard } from '@angular/cdk/clipboard';
import { SelectionModel } from '@angular/cdk/collections';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatChipsModule } from '@angular/material/chips';
import { MatCheckboxModule } from '@angular/material/checkbox';

import {
    InventoryService, ProductDto, LocationDto
} from '../../core/services/inventory.service';
import { ConfirmDialog } from '../../core/components/confirm-dialog/confirm-dialog';
import { CategoryService, CategoryDto } from '../../core/services/category.service';
import { MatSelectModule } from '@angular/material/select';
import { MatTabsModule } from '@angular/material/tabs';
import { ProductDashboardComponent } from './product-dashboard/product-dashboard';

@Component({
    selector: 'app-products',
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        MatCardModule,
        MatFormFieldModule,
        MatInputModule,
        MatButtonModule,
        MatIconModule,
        MatTableModule,
        MatProgressSpinnerModule,
        MatSnackBarModule,
        MatDialogModule,
        MatTooltipModule,
        MatChipsModule,
        MatCheckboxModule,
        MatSelectModule,
        MatTabsModule,
        ProductDashboardComponent,
    ],
    templateUrl: './products.html',
    styleUrl: './products.scss',
})
export class ProductsComponent implements OnInit {
    private inventoryService = inject(InventoryService);
    private categoryService = inject(CategoryService);
    private fb = inject(FormBuilder);
    private snackBar = inject(MatSnackBar);
    private dialog = inject(MatDialog);
    private clipboard = inject(Clipboard);

    // Products
    products: ProductDto[] = [];
    productsLoading = false;
    productForm!: FormGroup;
    productSaving = false;
    showProductForm = false;
    productColumns = ['select', 'name', 'sku', 'barcode', 'category', 'status', 'id', 'actions'];
    selection = new SelectionModel<ProductDto>(true, []);

    // Categories
    categories: CategoryDto[] = [];
    categoriesLoading = false;
    categoryForm!: FormGroup;
    categorySaving = false;
    showCategoryForm = false;
    categoryColumns = ['name', 'description', 'products'];

    // Locations
    locations: LocationDto[] = [];
    locationsLoading = false;
    locationForm!: FormGroup;
    locationSaving = false;
    showLocationForm = false;
    locationColumns = ['name', 'code', 'id'];

    ngOnInit(): void {
        this.productForm = this.fb.group({
            name: ['', Validators.required],
            sku: ['', Validators.required],
            barcode: [''],
            categoryId: [null],
        });

        this.locationForm = this.fb.group({
            name: ['', Validators.required],
            code: ['', Validators.required],
        });

        this.categoryForm = this.fb.group({
            name: ['', Validators.required],
            description: [''],
            colorHex: ['#3b82f6'],
        });

        this.loadProducts();
        this.loadLocations();
        this.loadCategories();
    }

    loadProducts(): void {
        this.productsLoading = true;
        this.inventoryService.getProducts().subscribe({
            next: (data) => { this.products = data; this.productsLoading = false; },
            error: () => { this.productsLoading = false; },
        });
    }

    loadLocations(): void {
        this.locationsLoading = true;
        this.inventoryService.getLocations().subscribe({
            next: (data) => { this.locations = data; this.locationsLoading = false; },
            error: () => { this.locationsLoading = false; },
        });
    }

    loadCategories(): void {
        this.categoriesLoading = true;
        this.categoryService.getCategories().subscribe({
            next: (data) => { this.categories = data; this.categoriesLoading = false; },
            error: () => { this.categoriesLoading = false; },
        });
    }

    getCategoryName(id: string | null | undefined): string {
        if (!id) return '';
        return this.categories.find(c => c.id === id)?.name ?? '';
    }

    getCategoryColor(id: string | null | undefined): string {
        if (!id) return '#64748b';
        return this.categories.find(c => c.id === id)?.colorHex ?? '#64748b';
    }

    createCategory(): void {
        if (this.categoryForm.invalid) return;
        this.categorySaving = true;
        this.categoryService.createCategory(this.categoryForm.value).subscribe({
            next: () => {
                this.categorySaving = false;
                this.categoryForm.reset({ colorHex: '#3b82f6' });
                this.showCategoryForm = false;
                this.snackBar.open('✓ Category created', 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
                this.loadCategories();
            },
            error: (err: any) => {
                this.categorySaving = false;
                this.snackBar.open(err?.error?.message || 'Failed to create category', 'Dismiss', { duration: 4000 });
            },
        });
    }

    createProduct(): void {
        if (this.productForm.invalid) return;
        this.productSaving = true;

        this.inventoryService.createProduct(this.productForm.value).subscribe({
            next: () => {
                this.productSaving = false;
                this.productForm.reset();
                this.showProductForm = false;
                this.snackBar.open('✓ Product created', 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
                this.loadProducts();
            },
            error: (err: any) => {
                this.productSaving = false;
                this.snackBar.open(err?.error?.message || 'Failed to create product', 'Dismiss', { duration: 4000, panelClass: 'snack-error' });
            },
        });
    }

    createLocation(): void {
        if (this.locationForm.invalid) return;
        this.locationSaving = true;

        this.inventoryService.createLocation(this.locationForm.value).subscribe({
            next: () => {
                this.locationSaving = false;
                this.locationForm.reset();
                this.showLocationForm = false;
                this.snackBar.open('✓ Location created', 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
                this.loadLocations();
            },
            error: (err: any) => {
                this.locationSaving = false;
                this.snackBar.open(err?.error?.message || 'Failed to create location', 'Dismiss', { duration: 4000, panelClass: 'snack-error' });
            },
        });
    }

    copyId(id: string, label: string): void {
        this.clipboard.copy(id);
        this.snackBar.open(`✓ ${label} ID copied`, 'Dismiss', { duration: 2000, panelClass: 'snack-success' });
    }

    // ── Deletion Logic ────────────────────────────────────────────────
    isAllSelected() {
        const numSelected = this.selection.selected.length;
        const numRows = this.products.length;
        return numSelected === numRows && numRows > 0;
    }

    masterToggle() {
        this.isAllSelected() ?
            this.selection.clear() :
            this.products.forEach(row => this.selection.select(row));
    }

    deleteProduct(p: ProductDto): void {
        const dialogRef = this.dialog.open(ConfirmDialog, {
            width: '400px',
            data: {
                title: 'Confirm Deletion',
                message: `Are you sure you want to delete <strong>${p.name}</strong>?<br><br>This will soft-delete the product so it no longer appears here, but historical ledger entries will be preserved.`,
                confirmLabel: 'Delete Product',
                isDestructive: true
            }
        });

        dialogRef.afterClosed().subscribe(confirmed => {
            if (!confirmed) return;

            this.inventoryService.deleteProduct(p.id).subscribe({
                next: () => {
                    this.snackBar.open(`✓ Product ${p.name} deleted`, 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
                    this.selection.deselect(p);
                    this.loadProducts();
                },
                error: (err: any) => {
                    this.snackBar.open(err?.error?.message || 'Failed to delete product', 'Dismiss', { duration: 4000, panelClass: 'snack-error' });
                },
            });
        });
    }

    bulkDeleteProducts(): void {
        const selectedIds = this.selection.selected.map(p => p.id);
        if (selectedIds.length === 0) return;

        const dialogRef = this.dialog.open(ConfirmDialog, {
            width: '400px',
            data: {
                title: 'Confirm Bulk Deletion',
                message: `Are you sure you want to delete <strong>${selectedIds.length} products</strong>?<br><br>This will soft-delete them so they no longer appear here, but historical ledger entries will be preserved.`,
                confirmLabel: 'Delete Selected',
                isDestructive: true
            }
        });

        dialogRef.afterClosed().subscribe(confirmed => {
            if (!confirmed) return;

            this.inventoryService.bulkDeleteProducts(selectedIds).subscribe({
                next: () => {
                    this.snackBar.open(`✓ ${selectedIds.length} Products deleted`, 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
                    this.selection.clear();
                    this.loadProducts();
                },
                error: (err: any) => {
                    this.snackBar.open(err?.error?.message || 'Failed to bulk-delete products', 'Dismiss', { duration: 4000, panelClass: 'snack-error' });
                },
            });
        });
    }
}
