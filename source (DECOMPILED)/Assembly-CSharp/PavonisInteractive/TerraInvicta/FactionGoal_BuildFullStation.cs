using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200073C RID: 1852
	public class FactionGoal_BuildFullStation : FactionGoal_BuildStation
	{
		// Token: 0x06002F4C RID: 12108 RVA: 0x00102687 File Offset: 0x00100887
		public FactionGoal_BuildFullStation()
		{
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x0010268F File Offset: 0x0010088F
		public FactionGoal_BuildFullStation(TIFactionState faction, int importance, TIHabState hab)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.hab = hab;
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x001026AC File Offset: 0x001008AC
		public static FactionGoal_BuildFullStation CreateGoal(FactionGoal_BuildFullStation p)
		{
			FactionGoal_BuildFullStation factionGoal_BuildFullStation = GameStateManager.CreateNewGameState<FactionGoal_BuildFullStation>();
			factionGoal_BuildFullStation.hab = p.hab;
			return factionGoal_BuildFullStation;
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x001026BF File Offset: 0x001008BF
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_BuildFullStation>(base.ID, false);
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x001026CE File Offset: 0x001008CE
		public override List<TIHabModuleTemplate> RequiredModules()
		{
			return (from x in TemplateManager.IterateByClass<TIHabModuleTemplate>(true)
				where x.allowsShipConstruction && x.EverAllowedForFaction(this.faction) && x.tier == base.hab.tier
				select x).ToList<TIHabModuleTemplate>();
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x001026EC File Offset: 0x001008EC
		public override List<TIHabModuleTemplate> allowedModules()
		{
			return base.hab.AllowedModules(this.faction);
		}

		// Token: 0x040021CC RID: 8652
		private static readonly List<GoalType> incompatibleGoalsForTarget = new List<GoalType>
		{
			GoalType.BuildRefuellingStation,
			GoalType.BuildSpecialtyStation
		};
	}
}
