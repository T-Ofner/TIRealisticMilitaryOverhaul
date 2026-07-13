using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006D0 RID: 1744
	public class ShipArmorFacingStruckInCombat : GameEvent
	{
		// Token: 0x060028CF RID: 10447 RVA: 0x000D9EF8 File Offset: 0x000D80F8
		public ShipArmorFacingStruckInCombat(TISpaceShipState ship, ArmorFacing armorFacing, TIShipWeaponTemplate weapon, float rawDamage, float penetratedDamage, float radiationDamage)
		{
			this.ship = ship;
			this.armorFacing = armorFacing;
			this.weapon = weapon;
			this.rawDamage = rawDamage;
			this.penetratedDamage = penetratedDamage;
			this.radiationDamage = radiationDamage;
		}

		// Token: 0x04001EEA RID: 7914
		public TISpaceShipState ship;

		// Token: 0x04001EEB RID: 7915
		public ArmorFacing armorFacing;

		// Token: 0x04001EEC RID: 7916
		public TIShipWeaponTemplate weapon;

		// Token: 0x04001EED RID: 7917
		public float rawDamage;

		// Token: 0x04001EEE RID: 7918
		public float penetratedDamage;

		// Token: 0x04001EEF RID: 7919
		public float radiationDamage;
	}
}
