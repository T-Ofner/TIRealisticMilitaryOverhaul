using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006A6 RID: 1702
	public class CombatEnds : GameEvent
	{
		// Token: 0x060028A5 RID: 10405 RVA: 0x000D9BB5 File Offset: 0x000D7DB5
		public CombatEnds(TISpaceCombatState combat)
		{
			this.combat = combat;
		}

		// Token: 0x04001EA3 RID: 7843
		public TISpaceCombatState combat;
	}
}
