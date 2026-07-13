using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006B9 RID: 1721
	public class HabModuleDamagedInCombat : GameEvent
	{
		// Token: 0x060028B8 RID: 10424 RVA: 0x000D9D03 File Offset: 0x000D7F03
		public HabModuleDamagedInCombat(TIHabModuleState habModule, TIShipWeaponTemplate weapon, float rawDamage, float absorbedDamage)
		{
			this.habModule = habModule;
			this.weapon = weapon;
			this.rawDamage = rawDamage;
			this.absorbedDamage = absorbedDamage;
		}

		// Token: 0x04001EBD RID: 7869
		public TIHabModuleState habModule;

		// Token: 0x04001EBE RID: 7870
		public TIShipWeaponTemplate weapon;

		// Token: 0x04001EBF RID: 7871
		public float rawDamage;

		// Token: 0x04001EC0 RID: 7872
		public float absorbedDamage;
	}
}
