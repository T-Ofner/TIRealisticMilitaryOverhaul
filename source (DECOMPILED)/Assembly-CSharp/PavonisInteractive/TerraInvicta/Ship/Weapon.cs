using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000976 RID: 2422
	public abstract class Weapon : BaseComponent, IWeapon, IComponent
	{
		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06005BFC RID: 23548 RVA: 0x002B5CBB File Offset: 0x002B3EBB
		// (set) Token: 0x06005BFD RID: 23549 RVA: 0x002B5CC3 File Offset: 0x002B3EC3
		public CombatantController combatant { get; private set; }

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06005BFE RID: 23550 RVA: 0x002B5CCC File Offset: 0x002B3ECC
		// (set) Token: 0x06005BFF RID: 23551 RVA: 0x002B5CD4 File Offset: 0x002B3ED4
		public Transform combatantTransform { get; private set; }

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06005C00 RID: 23552 RVA: 0x002B5CDD File Offset: 0x002B3EDD
		// (set) Token: 0x06005C01 RID: 23553 RVA: 0x002B5CE5 File Offset: 0x002B3EE5
		public IList<IFireMode> fireModes { get; private set; }

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06005C02 RID: 23554 RVA: 0x002B5CEE File Offset: 0x002B3EEE
		// (set) Token: 0x06005C03 RID: 23555 RVA: 0x002B5CF6 File Offset: 0x002B3EF6
		public ShipWeaponVisController weaponVisualization { get; protected set; }

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06005C04 RID: 23556 RVA: 0x002B5CFF File Offset: 0x002B3EFF
		// (set) Token: 0x06005C05 RID: 23557 RVA: 0x002B5D07 File Offset: 0x002B3F07
		public ShipWeaponVisController altWeaponVisualization { get; protected set; }

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06005C06 RID: 23558 RVA: 0x002B5D10 File Offset: 0x002B3F10
		// (set) Token: 0x06005C07 RID: 23559 RVA: 0x002B5D18 File Offset: 0x002B3F18
		public ModuleDataEntry weaponData { get; protected set; }

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x06005C08 RID: 23560 RVA: 0x002B5D21 File Offset: 0x002B3F21
		// (set) Token: 0x06005C09 RID: 23561 RVA: 0x002B5D29 File Offset: 0x002B3F29
		public TIShipWeaponTemplate weaponTemplate { get; protected set; }

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06005C0A RID: 23562 RVA: 0x002B5D34 File Offset: 0x002B3F34
		public Vector3 position
		{
			get
			{
				ShipWeaponVisController shipWeaponVisController = this.SelectWeaponVisualization(this.targetedPosition);
				if (shipWeaponVisController != null)
				{
					return shipWeaponVisController.firePoint.transform.position;
				}
				return this.combatant.position;
			}
		}

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x06005C0B RID: 23563 RVA: 0x002B5D73 File Offset: 0x002B3F73
		private int weaponSlot
		{
			get
			{
				return this.weaponData.slotIndex;
			}
		}

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06005C0C RID: 23564 RVA: 0x002B5D80 File Offset: 0x002B3F80
		// (set) Token: 0x06005C0D RID: 23565 RVA: 0x002B5D88 File Offset: 0x002B3F88
		public IFireMode currentFireMode { get; set; }

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06005C0E RID: 23566 RVA: 0x002B5D91 File Offset: 0x002B3F91
		// (set) Token: 0x06005C0F RID: 23567 RVA: 0x002B5D99 File Offset: 0x002B3F99
		private protected DateTime lastFiredAt { protected get; private set; }

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06005C10 RID: 23568 RVA: 0x002B5DA2 File Offset: 0x002B3FA2
		// (set) Token: 0x06005C11 RID: 23569 RVA: 0x002B5DAA File Offset: 0x002B3FAA
		public bool bollixed { get; protected set; }

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x06005C12 RID: 23570 RVA: 0x002B5DB3 File Offset: 0x002B3FB3
		// (set) Token: 0x06005C13 RID: 23571 RVA: 0x002B5DBB File Offset: 0x002B3FBB
		public IDamageable target { get; protected set; }

		// Token: 0x06005C14 RID: 23572 RVA: 0x002B5DC4 File Offset: 0x002B3FC4
		public Weapon(CombatantShipController ship, ModuleDataEntry weaponData)
			: this(ship, weaponData, ComponentMap.single)
		{
		}

		// Token: 0x06005C15 RID: 23573 RVA: 0x002B5DD4 File Offset: 0x002B3FD4
		public Weapon(CombatantShipController ship, ModuleDataEntry weaponData, ComponentMap map)
			: base(map)
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this.combatant = ship;
			this.combatantTransform = this.combatant.transform;
			this.weaponData = weaponData;
			this.weaponTemplate = weaponData.moduleTemplate.ref_weapon;
			this.SetFireModes(this.weaponTemplate, ship.ShipState.template, ship.ShipState.faction);
			this.lastFiredAt = this.gameTime.currentTime.ExportTime();
			if (ship.ModelController != null)
			{
				if (this.weaponTemplate.noseWeapon)
				{
					this.weaponVisualization = ship.ModelController.noseWeaponControllers[ship.ModelController.SlotToWeaponMountIndex(this.weaponSlot, this.weaponTemplate.mount)];
				}
				else
				{
					this.weaponVisualization = ship.ModelController.dorsalHullWeaponControllers[ship.ModelController.SlotToWeaponMountIndex(this.weaponSlot, this.weaponTemplate.mount)];
					this.altWeaponVisualization = ship.ModelController.ventralHullWeaponControllers[ship.ModelController.SlotToWeaponMountIndex(this.weaponSlot, this.weaponTemplate.mount)];
				}
			}
			GameControl.eventManager.AddListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.OnShipSystemDamaged), null, ship.ShipState, true, false);
			GameControl.eventManager.AddListener<ShipOfficerKilled>(new EventManager.EventDelegate<ShipOfficerKilled>(this.OnShipOfficerKilled), null, ship.ShipState, true, false);
			this.UpdateCooldownValues();
		}

		// Token: 0x06005C16 RID: 23574 RVA: 0x002B5F5C File Offset: 0x002B415C
		public Weapon(CombatHabModuleController habModule, ModuleDataEntry weaponData, int slot)
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this.combatant = habModule;
			this.combatantTransform = this.combatant.transform;
			this.weaponData = weaponData;
			this.weaponTemplate = weaponData.moduleTemplate.ref_weapon;
			this.SetFireModes(this.weaponTemplate, null, habModule.habModule.GetFaction());
			this.lastFiredAt = this.gameTime.currentTime.ExportTime();
			this.weaponVisualization = habModule.dorsalWeaponControllers[slot];
			this.altWeaponVisualization = habModule.ventralWeaponControllers[slot];
			this.UpdateCooldownValues();
		}

		// Token: 0x06005C17 RID: 23575 RVA: 0x002B6008 File Offset: 0x002B4208
		public Weapon(TIGameState surfaceState, ModuleDataEntry weaponData)
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this.weaponData = weaponData;
			this.weaponTemplate = weaponData.moduleTemplate.ref_weapon;
			this.lastFiredAt = this.gameTime.currentTime.ExportTime();
		}

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x06005C18 RID: 23576 RVA: 0x002B605C File Offset: 0x002B425C
		private bool OnTarget
		{
			get
			{
				ShipWeaponVisController shipWeaponVisController = this.SelectWeaponVisualization(this.targetedPosition);
				return !(shipWeaponVisController != null) || shipWeaponVisController.OnTarget();
			}
		}

		// Token: 0x06005C19 RID: 23577 RVA: 0x002B6088 File Offset: 0x002B4288
		private void SetFireModes(TIShipWeaponTemplate weaponTemplate, TISpaceShipTemplate shipTemplate, TIFactionState faction)
		{
			this.fireModes = new List<IFireMode>
			{
				new IdleFireMode(this)
			};
			this.currentFireMode = this.fireModes[0];
			bool flag = false;
			List<FireMode> actualFireModes = weaponTemplate.GetActualFireModes(false);
			FireModeDataTemplateEntry? fireModeDataTemplateEntry = ((shipTemplate != null) ? new FireModeDataTemplateEntry?(shipTemplate.GetFireModeDataEntryFromSlot(this.weaponSlot)) : null);
			if (!flag)
			{
				int? num = ((fireModeDataTemplateEntry != null) ? new int?(fireModeDataTemplateEntry.GetValueOrDefault().slot) : null);
				int num2 = this.weaponSlot;
				if ((((num.GetValueOrDefault() == num2) & (num != null)) && fireModeDataTemplateEntry != null && fireModeDataTemplateEntry.GetValueOrDefault().fireMode == FireMode.Idle) || weaponTemplate.DefaultFireMode == FireMode.Idle)
				{
					flag = true;
					this.currentFireMode = this.fireModes[0];
				}
			}
			if (actualFireModes.Contains(FireMode.Focus))
			{
				FocusFireMode focusFireMode = new FocusFireMode(this);
				this.fireModes.Add(focusFireMode);
				if (!flag)
				{
					int? num = ((fireModeDataTemplateEntry != null) ? new int?(fireModeDataTemplateEntry.GetValueOrDefault().slot) : null);
					int num2 = this.weaponSlot;
					if ((num.GetValueOrDefault() == num2) & (num != null))
					{
						FireMode? fireMode = ((fireModeDataTemplateEntry != null) ? new FireMode?(fireModeDataTemplateEntry.GetValueOrDefault().fireMode) : null);
						FireMode fireMode2 = focusFireMode.mode;
						if ((fireMode.GetValueOrDefault() == fireMode2) & (fireMode != null))
						{
							goto IL_0195;
						}
					}
					if (weaponTemplate.DefaultFireMode != focusFireMode.mode)
					{
						goto IL_019F;
					}
					IL_0195:
					flag = true;
					this.currentFireMode = focusFireMode;
				}
			}
			IL_019F:
			if (actualFireModes.Contains(FireMode.Offense))
			{
				OffenseFireMode offenseFireMode = new OffenseFireMode(this);
				this.fireModes.Add(offenseFireMode);
				if (!flag)
				{
					int? num = ((fireModeDataTemplateEntry != null) ? new int?(fireModeDataTemplateEntry.GetValueOrDefault().slot) : null);
					int num2 = this.weaponSlot;
					if ((num.GetValueOrDefault() == num2) & (num != null))
					{
						FireMode? fireMode = ((fireModeDataTemplateEntry != null) ? new FireMode?(fireModeDataTemplateEntry.GetValueOrDefault().fireMode) : null);
						FireMode fireMode2 = offenseFireMode.mode;
						if ((fireMode.GetValueOrDefault() == fireMode2) & (fireMode != null))
						{
							goto IL_0260;
						}
					}
					if (weaponTemplate.DefaultFireMode != offenseFireMode.mode)
					{
						goto IL_026A;
					}
					IL_0260:
					flag = true;
					this.currentFireMode = offenseFireMode;
				}
			}
			IL_026A:
			if (actualFireModes.Contains(FireMode.Defense))
			{
				DefenseFireMode defenseFireMode = new DefenseFireMode(this);
				this.fireModes.Add(defenseFireMode);
				if (!flag)
				{
					int? num = ((fireModeDataTemplateEntry != null) ? new int?(fireModeDataTemplateEntry.GetValueOrDefault().slot) : null);
					int num2 = this.weaponSlot;
					if ((num.GetValueOrDefault() == num2) & (num != null))
					{
						FireMode? fireMode = ((fireModeDataTemplateEntry != null) ? new FireMode?(fireModeDataTemplateEntry.GetValueOrDefault().fireMode) : null);
						FireMode fireMode2 = defenseFireMode.mode;
						if ((fireMode.GetValueOrDefault() == fireMode2) & (fireMode != null))
						{
							goto IL_032B;
						}
					}
					if (weaponTemplate.DefaultFireMode != defenseFireMode.mode)
					{
						goto IL_0335;
					}
					IL_032B:
					flag = true;
					this.currentFireMode = defenseFireMode;
				}
			}
			IL_0335:
			if (actualFireModes.Contains(FireMode.Guardian) && !weaponTemplate.isMissileWeapon)
			{
				GuardianFireMode guardianFireMode = new GuardianFireMode(this, !faction.isActivePlayer);
				this.fireModes.Add(guardianFireMode);
				if (!flag)
				{
					int? num = ((fireModeDataTemplateEntry != null) ? new int?(fireModeDataTemplateEntry.GetValueOrDefault().slot) : null);
					int num2 = this.weaponSlot;
					if ((num.GetValueOrDefault() == num2) & (num != null))
					{
						FireMode? fireMode = ((fireModeDataTemplateEntry != null) ? new FireMode?(fireModeDataTemplateEntry.GetValueOrDefault().fireMode) : null);
						FireMode fireMode2 = guardianFireMode.mode;
						if ((fireMode.GetValueOrDefault() == fireMode2) & (fireMode != null))
						{
							goto IL_040A;
						}
					}
					if (weaponTemplate.DefaultFireMode != guardianFireMode.mode)
					{
						goto IL_0414;
					}
					IL_040A:
					flag = true;
					this.currentFireMode = guardianFireMode;
				}
			}
			IL_0414:
			if (actualFireModes.Contains(FireMode.Salvo) && weaponTemplate.isMissileWeapon)
			{
				SalvoFireMode salvoFireMode = new SalvoFireMode(this);
				this.fireModes.Add(salvoFireMode);
				if (!flag)
				{
					int? num = ((fireModeDataTemplateEntry != null) ? new int?(fireModeDataTemplateEntry.GetValueOrDefault().slot) : null);
					int num2 = this.weaponSlot;
					if ((num.GetValueOrDefault() == num2) & (num != null))
					{
						FireMode? fireMode = ((fireModeDataTemplateEntry != null) ? new FireMode?(fireModeDataTemplateEntry.GetValueOrDefault().fireMode) : null);
						FireMode fireMode2 = salvoFireMode.mode;
						if ((fireMode.GetValueOrDefault() == fireMode2) & (fireMode != null))
						{
							goto IL_04E0;
						}
					}
					if (weaponTemplate.DefaultFireMode != salvoFireMode.mode)
					{
						goto IL_04EA;
					}
					IL_04E0:
					flag = true;
					this.currentFireMode = salvoFireMode;
				}
			}
			IL_04EA:
			if (actualFireModes.Contains(FireMode.Bracket) && weaponTemplate.isGunTypeWeapon && !weaponTemplate.isPlasmaWeapon)
			{
				BracketFireMode bracketFireMode = new BracketFireMode(this);
				this.fireModes.Add(bracketFireMode);
				if (!flag)
				{
					int? num = ((fireModeDataTemplateEntry != null) ? new int?(fireModeDataTemplateEntry.GetValueOrDefault().slot) : null);
					int num2 = this.weaponSlot;
					if ((num.GetValueOrDefault() == num2) & (num != null))
					{
						FireMode? fireMode = ((fireModeDataTemplateEntry != null) ? new FireMode?(fireModeDataTemplateEntry.GetValueOrDefault().fireMode) : null);
						FireMode fireMode2 = bracketFireMode.mode;
						if ((fireMode.GetValueOrDefault() == fireMode2) & (fireMode != null))
						{
							goto IL_05C1;
						}
					}
					if (weaponTemplate.DefaultFireMode != bracketFireMode.mode)
					{
						return;
					}
					IL_05C1:
					this.currentFireMode = bracketFireMode;
				}
			}
		}

		// Token: 0x06005C1A RID: 23578 RVA: 0x002B6660 File Offset: 0x002B4860
		public void OnShipSystemDamaged(ShipSystemDamageChange e)
		{
			if (e.system == ShipSystem.FireControl)
			{
				this.UpdateCooldownValues();
			}
		}

		// Token: 0x06005C1B RID: 23579 RVA: 0x002B6671 File Offset: 0x002B4871
		public void OnShipOfficerKilled(ShipOfficerKilled e)
		{
			this.UpdateCooldownValues();
		}

		// Token: 0x06005C1C RID: 23580 RVA: 0x002B667C File Offset: 0x002B487C
		public static void GetAdjustedCooldownValues(CombatWeaponCarrierState combatantState, TIShipWeaponTemplate weaponTemplate, out float adjustedCooldownDuration_s, out float adjustedDefensiveCooldownDuration_s, out float adjustedIntraSalvoCooldownDuration_s)
		{
			float num = combatantState.FireControlFunction();
			if (num <= 0f)
			{
				num = 0.01f;
			}
			float num2 = weaponTemplate.cooldown_s / num;
			if (combatantState.isShip())
			{
				num2 += combatantState.ref_shipCarrier().SumOfficerEffectsModifiers(OfficerEffectType.GlobalWeaponCooldown, num2);
				WeaponClass weaponClass = weaponTemplate.weaponClass;
				if (weaponClass - WeaponClass.Laser > 1)
				{
					if (weaponClass == WeaponClass.Magnetic)
					{
						num2 += combatantState.ref_shipCarrier().SumOfficerEffectsModifiers(OfficerEffectType.MagWeaponCooldown, num2);
					}
				}
				else
				{
					num2 += combatantState.ref_shipCarrier().SumOfficerEffectsModifiers(OfficerEffectType.BeamCooldown, num2);
				}
			}
			float num3 = num2 * 1f;
			if (combatantState.isShip())
			{
				num3 += combatantState.ref_shipCarrier().SumOfficerEffectsModifiers(OfficerEffectType.PointDefenseCooldown, num3);
				if (!weaponTemplate.attackMode && weaponTemplate.defenseMode)
				{
					num2 += combatantState.ref_shipCarrier().SumOfficerEffectsModifiers(OfficerEffectType.PointDefenseCooldown, num2);
				}
			}
			float num4 = weaponTemplate.intraSalvoCooldown_s / num;
			adjustedCooldownDuration_s = num2;
			adjustedDefensiveCooldownDuration_s = num3;
			adjustedIntraSalvoCooldownDuration_s = num4;
		}

		// Token: 0x06005C1D RID: 23581 RVA: 0x002B6750 File Offset: 0x002B4950
		public void UpdateCooldownValues()
		{
			float num;
			float num2;
			float num3;
			Weapon.GetAdjustedCooldownValues(this.combatant.WeaponCarrierState, this.weaponTemplate, out num, out num2, out num3);
			this.cooldownDuration_s = TimeSpan.FromSeconds((double)num);
			this.defensiveCooldown_s = TimeSpan.FromSeconds((double)num2);
			this.intraSalvoCooldownDuration_s = TimeSpan.FromSeconds((double)num3);
		}

		// Token: 0x06005C1E RID: 23582 RVA: 0x002B67A0 File Offset: 0x002B49A0
		public bool OnCooldown(DateTime currentTime)
		{
			return currentTime < this.lastFiredAt + this.currentCooldownDuration_s;
		}

		// Token: 0x06005C1F RID: 23583 RVA: 0x002B67BC File Offset: 0x002B49BC
		public bool InArc(Vector3 targetPosition, Vector3 targetVelocity, Vector3 targetAcceleration)
		{
			if (!this.weaponTemplate.noseWeapon)
			{
				return true;
			}
			if (this.weaponTemplate.isLaserWeapon || this.weaponTemplate.isParticleWeapon)
			{
				return Vector3.Angle(targetPosition - this.position, this.combatantTransform.forward) <= this.weaponTemplate.pivotRange_deg;
			}
			if (targetAcceleration == Vector3.zero)
			{
				if (this.weaponTemplate.isMissileWeapon)
				{
					bool flag;
					Vector3 vector = TISpaceCombatProjectileState.FirstOrderInterceptPosition(this.position, this.combatant.velocityVector, SpaceCombatManager.km_to_scale(this.weaponTemplate.ref_missileWeapon.deltaV_kps), targetPosition, targetVelocity, out flag);
					return !flag && Vector3.Angle(vector - this.position, this.combatantTransform.forward) <= this.weaponTemplate.pivotRange_deg;
				}
				bool flag2;
				Vector3 vector2 = TISpaceCombatProjectileState.FirstOrderInterceptPosition(this.position, this.combatant.velocityVector, SpaceCombatManager.km_to_scale(this.weaponTemplate.ref_gunWeapon.muzzleVelocity_kps), targetPosition, targetVelocity, out flag2);
				return !flag2 && Vector3.Angle(vector2 - this.position, this.combatantTransform.forward) <= this.weaponTemplate.pivotRange_deg;
			}
			else
			{
				if (this.weaponTemplate.isMissileWeapon)
				{
					bool flag3;
					Vector3 vector3 = TISpaceCombatProjectileState.SecondOrderInterceptPosition(this.position, this.combatant.velocityVector, SpaceCombatManager.km_to_scale(this.weaponTemplate.ref_missileWeapon.deltaV_kps), targetPosition, targetVelocity, targetAcceleration, this.weaponTemplate.cooldown_s, out flag3);
					return !flag3 && Vector3.Angle(vector3 - this.position, this.combatantTransform.forward) <= this.weaponTemplate.pivotRange_deg;
				}
				bool flag4;
				Vector3 vector4 = TISpaceCombatProjectileState.SecondOrderInterceptPosition(this.position, this.combatant.velocityVector, SpaceCombatManager.km_to_scale(this.weaponTemplate.ref_gunWeapon.muzzleVelocity_kps), targetPosition, targetVelocity, targetAcceleration, this.weaponTemplate.cooldown_s, out flag4);
				return !flag4 && Vector3.Angle(vector4 - this.position, this.combatantTransform.forward) <= this.weaponTemplate.pivotRange_deg;
			}
		}

		// Token: 0x06005C20 RID: 23584 RVA: 0x002B69F4 File Offset: 0x002B4BF4
		public void EnterCooldown(bool downFired = false, bool cooldownByBollix = false, bool cooldownByDisable = false, int overrideDuration_s = 0)
		{
			DateTime dateTime = this.gameTime.currentTime.ExportTime();
			if (cooldownByBollix)
			{
				float num = 0f;
				if (this.OnCooldown(dateTime))
				{
					num = Mathf.Max(0f, (float)(dateTime - this.lastFiredAt).TotalSeconds);
				}
				this.currentCooldownDuration_s = new TimeSpan(0, 0, (int)Mathf.Max(num, (float)overrideDuration_s));
				this.bollixed = (float)overrideDuration_s >= num;
				this.lastFiredAt = dateTime;
			}
			else if (cooldownByDisable)
			{
				float num2 = 0f;
				if (this.OnCooldown(dateTime))
				{
					num2 = Mathf.Max(0f, (float)(dateTime - this.lastFiredAt).TotalSeconds);
				}
				this.currentCooldownDuration_s = new TimeSpan(0, 0, (int)((float)overrideDuration_s + num2));
				this.lastFiredAt = dateTime;
			}
			else
			{
				if (this.weaponTemplate.salvo_shots > 1 && this.shotsFiredThisSalvo > 0)
				{
					double num3 = (dateTime - this.lastFiredAt).TotalSeconds - (double)this.weaponTemplate.intraSalvoCooldown_s;
					if (num3 > 0.0)
					{
						num3 *= (double)((float)this.weaponTemplate.salvo_shots / this.weaponTemplate.cooldown_s);
						this.shotsFiredThisSalvo -= Mathf.Min((int)Math.Truncate(num3), this.shotsFiredThisSalvo);
					}
				}
				this.shotsFiredThisSalvo++;
				if (downFired)
				{
					if (this.shotsFiredThisSalvo == this.weaponTemplate.salvo_shots || this.weaponTemplate.salvo_shots <= 1)
					{
						if (this.defensiveCooldown_s < this.cooldownDuration_s)
						{
							this.currentCooldownDuration_s = this.defensiveCooldown_s;
						}
						else
						{
							this.currentCooldownDuration_s = this.cooldownDuration_s;
						}
					}
					else if (this.defensiveCooldown_s < this.intraSalvoCooldownDuration_s)
					{
						this.currentCooldownDuration_s = this.defensiveCooldown_s;
					}
					else
					{
						this.currentCooldownDuration_s = this.intraSalvoCooldownDuration_s;
					}
				}
				else if (this.shotsFiredThisSalvo == this.weaponTemplate.salvo_shots || this.weaponTemplate.salvo_shots <= 1)
				{
					this.currentCooldownDuration_s = this.cooldownDuration_s;
				}
				else
				{
					this.currentCooldownDuration_s = this.intraSalvoCooldownDuration_s;
				}
			}
			this.lastFiredAt = dateTime.AddSeconds((double)TIUtilities.RandomRange(Mathf.Max(-1f, -this.weaponTemplate.intraSalvoCooldown_s * 0.25f), Mathf.Min(1f, this.weaponTemplate.intraSalvoCooldown_s * 0.25f)));
		}

		// Token: 0x06005C21 RID: 23585 RVA: 0x002B6C64 File Offset: 0x002B4E64
		public ShipWeaponVisController SelectWeaponVisualization(Vector3 targetedPosition)
		{
			if (this.weaponTemplate.noseWeapon)
			{
				return this.weaponVisualization;
			}
			if (!this.weaponTemplate.hullWeapon)
			{
				return null;
			}
			if (Vector3.Dot(targetedPosition - this.combatant.position, this.combatantTransform.up) >= 0f)
			{
				return this.weaponVisualization;
			}
			return this.altWeaponVisualization;
		}

		// Token: 0x06005C22 RID: 23586 RVA: 0x002B6CC9 File Offset: 0x002B4EC9
		public void SetTarget_Strategy(IDamageable newTarget, Vector3d position)
		{
			this.target = newTarget;
			this.targetedPosition = (Vector3)position;
		}

		// Token: 0x06005C23 RID: 23587 RVA: 0x002B6CE0 File Offset: 0x002B4EE0
		public float TargetChance(CombatTargetableState target, TIShipWeaponTemplate weapon, float distance_km, int ECMDefeats)
		{
			float num = Mathf.Min(1f, distance_km / weapon.targetingRange_km);
			float num2 = 1f + this.combatant.WeaponCarrierState.TargetingBonus(weapon, this.combatant.combatMgr.combatState.AlliedHab(this.combatant.WeaponCarrierState)) + (float)ECMDefeats * TIGlobalConfig.globalConfig.attackBonusPerTargetECMDefeat;
			float num3 = target.ECMValue(this.combatant.WeaponCarrierState.GetFaction(), this.combatant.combatMgr.combatState.AlliedHab(target)) * num;
			return num2 - num3;
		}

		// Token: 0x06005C24 RID: 23588 RVA: 0x002B6D78 File Offset: 0x002B4F78
		public bool AcquireTarget(DateTime currentTime)
		{
			if (this.OnCooldown(currentTime))
			{
				return false;
			}
			if (this.bollixed)
			{
				this.bollixed = false;
				this.combatant.ECMDefeats.Add(this.target);
			}
			IDamageable target = this.target;
			float num;
			this.target = this.currentFireMode.AcquireTarget(currentTime, out this.targetedPosition, out num);
			if (this.target != null)
			{
				bool flag = this.combatant.ref_shipController != null && (this.target.damageableType == IDamageableType.Ship || this.target.damageableType == IDamageableType.Missile) && TIUtilities.RandomFloatValue() > this.combatant.ref_shipController.ShipState.GetSystemFunction(ShipSystem.Sensors);
				if (this.target != target || flag)
				{
					int num2 = this.combatant.ECMDefeats.Count<IDamageable>((IDamageable x) => x == this.target);
					float num3 = this.TargetChance(this.target.combatTargetableState, this.weaponTemplate, num, num2);
					float num4 = TIUtilities.RandomFloatValue();
					if (num4 > num3)
					{
						float num5 = 100f * (num4 - num3);
						int num6 = (int)((this.weaponTemplate.isMissileWeapon ? TIGlobalConfig.globalConfig.ECM_SecondsBollixedPerPointMissed_Missile : TIGlobalConfig.globalConfig.ECM_SecondsBollixedPerPointMissed) * num5 / (float)(num2 + 1));
						this.EnterCooldown(false, true, false, num6);
					}
				}
				this.SelectWeaponVisualization(this.targetedPosition).SetTarget(this.target, this.targetedPosition);
				return true;
			}
			this.weaponVisualization.ClearTarget();
			if (!this.weaponTemplate.noseWeapon)
			{
				this.altWeaponVisualization.ClearTarget();
			}
			return false;
		}

		// Token: 0x06005C25 RID: 23589 RVA: 0x002B6F15 File Offset: 0x002B5115
		public virtual Vector3 GetPositionToTarget(IDamageable targetToCheck, out bool impossible)
		{
			if (targetToCheck == null)
			{
				impossible = true;
				return Vector3.zero;
			}
			impossible = false;
			return targetToCheck.position;
		}

		// Token: 0x06005C26 RID: 23590 RVA: 0x002B6F2C File Offset: 0x002B512C
		public bool TryFireCommon(DateTime currentTime)
		{
			if (this.OnCooldown(currentTime) || this.target == null || !this.combatant.WeaponCarrierState.WeaponCanFire(this.weaponData))
			{
				return false;
			}
			if (this.shotsFiredThisSalvo == this.weaponTemplate.salvo_shots)
			{
				this.shotsFiredThisSalvo = 0;
			}
			return this.OnTarget;
		}

		// Token: 0x06005C27 RID: 23591
		public abstract bool TryFire(DateTime currentTime);

		// Token: 0x06005C28 RID: 23592 RVA: 0x002B6F8C File Offset: 0x002B518C
		public int GetSTOShotCount(float shooterLongitude, TISpaceShipState target, float secondsSinceLastFiring)
		{
			float num = (shooterLongitude * 0.017453292f + 6.2831855f) % 6.2831855f;
			float num2 = target.fleet.longitude * 0.017453292f;
			float num3 = (float)(target.fleet.semiMajorAxis_km * 6.2831854820251465);
			float num4 = (float)(target.fleet.meanVelocity_mps / 1000.0) / num3 * 6.2831855f;
			float num5 = (float)(6.2831854820251465 / target.ref_spaceBody.rotationperiod_s);
			float num6 = num4 - num5;
			float num7 = num6 * secondsSinceLastFiring;
			float num8 = this.weaponTemplate.cooldown_s * num6;
			if (num8 == 0f)
			{
				Log.Error("radiansBetweenShots is zero. Cannot compute shot count.", Array.Empty<object>());
				return 0;
			}
			float num9 = num2;
			float num10 = num2 - num7 + num8;
			int num11 = 0;
			while ((num8 >= 0f) ? (num9 > num10) : (num9 < num10))
			{
				float num12 = (num - num9 + 62.831856f) % 6.2831855f;
				if (num12 < 0f)
				{
					num12 += 6.2831855f;
				}
				if (num12 < 1.5707964f || num12 > 4.712389f)
				{
					Vector3 vector = Quaternion.AngleAxis(num * 57.29578f, Vector3.up) * Vector3.right * (float)target.ref_spaceBody.meanRadius_km;
					Vector3 vector2 = Quaternion.AngleAxis(num9 * 57.29578f, Vector3.up) * Vector3.right * ((float)target.ref_spaceBody.meanRadius_km + target.fleet.bombardmentAltitude_km) - vector;
					if (Vector3.Angle(vector, vector2) < 90f)
					{
						num11++;
					}
				}
				num9 -= num8;
			}
			return Mathf.Max(1, num11);
		}

		// Token: 0x0400414F RID: 16719
		private TimeSpan currentCooldownDuration_s;

		// Token: 0x04004150 RID: 16720
		private TimeSpan cooldownDuration_s;

		// Token: 0x04004151 RID: 16721
		private TimeSpan intraSalvoCooldownDuration_s;

		// Token: 0x04004152 RID: 16722
		private TimeSpan defensiveCooldown_s;

		// Token: 0x04004153 RID: 16723
		protected GameTimeManager gameTime;

		// Token: 0x0400415B RID: 16731
		protected int shotsFiredThisSalvo;

		// Token: 0x0400415C RID: 16732
		public Vector3 targetedPosition;

		// Token: 0x04004161 RID: 16737
		public const float defensiveFireCooldownModifier = 1f;

		// Token: 0x04004162 RID: 16738
		private const bool FleetECMDefeatSharing = false;
	}
}
