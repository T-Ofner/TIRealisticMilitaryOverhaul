using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000179 RID: 377
public class TICouncilorTypeTemplate : TIDataTemplate
{
	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x06000588 RID: 1416 RVA: 0x00019D21 File Offset: 0x00017F21
	public string description
	{
		get
		{
			return Loc.T(new StringBuilder("TICouncilorTypeTemplate.description.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x06000589 RID: 1417 RVA: 0x00019D42 File Offset: 0x00017F42
	private TITechTemplate unlockingTech
	{
		get
		{
			return TemplateManager.Find<TITechTemplate>(this.unlockingTechName, false);
		}
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x0600058A RID: 1418 RVA: 0x00019D50 File Offset: 0x00017F50
	public bool unlocked
	{
		get
		{
			return string.IsNullOrEmpty(this.unlockingTechName) || GameStateManager.GlobalResearch().IsTechFinished(this.unlockingTech);
		}
	}

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x0600058B RID: 1419 RVA: 0x00019D74 File Offset: 0x00017F74
	public List<TIMissionTemplate> missions
	{
		get
		{
			if (this._missions == null)
			{
				this._missions = new List<TIMissionTemplate>();
				foreach (string text in this.missionNames)
				{
					if (!string.IsNullOrEmpty(text))
					{
						TIMissionTemplate timissionTemplate = TemplateManager.Find<TIMissionTemplate>(text, false);
						if (timissionTemplate == null)
						{
							Log.Error("Bad json: " + text, Array.Empty<object>());
						}
						if (!this._missions.Contains(timissionTemplate))
						{
							this._missions.Add(timissionTemplate);
						}
					}
				}
			}
			return this._missions;
		}
	}

	// Token: 0x04000569 RID: 1385
	public string iconStr;

	// Token: 0x0400056A RID: 1386
	public float weight;

	// Token: 0x0400056B RID: 1387
	public string unlockingTechName;

	// Token: 0x0400056C RID: 1388
	public int basePersuasion;

	// Token: 0x0400056D RID: 1389
	public int baseEspionage;

	// Token: 0x0400056E RID: 1390
	public int baseCommand;

	// Token: 0x0400056F RID: 1391
	public int baseInvestigation;

	// Token: 0x04000570 RID: 1392
	public int baseScience;

	// Token: 0x04000571 RID: 1393
	public int baseAdministration;

	// Token: 0x04000572 RID: 1394
	public int baseSecurity;

	// Token: 0x04000573 RID: 1395
	public int baseLoyalty;

	// Token: 0x04000574 RID: 1396
	public int randPersuasion;

	// Token: 0x04000575 RID: 1397
	public int randEspionage;

	// Token: 0x04000576 RID: 1398
	public int randCommand;

	// Token: 0x04000577 RID: 1399
	public int randInvestigation;

	// Token: 0x04000578 RID: 1400
	public int randScience;

	// Token: 0x04000579 RID: 1401
	public int randAdministration;

	// Token: 0x0400057A RID: 1402
	public int randSecurity;

	// Token: 0x0400057B RID: 1403
	public int randLoyalty;

	// Token: 0x0400057C RID: 1404
	public List<FactionIdeology> affinities = new List<FactionIdeology>();

	// Token: 0x0400057D RID: 1405
	public List<FactionIdeology> antiAffinities = new List<FactionIdeology>();

	// Token: 0x0400057E RID: 1406
	public string[] missionNames;

	// Token: 0x0400057F RID: 1407
	public List<TIMissionTemplate> _missions;

	// Token: 0x04000580 RID: 1408
	public CouncilorAttribute[] keyStat;
}
