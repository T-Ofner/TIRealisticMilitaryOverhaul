using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A85 RID: 2693
	public class SetAutofailValueForTurnedCouncilorAction : PlayerAction
	{
		// Token: 0x060064F3 RID: 25843 RVA: 0x002F15CC File Offset: 0x002EF7CC
		public SetAutofailValueForTurnedCouncilorAction(TICouncilorState turnedCouncilor, float value)
		{
			this.councilorID = turnedCouncilor.ID;
			this.value = value;
		}

		// Token: 0x060064F4 RID: 25844 RVA: 0x002F15E7 File Offset: 0x002EF7E7
		public override void Execute()
		{
			this.councilorID.GetState<TICouncilorState>(false).SetAutofailMissionsValue(this.value);
		}

		// Token: 0x0400471A RID: 18202
		private GameStateID councilorID;

		// Token: 0x0400471B RID: 18203
		private float value;
	}
}
