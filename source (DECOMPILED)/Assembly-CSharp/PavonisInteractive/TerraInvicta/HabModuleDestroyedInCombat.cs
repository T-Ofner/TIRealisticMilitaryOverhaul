using System;
using PavonisInteractive.TerraInvicta.Ship;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006BA RID: 1722
	public class HabModuleDestroyedInCombat : GameEvent
	{
		// Token: 0x060028B9 RID: 10425 RVA: 0x000D9D28 File Offset: 0x000D7F28
		public HabModuleDestroyedInCombat(TIHabModuleState habModule, DamageSource damageSource)
		{
			this.habModule = habModule;
			this.damageSource = damageSource;
		}

		// Token: 0x04001EC1 RID: 7873
		public TIHabModuleState habModule;

		// Token: 0x04001EC2 RID: 7874
		public DamageSource damageSource;
	}
}
