import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AuthService } from '../../core/services/auth.service';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { AddUserDialogComponent } from './add-user-dialog';

@Component({
    selector: 'app-users',
    standalone: true,
    imports: [
        CommonModule, FormsModule,
        MatCardModule, MatTableModule, MatSelectModule,
        MatProgressSpinnerModule, MatSnackBarModule,
        MatIconModule, MatButtonModule, MatDialogModule
    ],
    templateUrl: './users.html',
    styleUrl: './users.scss',
})
export class UsersComponent implements OnInit {
    private authService = inject(AuthService);
    private snackBar = inject(MatSnackBar);
    private dialog = inject(MatDialog);

    users: any[] = [];
    loading = true;
    updatingUserId: string | null = null;
    columns = ['name', 'email', 'role', 'actions'];
    availableRoles = ['Admin', 'Manager', 'Viewer'];

    ngOnInit(): void {
        this.loadUsers();
    }

    loadUsers(): void {
        this.loading = true;
        this.authService.getUsers().subscribe({
            next: (data) => {
                this.users = data;
                this.loading = false;
            },
            error: () => {
                this.snackBar.open('Failed to load users', 'Dismiss', { duration: 5000, panelClass: 'snack-error' });
                this.loading = false;
            }
        });
    }

    changeRole(user: any, newRole: string): void {
        if (user.role === newRole) return;
        this.updatingUserId = user.id;

        this.authService.updateUserRole(user.id, newRole).subscribe({
            next: () => {
                user.role = newRole;
                this.updatingUserId = null;
                this.snackBar.open(`User role updated to ${newRole}`, 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
            },
            error: (err) => {
                this.updatingUserId = null;
                this.snackBar.open(err?.error?.message || 'Failed to update role', 'Dismiss', { duration: 5000, panelClass: 'snack-error' });
                this.loadUsers(); // Refresh to reset select state
            }
        });
    }

    openAddUserDialog(): void {
        const dialogRef = this.dialog.open(AddUserDialogComponent, {
            width: '500px',
            autoFocus: false,
            panelClass: 'custom-dialog-container'
        });

        dialogRef.afterClosed().subscribe(newUser => {
            if (newUser) {
                this.snackBar.open(`User ${newUser.email} created successfully`, 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
                this.loadUsers();
            }
        });
    }
}
