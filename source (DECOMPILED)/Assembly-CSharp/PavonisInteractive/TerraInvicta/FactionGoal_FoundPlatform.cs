using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000736 RID: 1846
	public class FactionGoal_FoundPlatform : FactionGoal_FoundStation
	{
		// Token: 0x06002F00 RID: 12032 RVA: 0x001014EE File Offset: 0x000FF6EE
		public FactionGoal_FoundPlatform()
		{
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x001014F8 File Offset: 0x000FF6F8
		public FactionGoal_FoundPlatform(TIFactionState faction, int importance, TIOrbitState orbit, GoalType buildStationGoal, List<TIHabModuleTemplate> requiredModules, GoalType defendGoal)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.orbit = orbit;
			List<string> list;
			if (requiredModules == null)
			{
				list = null;
			}
			else
			{
				list = requiredModules.Select<TIHabModuleTemplate, string>((TIHabModuleTemplate x) => x.dataName).ToList<string>();
			}
			this.requiredModuleNames = list ?? new List<string>();
			this.subsequentGoals = new List<GoalType> { buildStationGoal, defendGoal };
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x0010157C File Offset: 0x000FF77C
		public static FactionGoal_FoundPlatform CreateGoal(FactionGoal_FoundPlatform p)
		{
			FactionGoal_FoundPlatform factionGoal_FoundPlatform = GameStateManager.CreateNewGameState<FactionGoal_FoundPlatform>();
			factionGoal_FoundPlatform.orbit = p.orbit;
			factionGoal_FoundPlatform.requiredModuleNames = new List<string>(p.requiredModuleNames);
			return factionGoal_FoundPlatform;
		}

		// Token: 0x06002F03 RID: 12035 RVA: 0x001015A0 File Offset: 0x000FF7A0
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_FoundPlatform>(base.ID, false);
		}

		// Token: 0x06002F04 RID: 12036 RVA: 0x001015AF File Offset: 0x000FF7AF
		public override GoalType GetGoalType()
		{
			return GoalType.FoundPlatform;
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06002F05 RID: 12037 RVA: 0x001015B2 File Offset: 0x000FF7B2
		public override List<Type> spaceOperations
		{
			get
			{
				return FactionGoal_FoundPlatform.spaceOps;
			}
		}

		// Token: 0x040021C2 RID: 8642
		private static readonly List<Type> spaceOps = new List<Type> { typeof(FoundPlatformOperation) };
	}
}
