using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000649 RID: 1609
	public class HabModuleDestroyed : GameEvent
	{
		// Token: 0x06002843 RID: 10307 RVA: 0x000D94F0 File Offset: 0x000D76F0
		public HabModuleDestroyed(TIHabModuleState habModule, bool combat)
		{
			this.habModule = habModule;
			this.combat = combat;
		}

		// Token: 0x04001E36 RID: 7734
		public TIHabModuleState habModule;

		// Token: 0x04001E37 RID: 7735
		public bool combat;
	}
}
