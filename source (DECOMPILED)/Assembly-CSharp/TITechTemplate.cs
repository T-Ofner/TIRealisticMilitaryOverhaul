using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000352 RID: 850
public class TITechTemplate : TIGenericTechTemplate
{
	// Token: 0x1700018E RID: 398
	// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x0004A455 File Offset: 0x00048655
	public TechCategory TechCategory
	{
		get
		{
			return this.techCategory;
		}
	}

	// Token: 0x1700018F RID: 399
	// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x0004A460 File Offset: 0x00048660
	protected override string description
	{
		get
		{
			string quote = this.quote;
			if (string.IsNullOrEmpty(quote))
			{
				return Loc.T(new StringBuilder(base.GetType().Name).Append(".description.").Append(base.dataName).ToString());
			}
			return new StringBuilder(quote).AppendLine().AppendLine().AppendLine(Loc.T(new StringBuilder(base.GetType().Name).Append(".description.").Append(base.dataName).ToString()))
				.ToString();
		}
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x0004A4F5 File Offset: 0x000486F5
	public override bool isGlobalTech()
	{
		return true;
	}

	// Token: 0x06000EEB RID: 3819 RVA: 0x0004A4F8 File Offset: 0x000486F8
	public override bool isProject()
	{
		return false;
	}

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x06000EEC RID: 3820 RVA: 0x0004A4FB File Offset: 0x000486FB
	public override TITechTemplate ref_tech
	{
		get
		{
			return this;
		}
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x0004A4FE File Offset: 0x000486FE
	public override float GetResearchCost(TIFactionState faction)
	{
		return this.researchCost * (float)(this.endGameTech ? (1 + TIGlobalResearchState.globalResearch.endGameTechsCompletedByCategory[this.techCategory]) : 1) / TIGlobalValuesState.GetResearchSpeedModifier();
	}

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x06000EEE RID: 3822 RVA: 0x0004A530 File Offset: 0x00048730
	private string quote
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T(new StringBuilder("TITechTemplate.quote.").Append(base.dataName).ToString()));
			stringBuilder.Replace("{appeaseLeader}", Loc.T("TIFactionTemplate.fullLeader.AppeaseCouncil")).Replace("{destroyLeader}", Loc.T("TIFactionTemplate.fullLeader.DestroyCouncil")).Replace("{exploitLeader}", Loc.T("TIFactionTemplate.fullLeader.ExploitCouncil"))
				.Replace("{submitLeader}", Loc.T("TIFactionTemplate.fullLeader.SubmitCouncil"))
				.Replace("{resistLeader}", Loc.T("TIFactionTemplate.fullLeader.ResistCouncil"))
				.Replace("{cooperateLeader}", Loc.T("TIFactionTemplate.fullLeader.CooperateCouncil"))
				.Replace("{escapeLeader}", Loc.T("TIFactionTemplate.fullLeader.EscapeCouncil"));
			return stringBuilder.ToString();
		}
	}

	// Token: 0x06000EEF RID: 3823 RVA: 0x0004A5F4 File Offset: 0x000487F4
	public override string GetCompletedIllustrationPath()
	{
		if (!string.IsNullOrEmpty(this.completedIllustrationPath))
		{
			return this.completedIllustrationPath;
		}
		return TemplateManager.global.illus_techCompletePath[this.techCategory];
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x0004A61F File Offset: 0x0004881F
	public bool FinishedBeforeCampaignStart(int startYear)
	{
		return this.year > 0 && this.year < startYear;
	}

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x0004A638 File Offset: 0x00048838
	public List<string> orgTypeUnlocks
	{
		get
		{
			if (this._orgDataNameUnlocks == null)
			{
				this._orgDataNameUnlocks = new List<string>();
				foreach (TIOrgTemplate tiorgTemplate in TemplateManager.IterateByClass<TIOrgTemplate>(true))
				{
					if (tiorgTemplate.requiredTechName == base.dataName)
					{
						this._orgDataNameUnlocks.Add(tiorgTemplate.dataName);
					}
				}
			}
			return this._orgDataNameUnlocks;
		}
	}

	// Token: 0x06000EF2 RID: 3826 RVA: 0x0004A6BC File Offset: 0x000488BC
	public bool TechPrereqsSatisfied(List<TITechTemplate> finishedTechs)
	{
		List<TIGenericTechTemplate> techPrereqs = base.TechPrereqs;
		for (int i = 0; i < techPrereqs.Count; i++)
		{
			if (!finishedTechs.Contains(techPrereqs[i].ref_tech))
			{
				if (i == 0)
				{
					TIGenericTechTemplate altTechPrereq = base.AltTechPrereq0;
					if (altTechPrereq != null && altTechPrereq.isGlobalTech() && finishedTechs.Contains(altTechPrereq.ref_tech))
					{
						goto IL_0044;
					}
				}
				return false;
			}
			IL_0044:;
		}
		return true;
	}

	// Token: 0x06000EF3 RID: 3827 RVA: 0x0004A71C File Offset: 0x0004891C
	public override string BenefitsDescription(TIFactionState faction, TechBenefitsContext benefitsContext, TIOrgState newOrg = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		foreach (TIEffectTemplate tieffectTemplate in base.Effects)
		{
			string text = tieffectTemplate.description(faction, null);
			if (!string.IsNullOrEmpty(text))
			{
				flag = true;
				stringBuilder.AppendLine(text);
			}
		}
		if (base.Effects.Count > 0 && flag)
		{
			stringBuilder.AppendLine();
		}
		if (this.endGameTech)
		{
			stringBuilder.AppendLine(Loc.T("TITechTemplate.desc.EndGameReroll"));
		}
		if (benefitsContext == TechBenefitsContext.JustCompleted || benefitsContext == TechBenefitsContext.Archive)
		{
			if (this.orgTypeUnlocks.Count > 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Science.UnlocksOrgs")).AppendLine();
			}
			List<TIDataTemplate> list = base.CodexUnlocks();
			if (list.Count > 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Science.UnlocksCodexEntries"));
				foreach (TIDataTemplate tidataTemplate in list)
				{
					TICodexEntryTemplate ticodexEntryTemplate = tidataTemplate as TICodexEntryTemplate;
					if (ticodexEntryTemplate != null)
					{
						stringBuilder.AppendLine(ticodexEntryTemplate.titleText);
					}
					else
					{
						TIMissionTemplate timissionTemplate = tidataTemplate as TIMissionTemplate;
						if (timissionTemplate != null)
						{
							stringBuilder.AppendLine(timissionTemplate.displayName);
						}
					}
				}
				stringBuilder.AppendLine();
			}
		}
		switch (benefitsContext)
		{
		case TechBenefitsContext.Prospective:
			stringBuilder.AppendLine(base.UnlockableTechString(faction, benefitsContext));
			stringBuilder.AppendLine(base.PrereqForStr_Archive(faction, false));
			break;
		case TechBenefitsContext.JustCompleted:
			stringBuilder.AppendLine(base.UnlockableTechString(faction, benefitsContext));
			break;
		case TechBenefitsContext.Archive:
			stringBuilder.AppendLine(base.PrereqForStr_Archive(faction, false));
			break;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04000ED3 RID: 3795
	public int year;

	// Token: 0x04000ED4 RID: 3796
	public bool endGameTech;

	// Token: 0x04000ED5 RID: 3797
	private List<string> _orgDataNameUnlocks;
}
