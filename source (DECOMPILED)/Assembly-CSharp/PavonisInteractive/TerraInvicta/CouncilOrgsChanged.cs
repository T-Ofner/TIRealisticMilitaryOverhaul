using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005F8 RID: 1528
	public class CouncilOrgsChanged : GameEvent
	{
		// Token: 0x060027F0 RID: 10224 RVA: 0x000D8E9C File Offset: 0x000D709C
		public CouncilOrgsChanged(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001DB8 RID: 7608
		public TIFactionState faction;
	}
}
