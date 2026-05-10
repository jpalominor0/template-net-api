
namespace FNT_Domain.NivelAggregates;

/// <summary>
/// Student Level Validation Table
/// </summary>
public partial class Stvlevl
{
    /// <summary>
    /// This field identifies the student level code referenced in the Catalog, Recruiting, Admissions, Gen Student, Registration, and Acad Hist Modules. Required value: 00 - Level Not Declared.
    /// </summary>
    public string StvlevlCode { get; set; } = null!;

    /// <summary>
    /// This field specifies the student level (e.g. undergraduate, graduate, professional) associated with the student level code.
    /// </summary>
    public string StvlevlDesc { get; set; } = null!;

    /// <summary>
    /// This field identifies the most recent date a record was created or updated.
    /// </summary>
    public DateTime StvlevlActivityDate { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvlevlAcadInd { get; set; }

    /// <summary>
    /// Continuing Education Indicator.
    /// </summary>
    public string StvlevlCeuInd { get; set; } = null!;

    /// <summary>
    /// System Required Indicator
    /// </summary>
    public string? StvlevlSystemReqInd { get; set; }

    /// <summary>
    /// The Voice Response message number assigned to the recorded message that describes the student level.
    /// </summary>
    public int? StvlevlVrMsgNo { get; set; }

    /// <summary>
    /// EDI Level Code
    /// </summary>
    public string? StvlevlEdiEquiv { get; set; }

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long StvlevlSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long StvlevlVersion { get; set; }

    /// <summary>
    /// USER ID: The user ID of the person who inserted or last updated this record.
    /// </summary>
    public string? StvlevlUserId { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? StvlevlDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? StvlevlVpdiCode { get; set; }
}
