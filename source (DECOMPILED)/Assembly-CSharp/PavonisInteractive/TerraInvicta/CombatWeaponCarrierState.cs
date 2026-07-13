using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000782 RID: 1922
	public interface CombatWeaponCarrierState
	{
		// Token: 0x06003D0B RID: 15627
		TIGameState GetTargetableState();

		// Token: 0x06003D0C RID: 15628
		TIFactionState GetFaction();

		// Token: 0x06003D0D RID: 15629
		bool WeaponIsOperable(ModuleDataEntry weaponData);

		// Token: 0x06003D0E RID: 15630
		bool WeaponCanFire(ModuleDataEntry weaponData);

		// Token: 0x06003D0F RID: 15631
		void FireWeapon(ModuleDataEntry module, TISpaceCombatProjectileState targetedProjectile = null);

		// Token: 0x06003D10 RID: 15632
		void AddTargetedProjectile(TISpaceCombatProjectileState projectile);

		// Token: 0x06003D11 RID: 15633
		float FireControlFunction();

		// Token: 0x06003D12 RID: 15634
		TISpaceShipState ref_shipCarrier();

		// Token: 0x06003D13 RID: 15635
		TIHabModuleState ref_habModuleCarrier();

		// Token: 0x06003D14 RID: 15636
		bool isShip();

		// Token: 0x06003D15 RID: 15637
		bool isHabModule();

		// Token: 0x06003D16 RID: 15638
		float TargetingBonus(TIShipWeaponTemplate weapon, TIHabState alliedHab);
	}
}
