using System;
using System.Collections.Generic;
using System.Linq;
using FMOD.Studio;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Jobs;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009D8 RID: 2520
	public class MissileController : ProjectileController
	{
		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x06005F09 RID: 24329 RVA: 0x002C7E3B File Offset: 0x002C603B
		// (set) Token: 0x06005F0A RID: 24330 RVA: 0x002C7E43 File Offset: 0x002C6043
		public IDamageable target { get; private set; }

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06005F0B RID: 24331 RVA: 0x002C7E4C File Offset: 0x002C604C
		public override IDamageableType damageableType
		{
			get
			{
				return IDamageableType.Missile;
			}
		}

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06005F0C RID: 24332 RVA: 0x002C7E4F File Offset: 0x002C604F
		private float modScale
		{
			get
			{
				return 0.8f / SpaceCombatManager.GetScalingAdjustmentFactor();
			}
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x06005F0D RID: 24333 RVA: 0x002C7E5C File Offset: 0x002C605C
		private float maxDisplaySize
		{
			get
			{
				return 3f / SpaceCombatManager.GetScalingAdjustmentFactor();
			}
		}

		// Token: 0x06005F0E RID: 24334 RVA: 0x002C7E69 File Offset: 0x002C6069
		public new void Awake()
		{
			base.Awake();
			this.FindMissingReferences();
		}

		// Token: 0x06005F0F RID: 24335 RVA: 0x002C7E78 File Offset: 0x002C6078
		private void FindMissingReferences()
		{
			if (this.missileRenderer == null)
			{
				this.missileRenderer = base.GetComponentInChildren<MeshRenderer>();
			}
			if (this.trackingDisplayObject == null)
			{
				foreach (Transform transform in base.transform.GetChildren())
				{
					if (transform.name.Contains("TrackingUI"))
					{
						this.trackingDisplayObject = transform.gameObject;
						this.trackingDisplayRenderer = transform.GetComponent<SpriteRenderer>();
					}
				}
			}
		}

		// Token: 0x06005F10 RID: 24336 RVA: 0x002C7F18 File Offset: 0x002C6118
		public void UpdateTrackingDisplay()
		{
			if (this.mainCamT == null)
			{
				this.mainCamT = GameControl.spaceCombat.mainCameraTransform;
			}
			if (this.trackingDisplayTransform == null)
			{
				return;
			}
			if (GameControl.spaceCombat.combatHUD.debugHideUI)
			{
				this.trackingDisplayObject.SetActive(false);
				return;
			}
			this.trackingDisplayTransform.LookAt(this.mainCamT.position);
			float sqrMagnitude = (this.mainCamT.position - this.trackingDisplayTransform.position).sqrMagnitude;
			if (sqrMagnitude < this.trackingDisplayEnvelope * this.trackingDisplayEnvelope)
			{
				this.trackingDisplayObject.SetActive(false);
			}
			else
			{
				this.trackingDisplayObject.SetActive(true);
			}
			float num = Mathf.Clamp(sqrMagnitude * this.modScale * GameControl.spaceCombat.projectileScalingFactor, this.minDisplaySize, this.maxDisplaySize);
			this.trackingDisplayTransform.localScale = new Vector3(num, num, 1f);
		}

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x06005F11 RID: 24337 RVA: 0x002C800E File Offset: 0x002C620E
		public override bool isMissile
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005F12 RID: 24338 RVA: 0x002C8014 File Offset: 0x002C6214
		public override bool ThreateningEnemyCombatant(List<CombatantController> combatantList)
		{
			foreach (CombatantController combatantController in combatantList)
			{
				if (base.projectileState.thrustersEnabled)
				{
					return true;
				}
				if (base.projectileState.WillHitSphere(combatantController.position, combatantController.velocityVector, combatantController.damageableType, combatantController))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005F13 RID: 24339 RVA: 0x002C8094 File Offset: 0x002C6294
		public override void Fire(Vector3 originPosition, Vector3 targetPosition, IDamageable target)
		{
			this.FindMissingReferences();
			this.missileRenderer.enabled = true;
			this.missileRenderer.gameObject.transform.localScale = Vector3.one * GameControl.spaceCombat.projectileScalingFactor;
			base.gameObject.SetActive(true);
			base.projectileTransform = base.transform;
			this.missileTemplate = base.weaponTemplate.ref_missileWeapon;
			base.projectileTransform.position = originPosition;
			base.projectileTransform.LookAt(targetPosition);
			if (this.projectileParticleSystem != null)
			{
				this.projectileParticleSystem.Clear();
			}
			this.destructionParticleSystem.Clear();
			base.hasHit = false;
			base.beenDestroyed = false;
			base.clearedLauncher = false;
			this.removedFromLiveProjectiles = false;
			this.maxRunTime_s = this.missileTemplate.targetingRange_km * this.missileTemplate.deltaV_kps * 0.5f;
			this.SetNewTargetData(target);
			float num = SpaceCombatManager.kps2_to_scale(this.missileTemplate.acceleration_g * 0.00980665f);
			float num2 = SpaceCombatManager.kps2_to_scale(this.missileTemplate.deltaV_kps) * 0.5f;
			base.velocityVector = SpaceCombatManager.vector_km_to_scale(base.projectileState.velocityVector_kps);
			this._container.AddProjectile(this, base.transform, ProjectileJobData.MovementType.Missile, base.projectileState, this.missileTemplate.deltaV_kps, num, num2, base.velocityVector, originPosition, target, this.missileTemplate.maneuver_angle, this.missileTemplate.thrustRamp_s, this.missileTemplate.turnRamp_s, this.missileTemplate.rotation_degps);
			this.trackingDisplayTransform = this.trackingDisplayObject.transform;
			this.trackingDisplayRenderer.color = base.projectileState.shootingFaction.template.color;
			this.trackingDisplayRenderer.enabled = true;
		}

		// Token: 0x06005F14 RID: 24340 RVA: 0x002C8264 File Offset: 0x002C6464
		public void SetNewTargetData(IDamageable newTarget)
		{
			this._container.SetProjectileTarget(base.transform, newTarget);
			this.target = newTarget;
			this.targetCombatant = this.target as CombatantController;
			this.targetProjectile = this.target as ProjectileController;
			this.prevTargetPosition = newTarget.transform.position;
		}

		// Token: 0x06005F15 RID: 24341 RVA: 0x002C82C0 File Offset: 0x002C64C0
		public IDamageable Retarget()
		{
			List<IDamageable> list = new List<IDamageable>();
			IDamageable damageable = null;
			SpaceCombatManager combatMgr = GameControl.spaceCombat;
			if (this.missileTemplate.attackMode)
			{
				List<CombatantController> list2 = combatMgr.combatantLookup.Values.Where<CombatantController>((CombatantController x) => !x.destructionTriggered && x.faction != this.projectileState.shootingFaction).ToList<CombatantController>();
				list.AddRange(list2);
			}
			if (this.missileTemplate.defenseMode)
			{
				List<ProjectileController> list3 = combatMgr._reverseProjectiles.Keys.Where<ProjectileController>((ProjectileController x) => x.gameObject.activeSelf && combatMgr._reverseProjectiles[x].shootingFaction != this.projectileState.shootingFaction).ToList<ProjectileController>();
				list.AddRange(list3);
			}
			float num = float.MaxValue;
			foreach (IDamageable damageable2 in list)
			{
				if (!damageable2.isDestroyed)
				{
					float sqrMagnitude = (damageable2.position - this.prevTargetPosition).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						damageable = damageable2;
					}
				}
			}
			return damageable;
		}

		// Token: 0x06005F16 RID: 24342 RVA: 0x002C83DC File Offset: 0x002C65DC
		public override float ApplyDamage(DamageSource source)
		{
			base.beenDestroyed = true;
			if ((source is BeamWeapon.Beam || source is MissileController.BurstDamage) && this.missileTemplate.AOEWeapon && this.IsAnEnemyWithinAOE(source.hitPosition))
			{
				this.DoExplosionAOEDamage(null, source.hitPosition);
				this.MissileImpactVFX(this.projectileParticleTransform.position, base.projectileTransform.forward * -1f);
			}
			else
			{
				this.missileRenderer.enabled = false;
				this.Destruct(this.removedFromLiveProjectiles);
			}
			return source.damage.amount;
		}

		// Token: 0x06005F17 RID: 24343 RVA: 0x002C8476 File Offset: 0x002C6676
		public float GetEstimatedDamage_Points()
		{
			return this.missileTemplate.EstimatedBaseDamageAtRange_points(20f, false);
		}

		// Token: 0x06005F18 RID: 24344 RVA: 0x002C848C File Offset: 0x002C668C
		private bool HasHitTarget()
		{
			float num = 0.023f + (base.velocityVector.magnitude + base.accelerationVector.magnitude) * Time.deltaTime * this.gameTime.currentSpeed * 3.5f;
			this.raycastHitsArray = Physics.RaycastAll(base.projectileTransform.position, base.velocityVector, num, this._collisionMask);
			if (this.raycastHitsArray.Length == 0)
			{
				return false;
			}
			IDamageable damageable;
			RaycastHit raycastHit = base.FilterRaycastsForHits(this.raycastHitsArray.ToList<RaycastHit>(), out damageable);
			if (damageable == null)
			{
				return false;
			}
			DamageSource damageSource = new MissileController.MissileDamage(base.velocityVector_kps, raycastHit.point, base.projectileState.origin, damageable, this.missileTemplate, base.projectileState.shootingFaction, base.projectileState.effectiveMass_kg);
			damageable.ApplyDamage(damageSource);
			if (this.missileTemplate.AOEWeapon)
			{
				this.DoExplosionAOEDamage(damageable, raycastHit.point);
				if (damageable.damageableType == IDamageableType.StationModule)
				{
					GameControl.spaceCombat.habModelController.HabHitByNukeInCombat(base.projectileState.shootingFaction, raycastHit.point);
				}
			}
			this.MissileImpactVFX(raycastHit.point, raycastHit.normal);
			if (damageable.damageableType == IDamageableType.Missile)
			{
				(damageable as MissileController).HitByShooter(raycastHit);
			}
			return true;
		}

		// Token: 0x06005F19 RID: 24345 RVA: 0x002C85D8 File Offset: 0x002C67D8
		public void HitByShooter(RaycastHit hit)
		{
			TISpaceCombatProjectileState ref_projectile = base.ref_projectile;
			TIMissileTemplate ref_missileWeapon = ref_projectile.originWeapon.ref_missileWeapon;
			if (ref_missileWeapon.AOEWeapon)
			{
				DamageSource damageSource = new MissileController.MissileDamage(ref_projectile.velocityVector_kps, hit.point, ref_projectile.origin, this, ref_missileWeapon, ref_projectile.shootingFaction, ref_projectile.effectiveMass_kg);
				this.ApplyDamage(damageSource);
				this.DoExplosionAOEDamage(this, hit.point);
				this.MissileImpactVFX(hit.point, ((IDamageable)this).damageableTransform.forward * -1f);
			}
		}

		// Token: 0x06005F1A RID: 24346 RVA: 0x002C8660 File Offset: 0x002C6860
		private bool IsAnEnemyWithinAOE(Vector3 pointOfImpact)
		{
			IEnumerable<CombatantController> enumerable = GameControl.spaceCombat.combatantLookup.Values.Where<CombatantController>((CombatantController x) => x.faction != base.projectileState.shootingFaction);
			new List<RaycastHit>();
			List<IDamageable> list = new List<IDamageable>();
			if (this.missileTemplate.warheadClass == WarheadClass.ShapedNuclear)
			{
				float num = SpaceCombatManager.km_to_scale(this.missileTemplate.RangeAtOneDamage_km(WarheadClass.ShapedNuclear));
				foreach (RaycastHit raycastHit in TIUtilities.SimpleConeCastAll(base.projectileTransform.position, base.projectileTransform.forward, base.projectileTransform.right, 5, this.missileTemplate.shapedChargeAngle / 2f, num, this._collisionMask))
				{
					IDamageable damageable = raycastHit.collider.gameObject.GetComponentInParent<CombatantController>();
					if (damageable == null)
					{
						damageable = raycastHit.collider.gameObject.GetComponentInParent<ProjectileController>();
					}
					if (damageable != null && !list.Contains(damageable))
					{
						list.Add(damageable);
					}
				}
			}
			foreach (CombatantController combatantController in enumerable)
			{
				if (!combatantController.isDestroyed)
				{
					float num2 = SpaceCombatManager.scale_to_km(Vector3.Distance(pointOfImpact, combatantController.position)) * 1000f;
					float num3 = 0f;
					switch (this.missileTemplate.warheadClass)
					{
					case WarheadClass.Nuclear:
					case WarheadClass.Antimatter:
						num3 = base.weaponTemplate.flatDamage_MJ / 12.566371f / (num2 * num2);
						break;
					case WarheadClass.ShapedNuclear:
						if (Vector3.Angle(base.projectileTransform.forward, combatantController.position - base.projectileTransform.position) < this.missileTemplate.shapedChargeAngle / 2f || list.Contains(combatantController))
						{
							float num4 = Mathf.Tan(0.017453292f * this.missileTemplate.shapedChargeAngle);
							num3 = this.missileTemplate.flatDamage_MJ * 0.1f / (3.1415927f * num4 * num2 * num4 * num2);
						}
						break;
					}
					if (combatantController.ref_projectile == null)
					{
						num3 /= 20f;
					}
					if (num3 >= 1f)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06005F1B RID: 24347 RVA: 0x002C88F0 File Offset: 0x002C6AF0
		private void DoExplosionAOEDamage(IDamageable alreadyHitDamageable, Vector3 pointOfImpact)
		{
			List<IDamageable> list = GameControl.spaceCombat.combatantLookup.Values.ToList<IDamageable>();
			list.AddRange(GameControl.spaceCombat._reverseProjectiles.Keys.ToList<ProjectileController>());
			new List<RaycastHit>();
			List<IDamageable> list2 = new List<IDamageable>();
			if (this.missileTemplate.warheadClass == WarheadClass.ShapedNuclear)
			{
				float num = SpaceCombatManager.km_to_scale(this.missileTemplate.RangeAtOneDamage_km(WarheadClass.ShapedNuclear));
				using (List<RaycastHit>.Enumerator enumerator = TIUtilities.SimpleConeCastAll(base.projectileTransform.position, base.projectileTransform.forward, base.projectileTransform.right, 5, this.missileTemplate.shapedChargeAngle / 2f, num, this._collisionMask).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						RaycastHit raycastHit = enumerator.Current;
						IDamageable damageable = raycastHit.collider.gameObject.GetComponentInParent<CombatantController>();
						if (damageable == null)
						{
							damageable = raycastHit.collider.gameObject.GetComponentInParent<ProjectileController>();
						}
						if (damageable != null && !list2.Contains(damageable))
						{
							list2.Add(damageable);
						}
					}
					goto IL_0141;
				}
			}
			if ((this.missileTemplate.warheadClass == WarheadClass.Nuclear || this.missileTemplate.warheadClass == WarheadClass.Antimatter) && GameControl.spaceCombat.habModelController != null)
			{
				this.CheckIfHabCoreIsCaughtInNukeBlast(pointOfImpact);
			}
			IL_0141:
			foreach (IDamageable damageable2 in list)
			{
				if (damageable2 != alreadyHitDamageable && !damageable2.isDestroyed)
				{
					float num2 = SpaceCombatManager.scale_to_km(Vector3.Distance(pointOfImpact, damageable2.position)) * 1000f;
					float num3 = 0f;
					switch (this.missileTemplate.warheadClass)
					{
					case WarheadClass.Nuclear:
					case WarheadClass.Antimatter:
						num3 = base.weaponTemplate.flatDamage_MJ / 12.566371f / (num2 * num2);
						break;
					case WarheadClass.ShapedNuclear:
						if (Vector3.Angle(base.projectileTransform.forward, damageable2.position - base.projectileTransform.position) < this.missileTemplate.shapedChargeAngle / 2f || list2.Contains(damageable2))
						{
							float num4 = Mathf.Tan(0.017453292f * this.missileTemplate.shapedChargeAngle);
							num3 = this.missileTemplate.flatDamage_MJ * 0.1f / (3.1415927f * num4 * num2 * num4 * num2);
						}
						break;
					}
					if (damageable2.ref_projectile == null)
					{
						num3 /= 20f;
					}
					if (num3 >= 1f)
					{
						DamageSource damageSource = new MissileController.BurstDamage(pointOfImpact, damageable2.position, base.projectileState.origin, damageable2, this.missileTemplate, base.projectileState.shootingFaction, num3);
						damageable2.ApplyDamage(damageSource);
					}
				}
			}
		}

		// Token: 0x06005F1C RID: 24348 RVA: 0x002C8BFC File Offset: 0x002C6DFC
		private void CheckIfHabCoreIsCaughtInNukeBlast(Vector3 pointOfImpact)
		{
			Vector3 position = GameControl.spaceCombat.habModelController.transform.position;
			float num = SpaceCombatManager.scale_to_km(Vector3.Distance(pointOfImpact, position)) * 1000f;
			if (base.weaponTemplate.flatDamage_MJ / 12.566371f / (num * num) / 20f >= 1f)
			{
				GameControl.spaceCombat.habModelController.HabHitByNukeInCombat(base.projectileState.shootingFaction, pointOfImpact);
			}
		}

		// Token: 0x06005F1D RID: 24349 RVA: 0x002C8C70 File Offset: 0x002C6E70
		public override void UpdateController()
		{
			this.UpdateTrackingDisplay();
			if (this.gameTime.Paused)
			{
				return;
			}
			if (base.hasHit)
			{
				return;
			}
			if (!this.removedFromLiveProjectiles && (base.projectileState.deltaV < 0f || Mathf.Approximately(base.projectileState.deltaV, 0f)))
			{
				this.removedFromLiveProjectiles = true;
				base.projectileState.RemoveFromLiveProjectiles();
			}
			float num = (float)this.gameTime.currentTime.DifferenceInSeconds(base.projectileState.launchTime);
			if ((this.removedFromLiveProjectiles && num > this.maxRunTime_s / 2f) || num > this.maxRunTime_s)
			{
				if (this.missileRenderer != null)
				{
					this.missileRenderer.enabled = false;
				}
				this.Destruct(this.removedFromLiveProjectiles);
			}
			if (base.projectileTransform == null)
			{
				return;
			}
			if (!base.beenDestroyed && !base.hasHit && !this.HasHitTarget() && num >= 2f)
			{
				if (!base.clearedLauncher && num > 5f)
				{
					base.clearedLauncher = true;
				}
				this.projectileParticleTransform.localScale = this.projectileParticleDefaultScale * base.projectileState.thrustAmount;
				if (!this.projectileParticleSystem.isPlaying && base.projectileState.thrustersEnabled)
				{
					this.projectileParticleSystem.Play();
				}
				else if (this.projectileParticleSystem.isPlaying && !base.projectileState.thrustersEnabled)
				{
					this.projectileParticleSystem.Stop();
				}
			}
			if ((this.target == null || (this.targetCombatant != null && (!this.targetCombatant.isActiveAndEnabled || this.targetCombatant.destructionTriggered)) || (this.targetProjectile != null && (!this.targetProjectile.isActiveAndEnabled || this.targetProjectile.beenDestroyed))) && !base.beenDestroyed)
			{
				IDamageable damageable = this.Retarget();
				if (damageable == null)
				{
					this.missileRenderer.enabled = false;
					this.projectileParticleSystem.Stop();
					this.Destruct(this.removedFromLiveProjectiles);
					return;
				}
				this.SetNewTargetData(damageable);
			}
			base.velocityVector = base.projectileState.velocityVector_kps * 0.05f;
			if (this.targetCombatant != null)
			{
				this.prevTargetPosition = this.targetCombatant.transform.position;
				return;
			}
			if (this.targetProjectile != null)
			{
				this.prevTargetPosition = this.targetProjectile.transform.position;
			}
		}

		// Token: 0x06005F1E RID: 24350 RVA: 0x002C8F01 File Offset: 0x002C7101
		protected override void OnPause()
		{
			this.isPaused = true;
			if (this.destructionObject.activeInHierarchy)
			{
				this.destructionParticleSystem.Pause();
			}
			if (this.impactObject.activeInHierarchy)
			{
				this.impactParticleSystem.Pause();
			}
		}

		// Token: 0x06005F1F RID: 24351 RVA: 0x002C8F3A File Offset: 0x002C713A
		protected override void OnUnpause()
		{
			this.isPaused = false;
			if (this.destructionObject.activeInHierarchy)
			{
				this.destructionParticleSystem.Play();
			}
			if (this.impactObject.activeInHierarchy)
			{
				this.impactParticleSystem.Play();
			}
		}

		// Token: 0x06005F20 RID: 24352 RVA: 0x002C8F74 File Offset: 0x002C7174
		private void MissileImpactVFX(Vector3 pointOfImpact, Vector3 normalOfPointOfImpact)
		{
			Vector3 vector = Vector3.Reflect(pointOfImpact - base.projectileTransform.position, normalOfPointOfImpact);
			if (this.missileTemplate.warheadClass == WarheadClass.ShapedNuclear)
			{
				vector = base.projectileTransform.forward;
			}
			base.projectileTransform.position = pointOfImpact;
			base.velocityVector = Vector3.zero;
			this.projectileParticleSystem.Stop();
			if (this.eventInstance.isValid())
			{
				this.eventInstance.Stop(STOP_MODE.IMMEDIATE);
			}
			this.missileRenderer.enabled = false;
			base.hasHit = true;
			base.Impact(pointOfImpact, vector);
			this.Destruct(this.removedFromLiveProjectiles);
			if (this.missileTemplate.AOEWeapon)
			{
				Mood.TriggerEvent(Mood.Event.SDKL_Explosion);
			}
		}

		// Token: 0x06005F21 RID: 24353 RVA: 0x002C9029 File Offset: 0x002C7229
		public override void Destruct(bool isAlreadyRemovedFromLiveProjectiles = false)
		{
			this.trackingDisplayRenderer.enabled = false;
			base.Destruct(isAlreadyRemovedFromLiveProjectiles);
		}

		// Token: 0x06005F22 RID: 24354 RVA: 0x002C9040 File Offset: 0x002C7240
		public void OnDrawGizmos()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			float num = 0.023f + (base.velocityVector.magnitude + base.accelerationVector.magnitude) * Time.deltaTime * this.gameTime.currentSpeed * 1.05f;
			Gizmos.DrawLine(base.projectileTransform.position, base.projectileTransform.position + base.velocityVector * num);
		}

		// Token: 0x04004349 RID: 17225
		protected TIMissileTemplate missileTemplate;

		// Token: 0x0400434B RID: 17227
		private const float ignitionDelay_s = 2f;

		// Token: 0x0400434C RID: 17228
		private const float DV_cheat = 0.5f;

		// Token: 0x0400434D RID: 17229
		public Renderer missileRenderer;

		// Token: 0x0400434E RID: 17230
		private float maxRunTime_s;

		// Token: 0x0400434F RID: 17231
		private bool removedFromLiveProjectiles;

		// Token: 0x04004350 RID: 17232
		private CombatantController targetCombatant;

		// Token: 0x04004351 RID: 17233
		private ProjectileController targetProjectile;

		// Token: 0x04004352 RID: 17234
		private Vector3 prevTargetPosition;

		// Token: 0x04004353 RID: 17235
		[Header("Tracking UI")]
		public GameObject trackingDisplayObject;

		// Token: 0x04004354 RID: 17236
		public SpriteRenderer trackingDisplayRenderer;

		// Token: 0x04004355 RID: 17237
		private float trackingDisplayEnvelope = 2f;

		// Token: 0x04004356 RID: 17238
		private float minDisplaySize;

		// Token: 0x04004357 RID: 17239
		private Transform mainCamT;

		// Token: 0x04004358 RID: 17240
		public Transform trackingDisplayTransform;

		// Token: 0x02001357 RID: 4951
		public class MissileDamage : ProjectileDamageSource
		{
			// Token: 0x06009001 RID: 36865 RVA: 0x0033F500 File Offset: 0x0033D700
			public MissileDamage(Vector3 inboundVelocityVector_kps, Vector3 hitPosition, CombatWeaponCarrierState attacker, IDamageable target, TIMissileTemplate missileTemplate, TIFactionState launchingFaction, float warheadMass_kg)
			{
				base.attacker = attacker;
				base.hitPosition = hitPosition;
				base.warheadMass_kg = warheadMass_kg;
				Vector3 vector = inboundVelocityVector_kps - target.velocityVector_kps;
				DamageType damageType = missileTemplate.GetDamageType();
				CombatantShipController combatantShipController = target as CombatantShipController;
				if (combatantShipController != null)
				{
					float num = TIUtilities.RandomFloatValue();
					if (TIGameState.Valid(attacker.ref_shipCarrier()))
					{
						num += Mathf.Max(0f, attacker.ref_shipCarrier().TargetingBonus(missileTemplate, GameControl.spaceCombat.combatState.AlliedHab(attacker)));
					}
					if (!missileTemplate.AOEWeapon && num < combatantShipController.ShipState.ECMValue(launchingFaction, GameControl.spaceCombat.combatState.AlliedHab(combatantShipController.WeaponCarrierState)))
					{
						base.damage = new Damage(missileTemplate, 0f, damageType, 0f, 0f, 0, launchingFaction);
						return;
					}
				}
				base.damage = missileTemplate.GetComplexDamage(0f, target.damageableType, target.GetCrossSectionalArea_m2(float.MaxValue), vector.magnitude, attacker, launchingFaction, -1f);
			}
		}

		// Token: 0x02001358 RID: 4952
		public class BurstDamage : DamageSource
		{
			// Token: 0x06009002 RID: 36866 RVA: 0x0033F610 File Offset: 0x0033D810
			public BurstDamage(Vector3 origin, Vector3 hitPosition, CombatWeaponCarrierState attacker, IDamageable target, TIMissileTemplate missileTemplate, TIFactionState launchingFaction, float damageValue)
			{
				base.attacker = attacker;
				base.hitPosition = hitPosition;
				if (target.damageableType == IDamageableType.StationModule)
				{
					base.damage = new Damage(missileTemplate, 0f, DamageType.Thermal, damageValue * 3f, 0f, 0, launchingFaction);
					return;
				}
				if (missileTemplate.warheadClass == WarheadClass.ShapedNuclear && missileTemplate.shapedChargeAngle < 1f)
				{
					base.damage = new Damage(missileTemplate, 0f, DamageType.Thermal, damageValue, 0f, 0, launchingFaction);
					return;
				}
				base.damage = new Damage(missileTemplate, 0f, DamageType.Thermal, 0f, 0f, (int)damageValue, launchingFaction);
			}
		}
	}
}
