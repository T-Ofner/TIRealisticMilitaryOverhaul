using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002C7 RID: 711
public abstract class TIGenericTechTemplate : TIDataTemplate
{
	// Token: 0x06000A58 RID: 2648 RVA: 0x0003339D File Offset: 0x0003159D
	public string GetCategoryIconPath()
	{
		return TIGenericTechTemplate.PathTechCategoryIcon(this.techCategory);
	}

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x06000A59 RID: 2649 RVA: 0x000333AA File Offset: 0x000315AA
	public string categoryString
	{
		get
		{
			return TIGenericTechTemplate.GetTechCategoryString(this.techCategory);
		}
	}

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x06000A5A RID: 2650 RVA: 0x000333B7 File Offset: 0x000315B7
	public string categoryDescription
	{
		get
		{
			return Loc.T(new StringBuilder("UI.Science.CategoryDescription.").Append(this.techCategory.ToString()).ToString());
		}
	}

	// Token: 0x06000A5B RID: 2651 RVA: 0x000333E3 File Offset: 0x000315E3
	protected virtual string filteredDescription(TechBenefitsContext context)
	{
		if (!(this.description == "<skip/>") && context != TechBenefitsContext.Prospective)
		{
			return this.description;
		}
		return string.Empty;
	}

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00033406 File Offset: 0x00031606
	protected virtual string description
	{
		get
		{
			return Loc.T(this.descriptionPath);
		}
	}

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x06000A5D RID: 2653 RVA: 0x00033413 File Offset: 0x00031613
	protected string descriptionPath
	{
		get
		{
			return new StringBuilder(base.GetType().Name).Append(".description.").Append(base.dataName).ToString();
		}
	}

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0003343F File Offset: 0x0003163F
	public virtual string summary
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".summary.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x06000A5F RID: 2655 RVA: 0x00033470 File Offset: 0x00031670
	public string IconResource
	{
		get
		{
			if (!string.IsNullOrEmpty(this.iconResource))
			{
				return this.iconResource;
			}
			return this.GetCategoryIconPath();
		}
	}

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x06000A60 RID: 2656 RVA: 0x0003348C File Offset: 0x0003168C
	public string GetVoiceoverPath
	{
		get
		{
			if (!string.IsNullOrEmpty(this.voiceoverPath))
			{
				return this.voiceoverPath;
			}
			return base.dataName;
		}
	}

	// Token: 0x06000A61 RID: 2657 RVA: 0x000334A8 File Offset: 0x000316A8
	public static string GetTechCategoryString(TechCategory category)
	{
		return Loc.T(new StringBuilder("UI.Science.Category.").Append(category.ToString()).ToString());
	}

	// Token: 0x06000A62 RID: 2658 RVA: 0x000334D0 File Offset: 0x000316D0
	public static string GetTechCategoryDescription(TechCategory category)
	{
		return Loc.T(new StringBuilder("UI.Science.CategoryDescription.").Append(category.ToString()).ToString());
	}

	// Token: 0x06000A63 RID: 2659 RVA: 0x000334F8 File Offset: 0x000316F8
	public virtual string BenefitsDescription(TIFactionState faction, TechBenefitsContext benefitsContext, TIOrgState newOrg = null)
	{
		return string.Empty;
	}

	// Token: 0x06000A64 RID: 2660 RVA: 0x000334FF File Offset: 0x000316FF
	public virtual string WarningsDescription(TIFactionState faction, TechBenefitsContext context)
	{
		return string.Empty;
	}

	// Token: 0x06000A65 RID: 2661
	public abstract string GetCompletedIllustrationPath();

	// Token: 0x06000A66 RID: 2662
	public abstract bool isGlobalTech();

	// Token: 0x06000A67 RID: 2663
	public abstract bool isProject();

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00033506 File Offset: 0x00031706
	public virtual TITechTemplate ref_tech
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x06000A69 RID: 2665 RVA: 0x00033509 File Offset: 0x00031709
	public virtual TIProjectTemplate ref_project
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x06000A6A RID: 2666 RVA: 0x0003350C File Offset: 0x0003170C
	public bool noPrereqs
	{
		get
		{
			return this.prereqs.Count == 0 || string.IsNullOrEmpty(this.prereqs[0]);
		}
	}

	// Token: 0x06000A6B RID: 2667 RVA: 0x0003352E File Offset: 0x0003172E
	public virtual bool ShouldHide(TIFactionState faction)
	{
		return false;
	}

	// Token: 0x06000A6C RID: 2668 RVA: 0x00033531 File Offset: 0x00031731
	public void CachePrereqs()
	{
		List<TIGenericTechTemplate> techPrereqs = this.TechPrereqs;
	}

	// Token: 0x06000A6D RID: 2669 RVA: 0x0003353C File Offset: 0x0003173C
	public string GetFullDescription(TIFactionState faction, TechBenefitsContext context, TIOrgState newOrg = null, bool truncatedDescriptions = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = this.filteredDescription(context);
		if (!string.IsNullOrEmpty(text))
		{
			stringBuilder.AppendLine(text).AppendLine();
		}
		string text2 = this.WarningsDescription(faction, context);
		if (!string.IsNullOrEmpty(text2))
		{
			stringBuilder.AppendLine(text2);
		}
		string text3 = this.BenefitsDescription(faction, context, newOrg);
		if (!string.IsNullOrEmpty(text3))
		{
			stringBuilder.AppendLine(text3);
		}
		if (this.isProject())
		{
			stringBuilder.AppendLine().AppendLine(this.ref_project.AllUnlocksDetails(true, truncatedDescriptions));
		}
		return stringBuilder.Replace("\r\n\r\n\r\n", "\r\n\r\n").ToString();
	}

	// Token: 0x06000A6E RID: 2670 RVA: 0x000335D8 File Offset: 0x000317D8
	public static string PathTechCategoryIcon(TechCategory category)
	{
		switch (category)
		{
		case TechCategory.Materials:
			return TemplateManager.global.pathMaterialsIcon;
		case TechCategory.SpaceScience:
			return TemplateManager.global.pathSpaceScienceIcon;
		case TechCategory.Energy:
			return TemplateManager.global.pathEnergyIcon;
		case TechCategory.LifeScience:
			return TemplateManager.global.pathLifeScienceIcon;
		case TechCategory.MilitaryScience:
			return TemplateManager.global.pathMilitaryScienceIcon;
		case TechCategory.InformationScience:
			return TemplateManager.global.pathInformationScienceIcon;
		case TechCategory.SocialScience:
			return TemplateManager.global.pathSocialScienceIcon;
		case TechCategory.Xenology:
			return TemplateManager.global.pathXenologyIcon;
		default:
			return string.Empty;
		}
	}

	// Token: 0x06000A6F RID: 2671 RVA: 0x0003366C File Offset: 0x0003186C
	public static string categoryInlineSprite(TechCategory category)
	{
		switch (category)
		{
		case TechCategory.Materials:
			return TemplateManager.global.materialsTechInlineSpritePath;
		case TechCategory.SpaceScience:
			return TemplateManager.global.spaceTechInlineSpritePath;
		case TechCategory.Energy:
			return TemplateManager.global.energyTechInlineSpritePath;
		case TechCategory.LifeScience:
			return TemplateManager.global.lifeTechInlineSpritePath;
		case TechCategory.MilitaryScience:
			return TemplateManager.global.militaryTechInlineSpritePath;
		case TechCategory.InformationScience:
			return TemplateManager.global.informationTechInlineSpritePath;
		case TechCategory.SocialScience:
			return TemplateManager.global.socialTechInlineSpritePath;
		case TechCategory.Xenology:
			return TemplateManager.global.xenologyTechInlineSpritePath;
		default:
			return string.Empty;
		}
	}

	// Token: 0x06000A70 RID: 2672
	public abstract float GetResearchCost(TIFactionState faction);

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00033700 File Offset: 0x00031900
	public List<TIEffectTemplate> Effects
	{
		get
		{
			List<TIEffectTemplate> list = new List<TIEffectTemplate>();
			foreach (string text in this.effects)
			{
				if (!string.IsNullOrEmpty(text))
				{
					TIEffectTemplate tieffectTemplate = TemplateManager.Find<TIEffectTemplate>(text, false);
					if (tieffectTemplate != null)
					{
						list.Add(tieffectTemplate);
					}
					else
					{
						Log.Error("Bad effect Name in json: " + text + " in template " + base.dataName, Array.Empty<object>());
					}
				}
			}
			return list;
		}
	}

	// Token: 0x06000A72 RID: 2674 RVA: 0x00033790 File Offset: 0x00031990
	public string UnlockableTechString(TIFactionState faction, TechBenefitsContext benefitsContext)
	{
		List<TIGenericTechTemplate> list = new List<TIGenericTechTemplate>();
		List<TIProjectTemplate> list2 = new List<TIProjectTemplate>();
		list = (from x in this.UniqueGlobalTechUnlocks(faction)
			where !x.ShouldHide(faction)
			select x).ToList<TITechTemplate>().ConvertAll<TIGenericTechTemplate>((TITechTemplate x) => x);
		if (benefitsContext == TechBenefitsContext.JustCompleted)
		{
			list2 = (from x in this.UniqueProjectUnlocks(faction)
				where !x.ShouldHide(faction)
				select x).ToList<TIProjectTemplate>();
		}
		else
		{
			list.AddRange(from x in this.UniqueProjectUnlocks(faction)
				where !x.ShouldHide(faction)
				select x);
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (list.Count > 0)
		{
			if (benefitsContext == TechBenefitsContext.JustCompleted)
			{
				stringBuilder.AppendLine(Loc.T("UI.Science.CompletionUnlockedTech"));
			}
			else
			{
				stringBuilder.AppendLine(Loc.T("UI.Science.CompletionWillUnlock"));
			}
			foreach (TIGenericTechTemplate tigenericTechTemplate in list)
			{
				if (tigenericTechTemplate.isProject())
				{
					stringBuilder.Append(TemplateManager.global.projectsInlineSpritePath).Append(tigenericTechTemplate.displayName).Append(TIGenericTechTemplate.GetUnlockChanceString(tigenericTechTemplate.ref_project, faction))
						.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
				}
				else
				{
					stringBuilder.Append(tigenericTechTemplate.displayName).Append(Loc.T("UI.Global.SerialDividerWithSpace"));
				}
			}
			stringBuilder.Remove(stringBuilder.Length - 2, 2).AppendLine();
		}
		if (list2.Count > 0)
		{
			if (list.Count > 0)
			{
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendLine(Loc.T("UI.Science.CompletionUnlockedProject"));
			foreach (TIProjectTemplate tiprojectTemplate in list2)
			{
				stringBuilder.Append(TemplateManager.global.projectsInlineSpritePath).Append(tiprojectTemplate.displayName).Append(TIGenericTechTemplate.GetUnlockChanceString(tiprojectTemplate, faction))
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			stringBuilder.Remove(stringBuilder.Length - 2, 2).AppendLine();
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000A73 RID: 2675 RVA: 0x00033A00 File Offset: 0x00031C00
	public static string GetUnlockChanceString(TIProjectTemplate project, TIFactionState faction)
	{
		float num = faction.GetProjectUnlockChance(project, faction.TechContributionBonus(project)) / 100f;
		if (TIGlobalResearchState.UseHarshTechTree || faction.completedProjects.Contains(project))
		{
			return string.Empty;
		}
		if (num == 1f)
		{
			return TIUtilities.GreenLine(Loc.T("UI.Science.UnlockChance", new object[] { num.ToPercent("P0") }));
		}
		return TIUtilities.RedLine(Loc.T("UI.Science.UnlockChance", new object[] { num.ToPercent("P0") }));
	}

	// Token: 0x06000A74 RID: 2676 RVA: 0x00033A8C File Offset: 0x00031C8C
	public List<TITechTemplate> UniqueGlobalTechUnlocks(TIFactionState faction)
	{
		List<TITechTemplate> list = new List<TITechTemplate>();
		if (this.isGlobalTech())
		{
			List<TITechTemplate> list2 = new List<TITechTemplate>(TIGlobalResearchState.UnlockedTechs);
			List<TITechTemplate> list3 = new List<TITechTemplate>(TIGlobalResearchState.UnlockedTechs);
			List<TITechTemplate> list4 = new List<TITechTemplate>(TIGlobalResearchState.FinishedTechs());
			list4.Remove(this.ref_tech);
			foreach (TITechTemplate titechTemplate in list3)
			{
				if (titechTemplate.TechPrereqsSatisfied(list4))
				{
					list2.Remove(titechTemplate);
				}
			}
			list.AddRange(list2);
		}
		return list;
	}

	// Token: 0x06000A75 RID: 2677 RVA: 0x00033B2C File Offset: 0x00031D2C
	public List<TIProjectTemplate> UniqueProjectUnlocks(TIFactionState faction)
	{
		List<TIProjectTemplate> list = new List<TIProjectTemplate>(faction.completedProjects);
		List<TITechTemplate> list2 = new List<TITechTemplate>(TIGlobalResearchState.FinishedTechs());
		if (this.isProject() && !list.Contains(this.ref_project))
		{
			list.Add(this.ref_project);
		}
		else if (this.isGlobalTech() && !list2.Contains(this.ref_tech))
		{
			list2.Add(this.ref_tech);
		}
		List<TIProjectTemplate> list3 = new List<TIProjectTemplate>();
		foreach (TIProjectTemplate tiprojectTemplate in TemplateManager.IterateByClass<TIProjectTemplate>(true))
		{
			if ((tiprojectTemplate.TechPrereqs.Contains(this) || tiprojectTemplate.AltTechPrereq0 == this) && tiprojectTemplate.TechPrereqsSatisfied(list2, list) && tiprojectTemplate.FactionPrereqsSatisfied(faction) && tiprojectTemplate.MilestoneReqsSatisfied(faction) && tiprojectTemplate.ObjectivePrereqsSatisfied(faction) && tiprojectTemplate.UniquenessReqsSatisfied())
			{
				list3.Add(tiprojectTemplate);
			}
		}
		return list3;
	}

	// Token: 0x06000A76 RID: 2678 RVA: 0x00033C2C File Offset: 0x00031E2C
	public List<TIGenericTechTemplate> CompletionWillUnlock(TIFactionState faction)
	{
		List<TIGenericTechTemplate> list = new List<TIGenericTechTemplate>();
		List<TIProjectTemplate> list2 = new List<TIProjectTemplate>(faction.completedProjects);
		List<TITechTemplate> list3 = new List<TITechTemplate>(TIGlobalResearchState.FinishedTechs());
		if (this.isProject() && !list2.Contains(this.ref_project))
		{
			list2.Add(this.ref_project);
		}
		else if (this.isGlobalTech() && !list3.Contains(this.ref_tech))
		{
			list3.Add(this.ref_tech);
		}
		if (this.isGlobalTech())
		{
			List<TITechTemplate> list4 = new List<TITechTemplate>();
			List<TITechTemplate> list5 = new List<TITechTemplate>(TIGlobalResearchState.UnlockedTechs);
			foreach (TITechTemplate titechTemplate in TemplateManager.IterateByClass<TITechTemplate>(true))
			{
				if (!list5.Contains(titechTemplate) && !list3.Contains(titechTemplate) && (this.TechPrereqs.Contains(titechTemplate) || this.AltTechPrereq0 == titechTemplate) && titechTemplate.TechPrereqsSatisfied(list3))
				{
					list4.Add(titechTemplate);
				}
			}
			list.AddRange(list4);
		}
		List<TIProjectTemplate> list6 = new List<TIProjectTemplate>(faction.TriggeredProjects);
		List<TIProjectTemplate> list7 = new List<TIProjectTemplate>();
		foreach (TIProjectTemplate tiprojectTemplate in TemplateManager.IterateByClass<TIProjectTemplate>(true))
		{
			if (!list6.Contains(tiprojectTemplate) && !list2.Contains(tiprojectTemplate) && (this.TechPrereqs.Contains(tiprojectTemplate) || this.AltTechPrereq0 == tiprojectTemplate) && tiprojectTemplate.TechPrereqsSatisfied(list3, list2) && tiprojectTemplate.FactionPrereqsSatisfied(faction) && tiprojectTemplate.MilestoneReqsSatisfied(faction) && tiprojectTemplate.ObjectivePrereqsSatisfied(faction) && tiprojectTemplate.UniquenessReqsSatisfied())
			{
				list7.Add(tiprojectTemplate);
			}
		}
		list.AddRange(list7);
		return list;
	}

	// Token: 0x06000A77 RID: 2679 RVA: 0x00033E04 File Offset: 0x00032004
	public IEnumerable<TIGenericTechTemplate> GetAllDescendents()
	{
		new List<TIProjectTemplate>();
		return from x in TemplateManager.IterateByClass<TIProjectTemplate>(true)
			where x.TechPrereqs.Contains(this) || x.AltTechPrereq0 == this
			select x;
	}

	// Token: 0x06000A78 RID: 2680 RVA: 0x00033E24 File Offset: 0x00032024
	public IEnumerable<TIGenericTechTemplate> GetAllLockedDescendents(TIFactionState faction)
	{
		return from x in this.GetAllDescendents()
			where !faction.completedProjects.Contains(x)
			select x;
	}

	// Token: 0x06000A79 RID: 2681 RVA: 0x00033E58 File Offset: 0x00032058
	public bool LeadsToObjectiveProjects(TIFactionState faction)
	{
		TIGenericTechTemplate.<>c__DisplayClass54_0 CS$<>8__locals1 = new TIGenericTechTemplate.<>c__DisplayClass54_0();
		CS$<>8__locals1.faction = faction;
		IEnumerable<TIGenericTechTemplate> enumerable;
		bool flag = CS$<>8__locals1.<LeadsToObjectiveProjects>g__DirectlyGivesObjectiveProjects|0(this, out enumerable);
		enumerable = enumerable.ToList<TIGenericTechTemplate>();
		if (!flag)
		{
			flag = enumerable.Any<TIGenericTechTemplate>(delegate(TIGenericTechTemplate x)
			{
				IEnumerable<TIGenericTechTemplate> enumerable2;
				return base.<LeadsToObjectiveProjects>g__DirectlyGivesObjectiveProjects|0(x, out enumerable2);
			});
		}
		return flag;
	}

	// Token: 0x06000A7A RID: 2682 RVA: 0x00033E9C File Offset: 0x0003209C
	public List<TIGenericTechTemplate> AllPrereqFor(TIFactionState filterFaction, bool filterUnknownXenoProjects)
	{
		if (this._allPrereqFor == null)
		{
			List<TIGenericTechTemplate> list = new List<TIGenericTechTemplate>();
			if (!this.isProject())
			{
				foreach (TITechTemplate titechTemplate in TemplateManager.IterateByClass<TITechTemplate>(true))
				{
					if (titechTemplate.TechPrereqs.Contains(this))
					{
						list.Add(titechTemplate);
					}
					if (titechTemplate.AltTechPrereq0 == this)
					{
						list.Add(titechTemplate);
					}
				}
			}
			foreach (TIProjectTemplate tiprojectTemplate in TemplateManager.IterateByClass<TIProjectTemplate>(true))
			{
				if (!(filterFaction != null) || (tiprojectTemplate.FactionPrereqsSatisfied(filterFaction) && (!filterUnknownXenoProjects || tiprojectTemplate.techCategory != TechCategory.Xenology || filterFaction.availableProjects.Contains(tiprojectTemplate))))
				{
					if (tiprojectTemplate.TechPrereqs.Contains(this))
					{
						list.Add(tiprojectTemplate);
					}
					if (tiprojectTemplate.AltTechPrereq0 == this)
					{
						list.Add(tiprojectTemplate);
					}
				}
			}
			this._allPrereqFor = list.ToList<TIGenericTechTemplate>();
		}
		return this._allPrereqFor;
	}

	// Token: 0x06000A7B RID: 2683 RVA: 0x00033FC0 File Offset: 0x000321C0
	public string PrereqForStr_Archive(TIFactionState faction, bool withholdDirectUnlocks)
	{
		List<TIGenericTechTemplate> list = this.CompletionWillUnlock(faction);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag2 = false;
		IEnumerable<TITechTemplate> enumerable = TemplateManager.IterateByClass<TITechTemplate>(true);
		Func<TITechTemplate, bool> <>9__0;
		Func<TITechTemplate, bool> func;
		if ((func = <>9__0) == null)
		{
			func = (<>9__0 = (TITechTemplate x) => !x.ShouldHide(faction));
		}
		foreach (TITechTemplate titechTemplate in enumerable.Where<TITechTemplate>(func).ToList<TITechTemplate>())
		{
			if (!withholdDirectUnlocks || !list.Contains(titechTemplate))
			{
				bool flag3 = false;
				if (titechTemplate.AltTechPrereq0 != null && (titechTemplate.TechPrereqs[0] == this || titechTemplate.AltTechPrereq0 == this))
				{
					if (!flag2)
					{
						stringBuilder2.AppendLine(Loc.T("UI.Science.PrereqFor.Or.Tech"));
						flag2 = true;
					}
					stringBuilder2.Append(titechTemplate.displayName).Append(Loc.T("UI.Global.SerialDividerWithSpace"));
					flag3 = true;
				}
				if (!flag3 && titechTemplate.TechPrereqs.Contains(this))
				{
					if (!flag)
					{
						stringBuilder.AppendLine(Loc.T("UI.Science.PrereqFor.And.Tech"));
						flag = true;
					}
					stringBuilder.Append(titechTemplate.displayName).Append(Loc.T("UI.Global.SerialDividerWithSpace"));
				}
			}
		}
		StringBuilder stringBuilder3 = new StringBuilder();
		bool flag4 = false;
		StringBuilder stringBuilder4 = new StringBuilder();
		bool flag5 = false;
		IEnumerable<TIProjectTemplate> enumerable2 = TemplateManager.IterateByClass<TIProjectTemplate>(true);
		Func<TIProjectTemplate, bool> <>9__1;
		Func<TIProjectTemplate, bool> func2;
		if ((func2 = <>9__1) == null)
		{
			func2 = (<>9__1 = (TIProjectTemplate x) => !x.ShouldHide(faction));
		}
		foreach (TIProjectTemplate tiprojectTemplate in enumerable2.Where<TIProjectTemplate>(func2).ToList<TIProjectTemplate>())
		{
			if (!withholdDirectUnlocks || !list.Contains(tiprojectTemplate))
			{
				bool flag6 = false;
				if (tiprojectTemplate.AltTechPrereq0 != null && (tiprojectTemplate.TechPrereqs[0] == this || tiprojectTemplate.AltTechPrereq0 == this))
				{
					if (!flag5)
					{
						stringBuilder4.AppendLine(Loc.T("UI.Science.PrereqFor.Or.Project"));
						flag5 = true;
					}
					stringBuilder4.Append(tiprojectTemplate.displayName).Append(TIGenericTechTemplate.GetUnlockChanceString(tiprojectTemplate, faction)).Append(Loc.T("UI.Global.SerialDividerWithSpace"));
					flag6 = true;
				}
				if (!flag6 && tiprojectTemplate.TechPrereqs.Contains(this))
				{
					if (!flag4)
					{
						stringBuilder3.AppendLine(Loc.T("UI.Science.PrereqFor.And.Project"));
						flag4 = true;
					}
					stringBuilder3.Append(tiprojectTemplate.displayName).Append(TIGenericTechTemplate.GetUnlockChanceString(tiprojectTemplate, faction)).Append(Loc.T("UI.Global.SerialDividerWithSpace"));
				}
			}
		}
		if (flag)
		{
			stringBuilder.Remove(stringBuilder.Length - 2, 2).AppendLine();
		}
		if (flag2)
		{
			stringBuilder.AppendLine().Append(stringBuilder2.Remove(stringBuilder2.Length - 2, 2)).AppendLine();
		}
		if (flag4)
		{
			stringBuilder.AppendLine().Append(stringBuilder3.Remove(stringBuilder3.Length - 2, 2)).AppendLine();
		}
		if (flag5)
		{
			stringBuilder.AppendLine().Append(stringBuilder4.Remove(stringBuilder4.Length - 2, 2)).AppendLine();
		}
		return stringBuilder.ToString();
	}

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x06000A7C RID: 2684 RVA: 0x00034314 File Offset: 0x00032514
	public List<TIGenericTechTemplate> TechPrereqs
	{
		get
		{
			if (this.cachedTechPrereqs == null)
			{
				List<TIGenericTechTemplate> list = new List<TIGenericTechTemplate>();
				foreach (string text in this.prereqs)
				{
					if (!string.IsNullOrEmpty(text) && !(text == "PLACEHOLDER"))
					{
						TIGenericTechTemplate tigenericTechTemplate = TemplateManager.Find<TIGenericTechTemplate>(text, true);
						if (tigenericTechTemplate == null)
						{
							Log.Error("Bad tech prereq in json: " + text + " in template " + base.dataName, Array.Empty<object>());
						}
						else
						{
							list.Add(tigenericTechTemplate);
						}
					}
				}
				this.cachedTechPrereqs = list;
			}
			return this.cachedTechPrereqs;
		}
	}

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x06000A7D RID: 2685 RVA: 0x000343C8 File Offset: 0x000325C8
	public TIGenericTechTemplate AltTechPrereq0
	{
		get
		{
			if (!this.cachedAltPrereq)
			{
				if (!string.IsNullOrEmpty(this.altPrereq0))
				{
					TIGenericTechTemplate tigenericTechTemplate = TemplateManager.Find<TIGenericTechTemplate>(this.altPrereq0, true);
					if (tigenericTechTemplate != null)
					{
						this.cachedAltTechPrereq0 = tigenericTechTemplate;
						this.cachedAltPrereq = true;
						return tigenericTechTemplate;
					}
					Log.Error("Bad tech prereq in json: " + this.altPrereq0 + " in template " + base.dataName, Array.Empty<object>());
				}
				this.cachedAltPrereq = true;
				return null;
			}
			return this.cachedAltTechPrereq0;
		}
	}

	// Token: 0x06000A7E RID: 2686 RVA: 0x00034440 File Offset: 0x00032640
	protected List<TIDataTemplate> CodexUnlocks()
	{
		List<TIDataTemplate> list = new List<TIDataTemplate>();
		foreach (TICodexEntryTemplate ticodexEntryTemplate in TemplateManager.IterateByClass<TICodexEntryTemplate>(true))
		{
			if (ticodexEntryTemplate.unlockTech == base.dataName)
			{
				list.Add(ticodexEntryTemplate);
			}
		}
		foreach (TIMissionTemplate timissionTemplate in TemplateManager.IterateByClass<TIMissionTemplate>(true))
		{
			if (timissionTemplate.knowledgeProject == base.dataName)
			{
				list.Add(timissionTemplate);
			}
		}
		return list;
	}

	// Token: 0x06000A7F RID: 2687 RVA: 0x000344FC File Offset: 0x000326FC
	public bool SpaceExplorationTech()
	{
		return this.Effects.SelectMany<TIEffectTemplate, Context>((TIEffectTemplate x) => x.GetContexts()).Any<Context>((Context x) => TIFactionState.spaceRangeContexts.Contains(x));
	}

	// Token: 0x04000910 RID: 2320
	public TechCategory techCategory;

	// Token: 0x04000911 RID: 2321
	public TechRole AI_techRole;

	// Token: 0x04000912 RID: 2322
	public bool AI_criticalTech;

	// Token: 0x04000913 RID: 2323
	public List<string> prereqs = new List<string>();

	// Token: 0x04000914 RID: 2324
	public string altPrereq0;

	// Token: 0x04000915 RID: 2325
	public float researchCost;

	// Token: 0x04000916 RID: 2326
	public List<string> effects = new List<string>();

	// Token: 0x04000917 RID: 2327
	public string iconResource;

	// Token: 0x04000918 RID: 2328
	public string completedIllustrationPath;

	// Token: 0x04000919 RID: 2329
	public string voiceoverPath;

	// Token: 0x0400091A RID: 2330
	private List<TIGenericTechTemplate> _allPrereqFor;

	// Token: 0x0400091B RID: 2331
	private List<TIGenericTechTemplate> cachedTechPrereqs;

	// Token: 0x0400091C RID: 2332
	private TIGenericTechTemplate cachedAltTechPrereq0;

	// Token: 0x0400091D RID: 2333
	private bool cachedAltPrereq;
}
