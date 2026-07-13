using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005D0 RID: 1488
	public class ShipyardUIRequested : GameEvent
	{
		// Token: 0x060027C8 RID: 10184 RVA: 0x000D8BE7 File Offset: 0x000D6DE7
		public ShipyardUIRequested(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001D83 RID: 7555
		public TIFactionState faction;
	}
}
