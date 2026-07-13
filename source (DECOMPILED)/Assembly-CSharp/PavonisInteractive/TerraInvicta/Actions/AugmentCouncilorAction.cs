using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A45 RID: 2629
	public class AugmentCouncilorAction : PlayerAction
	{
		// Token: 0x0600646B RID: 25707 RVA: 0x002EEE63 File Offset: 0x002ED063
		public AugmentCouncilorAction(TICouncilorState councilor, CouncilorAugmentationOption augmentationOption)
		{
			this.councilorID = councilor.ID;
			this.augmentationOption = augmentationOption;
		}

		// Token: 0x0600646C RID: 25708 RVA: 0x002EEE7E File Offset: 0x002ED07E
		public override void Execute()
		{
			this.councilorID.GetState<TICouncilorState>(false).ApplyAugmentation(this.augmentationOption);
		}

		// Token: 0x0400466C RID: 18028
		private GameStateID councilorID;

		// Token: 0x0400466D RID: 18029
		private CouncilorAugmentationOption augmentationOption;
	}
}
