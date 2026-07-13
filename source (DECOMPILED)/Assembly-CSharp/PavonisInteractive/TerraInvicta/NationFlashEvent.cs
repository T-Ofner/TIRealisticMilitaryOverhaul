using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005FE RID: 1534
	public class NationFlashEvent : GameEvent
	{
		// Token: 0x060027F6 RID: 10230 RVA: 0x000D8F0B File Offset: 0x000D710B
		public NationFlashEvent(TINationState nation)
		{
			this.nation = nation;
		}

		// Token: 0x04001DC1 RID: 7617
		public TINationState nation;
	}
}
