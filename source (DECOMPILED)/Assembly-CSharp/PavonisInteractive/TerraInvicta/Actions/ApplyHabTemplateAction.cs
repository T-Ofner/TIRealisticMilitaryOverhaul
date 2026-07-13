using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A41 RID: 2625
	public class ApplyHabTemplateAction : PlayerAction
	{
		// Token: 0x06006463 RID: 25699 RVA: 0x002EEA4B File Offset: 0x002ECC4B
		public ApplyHabTemplateAction(TIHabState targetHab, TIHabTemplate habDesign, bool replaceExisting)
		{
			this.habID = targetHab.ID;
			this.habDesign = habDesign;
			this.replaceExisting = replaceExisting;
		}

		// Token: 0x06006464 RID: 25700 RVA: 0x002EEA70 File Offset: 0x002ECC70
		public override void Execute()
		{
			TIResourcesCost tiresourcesCost;
			float num;
			List<TIHabModuleTemplate> list;
			this.habID.GetState<TIHabState>(false).ApplySavedTemplate(this.habDesign, false, this.replaceExisting, out tiresourcesCost, out num, out list);
		}

		// Token: 0x04004660 RID: 18016
		public GameStateID habID;

		// Token: 0x04004661 RID: 18017
		public TIHabTemplate habDesign;

		// Token: 0x04004662 RID: 18018
		public bool replaceExisting;
	}
}
