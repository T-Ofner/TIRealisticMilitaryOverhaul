using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A64 RID: 2660
	public class DeleteHabDesignAction : PlayerAction
	{
		// Token: 0x060064AA RID: 25770 RVA: 0x002EFDB0 File Offset: 0x002EDFB0
		public DeleteHabDesignAction(TIFactionState faction, TIHabTemplate habDesign)
		{
			this.factionID = faction.ID;
			this.habDesign = habDesign;
		}

		// Token: 0x060064AB RID: 25771 RVA: 0x002EFDCB File Offset: 0x002EDFCB
		public override void Execute()
		{
			this.factionID.GetState<TIFactionState>(false).DeleteHabDesign(this.habDesign.dataName);
			GameControl.eventManager.TriggerEvent(new HabDesignTemplateModified(), null, Array.Empty<object>());
		}

		// Token: 0x040046B8 RID: 18104
		public GameStateID factionID;

		// Token: 0x040046B9 RID: 18105
		public TIHabTemplate habDesign;
	}
}
