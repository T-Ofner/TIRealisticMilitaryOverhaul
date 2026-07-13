using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A78 RID: 2680
	public class SaveHabDesignAction : PlayerAction
	{
		// Token: 0x060064D8 RID: 25816 RVA: 0x002F0C0B File Offset: 0x002EEE0B
		public SaveHabDesignAction(TIFactionState faction, TIHabTemplate habDesign)
		{
			this.factionID = faction.ID;
			this.habDesign = habDesign;
		}

		// Token: 0x060064D9 RID: 25817 RVA: 0x002F0C26 File Offset: 0x002EEE26
		public override void Execute()
		{
			this.factionID.GetState<TIFactionState>(false).SaveHabDesign(this.habDesign);
			GameControl.eventManager.TriggerEvent(new HabDesignTemplateModified(), null, Array.Empty<object>());
		}

		// Token: 0x040046EE RID: 18158
		public GameStateID factionID;

		// Token: 0x040046EF RID: 18159
		public TIHabTemplate habDesign;
	}
}
