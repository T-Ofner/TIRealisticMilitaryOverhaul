using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005E7 RID: 1511
	public class ResearchUpdated : GameEvent
	{
		// Token: 0x060027DF RID: 10207 RVA: 0x000D8D64 File Offset: 0x000D6F64
		public ResearchUpdated(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001D9F RID: 7583
		public TIFactionState faction;
	}
}
