using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A86 RID: 2694
	public class SetCouncilorPermanentAssignment : PlayerAction
	{
		// Token: 0x060064F5 RID: 25845 RVA: 0x002F1600 File Offset: 0x002EF800
		public SetCouncilorPermanentAssignment(TICouncilorState councilor, bool setting)
		{
			this.councilorID = councilor.ID;
			this.setting = setting;
		}

		// Token: 0x060064F6 RID: 25846 RVA: 0x002F161B File Offset: 0x002EF81B
		public override void Execute()
		{
			this.councilorID.GetState<TICouncilorState>(false).SetPermanentAssignment(this.setting);
		}

		// Token: 0x0400471C RID: 18204
		private GameStateID councilorID;

		// Token: 0x0400471D RID: 18205
		private bool setting;
	}
}
