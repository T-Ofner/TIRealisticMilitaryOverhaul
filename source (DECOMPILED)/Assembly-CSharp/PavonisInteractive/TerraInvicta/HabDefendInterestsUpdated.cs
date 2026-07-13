using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000648 RID: 1608
	public class HabDefendInterestsUpdated : GameEvent
	{
		// Token: 0x06002842 RID: 10306 RVA: 0x000D94E1 File Offset: 0x000D76E1
		public HabDefendInterestsUpdated(TIHabState hab)
		{
			this.hab = hab;
		}

		// Token: 0x04001E35 RID: 7733
		public TIHabState hab;
	}
}
