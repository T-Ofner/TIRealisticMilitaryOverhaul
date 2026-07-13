using System;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Jobs;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009F3 RID: 2547
	public abstract class ProjectileController : MonoBehaviour, IDamageable
	{
		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x0600617C RID: 24956 RVA: 0x002D3F71 File Offset: 0x002D2171
		public virtual IDamageableType damageableType
		{
			get
			{
				return IDamageableType.BallisticProjectile;
			}
		}

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x0600617D RID: 24957 RVA: 0x002D3F74 File Offset: 0x002D2174
		// (set) Token: 0x0600617E RID: 24958 RVA: 0x002D3F7C File Offset: 0x002D217C
		public TISpaceCombatProjectileState projectileState { get; private set; }

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x0600617F RID: 24959 RVA: 0x002D3F85 File Offset: 0x002D2185
		public CombatTargetableState combatTargetableState
		{
			get
			{
				return this.projectileState;
			}
		}

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x06006180 RID: 24960 RVA: 0x002D3F8D File Offset: 0x002D218D
		// (set) Token: 0x06006181 RID: 24961 RVA: 0x002D3F95 File Offset: 0x002D2195
		public Transform projectileTransform { get; protected set; }

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06006182 RID: 24962 RVA: 0x002D3F9E File Offset: 0x002D219E
		// (set) Token: 0x06006183 RID: 24963 RVA: 0x002D3FA6 File Offset: 0x002D21A6
		public List<Collider> hitColliders { get; protected set; }

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06006184 RID: 24964 RVA: 0x002D3FAF File Offset: 0x002D21AF
		// (set) Token: 0x06006185 RID: 24965 RVA: 0x002D3FB7 File Offset: 0x002D21B7
		public ShipWeaponVisController weaponController { get; protected set; }

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06006186 RID: 24966 RVA: 0x002D3FC0 File Offset: 0x002D21C0
		// (set) Token: 0x06006187 RID: 24967 RVA: 0x002D3FC8 File Offset: 0x002D21C8
		public bool clearedLauncher { get; protected set; }

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06006188 RID: 24968 RVA: 0x002D3FD1 File Offset: 0x002D21D1
		// (set) Token: 0x06006189 RID: 24969 RVA: 0x002D3FD9 File Offset: 0x002D21D9
		public bool hasHit { get; protected set; }

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x0600618A RID: 24970 RVA: 0x002D3FE2 File Offset: 0x002D21E2
		// (set) Token: 0x0600618B RID: 24971 RVA: 0x002D3FEA File Offset: 0x002D21EA
		public bool beenDestroyed { get; protected set; }

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x0600618C RID: 24972 RVA: 0x002D3FF3 File Offset: 0x002D21F3
		// (set) Token: 0x0600618D RID: 24973 RVA: 0x002D3FFB File Offset: 0x002D21FB
		public Vector3 velocityVector { get; protected set; }

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x0600618E RID: 24974 RVA: 0x002D4004 File Offset: 0x002D2204
		public Vector3 accelerationVector
		{
			get
			{
				return this.v3_accelerationVector;
			}
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x0600618F RID: 24975 RVA: 0x002D400C File Offset: 0x002D220C
		public Vector3 accelerationVector_kps
		{
			get
			{
				return this.v3_accelerationVector_kps;
			}
		}

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06006190 RID: 24976 RVA: 0x002D4014 File Offset: 0x002D2214
		public Vector3 v3_accelerationVector_kps
		{
			get
			{
				return this.v3_accelerationVector / 0.05f;
			}
		}

		// Token: 0x06006191 RID: 24977 RVA: 0x002D4026 File Offset: 0x002D2226
		public float GetCrossSectionalArea_m2(float angle)
		{
			return this.projectileState.CrossSectionalArea_m2(angle);
		}

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x06006192 RID: 24978 RVA: 0x002D4034 File Offset: 0x002D2234
		protected TIProjectileWeaponTemplate weaponTemplate
		{
			get
			{
				return this.projectileState.originWeapon;
			}
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06006193 RID: 24979 RVA: 0x002D4041 File Offset: 0x002D2241
		public float warheadMass_kg
		{
			get
			{
				return this.weaponTemplate.warheadMass_kg;
			}
		}

		// Token: 0x06006194 RID: 24980 RVA: 0x002D404E File Offset: 0x002D224E
		public Vector3 positionAtTime(DateTime currentTime)
		{
			return this.projectileState.ProjectedLinearPositionAtTime_FromCurrent(currentTime);
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06006195 RID: 24981 RVA: 0x002D405C File Offset: 0x002D225C
		public TISpaceCombatProjectileState ref_projectile
		{
			get
			{
				return this.projectileState;
			}
		}

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06006196 RID: 24982 RVA: 0x002D4064 File Offset: 0x002D2264
		Vector3 IDamageable.velocityVector
		{
			get
			{
				return this.velocityVector;
			}
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06006197 RID: 24983 RVA: 0x002D406C File Offset: 0x002D226C
		Transform IDamageable.damageableTransform
		{
			get
			{
				return this.projectileTransform;
			}
		}

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06006198 RID: 24984 RVA: 0x002D4074 File Offset: 0x002D2274
		public Vector3 velocityVector_kps
		{
			get
			{
				return this.projectileState.velocityVector_kps;
			}
		}

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06006199 RID: 24985 RVA: 0x002D4081 File Offset: 0x002D2281
		public Vector3 position
		{
			get
			{
				return this.projectileTransform.position;
			}
		}

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x0600619A RID: 24986 RVA: 0x002D408E File Offset: 0x002D228E
		public bool isDestroyed
		{
			get
			{
				return this.beenDestroyed || this.hasHit;
			}
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x0600619B RID: 24987 RVA: 0x002D40A0 File Offset: 0x002D22A0
		public virtual bool isMissile
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600619C RID: 24988
		public abstract void Fire(Vector3 originPosition, Vector3 targetPosition, IDamageable target = null);

		// Token: 0x0600619D RID: 24989 RVA: 0x002D40A4 File Offset: 0x002D22A4
		public virtual bool ThreateningEnemyCombatant(List<CombatantController> combatantList)
		{
			foreach (CombatantController combatantController in combatantList)
			{
				if (this.projectileState.WillHitSphere(combatantController.position, combatantController.velocityVector, combatantController.damageableType, combatantController))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600619E RID: 24990 RVA: 0x002D4114 File Offset: 0x002D2314
		public void Awake()
		{
			this._collisionMask = 1 << LayerMask.NameToLayer("HurtBox");
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this.projectileParticleSystem = base.gameObject.GetComponentInChildren<ParticleSystem>();
			if (this.projectileParticleSystem)
			{
				this.projectileParticleTransform = this.projectileParticleSystem.transform;
				this.projectileParticleDefaultScale = this.projectileParticleTransform.localScale;
			}
			if (this.hitColliders == null)
			{
				this.hitColliders = new List<Collider>();
			}
			else
			{
				this.hitColliders.Clear();
			}
			if (this.projectileCollider != null)
			{
				this.hitColliders.Add(this.projectileCollider);
				return;
			}
			GameObject gameObject = new GameObject("Hitbox");
			this.projectileCollider = gameObject.AddComponent<BoxCollider>();
			(this.projectileCollider as BoxCollider).size = new Vector3(1f, 1f, 1f * GameControl.spaceCombat.projectileScalingFactor);
			this.hitColliders.Add(this.projectileCollider);
			gameObject.transform.SetParent(base.transform, false);
		}

		// Token: 0x0600619F RID: 24991 RVA: 0x002D4234 File Offset: 0x002D2434
		private void Update()
		{
			if (this.gameTime.currentSpeed == 0f && !this.isPaused)
			{
				this.OnPause();
			}
			else if (this.isPaused && this.gameTime.currentSpeed != 0f)
			{
				this.OnUnpause();
			}
			if (this.gameTime.Paused)
			{
				return;
			}
			if (this.beenDestroyed)
			{
				this.timeUntilDestroy -= Time.deltaTime;
				if (this.timeUntilDestroy <= 0f)
				{
					this.Destroy();
				}
			}
		}

		// Token: 0x060061A0 RID: 24992
		public abstract void UpdateController();

		// Token: 0x060061A1 RID: 24993
		protected abstract void OnPause();

		// Token: 0x060061A2 RID: 24994
		protected abstract void OnUnpause();

		// Token: 0x060061A3 RID: 24995 RVA: 0x002D42C0 File Offset: 0x002D24C0
		public void Initialize(ProjectileJobContainer container, ShipWeaponVisController weaponController, TISpaceCombatProjectileState projectileState)
		{
			this._container = container;
			this.projectileTransform = base.transform;
			this.weaponController = weaponController;
			TIProjectileWeaponTemplate ref_projectileWeapon = weaponController.weaponTemplate.ref_projectileWeapon;
			this.SetImpactPrefab(ref_projectileWeapon);
			this.SetDestructionPrefab((ref_projectileWeapon.ammoMass_kg < 10f) ? "spaceCombat/TinyExplosion" : "spaceCombat/SmallExplosion");
			if (ref_projectileWeapon.isMissileWeapon)
			{
				projectileState.deltaV = ref_projectileWeapon.ref_missileWeapon.deltaV_kps;
			}
			this.projectileState = projectileState;
		}

		// Token: 0x060061A4 RID: 24996 RVA: 0x002D433C File Offset: 0x002D253C
		private void SetImpactPrefab(TIProjectileWeaponTemplate weaponTemplate)
		{
			string impactVisualFXResource = weaponTemplate.impactVisualFXResource;
			if (this.currentImpactPrefabResource != impactVisualFXResource)
			{
				GameObject gameObject = GameControl.assetLoader.LoadAsset<GameObject>(impactVisualFXResource);
				if (gameObject != null)
				{
					this.ReturnImpactVFXObject();
					this.currentImpactPrefabResource = impactVisualFXResource;
					this.impactObject = TIVFXManager.GetVFX(impactVisualFXResource, base.transform);
					this.impactParticleSystem = this.impactObject.GetComponent<ParticleSystem>();
					this.impactObject.transform.localPosition = Vector3.zero;
					this.impactObject.transform.localScale = GameControl.spaceCombat.projectileScalingFactor * 20f * gameObject.transform.localScale;
					if (weaponTemplate.isMissileWeapon)
					{
						WarheadClass warheadClass = weaponTemplate.ref_missileWeapon.warheadClass;
						switch (warheadClass)
						{
						case WarheadClass.Nuclear:
						case WarheadClass.Antimatter:
						{
							float num = weaponTemplate.ref_missileWeapon.RangeAtOneDamage_km(warheadClass);
							float num2 = SpaceCombatManager.km_to_scale(num);
							num2 /= this.projectileTransform.localScale.x;
							num2 *= 0.8f;
							this.impactObject.transform.localScale = new Vector3(num2, num2, num2);
							break;
						}
						case WarheadClass.ShapedNuclear:
						{
							float num = weaponTemplate.ref_missileWeapon.RangeAtOneDamage_km(warheadClass);
							num /= this.projectileTransform.localScale.x;
							num *= 2f;
							this.impactObject.GetComponent<CasabaSizeByShape>().SetEffectRange(num, weaponTemplate.ref_missileWeapon.shapedChargeAngle);
							break;
						}
						}
					}
				}
			}
			this.impactObject.SetActive(false);
			string impactSoundFXResource = weaponTemplate.impactSoundFXResource;
			if (this.currentImpactSoundResource != impactSoundFXResource)
			{
				if (this.eventInstance.isValid())
				{
					this.eventInstance.Stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
					this.eventInstance.Release();
				}
				this.eventInstance = AudioManager.CreateFMODInstance(impactSoundFXResource);
				if (TIGlobalValuesState.isSpaceCombatEnabled)
				{
					this.eventInstance.SetDistance(AudioManager.GetCombatAudioMaxDistance(this.eventInstance), 1f);
					this.eventInstance.set3DAttributes(base.gameObject.transform.To3DAttributes());
				}
			}
		}

		// Token: 0x060061A5 RID: 24997 RVA: 0x002D4550 File Offset: 0x002D2750
		private void SetDestructionPrefab(string resource)
		{
			if (this.currentDestructionPrefabResource != resource)
			{
				GameObject gameObject = GameControl.assetLoader.LoadAsset<GameObject>(resource);
				if (gameObject != null)
				{
					this.ReturnDestructionVFXObject();
					this.currentDestructionPrefabResource = resource;
					this.destructionObject = TIVFXManager.GetVFX(resource, base.transform);
					this.destructionParticleSystem = this.destructionObject.GetComponent<ParticleSystem>();
					this.destructionObject.transform.localPosition = Vector3.zero;
					this.destructionObject.transform.localScale = gameObject.transform.localScale;
					this.destructionParticleSystem.transform.localScale = 2f * GameControl.spaceCombat.projectileScalingFactor * Vector3.one;
					this.destructionObject.SetActive(false);
				}
			}
		}

		// Token: 0x060061A6 RID: 24998 RVA: 0x002D461C File Offset: 0x002D281C
		private void ReturnImpactVFXObject()
		{
			if (!string.IsNullOrEmpty(this.currentImpactPrefabResource) && this.impactObject != null)
			{
				TIVFXManager.ReturnVFX(this.currentImpactPrefabResource, this.impactObject);
			}
		}

		// Token: 0x060061A7 RID: 24999 RVA: 0x002D464A File Offset: 0x002D284A
		private void ReturnDestructionVFXObject()
		{
			if (!string.IsNullOrEmpty(this.currentDestructionPrefabResource) && this.destructionObject != null)
			{
				TIVFXManager.ReturnVFX(this.currentDestructionPrefabResource, this.destructionObject);
			}
		}

		// Token: 0x060061A8 RID: 25000 RVA: 0x002D4678 File Offset: 0x002D2878
		private void OnDisable()
		{
		}

		// Token: 0x060061A9 RID: 25001 RVA: 0x002D467A File Offset: 0x002D287A
		private void OnDestroy()
		{
			if (this.eventInstance.isValid())
			{
				this.eventInstance.Stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
				this.eventInstance.Release();
			}
			this.ReturnImpactVFXObject();
			this.ReturnDestructionVFXObject();
		}

		// Token: 0x060061AA RID: 25002 RVA: 0x002D46B0 File Offset: 0x002D28B0
		private void Destroy()
		{
			if (this.eventInstance.isValid())
			{
				this.eventInstance.Stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
				this.eventInstance.Release();
			}
			base.gameObject.SetActive(false);
			this.destructionObject.SetActive(false);
			this.projectileState.OnDestroyed();
		}

		// Token: 0x060061AB RID: 25003 RVA: 0x002D4708 File Offset: 0x002D2908
		public virtual float ApplyDamage(DamageSource source)
		{
			WeaponClass weaponClass = this.projectileState.originWeapon.weaponClass;
			if (weaponClass != WeaponClass.NavalGun)
			{
				if (weaponClass != WeaponClass.Magnetic)
				{
					this.Destruct(false);
				}
				else
				{
					TIShipWeaponTemplate weapon = source.damage.weapon;
					if (weapon != null && weapon.isParticleWeapon)
					{
						this.projectileState.massDamage_kg += Mathf.Max(0f, source.damage.amount * source.damage.weapon.ref_particleWeapon.heatFraction * 10f);
						base.GetComponent<MagBulletParticleController>().UpdateMass(this.projectileState.effectiveMass_kg, this.warheadMass_kg);
						if (this.projectileState.effectiveMass_kg <= 0f)
						{
							this.Destruct(false);
						}
						else if (TIUtilities.RandomFloatValue() < source.damage.amount / 100f)
						{
							this.Destruct(false);
						}
					}
					else
					{
						this.projectileState.massDamage_kg += Mathf.Max(new float[]
						{
							0f,
							source.damage.amount * 10f,
							(float)(source.damage.shreddingAmount * 10)
						});
						base.GetComponent<MagBulletParticleController>().UpdateMass(this.projectileState.effectiveMass_kg, this.warheadMass_kg);
						if (this.projectileState.effectiveMass_kg <= 0f)
						{
							this.Destruct(false);
						}
					}
				}
			}
			else
			{
				TIShipWeaponTemplate weapon2 = source.damage.weapon;
				if (weapon2 != null && weapon2.isParticleWeapon)
				{
					if (source.damage.amount * source.damage.weapon.ref_particleWeapon.heatFraction >= 1f)
					{
						this.Destruct(false);
					}
				}
				else
				{
					this.Destruct(false);
				}
			}
			return source.damage.amount;
		}

		// Token: 0x060061AC RID: 25004 RVA: 0x002D48F8 File Offset: 0x002D2AF8
		public virtual void Destruct(bool isAlreadyRemovedFromLiveProjectiles = false)
		{
			this._container.RemoveProjectile(this.projectileTransform);
			if (!isAlreadyRemovedFromLiveProjectiles)
			{
				this.projectileState.RemoveFromLiveProjectiles();
			}
			this.beenDestroyed = true;
			this.destructionObject.SetActive(true);
			if (this.projectileParticleSystem != null)
			{
				this.projectileParticleSystem.Stop();
			}
			this.timeUntilDestroy = Mathf.Max(this.destructionParticleSystem.main.duration, this.impactParticleSystem.main.duration);
		}

		// Token: 0x060061AD RID: 25005 RVA: 0x002D4984 File Offset: 0x002D2B84
		public void Impact(Vector3 position, Vector3 eulerAngles)
		{
			if (this.impactObject != null)
			{
				if (this.eventInstance.isValid())
				{
					RuntimeManager.AttachInstanceToGameObject(this.eventInstance, this.impactObject.GetComponent<Transform>(), this.impactObject.GetComponent<Rigidbody>());
					this.eventInstance.Play();
					this.eventInstance.Release();
				}
				this.impactObject.transform.position = position;
				this.impactObject.transform.forward = eulerAngles;
				this.impactObject.SetActive(true);
			}
		}

		// Token: 0x060061AE RID: 25006 RVA: 0x002D4A14 File Offset: 0x002D2C14
		protected RaycastHit FilterRaycastsForHits(List<RaycastHit> raycastHitsList, out IDamageable hitDamageable)
		{
			float num = float.PositiveInfinity;
			RaycastHit raycastHit = default(RaycastHit);
			hitDamageable = null;
			foreach (RaycastHit raycastHit2 in raycastHitsList)
			{
				GameObject gameObject = raycastHit2.collider.gameObject;
				CombatantController componentInParent = gameObject.GetComponentInParent<CombatantController>();
				if (raycastHit2.distance <= num)
				{
					if (componentInParent != null)
					{
						if (!(componentInParent.faction == this.projectileState.shootingFaction) && (!(componentInParent.ref_shipController != null) || !componentInParent.ref_shipController.ModelController.mainHullDestroyed) && (!(componentInParent.ref_habModuleController != null) || !componentInParent.ref_habModuleController.destructionTriggered))
						{
							num = raycastHit2.distance;
							raycastHit = raycastHit2;
							hitDamageable = componentInParent;
						}
					}
					else
					{
						ProjectileController componentInParent2 = gameObject.GetComponentInParent<ProjectileController>();
						if (!(componentInParent2 != null) || (!(this.projectileState.shootingFaction == componentInParent2.projectileState.shootingFaction) && !componentInParent2.beenDestroyed))
						{
							num = raycastHit2.distance;
							raycastHit = raycastHit2;
							hitDamageable = componentInParent2;
						}
					}
				}
			}
			return raycastHit;
		}

		// Token: 0x060061B0 RID: 25008 RVA: 0x002D4B67 File Offset: 0x002D2D67
		Transform IDamageable.get_transform()
		{
			return base.transform;
		}

		// Token: 0x04004441 RID: 17473
		protected LayerMask _collisionMask;

		// Token: 0x04004442 RID: 17474
		protected GameTimeManager gameTime;

		// Token: 0x04004443 RID: 17475
		public Collider projectileCollider;

		// Token: 0x04004446 RID: 17478
		protected ParticleSystem projectileParticleSystem;

		// Token: 0x04004447 RID: 17479
		protected Transform projectileParticleTransform;

		// Token: 0x04004448 RID: 17480
		protected Vector3 projectileParticleDefaultScale;

		// Token: 0x04004449 RID: 17481
		protected string currentImpactPrefabResource;

		// Token: 0x0400444A RID: 17482
		protected string currentDestructionPrefabResource;

		// Token: 0x0400444B RID: 17483
		protected string currentImpactSoundResource;

		// Token: 0x0400444C RID: 17484
		protected GameObject impactObject;

		// Token: 0x0400444D RID: 17485
		protected ParticleSystem impactParticleSystem;

		// Token: 0x0400444E RID: 17486
		protected EventInstance eventInstance;

		// Token: 0x0400444F RID: 17487
		protected GameObject destructionObject;

		// Token: 0x04004450 RID: 17488
		protected ParticleSystem destructionParticleSystem;

		// Token: 0x04004451 RID: 17489
		protected float timeUntilDestroy;

		// Token: 0x04004452 RID: 17490
		protected float DestroyTime;

		// Token: 0x04004453 RID: 17491
		protected ProjectileJobContainer _container;

		// Token: 0x04004454 RID: 17492
		protected RaycastHit[] raycastHitsArray;

		// Token: 0x04004458 RID: 17496
		protected Vector3 originPosition;

		// Token: 0x0400445A RID: 17498
		public Vector3 v3_accelerationVector = Vector3.zero;

		// Token: 0x0400445B RID: 17499
		protected const float CLEAR_LAUNCHER_DELAY_s = 5f;

		// Token: 0x0400445C RID: 17500
		public bool isPaused;
	}
}
