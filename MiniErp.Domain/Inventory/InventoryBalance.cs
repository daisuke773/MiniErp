using MiniErp.Domain.Common;

namespace MiniErp.Domain.Inventory;

/// <summary>
/// 在庫残高（MAPS: ZAIMS の“残高”相当）
/// </summary>
public class InventoryBalance : AuditableEntity
{
    // --- Key (MAPS: COM08, Z01, Z011, Z02, Z03, Z031) ---
    public string SiteCode { get; set; } = "";          // 拠点
    public string WarehouseCode { get; set; } = "";     // 倉庫
    public string SubCode { get; set; } = "";           // 補助コード（在庫場所=3の時は得意先等）
    public string ItemCode { get; set; } = "";          // 品目
    public StockLocationType LocationType { get; set; } // 在庫場所
    public string LotNo { get; set; } = "";             // ロット番号

    // --- Quantities ---
    public decimal PrevMonthQty { get; set; }           // 前月末在庫数
    public decimal InQtyThisMonth { get; set; }         // 当月入庫数
    public decimal OutQtyThisMonth { get; set; }        // 当月出庫数
    public decimal CurrentQty { get; set; }             // 現在庫数
    public decimal AllocatableQty { get; set; }         // 引当可能在庫数

    // --- Trace / QC ---
    public DateOnly? FirstReceiptDate { get; set; }     // 納入日(初回入庫日)
    public DateOnly? ExpirationDate { get; set; }       // 使用期限
    public string CertificateNo { get; set; } = "";     // 試験成績書番号
    public DateOnly? TestValidTo { get; set; }          // 試験有効期限
}
