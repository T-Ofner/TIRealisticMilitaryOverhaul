using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A73 RID: 2675
	public class RenameHabDesignAction : PlayerAction
	{
		// Token: 0x060064CE RID: 25806 RVA: 0x002F093C File Offset: 0x002EEB3C
		public RenameHabDesignAction(TIHabTemplate habDesign, string newName)
		{
			this.habDesign = habDesign;
			this.newName = newName;
		}

		// Token: 0x060064CF RID: 25807 RVA: 0x002F0952 File Offset: 0x002EEB52
		public override void Execute()
		{
			this.habDesign.SetDisplayName(this.newName);
			GameControl.eventManager.TriggerEvent(new HabDesignTemplateModified(), null, Array.Empty<object>());
		}

		// Token: 0x040046DE RID: 18142
		public TIHabTemplate habDesign;

		// Token: 0x040046DF RID: 18143
		public string newName;
	}
}
