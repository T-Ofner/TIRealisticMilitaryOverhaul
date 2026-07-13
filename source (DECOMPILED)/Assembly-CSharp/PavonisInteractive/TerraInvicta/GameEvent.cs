using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006DB RID: 1755
	public class GameEvent
	{
		// Token: 0x060028D9 RID: 10457 RVA: 0x000D9FD0 File Offset: 0x000D81D0
		public override string ToString()
		{
			return base.GetType().ToString();
		}

		// Token: 0x04001F01 RID: 7937
		public List<QueuedDelegate> immediateQueue;
	}
}
