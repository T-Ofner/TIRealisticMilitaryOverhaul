using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005B7 RID: 1463
	public class ForceUpdateSpaceBodyModel : GameEvent
	{
		// Token: 0x060027AF RID: 10159 RVA: 0x000D8A46 File Offset: 0x000D6C46
		public ForceUpdateSpaceBodyModel(TISpaceBodyState spaceBody)
		{
			this.spaceBody = spaceBody;
		}

		// Token: 0x04001D64 RID: 7524
		public TISpaceBodyState spaceBody;
	}
}
