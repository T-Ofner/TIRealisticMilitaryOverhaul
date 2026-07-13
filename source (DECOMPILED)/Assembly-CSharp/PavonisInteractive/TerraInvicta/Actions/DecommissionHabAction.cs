using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A61 RID: 2657
	public class DecommissionHabAction : PlayerAction
	{
		// Token: 0x060064A4 RID: 25764 RVA: 0x002EFCA4 File Offset: 0x002EDEA4
		public DecommissionHabAction(TIHabState hab)
		{
			this.habID = hab.ID;
		}

		// Token: 0x060064A5 RID: 25765 RVA: 0x002EFCB8 File Offset: 0x002EDEB8
		public override void Execute()
		{
			this.habID.GetState<TIHabState>(false).BeginDecommissionHab();
		}

		// Token: 0x040046B4 RID: 18100
		private GameStateID habID;
	}
}
