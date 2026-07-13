using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A62 RID: 2658
	public class DecommissionHabModuleAction : PlayerAction
	{
		// Token: 0x060064A6 RID: 25766 RVA: 0x002EFCCB File Offset: 0x002EDECB
		public DecommissionHabModuleAction(TIHabModuleState module)
		{
			this.moduleID = module.ID;
		}

		// Token: 0x060064A7 RID: 25767 RVA: 0x002EFCE0 File Offset: 0x002EDEE0
		public override void Execute()
		{
			TIHabModuleState state = this.moduleID.GetState<TIHabModuleState>(false);
			state.ref_hab.BeginDecommissionModule(state);
		}

		// Token: 0x040046B5 RID: 18101
		private GameStateID moduleID;
	}
}
