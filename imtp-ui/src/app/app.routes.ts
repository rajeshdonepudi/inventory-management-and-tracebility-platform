import { Routes } from '@angular/router';
import { LayoutComponent } from './layout/layout';
import { DashboardComponent } from './features/dashboard/dashboard';
import { InventoryViewComponent } from './features/inventory/inventory-view/inventory-view';
import { AdjustmentsComponent } from './features/adjustments/adjustments';
import { ReportsComponent } from './features/reports/reports';
import { Login } from './features/auth/login/login';
import { RegisterComponent } from './features/auth/register/register';
import { ProfileComponent } from './features/profile/profile';
import { ProductsComponent } from './features/products/products';
import { BulkImportComponent } from './features/bulk-import/bulk-import';
import { UsersComponent } from './features/users/users';
import { PurchaseOrdersComponent } from './features/purchase-orders/purchase-orders';
import { authGuard } from './core/guards/auth.guard';
import { SalesOrdersComponent } from './features/sales-orders/sales-orders.component';
import { HelpComponent } from './features/help/help.component';
import { LabComponent } from './features/lab/lab.component';
import { CrmComponent } from './features/crm/crm';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'register', component: RegisterComponent },
  {
    path: '',
    component: LayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: '', component: DashboardComponent },
      { path: 'inventory', component: InventoryViewComponent },
      { path: 'adjustments', component: AdjustmentsComponent },
      { path: 'reports', component: ReportsComponent },
      { path: 'help', component: HelpComponent },
      { path: 'profile', component: ProfileComponent },
      { path: 'products', component: ProductsComponent },
      { path: 'sales-orders', component: SalesOrdersComponent },
      { path: 'bulk-import', component: BulkImportComponent },
      { path: 'users', component: UsersComponent },
      { path: 'purchase-orders', component: PurchaseOrdersComponent },
      { path: 'lab', component: LabComponent },
      { path: 'crm', component: CrmComponent },
    ],
  },
  { path: '**', redirectTo: '' }
];
