namespace FNT_Domain.SedeAggregates;

/// <summary>
/// Campus Validation Table
/// </summary>
public partial class Stvcamp
{
    /// <summary>
    /// STVCAMP_DICD_CODE: District Identifier Code validated by form GTVDICD.
    /// </summary>
    public string StvcampCode { get; set; } = null!;

    /// <summary>
    /// This field defines the institution&quot;s campus associated with the campus code.
    /// </summary>
    public string? StvcampDesc { get; set; }

    /// <summary>
    /// This field identifies the most recent date a record was created or updated.
    /// </summary>
    public DateTime StvcampActivityDate { get; set; }

    /// <summary>
    /// District Identifier Code validated by HR form PTVDICD.
    /// </summary>
    public string? StvcampDicdCode { get; set; }

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long StvcampSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long StvcampVersion { get; set; }

    /// <summary>
    /// USER ID: The user ID of the person who inserted or last updated this record.
    /// </summary>
    public string? StvcampUserId { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? StvcampDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? StvcampVpdiCode { get; set; }

    /// <summary>
    /// UTC OFFSET:  Offset value to Universal Time (UTC) for campus.
    /// </summary>
    public string? StvcampUtcOffset { get; set; }

    /// <summary>
    /// TIMEZONE NAME: This field identifies the time zone in which campus resides.
    /// </summary>
    public string? StvcampTimezoneName { get; set; }

    public virtual ICollection<Sobcurr> Sobcurrs { get; set; } = new List<Sobcurr>();
}
