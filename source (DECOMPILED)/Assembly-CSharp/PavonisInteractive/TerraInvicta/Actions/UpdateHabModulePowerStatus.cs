using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A9A RID: 2714
	public class UpdateHabModulePowerStatus : PlayerAction
	{
		// Token: 0x06006521 RID: 25889 RVA: 0x002F1DE4 File Offset: 0x002EFFE4
		public UpdateHabModulePowerStatus(TIHabModuleState module, bool status, Action callback)
		{
			this.moduleID = module.ID;
			this.status = status;
			this.callback = callback;
		}

		// Token: 0x06006522 RID: 25890 RVA: 0x002F1E06 File Offset: 0x002F0006
		public override void Execute()
		{
			this.moduleID.GetState<TIHabModuleState>(false).SetPowerStatus(this.status, false);
			if (this.callback != null)
			{
				this.callback();
			}
		}

		// Token: 0x04004755 RID: 18261
		private GameStateID moduleID;

		// Token: 0x04004756 RID: 18262
		private bool status;

		// Token: 0x04004757 RID: 18263
		private Action callback;
	}
}
