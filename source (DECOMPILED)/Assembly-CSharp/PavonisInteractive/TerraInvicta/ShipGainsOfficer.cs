using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000654 RID: 1620
	public class ShipGainsOfficer : GameEvent
	{
		// Token: 0x0600284E RID: 10318 RVA: 0x000D95A3 File Offset: 0x000D77A3
		public ShipGainsOfficer(TIOfficerState officer)
		{
			this.officer = officer;
		}

		// Token: 0x04001E43 RID: 7747
		public TIOfficerState officer;
	}
}
