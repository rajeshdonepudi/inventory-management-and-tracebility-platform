namespace IMTP.Domain.Enums
{
    public enum InventoryTransactionTypeEnum
    {
        OrderDeduction = 1,
        ReturnAddition = 2,
        ManualAdjustmentIncrease = 3,
        ManualAdjustmentDecrease = 4,
        BulkImport = 5,
        ExternalIntegration = 6,
        Reservation = 7,
        ReservationRelease = 8,
        TransferOut = 9,
        TransferIn = 10,
        PurchaseOrderReceipt = 11
    }
}
