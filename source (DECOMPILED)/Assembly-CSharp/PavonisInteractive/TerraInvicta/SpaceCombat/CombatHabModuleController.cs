using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009D7 RID: 2519
	public class CombatHabModuleController : CombatantController, IDamageable
	{
		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x06005EDA RID: 24282 RVA: 0x002C7030 File Offset: 0x002C5230
		// (set) Token: 0x06005EDB RID: 24283 RVA: 0x002C7038 File Offset: 0x002C5238
		public TIHabModuleState habModule { get; private set; }

		// Token: 0x06005EDC RID: 24284 RVA: 0x002C7041 File Offset: 0x002C5241
		public override IDamageableType GetCombatantType()
		{
			return IDamageableType.StationModule;
		}

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x06005EDD RID: 24285 RVA: 0x002C7044 File Offset: 0x002C5244
		// (set) Token: 0x06005EDE RID: 24286 RVA: 0x002C704C File Offset: 0x002C524C
		public float baseHitPoints { get; private set; }

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x06005EDF RID: 24287 RVA: 0x002C7055 File Offset: 0x002C5255
		// (set) Token: 0x06005EE0 RID: 24288 RVA: 0x002C705D File Offset: 0x002C525D
		public TIShipArmorTemplate armorTemplate { get; private set; }

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x06005EE1 RID: 24289 RVA: 0x002C7066 File Offset: 0x002C5266
		// (set) Token: 0x06005EE2 RID: 24290 RVA: 0x002C706E File Offset: 0x002C526E
		public List<SphereCollider> combatHitColliders { get; private set; }

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06005EE3 RID: 24291 RVA: 0x002C7077 File Offset: 0x002C5277
		// (set) Token: 0x06005EE4 RID: 24292 RVA: 0x002C707F File Offset: 0x002C527F
		public List<ModuleDataEntry> weaponDataEntries { get; private set; }

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06005EE5 RID: 24293 RVA: 0x002C7088 File Offset: 0x002C5288
		// (set) Token: 0x06005EE6 RID: 24294 RVA: 0x002C7090 File Offset: 0x002C5290
		public List<IWeapon> weapons { get; private set; }

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x06005EE7 RID: 24295 RVA: 0x002C7099 File Offset: 0x002C5299
		// (set) Token: 0x06005EE8 RID: 24296 RVA: 0x002C70A1 File Offset: 0x002C52A1
		public List<ShipWeaponVisController> dorsalWeaponControllers { get; private set; }

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x06005EE9 RID: 24297 RVA: 0x002C70AA File Offset: 0x002C52AA
		// (set) Token: 0x06005EEA RID: 24298 RVA: 0x002C70B2 File Offset: 0x002C52B2
		public List<ShipWeaponVisController> ventralWeaponControllers { get; private set; }

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x06005EEB RID: 24299 RVA: 0x002C70BB File Offset: 0x002C52BB
		public override CombatHabModuleController ref_habModuleController
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06005EEC RID: 24300 RVA: 0x002C70BE File Offset: 0x002C52BE
		public override SpaceCombatAssetUIController UIController()
		{
			return this.habModuleController.UIController;
		}

		// Token: 0x06005EED RID: 24301 RVA: 0x002C70CB File Offset: 0x002C52CB
		public override CombatTargetableState GetCombatantState()
		{
			return this.habModule;
		}

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x06005EEE RID: 24302 RVA: 0x002C70D3 File Offset: 0x002C52D3
		public override CombatTargetableState combatTargetableState
		{
			get
			{
				return this.habModule;
			}
		}

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x06005EEF RID: 24303 RVA: 0x002C70DB File Offset: 0x002C52DB
		TISpaceCombatProjectileState IDamageable.ref_projectile
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x06005EF0 RID: 24304 RVA: 0x002C70DE File Offset: 0x002C52DE
		public override Vector3 velocityVector_kps
		{
			get
			{
				return Vector3.zero;
			}
		}

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06005EF1 RID: 24305 RVA: 0x002C70E5 File Offset: 0x002C52E5
		public override IDamageableType damageableType
		{
			get
			{
				return IDamageableType.StationModule;
			}
		}

		// Token: 0x06005EF2 RID: 24306 RVA: 0x002C70E8 File Offset: 0x002C52E8
		public override Vector3 positionAtTime(DateTime currentTime)
		{
			return base.position;
		}

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x06005EF3 RID: 24307 RVA: 0x002C70F0 File Offset: 0x002C52F0
		public override Vector3 accelerationVector
		{
			get
			{
				return Vector3.zero;
			}
		}

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x06005EF4 RID: 24308 RVA: 0x002C70F7 File Offset: 0x002C52F7
		public override Vector3 accelerationVector_kps
		{
			get
			{
				return Vector3.zero;
			}
		}

		// Token: 0x06005EF5 RID: 24309 RVA: 0x002C70FE File Offset: 0x002C52FE
		public override float GetCrossSectionalArea_m2(float angle = -3.4028235E+38f)
		{
			return this.habModule.GetCrossSectionalArea_m2(angle);
		}

		// Token: 0x06005EF6 RID: 24310 RVA: 0x002C710C File Offset: 0x002C530C
		public void InitializeForCombat(TIHabModuleState habModule, HabModuleController habModuleController)
		{
			base.WeaponCarrierState = habModule;
			base.combatMgr = GameControl.spaceCombat;
			this.habModule = habModule;
			this.habModuleController = habModuleController;
			this.habModelController = habModuleController.habModelController;
			base.combatantTransform = base.transform;
			this.baseHitPoints = (this.hitPoints = (float)habModule.moduleTemplate.BaseStationModuleHitPoints(habModule.ref_faction, habModule.hab));
			this.armorTemplate = habModule.armorTemplate;
			this.armor = habModule.StationModuleArmorPoints;
			TIShipWeaponTemplate pointDefenseWeaponTemplate = habModule.PointDefenseWeaponTemplate;
			TIShipWeaponTemplate defenseWeaponTemplate = habModule.defenseWeaponTemplate;
			TIShipWeaponTemplate defenseWeaponTemplate_gun = habModule.defenseWeaponTemplate_gun;
			TIShipWeaponTemplate tishipWeaponTemplate = null;
			this.weaponDataEntries = new List<ModuleDataEntry>
			{
				new ModuleDataEntry(pointDefenseWeaponTemplate, 0),
				new ModuleDataEntry(defenseWeaponTemplate, 1),
				new ModuleDataEntry(defenseWeaponTemplate_gun, 2)
			};
			if (habModule.moduleTemplate.weaponMounts >= 4)
			{
				tishipWeaponTemplate = habModule.defenseWeaponTemplate_plasma;
				if (tishipWeaponTemplate != null)
				{
					this.weaponDataEntries.Add(new ModuleDataEntry(tishipWeaponTemplate, 3));
				}
			}
			if (base.combatMgr.combatState.autoresolve)
			{
				return;
			}
			base.gameObject.transform.SetLayer(LayerMask.NameToLayer("HurtBox"), false);
			SphereCollider sphereCollider = base.gameObject.AddComponent<SphereCollider>();
			sphereCollider.radius = (float)(habModule.moduleTemplate.tier * 480) * GameControl.spaceCombat.modelScalingFactor;
			this.combatHitColliders = new List<SphereCollider> { sphereCollider };
			this.genericColliders = new List<Collider>();
			foreach (Collider collider in base.gameObject.GetComponents<Collider>())
			{
				this.genericColliders.Add(collider);
			}
			this.alliedCombatants = new List<CombatantController>();
			this.enemyCombatants = new List<CombatantController>();
			this.dorsalWeaponControllers = new List<ShipWeaponVisController>();
			this.ventralWeaponControllers = new List<ShipWeaponVisController>();
			GameObject gameObject = GameControl.assetLoader.LoadAsset<GameObject>(habModule.moduleTemplate.stationModelResource);
			GameObject gameObject2 = GameControl.assetLoader.LoadAsset<GameObject>(pointDefenseWeaponTemplate.modelResource);
			GameObject gameObject3 = GameControl.assetLoader.LoadAsset<GameObject>(defenseWeaponTemplate.modelResource);
			GameObject gameObject4 = GameControl.assetLoader.LoadAsset<GameObject>(defenseWeaponTemplate_gun.modelResource);
			GameObject gameObject5 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject2, base.transform);
			GameObject gameObject6 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject3, base.transform);
			GameObject gameObject7 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject4, base.transform);
			GameObject gameObject8 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject2, base.transform);
			GameObject gameObject9 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject3, base.transform);
			GameObject gameObject10 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject4, base.transform);
			gameObject5.transform.localPosition = gameObject.transform.GetChild(0).localPosition;
			gameObject5.transform.localRotation = gameObject.transform.GetChild(0).localRotation;
			gameObject6.transform.localPosition = gameObject.transform.GetChild(1).localPosition;
			gameObject6.transform.localRotation = gameObject.transform.GetChild(1).localRotation;
			gameObject7.transform.localPosition = gameObject.transform.GetChild(2).localPosition;
			gameObject7.transform.localRotation = gameObject.transform.GetChild(2).localRotation;
			gameObject8.transform.localPosition = gameObject.transform.GetChild(3).localPosition;
			gameObject8.transform.localRotation = gameObject.transform.GetChild(3).localRotation;
			gameObject9.transform.localPosition = gameObject.transform.GetChild(4).localPosition;
			gameObject9.transform.localRotation = gameObject.transform.GetChild(4).localRotation;
			gameObject10.transform.localPosition = gameObject.transform.GetChild(5).localPosition;
			gameObject10.transform.localRotation = gameObject.transform.GetChild(5).localRotation;
			ShipWeaponVisController shipWeaponVisController = gameObject5.AddComponent<ShipWeaponVisController>();
			this.dorsalWeaponControllers.Add(shipWeaponVisController);
			shipWeaponVisController.Initialize(this, gameObject5, pointDefenseWeaponTemplate, 0);
			ShipWeaponVisController shipWeaponVisController2 = gameObject6.AddComponent<ShipWeaponVisController>();
			this.dorsalWeaponControllers.Add(shipWeaponVisController2);
			shipWeaponVisController2.Initialize(this, gameObject6, defenseWeaponTemplate, 1);
			ShipWeaponVisController shipWeaponVisController3 = gameObject7.AddComponent<ShipWeaponVisController>();
			this.dorsalWeaponControllers.Add(shipWeaponVisController3);
			shipWeaponVisController3.Initialize(this, gameObject7, defenseWeaponTemplate_gun, 2);
			ShipWeaponVisController shipWeaponVisController4 = gameObject8.AddComponent<ShipWeaponVisController>();
			this.ventralWeaponControllers.Add(shipWeaponVisController4);
			shipWeaponVisController4.Initialize(this, gameObject8, pointDefenseWeaponTemplate, 0);
			ShipWeaponVisController shipWeaponVisController5 = gameObject9.AddComponent<ShipWeaponVisController>();
			this.ventralWeaponControllers.Add(shipWeaponVisController5);
			shipWeaponVisController5.Initialize(this, gameObject9, defenseWeaponTemplate, 1);
			ShipWeaponVisController shipWeaponVisController6 = gameObject10.AddComponent<ShipWeaponVisController>();
			this.ventralWeaponControllers.Add(shipWeaponVisController6);
			shipWeaponVisController6.Initialize(this, gameObject10, defenseWeaponTemplate_gun, 2);
			if (tishipWeaponTemplate != null)
			{
				GameObject gameObject11 = GameControl.assetLoader.LoadAsset<GameObject>(tishipWeaponTemplate.modelResource);
				GameObject gameObject12 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject11, base.transform);
				GameObject gameObject13 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject11, base.transform);
				gameObject12.transform.localPosition = gameObject.transform.GetChild(6).localPosition;
				gameObject12.transform.localRotation = gameObject.transform.GetChild(6).localRotation;
				gameObject13.transform.localPosition = gameObject.transform.GetChild(7).localPosition;
				gameObject13.transform.localRotation = gameObject.transform.GetChild(7).localRotation;
				ShipWeaponVisController shipWeaponVisController7 = gameObject12.AddComponent<ShipWeaponVisController>();
				this.dorsalWeaponControllers.Add(shipWeaponVisController7);
				shipWeaponVisController7.Initialize(this, gameObject12, tishipWeaponTemplate, 3);
				ShipWeaponVisController shipWeaponVisController8 = gameObject13.AddComponent<ShipWeaponVisController>();
				this.ventralWeaponControllers.Add(shipWeaponVisController8);
				shipWeaponVisController8.Initialize(this, gameObject13, tishipWeaponTemplate, 3);
			}
			List<ShipWeaponVisController> dorsalWeaponControllers = this.dorsalWeaponControllers;
			if (dorsalWeaponControllers != null)
			{
				dorsalWeaponControllers.ForEach(delegate(ShipWeaponVisController x)
				{
					x.gameObject.SetActive(true);
				});
			}
			List<ShipWeaponVisController> ventralWeaponControllers = this.ventralWeaponControllers;
			if (ventralWeaponControllers != null)
			{
				ventralWeaponControllers.ForEach(delegate(ShipWeaponVisController x)
				{
					x.gameObject.SetActive(true);
				});
			}
			this.weapons = this.weaponDataEntries.Select<ModuleDataEntry, IWeapon>(delegate(ModuleDataEntry weaponEntry)
			{
				if (weaponEntry.moduleTemplate is TIBeamWeaponTemplate)
				{
					return new BeamWeapon(this, weaponEntry, weaponEntry.slotIndex);
				}
				if (weaponEntry.moduleTemplate is TIGunTypeWeaponTemplate)
				{
					return new ProjectileWeapon(this, weaponEntry, weaponEntry.slotIndex);
				}
				if (weaponEntry.moduleTemplate.ref_missileWeapon != null)
				{
					return new MissileWeapon(this, weaponEntry, weaponEntry.slotIndex);
				}
				return null;
			}).ToList<IWeapon>();
		}

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x06005EF7 RID: 24311 RVA: 0x002C7727 File Offset: 0x002C5927
		// (set) Token: 0x06005EF8 RID: 24312 RVA: 0x002C772E File Offset: 0x002C592E
		public override Vector3 velocityVector
		{
			get
			{
				return Vector3.zero;
			}
			protected set
			{
				new Vector3(0f, 0f, 0f);
			}
		}

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x06005EF9 RID: 24313 RVA: 0x002C7745 File Offset: 0x002C5945
		// (set) Token: 0x06005EFA RID: 24314 RVA: 0x002C774D File Offset: 0x002C594D
		public override List<Collider> hitColliders
		{
			get
			{
				return this.genericColliders;
			}
			protected set
			{
			}
		}

		// Token: 0x06005EFB RID: 24315 RVA: 0x002C7750 File Offset: 0x002C5950
		public void DestroyHabModule(TIFactionState destroyer)
		{
			base.destructionTriggered = true;
			GameObject gameObject;
			AssetCacheManager.destructionSequencePrefabs.TryGetValue(this.habModule.moduleTemplate.stationDestructionResource, out gameObject);
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, base.transform);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			base.StartCoroutine(this.DestroyModuleDelayed(destroyer, this.habModule));
		}

		// Token: 0x06005EFC RID: 24316 RVA: 0x002C77C0 File Offset: 0x002C59C0
		private IEnumerator DestroyModuleDelayed(TIFactionState destroyer, TIHabModuleState state)
		{
			yield return this.delay;
			this.habModule.hab.DestroyModule(destroyer, state, true, true, true, 0f, true, false);
			List<ShipWeaponVisController> dorsalWeaponControllers = this.dorsalWeaponControllers;
			if (dorsalWeaponControllers != null)
			{
				dorsalWeaponControllers.ForEach(delegate(ShipWeaponVisController x)
				{
					x.gameObject.SetActive(false);
				});
			}
			List<ShipWeaponVisController> ventralWeaponControllers = this.ventralWeaponControllers;
			if (ventralWeaponControllers != null)
			{
				ventralWeaponControllers.ForEach(delegate(ShipWeaponVisController x)
				{
					x.gameObject.SetActive(false);
				});
			}
			using (List<CombatShipController>.Enumerator enumerator = base.combatMgr.activeShips.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CombatShipController combatShipController = enumerator.Current;
					if (combatShipController.primaryTarget == this)
					{
						combatShipController.ShipState.faction.playerControl.StartAction(new ClearPrimaryTargetAction(combatShipController.ShipState));
						foreach (IWeapon weapon in combatShipController.hull.IterateByClass<IWeapon>())
						{
							if (weapon.currentFireMode.mode == FireMode.Focus)
							{
								if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x.mode == FireMode.Offense))
								{
									combatShipController.ShipState.faction.playerControl.StartAction(new SetWeaponModeAction(combatShipController.ShipState, weapon as Weapon, FireMode.Offense));
								}
							}
						}
						GameControl.eventManager.TriggerEvent(new ShipPrimaryTargetDestroyed(combatShipController.ShipState), null, new object[] { combatShipController.ShipState });
					}
				}
				yield break;
			}
			yield break;
		}

		// Token: 0x06005EFD RID: 24317 RVA: 0x002C77E0 File Offset: 0x002C59E0
		public override float ApplyDamage(DamageSource source)
		{
			float num2;
			float num = CombatHabModuleController.ApplyDamage(this.habModule.moduleTemplate, source, this.armorTemplate, this.baseHitPoints, this.habModule.hab.irradiatedMultiplier, ref this.armor, ref this.hitPoints, out num2, this.weapons);
			if (this.hitPoints <= 0f && !this.habModule.destroyed)
			{
				if (!base.destructionTriggered)
				{
					base.destructionTriggered = true;
					TIFactionState faction = source.attacker.GetFaction();
					if (!base.combatMgr.combatState.autoresolve)
					{
						base.combatMgr.DestroyHabModule(faction, this);
					}
					GameControl.eventManager.TriggerEvent(new HabModuleDestroyedInCombat(this.habModule, source), null, Array.Empty<object>());
				}
			}
			else if (source.damage.amount > 0f)
			{
				GameControl.eventManager.TriggerEvent(new HabModuleDamagedInCombat(this.habModule, source.damage.weapon, source.damage.amount, num2), null, new object[] { this.habModule });
			}
			return num;
		}

		// Token: 0x06005EFE RID: 24318 RVA: 0x002C78FC File Offset: 0x002C5AFC
		public static float ApplyDamage(TIHabModuleTemplate moduleTemplate, DamageSource source, TIShipArmorTemplate armorTemplate, float baseHitPoints, float irradiatedMultiplier, ref float armor, ref float hitPoints, out float absorbedDamage, IEnumerable<IWeapon> weapons = null)
		{
			float num = source.damage.amount;
			absorbedDamage = 0f;
			float num2 = armor;
			TIShipWeaponTemplate weapon = source.damage.weapon;
			if (weapon.isLaserWeapon)
			{
				num2 = weapon.ref_laserWeapon.ModifyArmorValueForLaserShot(source.damage.range_km, num2, -1f);
			}
			if (source.damage.type == DamageType.ParticleBeam)
			{
				float num3 = num * weapon.ref_particleWeapon.heatFraction;
				float num4 = num * weapon.ref_particleWeapon.xRayFraction;
				float num5 = num * weapon.ref_particleWeapon.baryonFraction;
				float num6 = 0.0625f * irradiatedMultiplier;
				num4 = Mathf.Max(0f, num4 * Mathf.Min(num6, Mathf.Pow(0.5f, armorTemplate.armor_section_thickness_m(armor) * 100f / armorTemplate.xRayHalfValue_cm)));
				num5 = Mathf.Max(0f, num5 * Mathf.Min(num6, Mathf.Pow(0.5f, armorTemplate.armor_section_thickness_m(armor) * 100f / armorTemplate.baryonicHalfValue_cm))) * 5f;
				float num7 = num4 + num5;
				if (weapons != null && num7 >= TIUtilities.RandomFloatValue())
				{
					Weapon weapon2 = weapons.SelectRandomItem<IWeapon>() as Weapon;
					if (weapon2 != null)
					{
						weapon2.EnterCooldown(false, false, true, 2 + (int)num7);
					}
				}
				num = num3;
			}
			if (TIUtilities.RandomFloatValue() < hitPoints / baseHitPoints)
			{
				if (num2 > num)
				{
					num2 = num;
				}
				num -= num2;
				absorbedDamage = num2;
			}
			hitPoints -= num;
			return num;
		}

		// Token: 0x06005EFF RID: 24319 RVA: 0x002C7A6F File Offset: 0x002C5C6F
		public void UpdateHab()
		{
			this.UpdateIsMissileSaturated();
		}

		// Token: 0x06005F00 RID: 24320 RVA: 0x002C7A78 File Offset: 0x002C5C78
		public float GetHabModuleEffectiveScaledCombatRange()
		{
			float num = 0f;
			int num2 = 0;
			foreach (ShipWeaponVisController shipWeaponVisController in this.dorsalWeaponControllers)
			{
				if (shipWeaponVisController.weaponTemplate != null && base.WeaponCarrierState.WeaponIsOperable(shipWeaponVisController.weaponModuleData) && (shipWeaponVisController.weaponTemplate.GetActualFireModes(false).Contains(FireMode.Focus) || shipWeaponVisController.weaponTemplate.GetActualFireModes(false).Contains(FireMode.Offense)))
				{
					if (shipWeaponVisController.weaponTemplate.isLaserWeapon && shipWeaponVisController.weaponTemplate.GetActualFireModes(false).Contains(FireMode.Offense))
					{
						num += shipWeaponVisController.weaponTemplate.targetingRange_km * 0.6f;
					}
					else
					{
						num += shipWeaponVisController.weaponTemplate.targetingRange_km * 0.75f;
					}
					num2++;
				}
			}
			return SpaceCombatManager.km_to_scale(num / (float)num2);
		}

		// Token: 0x06005F01 RID: 24321 RVA: 0x002C7B70 File Offset: 0x002C5D70
		protected void UpdateIsMissileSaturated()
		{
			List<MissileController> allMissilesTargetingMe = this.GetAllMissilesTargetingMe();
			base.isMissileSaturated = this.EstimateShipKillDamageThreshold() < this.EstimatedIncomingMissileDamage(allMissilesTargetingMe);
		}

		// Token: 0x06005F02 RID: 24322 RVA: 0x002C7B99 File Offset: 0x002C5D99
		private float EstimateShipKillDamageThreshold()
		{
			return this.baseHitPoints * 2f * (1f + (float)this.habModule.tier * 5f / 50f);
		}

		// Token: 0x06005F03 RID: 24323 RVA: 0x002C7BC8 File Offset: 0x002C5DC8
		public int EstimatedMaxProjectilesPointDefenseCanHandle()
		{
			int num = 0;
			foreach (IWeapon weapon in this.weapons)
			{
				if (weapon.currentFireMode is DefenseFireMode || weapon.currentFireMode is GuardianFireMode)
				{
					Weapon weapon2 = weapon as Weapon;
					num += Mathf.CeilToInt(60f / weapon2.weaponTemplate.cooldown_s);
				}
			}
			float num2 = 1f;
			return ((float)num * num2 * 1.2f).Round();
		}

		// Token: 0x06005F04 RID: 24324 RVA: 0x002C7C68 File Offset: 0x002C5E68
		public float EstimatedIncomingMissileDamage(List<MissileController> incomingMissiles)
		{
			float num = 0f;
			int num2 = this.EstimatedMaxProjectilesPointDefenseCanHandle();
			foreach (MissileController missileController in incomingMissiles.OrderBy<MissileController, float>((MissileController x) => TIUtilities.RandomFloatValue()))
			{
				if (num2 > 0)
				{
					num2--;
				}
				else
				{
					num += missileController.GetEstimatedDamage_Points();
				}
			}
			return num;
		}

		// Token: 0x06005F05 RID: 24325 RVA: 0x002C7CF0 File Offset: 0x002C5EF0
		private List<MissileController> GetAllMissilesTargetingMe()
		{
			List<MissileController> list = new List<MissileController>();
			foreach (ProjectileController projectileController in GameControl.spaceCombat._projectiles.Values)
			{
				if (!(projectileController == null) && projectileController.isMissile && !(projectileController.projectileState.shootingFaction == base.faction) && !projectileController.hasHit && !projectileController.beenDestroyed)
				{
					MissileController missileController = projectileController as MissileController;
					if (missileController.target == this && TIUtilities.MovingTowardsTarget(base.position, this.velocityVector, projectileController.position, projectileController.velocityVector))
					{
						list.Add(missileController);
					}
				}
			}
			return list;
		}

		// Token: 0x06005F07 RID: 24327 RVA: 0x002C7DD4 File Offset: 0x002C5FD4
		Transform IDamageable.get_transform()
		{
			return base.transform;
		}

		// Token: 0x0400433C RID: 17212
		private HabModuleController habModuleController;

		// Token: 0x0400433D RID: 17213
		private HabModelController habModelController;

		// Token: 0x0400433F RID: 17215
		public float hitPoints;

		// Token: 0x04004340 RID: 17216
		public float armor;

		// Token: 0x04004343 RID: 17219
		private List<Collider> genericColliders;

		// Token: 0x04004348 RID: 17224
		private readonly WaitForSeconds delay = new WaitForSeconds(1.9f);
	}
}
