using System;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A59 RID: 2649
	public class SetEndCombatVoteAction : PlayerAction
	{
		// Token: 0x06006493 RID: 25747 RVA: 0x002EF7B8 File Offset: 0x002ED9B8
		public SetEndCombatVoteAction(TIFactionState faction, bool preference)
		{
			this.factionID = faction.ID;
			this.preference = preference;
		}

		// Token: 0x06006494 RID: 25748 RVA: 0x002EF7D4 File Offset: 0x002ED9D4
		public override void Execute()
		{
			TIFactionState faction = this.factionID.GetState<TIFactionState>(false);
			TISpaceCombatState combatState = GameControl.spaceCombat.combatState;
			combatState.votedEndCombat[faction] = this.preference;
			if (this.preference)
			{
				if (combatState.votedEndCombatFirst == null)
				{
					combatState.votedEndCombatFirst = faction;
				}
			}
			else if (combatState.votedEndCombatFirst == faction)
			{
				TIFactionState tifactionState = combatState.factions.FirstOrDefault<TIFactionState>((TIFactionState x) => x != faction);
				if (tifactionState != null)
				{
					if (combatState.votedEndCombat[tifactionState])
					{
						combatState.votedEndCombatFirst = tifactionState;
					}
					else
					{
						combatState.votedEndCombatFirst = null;
					}
				}
			}
			GameControl.eventManager.TriggerEvent(new EndCombatStanceChanged(faction), null, Array.Empty<object>());
		}

		// Token: 0x0400469A RID: 18074
		private readonly GameStateID factionID;

		// Token: 0x0400469B RID: 18075
		private readonly bool preference;
	}
}
