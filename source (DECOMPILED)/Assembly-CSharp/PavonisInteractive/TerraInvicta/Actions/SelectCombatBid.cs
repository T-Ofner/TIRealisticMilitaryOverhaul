using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A7C RID: 2684
	public class SelectCombatBid : PlayerAction
	{
		// Token: 0x060064E0 RID: 25824 RVA: 0x002F0D8C File Offset: 0x002EEF8C
		public SelectCombatBid(TISpaceCombatState combat, TIFactionState faction, float bid_kps, CombatStance extendedOverride, List<TISpaceShipState> extendedPursuers)
		{
			this.combatID = combat.ID;
			this.factionID = faction.ID;
			this.extendedPursuerIDs = extendedPursuers.Select<TISpaceShipState, GameStateID>((TISpaceShipState x) => x.ID).ToList<GameStateID>();
			this.bid_kps = bid_kps;
			this.extendedOverride = extendedOverride;
		}

		// Token: 0x060064E1 RID: 25825 RVA: 0x002F0DF8 File Offset: 0x002EEFF8
		public override void Execute()
		{
			TIFactionState faction = this.factionID.GetState<TIFactionState>(false);
			TISpaceCombatState state = this.combatID.GetState<TISpaceCombatState>(false);
			TIPromptQueueState.RemovePromptStatic(faction, null, state, "PromptSelectSpaceCombatBid", 0);
			if (this.extendedOverride != CombatStance.NotYetSet)
			{
				List<TISpaceShipState> list = new List<TISpaceShipState>();
				foreach (GameStateID gameStateID in this.extendedPursuerIDs)
				{
					list.Add(gameStateID.GetState<TISpaceShipState>(false));
				}
				state.stances[faction] = this.extendedOverride;
				state.RemoveShipsFromBattleInExtendedPursuit(list, state.fleets.First<TISpaceFleetState>((TISpaceFleetState x) => x.faction == faction));
			}
			state.bids_kps[faction] = Mathf.Max(0f, Mathf.Min(this.bid_kps, state.GetFleet(faction).availableDeltaVforPrecombat_kps));
			state.SetRequiresCombat();
			GameControl.eventManager.TriggerEvent(new CombatBidSelected(), null, Array.Empty<object>());
		}

		// Token: 0x040046F6 RID: 18166
		public GameStateID factionID;

		// Token: 0x040046F7 RID: 18167
		public GameStateID combatID;

		// Token: 0x040046F8 RID: 18168
		public float bid_kps;

		// Token: 0x040046F9 RID: 18169
		public CombatStance extendedOverride;

		// Token: 0x040046FA RID: 18170
		public List<GameStateID> extendedPursuerIDs;
	}
}
