using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000656 RID: 1622
	public class ShipOfficerPromoted : GameEvent
	{
		// Token: 0x06002850 RID: 10320 RVA: 0x000D95CF File Offset: 0x000D77CF
		public ShipOfficerPromoted(TIOfficerState officer)
		{
			this.officer = officer;
		}

		// Token: 0x04001E47 RID: 7751
		public TIOfficerState officer;
	}
}
