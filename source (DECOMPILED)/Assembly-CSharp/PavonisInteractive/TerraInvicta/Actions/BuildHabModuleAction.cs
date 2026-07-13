using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A49 RID: 2633
	public class BuildHabModuleAction : PlayerAction
	{
		// Token: 0x06006473 RID: 25715 RVA: 0x002EF1AC File Offset: 0x002ED3AC
		public BuildHabModuleAction(TIHabModuleTemplate moduleTemplate, TISectorState sector, int slot, TIResourcesCost cost, Action callback = null)
		{
			this.moduleTemplate = moduleTemplate;
			this.sectorID = sector.ID;
			this.slot = slot;
			this.cost = cost;
			this.callback = callback;
		}

		// Token: 0x06006474 RID: 25716 RVA: 0x002EF1E0 File Offset: 0x002ED3E0
		public override void Execute()
		{
			TISectorState state = this.sectorID.GetState<TISectorState>(false);
			state.hab.InitiateModuleConstruction(state, this.slot, this.moduleTemplate, this.cost);
			if (this.callback != null)
			{
				this.callback();
			}
		}

		// Token: 0x04004675 RID: 18037
		private TIHabModuleTemplate moduleTemplate;

		// Token: 0x04004676 RID: 18038
		private GameStateID sectorID;

		// Token: 0x04004677 RID: 18039
		private int slot;

		// Token: 0x04004678 RID: 18040
		private TIResourcesCost cost;

		// Token: 0x04004679 RID: 18041
		private Action callback;
	}
}
