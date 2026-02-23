import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { Html5QrcodeScanner, Html5QrcodeScanType } from 'html5-qrcode';

@Component({
    selector: 'app-barcode-scanner',
    templateUrl: './barcode-scanner.html',
    styleUrls: ['./barcode-scanner.scss'],
    standalone: true,
    imports: [CommonModule, MatIconModule],
})
export class BarcodeScannerComponent implements OnInit, OnDestroy {
    private dialogRef = inject(MatDialogRef<BarcodeScannerComponent>);
    private scanner!: Html5QrcodeScanner;

    ngOnInit(): void {
        // We delay the initialization slightly to ensure the #qr-reader div is mounted in the DOM
        setTimeout(() => {
            this.initScanner();
        }, 100);
    }

    private initScanner(): void {
        this.scanner = new Html5QrcodeScanner(
            "qr-reader",
            {
                fps: 10,
                qrbox: { width: 250, height: 250 },
                supportedScanTypes: [Html5QrcodeScanType.SCAN_TYPE_CAMERA]
            },
            false
        );

        this.scanner.render(
            this.onScanSuccess.bind(this),
            this.onScanFailure.bind(this)
        );
    }

    onScanSuccess(decodedText: string, decodedResult: any): void {
        // The library may try to scan repeatedly, so we clear the scanner and return the result immediately
        if (this.scanner) {
            this.scanner.clear().then(() => {
                this.dialogRef.close(decodedText);
            }).catch(err => {
                console.error("Failed to clear scanner", err);
                this.dialogRef.close(decodedText);
            });
        } else {
            this.dialogRef.close(decodedText);
        }
    }

    onScanFailure(error: any): void {
        // Ignore routine framing errors, log them in dev if needed
    }

    closeDialog(): void {
        if (this.scanner) {
            this.scanner.clear().then(() => {
                this.dialogRef.close(null);
            }).catch(err => {
                this.dialogRef.close(null);
            });
        } else {
            this.dialogRef.close(null);
        }
    }

    ngOnDestroy(): void {
        // Ensure cleanup of the camera feed if the component is destroyed externally
        if (this.scanner) {
            this.scanner.clear().catch(() => { });
        }
    }
}
