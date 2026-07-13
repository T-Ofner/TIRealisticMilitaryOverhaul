using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000741 RID: 1857
	public class FactionGoal_BuildMiningBase : FactionGoal_BuildBase
	{
		// Token: 0x06002F7C RID: 12156 RVA: 0x00102CE8 File Offset: 0x00100EE8
		public FactionGoal_BuildMiningBase()
		{
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x00102CF0 File Offset: 0x00100EF0
		public FactionGoal_BuildMiningBase(TIFactionState faction, int importance, TIHabState hab)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.hab = hab;
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x00102D0D File Offset: 0x00100F0D
		public static FactionGoal_BuildMiningBase CreateGoal(FactionGoal_BuildMiningBase p)
		{
			FactionGoal_BuildMiningBase factionGoal_BuildMiningBase = GameStateManager.CreateNewGameState<FactionGoal_BuildMiningBase>();
			factionGoal_BuildMiningBase.hab = p.hab;
			return factionGoal_BuildMiningBase;
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x00102D20 File Offset: 0x00100F20
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_BuildMiningBase>(base.ID, false);
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06002F80 RID: 12160 RVA: 0x00102D2F File Offset: 0x00100F2F
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_BuildMiningBase.incompatibleHabGoals;
			}
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x00102D36 File Offset: 0x00100F36
		public override GoalType GetGoalType()
		{
			return GoalType.BuildMiningBase;
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x00102D3C File Offset: 0x00100F3C
		public override bool GoalFulfilled()
		{
			if (base.hab != null && base.hab.HasMine)
			{
				return base.hab.ActiveModules().FirstOrDefault<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.mine && x.tier == 3) != null;
			}
			return false;
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x00102D9B File Offset: 0x00100F9B
		public override List<TIHabModuleTemplate> RequiredModules()
		{
			return (from x in TemplateManager.IterateByClass<TIHabModuleTemplate>(true)
				where x.mine && x.EverAllowedForFaction(this.faction)
				select x).ToList<TIHabModuleTemplate>();
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x00102DB9 File Offset: 0x00100FB9
		public override List<TIHabModuleTemplate> allowedModules()
		{
			return (from x in base.hab.AllowedModules(this.faction)
				where x.coreModule || x.mine || x.powerSource || (x.allowsResupply && !x.allowsShipConstruction) || x.spaceCombatModule
				select x).ToList<TIHabModuleTemplate>();
		}

		// Token: 0x040021D1 RID: 8657
		private static readonly List<GoalType> incompatibleHabGoals = new List<GoalType>
		{
			GoalType.BuildFullBase,
			GoalType.BuildSpecialtyBase
		};
	}
}
