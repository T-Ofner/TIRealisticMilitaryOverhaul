using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200073D RID: 1853
	public class FactionGoal_BuildRefuellingStation : FactionGoal_BuildStation
	{
		// Token: 0x06002F54 RID: 12116 RVA: 0x00102747 File Offset: 0x00100947
		public FactionGoal_BuildRefuellingStation()
		{
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x0010274F File Offset: 0x0010094F
		public FactionGoal_BuildRefuellingStation(TIFactionState faction, int importance, TIHabState hab)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.hab = hab;
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x0010276C File Offset: 0x0010096C
		public static FactionGoal_BuildRefuellingStation CreateGoal(FactionGoal_BuildRefuellingStation p)
		{
			FactionGoal_BuildRefuellingStation factionGoal_BuildRefuellingStation = GameStateManager.CreateNewGameState<FactionGoal_BuildRefuellingStation>();
			factionGoal_BuildRefuellingStation.hab = p.hab;
			return factionGoal_BuildRefuellingStation;
		}

		// Token: 0x06002F57 RID: 12119 RVA: 0x0010277F File Offset: 0x0010097F
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_BuildRefuellingStation>(base.ID, false);
		}

		// Token: 0x06002F58 RID: 12120 RVA: 0x0010278E File Offset: 0x0010098E
		public override GoalType GetGoalType()
		{
			return GoalType.BuildRefuellingStation;
		}

		// Token: 0x06002F59 RID: 12121 RVA: 0x00102794 File Offset: 0x00100994
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.hab == null || base.hab.archived || base.hab.faction != this.faction || this.faction.habs.Any<TIHabState>((TIHabState x) => x.location == this.location() && x.AllowsResupply(this.faction, true, true));
		}

		// Token: 0x06002F5A RID: 12122 RVA: 0x001027FB File Offset: 0x001009FB
		public override bool GoalFulfilled()
		{
			return base.hab != null && base.hab.AllowsResupply(this.faction, true, false) && base.hab.numCompletedModules == TIHabState.maxModules(1);
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06002F5B RID: 12123 RVA: 0x00102835 File Offset: 0x00100A35
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_BuildRefuellingStation.incompatibleGoalsForTarget;
			}
		}

		// Token: 0x06002F5C RID: 12124 RVA: 0x0010283C File Offset: 0x00100A3C
		public override List<TIHabModuleTemplate> RequiredModules()
		{
			List<TIHabModuleTemplate> list = new List<TIHabModuleTemplate>();
			list.Add((from x in TemplateManager.IterateByClass<TIHabModuleTemplate>(true)
				where x.allowsResupply && !x.allowsShipConstruction && x.EverAllowedForFaction(this.faction)
				select x).MaxBy<TIHabModuleTemplate, int>((TIHabModuleTemplate x) => x.tier));
			return list;
		}

		// Token: 0x06002F5D RID: 12125 RVA: 0x0010288F File Offset: 0x00100A8F
		public override List<TIHabModuleTemplate> allowedModules()
		{
			return (from x in base.hab.AllowedModules(this.faction)
				where x.powerSource || (x.allowsResupply && !x.allowsShipConstruction) || x.spaceCombatModule
				select x).ToList<TIHabModuleTemplate>();
		}

		// Token: 0x040021CD RID: 8653
		private static readonly List<GoalType> incompatibleGoalsForTarget = new List<GoalType>
		{
			GoalType.BuildFullStation,
			GoalType.BuildSpecialtyStation
		};
	}
}
