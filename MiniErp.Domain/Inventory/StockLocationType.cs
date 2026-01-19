namespace MiniErp.Domain.Inventory;

public enum StockLocationType
{
    Own = 0,        // 自社
    Deposit = 1,    // 預け
    Consignment = 2,// 委託
    Custody = 3     // 預かり
}
