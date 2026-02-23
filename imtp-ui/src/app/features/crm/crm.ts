import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatTabsModule } from '@angular/material/tabs';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CrmService, CustomerDto, SupplierDto, CustomerScorecardDto, SupplierScorecardDto } from '../../core/services/crm.service';

@Component({
    selector: 'app-crm',
    templateUrl: './crm.html',
    styleUrls: ['./crm.scss'],
    standalone: true,
    imports: [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        MatTabsModule,
        MatCardModule,
        MatIconModule,
        MatSnackBarModule,
        MatTableModule,
        MatButtonModule,
        MatInputModule,
        MatFormFieldModule,
        MatProgressSpinnerModule
    ]
})
export class CrmComponent implements OnInit {
    customers: CustomerDto[] = [];
    suppliers: SupplierDto[] = [];

    customerColumns = ['name', 'email', 'phone', 'actions'];
    supplierColumns = ['name', 'contactEmail', 'phone', 'actions'];

    loadingCustomers = false;
    loadingSuppliers = false;

    // Selected Contact State
    selectedCustomer: CustomerDto | null = null;
    customerScorecard: CustomerScorecardDto | null = null;
    loadingCustomerScorecard = false;

    selectedSupplier: SupplierDto | null = null;
    supplierScorecard: SupplierScorecardDto | null = null;
    loadingSupplierScorecard = false;

    // Forms
    customerForm: FormGroup;
    supplierForm: FormGroup;
    showCustomerForm = false;
    showSupplierForm = false;
    savingCustomer = false;
    savingSupplier = false;

    constructor(
        private crmService: CrmService,
        private fb: FormBuilder,
        private snackBar: MatSnackBar
    ) {
        this.customerForm = this.fb.group({
            name: ['', Validators.required],
            email: [''],
            phone: [''],
            address: ['']
        });

        this.supplierForm = this.fb.group({
            name: ['', Validators.required],
            contactEmail: [''],
            phone: [''],
            address: ['']
        });
    }

    ngOnInit() {
        this.loadCustomers();
        this.loadSuppliers();
    }

    // --- Customers ---

    loadCustomers() {
        this.loadingCustomers = true;
        this.crmService.getCustomers().subscribe({
            next: (res) => { this.customers = res; this.loadingCustomers = false; },
            error: () => { this.loadingCustomers = false; this.snackBar.open('Failed to load customers', 'Dismiss', { duration: 3000 }); }
        });
    }

    viewCustomer(customer: CustomerDto) {
        this.selectedCustomer = customer;
        this.loadingCustomerScorecard = true;
        this.customerScorecard = null;
        this.crmService.getCustomerScorecard(customer.id).subscribe({
            next: (res) => { this.customerScorecard = res; this.loadingCustomerScorecard = false; },
            error: () => { this.loadingCustomerScorecard = false; }
        });
    }

    closeCustomerView() {
        this.selectedCustomer = null;
        this.customerScorecard = null;
    }

    toggleCustomerForm() {
        this.showCustomerForm = !this.showCustomerForm;
        this.customerForm.reset();
    }

    saveCustomer() {
        if (this.customerForm.invalid) return;
        this.savingCustomer = true;
        this.crmService.createCustomer(this.customerForm.value).subscribe({
            next: (res) => {
                this.savingCustomer = false;
                this.showCustomerForm = false;
                this.snackBar.open('Customer added successfully', 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
                this.loadCustomers();
            },
            error: () => {
                this.savingCustomer = false;
                this.snackBar.open('Error saving customer', 'Dismiss', { duration: 3000, panelClass: 'snack-error' });
            }
        });
    }

    // --- Suppliers ---

    loadSuppliers() {
        this.loadingSuppliers = true;
        this.crmService.getSuppliers().subscribe({
            next: (res) => { this.suppliers = res; this.loadingSuppliers = false; },
            error: () => { this.loadingSuppliers = false; this.snackBar.open('Failed to load suppliers', 'Dismiss', { duration: 3000 }); }
        });
    }

    viewSupplier(supplier: SupplierDto) {
        this.selectedSupplier = supplier;
        this.loadingSupplierScorecard = true;
        this.supplierScorecard = null;
        this.crmService.getSupplierScorecard(supplier.id).subscribe({
            next: (res) => { this.supplierScorecard = res; this.loadingSupplierScorecard = false; },
            error: () => { this.loadingSupplierScorecard = false; }
        });
    }

    closeSupplierView() {
        this.selectedSupplier = null;
        this.supplierScorecard = null;
    }

    toggleSupplierForm() {
        this.showSupplierForm = !this.showSupplierForm;
        this.supplierForm.reset();
    }

    saveSupplier() {
        if (this.supplierForm.invalid) return;
        this.savingSupplier = true;
        this.crmService.createSupplier(this.supplierForm.value).subscribe({
            next: (res) => {
                this.savingSupplier = false;
                this.showSupplierForm = false;
                this.snackBar.open('Supplier added successfully', 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
                this.loadSuppliers();
            },
            error: () => {
                this.savingSupplier = false;
                this.snackBar.open('Error saving supplier', 'Dismiss', { duration: 3000, panelClass: 'snack-error' });
            }
        });
    }
}
