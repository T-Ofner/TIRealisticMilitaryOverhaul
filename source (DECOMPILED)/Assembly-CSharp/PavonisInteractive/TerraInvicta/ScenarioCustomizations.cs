using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006E4 RID: 1764
	public class ScenarioCustomizations
	{
		// Token: 0x0600290C RID: 10508 RVA: 0x000DAE3C File Offset: 0x000D903C
		public ScenarioCustomizations Clone()
		{
			return (ScenarioCustomizations)base.MemberwiseClone();
		}

		// Token: 0x04001F1E RID: 7966
		public bool usingCustomizations;

		// Token: 0x04001F1F RID: 7967
		public bool customDifficulty;

		// Token: 0x04001F20 RID: 7968
		public Dictionary<string, ScenarioCustomizations.CustomFactionText> customFactionText = new Dictionary<string, ScenarioCustomizations.CustomFactionText>();

		// Token: 0x04001F21 RID: 7969
		public Dictionary<string, int> customFactionStartingNationGroup = new Dictionary<string, int>();

		// Token: 0x04001F22 RID: 7970
		public List<TICouncilorTypeTemplate> startingCouncilorProfessions = new List<TICouncilorTypeTemplate>();

		// Token: 0x04001F23 RID: 7971
		public List<bool> skipStartingCouncilors = new List<bool> { false, false };

		// Token: 0x04001F24 RID: 7972
		public bool usePlayerCountryForStartingCouncilor = true;

		// Token: 0x04001F25 RID: 7973
		public bool variableProjectUnlocks = true;

		// Token: 0x04001F26 RID: 7974
		public bool showTriggeredProjects;

		// Token: 0x04001F27 RID: 7975
		public bool addAlienAssaultCarrierFleet;

		// Token: 0x04001F28 RID: 7976
		public bool otherFactionStartingNations;

		// Token: 0x04001F29 RID: 7977
		public List<string> selectedFactionsForScenario = new List<string>();

		// Token: 0x04001F2A RID: 7978
		public float researchSpeedMultiplier = 1f;

		// Token: 0x04001F2B RID: 7979
		public int controlPointMaintenanceFreebieBonus;

		// Token: 0x04001F2C RID: 7980
		public int controlPointMaintenanceFreebieBonusAI;

		// Token: 0x04001F2D RID: 7981
		public float missionControlBonus;

		// Token: 0x04001F2E RID: 7982
		public float missionControlBonusAI;

		// Token: 0x04001F2F RID: 7983
		public float alienProgressionSpeed = 1f;

		// Token: 0x04001F30 RID: 7984
		public float miningProductivityMultiplier = 1f;

		// Token: 0x04001F31 RID: 7985
		public float nationalIPMultiplier = 1f;

		// Token: 0x04001F32 RID: 7986
		public int averageMonthlyEvents = 5;

		// Token: 0x04001F33 RID: 7987
		public bool cinematicCombatRealismDV;

		// Token: 0x04001F34 RID: 7988
		public bool cinematicCombatRealismScale;

		// Token: 0x04001F35 RID: 7989
		public bool canDisableFactions;

		// Token: 0x04001F36 RID: 7990
		public float miningRatePlayer = 1f;

		// Token: 0x04001F37 RID: 7991
		public float miningRateHumanAI = 1f;

		// Token: 0x04001F38 RID: 7992
		public float miningRateAlien = 1f;

		// Token: 0x04001F39 RID: 7993
		public float habConstructionSpeedPlayer = 1f;

		// Token: 0x04001F3A RID: 7994
		public float habConstructionSpeedHumanAI = 1f;

		// Token: 0x04001F3B RID: 7995
		public float habConstructionSpeedAlien = 1f;

		// Token: 0x04001F3C RID: 7996
		public float shipConstructionSpeedPlayer = 1f;

		// Token: 0x04001F3D RID: 7997
		public float shipConstructionSpeedHumanAI = 1f;

		// Token: 0x04001F3E RID: 7998
		public float shipConstructionSpeedAlien = 1f;

		// Token: 0x02000D04 RID: 3332
		public struct CustomFactionText
		{
			// Token: 0x06006E73 RID: 28275 RVA: 0x00301F84 File Offset: 0x00300184
			public CustomFactionText(string customDisplayName, string customAdjective, string customLeaderAddress, string customFleetNameBase, string customSmallShipNameListIdx, string customMediumShipNameListIdx, string customLargeShipNameListIdx, string customHabNameListIdx)
			{
				this.customDisplayName = customDisplayName;
				this.customAdjective = customAdjective;
				this.customLeaderAddress = customLeaderAddress;
				this.customFleetNameBase = customFleetNameBase;
				this.customSmallShipNameListIdx = customSmallShipNameListIdx;
				this.customMediumShipNameListIdx = customMediumShipNameListIdx;
				this.customLargeShipNameListIdx = customLargeShipNameListIdx;
				this.customHabNameListIdx = customHabNameListIdx;
			}

			// Token: 0x04004FAD RID: 20397
			public string customDisplayName;

			// Token: 0x04004FAE RID: 20398
			public string customAdjective;

			// Token: 0x04004FAF RID: 20399
			public string customLeaderAddress;

			// Token: 0x04004FB0 RID: 20400
			public string customFleetNameBase;

			// Token: 0x04004FB1 RID: 20401
			public string customSmallShipNameListIdx;

			// Token: 0x04004FB2 RID: 20402
			public string customMediumShipNameListIdx;

			// Token: 0x04004FB3 RID: 20403
			public string customLargeShipNameListIdx;

			// Token: 0x04004FB4 RID: 20404
			public string customHabNameListIdx;
		}
	}
}
