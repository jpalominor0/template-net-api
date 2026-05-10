namespace FNT_Domain.DepartamentoAggregates;

/// <summary>
/// Department Validation Table
/// </summary>
public partial class Stvdept
{
    /// <summary>
    /// This field identifies the department code referenced in the Catalog, Recruiting, Admissions, and Acad.  Hist.  Modules.  Required value: 0000 - Dept.  Not Declared.
    /// </summary>
    public string StvdeptCode { get; set; } = null!;

    /// <summary>
    /// This field specifies the department associated with the department code.
    /// </summary>
    public string StvdeptDesc { get; set; } = null!;

    /// <summary>
    /// This field identifies the most recent date a record was created or updated.
    /// </summary>
    public DateTime StvdeptActivityDate { get; set; }

    /// <summary>
    /// System Required Indicator
    /// </summary>
    public string? StvdeptSystemReqInd { get; set; }

    /// <summary>
    /// The Voice Response message number assigned to the recorded message that describes the department code.
    /// </summary>
    public int? StvdeptVrMsgNo { get; set; }

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long StvdeptSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long StvdeptVersion { get; set; }

    /// <summary>
    /// USER ID: The user ID of the person who inserted or last updated this record.
    /// </summary>
    public string? StvdeptUserId { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? StvdeptDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? StvdeptVpdiCode { get; set; }
}
