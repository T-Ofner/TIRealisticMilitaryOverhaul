using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005CC RID: 1484
	public class HabDetailRequested : GameEvent
	{
		// Token: 0x060027C4 RID: 10180 RVA: 0x000D8BA4 File Offset: 0x000D6DA4
		public HabDetailRequested(TIHabState hab, bool straightToManagement)
		{
			this.hab = hab;
			this.manage = straightToManagement;
		}

		// Token: 0x04001D7E RID: 7550
		public TIHabState hab;

		// Token: 0x04001D7F RID: 7551
		public bool manage;
	}
}
