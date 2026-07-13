using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Ship;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.SpaceCombat.UI
{
	// Token: 0x020009FE RID: 2558
	public class ShipWeaponUIController : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x060062A3 RID: 25251 RVA: 0x002DF94C File Offset: 0x002DDB4C
		private TIShipWeaponTemplate weaponTemplate
		{
			get
			{
				return this.weapon.weaponTemplate;
			}
		}

		// Token: 0x060062A4 RID: 25252 RVA: 0x002DF95C File Offset: 0x002DDB5C
		public void Initialize(Weapon weapon, SpaceCombatCanvasController controller)
		{
			this.weapon = weapon;
			this.controller = controller;
			this.ship = weapon.combatant.WeaponCarrierState as TISpaceShipState;
			GameControl.assetLoader.LoadAssetForImageAssignment(this.weaponTemplate.combatIconResource, this.weaponIcon);
			this.weaponName.SetText(this.weaponTemplate.displayName);
			this.energyUsagePanel.SetActive(!weapon.weaponTemplate.selfPowered);
			this.ammoPanel.SetActive(weapon.weaponTemplate.hasMagazine());
			if (this.weaponTemplate.ref_projectileWeapon != null)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(this.weaponTemplate.ref_projectileWeapon.ammoIconPath, this.ammoIcon);
			}
			this.tooltip.SetDelegate("BodyText", new ParameterizedTextField.BuildStringOnTooltipHover(this.UpdateTooltip));
			if (!this._addedCombatSecondListener)
			{
				GameControl.eventManager.AddListener<CombatSecond>(new EventManager.EventDelegate<CombatSecond>(this.UpdateStatus), null, null, true, false);
				this._addedCombatSecondListener = true;
			}
			this.SetGridItem();
			foreach (CombatShipController combatShipController in GameControl.spaceCombat.ships)
			{
				if (combatShipController.ShipState == this.ship)
				{
					this.shipUIController = combatShipController.visualizationController.UIController;
					this.cShipController = combatShipController;
				}
			}
			this._showingBollixed = false;
		}

		// Token: 0x060062A5 RID: 25253 RVA: 0x002DFADC File Offset: 0x002DDCDC
		public void UpdateGridItem()
		{
			this.UpdateAmmoText();
			this.UpdateStatus();
			this.UpdateFireMode();
		}

		// Token: 0x060062A6 RID: 25254 RVA: 0x002DFAF0 File Offset: 0x002DDCF0
		public void UpdateAmmoText()
		{
			if (this.weapon.weaponTemplate.hasMagazine())
			{
				this.ammo.SetText(this.ship.ammo[this.weapon.weaponData].ToString());
			}
		}

		// Token: 0x060062A7 RID: 25255 RVA: 0x002DFB3D File Offset: 0x002DDD3D
		public void UpdateStatus(CombatSecond e)
		{
			this.UpdateStatus();
		}

		// Token: 0x060062A8 RID: 25256 RVA: 0x002DFB48 File Offset: 0x002DDD48
		public void UpdateStatus()
		{
			if (this == null || base.gameObject == null || this.button == null || this.primaryFrame == null)
			{
				return;
			}
			if (this.ship.WeaponDamaged(this.weapon.weaponData) || !this.ship.FireControlActive())
			{
				this._weaponWasDamaged = true;
				this.primaryFrame.color = Color.red;
				this.button.interactable = false;
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spaceCombat/BUT_mode_idle", this.weaponStatusIcon);
			}
			else if (!this.ship.WeaponIsOperable(this.weapon.weaponData))
			{
				this.primaryFrame.color = new Color(1f, 0.647f, 0f);
				this.button.interactable = !this.ship.combatAIControl;
			}
			else if (this.weapon.OnCooldown(this.controller.gameTime.currentTime.ExportTime()))
			{
				if (this.weapon.bollixed)
				{
					this.primaryFrame.color = Color.blue;
					if (!this._showingBollixed)
					{
						GameControl.assetLoader.LoadAssetForImageAssignment("ui_spaceCombat/ICO_weaponBollixed", this.weaponIcon);
						this._showingBollixed = true;
					}
				}
				else
				{
					this.primaryFrame.color = Color.yellow;
				}
				this.button.interactable = !this.ship.combatAIControl;
			}
			else
			{
				this.primaryFrame.color = Color.white;
				this.button.interactable = !this.ship.combatAIControl;
				if (this._weaponWasDamaged)
				{
					this.UpdateFireMode();
					this._weaponWasDamaged = false;
				}
				if (this._showingBollixed)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(this.weaponTemplate.combatIconResource, this.weaponIcon);
					this._showingBollixed = false;
				}
			}
			if ((float)TIFrameCounter.FrameCount - this.lastStatusUpdate > 120f)
			{
				this.tooltip.ForceRefreshTooltipIfOpen();
				this.lastStatusUpdate = (float)TIFrameCounter.FrameCount;
			}
		}

		// Token: 0x060062A9 RID: 25257 RVA: 0x002DFD64 File Offset: 0x002DDF64
		public void UpdateFireMode()
		{
			if (!(this.weaponStatusIcon != null) || !(this.ship != null))
			{
				this.weaponModeText.SetText("");
				return;
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(this.weapon.currentFireMode.iconPath, this.weaponStatusIcon);
			if (this.weapon.bollixed)
			{
				this.weaponModeText.SetText(Loc.T("UI.SpaceCombat.Jammed"));
				return;
			}
			if (this.ship.WeaponDamaged(this.weapon.weaponData))
			{
				this.weaponModeText.SetText(Loc.T("UI.SpaceCombat.Damaged"));
				return;
			}
			if (!this.ship.FireControlActive() || !this.ship.WeaponHasPower(this.weapon.weaponData))
			{
				this.weaponModeText.SetText(Loc.T("UI.SpaceCombat.Offline"));
				return;
			}
			this.weaponModeText.SetText(this.weapon.currentFireMode.displayName);
		}

		// Token: 0x060062AA RID: 25258 RVA: 0x002DFE6C File Offset: 0x002DE06C
		private string UpdateTooltip()
		{
			StringBuilder stringBuilder = new StringBuilder(this.weapon.weaponTemplate.displayName).AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append(this.weapon.weaponTemplate.SpecificDescriptionData());
			stringBuilder.AppendLine(this.weapon.weaponTemplate.GetLocalizedTargetingRange());
			if (this.weapon.weaponTemplate.defenseMode)
			{
				stringBuilder.AppendLine(this.weapon.weaponTemplate.GetLocalizedDefenseTargetingRange(this.ship.template));
			}
			if (this.weapon.weaponTemplate.hasMagazine())
			{
				stringBuilder.AppendLine(this.weapon.weaponTemplate.GetLocalizedMagazineMaxAmmoCount(this.ship.template));
			}
			if (this.weapon.weaponTemplate.EnergyUsage_GJ(0f) > 0f)
			{
				stringBuilder.AppendLine(this.weapon.weaponTemplate.GetLocalizedEnergyUsage());
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(this.weapon.currentFireMode.displayName);
			stringBuilder.AppendLine(this.weapon.currentFireMode.description);
			if (!this.ship.FireControlActive())
			{
				stringBuilder.AppendLine(TIUtilities.RedLine(Loc.T("UI.SpaceCombat.Weapon.FireControlDamage")));
			}
			else if (this.ship.WeaponDamaged(this.weapon.weaponData))
			{
				stringBuilder.AppendLine(TIUtilities.RedLine(Loc.T("UI.SpaceCombat.Weapon.Damaged")));
			}
			else if (!this.ship.WeaponHasAmmo(this.weapon.weaponData))
			{
				stringBuilder.AppendLine(TIUtilities.RedLine(Loc.T("UI.SpaceCombat.Weapon.NoAmmo")));
			}
			else if (!this.ship.WeaponHasPower(this.weapon.weaponData))
			{
				stringBuilder.AppendLine(TIUtilities.RedLine(Loc.T("UI.SpaceCombat.Weapon.NoPower")));
			}
			else if (this.ship.WeaponFireExceedsHeatCapacity(this.weapon.weaponData))
			{
				stringBuilder.AppendLine(TIUtilities.RedLine(Loc.T("UI.SpaceCombat.Weapon.HeatProblem")));
			}
			else if (this.weapon.OnCooldown(this.controller.gameTime.currentTime.ExportTime()))
			{
				if (this.weapon.bollixed)
				{
					stringBuilder.AppendLine(TIUtilities.HighlightLine(Loc.T("UI.SpaceCombat.Weapon.Bollixed")));
				}
				else
				{
					stringBuilder.AppendLine(TIUtilities.HighlightLine(Loc.T("UI.SpaceCombat.Weapon.Cooldown")));
				}
			}
			stringBuilder.Append(TIUtilities.InlineMouseClickStr(0)).Append(TIUtilities.InlineMouseClickStr(1)).Append(Loc.T("UI.SpaceCombat.WeaponManager"))
				.AppendLine();
			stringBuilder.Append(TIUtilities.InlineKeyboardModifierStr(KeyCode.LeftShift)).Append(Loc.T("UI.SpaceCombat.WeaponManagerShift")).AppendLine();
			if (this.controller.groupSelectedFriendlyShips.Count > 1)
			{
				stringBuilder.Append(TIUtilities.InlineKeyboardModifierStr(KeyCode.LeftControl)).Append(TIUtilities.InlineKeyboardModifierStr(KeyCode.LeftShift)).Append(Loc.T("UI.SpaceCombat.WeaponManagerControlShift"))
					.AppendLine();
			}
			stringBuilder.Append(TIUtilities.InlineKeyboardModifierStr(KeyCode.LeftAlt)).Append(Loc.T("UI.SpaceCombat.WeaponManagerAlt")).AppendLine();
			stringBuilder.Append(TIUtilities.InlineKeyboardModifierStr(KeyCode.LeftControl)).Append(TIUtilities.InlineKeyboardModifierStr(KeyCode.LeftAlt)).Append(Loc.T("UI.SpaceCombat.WeaponManagerControlAlt"))
				.AppendLine();
			stringBuilder.Append(TIUtilities.InlineKeyboardModifierStr(KeyCode.LeftControl)).Append(Loc.T("UI.SpaceCombat.WeaponManagerControl")).AppendLine();
			return stringBuilder.ToString();
		}

		// Token: 0x060062AB RID: 25259 RVA: 0x002E0203 File Offset: 0x002DE403
		public void SetGridItem()
		{
			this.UpdateFireMode();
			this.UpdateStatus();
			this.UpdateAmmoText();
		}

		// Token: 0x060062AC RID: 25260 RVA: 0x002E0218 File Offset: 0x002DE418
		private ShipWeaponUIController.ChangeWeaponClickMode CheckKeysDownForBatchChange(out SpaceCombatCanvasController.ChangeCommandScopeMode mode)
		{
			bool isShiftKeyDown = TIInputManager.IsShiftKeyDown;
			bool isControlKeyDown = TIInputManager.IsControlKeyDown;
			bool isAltKeyDown = TIInputManager.IsAltKeyDown;
			if (isControlKeyDown)
			{
				if (isShiftKeyDown && !isAltKeyDown)
				{
					mode = SpaceCombatCanvasController.ChangeCommandScopeMode.AllShipsInGroup;
					return ShipWeaponUIController.ChangeWeaponClickMode.AllWeaponsOfTypeOnShipsInGroup;
				}
				if (isAltKeyDown)
				{
					mode = SpaceCombatCanvasController.ChangeCommandScopeMode.AllShipsOfClass;
					return ShipWeaponUIController.ChangeWeaponClickMode.AllWeaponsOfTypeOnShipsInClass;
				}
				mode = SpaceCombatCanvasController.ChangeCommandScopeMode.AllShipsInFleet;
				return ShipWeaponUIController.ChangeWeaponClickMode.AllWeaponsOfTypeOnShipsInFleet;
			}
			else
			{
				if (isShiftKeyDown && !isAltKeyDown)
				{
					mode = SpaceCombatCanvasController.ChangeCommandScopeMode.JustThisShip;
					return ShipWeaponUIController.ChangeWeaponClickMode.AllWeaponsOfTypeOnShip;
				}
				if (isAltKeyDown)
				{
					mode = SpaceCombatCanvasController.ChangeCommandScopeMode.AllShipsOfClass;
					return ShipWeaponUIController.ChangeWeaponClickMode.JustWeaponOnShipsInClass;
				}
				mode = SpaceCombatCanvasController.ChangeCommandScopeMode.JustThisShip;
				return ShipWeaponUIController.ChangeWeaponClickMode.JustThisWeapon;
			}
		}

		// Token: 0x060062AD RID: 25261 RVA: 0x002E0268 File Offset: 0x002DE468
		private void ChangeFireMode(IFireMode newFireMode)
		{
			SpaceCombatCanvasController.ChangeCommandScopeMode changeCommandScopeMode;
			ShipWeaponUIController.ChangeWeaponClickMode changeWeaponClickMode = this.CheckKeysDownForBatchChange(out changeCommandScopeMode);
			switch (changeWeaponClickMode)
			{
			case ShipWeaponUIController.ChangeWeaponClickMode.JustThisWeapon:
				this.ship.faction.playerControl.StartAction(new SetWeaponModeAction(this.ship, this.weapon, newFireMode.mode));
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CombatWeaponCycle", false, false);
				return;
			case ShipWeaponUIController.ChangeWeaponClickMode.AllWeaponsOfTypeOnShip:
				foreach (IWeapon weapon in this.cShipController.hull.IterateByClass<IWeapon>())
				{
					Weapon weapon2 = weapon as Weapon;
					if (weapon2.weaponTemplate.dataName == this.weaponTemplate.dataName)
					{
						this.ship.faction.playerControl.StartAction(new SetWeaponModeAction(this.ship, weapon2, newFireMode.mode));
					}
				}
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CombatWeaponCycle", false, false);
				return;
			case ShipWeaponUIController.ChangeWeaponClickMode.AllWeaponsOfTypeOnShipsInGroup:
			case ShipWeaponUIController.ChangeWeaponClickMode.AllWeaponsOfTypeOnShipsInClass:
			case ShipWeaponUIController.ChangeWeaponClickMode.AllWeaponsOfTypeOnShipsInFleet:
			{
				List<TISpaceShipState> batchofShips = this.controller.GetBatchofShips(this.ship, changeCommandScopeMode);
				foreach (TISpaceShipState tispaceShipState in batchofShips)
				{
					foreach (IWeapon weapon3 in this.controller.combatMgr.combatantLookup[tispaceShipState].ref_shipController.hull.IterateByClass<IWeapon>())
					{
						Weapon weapon4 = weapon3 as Weapon;
						if (weapon4.weaponTemplate.dataName == this.weaponTemplate.dataName)
						{
							this.ship.faction.playerControl.StartAction(new SetWeaponModeAction(tispaceShipState, weapon4, newFireMode.mode));
						}
					}
				}
				if (changeWeaponClickMode == ShipWeaponUIController.ChangeWeaponClickMode.AllWeaponsOfTypeOnShipsInGroup && batchofShips.Count == 0)
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
					return;
				}
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CombatWeaponCycle", false, false);
				return;
			}
			case ShipWeaponUIController.ChangeWeaponClickMode.JustWeaponOnShipsInClass:
				foreach (TISpaceShipState tispaceShipState2 in this.controller.GetBatchofShips(this.ship, changeCommandScopeMode))
				{
					IWeapon weapon5 = this.controller.combatMgr.combatantLookup[tispaceShipState2].ref_shipController.hull.IterateByClass<IWeapon>().First<IWeapon>((IWeapon x) => (x as Weapon).weaponData.slotIndex == this.weapon.weaponData.slotIndex);
					tispaceShipState2.faction.playerControl.StartAction(new SetWeaponModeAction(tispaceShipState2, weapon5 as Weapon, newFireMode.mode));
				}
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CombatWeaponCycle", false, false);
				return;
			default:
				return;
			}
		}

		// Token: 0x060062AE RID: 25262 RVA: 0x002E0540 File Offset: 0x002DE740
		public void OnButtonPressed()
		{
			int num = this.weapon.fireModes.IndexOf(this.weapon.currentFireMode);
			num++;
			if (num >= this.weapon.fireModes.Count)
			{
				num = 0;
			}
			IFireMode fireMode = this.weapon.fireModes[num];
			this.ChangeFireMode(fireMode);
			this.tooltip.ForceRefreshTooltipIfOpen();
		}

		// Token: 0x060062AF RID: 25263 RVA: 0x002E05A8 File Offset: 0x002DE7A8
		public void OnRightButtonPressed()
		{
			int num = this.weapon.fireModes.IndexOf(this.weapon.currentFireMode);
			num--;
			if (num < 0)
			{
				num = this.weapon.fireModes.Count - 1;
			}
			IFireMode fireMode = this.weapon.fireModes[num];
			this.ChangeFireMode(fireMode);
			this.tooltip.ForceRefreshTooltipIfOpen();
		}

		// Token: 0x060062B0 RID: 25264 RVA: 0x002E0610 File Offset: 0x002DE810
		public void OnPointerEnter(PointerEventData eventData)
		{
			float num = SpaceCombatManager.km_to_scale(this.weaponTemplate.targetingRange_km);
			float num2 = 1f / (100f * GameControl.spaceCombat.modelScalingFactor);
			if (this.weaponTemplate.pivotRange_deg < 180f)
			{
				float num3 = this.weaponTemplate.pivotRange_deg * 2f;
				if (this.shipUIController.weaponRangeCone != null)
				{
					this.shipUIController.weaponRangeCone.SetActive(true);
					this.shipUIController.weaponRangeCone.transform.GetChild(0).localScale = new Vector3(num * 120f * num2, num * 120f * num2, num * 120f * num2);
					if (this.shipUIController.weaponRangeCone.transform.GetChild(0).GetComponent<MeshFilter>().mesh.vertexCount == 0)
					{
						this.shipUIController.weaponRangeCone.transform.GetChild(0).GetComponent<NoseWeaponCone>().CreateCone(num3);
					}
					this.shipUIController.cone_Material.SetFloat("_MaxDistance", num);
					this.shipUIController.cone_Material.SetVector("_Target", this.cShipController.gameObject.transform.position);
				}
			}
			this.shipUIController.weaponRangeSphere.SetActive(true);
			this.shipUIController.weaponRangeSphere.transform.GetChild(0).localScale = new Vector3(num * 200f * num2, num * 200f * num2, num * 200f * num2);
			foreach (CombatShipController combatShipController in GameControl.spaceCombat.activeShips)
			{
				if (combatShipController.faction != GameControl.control.activePlayer && Vector3.Distance(combatShipController.transform.position, this.cShipController.transform.position) < num)
				{
					combatShipController.visualizationController.UIController.UIcanvas.enabled = true;
					combatShipController.visualizationController.UIController.SetShipDamageImages();
					this.reticlesToHide.Add(combatShipController.visualizationController.UIController);
				}
			}
			if (this.weaponTemplate.attackMode && this.weaponTemplate.defenseMode)
			{
				this.shipUIController.sphere_Material.SetFloat("_InnerRingIntensity", 0.15f);
				return;
			}
			this.shipUIController.sphere_Material.SetFloat("_InnerRingIntensity", 0f);
		}

		// Token: 0x060062B1 RID: 25265 RVA: 0x002E08BC File Offset: 0x002DEABC
		public void OnPointerExit(PointerEventData eventData)
		{
			this.shipUIController.weaponRangeSphere.SetActive(false);
			this.shipUIController.weaponRangeCone.SetActive(false);
			foreach (ShipUIController shipUIController in this.reticlesToHide)
			{
				if (shipUIController != null)
				{
					shipUIController.UIcanvas.enabled = false;
				}
			}
			this.reticlesToHide.Clear();
		}

		// Token: 0x060062B2 RID: 25266 RVA: 0x002E094C File Offset: 0x002DEB4C
		private void OnDestroy()
		{
			GameControl.eventManager.RemoveListener<CombatSecond>(new EventManager.EventDelegate<CombatSecond>(this.UpdateStatus), null);
			this._addedCombatSecondListener = false;
		}

		// Token: 0x04004560 RID: 17760
		public Image primaryFrame;

		// Token: 0x04004561 RID: 17761
		public Image weaponIcon;

		// Token: 0x04004562 RID: 17762
		public Image weaponStatusIcon;

		// Token: 0x04004563 RID: 17763
		public Image ammoIcon;

		// Token: 0x04004564 RID: 17764
		public TMP_Text weaponName;

		// Token: 0x04004565 RID: 17765
		public TMP_Text ammo;

		// Token: 0x04004566 RID: 17766
		public TMP_Text weaponModeText;

		// Token: 0x04004567 RID: 17767
		public TooltipTrigger tooltip;

		// Token: 0x04004568 RID: 17768
		public Button button;

		// Token: 0x04004569 RID: 17769
		public GameObject energyUsagePanel;

		// Token: 0x0400456A RID: 17770
		public GameObject ammoPanel;

		// Token: 0x0400456B RID: 17771
		private Weapon weapon;

		// Token: 0x0400456C RID: 17772
		private TISpaceShipState ship;

		// Token: 0x0400456D RID: 17773
		private SpaceCombatCanvasController controller;

		// Token: 0x0400456E RID: 17774
		private ShipUIController shipUIController;

		// Token: 0x0400456F RID: 17775
		private CombatShipController cShipController;

		// Token: 0x04004570 RID: 17776
		private List<ShipUIController> reticlesToHide = new List<ShipUIController>();

		// Token: 0x04004571 RID: 17777
		private bool _addedCombatSecondListener;

		// Token: 0x04004572 RID: 17778
		private bool _weaponWasDamaged;

		// Token: 0x04004573 RID: 17779
		private bool _showingBollixed;

		// Token: 0x04004574 RID: 17780
		private float lastStatusUpdate;

		// Token: 0x0200137B RID: 4987
		public enum ChangeWeaponClickMode
		{
			// Token: 0x04007117 RID: 28951
			JustThisWeapon,
			// Token: 0x04007118 RID: 28952
			AllWeaponsOfTypeOnShip,
			// Token: 0x04007119 RID: 28953
			AllWeaponsOfTypeOnShipsInGroup,
			// Token: 0x0400711A RID: 28954
			JustWeaponOnShipsInClass,
			// Token: 0x0400711B RID: 28955
			AllWeaponsOfTypeOnShipsInClass,
			// Token: 0x0400711C RID: 28956
			AllWeaponsOfTypeOnShipsInFleet
		}
	}
}
