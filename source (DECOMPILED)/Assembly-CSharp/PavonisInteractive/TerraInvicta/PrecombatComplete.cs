using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006A2 RID: 1698
	public class PrecombatComplete : GameEvent
	{
		// Token: 0x060028A1 RID: 10401 RVA: 0x000D9B72 File Offset: 0x000D7D72
		public PrecombatComplete(TISpaceCombatState combat)
		{
			this.combat = combat;
		}

		// Token: 0x04001E9E RID: 7838
		public TISpaceCombatState combat;
	}
}
