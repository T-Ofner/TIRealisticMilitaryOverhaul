using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005CF RID: 1487
	public class SellSpaceResourcesRequested : GameEvent
	{
		// Token: 0x060027C7 RID: 10183 RVA: 0x000D8BD8 File Offset: 0x000D6DD8
		public SellSpaceResourcesRequested(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001D82 RID: 7554
		public TIFactionState faction;
	}
}
