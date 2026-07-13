using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200065C RID: 1628
	public class HabSelectedEvent : GameEvent
	{
		// Token: 0x06002856 RID: 10326 RVA: 0x000D9629 File Offset: 0x000D7829
		public HabSelectedEvent(TIHabState hab)
		{
			this.hab = hab;
		}

		// Token: 0x04001E4D RID: 7757
		public TIHabState hab;
	}
}
