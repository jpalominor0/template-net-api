namespace FNT_Domain.PeriodoAggregates;

/// <summary>
/// Term Type Validation Table
/// </summary>
public partial class Stvtrmt
{
    /// <summary>
    /// Type of term, eg.  2 - semester, 4 - quarter.
    /// </summary>
    public string StvtrmtCode { get; set; } = null!;

    /// <summary>
    /// Specifies the type of term associated with term type code.
    /// </summary>
    public string StvtrmtDesc { get; set; } = null!;

    /// <summary>
    /// Most recent date record was created or updated.
    /// </summary>
    public DateTime StvtrmtActivityDate { get; set; }

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long StvtrmtSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long StvtrmtVersion { get; set; }

    /// <summary>
    /// USER ID: The user ID of the person who inserted or last updated this record.
    /// </summary>
    public string? StvtrmtUserId { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? StvtrmtDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? StvtrmtVpdiCode { get; set; }

    public virtual ICollection<Stvterm> Stvterms { get; set; } = new List<Stvterm>();
}
