using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200073E RID: 1854
	public class FactionGoal_BuildSpecialtyStation : FactionGoal_BuildStation
	{
		// Token: 0x06002F61 RID: 12129 RVA: 0x0010292B File Offset: 0x00100B2B
		public FactionGoal_BuildSpecialtyStation()
		{
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x00102934 File Offset: 0x00100B34
		public FactionGoal_BuildSpecialtyStation(TIFactionState faction, int importance, TIHabState hab, List<TIHabModuleTemplate> specialtyModules, bool setAsPrimaryHab, TIObjectiveTemplate objective = null)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.hab = hab;
			this.setAsPrimaryHab = setAsPrimaryHab;
			this.specialtyModuleDataNames = specialtyModules.Select<TIHabModuleTemplate, string>((TIHabModuleTemplate x) => x.dataName).ToList<string>();
			this.objective = objective;
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x001029A0 File Offset: 0x00100BA0
		public static FactionGoal_BuildSpecialtyStation CreateGoal(FactionGoal_BuildSpecialtyStation p)
		{
			FactionGoal_BuildSpecialtyStation factionGoal_BuildSpecialtyStation = GameStateManager.CreateNewGameState<FactionGoal_BuildSpecialtyStation>();
			factionGoal_BuildSpecialtyStation.hab = p.hab;
			factionGoal_BuildSpecialtyStation.specialtyModuleDataNames = new List<string>(p.specialtyModuleDataNames);
			factionGoal_BuildSpecialtyStation.setAsPrimaryHab = p.setAsPrimaryHab;
			if (factionGoal_BuildSpecialtyStation.setAsPrimaryHab)
			{
				p.faction.primaryHab = factionGoal_BuildSpecialtyStation.hab;
			}
			factionGoal_BuildSpecialtyStation.objective = p.objective;
			return factionGoal_BuildSpecialtyStation;
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x00102A02 File Offset: 0x00100C02
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_BuildSpecialtyStation>(base.ID, false);
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x00102A11 File Offset: 0x00100C11
		public override GoalType GetGoalType()
		{
			return GoalType.BuildSpecialtyStation;
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x00102A15 File Offset: 0x00100C15
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.hab == null || base.hab.archived || base.hab.faction != this.faction;
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x00102A54 File Offset: 0x00100C54
		public override bool GoalFulfilled()
		{
			if (base.hab != null)
			{
				List<TIHabModuleState> list = base.hab.CompletedModules();
				if (base.hab.numActiveSectors == 5 && list.Count == TIHabState.maxModules(3))
				{
					if (list.TrueForAll((TIHabModuleState x) => x.tier == 3))
					{
						return list.Any<TIHabModuleState>((TIHabModuleState x) => base.specialModules.Contains(x.moduleTemplate));
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06002F68 RID: 12136 RVA: 0x00102AD4 File Offset: 0x00100CD4
		public override List<TIHabModuleTemplate> RequiredModules()
		{
			return base.specialModules;
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x00102ADC File Offset: 0x00100CDC
		public override List<TIHabModuleTemplate> allowedModules()
		{
			return (from x in base.hab.AllowedModules(this.faction)
				where x.coreModule || x.powerSource || x.spaceCombatModule || x.CombatTroops() || base.specialModules.Contains(x)
				select x).ToList<TIHabModuleTemplate>();
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06002F6A RID: 12138 RVA: 0x00102B05 File Offset: 0x00100D05
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_BuildSpecialtyStation.incompatibleGoalsForTarget;
			}
		}

		// Token: 0x040021CE RID: 8654
		public bool setAsPrimaryHab;

		// Token: 0x040021CF RID: 8655
		private static readonly List<GoalType> incompatibleGoalsForTarget = new List<GoalType>
		{
			GoalType.BuildFullStation,
			GoalType.BuildRefuellingStation
		};
	}
}
