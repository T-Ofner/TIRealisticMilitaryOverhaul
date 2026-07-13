using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000672 RID: 1650
	public class DeTargetOrbits : GameEvent
	{
		// Token: 0x0600286D RID: 10349 RVA: 0x000D9858 File Offset: 0x000D7A58
		public DeTargetOrbits(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001E6B RID: 7787
		public TIFactionState faction;
	}
}
