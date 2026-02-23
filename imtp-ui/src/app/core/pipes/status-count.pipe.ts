import { Pipe, PipeTransform } from '@angular/core';
import { PurchaseOrderDto } from '../services/purchase-order.service';

@Pipe({ name: 'statusCount', standalone: true })
export class StatusCountPipe implements PipeTransform {
    transform(orders: PurchaseOrderDto[], status: string): number {
        return orders.filter(o => o.status === status).length;
    }
}
