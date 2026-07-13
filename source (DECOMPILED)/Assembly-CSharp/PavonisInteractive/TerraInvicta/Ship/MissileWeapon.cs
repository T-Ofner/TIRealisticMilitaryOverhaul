using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000979 RID: 2425
	public class MissileWeapon : Weapon
	{
		// Token: 0x06005C33 RID: 23603 RVA: 0x002B7435 File Offset: 0x002B5635
		public MissileWeapon(CombatantShipController ship, ModuleDataEntry weaponData)
			: base(ship, weaponData)
		{
			this.missileTemplate = base.weaponTemplate.ref_missileWeapon;
		}

		// Token: 0x06005C34 RID: 23604 RVA: 0x002B7450 File Offset: 0x002B5650
		public MissileWeapon(CombatHabModuleController habModule, ModuleDataEntry weaponData, int slot)
			: base(habModule, weaponData, slot)
		{
			this.missileTemplate = base.weaponTemplate.ref_missileWeapon;
		}

		// Token: 0x06005C35 RID: 23605 RVA: 0x002B746C File Offset: 0x002B566C
		public override Vector3 GetPositionToTarget(IDamageable targetToCheck, out bool impossible)
		{
			if (targetToCheck == null)
			{
				impossible = true;
				return Vector3.zero;
			}
			IDamageableType damageableType = targetToCheck.damageableType;
			if (damageableType == IDamageableType.Ship || damageableType == IDamageableType.Missile)
			{
				return TISpaceCombatProjectileState.SecondOrderInterceptPosition(base.position, base.combatant.velocityVector, SpaceCombatManager.km_to_scale(this.missileTemplate.deltaV_kps), targetToCheck.position, targetToCheck.velocityVector, targetToCheck.accelerationVector, base.weaponTemplate.cooldown_s, out impossible);
			}
			return TISpaceCombatProjectileState.FirstOrderInterceptPosition(base.position, base.combatant.velocityVector, SpaceCombatManager.km_to_scale(this.missileTemplate.deltaV_kps), targetToCheck.position, targetToCheck.velocityVector, out impossible);
		}

		// Token: 0x06005C36 RID: 23606 RVA: 0x002B750C File Offset: 0x002B570C
		public override bool TryFire(DateTime currentTime)
		{
			if (!base.TryFireCommon(currentTime))
			{
				return false;
			}
			ShipWeaponVisController shipWeaponVisController = base.SelectWeaponVisualization(this.targetedPosition);
			ProjectileController projectileController = base.combatant.combatMgr.SetProjectile(shipWeaponVisController);
			base.combatant.combatMgr._reverseProjectiles[projectileController].Fire(base.combatant.WeaponCarrierState, base.weaponTemplate.ref_missileWeapon, this.gameTime.currentTime, shipWeaponVisController.firePoint.transform.position, this.targetedPosition, base.combatant.velocityVector_kps);
			projectileController.Fire(shipWeaponVisController.firePoint.transform.position, this.targetedPosition, base.target);
			base.EnterCooldown(false, false, false, 0);
			TISpaceCombatProjectileState ref_projectile = base.target.ref_projectile;
			base.combatant.WeaponCarrierState.FireWeapon(base.weaponData, ref_projectile);
			base.SelectWeaponVisualization(this.targetedPosition).Fire(ref_projectile != null, null);
			return true;
		}

		// Token: 0x04004164 RID: 16740
		public TIMissileTemplate missileTemplate;
	}
}
