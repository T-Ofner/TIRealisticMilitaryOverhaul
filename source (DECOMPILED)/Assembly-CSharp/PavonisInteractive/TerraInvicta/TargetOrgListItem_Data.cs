using System;
using System.Text;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000840 RID: 2112
	public class TargetOrgListItem_Data
	{
		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06004C8E RID: 19598 RVA: 0x00207575 File Offset: 0x00205775
		// (set) Token: 0x06004C8F RID: 19599 RVA: 0x0020757D File Offset: 0x0020577D
		public float toHitValue { get; private set; }

		// Token: 0x06004C90 RID: 19600 RVA: 0x00207588 File Offset: 0x00205788
		public void SetTargetOrgData(TIOrgState org, TICouncilorState targetingCouncilor, TIMissionTemplate missionTemplate, bool validTarget, CouncilorMissionCanvasController controller)
		{
			this.targetingCouncilor = targetingCouncilor;
			this.selectButtonText = Loc.T("UI.OrgTargeting.OrgSelect");
			if (targetingCouncilor != null && missionTemplate != null && validTarget)
			{
				this.toHitValue = missionTemplate.resolutionMethod.GetSuccessChance(missionTemplate, targetingCouncilor, org, 0f, false);
				this.successChance = missionTemplate.resolutionMethod.GetSuccessChanceString(missionTemplate, targetingCouncilor, org, 0f, false, 2);
			}
			else
			{
				this.toHitValue = -1f;
				this.successChance = string.Empty;
			}
			this.orgName = org.displayName;
			this.orgIcon = org.icon;
			this.orgDescription = org.description(true, GameControl.control.activePlayer, true, false);
			this.tier = org.tierStarsInline;
			if (org.assignedCouncilor != null)
			{
				this.owningCouncilorForeground = org.assignedCouncilor.GetIcon(false);
				this.owningCouncilorBackgroundColor = org.factionOrbit.template.color;
			}
			else
			{
				this.owningCouncilorForeground = org.factionOrbit.factionIcon128UI;
			}
			this.persuasion = ((org.persuasion != 0) ? TIUtilities.ForceValueSign((float)org.persuasion, false, false, "") : string.Empty);
			this.investigation = ((org.investigation != 0) ? TIUtilities.ForceValueSign((float)org.investigation, false, false, "") : string.Empty);
			this.espionage = ((org.espionage != 0) ? TIUtilities.ForceValueSign((float)org.espionage, false, false, "") : string.Empty);
			this.command = ((org.command != 0) ? TIUtilities.ForceValueSign((float)org.command, false, false, "") : string.Empty);
			this.administration = ((org.administration != 0) ? TIUtilities.ForceValueSign((float)org.administration, false, false, "") : string.Empty);
			this.science = ((org.science != 0) ? TIUtilities.ForceValueSign((float)org.science, false, false, "") : string.Empty);
			this.security = ((org.security != 0) ? TIUtilities.ForceValueSign((float)org.security, false, false, "") : string.Empty);
			this.money = ((org.incomeMoney_month != 0f) ? TIUtilities.ForceValueSign(org.incomeMoney_month, false, false, "") : string.Empty);
			this.influence = ((org.incomeInfluence_month != 0f) ? TIUtilities.ForceValueSign(org.incomeInfluence_month, false, false, "") : string.Empty);
			this.ops = ((org.incomeOps_month != 0f) ? TIUtilities.ForceValueSign(org.incomeOps_month, false, false, "") : string.Empty);
			this.research = ((org.incomeResearch_month != 0f) ? TIUtilities.ForceValueSign(org.incomeResearch_month, false, false, "") : string.Empty);
			this.boost = ((org.incomeBoost_month != 0f) ? TIUtilities.ForceValueSign(org.incomeBoost_month, false, false, "") : string.Empty);
			this.missionControl = ((org.incomeMissionControl != 0f) ? TIUtilities.ForceValueSign(org.incomeMissionControl, false, false, "") : string.Empty);
			this.projects = ((org.projectCapacityGranted != 0) ? TIUtilities.ForceValueSign((float)org.projectCapacityGranted, false, false, "") : string.Empty);
			this.priority_ECO = ((org.economyBonus != 0f) ? TIUtilities.ForceValueSign(org.economyBonus, org.economyBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.priority_WEL = ((org.welfareBonus != 0f) ? TIUtilities.ForceValueSign(org.welfareBonus, org.welfareBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.priority_ENV = ((org.environmentBonus != 0f) ? TIUtilities.ForceValueSign(org.environmentBonus, org.environmentBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.priority_KNO = ((org.knowledgeBonus != 0f) ? TIUtilities.ForceValueSign(org.knowledgeBonus, org.knowledgeBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.priority_GOV = ((org.governmentBonus != 0f) ? TIUtilities.ForceValueSign(org.governmentBonus, org.governmentBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.priority_UNI = ((org.unityBonus != 0f) ? TIUtilities.ForceValueSign(org.unityBonus, org.unityBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.priority_MIL = ((org.militaryBonus != 0f) ? TIUtilities.ForceValueSign(org.militaryBonus, org.militaryBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.priority_OPP = ((org.oppressionBonus != 0f) ? TIUtilities.ForceValueSign(org.oppressionBonus, org.oppressionBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.priority_FUN = ((org.spaceDevBonus != 0f) ? TIUtilities.ForceValueSign(org.spaceDevBonus, org.spaceDevBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.priority_SPO = ((org.spoilsBonus != 0f) ? TIUtilities.ForceValueSign(org.spoilsBonus, org.spoilsBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.priority_FLI = ((org.spaceflightBonus != 0f) ? TIUtilities.ForceValueSign(org.spaceflightBonus, org.spaceflightBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.priority_MC = ((org.MCBonus != 0f) ? TIUtilities.ForceValueSign(org.MCBonus, org.MCBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.miningBonus = ((org.miningBonus != 0f) ? TIUtilities.ForceValueSign(org.miningBonus, org.miningBonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood) : string.Empty);
			this.techBonus = ((org.techBonuses.Length != 0) ? new StringBuilder(TIGenericTechTemplate.categoryInlineSprite(org.techBonuses[0].category)).Append(TIUtilities.ForceValueSign(org.techBonuses[0].bonus, org.techBonuses[0].bonus.ToPercent("P0"), false, false, NationInfoController.WhatIsGood.upIsGood)).ToString() : string.Empty);
		}

		// Token: 0x04002EEC RID: 12012
		public bool showInList;

		// Token: 0x04002EED RID: 12013
		public CouncilorMissionCanvasController controller;

		// Token: 0x04002EEE RID: 12014
		public string selectButtonText;

		// Token: 0x04002EEF RID: 12015
		public string successChance;

		// Token: 0x04002EF0 RID: 12016
		public Sprite warningIcon;

		// Token: 0x04002EF1 RID: 12017
		public Color32 owningCouncilorBackgroundColor;

		// Token: 0x04002EF2 RID: 12018
		public Sprite owningCouncilorForeground;

		// Token: 0x04002EF3 RID: 12019
		public Sprite orgIcon;

		// Token: 0x04002EF4 RID: 12020
		public string tier;

		// Token: 0x04002EF5 RID: 12021
		public string orgName;

		// Token: 0x04002EF6 RID: 12022
		public string orgDescription;

		// Token: 0x04002EF7 RID: 12023
		public string persuasion;

		// Token: 0x04002EF8 RID: 12024
		public string investigation;

		// Token: 0x04002EF9 RID: 12025
		public string espionage;

		// Token: 0x04002EFA RID: 12026
		public string command;

		// Token: 0x04002EFB RID: 12027
		public string administration;

		// Token: 0x04002EFC RID: 12028
		public string science;

		// Token: 0x04002EFD RID: 12029
		public string security;

		// Token: 0x04002EFE RID: 12030
		public string money;

		// Token: 0x04002EFF RID: 12031
		public string influence;

		// Token: 0x04002F00 RID: 12032
		public string ops;

		// Token: 0x04002F01 RID: 12033
		public string research;

		// Token: 0x04002F02 RID: 12034
		public string boost;

		// Token: 0x04002F03 RID: 12035
		public string missionControl;

		// Token: 0x04002F04 RID: 12036
		public string projects;

		// Token: 0x04002F05 RID: 12037
		public string priority_ECO;

		// Token: 0x04002F06 RID: 12038
		public string priority_WEL;

		// Token: 0x04002F07 RID: 12039
		public string priority_ENV;

		// Token: 0x04002F08 RID: 12040
		public string priority_KNO;

		// Token: 0x04002F09 RID: 12041
		public string priority_GOV;

		// Token: 0x04002F0A RID: 12042
		public string priority_UNI;

		// Token: 0x04002F0B RID: 12043
		public string priority_MIL;

		// Token: 0x04002F0C RID: 12044
		public string priority_OPP;

		// Token: 0x04002F0D RID: 12045
		public string priority_FUN;

		// Token: 0x04002F0E RID: 12046
		public string priority_SPO;

		// Token: 0x04002F0F RID: 12047
		public string priority_FLI;

		// Token: 0x04002F10 RID: 12048
		public string priority_MC;

		// Token: 0x04002F11 RID: 12049
		public string miningBonus;

		// Token: 0x04002F12 RID: 12050
		public string techBonus;

		// Token: 0x04002F13 RID: 12051
		public string missionsTip;

		// Token: 0x04002F14 RID: 12052
		public TIOrgState org;

		// Token: 0x04002F15 RID: 12053
		public TICouncilorState targetingCouncilor;

		// Token: 0x04002F16 RID: 12054
		public TIMissionTemplate missionTemplate;

		// Token: 0x04002F17 RID: 12055
		public bool validTarget;
	}
}
