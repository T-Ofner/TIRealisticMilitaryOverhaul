using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006A8 RID: 1704
	public class SpaceCombatInitiated : GameEvent
	{
		// Token: 0x060028A7 RID: 10407 RVA: 0x000D9BCC File Offset: 0x000D7DCC
		public SpaceCombatInitiated(TISpaceCombatState combat)
		{
			this.combat = combat;
		}

		// Token: 0x04001EA4 RID: 7844
		public TISpaceCombatState combat;
	}
}
