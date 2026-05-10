
namespace FNT_Domain.ProgramaAggregates;

/// <summary>
/// Program Rules Table
/// </summary>
public partial class Smrprle
{
    /// <summary>
    /// A program code which will represent a specific university program.
    /// </summary>
    public string SmrprleProgram { get; set; } = null!;

    /// <summary>
    /// Program description which further describes program code.
    /// </summary>
    public string SmrprleProgramDesc { get; set; } = null!;

    /// <summary>
    /// Date of most recent activity.
    /// </summary>
    public DateTime SmrprleActivityDate { get; set; }

    /// <summary>
    /// Course Level Code.
    /// </summary>
    public string SmrprleLevlCode { get; set; } = null!;

    /// <summary>
    /// Curriculum indicator.
    /// </summary>
    public string SmrprleCurrInd { get; set; } = null!;

    /// <summary>
    /// Program locked indicator.
    /// </summary>
    public string SmrprleLockedInd { get; set; } = null!;

    /// <summary>
    /// Curriculum rules attachment.  Value will be (Y) if program is on SOACURR, and (N) if program is not on SOACURR.
    /// </summary>
    public string SmrprleCurrRuleInd { get; set; } = null!;

    /// <summary>
    /// Campus code.
    /// </summary>
    public string? SmrprleCampCode { get; set; }

    /// <summary>
    /// Required if program is curriculum dependent.
    /// </summary>
    public string? SmrprleCollCode { get; set; }

    /// <summary>
    /// Required if program is curriculum dependent.
    /// </summary>
    public string? SmrprleDegcCode { get; set; }

    /// <summary>
    /// Unique student identifier which may be present if this program has been designated as unique to a particular student
    /// </summary>
    public int? SmrprlePidm { get; set; }

    /// <summary>
    /// Student Level Code.
    /// </summary>
    public string SmrprleLevlCodeStu { get; set; } = null!;

    /// <summary>
    /// SMRPRLE_WEB_IND : This field indicates whether the Program code and/or description can be displayed on the web for what-if or degree shopping fucntionality.
    /// </summary>
    public string SmrprleWebInd { get; set; } = null!;

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long SmrprleSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long SmrprleVersion { get; set; }

    /// <summary>
    /// USER ID: The user ID of the person who inserted or last updated this record.
    /// </summary>
    public string? SmrprleUserId { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? SmrprleDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? SmrprleVpdiCode { get; set; }

    /// <summary>
    /// Program Rules Table Global Unique Identifier: Stores the global unique identifier for a program object
    /// </summary>
    public string? SmrprleGuid { get; set; }

    /// <summary>
    /// Program long description which further describes program code.
    /// </summary>
    public string? SmrprleDescription { get; set; }

    public virtual Stvcoll? SmrprleCollCodeNavigation { get; set; }

    public virtual Stvdegc? SmrprleDegcCodeNavigation { get; set; }

    public virtual Stvlevl SmrprleLevlCodeNavigation { get; set; } = null!;

    public virtual Stvlevl SmrprleLevlCodeStuNavigation { get; set; } = null!;
}
