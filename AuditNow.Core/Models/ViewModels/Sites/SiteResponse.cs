using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.Sites;

public class SiteResponse
{
    public int SiteID { get; set; }
    public int AccountID { get; set; }
    public int? SiteFTPID { get; set; }
    public int? MenuTemplateID { get; set; }
    public string? SiteNumber { get; set; }
    public string? SiteName { get; set; }
    public int? BusinessTypeID { get; set; }
    public int? ParentSiteID { get; set; }
    public int LogoSameAsAccount { get; set; }
    public byte[]? Logo { get; set; }
    public string? LogoPath { get; set; }
    public string? Telephone { get; set; }
    public string? Fax { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? Address3 { get; set; }
    public string? Address4 { get; set; }
    public string? PostCode { get; set; }
    public int? GeoLocationID { get; set; }
    public string? OpenMF { get; set; }
    public string? CloseMF { get; set; }
    public string? OpenSat { get; set; }
    public string? CloseSat { get; set; }
    public string? OpenSun { get; set; }
    public string? CloseSun { get; set; }
    public DateTime? LastAuditDate { get; set; }
    public int? LastAuditorID { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; } 
    public bool UserParentLocation { get; set; }
    public bool LocationNotRequired { get; set; }  
    public bool Active { get; set; }
}
