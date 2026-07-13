using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000973 RID: 2419
	public abstract class TIAttackFireMode
	{
		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06005BE8 RID: 23528 RVA: 0x002B56F8 File Offset: 0x002B38F8
		// (set) Token: 0x06005BE9 RID: 23529 RVA: 0x002B5700 File Offset: 0x002B3900
		public IWeapon weapon { get; protected set; }

		// Token: 0x06005BEA RID: 23530 RVA: 0x002B570C File Offset: 0x002B390C
		public float GetExpectedDamage(float distance_km, IDamageable target)
		{
			switch (this.weaponClass)
			{
			case WeaponClass.Laser:
				return this.weaponTemplate.ref_laserWeapon.EstimatedDamageAtRange_MJ(distance_km, target.GetCrossSectionalArea_m2(float.MaxValue), this.combatant.WeaponCarrierState) / 20f;
			case WeaponClass.Particle:
				return this.weaponTemplate.DamageAtRange_points(distance_km, target.GetCrossSectionalArea_m2(float.MaxValue), this.combatant.WeaponCarrierState, 0f, 0f, true).directDamage_Points;
			}
			return this.weaponTemplate.BaseDamageAtRange_points(distance_km, false);
		}

		// Token: 0x06005BEB RID: 23531 RVA: 0x002B57A8 File Offset: 0x002B39A8
		public float GetEfficientWeaponRange_km()
		{
			return this.weaponTemplate.targetingRange_km;
		}

		// Token: 0x06005BEC RID: 23532 RVA: 0x002B57B8 File Offset: 0x002B39B8
		protected float GetMinimumExpectedDamageToFire(CombatantController target)
		{
			CombatShipController combatShipController = target as CombatShipController;
			if (combatShipController != null && this.ship != null)
			{
				float num;
				ArmorFacing armorFacing = (this.ship.hull as Hull).BearingFacing(this.combatant.combatantTransform, combatShipController.combatantTransform, out num);
				TISpaceShipState.ArmorData armorData = combatShipController.ShipState.armor[armorFacing];
				if (armorData.armorValue == 0 || armorData.chippedPct > 0.2f)
				{
					return 0.15f;
				}
			}
			return 1f;
		}

		// Token: 0x04004146 RID: 16710
		protected TIShipWeaponTemplate weaponTemplate;

		// Token: 0x04004147 RID: 16711
		protected WeaponClass weaponClass;

		// Token: 0x04004148 RID: 16712
		protected CombatantController combatant;

		// Token: 0x04004149 RID: 16713
		protected Transform combatantTransform;

		// Token: 0x0400414A RID: 16714
		protected Weapon weaponAsset;

		// Token: 0x0400414B RID: 16715
		protected CombatShipController ship;

		// Token: 0x0400414C RID: 16716
		protected float scaledTargetingRange;
	}
}
