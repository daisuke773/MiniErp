namespace MiniErp.Domain.Common;

public abstract class AuditableEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = "";
    public string CreatedApp { get; set; } = "";

    public DateTime UpdatedAt { get; set; }
    public string UpdatedBy { get; set; } = "";
    public string UpdatedApp { get; set; } = "";
}
