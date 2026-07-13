using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000639 RID: 1593
	public class BeginHabAssault : GameEvent
	{
		// Token: 0x06002831 RID: 10289 RVA: 0x000D93D8 File Offset: 0x000D75D8
		public BeginHabAssault(TIGameState fleet, TIHabState target)
		{
			this.fleet = fleet;
			this.target = target;
		}

		// Token: 0x04001E24 RID: 7716
		public TIGameState fleet;

		// Token: 0x04001E25 RID: 7717
		public TIHabState target;
	}
}
