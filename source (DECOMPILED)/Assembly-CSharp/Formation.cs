using System;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000174 RID: 372
public struct Formation
{
	// Token: 0x170000AD RID: 173
	// (get) Token: 0x0600054D RID: 1357 RVA: 0x00017C34 File Offset: 0x00015E34
	public TIFormationTemplate pattern
	{
		get
		{
			return TemplateManager.Find<TIFormationTemplate>(this.patternDataName, false);
		}
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x00017C42 File Offset: 0x00015E42
	public Formation(Formation formation)
	{
		this.patternDataName = formation.patternDataName;
		this.spacing = formation.spacing;
		this.concentration = formation.concentration;
		this.focus = formation.focus;
	}

	// Token: 0x0600054F RID: 1359 RVA: 0x00017C74 File Offset: 0x00015E74
	public Formation(string patternDataName, FormationFocus focus, FormationSpacing spacing, FormationConcentration concentration)
	{
		this.patternDataName = patternDataName;
		this.spacing = spacing;
		this.concentration = concentration;
		this.focus = focus;
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x00017C93 File Offset: 0x00015E93
	public static string spacingName(FormationSpacing spacing)
	{
		return Loc.T(new StringBuilder("TIFormationTemplate.Spacing.").Append(spacing.ToString()).ToString());
	}

	// Token: 0x06000551 RID: 1361 RVA: 0x00017CBB File Offset: 0x00015EBB
	public static string concentrationName(FormationConcentration concentration)
	{
		return Loc.T(new StringBuilder("TIFormationTemplate.Concentration.").Append(concentration.ToString()).ToString());
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x00017CE3 File Offset: 0x00015EE3
	public static string focusName(FormationFocus focus)
	{
		return Loc.T(new StringBuilder("TIFormationTemplate.Focus.").Append(focus.ToString()).ToString());
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x00017D0B File Offset: 0x00015F0B
	public static string patternName(string patternDataName)
	{
		return TemplateManager.Find<TIFormationTemplate>(patternDataName, false).displayName;
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x00017D19 File Offset: 0x00015F19
	public static string concentrationDescription(FormationConcentration concentration)
	{
		return Loc.T(new StringBuilder("TIFormationTemplate.Concentration.Desc.").Append(concentration.ToString()).ToString());
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x00017D41 File Offset: 0x00015F41
	public static string focusDescription(FormationFocus focus)
	{
		return Loc.T(new StringBuilder("TIFormationTemplate.Focus.Desc.").Append(focus.ToString()).ToString());
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x00017D69 File Offset: 0x00015F69
	public static string patternDescription(string patternDataname)
	{
		return Loc.T(new StringBuilder("TIFormationTemplate.Desc.").Append(patternDataname.ToString()).ToString());
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x06000557 RID: 1367 RVA: 0x00017D8C File Offset: 0x00015F8C
	public string displayName
	{
		get
		{
			return Loc.T("TIFormationTemplate.displayName", new object[]
			{
				Formation.spacingName(this.spacing),
				Formation.patternName(this.patternDataName),
				Formation.focusName(this.focus),
				Formation.concentrationName(this.concentration)
			});
		}
	}

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x06000558 RID: 1368 RVA: 0x00017DE1 File Offset: 0x00015FE1
	public string description
	{
		get
		{
			return Loc.T("TIFormationTemplate.description", new object[]
			{
				Formation.patternDescription(this.patternDataName),
				Formation.focusDescription(this.focus),
				Formation.concentrationDescription(this.concentration)
			});
		}
	}

	// Token: 0x04000537 RID: 1335
	public string patternDataName;

	// Token: 0x04000538 RID: 1336
	public FormationSpacing spacing;

	// Token: 0x04000539 RID: 1337
	public FormationConcentration concentration;

	// Token: 0x0400053A RID: 1338
	public FormationFocus focus;
}
