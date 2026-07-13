using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000742 RID: 1858
	public class FactionGoal_BuildSpecialtyBase : FactionGoal_BuildBase
	{
		// Token: 0x06002F87 RID: 12167 RVA: 0x00102E28 File Offset: 0x00101028
		public FactionGoal_BuildSpecialtyBase()
		{
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x00102E30 File Offset: 0x00101030
		public FactionGoal_BuildSpecialtyBase(TIFactionState faction, int importance, TIHabState hab, List<TIHabModuleTemplate> specialtyModules, bool setAsPrimaryHab, TIObjectiveTemplate objective = null)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.hab = hab;
			this.specialtyModuleDataNames = specialtyModules.Select<TIHabModuleTemplate, string>((TIHabModuleTemplate x) => x.dataName).ToList<string>();
			this.setAsPrimaryHab = setAsPrimaryHab;
			this.objective = objective;
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x00102E9C File Offset: 0x0010109C
		public static FactionGoal_BuildSpecialtyBase CreateGoal(FactionGoal_BuildSpecialtyBase p)
		{
			FactionGoal_BuildSpecialtyBase factionGoal_BuildSpecialtyBase = GameStateManager.CreateNewGameState<FactionGoal_BuildSpecialtyBase>();
			factionGoal_BuildSpecialtyBase.hab = p.hab;
			factionGoal_BuildSpecialtyBase.specialtyModuleDataNames = new List<string>(p.specialtyModuleDataNames);
			factionGoal_BuildSpecialtyBase.setAsPrimaryHab = p.setAsPrimaryHab;
			if (factionGoal_BuildSpecialtyBase.setAsPrimaryHab)
			{
				p.faction.primaryHab = factionGoal_BuildSpecialtyBase.hab;
			}
			factionGoal_BuildSpecialtyBase.objective = p.objective;
			return factionGoal_BuildSpecialtyBase;
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x00102EFE File Offset: 0x001010FE
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_BuildSpecialtyBase>(base.ID, false);
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x00102F0D File Offset: 0x0010110D
		public override GoalType GetGoalType()
		{
			return GoalType.BuildSpecialtyBase;
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x00102F11 File Offset: 0x00101111
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.hab == null || base.hab.archived || base.hab.faction != this.faction;
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x00102F50 File Offset: 0x00101150
		public override bool GoalFulfilled()
		{
			if (base.objectiveGoal)
			{
				return false;
			}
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

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06002F8E RID: 12174 RVA: 0x00102FDA File Offset: 0x001011DA
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_BuildSpecialtyBase.incompatibleHabGoals;
			}
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x00102FE1 File Offset: 0x001011E1
		public override List<TIHabModuleTemplate> RequiredModules()
		{
			return base.specialModules;
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x00102FE9 File Offset: 0x001011E9
		public override List<TIHabModuleTemplate> allowedModules()
		{
			return (from x in base.hab.AllowedModules(this.faction)
				where x.coreModule || x.powerSource || x.mine || x.spaceCombatModule || x.CombatTroops() || base.specialModules.Contains(x)
				select x).ToList<TIHabModuleTemplate>();
		}

		// Token: 0x040021D2 RID: 8658
		public bool setAsPrimaryHab;

		// Token: 0x040021D3 RID: 8659
		private static readonly List<GoalType> incompatibleHabGoals = new List<GoalType>
		{
			GoalType.BuildFullBase,
			GoalType.BuildMiningBase
		};
	}
}
