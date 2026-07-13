using System;
using System.Text;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000894 RID: 2196
	public class NationsScreenNationListItem_Data
	{
		// Token: 0x060052BE RID: 21182 RVA: 0x0024BF78 File Offset: 0x0024A178
		public void SetNationData(TINationState nationState)
		{
			this.nation = nationState;
			TIFactionState activePlayer = this.controller.activePlayer;
			this.nationName = this.nation.displayName;
			if (this.nation.inFederation)
			{
				this.federationName = this.nation.federation.displayName;
			}
			FactionIdeology ideology = this.nation.GetMostPopularIdeology(false).ideology;
			float num = this.nation.GetMostPopularFactionValue(false);
			float num2;
			this.nation.historyPublicOpinion[31].TryGetValue(ideology, out num2);
			TIFactionState factionByIdeology = TIFactionIdeologyTemplate.GetFactionByIdeology(ideology);
			if (ideology != FactionIdeology.Undecided)
			{
				this.mostPopularFactionForIcon = factionByIdeology;
			}
			else
			{
				this.mostPopularFactionForIcon = null;
			}
			this.mostPopularFactionValue = new StringBuilder(num.ToPercent("P0")).Append(NationInfoController.numberToArrow((double)(num - num2), (factionByIdeology == activePlayer) ? NationInfoController.WhatIsGood.upIsGood : NationInfoController.WhatIsGood.downIsGood, 0f, 5f)).ToString();
			float publicOpinionOfFaction = this.nation.GetPublicOpinionOfFaction(activePlayer.ideology);
			float num3;
			this.nation.historyPublicOpinion[31].TryGetValue(activePlayer.ideology.ideology, out num3);
			this.myFactionValue = new StringBuilder(publicOpinionOfFaction.ToPercent("P0")).Append(NationInfoController.numberToArrow((double)(publicOpinionOfFaction - num3), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.population = new StringBuilder(TIUtilities.FormatBigNumber((double)this.nation.population, 1, false)).Append(NationInfoController.numberToArrow((double)(this.nation.population_Millions - this.nation.historyPopulation[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.sustainability = new StringBuilder(TINationState.SustainabilityValueForDisplay(this.nation.sustainability)).Append(NationInfoController.numberToArrow((double)(-1f * (this.nation.sustainability - this.nation.historySustainability[31])), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.investmentPoints = new StringBuilder(TIUtilities.FormatSmallNumber(this.nation.BaseInvestmentPoints_month(), 2, 0, true, false)).Append(NationInfoController.numberToArrow((double)(this.nation.BaseInvestmentPoints_month() - this.nation.historyInvestmentPoints[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.government = new StringBuilder(TIUtilities.FormatSmallNumber(this.nation.democracy, 1, 0, true, false)).Append(NationInfoController.numberToArrow((double)(this.nation.democracy - this.nation.historyDemocracy[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.education = new StringBuilder(TIUtilities.FormatSmallNumber(this.nation.education, 1, 0, true, false)).Append(NationInfoController.numberToArrow((double)(this.nation.education - this.nation.historyEducation[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.inequality = new StringBuilder(TIUtilities.FormatSmallNumber(this.nation.inequality, 1, 0, true, false)).Append(NationInfoController.numberToArrow((double)(this.nation.inequality - this.nation.historyInequality[31]), NationInfoController.WhatIsGood.downIsGood, 0f, 5f)).ToString();
			this.cohesion = new StringBuilder(TIUtilities.FormatSmallNumber(this.nation.cohesion, 1, 0, true, false)).Append(NationInfoController.numberToArrow((double)(this.nation.cohesion - this.nation.historyCohesion[31]), NationInfoController.WhatIsGood.upOrMiddleIsGood, this.nation.cohesion, 5f)).Append(this.nation.CohesionRestStateInlineSpritePath()).ToString();
			this.unrest = new StringBuilder(TIUtilities.FormatSmallNumber(this.nation.unrest, 1, 0, true, false)).Append(NationInfoController.numberToArrow((double)(this.nation.unrest - this.nation.historyUnrest[31]), NationInfoController.WhatIsGood.downIsGood, 0f, 5f)).Append(this.nation.UnrestRestStateInlineSpritePath()).ToString();
			this.funding = new StringBuilder(TIUtilities.FormatBigOrSmallNumber(this.nation.spaceFunding_month, 1, 7, 0, false, false)).Append(NationInfoController.numberToArrow((double)(this.nation.spaceFunding_month - this.nation.historySpaceFunding[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.research = new StringBuilder(TIUtilities.FormatBigOrSmallNumber(this.nation.research_month, 1, 7, 0, false, false)).Append(NationInfoController.numberToArrow((double)(this.nation.research_month - this.nation.historyResearch[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.boost = new StringBuilder(TIUtilities.FormatBigOrSmallNumber(this.nation.boostIncome_month_dekatons, 1, 7, 0, false, false)).Append(NationInfoController.numberToArrow((double)(this.nation.boostIncome_month_dekatons - this.nation.historyBoost[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.missionControl = new StringBuilder(this.nation.currentMissionControl.ToString("N0")).Append(NationInfoController.numberToArrow((double)(this.nation.currentMissionControl - this.nation.historyMissionControl[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.warPeaceIcon = GameControl.assetLoader.LoadAsset<Sprite>(this.nation.atWar ? TemplateManager.global.pathWarIcon : TemplateManager.global.pathPeaceIcon);
			this.miltech = new StringBuilder(this.nation.military ? TIUtilities.FormatSmallNumber(this.nation.militaryTechLevel, 1, 0, true, false) : TemplateManager.global.noneIconInlineSpritePath).Append(NationInfoController.numberToArrow((double)(this.nation.militaryTechLevel - this.nation.historyMiltech[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.nukes = new StringBuilder(this.nation.nuclearProgram ? this.nation.numNuclearWeapons.ToString("N0") : TIGlobalConfig.globalConfig.noneIconInlineSpritePath).Append(NationInfoController.numberToArrow((double)(this.nation.numNuclearWeapons - this.nation.historyNukes[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).ToString();
			this.armies = this.nation.armies.Count.ToString("N0");
			this.navies = this.nation.numNavies.ToString("N0");
			this.stoFighters = this.nation.numSTOFighters.ToString("N0");
		}

		// Token: 0x0400380A RID: 14346
		public NationsScreenController controller;

		// Token: 0x0400380B RID: 14347
		public TIControlPoint controlPoint;

		// Token: 0x0400380C RID: 14348
		public TINationState nation;

		// Token: 0x0400380D RID: 14349
		public bool nationLine;

		// Token: 0x0400380E RID: 14350
		public bool showInList;

		// Token: 0x0400380F RID: 14351
		[Header("Nation Data")]
		public string nationName;

		// Token: 0x04003810 RID: 14352
		public string federationName;

		// Token: 0x04003811 RID: 14353
		public string mostPopularFactionValue;

		// Token: 0x04003812 RID: 14354
		public TIFactionState mostPopularFactionForIcon;

		// Token: 0x04003813 RID: 14355
		public string myFactionValue;

		// Token: 0x04003814 RID: 14356
		public string population;

		// Token: 0x04003815 RID: 14357
		public string investmentPoints;

		// Token: 0x04003816 RID: 14358
		public string perCapitaGDP;

		// Token: 0x04003817 RID: 14359
		public string sustainability;

		// Token: 0x04003818 RID: 14360
		public string government;

		// Token: 0x04003819 RID: 14361
		public string education;

		// Token: 0x0400381A RID: 14362
		public string inequality;

		// Token: 0x0400381B RID: 14363
		public string cohesion;

		// Token: 0x0400381C RID: 14364
		public string unrest;

		// Token: 0x0400381D RID: 14365
		public string funding;

		// Token: 0x0400381E RID: 14366
		public string research;

		// Token: 0x0400381F RID: 14367
		public string boost;

		// Token: 0x04003820 RID: 14368
		public string missionControl;

		// Token: 0x04003821 RID: 14369
		public Sprite warPeaceIcon;

		// Token: 0x04003822 RID: 14370
		public string miltech;

		// Token: 0x04003823 RID: 14371
		public string armies;

		// Token: 0x04003824 RID: 14372
		public string nukes;

		// Token: 0x04003825 RID: 14373
		public string navies;

		// Token: 0x04003826 RID: 14374
		public string stoFighters;
	}
}
