using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005E9 RID: 1513
	public class ShipPartUnlocked : GameEvent
	{
		// Token: 0x060027E1 RID: 10209 RVA: 0x000D8D82 File Offset: 0x000D6F82
		public ShipPartUnlocked(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001DA1 RID: 7585
		public TIFactionState faction;
	}
}
