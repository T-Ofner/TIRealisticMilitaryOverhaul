using System;
using FMOD.Studio;
using FMODUnity;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000705 RID: 1797
	public class ShipWeaponVisController : MonoBehaviour
	{
		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06002AAD RID: 10925 RVA: 0x000E746B File Offset: 0x000E566B
		[HideInInspector]
		public bool hasTarget
		{
			get
			{
				return (this.target != null && !this.target.isDestroyed) || this.stratLayerTarget != null;
			}
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x000E7490 File Offset: 0x000E5690
		private void SetPrefabs()
		{
			if (this.createdPrefabs || this.weaponTemplate == null)
			{
				return;
			}
			TIBeamWeaponTemplate tibeamWeaponTemplate = this.weaponTemplate as TIBeamWeaponTemplate;
			TIGunTypeWeaponTemplate tigunTypeWeaponTemplate = this.weaponTemplate as TIGunTypeWeaponTemplate;
			TIMissileTemplate ref_missileWeapon = this.weaponTemplate.ref_missileWeapon;
			if (!string.IsNullOrEmpty(this.weaponTemplate.effectResource))
			{
				this.shotEffectPath = this.weaponTemplate.effectResource;
			}
			else if (tibeamWeaponTemplate != null)
			{
				this.shotEffectPath = TemplateManager.global.pathFallbackLaserVFX;
			}
			else if (tigunTypeWeaponTemplate != null)
			{
				this.shotEffectPath = TemplateManager.global.pathFallbackMuzzleFlashVFX;
			}
			if (!string.IsNullOrEmpty(this.shotEffectPath))
			{
				this.shotEffectInstance = TIVFXManager.GetVFX(this.shotEffectPath, this.firePoint.transform);
				this.shotEffectInstance.transform.localEulerAngles = Vector3.zero;
				this.shotEffectInstance.transform.localPosition = Vector3.zero;
				this.shotEffectInstance.transform.localScale = Vector3.one;
				this.shotEffectInstance.SetActive(false);
				this.beamController = this.shotEffectInstance.GetComponent<BeamWeaponController>();
			}
			if (tigunTypeWeaponTemplate != null)
			{
				if (!string.IsNullOrEmpty(tigunTypeWeaponTemplate.shotModelResource))
				{
					this.projectileResource = tigunTypeWeaponTemplate.shotModelResource;
				}
				else
				{
					this.projectileResource = TemplateManager.global.pathFallbackProjectileVFX;
				}
				this.projectilePrefab = GameControl.assetLoader.LoadAsset<GameObject>(this.projectileResource);
			}
			if (ref_missileWeapon != null)
			{
				if (!string.IsNullOrEmpty(ref_missileWeapon.shotModelResource))
				{
					this.projectileResource = ref_missileWeapon.shotModelResource;
				}
				else
				{
					this.projectileResource = TemplateManager.global.pathFallbackProjectileVFX;
				}
				this.projectilePrefab = GameControl.assetLoader.LoadAsset<GameObject>(this.projectileResource);
			}
			this.muzzleFlashes = base.gameObject.GetComponentsInChildren<ShipWeaponMuzzleFlashController>(true);
			for (int i = 0; i < this.muzzleFlashes.Length; i++)
			{
				this.muzzleFlashes[i].transform.parent.gameObject.SetActive(true);
				this.muzzleFlashes[i].transform.parent.gameObject.transform.localScale = new Vector3(50f, 50f, 50f);
			}
			this.createdPrefabs = true;
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x000E76AC File Offset: 0x000E58AC
		private void InitializeCommon(bool createPrefabs = true)
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			if (!string.IsNullOrEmpty(this.weaponTemplate.fireSoundFXResource))
			{
				this.eventPath = this.weaponTemplate.fireSoundFXResource;
			}
			this.turretTrainingRate_degsec = 270f / (float)this.weaponTemplate.internalSize;
			if (createPrefabs)
			{
				this.SetPrefabs();
			}
			this.RotateToFoward();
			this._initialBaseObjectRotation = new GameObject("Base Orientation").transform;
			this._initialBaseObjectRotation.SetParent(this.baseObjectTransform.parent, false);
			this._initialBaseObjectRotation.position = this.baseObjectTransform.position;
			this._initialBaseObjectRotation.localRotation = this.baseObjectTransform.localRotation;
			this.baseObject.transform.SetParent(this._initialBaseObjectRotation);
			this.baseObject.transform.localRotation = Quaternion.identity;
			this._originalBaseMaterial = this.baseObject.GetComponent<MeshRenderer>().material;
			this._originalWeaponMaterial = this.weaponObject.GetComponent<MeshRenderer>().material;
			this._destroyedMaterial = GameControl.assetLoader.LoadAsset<Material>("spacecombat/MAT_TEX_Weapon_Destroyed");
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x000E77D8 File Offset: 0x000E59D8
		public void Initialize(CombatHabModuleController controller, GameObject baseObject, TIShipWeaponTemplate weaponTemplate, int slot)
		{
			this.myTransform = base.transform;
			this.baseObject = baseObject;
			this.baseObjectTransform = baseObject.transform;
			this.weaponObject = this.baseObjectTransform.GetChild(0).gameObject;
			this.weaponObjectTransform = this.weaponObject.transform;
			this.firePoint = this.weaponObjectTransform.GetChild(0).gameObject;
			this.firePointTransform = this.firePoint.transform;
			this.weaponTemplate = weaponTemplate;
			this.combatHabModuleController = controller;
			this.weaponModuleData = new ModuleDataEntry(weaponTemplate, slot);
			this.weaponCarrierState = controller.habModule;
			this.InitializeCommon(true);
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x000E7884 File Offset: 0x000E5A84
		public void Initialize(ShipVisController controller, ModuleDataEntry moduleData, bool forVisualizationOnly)
		{
			this.myTransform = base.transform;
			this.baseObjectTransform = this.baseObject.transform;
			this.weaponObjectTransform = this.weaponObject.transform;
			this.firePointTransform = this.firePoint.transform;
			this.shipVisController = controller;
			this.weaponModuleData = moduleData;
			this.weaponTemplate = this.weaponModuleData.moduleTemplate.ref_weapon;
			this.weaponCarrierState = controller.shipState;
			this.UIVisualizationOnly = forVisualizationOnly;
			this.InitializeCommon(false);
			if (this.weaponTemplate.bombardmentValue > 0f && !forVisualizationOnly)
			{
				GameControl.eventManager.AddListener<EndBombardment>(new EventManager.EventDelegate<EndBombardment>(this.EndFireMissionOrder), null, controller.shipState.fleet, false, false);
			}
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x000E7948 File Offset: 0x000E5B48
		public void OnDestroy()
		{
			TIShipWeaponTemplate tishipWeaponTemplate = this.weaponTemplate;
			if (tishipWeaponTemplate != null && tishipWeaponTemplate.bombardmentValue > 0f)
			{
				GameControl.eventManager.RemoveListener<EndBombardment>(new EventManager.EventDelegate<EndBombardment>(this.EndFireMissionOrder), null);
			}
			this.CeaseBeamFire();
			this.CeaseGunFire();
			this.eventInstance.Stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
			this.eventInstance.Release();
			GameControl.eventManager.RemoveListener<ShipDestroyedWeaponExplosion>(new EventManager.EventDelegate<ShipDestroyedWeaponExplosion>(this.OnWeaponDestroyedExplosion), null);
			if (this.shotEffectInstance != null)
			{
				TIVFXManager.ReturnVFX(this.shotEffectPath, this.shotEffectInstance);
			}
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x000E79E4 File Offset: 0x000E5BE4
		public void OnEnable()
		{
			TIShipWeaponTemplate tishipWeaponTemplate = this.weaponTemplate;
			if (tishipWeaponTemplate != null && tishipWeaponTemplate.bombardmentValue > 0f && !this.UIVisualizationOnly && this.shipVisController != null)
			{
				GameControl.eventManager.AddListener<FireMissionOrder>(new EventManager.EventDelegate<FireMissionOrder>(this.OnFireMissionOrder), null, this.shipVisController.shipState, false, false);
			}
			if (this.shipVisController != null && !this.shipVisController.UIVisualizationOnly)
			{
				GameControl.eventManager.AddListener<ShipDestroyedWeaponExplosion>(new EventManager.EventDelegate<ShipDestroyedWeaponExplosion>(this.OnWeaponDestroyedExplosion), null, this.shipVisController.shipState, false, false);
			}
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x000E7A88 File Offset: 0x000E5C88
		public void OnDisable()
		{
			TIShipWeaponTemplate tishipWeaponTemplate = this.weaponTemplate;
			if (tishipWeaponTemplate != null && tishipWeaponTemplate.bombardmentValue > 0f && !this.UIVisualizationOnly)
			{
				GameControl.eventManager.RemoveListener<FireMissionOrder>(new EventManager.EventDelegate<FireMissionOrder>(this.OnFireMissionOrder), null);
			}
			GameControl.eventManager.RemoveListener<ShipDestroyedWeaponExplosion>(new EventManager.EventDelegate<ShipDestroyedWeaponExplosion>(this.OnWeaponDestroyedExplosion), null);
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x000E7AE6 File Offset: 0x000E5CE6
		public void CreatePrefabs()
		{
			this.SetPrefabs();
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x000E7AEE File Offset: 0x000E5CEE
		public void SetTarget(IDamageable target, Vector3 targetPosition)
		{
			this.target = target;
			this.targetPosition = targetPosition;
			this.stratLayerTarget = null;
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x000E7B08 File Offset: 0x000E5D08
		private Vector3 GetTargetPosition(TIDateTime time = null)
		{
			if (this.target != null)
			{
				return this.targetPosition;
			}
			if (!TIGameState.Valid(this.stratLayerTarget))
			{
				return Vector3.forward;
			}
			if (this.stratLayerTarget.ref_habSite != null)
			{
				return this.targetParentSpaceBody.rotation * Quaternion.AngleAxis(this.targetLongitude, -Vector3.up) * Quaternion.AngleAxis(this.targetLatitude, -Vector3.right) * Vector3.forward * this.stratLayerTarget.ref_habSite.radius_gameUnits + ((time == null) ? this.targetParentSpaceBody.position : CameraManager.Singleton.ScaledPosition_DoNotTouchCache(this.stratLayerTarget.ref_spaceBody.GetGlobalPositionAtTime(time)));
			}
			return this.targetParentSpaceBody.rotation * Quaternion.AngleAxis(this.targetLongitude, -Vector3.up) * Quaternion.AngleAxis(this.targetLatitude, -Vector3.right) * Vector3.forward * this.stratLayerTarget.ref_spaceBody.controller.radius_gameUnits + ((time == null) ? this.targetParentSpaceBody.position : CameraManager.Singleton.ScaledPosition_DoNotTouchCache(this.stratLayerTarget.ref_spaceBody.GetGlobalPositionAtTime(time)));
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x000E7C88 File Offset: 0x000E5E88
		public void SetStratLayerTarget(TIGameState target, Vector3 targetPosition, float targetLongitude, float targetLatitude, Transform parentSpaceBody)
		{
			this.target = null;
			this.stratLayerTarget = target;
			this.targetLongitude = targetLongitude;
			this.targetLatitude = targetLatitude;
			this.targetParentSpaceBody = parentSpaceBody;
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x000E7CAF File Offset: 0x000E5EAF
		public void ClearStratLayerTarget()
		{
			this.stratLayerTarget = null;
			this.RotateToFoward();
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x000E7CBE File Offset: 0x000E5EBE
		public void ClearTarget()
		{
			this.target = null;
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x000E7CC8 File Offset: 0x000E5EC8
		public bool OnTarget()
		{
			if (this.hasTarget && !this.weaponTemplate.staticLauncher)
			{
				Vector3 vector = this.GetTargetPosition(null);
				return Vector3.Angle(this.weaponObjectTransform.forward, (vector - this.weaponObjectTransform.position).normalized) < 1f;
			}
			return true;
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x000E7D24 File Offset: 0x000E5F24
		public bool BombardmentTargetInLineOfSight(TIDateTime time)
		{
			return TISpaceShipState.BombardmentTargetInLineOfSight(this.weaponCarrierState.ref_shipCarrier(), this.weaponCarrierState.ref_shipCarrier().fleet.bombardmentTarget, time);
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x000E7D4C File Offset: 0x000E5F4C
		private void RotateToFoward()
		{
			this.RotateToTarget(true);
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x000E7D58 File Offset: 0x000E5F58
		public void RotateToTarget(bool forceToForward = false)
		{
			TIShipWeaponTemplate tishipWeaponTemplate = this.weaponTemplate;
			if (tishipWeaponTemplate != null && !tishipWeaponTemplate.staticLauncher)
			{
				CombatWeaponCarrierState combatWeaponCarrierState = this.weaponCarrierState;
				if (combatWeaponCarrierState != null && combatWeaponCarrierState.WeaponIsOperable(this.weaponModuleData))
				{
					if (this.updateTime == null)
					{
						this.updateTime = new TIDateTime(this.gameTime.currentTime);
					}
					float num = (float)this.gameTime.currentTime.DifferenceInSeconds(this.updateTime);
					this.updateTime.CopyDateTime(this.gameTime.currentTime);
					if (!forceToForward)
					{
						Vector3 vector = this.GetTargetPosition(null);
						if (Vector3.Angle(this.baseObjectTransform.up, (vector - base.transform.position).normalized) <= this.weaponTemplate.pivotRange_deg)
						{
							Vector3 vector2 = this._initialBaseObjectRotation.rotation * Vector3.up;
							float num2 = Vector3.Dot(vector2, vector - this.baseObjectTransform.position);
							Vector3 normalized = (vector - vector2 * num2 - this.baseObjectTransform.position).normalized;
							float num3 = Vector3.Angle(normalized, this._initialBaseObjectRotation.rotation * Vector3.forward);
							if (Vector3.Dot(normalized, this._initialBaseObjectRotation.rotation * Vector3.right) < 0f)
							{
								num3 *= -1f;
							}
							if (!Mathf.Approximately(num3, 0f))
							{
								Quaternion quaternion = Quaternion.AngleAxis(num3, Vector3.up);
								if (Mathf.Abs(num3) > Mathf.Abs(this.turretTrainingRate_degsec) * num)
								{
									num3 = this.turretTrainingRate_degsec * num;
								}
								this.baseObjectTransform.localRotation = Quaternion.RotateTowards(this.baseObjectTransform.localRotation, quaternion, Mathf.Abs(num3));
							}
							Vector3 right = this.weaponObjectTransform.right;
							float num4 = Vector3.Dot(right, vector - this.baseObjectTransform.position);
							Vector3 normalized2 = (vector - right * num4 - this.weaponObjectTransform.position).normalized;
							float num5 = Vector3.SignedAngle(this.weaponObjectTransform.forward, normalized2, this.weaponObjectTransform.right);
							if (!Mathf.Approximately(num5, 0f))
							{
								Quaternion quaternion2 = this.weaponObjectTransform.localRotation * Quaternion.Euler(num5, 0f, 0f);
								if (Mathf.Abs(num5) > Mathf.Abs(this.turretTrainingRate_degsec) * num)
								{
									num5 = this.turretTrainingRate_degsec * num;
								}
								this.weaponObjectTransform.localRotation = Quaternion.RotateTowards(this.weaponObjectTransform.localRotation, quaternion2, Mathf.Abs(num5));
							}
						}
					}
				}
			}
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x000E8018 File Offset: 0x000E6218
		private bool Bombarding()
		{
			if (!TIGlobalValuesState.isSpaceCombatEnabled && this.shipVisController != null)
			{
				TISpaceShipState shipState = this.shipVisController.shipState;
				TIGameState tigameState;
				if (shipState == null)
				{
					tigameState = null;
				}
				else
				{
					TISpaceFleetState fleet = shipState.fleet;
					tigameState = ((fleet != null) ? fleet.bombardmentTarget : null);
				}
				return tigameState != null;
			}
			return false;
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x000E8068 File Offset: 0x000E6268
		public void Fire(bool truncated, TIDateTime time = null)
		{
			if (!this.createdPrefabs)
			{
				this.SetPrefabs();
			}
			if (!TIGlobalValuesState.isSpaceCombatEnabled && this.shipVisController != null)
			{
				if (this.shipVisController.fleetVisController == null)
				{
					return;
				}
				if (!this.shipVisController.gameObject.activeInHierarchy && this.beamController != null)
				{
					this.beamController.transform.SetParent(this.shipVisController.fleetVisController.container.transform, false);
				}
			}
			if (!TIGlobalValuesState.isSpaceCombatEnabled || this.OnTarget())
			{
				switch (this.weaponTemplate.weaponClass)
				{
				case WeaponClass.NavalGun:
				case WeaponClass.Magnetic:
				case WeaponClass.Plasma:
					this.shotEffectInstance.transform.localPosition = Vector3.zero;
					this.shotEffectInstance.SetActive(true);
					this.shotEffectInstance.transform.localRotation = this.firePoint.transform.localRotation;
					foreach (ShipWeaponMuzzleFlashController shipWeaponMuzzleFlashController in this.muzzleFlashes)
					{
						shipWeaponMuzzleFlashController.gameObject.SetActive(true);
						shipWeaponMuzzleFlashController.Flash();
					}
					break;
				case WeaponClass.Laser:
				case WeaponClass.Particle:
					if (this.beamController != null)
					{
						this.shotEffectInstance.SetActive(true);
						this.beamController.enabled = true;
						if (this.combatHabModuleController != null)
						{
							this.shotEffectInstance.transform.localScale = this.habBeamScaling;
						}
						else
						{
							this.shotEffectInstance.transform.localScale = Vector3.one;
						}
						LineRenderer component = this.shotEffectInstance.GetComponent<LineRenderer>();
						if (!this.Bombarding())
						{
							this.beamController.Initialize(this.target);
							this.ceaseBeamFireTime = new TIDateTime(this.gameTime.currentTime, 2.0);
						}
						else
						{
							this.beamController.Initialize(this.weaponCarrierState.GetTargetableState(), this.stratLayerTarget, time, LayerMask.NameToLayer("Solar System"));
							component.endWidth = 0f;
							base.Invoke("CeaseBeamFire", (this.gameTime.currentSpeedIndex <= 1) ? 2f : 1f);
						}
					}
					break;
				}
				this.eventPath = this.weaponTemplate.fireSoundFXResource;
				if (this.eventPath != null)
				{
					if (!this.eventInstance.isValid())
					{
						this.eventInstance = AudioManager.CreateFMODInstance(this.eventPath);
					}
					if (TIGlobalValuesState.isSpaceCombatEnabled)
					{
						this.eventInstance.SetDistance(AudioManager.GetCombatAudioMaxDistance(this.eventInstance), 1f);
					}
					if (TIGlobalValuesState.isSpaceCombatEnabled || (!TIGlobalValuesState.isSpaceCombatEnabled && this.shipVisController.gameObject.activeInHierarchy))
					{
						this.eventInstance.set3DAttributes(base.gameObject.transform.To3DAttributes());
						this.eventInstance.Play(base.gameObject);
					}
				}
			}
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000E8354 File Offset: 0x000E6554
		public void CeaseBeamFire()
		{
			if (this.beamController != null)
			{
				if (this.firePoint != null)
				{
					this.beamController.transform.SetParent(this.firePoint.transform, false);
				}
				this.beamController.DisableLaser();
			}
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x000E83A4 File Offset: 0x000E65A4
		public void CeaseGunFire()
		{
			if (this.shotEffectInstance != null)
			{
				this.shotEffectInstance.SetActive(false);
			}
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x000E83C0 File Offset: 0x000E65C0
		private void OnFireMissionOrder(FireMissionOrder e)
		{
			if (e.doNotVisualize)
			{
				return;
			}
			if (e.target.ref_naturalSpaceObject == null || e.target.ref_naturalSpaceObject.controller == null || e.target.ref_naturalSpaceObject.controller.modelLink == null || !e.target.ref_naturalSpaceObject.controller.modelLink.activeInHierarchy)
			{
				return;
			}
			if (e.ship == this.shipVisController.shipState && e.moduleData.slotIndex == this.weaponModuleData.slotIndex)
			{
				this.SetStratLayerTarget(e.target, e.targetDisplayPosition, e.targetLongitude, e.targetLatitude, e.parentSpaceBody);
				this.Fire(false, e.time);
			}
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x000E849C File Offset: 0x000E669C
		private void EndFireMissionOrder(EndBombardment e)
		{
			this.ClearStratLayerTarget();
			this.CeaseBeamFire();
			this.CeaseGunFire();
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x000E84B0 File Offset: 0x000E66B0
		private void OnWeaponDestroyedExplosion(ShipDestroyedWeaponExplosion e)
		{
			if ((TIGlobalValuesState.isSpaceCombatEnabled || (!this.UIVisualizationOnly && this.shipVisController != null && this.shipVisController.gameObject.activeInHierarchy)) && TIGameState.Valid(e.ship))
			{
				ModuleDataEntry partExploding = e.partExploding;
				int? num = ((partExploding != null) ? new int?(partExploding.slotIndex) : null);
				ModuleDataEntry moduleDataEntry = this.weaponModuleData;
				int? num2 = ((moduleDataEntry != null) ? new int?(moduleDataEntry.slotIndex) : null);
				if ((num.GetValueOrDefault() == num2.GetValueOrDefault()) & (num != null == (num2 != null)))
				{
					ModuleDataEntry partExploding2 = e.partExploding;
					string text = ((partExploding2 != null) ? partExploding2.moduleTemplateName : null);
					ModuleDataEntry moduleDataEntry2 = this.weaponModuleData;
					if (text == ((moduleDataEntry2 != null) ? moduleDataEntry2.moduleTemplateName : null))
					{
						GameObject gameObject = GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.pathWeaponExplosion);
						this.weaponExplosionInstance = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, this.weaponObjectTransform.position, new Quaternion(0f, 0f, 0f, 1f), base.transform);
						this._originalWeaponMaterial = this.weaponObject.GetComponent<MeshRenderer>().material;
						this._originalBaseMaterial = this.weaponObject.GetComponent<MeshRenderer>().material;
						this.weaponObject.GetComponent<MeshRenderer>().material = this._destroyedMaterial;
						this.baseObject.GetComponent<MeshRenderer>().material = this._destroyedMaterial;
					}
				}
			}
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x000E863C File Offset: 0x000E683C
		public void OnWeaponRepaired()
		{
			this.weaponObject.GetComponent<MeshRenderer>().material = this._originalWeaponMaterial;
			this.baseObject.GetComponent<MeshRenderer>().material = this._originalBaseMaterial;
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x000E866A File Offset: 0x000E686A
		public void OnGameTimePlay()
		{
			if (this.weaponExplosionInstance != null)
			{
				this.weaponExplosionInstance.GetComponent<ParticleSystem>().Play();
			}
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x000E868A File Offset: 0x000E688A
		public void OnGameTimePause()
		{
			if (this.weaponExplosionInstance != null)
			{
				this.weaponExplosionInstance.GetComponent<ParticleSystem>().Pause();
			}
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x000E86AC File Offset: 0x000E68AC
		public void Update()
		{
			if (!this.UIVisualizationOnly && (TIGlobalValuesState.isSpaceCombatEnabled || this.Bombarding()))
			{
				if (this.gameTime == null)
				{
					this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
				}
				if (this.gameTime.currentSpeed == 0f)
				{
					return;
				}
				if (this.hasTarget)
				{
					this.RotateToTarget(false);
				}
				if (this.gameTime.currentTime > this.ceaseBeamFireTime && this.beamController.enabled)
				{
					this.CeaseBeamFire();
				}
			}
		}

		// Token: 0x04002060 RID: 8288
		protected GameTimeManager gameTime;

		// Token: 0x04002061 RID: 8289
		public GameObject baseObject;

		// Token: 0x04002062 RID: 8290
		public Transform baseObjectTransform;

		// Token: 0x04002063 RID: 8291
		public GameObject weaponObject;

		// Token: 0x04002064 RID: 8292
		public Transform weaponObjectTransform;

		// Token: 0x04002065 RID: 8293
		public GameObject firePoint;

		// Token: 0x04002066 RID: 8294
		public Transform firePointTransform;

		// Token: 0x04002067 RID: 8295
		public Transform myTransform;

		// Token: 0x04002068 RID: 8296
		[HideInInspector]
		public ModuleDataEntry weaponModuleData;

		// Token: 0x04002069 RID: 8297
		[HideInInspector]
		public TIShipWeaponTemplate weaponTemplate;

		// Token: 0x0400206A RID: 8298
		[HideInInspector]
		public ShipVisController shipVisController;

		// Token: 0x0400206B RID: 8299
		[HideInInspector]
		public CombatHabModuleController combatHabModuleController;

		// Token: 0x0400206C RID: 8300
		[HideInInspector]
		private CombatWeaponCarrierState weaponCarrierState;

		// Token: 0x0400206D RID: 8301
		[HideInInspector]
		public IDamageable target;

		// Token: 0x0400206E RID: 8302
		[HideInInspector]
		public TIGameState stratLayerTarget;

		// Token: 0x0400206F RID: 8303
		private Vector3 targetPosition;

		// Token: 0x04002070 RID: 8304
		private float targetLongitude;

		// Token: 0x04002071 RID: 8305
		private float targetLatitude;

		// Token: 0x04002072 RID: 8306
		private Transform targetParentSpaceBody;

		// Token: 0x04002073 RID: 8307
		private EventInstance eventInstance;

		// Token: 0x04002074 RID: 8308
		protected string eventPath;

		// Token: 0x04002075 RID: 8309
		protected GameObject shotEffectInstance;

		// Token: 0x04002076 RID: 8310
		public GameObject weaponExplosionInstance;

		// Token: 0x04002077 RID: 8311
		private TIDateTime updateTime;

		// Token: 0x04002078 RID: 8312
		private bool UIVisualizationOnly;

		// Token: 0x04002079 RID: 8313
		[Header("Beam Weapons")]
		protected BeamWeaponController beamController;

		// Token: 0x0400207A RID: 8314
		protected RaycastHit shotData;

		// Token: 0x0400207B RID: 8315
		[Header("Projectile Weapons")]
		protected ShipWeaponMuzzleFlashController[] muzzleFlashes;

		// Token: 0x0400207C RID: 8316
		[HideInInspector]
		public string projectileResource;

		// Token: 0x0400207D RID: 8317
		[HideInInspector]
		public GameObject projectilePrefab;

		// Token: 0x0400207E RID: 8318
		private const float baselineTurretTrainingRate_degSec = 270f;

		// Token: 0x0400207F RID: 8319
		private float turretTrainingRate_degsec = 270f;

		// Token: 0x04002080 RID: 8320
		private Transform _initialBaseObjectRotation;

		// Token: 0x04002081 RID: 8321
		private Material _destroyedMaterial;

		// Token: 0x04002082 RID: 8322
		private Material _originalBaseMaterial;

		// Token: 0x04002083 RID: 8323
		private Material _originalWeaponMaterial;

		// Token: 0x04002084 RID: 8324
		private bool createdPrefabs;

		// Token: 0x04002085 RID: 8325
		private string shotEffectPath = "";

		// Token: 0x04002086 RID: 8326
		private const string CeaseBeamFireStr = "CeaseBeamFire";

		// Token: 0x04002087 RID: 8327
		private TIDateTime ceaseBeamFireTime;

		// Token: 0x04002088 RID: 8328
		private const float combatBeamOnTime = 2f;

		// Token: 0x04002089 RID: 8329
		private readonly Vector3 habBeamScaling = new Vector3(0.1f, 0.1f, 0.1f);

		// Token: 0x0400208A RID: 8330
		public GameObject TargetIndicator;

		// Token: 0x0400208B RID: 8331
		public GameObject UpIndicator;

		// Token: 0x0400208C RID: 8332
		public GameObject InitialBaseForwardIndicator;

		// Token: 0x0400208D RID: 8333
		public GameObject BaseForwardIndicator;

		// Token: 0x0400208E RID: 8334
		public GameObject WeaponForwardIndicator;

		// Token: 0x0400208F RID: 8335
		public bool ShowDebugVisualization;
	}
}
