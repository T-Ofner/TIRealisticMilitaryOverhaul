using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A87 RID: 2695
	public class SetCouncilorRepeatMission : PlayerAction
	{
		// Token: 0x060064F7 RID: 25847 RVA: 0x002F1634 File Offset: 0x002EF834
		public SetCouncilorRepeatMission(TICouncilorState councilor, bool repeatOrder)
		{
			this.councilorID = councilor.ID;
			this.repeatOrder = repeatOrder;
		}

		// Token: 0x060064F8 RID: 25848 RVA: 0x002F164F File Offset: 0x002EF84F
		public override void Execute()
		{
			this.councilorID.GetState<TICouncilorState>(false).SetRepeatOrder(this.repeatOrder);
		}

		// Token: 0x0400471E RID: 18206
		private GameStateID councilorID;

		// Token: 0x0400471F RID: 18207
		private bool repeatOrder;
	}
}
