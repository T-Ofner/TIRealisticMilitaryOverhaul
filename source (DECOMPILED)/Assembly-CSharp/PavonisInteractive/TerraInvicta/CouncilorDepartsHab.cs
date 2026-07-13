using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005F3 RID: 1523
	public class CouncilorDepartsHab : GameEvent
	{
		// Token: 0x060027EB RID: 10219 RVA: 0x000D8E26 File Offset: 0x000D7026
		public CouncilorDepartsHab(TICouncilorState councilor, TIHabState hab)
		{
			this.councilor = councilor;
			this.hab = hab;
		}

		// Token: 0x04001DAD RID: 7597
		public TICouncilorState councilor;

		// Token: 0x04001DAE RID: 7598
		public TIHabState hab;
	}
}
