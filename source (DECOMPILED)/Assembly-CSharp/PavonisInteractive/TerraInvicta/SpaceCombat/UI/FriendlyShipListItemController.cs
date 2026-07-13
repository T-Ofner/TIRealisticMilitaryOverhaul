using System;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Ship;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.SpaceCombat.UI
{
	// Token: 0x020009FD RID: 2557
	public class FriendlyShipListItemController : CombatantListItemController
	{
		// Token: 0x0600627F RID: 25215 RVA: 0x002DE1D4 File Offset: 0x002DC3D4
		public override void Init(SpaceCombatCanvasController masterController, CombatantController combatantController, int position)
		{
			this.RemoveListeners();
			base.Init(masterController, combatantController, position);
			IDamageableType combatantType = base.combatantType;
			if (combatantType != IDamageableType.Ship)
			{
				if (combatantType == IDamageableType.StationModule)
				{
					this.AIControlIcon.enabled = false;
					this.batteryWarningIcon.enabled = false;
					this.DVStaticImage.enabled = false;
					this.deltaVValue.enabled = false;
					this.heatImage.enabled = false;
					this.coolingImage.enabled = false;
					this.warningIcon_Alert.enabled = false;
					this.warningIcon_None.enabled = false;
					this.warningIcon_Warn.enabled = false;
					this.systemStatus_Icon.enabled = false;
					this.weaponStatus_Icon.enabled = false;
					this.rotationStatus_Icon.enabled = false;
					this.damConStatus_Icon.enabled = false;
					this.damConDisabled_Icon.enabled = false;
					this.maneuverList.gameObject.SetActive(false);
					this.targetingImage.enabled = false;
					this.groupMembershipString.enabled = false;
				}
			}
			else
			{
				this.SetAIControl(this.shipState.combatAIControl);
				this.DVStaticImage.enabled = true;
				this.deltaVValue.enabled = true;
				this.heatImage.enabled = true;
				this.coolingImage.enabled = true;
				this.systemStatus_Icon.enabled = true;
				this.weaponStatus_Icon.enabled = true;
				this.rotationStatus_Icon.enabled = true;
				this.SetDeltaVValue();
				this.UpdatePowerSystemStatus();
				this.noseWeaponComponents = (from x in combatantController.ref_shipController.hull.IterateByClass<IWeapon>()
					where (x as Weapon).weaponTemplate.noseWeapon
					select x).ToArray<IWeapon>();
				this.hullWeaponComponents = (from x in combatantController.ref_shipController.hull.IterateByClass<IWeapon>()
					where (x as Weapon).weaponTemplate.hullWeapon
					select x).ToArray<IWeapon>();
				IWeapon[] array = this.noseWeaponComponents;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].currentFireMode is FocusFireMode && this.shipState.combatPrimaryTarget == null)
					{
						this.alertWeaponNoTarget = true;
					}
				}
				array = this.hullWeaponComponents;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].currentFireMode is FocusFireMode && this.shipState.combatPrimaryTarget == null)
					{
						this.alertWeaponNoTarget = true;
					}
				}
				this.alertShipAvoiding = combatantController.ref_shipController.InCollisionAvoidanceManeuver;
				this.UpdateWeaponNoTargetAlert();
				this.UpdateWeaponOperationalStatus();
				this.UpdateCriticalShipSystemsStatus();
				this.UpdateShipThrustStatus();
				this.UpdateShipRotationStatus();
				this.UpdateDamConStatus(false);
				this.UpdateHeatStatus();
				this.SetGroupMembershipString();
				this.maneuverList.gameObject.SetActive(true);
				SpaceCombatCanvasController.UpdateManeuverList(this.shipState, combatantController.ref_shipController, this.maneuverList);
				GameControl.eventManager.AddListener<ShipHeatChange>(new EventManager.EventDelegate<ShipHeatChange>(this.OnHeatChange), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipAIControlChange>(new EventManager.EventDelegate<ShipAIControlChange>(this.OnAIControlChanged), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipCommandExecuted>(new EventManager.EventDelegate<ShipCommandExecuted>(this.OnShipCommandExecuted), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<CombatManeuverComplete>(new EventManager.EventDelegate<CombatManeuverComplete>(this.OnCombatManenuverCompleted), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<CombatCollisionAvoidanceStatusChange>(new EventManager.EventDelegate<CombatCollisionAvoidanceStatusChange>(this.OnCollisionAvoidanceActivated), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipDeltaVChange>(new EventManager.EventDelegate<ShipDeltaVChange>(this.OnShipDeltaVChange), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipPowerSystemsChargeChange>(new EventManager.EventDelegate<ShipPowerSystemsChargeChange>(this.OnShipPowerStorageChange), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipWeaponFired>(new EventManager.EventDelegate<ShipWeaponFired>(this.OnShipWeaponFired), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.OnShipSystemDamaged), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipPartDamageChange>(new EventManager.EventDelegate<ShipPartDamageChange>(this.OnShipPartDamaged), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipWeaponModeChanged>(new EventManager.EventDelegate<ShipWeaponModeChanged>(this.OnShipWeaponModeChanged), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipDisengageChange>(new EventManager.EventDelegate<ShipDisengageChange>(this.OnShipDisengageChange), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipPrimaryTargetDestroyed>(new EventManager.EventDelegate<ShipPrimaryTargetDestroyed>(this.OnShipPrimaryTargetDestroyed), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipDamageControlRotationStatusChanged>(new EventManager.EventDelegate<ShipDamageControlRotationStatusChanged>(this.OnShipDamageControlRotationStatusChanged), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<CombatShipGroupChange>(new EventManager.EventDelegate<CombatShipGroupChange>(this.OnUpdateGroupMembershipString), null, this.shipState, false, false);
			}
			this.SetGroupSelected(masterController.groupSelectedFriendlyShips.Contains(combatantController));
			this.SetPrimarySelected(masterController.selectedFriendlyShip == combatantController);
		}

		// Token: 0x06006280 RID: 25216 RVA: 0x002DE69C File Offset: 0x002DC89C
		private void UpdateWeaponNoTargetAlert()
		{
			this.alertWeaponNoTarget = false;
			bool flag = this.shipState.combatPrimaryTarget == null;
			bool flag2 = false;
			bool flag3 = false;
			if (!flag)
			{
				if (this.shipState.combatPrimaryTarget.GetTargetableState().ref_ship != null)
				{
					flag2 = this.shipState.combatPrimaryTarget.GetTargetableState().ref_ship.ShipDestroyed();
				}
				else if (this.shipState.combatPrimaryTarget.GetTargetableState().ref_habModule != null)
				{
					flag3 = this.shipState.combatPrimaryTarget.GetTargetableState().ref_habModule.destroyed;
				}
			}
			IWeapon[] array = this.noseWeaponComponents;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].currentFireMode is FocusFireMode && this.shipState.AnyOffensiveWeaponCanFire() && !this.shipState.combatAIControl && (flag || flag2 || flag3))
				{
					this.alertWeaponNoTarget = true;
					break;
				}
			}
			if (!this.alertWeaponNoTarget)
			{
				array = this.hullWeaponComponents;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].currentFireMode is FocusFireMode && this.shipState.AnyOffensiveWeaponCanFire() && !this.shipState.combatAIControl && (flag || flag2 || flag3))
					{
						this.alertWeaponNoTarget = true;
					}
				}
			}
			if (this.shipState.canSuicide)
			{
				this.alertWeaponNoTarget = this.alertWeaponNoTarget && this.shipState.canSuicide;
			}
			this.UpdateAlerts();
		}

		// Token: 0x06006281 RID: 25217 RVA: 0x002DE814 File Offset: 0x002DCA14
		private void UpdateWeaponOperationalStatus()
		{
			bool flag = false;
			bool flag2 = true;
			this.alertWeaponNoAmmo = false;
			StringBuilder stringBuilder = new StringBuilder().AppendLine();
			StringBuilder stringBuilder2 = new StringBuilder().AppendLine();
			foreach (ModuleDataEntry moduleDataEntry in this.shipState.AllWeaponModuleData())
			{
				if (!this.shipState.WeaponHasAmmo(moduleDataEntry))
				{
					this.alertWeaponNoAmmo = true;
					stringBuilder2.AppendLine(moduleDataEntry.weaponTemplate.displayName);
				}
				if (this.shipState.WeaponDestroyed(moduleDataEntry))
				{
					flag2 = false;
					stringBuilder.AppendLine(moduleDataEntry.weaponTemplate.displayName);
				}
				else if (this.shipState.WeaponIsOperable(moduleDataEntry))
				{
					flag = true;
				}
			}
			StringBuilder stringBuilder3 = new StringBuilder();
			if (this.shipState.SystemDestroyed(ShipSystem.FireControl))
			{
				stringBuilder3.Append(Loc.T("UI.SpaceCombat.Offline"));
			}
			else if (this.shipState.SystemDamaged(ShipSystem.FireControl))
			{
				stringBuilder3.Append(Loc.T("UI.SpaceCombat.Damaged"));
			}
			else
			{
				stringBuilder3.Append(Loc.T("UI.SpaceCombat.Online"));
			}
			if (flag2 && !this.shipState.SystemDamaged(ShipSystem.FireControl))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_comp_A", this.weaponStatus_Icon);
				this.weaponStatusTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.WeaponStatus.Good"));
			}
			else if ((flag && !flag2) || (flag && this.shipState.SystemDamagedButNotDestroyed(ShipSystem.FireControl)))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_comp_B", this.weaponStatus_Icon);
				this.weaponStatusTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.WeaponStatus.Damaged", new object[]
				{
					stringBuilder.ToString(),
					stringBuilder3.ToString()
				}));
			}
			else
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_comp_C", this.weaponStatus_Icon);
				this.weaponStatusTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.WeaponStatus.Critical", new object[]
				{
					stringBuilder.ToString(),
					stringBuilder3.ToString()
				}));
			}
			if (this.alertWeaponNoAmmo)
			{
				this.warningNoAmmoTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.EmptyMagazine", new object[] { stringBuilder2.ToString() }));
			}
			this.UpdateAlerts();
		}

		// Token: 0x06006282 RID: 25218 RVA: 0x002DEA6C File Offset: 0x002DCC6C
		private void UpdateCriticalShipSystemsStatus()
		{
			if (this.shipState.SystemDestroyed(ShipSystem.Bridge) || (this.shipState.SystemDestroyed(ShipSystem.LifeSupportMain) && this.shipState.SystemDestroyed(ShipSystem.LifeSupportBackup)) || this.shipState.PartDestroyed(this.shipState.powerPlantModule))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_comp_C", this.systemStatus_Icon);
				this.systemStatusTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.ShipSystemStatus.Critical"));
				return;
			}
			if (this.shipState.SystemDestroyed(ShipSystem.LifeSupportMain) || this.shipState.SystemDestroyed(ShipSystem.LifeSupportBackup) || this.shipState.SystemDestroyed(ShipSystem.DamageControl) || this.shipState.SystemDamaged(ShipSystem.PowerCoupling) || this.shipState.PartDamaged(this.shipState.powerPlantModule))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_comp_B", this.systemStatus_Icon);
				this.systemStatusTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.ShipSystemStatus.Damaged"));
				return;
			}
			GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_comp_A", this.systemStatus_Icon);
			this.systemStatusTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.ShipSystemStatus.Good"));
		}

		// Token: 0x06006283 RID: 25219 RVA: 0x002DEBA0 File Offset: 0x002DCDA0
		private void UpdateDamConStatus(bool rotationDisabled = false)
		{
			if (this.shipState.SystemDestroyed(ShipSystem.DamageControl))
			{
				this.damConStatus_Icon.enabled = true;
				this.damConStatus_Icon.color = this.damConRed;
				this.damConTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.DamConStatus.Critical"));
				this.damConDisabled_Icon.enabled = false;
				return;
			}
			if (this.shipState.SystemDamaged(ShipSystem.DamageControl))
			{
				this.damConStatus_Icon.enabled = true;
				this.damConStatus_Icon.color = this.damConYellow;
				if (rotationDisabled)
				{
					this.damConTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.DamConStatus.DamagedAndDisabled"));
					this.damConDisabled_Icon.enabled = true;
					return;
				}
				this.damConTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.DamConStatus.Damaged"));
				this.damConDisabled_Icon.enabled = false;
				return;
			}
			else
			{
				if (rotationDisabled)
				{
					this.damConStatus_Icon.enabled = true;
					this.damConStatus_Icon.color = Color.white;
					this.damConTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.DamConStatus.Disabled"));
					this.damConDisabled_Icon.enabled = true;
					return;
				}
				this.damConStatus_Icon.enabled = false;
				this.damConDisabled_Icon.enabled = false;
				return;
			}
		}

		// Token: 0x06006284 RID: 25220 RVA: 0x002DECE5 File Offset: 0x002DCEE5
		private void UpdateShipThrustStatus()
		{
			this.SetDeltaVValue();
			if (!this.shipState.CanSetWaypoints() || this.shipState.currentDeltaV_kps <= 0f)
			{
				this.alertShipNoThrust = true;
			}
			else
			{
				this.alertShipNoThrust = false;
			}
			this.UpdateAlerts();
		}

		// Token: 0x06006285 RID: 25221 RVA: 0x002DED24 File Offset: 0x002DCF24
		private void UpdateShipRotationStatus()
		{
			if (this.shipState.SystemDestroyed(ShipSystem.VectorThrusters) || this.shipState.PartDestroyed(this.shipState.powerPlantModule))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_comp_C", this.rotationStatus_Icon);
				this.rotationStatusTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.RotationStatus.Critical"));
			}
			else if (this.shipState.SystemDamaged(ShipSystem.VectorThrusters) || this.shipState.PartDamaged(this.shipState.powerPlantModule))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_comp_B", this.rotationStatus_Icon);
				this.rotationStatusTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.RotationStatus.Damaged"));
			}
			else
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_comp_A", this.rotationStatus_Icon);
				this.rotationStatusTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.RotationStatus.Good"));
			}
			this.UpdateAlerts();
		}

		// Token: 0x06006286 RID: 25222 RVA: 0x002DEE1C File Offset: 0x002DD01C
		private void UpdateHeatStatus()
		{
			SpaceCombatCanvasController.SetHeatIcon(this.shipState, this.heatImage, this.coolingImage);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Loc.T("UI.Objectives.FleetScreenCanvas.DesignDataShipHeatSink.Name"));
			stringBuilder.Append(string.Format(": {0}/{1} GJ", TIUtilities.FormatSmallNumber(this.shipState.accumulatedHeat_GJ, 1, 0, true, false), TIUtilities.FormatSmallNumber(this.shipState.currentHeatSinkCapacity_GJ, 1, 0, true, false)));
			if (this.coolingImage.enabled)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.SpaceCombat.RadiatorStatus.Cooling"));
			}
			else
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.SpaceCombat.RadiatorStatus.Heating"));
			}
			this.heatTooltip.SetText("BodyText", stringBuilder.ToString());
		}

		// Token: 0x06006287 RID: 25223 RVA: 0x002DEEE4 File Offset: 0x002DD0E4
		private void UpdateAlerts()
		{
			if (this.alertWeaponNoAmmo)
			{
				this.warningIcon_None.enabled = true;
			}
			else
			{
				this.warningIcon_None.enabled = false;
			}
			if (this.alertWeaponNoTarget)
			{
				this.warningIcon_Warn.enabled = true;
				this.warningWarnTooltip.SetDelegate("BodyText", () => Loc.T("UI.SpaceCombat.Warning.WeaponNoTarget"));
			}
			else
			{
				this.warningIcon_Warn.enabled = false;
			}
			if (this.alertShipNoThrust)
			{
				if (!this.warningIcon_Alert.enabled)
				{
					Mood.TriggerEvent(Mood.Event.SDKL_AlertEdgesRed);
				}
				this.warningIcon_Alert.enabled = true;
				this.warningAlertTooltip.SetDelegate("BodyText", () => Loc.T("UI.SpaceCombat.Warning.ShipNoThrust"));
			}
			else if (this.alertShipAvoiding)
			{
				this.warningIcon_Alert.enabled = true;
				this.warningAlertTooltip.SetDelegate("BodyText", () => Loc.T("UI.SpaceCombat.Warning.Avoidance"));
			}
			else
			{
				this.warningIcon_Alert.enabled = false;
			}
			bool flag = this.shipState.combatPrimaryTarget == null;
			bool flag2 = false;
			bool flag3 = false;
			if (!flag)
			{
				if (this.shipState.combatPrimaryTarget.GetTargetableState().ref_ship != null)
				{
					flag2 = this.shipState.combatPrimaryTarget.GetTargetableState().ref_ship.ShipDestroyed();
				}
				else if (this.shipState.combatPrimaryTarget.GetTargetableState().ref_habModule != null)
				{
					flag3 = this.shipState.combatPrimaryTarget.GetTargetableState().ref_habModule.destroyed;
				}
			}
			if (flag || flag2 || flag3)
			{
				this.targetingImage.enabled = false;
				this.targetingTooltip.SetText("BodyText", "");
				return;
			}
			TIGameState targetableState = this.shipState.combatPrimaryTarget.GetTargetableState();
			if (targetableState.isHabModuleState)
			{
				TIHabModuleState tihabModuleState = targetableState as TIHabModuleState;
				this.targetingTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.ShipTarget", new object[] { tihabModuleState.displayName }));
			}
			else
			{
				TISpaceShipState tispaceShipState = targetableState as TISpaceShipState;
				this.targetingTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.ShipTarget", new object[] { tispaceShipState.displayName }));
			}
			this.targetingImage.enabled = true;
		}

		// Token: 0x06006288 RID: 25224 RVA: 0x002DF145 File Offset: 0x002DD345
		public void OnShipSystemDamaged(ShipSystemDamageChange e)
		{
			this.UpdateShipRotationStatus();
			this.UpdateShipThrustStatus();
			this.UpdateWeaponOperationalStatus();
			this.UpdateCriticalShipSystemsStatus();
			this.UpdateHeatStatus();
			this.UpdateDamConStatus(false);
		}

		// Token: 0x06006289 RID: 25225 RVA: 0x002DF16C File Offset: 0x002DD36C
		private void OnShipPartDamaged(ShipPartDamageChange e)
		{
			if (e.partData.moduleTemplate is TIDriveTemplate)
			{
				this.UpdateShipThrustStatus();
			}
			if (e.partData.moduleTemplate is TIPowerPlantTemplate)
			{
				this.UpdateShipThrustStatus();
				this.UpdateShipRotationStatus();
				this.UpdateCriticalShipSystemsStatus();
			}
			if (e.partData.moduleTemplate is TIRadiatorTemplate || e.partData.moduleTemplate is TIHeatSinkTemplate)
			{
				this.UpdateHeatStatus();
			}
			if (e.partData.moduleTemplate is TIShipWeaponTemplate)
			{
				this.UpdateWeaponOperationalStatus();
			}
			if (e.partData.moduleTemplate is TIBatteryTemplate)
			{
				this.UpdatePowerSystemStatus();
			}
		}

		// Token: 0x0600628A RID: 25226 RVA: 0x002DF20F File Offset: 0x002DD40F
		public void OnShipWeaponModeChanged(ShipWeaponModeChanged e)
		{
			this.UpdateWeaponNoTargetAlert();
		}

		// Token: 0x0600628B RID: 25227 RVA: 0x002DF217 File Offset: 0x002DD417
		public void OnShipDisengageChange(ShipDisengageChange e)
		{
		}

		// Token: 0x0600628C RID: 25228 RVA: 0x002DF219 File Offset: 0x002DD419
		public void OnShipPrimaryTargetDestroyed(ShipPrimaryTargetDestroyed e)
		{
			this.UpdateWeaponNoTargetAlert();
		}

		// Token: 0x0600628D RID: 25229 RVA: 0x002DF221 File Offset: 0x002DD421
		public void OnShipWeaponFired(ShipWeaponFired e)
		{
			this.UpdateWeaponOperationalStatus();
		}

		// Token: 0x0600628E RID: 25230 RVA: 0x002DF229 File Offset: 0x002DD429
		public void OnShipDamageControlRotationStatusChanged(ShipDamageControlRotationStatusChanged e)
		{
			this.UpdateDamConStatus(!e.damageControlEnabled);
		}

		// Token: 0x0600628F RID: 25231 RVA: 0x002DF23C File Offset: 0x002DD43C
		public void OnClickListItem()
		{
			if (!TIGameState.Valid(this.shipState) || this == null || base.gameObject == null)
			{
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CombatFriendlyShipSelect", false, false);
			GameControl.eventManager.TriggerEvent(new CombatTargetedableStateSelected(base.combatantController.GetCombatantState(), false, false), null, Array.Empty<object>());
			if (base.combatantController.GetCombatantType() == IDamageableType.Ship)
			{
				ShipModelController modelController = base.combatantController.ref_shipController.ModelController;
				if (!base.combatantController.UIController().maintainAnimation || !modelController.selectionAnimating)
				{
					base.combatantController.ref_shipController.visualizationController.UIController.UIcanvas.enabled = false;
				}
			}
		}

		// Token: 0x06006290 RID: 25232 RVA: 0x002DF2F4 File Offset: 0x002DD4F4
		public override void OnDoubleClick()
		{
			this.spaceCombat.combatCamera.LookAtCombatant(base.combatantController);
		}

		// Token: 0x06006291 RID: 25233 RVA: 0x002DF30C File Offset: 0x002DD50C
		private void OnHeatChange(ShipHeatChange e)
		{
			this.UpdateHeatStatus();
		}

		// Token: 0x06006292 RID: 25234 RVA: 0x002DF314 File Offset: 0x002DD514
		public void OnAIControlChanged(ShipAIControlChange e)
		{
			this.SetAIControl(e.AIInControl);
			this.UpdateWeaponNoTargetAlert();
		}

		// Token: 0x06006293 RID: 25235 RVA: 0x002DF328 File Offset: 0x002DD528
		public void SetAIControl(bool AIControlled)
		{
			this.AIControlIcon.enabled = AIControlled;
		}

		// Token: 0x06006294 RID: 25236 RVA: 0x002DF336 File Offset: 0x002DD536
		public void OnShipDeltaVChange(ShipDeltaVChange e)
		{
			this.UpdateShipThrustStatus();
		}

		// Token: 0x06006295 RID: 25237 RVA: 0x002DF340 File Offset: 0x002DD540
		public void SetDeltaVValue()
		{
			float num = this.shipState.AvailableDeltaVForCombat_kps();
			string text = TIUtilities.FormatBigOrSmallNumber(num, 1, 1, 0, false, false);
			this.deltaVValue.SetText(Loc.T("UI.SpaceCombat.DeltaVCap", new object[]
			{
				(num <= 0f) ? TIUtilities.RedLine(text) : text,
				TIUtilities.FormatBigOrSmallNumber(base.combatantController.combatMgr.combatState.maxDeltaVAvailableForCombat_kps[this.shipState], 1, 7, 0, false, false)
			}));
			if (this.shipState.AvailableDeltaVForCombat_kps() / base.combatantController.combatMgr.combatState.maxDeltaVAvailableForCombat_kps[this.shipState] <= 0.05f)
			{
				this.deltaVValue.SetText(TIUtilities.RedLine(this.deltaVValue.text));
				return;
			}
			if (this.shipState.AvailableDeltaVForCombat_kps() / base.combatantController.combatMgr.combatState.maxDeltaVAvailableForCombat_kps[this.shipState] <= 0.25f)
			{
				this.deltaVValue.SetText(TIUtilities.YellowLine(this.deltaVValue.text));
			}
		}

		// Token: 0x06006296 RID: 25238 RVA: 0x002DF45E File Offset: 0x002DD65E
		public void OnShipPowerStorageChange(ShipPowerSystemsChargeChange e)
		{
			this.UpdatePowerSystemStatus();
		}

		// Token: 0x06006297 RID: 25239 RVA: 0x002DF468 File Offset: 0x002DD668
		public void UpdatePowerSystemStatus()
		{
			float availablePowerFraction = this.shipState.availablePowerFraction;
			this.batteryWarningIcon.enabled = availablePowerFraction <= 0.3f;
			if (availablePowerFraction <= 0f)
			{
				this.batteryWarningIcon.color = this.batteryColorDestroyed;
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_battery_destroyed", this.batteryWarningIcon);
				return;
			}
			if (availablePowerFraction <= 0.1f)
			{
				this.batteryWarningIcon.color = this.batteryColorRed;
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_battery_crit", this.batteryWarningIcon);
				return;
			}
			if (availablePowerFraction <= 0.3f)
			{
				this.batteryWarningIcon.color = this.batteryColorYellow;
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_battery_low", this.batteryWarningIcon);
				return;
			}
			this.batteryWarningIcon.color = Color.white;
			GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_battery", this.batteryWarningIcon);
		}

		// Token: 0x06006298 RID: 25240 RVA: 0x002DF558 File Offset: 0x002DD758
		private void OnShipCommandExecuted(ShipCommandExecuted e)
		{
			if (e.command is TIShipManeuverCommandTemplate || e.command is RammingSpeedCommand || e.command is CancelRammingSpeedCommand || e.command is DisengageCommand || e.command is CancelDisengageCommand)
			{
				SpaceCombatCanvasController.UpdateManeuverList(this.shipState, base.combatantController.ref_shipController, this.maneuverList);
			}
			if (e.command is SelectTargetCommand || e.command is ClearTargetCommand || e.command is RammingSpeedCommand || e.command is CancelRammingSpeedCommand)
			{
				this.UpdateWeaponNoTargetAlert();
			}
		}

		// Token: 0x06006299 RID: 25241 RVA: 0x002DF5FC File Offset: 0x002DD7FC
		private void OnCombatManenuverCompleted(CombatManeuverComplete e)
		{
			SpaceCombatCanvasController.UpdateManeuverList(this.shipState, base.combatantController.ref_shipController, this.maneuverList);
		}

		// Token: 0x0600629A RID: 25242 RVA: 0x002DF61C File Offset: 0x002DD81C
		private void OnCollisionAvoidanceActivated(CombatCollisionAvoidanceStatusChange e)
		{
			SpaceCombatCanvasController.UpdateManeuverList(this.shipState, base.combatantController.ref_shipController, this.maneuverList);
			bool flag = this.alertShipAvoiding;
			this.alertShipAvoiding = base.combatantController.ref_shipController.InCollisionAvoidanceManeuver;
			if (flag != this.alertShipAvoiding)
			{
				this.UpdateAlerts();
			}
		}

		// Token: 0x0600629B RID: 25243 RVA: 0x002DF66F File Offset: 0x002DD86F
		public void SetGroupSelected(bool value)
		{
			if (value)
			{
				this.frameImage.sprite = this.groupSelectedFrameImage;
				return;
			}
			this.frameImage.sprite = this.defaultFrameImage;
		}

		// Token: 0x0600629C RID: 25244 RVA: 0x002DF698 File Offset: 0x002DD898
		private void SetGroupMembershipString()
		{
			if (base.combatantController.ref_shipController.controlGroups.Count > 0)
			{
				this.groupMembershipString.SetText(base.combatantController.ref_shipController.GetGroupMembershipString());
				this.groupMembershipString.enabled = true;
				return;
			}
			this.groupMembershipString.SetText("");
			this.groupMembershipString.enabled = false;
		}

		// Token: 0x0600629D RID: 25245 RVA: 0x002DF701 File Offset: 0x002DD901
		private void OnUpdateGroupMembershipString(CombatShipGroupChange e)
		{
			this.SetGroupMembershipString();
		}

		// Token: 0x0600629E RID: 25246 RVA: 0x002DF709 File Offset: 0x002DD909
		public void SetPrimarySelected(bool value)
		{
			this.selectedHighlight.enabled = value;
		}

		// Token: 0x0600629F RID: 25247 RVA: 0x002DF718 File Offset: 0x002DD918
		private void RemoveListeners()
		{
			GameControl.eventManager.RemoveListener<ShipHeatChange>(new EventManager.EventDelegate<ShipHeatChange>(this.OnHeatChange), null);
			GameControl.eventManager.RemoveListener<ShipAIControlChange>(new EventManager.EventDelegate<ShipAIControlChange>(this.OnAIControlChanged), null);
			GameControl.eventManager.RemoveListener<ShipArmorFacingStruckInCombat>(new EventManager.EventDelegate<ShipArmorFacingStruckInCombat>(base.OnArmorHit), null);
			GameControl.eventManager.RemoveListener<ShipCommandExecuted>(new EventManager.EventDelegate<ShipCommandExecuted>(this.OnShipCommandExecuted), null);
			GameControl.eventManager.RemoveListener<CombatManeuverComplete>(new EventManager.EventDelegate<CombatManeuverComplete>(this.OnCombatManenuverCompleted), null);
			GameControl.eventManager.RemoveListener<CombatCollisionAvoidanceStatusChange>(new EventManager.EventDelegate<CombatCollisionAvoidanceStatusChange>(this.OnCollisionAvoidanceActivated), null);
			GameControl.eventManager.RemoveListener<ShipDeltaVChange>(new EventManager.EventDelegate<ShipDeltaVChange>(this.OnShipDeltaVChange), null);
			GameControl.eventManager.RemoveListener<ShipPowerSystemsChargeChange>(new EventManager.EventDelegate<ShipPowerSystemsChargeChange>(this.OnShipPowerStorageChange), null);
			GameControl.eventManager.RemoveListener<ShipWeaponFired>(new EventManager.EventDelegate<ShipWeaponFired>(this.OnShipWeaponFired), null);
			GameControl.eventManager.RemoveListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.OnShipSystemDamaged), null);
			GameControl.eventManager.RemoveListener<ShipPartDamageChange>(new EventManager.EventDelegate<ShipPartDamageChange>(this.OnShipPartDamaged), null);
			GameControl.eventManager.RemoveListener<ShipWeaponModeChanged>(new EventManager.EventDelegate<ShipWeaponModeChanged>(this.OnShipWeaponModeChanged), null);
			GameControl.eventManager.RemoveListener<ShipDisengageChange>(new EventManager.EventDelegate<ShipDisengageChange>(this.OnShipDisengageChange), null);
			GameControl.eventManager.RemoveListener<ShipPrimaryTargetDestroyed>(new EventManager.EventDelegate<ShipPrimaryTargetDestroyed>(this.OnShipPrimaryTargetDestroyed), null);
			GameControl.eventManager.RemoveListener<ShipDamageControlRotationStatusChanged>(new EventManager.EventDelegate<ShipDamageControlRotationStatusChanged>(this.OnShipDamageControlRotationStatusChanged), null);
			GameControl.eventManager.RemoveListener<CombatShipGroupChange>(new EventManager.EventDelegate<CombatShipGroupChange>(this.OnUpdateGroupMembershipString), null);
		}

		// Token: 0x060062A0 RID: 25248 RVA: 0x002DF895 File Offset: 0x002DDA95
		public override void OnDisable()
		{
			this.RemoveListeners();
			base.OnDisable();
		}

		// Token: 0x060062A1 RID: 25249 RVA: 0x002DF8A3 File Offset: 0x002DDAA3
		public override void OnDestroy()
		{
			this.RemoveListeners();
			base.OnDestroy();
		}

		// Token: 0x04004536 RID: 17718
		public Image targetingImage;

		// Token: 0x04004537 RID: 17719
		public Image heatImage;

		// Token: 0x04004538 RID: 17720
		public Image coolingImage;

		// Token: 0x04004539 RID: 17721
		public Image AIControlIcon;

		// Token: 0x0400453A RID: 17722
		public Image DVStaticImage;

		// Token: 0x0400453B RID: 17723
		public Image warningIcon_None;

		// Token: 0x0400453C RID: 17724
		public Image warningIcon_Warn;

		// Token: 0x0400453D RID: 17725
		public Image warningIcon_Alert;

		// Token: 0x0400453E RID: 17726
		public Image rotationStatus_Icon;

		// Token: 0x0400453F RID: 17727
		public Image systemStatus_Icon;

		// Token: 0x04004540 RID: 17728
		public Image weaponStatus_Icon;

		// Token: 0x04004541 RID: 17729
		public Image damConStatus_Icon;

		// Token: 0x04004542 RID: 17730
		public Image damConDisabled_Icon;

		// Token: 0x04004543 RID: 17731
		public Image selectedHighlight;

		// Token: 0x04004544 RID: 17732
		public Sprite defaultFrameImage;

		// Token: 0x04004545 RID: 17733
		public Sprite groupSelectedFrameImage;

		// Token: 0x04004546 RID: 17734
		public TooltipTrigger warningNoAmmoTooltip;

		// Token: 0x04004547 RID: 17735
		public TooltipTrigger warningWarnTooltip;

		// Token: 0x04004548 RID: 17736
		public TooltipTrigger warningAlertTooltip;

		// Token: 0x04004549 RID: 17737
		public TooltipTrigger rotationStatusTooltip;

		// Token: 0x0400454A RID: 17738
		public TooltipTrigger systemStatusTooltip;

		// Token: 0x0400454B RID: 17739
		public TooltipTrigger weaponStatusTooltip;

		// Token: 0x0400454C RID: 17740
		public TooltipTrigger targetingTooltip;

		// Token: 0x0400454D RID: 17741
		public TooltipTrigger damConTooltip;

		// Token: 0x0400454E RID: 17742
		public TooltipTrigger heatTooltip;

		// Token: 0x0400454F RID: 17743
		public TMP_Text deltaVValue;

		// Token: 0x04004550 RID: 17744
		public ListManagerBase maneuverList;

		// Token: 0x04004551 RID: 17745
		public const float ySize = 106f;

		// Token: 0x04004552 RID: 17746
		public Image batteryWarningIcon;

		// Token: 0x04004553 RID: 17747
		private IWeapon[] noseWeaponComponents;

		// Token: 0x04004554 RID: 17748
		private IWeapon[] hullWeaponComponents;

		// Token: 0x04004555 RID: 17749
		public TMP_Text groupMembershipString;

		// Token: 0x04004556 RID: 17750
		private bool alertWeaponNoAmmo;

		// Token: 0x04004557 RID: 17751
		private bool alertWeaponNoTarget;

		// Token: 0x04004558 RID: 17752
		private bool alertShipNoThrust;

		// Token: 0x04004559 RID: 17753
		private bool alertShipAvoiding;

		// Token: 0x0400455A RID: 17754
		private bool alertShipDisengaging;

		// Token: 0x0400455B RID: 17755
		private Color32 batteryColorDestroyed = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);

		// Token: 0x0400455C RID: 17756
		private Color32 batteryColorRed = new Color32(byte.MaxValue, 194, 194, byte.MaxValue);

		// Token: 0x0400455D RID: 17757
		private Color32 batteryColorYellow = new Color32(236, 236, 0, byte.MaxValue);

		// Token: 0x0400455E RID: 17758
		private Color32 damConYellow = new Color32(byte.MaxValue, 199, 0, byte.MaxValue);

		// Token: 0x0400455F RID: 17759
		private Color32 damConRed = new Color32(byte.MaxValue, 62, 33, byte.MaxValue);
	}
}
