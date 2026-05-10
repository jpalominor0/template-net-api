
using FNT_Domain.ProgramaAggregates;

namespace FNT_Domain.DegreeAggregates;

/// <summary>
/// Degree Code Validation Table
/// </summary>
public partial class Stvdegc
{
    /// <summary>
    /// This field identifies the degree code referenced in the Recruiting, Admissions, Gen. Student, Registration, Academic History and Degree Audit Modules. 000000 - Degree Not Declared.
    /// </summary>
    public string StvdegcCode { get; set; } = null!;

    /// <summary>
    /// This field specifies the degree (e.g. Bachelor of Business Administration, Master of Arts, Juris Doctor, etc.) associated with the degree code.
    /// </summary>
    public string? StvdegcDesc { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvdegcLevelOne { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvdegcLevelTwo { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvdegcLevelThree { get; set; }

    /// <summary>
    /// This field indicates whether the degree will count toward financial aid. Y - Count in financial aid.
    /// </summary>
    public string? StvdegcFaCountInd { get; set; }

    /// <summary>
    /// This field identifies the most recent date a record was created or updated.
    /// </summary>
    public DateTime StvdegcActivityDate { get; set; }

    /// <summary>
    /// Degree Award Catagory Code.
    /// </summary>
    public string? StvdegcAcatCode { get; set; }

    /// <summary>
    /// System Required Indicator
    /// </summary>
    public string? StvdegcSystemReqInd { get; set; }

    /// <summary>
    /// Degree Level Code.
    /// </summary>
    public string? StvdegcDlevCode { get; set; }

    /// <summary>
    /// The Voice Response message number assigned to the recorded message that describes the degree code.
    /// </summary>
    public int? StvdegcVrMsgNo { get; set; }

    /// <summary>
    /// Web display indicator
    /// </summary>
    public string StvdegcDispWebInd { get; set; } = null!;

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long StvdegcSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long StvdegcVersion { get; set; }

    /// <summary>
    /// USER ID: The user ID of the person who inserted or last updated this record.
    /// </summary>
    public string? StvdegcUserId { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? StvdegcDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? StvdegcVpdiCode { get; set; }

    public virtual ICollection<Smrprle> Smrprles { get; set; } = new List<Smrprle>();
}
