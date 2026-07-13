using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000737 RID: 1847
	public class FactionGoal_FoundMaxStation : FactionGoal_FoundStation
	{
		// Token: 0x06002F07 RID: 12039 RVA: 0x001015D5 File Offset: 0x000FF7D5
		public FactionGoal_FoundMaxStation()
		{
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x001015E0 File Offset: 0x000FF7E0
		public FactionGoal_FoundMaxStation(TIFactionState faction, int importance, TIOrbitState orbit, GoalType buildStationGoal, List<TIHabModuleTemplate> requiredModules, GoalType defendGoal, bool setAsPrimaryHab = false, TIObjectiveTemplate objective = null)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.orbit = orbit;
			this.subsequentGoals = new List<GoalType> { buildStationGoal, defendGoal };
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
			base.setAsPrimaryHab = setAsPrimaryHab;
			this.objective = objective;
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x00101674 File Offset: 0x000FF874
		public static FactionGoal_FoundMaxStation CreateGoal(FactionGoal_FoundMaxStation p)
		{
			FactionGoal_FoundMaxStation factionGoal_FoundMaxStation = GameStateManager.CreateNewGameState<FactionGoal_FoundMaxStation>();
			factionGoal_FoundMaxStation.orbit = p.orbit;
			factionGoal_FoundMaxStation.requiredModuleNames = new List<string>(p.requiredModuleNames);
			factionGoal_FoundMaxStation.setAsPrimaryHab = p.setAsPrimaryHab;
			factionGoal_FoundMaxStation.objective = p.objective;
			return factionGoal_FoundMaxStation;
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x001016B0 File Offset: 0x000FF8B0
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_FoundMaxStation>(base.ID, false);
		}

		// Token: 0x06002F0B RID: 12043 RVA: 0x001016BF File Offset: 0x000FF8BF
		public override GoalType GetGoalType()
		{
			return GoalType.FoundMaxStation;
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06002F0C RID: 12044 RVA: 0x001016C2 File Offset: 0x000FF8C2
		public override List<Type> spaceOperations
		{
			get
			{
				return FactionGoal_FoundMaxStation.spaceOps;
			}
		}

		// Token: 0x040021C3 RID: 8643
		private static readonly List<Type> spaceOps = new List<Type>
		{
			typeof(FoundPlatformOperation),
			typeof(FoundOrbitalOperation),
			typeof(FoundRingOperation)
		};
	}
}
