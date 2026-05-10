namespace FNT_Domain.PeriodoAggregates;

public partial class Gtvsdax
{
    /// <summary>
    /// Banner/concept code for to be retrieved
    /// </summary>
    public string GtvsdaxExternalCode { get; set; } = null!;

    /// <summary>
    /// The pre-determined SDA retrieval code
    /// </summary>
    public string GtvsdaxInternalCode { get; set; } = null!;

    /// <summary>
    /// The date column used for various reporting needs
    /// </summary>
    public DateTime? GtvsdaxReportingDate { get; set; }

    /// <summary>
    /// The hard-coded translation of the user defined external code, eg. Freshman, PUB for Public School, etc
    /// </summary>
    public string? GtvsdaxTranslationCode { get; set; }

    /// <summary>
    /// The sequence number for internal codes requiring multiple values
    /// </summary>
    public byte? GtvsdaxInternalCodeSeqno { get; set; }

    /// <summary>
    /// The group typing for translated or crosswalked values to specifically identify which grouping each series of codes belongs too
    /// </summary>
    public string GtvsdaxInternalCodeGroup { get; set; } = null!;

    /// <summary>
    /// The description of the SDA code/concept
    /// </summary>
    public string GtvsdaxDesc { get; set; } = null!;

    /// <summary>
    /// A Y in this field indicates that this row is required for production processing
    /// </summary>
    public string? GtvsdaxSysreqInd { get; set; }

    /// <summary>
    /// The last activity date for this row of data
    /// </summary>
    public DateTime GtvsdaxActivityDate { get; set; }

    /// <summary>
    /// USER ID: User ID of the person who created or last updated the row.
    /// </summary>
    public string? GtvsdaxUserId { get; set; }

    /// <summary>
    /// SYSTEM INDICATOR: Indicator which identifies the Banner System to which this entry belongs.
    /// </summary>
    public string? GtvsdaxSysiCode { get; set; }

    /// <summary>
    /// CONCEPT: Conceptual usage grouping for this entry.
    /// </summary>
    public string? GtvsdaxConcept { get; set; }

    /// <summary>
    /// COMMENTS: Comments related to this entry.
    /// </summary>
    public string? GtvsdaxComments { get; set; }

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long GtvsdaxSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long GtvsdaxVersion { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? GtvsdaxDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? GtvsdaxVpdiCode { get; set; }
}
