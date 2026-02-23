import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AuthService } from '../../core/services/auth.service';

@Component({
    selector: 'app-add-user-dialog',
    standalone: true,
    imports: [
        CommonModule, ReactiveFormsModule,
        MatDialogModule, MatFormFieldModule, MatInputModule,
        MatButtonModule, MatSelectModule, MatIconModule, MatProgressSpinnerModule
    ],
    templateUrl: './add-user-dialog.html',
    styleUrls: ['./add-user-dialog.scss']
})
export class AddUserDialogComponent {
    private fb = inject(FormBuilder);
    private authService = inject(AuthService);
    public dialogRef = inject(MatDialogRef<AddUserDialogComponent>);

    form: FormGroup;
    submitting = false;
    error = '';
    availableRoles = ['Admin', 'Manager', 'Viewer'];
    hidePassword = true;

    constructor() {
        this.form = this.fb.group({
            firstName: ['', Validators.required],
            lastName: ['', Validators.required],
            email: ['', [Validators.required, Validators.email]],
            password: ['', [Validators.required, Validators.minLength(8)]],
            role: ['Viewer', Validators.required]
        });
    }

    submit() {
        if (this.form.invalid) return;

        this.submitting = true;
        this.error = '';

        this.authService.createUser(this.form.value).subscribe({
            next: (res) => {
                this.submitting = false;
                this.dialogRef.close(res.user);
            },
            error: (err) => {
                this.submitting = false;
                this.error = err?.error?.message || err?.error?.[0]?.description || 'Failed to create user.';
            }
        });
    }
}
