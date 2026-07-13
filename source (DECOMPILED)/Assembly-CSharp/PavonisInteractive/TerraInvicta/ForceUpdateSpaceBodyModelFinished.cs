using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005B8 RID: 1464
	public class ForceUpdateSpaceBodyModelFinished : GameEvent
	{
		// Token: 0x060027B0 RID: 10160 RVA: 0x000D8A55 File Offset: 0x000D6C55
		public ForceUpdateSpaceBodyModelFinished(TISpaceBodyState spaceBody)
		{
			this.spaceBody = spaceBody;
		}

		// Token: 0x04001D65 RID: 7525
		public TISpaceBodyState spaceBody;
	}
}
