import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, RouterLinkActive } from '@angular/router';

import { MatToolbarModule } from '@angular/material/toolbar';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatBadgeModule } from '@angular/material/badge';
import { MatMenuModule } from '@angular/material/menu';
import { MatDividerModule } from '@angular/material/divider';
import { AuthService } from '../core/services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    RouterLinkActive,
    MatToolbarModule,
    MatSidenavModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
    MatTooltipModule,
    MatBadgeModule,
    MatMenuModule,
    MatDividerModule
  ],
  templateUrl: './layout.html',
  styleUrls: ['./layout.scss'],
})
export class LayoutComponent {
  isExpanded = true;
  isDarkTheme = true;
  currentTime = new Date();

  toggleTheme() {
    this.isDarkTheme = !this.isDarkTheme;
    if (this.isDarkTheme) {
      document.body.classList.remove('light-theme');
    } else {
      document.body.classList.add('light-theme');
    }
  }

  navGroups = [
    {
      group: 'Overview',
      items: [
        { path: '/', exact: true, icon: 'dashboard', label: 'Dashboard' },
        { path: '/crm', exact: false, icon: 'recent_actors', label: 'CRM & Contacts' },
        { path: '/reports', exact: false, icon: 'bar_chart', label: 'Reports' }
      ]
    },
    {
      group: 'Catalog & Purchasing',
      items: [
        { path: '/products', exact: false, icon: 'category', label: 'Products' },
        { path: '/purchase-orders', exact: false, icon: 'receipt_long', label: 'Purchase Orders' },
        { path: '/bulk-import', exact: false, icon: 'upload_file', label: 'Bulk Import' }
      ]
    },
    {
      group: 'Operations',
      items: [
        { path: '/sales-orders', exact: false, icon: 'shopping_cart', label: 'Sales Orders' },
        { path: '/inventory', exact: false, icon: 'inventory_2', label: 'Inventory' },
        { path: '/adjustments', exact: false, icon: 'assignment', label: 'Adjustments' }
      ]
    },
    {
      group: 'Settings',
      items: [
        { path: '/users', exact: false, icon: 'manage_accounts', label: 'Users' },
        { path: '/lab', exact: false, icon: 'science', label: 'Concurrency Lab' },
        { path: '/help', exact: false, icon: 'help_outline', label: 'Help & Docs' }
      ]
    }
  ];

  constructor(public authService: AuthService, private router: Router) { }
  toggle() {
    this.isExpanded = !this.isExpanded;
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
