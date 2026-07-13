using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005E8 RID: 1512
	public class HabModuleUnlocked : GameEvent
	{
		// Token: 0x060027E0 RID: 10208 RVA: 0x000D8D73 File Offset: 0x000D6F73
		public HabModuleUnlocked(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001DA0 RID: 7584
		public TIFactionState faction;
	}
}
