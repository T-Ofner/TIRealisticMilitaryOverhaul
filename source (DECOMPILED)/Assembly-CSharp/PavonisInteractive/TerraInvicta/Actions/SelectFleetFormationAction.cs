using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.SpaceCombat;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A7E RID: 2686
	public class SelectFleetFormationAction : PlayerAction
	{
		// Token: 0x060064E4 RID: 25828 RVA: 0x002F0FDC File Offset: 0x002EF1DC
		public SelectFleetFormationAction(TISpaceFleetState fleet, Formation formation, TISpaceCombatState combat, int numberOfPositions, IList<CombatShipController> activeShips, bool saveFormation = false)
		{
			this.fleetID = fleet.ID;
			if (combat != null)
			{
				this.combatID = combat.ID;
			}
			this.formation = formation;
			this.saveFormation = saveFormation;
			this.numberOfPositions = numberOfPositions;
			this.activeShips = activeShips;
		}

		// Token: 0x060064E5 RID: 25829 RVA: 0x002F1030 File Offset: 0x002EF230
		public override void Execute()
		{
			TISpaceFleetState state = this.fleetID.GetState<TISpaceFleetState>(false);
			TISpaceCombatState tispaceCombatState;
			this.combatID.TryGetState<TISpaceCombatState>(out tispaceCombatState, false);
			TIPromptQueueState.RemovePromptStatic(state.faction, state, tispaceCombatState, "PromptSelectFleetFormation", 0);
			state.AssignFormation(this.formation, tispaceCombatState.fleets.IndexOf(state) == 1, false, this.saveFormation, false, false);
			List<TISpaceShipState> list = new List<TISpaceShipState>();
			foreach (CombatShipController combatShipController in this.activeShips)
			{
				list.Add(combatShipController.ShipState);
			}
			foreach (TISpaceShipState tispaceShipState in list)
			{
				tispaceShipState.SetCombatFormationOffset(list, state.formation, this.numberOfPositions, tispaceCombatState.fleets.IndexOf(state) == 1, false);
			}
			GameControl.eventManager.TriggerEvent(new FleetFormationSelected(state), null, new object[] { state });
		}

		// Token: 0x040046FE RID: 18174
		public GameStateID fleetID;

		// Token: 0x040046FF RID: 18175
		public string formationDataName;

		// Token: 0x04004700 RID: 18176
		public GameStateID combatID;

		// Token: 0x04004701 RID: 18177
		public Formation formation;

		// Token: 0x04004702 RID: 18178
		public bool saveFormation;

		// Token: 0x04004703 RID: 18179
		public int numberOfPositions;

		// Token: 0x04004704 RID: 18180
		public IList<CombatShipController> activeShips;
	}
}
