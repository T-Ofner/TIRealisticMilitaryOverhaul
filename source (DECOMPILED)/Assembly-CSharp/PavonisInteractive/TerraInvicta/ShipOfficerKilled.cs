using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000655 RID: 1621
	public class ShipOfficerKilled : GameEvent
	{
		// Token: 0x0600284F RID: 10319 RVA: 0x000D95B2 File Offset: 0x000D77B2
		public ShipOfficerKilled(TISpaceShipState ship, string officerName, string officerNameAndJob)
		{
			this.ship = ship;
			this.officerName = officerName;
			this.officerNameAndJob = officerNameAndJob;
		}

		// Token: 0x04001E44 RID: 7748
		public TISpaceShipState ship;

		// Token: 0x04001E45 RID: 7749
		public string officerName;

		// Token: 0x04001E46 RID: 7750
		public string officerNameAndJob;
	}
}
