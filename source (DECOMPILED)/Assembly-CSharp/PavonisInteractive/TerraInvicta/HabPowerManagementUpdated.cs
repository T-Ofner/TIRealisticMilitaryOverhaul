using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000647 RID: 1607
	public class HabPowerManagementUpdated : GameEvent
	{
		// Token: 0x06002841 RID: 10305 RVA: 0x000D94D2 File Offset: 0x000D76D2
		public HabPowerManagementUpdated(TIHabState hab)
		{
			this.hab = hab;
		}

		// Token: 0x04001E34 RID: 7732
		public TIHabState hab;
	}
}
