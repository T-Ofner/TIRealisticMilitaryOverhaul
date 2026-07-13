using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200063A RID: 1594
	public class EndHabAssault : GameEvent
	{
		// Token: 0x06002832 RID: 10290 RVA: 0x000D93EE File Offset: 0x000D75EE
		public EndHabAssault(TIGameState fleet, TIHabState target)
		{
			this.fleet = fleet;
			this.target = target;
		}

		// Token: 0x04001E26 RID: 7718
		public TIGameState fleet;

		// Token: 0x04001E27 RID: 7719
		public TIHabState target;
	}
}
