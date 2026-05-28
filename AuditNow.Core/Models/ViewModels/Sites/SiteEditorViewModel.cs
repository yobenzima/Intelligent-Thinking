using System;

using AuditNow.Core.Common;
using AuditNow.Core.Models.ViewModels.Sites;

namespace AuditNow.Core.Models.ViewModels.Sites;

/// <summary>
/// Wrapper ViewModel for the site editor partial view
/// </summary>
public class SiteEditorViewModel
{
    public EditorMode Mode { get; init; }

    public Site? Site { get; init; }
    public UpdateSiteRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public int SiteID => Site?.SiteID ?? UpdateRequest?.SiteId ?? 0;
    public int AccountID => Site?.AccountID ?? UpdateRequest?.AccountID ?? 0;
    public string SiteName => Site?.SiteName ?? UpdateRequest?.SiteName ?? string.Empty;
    public string? SiteNumber => Site?.SiteNumber ?? UpdateRequest?.SiteNumber;
    public string? Address1 => Site?.Address1 ?? UpdateRequest?.Address1;
    public string? Address2 => Site?.Address2 ?? UpdateRequest?.Address2;
    public string? Address3 => Site?.Address3 ?? UpdateRequest?.Address3;
    public string? Address4 => Site?.Address4 ?? UpdateRequest?.Address4;
    public string? PostCode => Site?.PostCode ?? UpdateRequest?.PostCode;
    public string? Telephone => Site?.Telephone ?? UpdateRequest?.Telephone;
    public string? Fax => Site?.Fax ?? UpdateRequest?.Fax;
    public string? Email => Site?.Email ?? UpdateRequest?.Email;
    public string? Website => Site?.Website ?? UpdateRequest?.Website;
    public int? BusinessTypeID => Site?.BusinessTypeID ?? UpdateRequest?.BusinessTypeID;
    public int? ParentSiteID => Site?.ParentSiteID ?? UpdateRequest?.ParentSiteID;
    public int LogoSameAsAccount => Site?.LogoSameAsAccount ?? UpdateRequest?.LogoSameAsAccount ?? 0;
    public byte[]? LogoImage => Site?.Logo ?? UpdateRequest?.Logo;
    public string? LogoPath => Site?.LogoPath ?? UpdateRequest?.LogoPath;
    public int? GeoLocationID => Site?.GeoLocationID ?? UpdateRequest?.GeoLocationID;
    public string? OpenMF => Site?.OpenMF ?? UpdateRequest?.OpenMF;
    public string? CloseMF => Site?.CloseMF ?? UpdateRequest?.CloseMF;
    public string? OpenSat => Site?.OpenSat ?? UpdateRequest?.OpenSat;
    public string? CloseSat => Site?.CloseSat ?? UpdateRequest?.CloseSat;
    public string? OpenSun => Site?.OpenSun ?? UpdateRequest?.OpenSun;
    public string? CloseSun => Site?.CloseSun ?? UpdateRequest?.CloseSun;
    public bool Active => Site?.Active ?? true;

    public static SiteEditorViewModel ForView(Site site) =>
        new() { Mode = EditorMode.View, Site = site };

    public static SiteEditorViewModel ForEdit(Site site) =>
        new()
        {
            Mode = EditorMode.Edit,
            Site = site,
            UpdateRequest = new UpdateSiteRequest
            {
                SiteId = site.SiteID,
                AccountID = site.AccountID,
                SiteFTPID = site.SiteFTPID,
                MenuTemplateID = site.MenuTemplateID,
                SiteNumber = site.SiteNumber,
                SiteName = site.SiteName,
                BusinessTypeID = site.BusinessTypeID,
                ParentSiteID = site.ParentSiteID,
                LogoSameAsAccount = site.LogoSameAsAccount,
                Logo = site.Logo,
                LogoPath = site.LogoPath,
                Telephone = site.Telephone,
                Fax = site.Fax,
                Email = site.Email,
                Website = site.Website,
                Address1 = site.Address1,
                Address2 = site.Address2,
                Address3 = site.Address3,
                Address4 = site.Address4,
                PostCode = site.PostCode,
                GeoLocationID = site.GeoLocationID,
                OpenMF = site.OpenMF,
                CloseMF = site.CloseMF,
                OpenSat = site.OpenSat,
                CloseSat = site.CloseSat,
                OpenSun = site.OpenSun,
                CloseSun = site.CloseSun
            }
        };

    public static SiteEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, UpdateRequest = new UpdateSiteRequest() };
}