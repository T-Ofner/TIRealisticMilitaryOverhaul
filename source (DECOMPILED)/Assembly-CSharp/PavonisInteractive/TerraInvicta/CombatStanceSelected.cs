using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006A0 RID: 1696
	public class CombatStanceSelected : GameEvent
	{
		// Token: 0x0600289F RID: 10399 RVA: 0x000D9B5B File Offset: 0x000D7D5B
		public CombatStanceSelected(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001E9D RID: 7837
		public TIFactionState faction;
	}
}
