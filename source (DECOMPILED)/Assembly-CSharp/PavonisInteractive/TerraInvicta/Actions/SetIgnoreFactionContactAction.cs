using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A89 RID: 2697
	public class SetIgnoreFactionContactAction : PlayerAction
	{
		// Token: 0x060064FB RID: 25851 RVA: 0x002F169C File Offset: 0x002EF89C
		public SetIgnoreFactionContactAction(TIFactionState actingFaction, TIFactionState targetFaction, bool ignore)
		{
			this.actingFactionID = actingFaction.ID;
			this.targetFactionID = targetFaction.ID;
			this.ignore = ignore;
		}

		// Token: 0x060064FC RID: 25852 RVA: 0x002F16C4 File Offset: 0x002EF8C4
		public override void Execute()
		{
			TIFactionState state = this.actingFactionID.GetState<TIFactionState>(false);
			TIFactionState state2 = this.targetFactionID.GetState<TIFactionState>(false);
			if (this.ignore)
			{
				state.ignoreContacts.AddUnique(state2);
				return;
			}
			state.ignoreContacts.Remove(state2);
		}

		// Token: 0x04004722 RID: 18210
		private GameStateID actingFactionID;

		// Token: 0x04004723 RID: 18211
		private GameStateID targetFactionID;

		// Token: 0x04004724 RID: 18212
		private bool ignore;
	}
}
