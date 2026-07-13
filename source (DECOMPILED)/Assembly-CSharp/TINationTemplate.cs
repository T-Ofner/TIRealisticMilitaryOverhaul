using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020002A8 RID: 680
public class TINationTemplate : TIDataTemplate
{
	// Token: 0x17000138 RID: 312
	// (get) Token: 0x06000954 RID: 2388 RVA: 0x0002F7E0 File Offset: 0x0002D9E0
	public Color UIColor
	{
		get
		{
			return new Color(this.color.r, this.color.g, this.color.b, 0.65f);
		}
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x0002F810 File Offset: 0x0002DA10
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TINationState>();
		}
		return tigameState;
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x0002F834 File Offset: 0x0002DA34
	public string startUpDisplayName(string prefix)
	{
		if (string.IsNullOrEmpty(prefix))
		{
			return base.displayNameCurrentForStartScreen();
		}
		return Loc.T(new StringBuilder("TINationTemplate.displayName.").Append(base.dataName).Replace(prefix, "").ToString());
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x0002F86F File Offset: 0x0002DA6F
	public string startUpUnionDisplayName(string prefix)
	{
		if (string.IsNullOrEmpty(prefix))
		{
			return this.unionDisplayName;
		}
		return Loc.T(new StringBuilder("TINationTemplate.unionDisplayName.").Append(base.dataName).Replace(prefix, "").ToString());
	}

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x06000958 RID: 2392 RVA: 0x0002F8AC File Offset: 0x0002DAAC
	private string dName
	{
		get
		{
			if (this._dName == null)
			{
				if (GameControl.control.scenarioTemplate.scenarioPrefix != null && GameControl.control.scenarioTemplate.templatesToUseDefaultLocalization.Contains(base.GetType().ToString()))
				{
					this._dName = base.dataName.Replace(GameControl.control.scenarioTemplate.scenarioPrefix, "");
				}
				else
				{
					this._dName = base.dataName;
				}
			}
			return this._dName;
		}
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x06000959 RID: 2393 RVA: 0x0002F92C File Offset: 0x0002DB2C
	public override string displayName
	{
		get
		{
			if (this._displayName == null)
			{
				this._displayName = Loc.T(new StringBuilder("TINationTemplate.displayName.").Append(this.dName).ToString());
			}
			return this._displayName;
		}
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x0002F964 File Offset: 0x0002DB64
	public bool IsStartingUnion(List<TINationTemplate> nationsInScenario, List<string> completedProjectsInScenario)
	{
		return this.unionTrigger > 0 && (from x in TemplateManager.IterateByClass<TIBilateralTemplate>(false)
			where x.nation1 == this.dataName && x.relationType == BilateralRelationType.Claim && x.initialOwner && (this.unionTrigger == 2 || !x.initialColony) && x.BilateralIsInScenario_FromTemplates(nationsInScenario, completedProjectsInScenario, false)
			select x).Count<TIBilateralTemplate>() >= this.unionTrigger;
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x0002F9C0 File Offset: 0x0002DBC0
	public int StartingClaims(List<TINationTemplate> nationsInScenario, List<string> completedProjectsInScenario, bool countLockedClaims)
	{
		return (from x in TemplateManager.IterateByClass<TIBilateralTemplate>(false)
			where x.nation1 == this.dataName && x.relationType == BilateralRelationType.Claim && x.BilateralIsInScenario_FromTemplates(nationsInScenario, completedProjectsInScenario, countLockedClaims)
			select x).Count<TIBilateralTemplate>();
	}

	// Token: 0x1700013B RID: 315
	// (get) Token: 0x0600095C RID: 2396 RVA: 0x0002FA0B File Offset: 0x0002DC0B
	public string displayNameWithArticle
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".displayNameWithArticle.").Append(this.dName).ToString());
		}
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x0600095D RID: 2397 RVA: 0x0002FA3C File Offset: 0x0002DC3C
	public string nationAdjective
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".nationAdjective.").Append(this.dName).ToString());
		}
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x0600095E RID: 2398 RVA: 0x0002FA6D File Offset: 0x0002DC6D
	public string unionDisplayName
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".unionDisplayName.").Append(this.dName).ToString());
		}
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x0600095F RID: 2399 RVA: 0x0002FA9E File Offset: 0x0002DC9E
	public string unionDisplayNameWithArticle
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".unionDisplayNameWithArticle.").Append(this.dName).ToString());
		}
	}

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x06000960 RID: 2400 RVA: 0x0002FACF File Offset: 0x0002DCCF
	public string unionAdjective
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".unionAdjective.").Append(this.dName).ToString());
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x06000961 RID: 2401 RVA: 0x0002FB00 File Offset: 0x0002DD00
	public string displayNameWithArticleAndPlacePrep
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".displayNameWithArticlePrep.").Append(this.dName).ToString());
		}
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x06000962 RID: 2402 RVA: 0x0002FB31 File Offset: 0x0002DD31
	public string unionDisplayNameWithArticleAndPlacePrep
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".unionDisplayNameWithArticlePrep.").Append(this.dName).ToString());
		}
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x06000963 RID: 2403 RVA: 0x0002FB62 File Offset: 0x0002DD62
	public TIFactionState initialFaction
	{
		get
		{
			if (!(this.initialFactionStr != string.Empty))
			{
				return null;
			}
			return GameStateManager.FindByTemplate<TIFactionState>(this.initialFactionStr, false);
		}
	}

	// Token: 0x06000964 RID: 2404 RVA: 0x0002FB84 File Offset: 0x0002DD84
	public string GetUnionFlagResource()
	{
		if (!string.IsNullOrEmpty(this.unionFlagResource))
		{
			return this.unionFlagResource;
		}
		return this.flagResource;
	}

	// Token: 0x06000965 RID: 2405 RVA: 0x0002FBA0 File Offset: 0x0002DDA0
	public TIPriorityPresetTemplate priorityPreset(int index)
	{
		return TemplateManager.Find<TIPriorityPresetTemplate>(this.initialPriorityPreset[index], false);
	}

	// Token: 0x040007FC RID: 2044
	public Color color;

	// Token: 0x040007FD RID: 2045
	public int unionTrigger;

	// Token: 0x040007FE RID: 2046
	public bool aggregateNation;

	// Token: 0x040007FF RID: 2047
	public string flagResource = "";

	// Token: 0x04000800 RID: 2048
	public string unionFlagResource = "";

	// Token: 0x04000801 RID: 2049
	public float popGrowthModifier;

	// Token: 0x04000802 RID: 2050
	public float greenEconomy = 1f;

	// Token: 0x04000803 RID: 2051
	public double? initialGDP;

	// Token: 0x04000804 RID: 2052
	public float? cohesion;

	// Token: 0x04000805 RID: 2053
	public float? unrest;

	// Token: 0x04000806 RID: 2054
	public float? inequality;

	// Token: 0x04000807 RID: 2055
	public float? democracy;

	// Token: 0x04000808 RID: 2056
	public float? education;

	// Token: 0x04000809 RID: 2057
	public string spaceProgram;

	// Token: 0x0400080A RID: 2058
	public float? spaceFunding_year;

	// Token: 0x0400080B RID: 2059
	public float? miltech;

	// Token: 0x0400080C RID: 2060
	public float? nuclearWeapons;

	// Token: 0x0400080D RID: 2061
	public float? foundMilitaryIPs;

	// Token: 0x0400080E RID: 2062
	public float? initSpaceIPs;

	// Token: 0x0400080F RID: 2063
	public float? nuclearProgramIPs;

	// Token: 0x04000810 RID: 2064
	public float? buildNukeIPs;

	// Token: 0x04000811 RID: 2065
	public float? buildArmyIPs;

	// Token: 0x04000812 RID: 2066
	public float? buildNavyIPs;

	// Token: 0x04000813 RID: 2067
	public string[] initialPriorityPreset = new string[6];

	// Token: 0x04000814 RID: 2068
	public string[] tankSeries = new string[8];

	// Token: 0x04000815 RID: 2069
	public string initialFactionStr;

	// Token: 0x04000816 RID: 2070
	public int? yearofHighestGDP;

	// Token: 0x04000817 RID: 2071
	public float highestPerCapitaGDP = 1f;

	// Token: 0x04000818 RID: 2072
	public List<string> ISOCodes = new List<string>();

	// Token: 0x04000819 RID: 2073
	public string solarBody;

	// Token: 0x0400081A RID: 2074
	public int group;

	// Token: 0x0400081B RID: 2075
	private string _dName;
}
