using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005F0 RID: 1520
	public class FactionFinalizesMissions : GameEvent
	{
		// Token: 0x060027E8 RID: 10216 RVA: 0x000D8DEB File Offset: 0x000D6FEB
		public FactionFinalizesMissions(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001DA8 RID: 7592
		public TIFactionState faction;
	}
}
