using System;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000366 RID: 870
public class TIMiningProfileTemplate : TIDataTemplate
{
	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x00051AFD File Offset: 0x0004FCFD
	public string description
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".description.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x06000FB9 RID: 4025 RVA: 0x00051B30 File Offset: 0x0004FD30
	public bool ZeroInBaseRange(FactionResource resource)
	{
		switch (resource)
		{
		case FactionResource.Water:
			return this.water_min <= 0f && this.water_mean - this.water_width / 2f <= 0f;
		case FactionResource.Volatiles:
			return this.volatiles_min <= 0f && this.volatiles_mean - this.volatiles_width / 2f <= 0f;
		case FactionResource.Metals:
			return this.metals_min <= 0f && this.metals_mean - this.metals_width / 2f <= 0f;
		case FactionResource.NobleMetals:
			return this.nobles_min <= 0f && this.nobles_mean - this.nobles_width / 2f <= 0f;
		case FactionResource.Fissiles:
			return this.fissiles_min <= 0f && this.fissiles_mean - this.fissiles_width / 2f <= 0f;
		default:
			return true;
		}
	}

	// Token: 0x06000FBA RID: 4026 RVA: 0x00051C40 File Offset: 0x0004FE40
	public static SiteProfileRating GetSiteProfileRating(float mean, float width, float min, float globalCap, bool prospected)
	{
		if (mean <= 0f && (prospected || (min <= 0f && width <= Mathf.Abs(mean))))
		{
			return SiteProfileRating.empty;
		}
		if (min <= 0f && !prospected)
		{
			return SiteProfileRating.possible;
		}
		if (mean <= globalCap * 0.333f)
		{
			return SiteProfileRating.low;
		}
		if (mean <= globalCap * 0.667f)
		{
			return SiteProfileRating.medium;
		}
		if (mean <= globalCap * 0.95f)
		{
			return SiteProfileRating.high;
		}
		return SiteProfileRating.max;
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x00051CA0 File Offset: 0x0004FEA0
	public string GetProfileRatingIconPath(FactionResource resource, bool inline, bool prospected)
	{
		SiteProfileRating siteProfileRating = SiteProfileRating.empty;
		switch (resource)
		{
		case FactionResource.Water:
			siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(this.water_mean, this.water_width, this.water_min, TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], prospected);
			break;
		case FactionResource.Volatiles:
			siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(this.volatiles_mean, this.volatiles_width, this.volatiles_min, TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], prospected);
			break;
		case FactionResource.Metals:
			siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(this.metals_mean, this.metals_width, this.metals_min, TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], prospected);
			break;
		case FactionResource.NobleMetals:
			siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(this.nobles_mean, this.nobles_width, this.nobles_min, TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], prospected);
			break;
		case FactionResource.Fissiles:
			siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(this.fissiles_mean, this.fissiles_width, this.fissiles_min, TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], prospected);
			break;
		}
		switch (siteProfileRating)
		{
		case SiteProfileRating.empty:
			if (!inline)
			{
				return TemplateManager.global.pathResNoneIcon;
			}
			return TemplateManager.global.zeroResourcesInlineSpritePath;
		case SiteProfileRating.possible:
			if (!inline)
			{
				return TemplateManager.global.pathResPossibleIcon;
			}
			return TemplateManager.global.unknownResourcesInlineSpritePath;
		case SiteProfileRating.low:
			if (!inline)
			{
				return TemplateManager.global.pathResLowIcon;
			}
			return TemplateManager.global.level1ResourcesInlineSpritePath;
		case SiteProfileRating.medium:
			if (!inline)
			{
				return TemplateManager.global.pathResMedIcon;
			}
			return TemplateManager.global.level2ResourcesInlineSpritePath;
		case SiteProfileRating.high:
			if (!inline)
			{
				return TemplateManager.global.pathResHighIcon;
			}
			return TemplateManager.global.level3ResourcesInlineSpritePath;
		case SiteProfileRating.max:
			if (!inline)
			{
				return TemplateManager.global.pathResMaxIcon;
			}
			return TemplateManager.global.level4ResourcesInlineSpritePath;
		default:
			return string.Empty;
		}
	}

	// Token: 0x04000FC2 RID: 4034
	public bool modifyBySize;

	// Token: 0x04000FC3 RID: 4035
	public int modelValue;

	// Token: 0x04000FC4 RID: 4036
	public float water_mean;

	// Token: 0x04000FC5 RID: 4037
	public float water_width;

	// Token: 0x04000FC6 RID: 4038
	public float water_min;

	// Token: 0x04000FC7 RID: 4039
	public float water_jump;

	// Token: 0x04000FC8 RID: 4040
	public float volatiles_mean;

	// Token: 0x04000FC9 RID: 4041
	public float volatiles_width;

	// Token: 0x04000FCA RID: 4042
	public float volatiles_min;

	// Token: 0x04000FCB RID: 4043
	public float volatiles_jump;

	// Token: 0x04000FCC RID: 4044
	public float metals_mean;

	// Token: 0x04000FCD RID: 4045
	public float metals_width;

	// Token: 0x04000FCE RID: 4046
	public float metals_min;

	// Token: 0x04000FCF RID: 4047
	public float metals_jump;

	// Token: 0x04000FD0 RID: 4048
	public float nobles_mean;

	// Token: 0x04000FD1 RID: 4049
	public float nobles_width;

	// Token: 0x04000FD2 RID: 4050
	public float nobles_min;

	// Token: 0x04000FD3 RID: 4051
	public float nobles_jump;

	// Token: 0x04000FD4 RID: 4052
	public float fissiles_mean;

	// Token: 0x04000FD5 RID: 4053
	public float fissiles_width;

	// Token: 0x04000FD6 RID: 4054
	public float fissiles_min;

	// Token: 0x04000FD7 RID: 4055
	public float fissiles_jump;
}
