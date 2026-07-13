using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000643 RID: 1603
	public class HabCreated : GameEvent
	{
		// Token: 0x0600283B RID: 10299 RVA: 0x000D947C File Offset: 0x000D767C
		public HabCreated(TIHabState hab)
		{
			this.hab = hab;
		}

		// Token: 0x04001E30 RID: 7728
		public TIHabState hab;
	}
}
