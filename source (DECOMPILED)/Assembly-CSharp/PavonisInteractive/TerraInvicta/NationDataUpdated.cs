using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005E2 RID: 1506
	public class NationDataUpdated : GameEvent
	{
		// Token: 0x060027DA RID: 10202 RVA: 0x000D8D0B File Offset: 0x000D6F0B
		public NationDataUpdated(TINationState nation)
		{
			this.nation = nation;
		}

		// Token: 0x04001D98 RID: 7576
		public TINationState nation;
	}
}
