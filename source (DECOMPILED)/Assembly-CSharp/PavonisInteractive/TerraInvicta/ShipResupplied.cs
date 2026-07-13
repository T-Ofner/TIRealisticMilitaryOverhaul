using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000632 RID: 1586
	public class ShipResupplied : GameEvent
	{
		// Token: 0x0600282A RID: 10282 RVA: 0x000D92D6 File Offset: 0x000D74D6
		public ShipResupplied(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001E0B RID: 7691
		public TISpaceShipState ship;
	}
}
