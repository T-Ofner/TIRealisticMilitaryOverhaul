using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006A9 RID: 1705
	public class HabEntersCombat : GameEvent
	{
		// Token: 0x060028A8 RID: 10408 RVA: 0x000D9BDB File Offset: 0x000D7DDB
		public HabEntersCombat(TISpaceCombatState combat, TIHabState hab)
		{
			this.combat = combat;
			this.hab = hab;
		}

		// Token: 0x04001EA5 RID: 7845
		public TISpaceCombatState combat;

		// Token: 0x04001EA6 RID: 7846
		public TIHabState hab;
	}
}
