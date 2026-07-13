using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006A4 RID: 1700
	public class CombatStarts : GameEvent
	{
		// Token: 0x060028A3 RID: 10403 RVA: 0x000D9B90 File Offset: 0x000D7D90
		public CombatStarts(TISpaceCombatState combat)
		{
			this.combat = combat;
		}

		// Token: 0x04001EA0 RID: 7840
		public TISpaceCombatState combat;
	}
}
