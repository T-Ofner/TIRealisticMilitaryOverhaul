using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006B6 RID: 1718
	public class CombatTargetedableStateSwap : GameEvent
	{
		// Token: 0x060028B5 RID: 10421 RVA: 0x000D9CDD File Offset: 0x000D7EDD
		public CombatTargetedableStateSwap(CombatTargetableState target)
		{
			this.target = target;
		}

		// Token: 0x04001EBB RID: 7867
		public CombatTargetableState target;
	}
}
