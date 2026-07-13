using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000961 RID: 2401
	public class DefenseFireMode : IFireMode
	{
		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06005B68 RID: 23400 RVA: 0x002B4547 File Offset: 0x002B2747
		// (set) Token: 0x06005B69 RID: 23401 RVA: 0x002B454F File Offset: 0x002B274F
		public IWeapon weapon { get; private set; }

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06005B6A RID: 23402 RVA: 0x002B4558 File Offset: 0x002B2758
		public FireMode mode
		{
			get
			{
				return FireMode.Defense;
			}
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06005B6B RID: 23403 RVA: 0x002B455B File Offset: 0x002B275B
		public string displayName
		{
			get
			{
				if (!this.weaponTemplate.CanOnlyDefensivelyTargetMissiles())
				{
					return Loc.T("UI.SpaceCombat.Defense");
				}
				return Loc.T("UI.SpaceCombat.MissileDefense");
			}
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06005B6C RID: 23404 RVA: 0x002B457F File Offset: 0x002B277F
		public string description
		{
			get
			{
				if (!this.weaponTemplate.CanOnlyDefensivelyTargetMissiles())
				{
					return Loc.T("UI.SpaceCombat.Defense.description");
				}
				return Loc.T("UI.SpaceCombat.MissileDefense.description");
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06005B6D RID: 23405 RVA: 0x002B45A3 File Offset: 0x002B27A3
		public string iconPath
		{
			get
			{
				if (!this.weaponTemplate.CanOnlyDefensivelyTargetMissiles())
				{
					return "ui_spacecombat/BUT_mode_defense";
				}
				return "ui_spacecombat/BUT_mode_missiledefense";
			}
		}

		// Token: 0x06005B6E RID: 23406 RVA: 0x002B45C0 File Offset: 0x002B27C0
		public DefenseFireMode(IWeapon weapon)
		{
			this.weapon = weapon;
			this.weaponAsset = weapon as Weapon;
			this.weaponTemplate = this.weaponAsset.weaponTemplate;
			this.combatantTransform = weapon.combatant.combatantTransform;
			this.weaponClass = this.weaponTemplate.weaponClass;
			this.firingState = this.weaponAsset.combatant.WeaponCarrierState;
			this.saturatedTargetableProjectiles = new List<DefenseFireMode.TargetingData>();
			this.faction = this.firingState.GetFaction();
			float num = SpaceCombatManager.km_to_scale(this.weaponTemplate.targetingRange_km);
			this.effectiveRange_u = Mathf.Min(num, SpaceCombatManager.km_to_scale(this.weaponTemplate.EffectiveRangeAgainstProjectiles_km()));
			if (this.firingState.isShip())
			{
				this.effectiveRange_u += this.firingState.ref_shipCarrier().hull.length_m / 2f * GameControl.spaceCombat.modelScalingFactor;
			}
			else
			{
				float num2 = 50f;
				this.effectiveRange_u += num2 / 2f * GameControl.spaceCombat.modelScalingFactor;
			}
			this.saturationValue = (this.SaturationValues.ContainsKey(this.weaponClass) ? this.SaturationValues[this.weaponClass] : (-1));
		}

		// Token: 0x06005B6F RID: 23407 RVA: 0x002B4738 File Offset: 0x002B2938
		public bool SufficientDamageToFire(float distance_km, float minDamage)
		{
			WeaponClass weaponClass = this.weaponClass;
			if (weaponClass != WeaponClass.Laser)
			{
				if (weaponClass != WeaponClass.Particle)
				{
					return true;
				}
				if (this.firingState.isShip() && this.firingState.ref_shipCarrier() != null)
				{
					return distance_km <= this.firingState.ref_shipCarrier().effectiveBeamWeaponRange_km[minDamage][this.weaponTemplate.dataName];
				}
				return distance_km <= this.weaponTemplate.ref_particleWeapon.RangeToDoDamage_km(minDamage, null);
			}
			else
			{
				if (this.firingState.isShip() && this.firingState.ref_shipCarrier() != null)
				{
					return distance_km <= this.firingState.ref_shipCarrier().effectiveBeamWeaponRange_km[minDamage][this.weaponTemplate.dataName];
				}
				return distance_km <= this.weaponTemplate.ref_laserWeapon.RangeToDoDamage_km(minDamage, null);
			}
		}

		// Token: 0x06005B70 RID: 23408 RVA: 0x002B4828 File Offset: 0x002B2A28
		public float GetExpectedDamage(float distance_km, IDamageable target)
		{
			switch (this.weaponClass)
			{
			case WeaponClass.Laser:
				return this.weaponTemplate.ref_laserWeapon.EstimatedDamageAtRange_MJ(distance_km, target.GetCrossSectionalArea_m2(float.MaxValue), this.firingState) / 20f;
			case WeaponClass.Particle:
				return this.weaponTemplate.DamageAtRange_points(distance_km, target.GetCrossSectionalArea_m2(float.MaxValue), this.firingState, 0f, 0f, false).directDamage_Points;
			}
			return this.weaponTemplate.BaseDamageAtRange_points(distance_km, false);
		}

		// Token: 0x06005B71 RID: 23409 RVA: 0x002B48C4 File Offset: 0x002B2AC4
		public IDamageable AcquireTarget(DateTime currentTime, out Vector3 targetPosition, out float distanceToTarget_km)
		{
			targetPosition = Vector3.zero;
			IDamageable damageable = null;
			float num = float.MaxValue;
			distanceToTarget_km = float.MaxValue;
			this.saturatedTargetableProjectiles.Clear();
			foreach (ProjectileController projectileController in GameControl.spaceCombat._projectiles.Values)
			{
				if (!(projectileController == null) && !(projectileController.projectileState.shootingFaction == this.faction) && (projectileController.isMissile || (!this.weaponTemplate.isMissileWeapon && (!this.weaponTemplate.isParticleWeapon || this.weaponTemplate.ref_particleWeapon.dispersionModel != ParticleBeamDispersionModel.Charged))) && !projectileController.hasHit && !projectileController.beenDestroyed && projectileController.weaponController.weaponTemplate.isPointDefenseTargetable)
				{
					bool flag;
					Vector3 positionToTarget = this.weaponAsset.GetPositionToTarget(projectileController, out flag);
					if (!flag && this.weaponAsset.InArc(positionToTarget, projectileController.velocityVector, projectileController.accelerationVector))
					{
						float num2 = Vector3.Distance(this.combatantTransform.position, positionToTarget);
						distanceToTarget_km = SpaceCombatManager.scale_to_km(num2);
						if (num2 < this.effectiveRange_u && num2 < num && this.SufficientDamageToFire(distanceToTarget_km, projectileController.projectileState.originWeapon.minDamageForPDToFire) && projectileController.ThreateningEnemyCombatant(this.weapon.combatant.alliedCombatants))
						{
							if (this.saturationValue > 0 && projectileController.projectileState.enemiesTargetingMe.Count >= this.saturationValue)
							{
								this.saturatedTargetableProjectiles.Add(new DefenseFireMode.TargetingData(projectileController, num2, positionToTarget, distanceToTarget_km));
							}
							else
							{
								num = num2;
								damageable = projectileController;
								targetPosition = positionToTarget;
							}
						}
					}
				}
			}
			if (damageable == null && this.saturatedTargetableProjectiles.Count > 0)
			{
				foreach (DefenseFireMode.TargetingData targetingData in this.saturatedTargetableProjectiles)
				{
					if (targetingData.scaledDistance < num && (TIGlobalConfig.globalConfig.alwaysFireAtSaturated || targetingData.distance_km < (float)(100 * this.saturationValue) || targetingData.possibleTargetProjectile.projectileState.enemiesTargetingMe.Count < this.saturationValue * 2))
					{
						num = targetingData.scaledDistance;
						damageable = targetingData.possibleTargetProjectile;
						targetPosition = targetingData.candidateTargetPosition;
						distanceToTarget_km = targetingData.distance_km;
					}
				}
			}
			if (damageable != null)
			{
				distanceToTarget_km = SpaceCombatManager.scale_to_km(num);
			}
			return damageable;
		}

		// Token: 0x0400411B RID: 16667
		private Weapon weaponAsset;

		// Token: 0x0400411C RID: 16668
		private TIShipWeaponTemplate weaponTemplate;

		// Token: 0x0400411D RID: 16669
		private readonly float effectiveRange_u;

		// Token: 0x0400411E RID: 16670
		private WeaponClass weaponClass;

		// Token: 0x0400411F RID: 16671
		private CombatWeaponCarrierState firingState;

		// Token: 0x04004120 RID: 16672
		private Transform combatantTransform;

		// Token: 0x04004121 RID: 16673
		private TIFactionState faction;

		// Token: 0x04004122 RID: 16674
		private int saturationValue = -1;

		// Token: 0x04004123 RID: 16675
		private List<DefenseFireMode.TargetingData> saturatedTargetableProjectiles;

		// Token: 0x04004124 RID: 16676
		private readonly Dictionary<WeaponClass, int> SaturationValues = new Dictionary<WeaponClass, int>
		{
			{
				WeaponClass.Missile,
				1
			},
			{
				WeaponClass.NavalGun,
				4
			},
			{
				WeaponClass.Magnetic,
				2
			}
		};

		// Token: 0x0200130A RID: 4874
		private struct TargetingData
		{
			// Token: 0x06008F38 RID: 36664 RVA: 0x0033D03E File Offset: 0x0033B23E
			public TargetingData(ProjectileController possibleTargetProjectile, float scaledDistance, Vector3 candidateTargetPosition, float distance_km)
			{
				this.possibleTargetProjectile = possibleTargetProjectile;
				this.scaledDistance = scaledDistance;
				this.candidateTargetPosition = candidateTargetPosition;
				this.distance_km = distance_km;
			}

			// Token: 0x04006E1B RID: 28187
			public ProjectileController possibleTargetProjectile;

			// Token: 0x04006E1C RID: 28188
			public float scaledDistance;

			// Token: 0x04006E1D RID: 28189
			public Vector3 candidateTargetPosition;

			// Token: 0x04006E1E RID: 28190
			public float distance_km;
		}
	}
}
