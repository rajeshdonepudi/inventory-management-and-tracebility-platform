import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';

export interface ConfirmDialogData {
  title: string;
  message: string;
  confirmLabel?: string;
  cancelLabel?: string;
  isDestructive?: boolean;
}

@Component({
  selector: 'app-confirm-dialog',
  standalone: true,
  imports: [CommonModule, MatButtonModule, MatIconModule, MatDialogModule],
  template: `
    <h2 mat-dialog-title class="dialog-title">
      <mat-icon [class.text-red]="data.isDestructive" [class.text-blue]="!data.isDestructive">
        {{ data.isDestructive ? 'warning_amber' : 'help_outline' }}
      </mat-icon>
      {{ data.title }}
    </h2>
    <mat-dialog-content class="dialog-content">
      <p [innerHTML]="data.message"></p>
    </mat-dialog-content>
    <mat-dialog-actions align="end" class="dialog-actions">
      <button mat-button mat-dialog-close class="cancel-btn">
        {{ data.cancelLabel || 'Cancel' }}
      </button>
      <button mat-raised-button 
             [color]="data.isDestructive ? 'warn' : 'primary'"
             [mat-dialog-close]="true"
             [class.red-btn]="data.isDestructive"
             [class.blue-btn]="!data.isDestructive">
        {{ data.confirmLabel || 'Confirm' }}
      </button>
    </mat-dialog-actions>
  `,
  styles: [`
    :host {
      display: block;
      /* Inherit theme variables for text colors */
      --dialog-text: var(--text-primary, #f8fafc);
      --dialog-muted: var(--text-secondary, #94a3b8);
      --dialog-border: var(--border-subtle, rgba(51, 65, 85, 0.5));
    }

    /* Target the actual Mat-Dialog Container with global variables */
    ::ng-deep .mat-mdc-dialog-container .mdc-dialog__surface {
        background-color: var(--bg-surface, #1e293b) !important;
        background: var(--bg-surface, #1e293b) !important;
        border: 1px solid var(--border-subtle, rgba(51, 65, 85, 0.5)) !important;
        box-shadow: var(--shadow-card) !important;
    }

    .dialog-title {
      display: flex;
      align-items: center;
      gap: 12px;
      margin: 0;
      padding: 24px 24px 16px;
      font-size: 20px;
      font-weight: 600;
      font-family: 'Inter', sans-serif;
      color: var(--dialog-text);
      
      mat-icon {
        font-size: 28px;
        width: 28px;
        height: 28px;
        
        &.text-red { color: #ef4444; }
        &.text-blue { color: #3b82f6; }
      }
    }

    .dialog-content {
      padding: 0 24px 24px;
      margin: 0;
      color: var(--dialog-muted);
      font-size: 14px;
      line-height: 1.6;
      font-family: 'Inter', sans-serif;
      white-space: pre-wrap;
    }

    .dialog-actions {
      margin: 0;
      padding: 16px 24px;
      /* Use a slightly darker/lighter inset based on theme */
      background: var(--bg-input, rgba(15, 23, 42, 0.4));
      border-top: 1px solid var(--dialog-border);
      gap: 12px;

      button {
        font-family: 'Inter', sans-serif;
        font-weight: 500;
        letter-spacing: 0.3px;
        padding: 0 20px;
        border-radius: 6px;
      }
      
      .cancel-btn {
        color: var(--dialog-muted);
        background: transparent;
        &:hover { background: var(--bg-card-hover, rgba(255, 255, 255, 0.05)); }
      }

      .red-btn {
        background: linear-gradient(135deg, #ef4444, #b91c1c) !important;
        box-shadow: 0 3px 12px rgba(239, 68, 68, 0.3) !important;
        color: white !important;
      }
      
      .blue-btn {
        background: linear-gradient(135deg, #3b82f6, #2563eb) !important;
        box-shadow: 0 3px 12px rgba(59, 130, 246, 0.3) !important;
        color: white !important;
      }
    }
  `]
})
export class ConfirmDialog {
  constructor(
    public dialogRef: MatDialogRef<ConfirmDialog>,
    @Inject(MAT_DIALOG_DATA) public data: ConfirmDialogData
  ) { }
}
