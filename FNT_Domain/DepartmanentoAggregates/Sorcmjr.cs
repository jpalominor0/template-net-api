namespace FNT_Domain.DepartamentoAggregates;

/// <summary>
/// Curriculum Major Rules.
/// </summary>
public partial class Sorcmjr
{
    /// <summary>
    /// Base Curriculum Rule Reference
    /// </summary>
    public int SorcmjrCurrRule { get; set; }

    /// <summary>
    /// Major/Department Rule Number
    /// </summary>
    public int SorcmjrCmjrRule { get; set; }

    /// <summary>
    /// Effective Term for Major/Department Rule
    /// </summary>
    public string SorcmjrTermCodeEff { get; set; } = null!;

    /// <summary>
    /// On-Off Indicator for Major/Department rule in Admissions
    /// </summary>
    public string SorcmjrAdmInd { get; set; } = null!;

    /// <summary>
    /// On-Off Indicator for Major/Department rule in Student
    /// </summary>
    public string SorcmjrStuInd { get; set; } = null!;

    /// <summary>
    /// On-Off Indicator for Major/Department rule in Academic History
    /// </summary>
    public string SorcmjrHisInd { get; set; } = null!;

    /// <summary>
    /// On-Off Indicator for Major/Department rule in Recruiting
    /// </summary>
    public string SorcmjrRecInd { get; set; } = null!;

    /// <summary>
    /// On-Off Indicator for Major/Department rule in Degree Audit
    /// </summary>
    public string SorcmjrDauInd { get; set; } = null!;

    /// <summary>
    /// Last Date Record was Modified
    /// </summary>
    public DateTime SorcmjrActivityDate { get; set; }

    /// <summary>
    /// Major Code Associated with the Major/Department Rule
    /// </summary>
    public string? SorcmjrMajrCode { get; set; }

    /// <summary>
    /// Department Code Associated with the Major/Department Rule
    /// </summary>
    public string? SorcmjrDeptCode { get; set; }

    /// <summary>
    /// EDI Degree Level Code associated with the Major Rule
    /// </summary>
    public string? SorcmjrDegrCde { get; set; }

    /// <summary>
    /// EDI Qualifier Code associated with the EDI Value
    /// </summary>
    public string? SorcmjrEdiQlfr { get; set; }

    /// <summary>
    /// EDI Field of Study Identifier associated with the Major Rule
    /// </summary>
    public string? SorcmjrEdiValue { get; set; }

    /// <summary>
    /// Indicator denoting whether the curriculum rule should display on Web LOV
    /// </summary>
    public string SorcmjrDispWebInd { get; set; } = null!;

    /// <summary>
    /// Curriculum Rule Description to be Displayed on web
    /// </summary>
    public string? SorcmjrDesc { get; set; }

    /// <summary>
    /// Indicator to Allow Automatic decision on Web Application
    /// </summary>
    public string SorcmjrAutoDecInd { get; set; } = null!;

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long SorcmjrSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long SorcmjrVersion { get; set; }

    /// <summary>
    /// USER ID: The user ID of the person who inserted or last updated this record.
    /// </summary>
    public string? SorcmjrUserId { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? SorcmjrDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? SorcmjrVpdiCode { get; set; }

    public virtual Sobcurr SorcmjrCurrRuleNavigation { get; set; } = null!;

    public virtual Stvdept? SorcmjrDeptCodeNavigation { get; set; }

    public virtual Stvterm SorcmjrTermCodeEffNavigation { get; set; } = null!;
}
