using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006B5 RID: 1717
	public class CombatTargetedableStateSelected : GameEvent
	{
		// Token: 0x060028B4 RID: 10420 RVA: 0x000D9CC0 File Offset: 0x000D7EC0
		public CombatTargetedableStateSelected(CombatTargetableState target, bool boxSelected = false, bool isGroupSelectPrimarySelection = false)
		{
			this.target = target;
			this.boxSelected = boxSelected;
			this.isGroupSelectPrimarySelection = isGroupSelectPrimarySelection;
		}

		// Token: 0x04001EB8 RID: 7864
		public CombatTargetableState target;

		// Token: 0x04001EB9 RID: 7865
		public bool boxSelected;

		// Token: 0x04001EBA RID: 7866
		public bool isGroupSelectPrimarySelection;
	}
}
