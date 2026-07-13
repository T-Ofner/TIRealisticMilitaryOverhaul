using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000601 RID: 1537
	public class HabSymbolAssigned : GameEvent
	{
		// Token: 0x060027F9 RID: 10233 RVA: 0x000D8F38 File Offset: 0x000D7138
		public HabSymbolAssigned(TIHabState hab)
		{
			this.hab = hab;
		}

		// Token: 0x04001DC4 RID: 7620
		public TIHabState hab;
	}
}
