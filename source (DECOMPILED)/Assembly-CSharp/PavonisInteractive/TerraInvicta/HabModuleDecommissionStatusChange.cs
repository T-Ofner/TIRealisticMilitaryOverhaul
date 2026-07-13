using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000646 RID: 1606
	public class HabModuleDecommissionStatusChange : GameEvent
	{
		// Token: 0x06002840 RID: 10304 RVA: 0x000D94C3 File Offset: 0x000D76C3
		public HabModuleDecommissionStatusChange(TIHabModuleState habModule)
		{
			this.habModule = habModule;
		}

		// Token: 0x04001E33 RID: 7731
		public TIHabModuleState habModule;
	}
}
