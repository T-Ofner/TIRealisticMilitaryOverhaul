using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005BA RID: 1466
	public class SetOptionsMenuStatus : GameEvent
	{
		// Token: 0x060027B2 RID: 10162 RVA: 0x000D8A73 File Offset: 0x000D6C73
		public SetOptionsMenuStatus(bool enabled)
		{
			this.enabled = enabled;
		}

		// Token: 0x04001D67 RID: 7527
		public bool enabled;
	}
}
