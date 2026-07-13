using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200065D RID: 1629
	public class OrgSelectedEvent : GameEvent
	{
		// Token: 0x06002857 RID: 10327 RVA: 0x000D9638 File Offset: 0x000D7838
		public OrgSelectedEvent(TIOrgState org)
		{
			this.org = org;
		}

		// Token: 0x04001E4E RID: 7758
		public TIOrgState org;
	}
}
