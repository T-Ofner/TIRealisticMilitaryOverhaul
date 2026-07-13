using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005B4 RID: 1460
	public class SavingGameEvent : GameEvent
	{
		// Token: 0x060027AC RID: 10156 RVA: 0x000D8A12 File Offset: 0x000D6C12
		public SavingGameEvent(bool start)
		{
			this.start = start;
		}

		// Token: 0x04001D60 RID: 7520
		public bool start;
	}
}
