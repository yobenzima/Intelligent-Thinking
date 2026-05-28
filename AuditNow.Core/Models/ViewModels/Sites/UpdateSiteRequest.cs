using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.Sites;

public class UpdateSiteRequest
{
    public int SiteId { get; init; }
    public int AccountID { get; init; }
    public int? SiteFTPID { get; init; }
    public int? MenuTemplateID { get; init; }
    public string? SiteNumber { get; init; }
    public string? SiteName { get; init; }
    public int? BusinessTypeID { get; init; }
    public int? ParentSiteID { get; init; }
    public int LogoSameAsAccount { get; init; }
    public byte[]? Logo { get; init; }
    public string? LogoPath { get; init; }
    public string? Telephone { get; init; }
    public string? Fax { get; init; }
    public string? Email { get; init; }
    public string? Website { get; init; }
    public string? Address1 { get; init; }
    public string? Address2 { get; init; }
    public string? Address3 { get; init; }
    public string? Address4 { get; init; }
    public string? PostCode { get; init; }
    public int? GeoLocationID { get; init; }
    public string? OpenMF { get; init; }
    public string? CloseMF { get; init; }
    public string? OpenSat { get; init; }
    public string? CloseSat { get; init; }
    public string? OpenSun { get; init; }
    public string? CloseSun { get; init; }
    public DateTime? LastAuditDate { get; set; }
    public int? LastAuditorID { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool UserParentLocation { get; set; }
    public bool LocationNotRequired { get; set; }
    public bool Active { get; set; }
}
