using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000645 RID: 1605
	public class HabDecommissionStatusChange : GameEvent
	{
		// Token: 0x0600283F RID: 10303 RVA: 0x000D94B4 File Offset: 0x000D76B4
		public HabDecommissionStatusChange(TIHabState hab)
		{
			this.hab = hab;
		}

		// Token: 0x04001E32 RID: 7730
		public TIHabState hab;
	}
}
