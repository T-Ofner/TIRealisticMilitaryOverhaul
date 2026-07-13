using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200066D RID: 1645
	public class HabModuleSelected : GameEvent
	{
		// Token: 0x06002868 RID: 10344 RVA: 0x000D97EA File Offset: 0x000D79EA
		public HabModuleSelected(TIHabModuleState module)
		{
			this.module = module;
		}

		// Token: 0x04001E61 RID: 7777
		public TIHabModuleState module;
	}
}
