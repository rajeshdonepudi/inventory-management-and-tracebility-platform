import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
    FormBuilder, FormGroup, Validators,
    ReactiveFormsModule, AbstractControl, ValidationErrors
} from '@angular/forms';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDividerModule } from '@angular/material/divider';

import { AuthService } from '../../core/services/auth.service';
import { AuthResponse } from '../../core/services/auth.service';

function passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const newPwd = control.get('newPassword')?.value;
    const confirm = control.get('confirmPassword')?.value;
    return newPwd && confirm && newPwd !== confirm ? { passwordMismatch: true } : null;
}

@Component({
    selector: 'app-profile',
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        MatCardModule,
        MatFormFieldModule,
        MatInputModule,
        MatButtonModule,
        MatIconModule,
        MatProgressSpinnerModule,
        MatSnackBarModule,
        MatDividerModule,
    ],
    templateUrl: './profile.html',
    styleUrl: './profile.scss',
})
export class ProfileComponent implements OnInit {
    private authService = inject(AuthService);
    private fb = inject(FormBuilder);
    private snackBar = inject(MatSnackBar);

    user: AuthResponse | null = null;

    profileForm!: FormGroup;
    profileLoading = false;

    passwordForm!: FormGroup;
    passwordLoading = false;
    hideCurrentPwd = true;
    hideNewPwd = true;
    hideConfirmPwd = true;

    ngOnInit(): void {
        this.user = this.authService.currentUserValue;

        this.profileForm = this.fb.group({
            firstName: [this.user?.firstName ?? '', Validators.required],
            lastName: [this.user?.lastName ?? '', Validators.required],
        });

        this.passwordForm = this.fb.group(
            {
                currentPassword: ['', Validators.required],
                newPassword: [
                    '',
                    [
                        Validators.required,
                        Validators.minLength(6),
                        Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$/),
                    ],
                ],
                confirmPassword: ['', Validators.required],
            },
            { validators: passwordMatchValidator }
        );
    }

    get initials(): string {
        const f = this.user?.firstName?.[0] ?? '';
        const l = this.user?.lastName?.[0] ?? '';
        return (f + l).toUpperCase() || '?';
    }

    saveProfile(): void {
        if (this.profileForm.invalid) return;
        this.profileLoading = true;

        this.authService.updateProfile(this.profileForm.value).subscribe({
            next: (updated: AuthResponse) => {
                this.user = updated;
                this.profileLoading = false;
                this.showSnack('✓ Profile updated successfully', 'success');
            },
            error: (err: any) => {
                this.profileLoading = false;
                this.showSnack(err?.error?.message || 'Failed to update profile.', 'error');
            },
        });
    }

    changePassword(): void {
        if (this.passwordForm.invalid) return;
        this.passwordLoading = true;

        const { currentPassword, newPassword } = this.passwordForm.value;
        this.authService.changePassword({ currentPassword, newPassword }).subscribe({
            next: () => {
                this.passwordLoading = false;
                this.passwordForm.reset();
                this.showSnack('✓ Password changed successfully', 'success');
            },
            error: (err: any) => {
                this.passwordLoading = false;
                this.showSnack(err?.error?.message || 'Failed to change password.', 'error');
            },
        });
    }

    private showSnack(msg: string, type: 'success' | 'error') {
        this.snackBar.open(msg, 'Dismiss', {
            duration: 4000,
            panelClass: type === 'success' ? 'snack-success' : 'snack-error',
        });
    }
}
