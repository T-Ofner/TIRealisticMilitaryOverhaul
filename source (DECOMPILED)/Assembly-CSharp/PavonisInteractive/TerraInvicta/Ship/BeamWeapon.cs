using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000977 RID: 2423
	public class BeamWeapon : Weapon
	{
		// Token: 0x06005C2A RID: 23594 RVA: 0x002B7149 File Offset: 0x002B5349
		public BeamWeapon(CombatantShipController ship, ModuleDataEntry weaponData)
			: base(ship, weaponData)
		{
			this.beamWeapon = weaponData.moduleTemplate as TIBeamWeaponTemplate;
		}

		// Token: 0x06005C2B RID: 23595 RVA: 0x002B7164 File Offset: 0x002B5364
		public BeamWeapon(CombatHabModuleController module, ModuleDataEntry weaponData, int slot)
			: base(module, weaponData, slot)
		{
			this.beamWeapon = weaponData.moduleTemplate as TIBeamWeaponTemplate;
		}

		// Token: 0x06005C2C RID: 23596 RVA: 0x002B7180 File Offset: 0x002B5380
		public BeamWeapon(TIGameState dummy, ModuleDataEntry weaponData)
			: base(dummy, weaponData)
		{
			this.beamWeapon = weaponData.moduleTemplate as TIBeamWeaponTemplate;
		}

		// Token: 0x06005C2D RID: 23597 RVA: 0x002B719C File Offset: 0x002B539C
		public override bool TryFire(DateTime currentTime)
		{
			if (!base.TryFireCommon(currentTime))
			{
				return false;
			}
			bool flag = base.target.damageableType == IDamageableType.BallisticProjectile || base.target.damageableType == IDamageableType.Missile;
			base.EnterCooldown(TISpaceShipState.LaserDownfiring(base.weaponTemplate, flag ? base.target.ref_projectile : null), false, false, 0);
			base.combatant.WeaponCarrierState.FireWeapon(base.weaponData, flag ? base.target.ref_projectile : null);
			ShipWeaponVisController shipWeaponVisController = base.SelectWeaponVisualization(this.targetedPosition);
			shipWeaponVisController.Fire(flag, null);
			base.target.ApplyDamage(new BeamWeapon.Beam(base.target, shipWeaponVisController.transform.position, this.targetedPosition, this.beamWeapon, base.combatant.WeaponCarrierState));
			return true;
		}

		// Token: 0x06005C2E RID: 23598 RVA: 0x002B726F File Offset: 0x002B546F
		public BeamWeapon.Beam GetDamageSource(CombatWeaponCarrierState attacker, float distance_km)
		{
			return new BeamWeapon.Beam(base.target, distance_km, this.beamWeapon, attacker);
		}

		// Token: 0x04004163 RID: 16739
		public TIBeamWeaponTemplate beamWeapon;

		// Token: 0x02001311 RID: 4881
		public class Beam : DamageSource
		{
			// Token: 0x06008F4F RID: 36687 RVA: 0x0033D364 File Offset: 0x0033B564
			public Beam(IDamageable target, Vector3 start, Vector3 end, TIBeamWeaponTemplate weaponTemplate, CombatWeaponCarrierState attacker)
			{
				base.attacker = attacker;
				Ray ray = new Ray(start, end - start);
				float num = Vector3.Distance(end, start);
				using (List<Collider>.Enumerator enumerator = target.hitColliders.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						RaycastHit raycastHit;
						if (enumerator.Current.Raycast(ray, out raycastHit, num))
						{
							base.hitPosition = raycastHit.point;
							break;
						}
					}
				}
				float num2 = SpaceCombatManager.scale_to_km(num);
				DamageBreakdown damageBreakdown = weaponTemplate.DamageAtRange_points(num2, target.GetCrossSectionalArea_m2(float.MaxValue), attacker, 0f, 0f, true);
				base.damage = new Damage(weaponTemplate, num2, weaponTemplate.GetDamageType(), damageBreakdown.directDamage_Points, damageBreakdown.chippingDamage_Points, 0, attacker.GetFaction());
			}

			// Token: 0x06008F50 RID: 36688 RVA: 0x0033D444 File Offset: 0x0033B644
			public Beam(IDamageable target, float distance_km, Vector3 hitPosition_, TIBeamWeaponTemplate weaponTemplate, CombatWeaponCarrierState attacker)
			{
				base.attacker = attacker;
				base.hitPosition = hitPosition_;
				DamageBreakdown damageBreakdown = weaponTemplate.DamageAtRange_points(distance_km, target.GetCrossSectionalArea_m2(float.MaxValue), attacker, 0f, 0f, true);
				base.damage = new Damage(weaponTemplate, distance_km, weaponTemplate.GetDamageType(), damageBreakdown.directDamage_Points, damageBreakdown.chippingDamage_Points, 0, (attacker != null) ? attacker.GetFaction() : null);
			}

			// Token: 0x06008F51 RID: 36689 RVA: 0x0033D4B8 File Offset: 0x0033B6B8
			public Beam(IDamageable target, float distance_km, TIBeamWeaponTemplate weaponTemplate, CombatWeaponCarrierState attacker)
			{
				base.attacker = attacker;
				base.hitPosition = target.transform.position + target.transform.forward;
				DamageBreakdown damageBreakdown = weaponTemplate.DamageAtRange_points(distance_km, target.GetCrossSectionalArea_m2(float.MaxValue), attacker, 0f, 0f, true);
				base.damage = new Damage(weaponTemplate, distance_km, weaponTemplate.GetDamageType(), damageBreakdown.directDamage_Points, damageBreakdown.chippingDamage_Points, 0, attacker.GetFaction());
			}
		}
	}
}
