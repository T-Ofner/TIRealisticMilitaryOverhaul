using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005E1 RID: 1505
	public class FactionResourcesUpdated : GameEvent
	{
		// Token: 0x060027D9 RID: 10201 RVA: 0x000D8CFC File Offset: 0x000D6EFC
		public FactionResourcesUpdated(TIFactionState council)
		{
			this.council = council;
		}

		// Token: 0x04001D97 RID: 7575
		public TIFactionState council;
	}
}
