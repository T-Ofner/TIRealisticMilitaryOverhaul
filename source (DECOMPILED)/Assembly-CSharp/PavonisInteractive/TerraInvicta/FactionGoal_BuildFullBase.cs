using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000740 RID: 1856
	public class FactionGoal_BuildFullBase : FactionGoal_BuildBase
	{
		// Token: 0x06002F71 RID: 12145 RVA: 0x00102BC4 File Offset: 0x00100DC4
		public FactionGoal_BuildFullBase()
		{
		}

		// Token: 0x06002F72 RID: 12146 RVA: 0x00102BCC File Offset: 0x00100DCC
		public FactionGoal_BuildFullBase(TIFactionState faction, int importance, TIHabState hab)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.hab = hab;
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x00102BE9 File Offset: 0x00100DE9
		public static FactionGoal_BuildFullBase CreateGoal(FactionGoal_BuildFullBase p)
		{
			FactionGoal_BuildFullBase factionGoal_BuildFullBase = GameStateManager.CreateNewGameState<FactionGoal_BuildFullBase>();
			factionGoal_BuildFullBase.hab = p.hab;
			return factionGoal_BuildFullBase;
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x00102BFC File Offset: 0x00100DFC
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_BuildFullBase>(base.ID, false);
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x00102C0B File Offset: 0x00100E0B
		public override GoalType GetGoalType()
		{
			return GoalType.BuildFullBase;
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x00102C10 File Offset: 0x00100E10
		public override bool GoalFulfilled()
		{
			if (base.hab != null && base.hab.numActiveSectors == 5 && base.hab.numCompletedModules == TIHabState.maxModules(3))
			{
				return base.hab.CompletedModules().TrueForAll((TIHabModuleState x) => x.tier == 3);
			}
			return false;
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06002F77 RID: 12151 RVA: 0x00102C7D File Offset: 0x00100E7D
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_BuildFullBase.incompatibleHabGoals;
			}
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x00102C84 File Offset: 0x00100E84
		public override List<TIHabModuleTemplate> RequiredModules()
		{
			return (from x in TemplateManager.IterateByClass<TIHabModuleTemplate>(true)
				where x.mine && x.EverAllowedForFaction(this.faction)
				select x).ToList<TIHabModuleTemplate>();
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x00102CA2 File Offset: 0x00100EA2
		public override List<TIHabModuleTemplate> allowedModules()
		{
			return base.hab.AllowedModules(this.faction);
		}

		// Token: 0x040021D0 RID: 8656
		private static readonly List<GoalType> incompatibleHabGoals = new List<GoalType>
		{
			GoalType.BuildMiningBase,
			GoalType.BuildSpecialtyBase
		};
	}
}
