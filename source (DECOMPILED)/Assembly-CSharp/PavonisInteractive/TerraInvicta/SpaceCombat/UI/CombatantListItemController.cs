using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Ship;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.SpaceCombat.UI
{
	// Token: 0x020009FB RID: 2555
	public abstract class CombatantListItemController : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x0600623F RID: 25151 RVA: 0x002DC39F File Offset: 0x002DA59F
		// (set) Token: 0x06006240 RID: 25152 RVA: 0x002DC3A7 File Offset: 0x002DA5A7
		[HideInInspector]
		public int position { get; set; }

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x06006241 RID: 25153 RVA: 0x002DC3B0 File Offset: 0x002DA5B0
		// (set) Token: 0x06006242 RID: 25154 RVA: 0x002DC3B8 File Offset: 0x002DA5B8
		[HideInInspector]
		public CombatantController combatantController { get; set; }

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x06006243 RID: 25155 RVA: 0x002DC3C1 File Offset: 0x002DA5C1
		// (set) Token: 0x06006244 RID: 25156 RVA: 0x002DC3C9 File Offset: 0x002DA5C9
		public IDamageableType combatantType { get; private set; }

		// Token: 0x06006245 RID: 25157 RVA: 0x002DC3D4 File Offset: 0x002DA5D4
		public virtual void Init(SpaceCombatCanvasController masterController, CombatantController combatantController, int position)
		{
			this.RemoveListeners();
			base.name = combatantController.name + " UI";
			this.masterController = masterController;
			this.combatantController = combatantController;
			this.spaceCombat = GameControl.spaceCombat;
			this.combatantType = ((IDamageable)combatantController).damageableType;
			this.position = position;
			this.hitReportObject.SetActive(false);
			this.radiationDamageText.gameObject.SetActive(false);
			this.radiationDamageImage.gameObject.SetActive(false);
			this.critText.gameObject.SetActive(false);
			this.critText.SetText(Loc.T("UI.SpaceCombat.Critical"));
			this.noseArmorImage.color = Color.clear;
			this.portArmorImage.color = Color.clear;
			this.starboardArmorImage.color = Color.clear;
			this.tailArmorImage.color = Color.clear;
			IDamageableType combatantType = this.combatantType;
			if (combatantType != IDamageableType.Ship)
			{
				if (combatantType == IDamageableType.StationModule)
				{
					this.habModuleState = combatantController.ref_habModuleController.habModule;
					this.noseImage.enabled = false;
					this.lateralImage.enabled = true;
					this.tailImage.enabled = false;
					this.radiatorImage.enabled = false;
					this.driveImage.enabled = false;
					this.maneuverTargetImage.enabled = false;
					this.personnelIconGrid.SetListSize<ShipPersonnelGridItemController>(0, false, false);
					this.personnelIconGrid.gameObject.SetActive(false);
					this.shipName.SetText(this.habModuleState.displayName);
					this.className.SetText(this.habModuleState.ref_hab.displayName);
					GameControl.eventManager.AddListener<HabModuleDamagedInCombat>(new EventManager.EventDelegate<HabModuleDamagedInCombat>(this.OnHabModuleHit), null, this.habModuleState, false, false);
					this.shipSummaryTip.SetDelegate("BodyText", () => this.habModuleState.GetCombatSummary());
					this.shipSummaryTip.enabled = true;
					this.shipSummaryTip.minTextWidth = 0;
					this.rawDamageTip.SetDelegate("BodyText", () => CombatantListItemController.BuildRawDamageTooltip());
					this.absorbedDamageTip.SetDelegate("BodyText", () => CombatantListItemController.BuildAbsorbedDamageTooltip());
					this.penetratedDamageTip.SetDelegate("BodyText", () => CombatantListItemController.BuildPenetratedDamageTooltip());
					this.radiationDamageTip.SetDelegate("BodyText", () => CombatantListItemController.BuildRadiationDamageTooltip());
				}
			}
			else
			{
				this.shipState = combatantController.ref_shipController.ShipState;
				this.noseImage.enabled = true;
				this.lateralImage.enabled = true;
				this.tailImage.enabled = true;
				this.radiatorImage.enabled = true;
				this.driveImage.enabled = true;
				this.maneuverTargetImage.enabled = false;
				GameControl.assetLoader.LoadAssetForImageAssignment(this.shipState.hull.combatUINoseArmorPath_OK(this.shipState.template.hullAppearanceIndex), this.noseArmorImage);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.shipState.hull.combatUIPortArmorPath_OK(this.shipState.template.hullAppearanceIndex), this.portArmorImage);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.shipState.hull.combatUIStarboardArmorPath_OK(this.shipState.template.hullAppearanceIndex), this.starboardArmorImage);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.shipState.hull.combatUITailArmorPath_OK(this.shipState.template.hullAppearanceIndex), this.tailArmorImage);
				GameControl.eventManager.AddListener<CompleteExtendRadiatorsEvent>(new EventManager.EventDelegate<CompleteExtendRadiatorsEvent>(this.SetRadiatorImageOn), null, this.shipState, true, false);
				GameControl.eventManager.AddListener<CompleteRetractRadiatorsEvent>(new EventManager.EventDelegate<CompleteRetractRadiatorsEvent>(this.SetRadiatorImageOff), null, this.shipState, true, false);
				GameControl.eventManager.AddListener<ShipPartDamageChange>(new EventManager.EventDelegate<ShipPartDamageChange>(this.OnShipPartDamageChange), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.OnShipSystemDamageChange), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipArmorFacingStruckInCombat>(new EventManager.EventDelegate<ShipArmorFacingStruckInCombat>(this.OnArmorHit), null, this.shipState, false, false);
				GameControl.eventManager.AddListener<ShipOfficerKilled>(new EventManager.EventDelegate<ShipOfficerKilled>(this.OnShipOfficerKilled), null, this.shipState, true, false);
				this.shipName.SetText(new StringBuilder(this.shipState.GetDisplayName(GameControl.control.activePlayer)));
				if (this.shipState.hull.noShipyardBuild)
				{
					if (this.shipState.isAlien)
					{
						this.className.SetText(Loc.T("UI.Precombat.AlienExofighter"));
					}
					else
					{
						this.className.SetText(Loc.T("UI.Precombat.Exofighter"));
					}
				}
				else
				{
					this.className.SetText(new StringBuilder(this.shipState.template.className).Append(" ").Append(this.shipState.hull.displayName));
				}
				bool hideAlienData = this.shipState.isAlien && !GameControl.control.activePlayer.finishedProjectNames.Contains("Project_TheirWarships");
				this.shipSummaryTip.SetDelegate("BodyText", () => this.shipState.template.quickSummary(hideAlienData, this.shipState, false, false, false));
				this.shipSummaryTip.enabled = true;
				this.shipSummaryTip.minTextWidth = this._shipTooltipMinWidth;
				this.rawDamageTip.SetDelegate("BodyText", () => CombatantListItemController.BuildRawDamageTooltip());
				this.absorbedDamageTip.SetDelegate("BodyText", () => CombatantListItemController.BuildAbsorbedDamageTooltip());
				this.penetratedDamageTip.SetDelegate("BodyText", () => CombatantListItemController.BuildPenetratedDamageTooltip());
				this.radiationDamageTip.SetDelegate("BodyText", () => CombatantListItemController.BuildRadiationDamageTooltip());
			}
			this.UpdateListItem();
		}

		// Token: 0x06006246 RID: 25158 RVA: 0x002DCA4F File Offset: 0x002DAC4F
		public void UpdateListItem()
		{
			if (this.combatantType == IDamageableType.Ship)
			{
				this.UpdateShipListItem();
				return;
			}
			this.UpdateHabModuleListItem();
		}

		// Token: 0x06006247 RID: 25159 RVA: 0x002DCA66 File Offset: 0x002DAC66
		public void OnArmorHit(ShipArmorFacingStruckInCombat e)
		{
			if (base.gameObject != null && base.gameObject.activeInHierarchy)
			{
				this.OnArmorHit(e.armorFacing, e.rawDamage, e.penetratedDamage, e.radiationDamage);
			}
		}

		// Token: 0x06006248 RID: 25160 RVA: 0x002DCAA4 File Offset: 0x002DACA4
		public virtual void OnArmorHit(ArmorFacing facing, float rawDamage, float penetratedDamage, float radiationDamage)
		{
			if (base.gameObject != null && base.gameObject.activeInHierarchy)
			{
				IEnumerator enumerator = this.ShowHitData(rawDamage, penetratedDamage, radiationDamage);
				base.StartCoroutine(enumerator);
				Color color = ((rawDamage > penetratedDamage) ? Color.red : Color.yellow);
				switch (facing)
				{
				case ArmorFacing.Nose:
				{
					IEnumerator enumerator2 = this.FlashArmorFacing(this.noseArmorImage, color);
					base.StartCoroutine(enumerator2);
					return;
				}
				case ArmorFacing.Right:
				{
					IEnumerator enumerator2 = this.FlashArmorFacing(this.starboardArmorImage, color);
					base.StartCoroutine(enumerator2);
					break;
				}
				case ArmorFacing.Left:
				{
					IEnumerator enumerator2 = this.FlashArmorFacing(this.portArmorImage, color);
					base.StartCoroutine(enumerator2);
					return;
				}
				case ArmorFacing.Dorsal:
				case ArmorFacing.Ventral:
					break;
				case ArmorFacing.Tail:
				{
					IEnumerator enumerator2 = this.FlashArmorFacing(this.tailArmorImage, color);
					base.StartCoroutine(enumerator2);
					return;
				}
				default:
					return;
				}
			}
		}

		// Token: 0x06006249 RID: 25161 RVA: 0x002DCB70 File Offset: 0x002DAD70
		private IEnumerator FlashArmorFacing(Image facing, Color color)
		{
			facing.color = color;
			yield return CombatantListItemController.delay8;
			while (this.spaceCombat.combatHUD.clockController.IsPaused)
			{
				yield return null;
			}
			facing.color = Color.clear;
			yield break;
		}

		// Token: 0x0600624A RID: 25162 RVA: 0x002DCB8D File Offset: 0x002DAD8D
		private IEnumerator ShowHitData(float rawDamage, float penetratedDamage, float radiationDamage)
		{
			float num = rawDamage - penetratedDamage;
			this.rawDamageTxt.SetText(TIUtilities.FormatSmallNumber(rawDamage, 1, 0, true, false));
			this.absorbedDamageTxt.SetText(TIUtilities.FormatSmallNumber(num, 1, 0, true, false));
			this.penetratedDamageTxt.SetText(TIUtilities.FormatSmallNumber(penetratedDamage, 7, 0, true, false), 1f);
			if (num < 0f)
			{
				this.absorbedDamageTxt.color = this.redDamageColor;
				this.critText.gameObject.SetActive(true);
			}
			else
			{
				this.absorbedDamageTxt.color = this.normalDamageColor;
				this.critText.gameObject.SetActive(false);
			}
			if (radiationDamage > 0f)
			{
				this.radiationDamageText.SetText(TIUtilities.FormatSmallNumber(radiationDamage, 7, 0, true, false), 0f);
				this.radiationDamageImage.gameObject.SetActive(true);
				this.radiationDamageText.gameObject.SetActive(true);
				this.critText.gameObject.SetActive(false);
			}
			else
			{
				this.radiationDamageImage.gameObject.SetActive(false);
				this.radiationDamageText.gameObject.SetActive(false);
			}
			this.hitReportObject.SetActive(true);
			yield return CombatantListItemController.delay8;
			while (this.spaceCombat.combatHUD.clockController.IsPaused)
			{
				yield return null;
			}
			this.hitReportObject.SetActive(false);
			yield break;
		}

		// Token: 0x0600624B RID: 25163 RVA: 0x002DCBB4 File Offset: 0x002DADB4
		public virtual void OnHabModuleHit(HabModuleDamagedInCombat e)
		{
			if (base.gameObject != null && base.gameObject.activeInHierarchy)
			{
				IEnumerator enumerator = this.ShowHitData(e.rawDamage, e.absorbedDamage, 0f);
				if (enumerator != null)
				{
					base.StartCoroutine(enumerator);
				}
				else if (this.combatantController != null && this.combatantController.ref_habModuleController != null)
				{
					Debug.Log("Error - Hit Text Coroutine is null. \nCombatant: " + this.combatantController.ref_habModuleController.habModule.displayName + "\nCombatant Destroyed?: " + this.combatantController.isDestroyed.ToString());
				}
				else
				{
					Debug.Log("Error - Hit Text Coroutine is null. ");
				}
				this.UpdateHabModuleListItem();
			}
		}

		// Token: 0x0600624C RID: 25164 RVA: 0x002DCC78 File Offset: 0x002DAE78
		private void SetRadiatorImageOn(CompleteExtendRadiatorsEvent e)
		{
			if (base.gameObject != null && base.gameObject.activeInHierarchy && TIGameState.Valid(e.ship) && !e.ship.IsAlien() && !e.ship.hull.simpleHull)
			{
				CombatantListItemController.SetRadiatorImageOn(this.shipState, this.radiatorImage);
			}
		}

		// Token: 0x0600624D RID: 25165 RVA: 0x002DCCE0 File Offset: 0x002DAEE0
		private static void SetRadiatorImageOn(TISpaceShipState shipState, Image radiatorImage)
		{
			if (!shipState.hull.simpleHull)
			{
				if (shipState.PartDestroyed(shipState.radiatorModule) || shipState.ShipDestroyed())
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(shipState.radiators.combatUIPath_On_Destroyed(shipState.hull, shipState.template.hullAppearanceIndex), radiatorImage);
				}
				else if (shipState.PartDamagedButNotDestroyed(shipState.radiatorModule))
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(shipState.radiators.combatUIPath_On_Damaged(shipState.hull, shipState.template.hullAppearanceIndex), radiatorImage);
				}
				else
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(shipState.radiators.combatUIPath_On_OK(shipState.hull, shipState.template.hullAppearanceIndex), radiatorImage);
				}
				radiatorImage.gameObject.SetActive(true);
				return;
			}
			radiatorImage.gameObject.SetActive(false);
		}

		// Token: 0x0600624E RID: 25166 RVA: 0x002DCDB4 File Offset: 0x002DAFB4
		private void SetRadiatorImageOff(CompleteRetractRadiatorsEvent e)
		{
			if (base.gameObject != null && base.gameObject.activeInHierarchy && TIGameState.Valid(e.ship) && !e.ship.IsAlien() && !e.ship.hull.simpleHull)
			{
				CombatantListItemController.SetRadiatorImageOff(this.shipState, this.radiatorImage);
			}
		}

		// Token: 0x0600624F RID: 25167 RVA: 0x002DCE1C File Offset: 0x002DB01C
		private static void SetRadiatorImageOff(TISpaceShipState shipState, Image radiatorImage)
		{
			if (!shipState.hull.simpleHull)
			{
				if (shipState.PartDestroyed(shipState.radiatorModule) || shipState.ShipDestroyed())
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(shipState.radiators.combatUIPath_Off_Destroyed(shipState.hull, shipState.template.hullAppearanceIndex), radiatorImage);
				}
				else if (shipState.PartDamaged(shipState.radiatorModule))
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(shipState.radiators.combatUIPath_Off_Damaged(shipState.hull, shipState.template.hullAppearanceIndex), radiatorImage);
				}
				else
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(shipState.radiators.combatUIPath_Off_OK(shipState.hull, shipState.template.hullAppearanceIndex), radiatorImage);
				}
				radiatorImage.gameObject.SetActive(true);
				return;
			}
			radiatorImage.gameObject.SetActive(false);
		}

		// Token: 0x06006250 RID: 25168 RVA: 0x002DCEF0 File Offset: 0x002DB0F0
		private void OnShipPartDamageChange(ShipPartDamageChange e)
		{
			if (base.gameObject != null && base.gameObject.activeInHierarchy)
			{
				if (!e.ship.isAlien && e.partData.moduleTemplate is TIRadiatorTemplate)
				{
					CombatantListItemController.SetRadiatorImage(this.shipState, this.radiatorImage);
				}
				if (!e.ship.isAlien && e.partData.moduleTemplate is TIDriveTemplate)
				{
					CombatantListItemController.SetDriveImage(this.shipState, this.driveImage);
				}
			}
		}

		// Token: 0x06006251 RID: 25169 RVA: 0x002DCF78 File Offset: 0x002DB178
		public static void SetRadiatorImage(TISpaceShipTemplate template, Image radiatorImage)
		{
			if (template.hullTemplate.simpleHull)
			{
				radiatorImage.gameObject.SetActive(false);
				return;
			}
			if (radiatorImage == null)
			{
				Debug.LogError(template.displayName + " Tried to set radiator Image but Tail Image is Null.");
				return;
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(template.radiatorTemplate.combatUIPath_On_OK(template.hullTemplate, template.hullAppearanceIndex), radiatorImage);
			radiatorImage.gameObject.SetActive(true);
		}

		// Token: 0x06006252 RID: 25170 RVA: 0x002DCFEC File Offset: 0x002DB1EC
		public static void SetRadiatorImage(TISpaceShipState shipState, Image radiatorImage)
		{
			if (radiatorImage == null)
			{
				Debug.LogError(shipState.displayName + " Tried to set radiator Image but Tail Image is Null.");
				return;
			}
			if (shipState.radiatorsExtended)
			{
				CombatantListItemController.SetRadiatorImageOn(shipState, radiatorImage);
				return;
			}
			CombatantListItemController.SetRadiatorImageOff(shipState, radiatorImage);
		}

		// Token: 0x06006253 RID: 25171 RVA: 0x002DD024 File Offset: 0x002DB224
		public static void SetDriveImage(TISpaceShipTemplate template, Image driveImage)
		{
			if (driveImage == null)
			{
				Debug.LogError(template.displayName + " Tried to set drive Image but Image is Null.");
				return;
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(template.driveTemplate.combatUIPath_OK(template.hullTemplate, template.hullAppearanceIndex), driveImage);
		}

		// Token: 0x06006254 RID: 25172 RVA: 0x002DD074 File Offset: 0x002DB274
		public static void SetDriveImage(TISpaceShipState shipState, Image driveImage)
		{
			if (driveImage == null)
			{
				Debug.LogError(shipState.displayName + " Tried to set drive Image but Image is Null.");
				return;
			}
			if (shipState.isAlien)
			{
				return;
			}
			if (shipState.hull.simpleHull)
			{
				driveImage.gameObject.SetActive(false);
				return;
			}
			if (shipState.PartDestroyed(shipState.driveModule) || shipState.PartDestroyed(shipState.powerPlantModule) || shipState.SystemDestroyed(ShipSystem.DriveCoupling) || shipState.ShipDestroyed())
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(shipState.drive.combatUIPath_Destroyed(shipState.hull, shipState.template.hullAppearanceIndex), driveImage);
			}
			else if (shipState.PartDamagedButNotDestroyed(shipState.driveModule) || shipState.PartDamagedButNotDestroyed(shipState.powerPlantModule) || shipState.SystemDamagedButNotDestroyed(ShipSystem.DriveCoupling))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(shipState.drive.combatUIPath_Damaged(shipState.hull, shipState.template.hullAppearanceIndex), driveImage);
			}
			else
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(shipState.drive.combatUIPath_OK(shipState.hull, shipState.template.hullAppearanceIndex), driveImage);
			}
			driveImage.gameObject.SetActive(true);
		}

		// Token: 0x06006255 RID: 25173 RVA: 0x002DD19C File Offset: 0x002DB39C
		public static void SetHabImage(TIHabState habState, Image habImage)
		{
			if (habImage == null)
			{
				Debug.LogError(habState.displayName + " Tried to set hab Image but Image is Null.");
				return;
			}
			TIHabModuleState tihabModuleState = null;
			bool flag = false;
			int num = 0;
			int num2 = 0;
			foreach (TIHabModuleState tihabModuleState2 in habState.AllModuleStates())
			{
				if (tihabModuleState2.isCombatModule || (tihabModuleState2.destroyed && tihabModuleState2.priorModuleTemplate.spaceCombatModule))
				{
					num++;
					if (tihabModuleState2.destroyed)
					{
						flag = true;
						num2++;
					}
					if (tihabModuleState == null)
					{
						tihabModuleState = tihabModuleState2;
					}
					else if (tihabModuleState.SpaceCombatValue() < tihabModuleState2.SpaceCombatValue())
					{
						tihabModuleState = tihabModuleState2;
					}
				}
			}
			if (tihabModuleState == null)
			{
				habImage.enabled = false;
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(CombatantListItemController.CombatModuleUIPath(tihabModuleState));
			if (num == num2)
			{
				Color color = new Color(0.7f, 0.7f, 0.7f, 1f);
				habImage.color = color;
				stringBuilder.Append("C");
			}
			else if (flag)
			{
				habImage.color = Color.white;
				stringBuilder.Append("B");
			}
			else
			{
				habImage.color = Color.white;
				stringBuilder.Append("A");
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(stringBuilder.ToString(), habImage);
		}

		// Token: 0x06006256 RID: 25174 RVA: 0x002DD300 File Offset: 0x002DB500
		private void OnShipSystemDamageChange(ShipSystemDamageChange e)
		{
			if (base.gameObject != null && base.gameObject.activeInHierarchy)
			{
				ShipSystem system = e.system;
				switch (system)
				{
				case ShipSystem.NoseStructure:
					CombatantListItemController.SetNoseImage(this.shipState, this.noseImage);
					return;
				case ShipSystem.CentralStructure:
					CombatantListItemController.SetMidImage(this.shipState, this.lateralImage);
					return;
				case ShipSystem.TailStructure:
					CombatantListItemController.SetTailImage(this.shipState, this.tailImage);
					return;
				default:
					if (system != ShipSystem.DriveCoupling)
					{
						return;
					}
					CombatantListItemController.SetDriveImage(this.shipState, this.driveImage);
					break;
				}
			}
		}

		// Token: 0x06006257 RID: 25175 RVA: 0x002DD38F File Offset: 0x002DB58F
		public static void SetNoseImage(TISpaceShipTemplate template, Image noseImage)
		{
			if (noseImage == null)
			{
				Debug.LogError(template.displayName + " Tried to set nose Image but Image is Null.");
				return;
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(template.hullTemplate.combatUINosePath_OK(template.hullAppearanceIndex), noseImage);
		}

		// Token: 0x06006258 RID: 25176 RVA: 0x002DD3CC File Offset: 0x002DB5CC
		public static void SetNoseImage(TISpaceShipState shipState, Image noseImage)
		{
			if (noseImage == null)
			{
				Debug.LogError(shipState.displayName + " Tried to set nose Image but Image is Null.");
				return;
			}
			string text = shipState.hull.combatUINosePath_OK(shipState.template.hullAppearanceIndex);
			if (shipState.SystemDestroyed(ShipSystem.NoseStructure))
			{
				text = shipState.hull.combatUINosePath_Destroyed(shipState.template.hullAppearanceIndex);
			}
			else if (shipState.SystemDamaged(ShipSystem.NoseStructure))
			{
				text = shipState.hull.combatUINosePath_Damaged(shipState.template.hullAppearanceIndex);
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(text, noseImage);
		}

		// Token: 0x06006259 RID: 25177 RVA: 0x002DD45D File Offset: 0x002DB65D
		public static void SetMidImage(TISpaceShipTemplate template, Image lateralImage)
		{
			if (lateralImage == null)
			{
				Debug.LogError(template.displayName + " Tried to set mid Image but mid Image is Null.");
				return;
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(template.hullTemplate.combatUIMidPath_OK(template.hullAppearanceIndex), lateralImage);
		}

		// Token: 0x0600625A RID: 25178 RVA: 0x002DD49C File Offset: 0x002DB69C
		public static void SetMidImage(CombatHabModuleController controller, Image lateralImage)
		{
			if (lateralImage == null)
			{
				Debug.LogError(controller.habModule.displayName + " Tried to set mid Image but mid Image is Null.");
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(CombatantListItemController.CombatModuleUIPath(controller.habModule));
			if (controller.hitPoints < controller.baseHitPoints)
			{
				if (controller.hitPoints < controller.baseHitPoints / 2f)
				{
					stringBuilder.Append("C");
				}
				else
				{
					stringBuilder.Append("B");
				}
			}
			else
			{
				stringBuilder.Append("A");
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(stringBuilder.ToString(), lateralImage);
		}

		// Token: 0x0600625B RID: 25179 RVA: 0x002DD53C File Offset: 0x002DB73C
		public static void SetMidImage(TISpaceShipState shipState, Image lateralImage)
		{
			if (lateralImage == null)
			{
				Debug.LogError(shipState.displayName + " Tried to set mid Image but Image is Null.");
				return;
			}
			string text = shipState.hull.combatUIMidPath_OK(shipState.template.hullAppearanceIndex);
			if (shipState.SystemDestroyed(ShipSystem.CentralStructure))
			{
				text = shipState.hull.combatUIMidPath_Destroyed(shipState.template.hullAppearanceIndex);
			}
			else if (shipState.SystemDamaged(ShipSystem.CentralStructure))
			{
				text = shipState.hull.combatUIMidPath_Damaged(shipState.template.hullAppearanceIndex);
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(text, lateralImage);
		}

		// Token: 0x0600625C RID: 25180 RVA: 0x002DD5CD File Offset: 0x002DB7CD
		public static void SetTailImage(TISpaceShipTemplate template, Image tailImage)
		{
			if (tailImage == null)
			{
				Debug.LogError(template.displayName + " Tried to set Tail Image but Tail Image is Null.");
				return;
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(template.hullTemplate.combatUITailPath_OK(template.hullAppearanceIndex), tailImage);
		}

		// Token: 0x0600625D RID: 25181 RVA: 0x002DD60C File Offset: 0x002DB80C
		public static void SetTailImage(TISpaceShipState shipState, Image tailImage)
		{
			if (tailImage == null)
			{
				Debug.LogError(shipState.displayName + " Tried to set Tail Image but Tail Image is Null.");
				return;
			}
			string text = shipState.hull.combatUITailPath_OK(shipState.template.hullAppearanceIndex);
			if (shipState.SystemDestroyed(ShipSystem.TailStructure))
			{
				text = shipState.hull.combatUITailPath_Destroyed(shipState.template.hullAppearanceIndex);
			}
			else if (shipState.SystemDamaged(ShipSystem.TailStructure))
			{
				text = shipState.hull.combatUITailPath_Damaged(shipState.template.hullAppearanceIndex);
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(text, tailImage);
		}

		// Token: 0x0600625E RID: 25182 RVA: 0x002DD69D File Offset: 0x002DB89D
		public void OnShipOfficerKilled(ShipOfficerKilled e)
		{
			if (TIGameState.Valid(this.shipState) && this != null && base.gameObject != null && base.gameObject.activeInHierarchy)
			{
				this.UpdatePersonnelList();
			}
		}

		// Token: 0x0600625F RID: 25183 RVA: 0x002DD6D8 File Offset: 0x002DB8D8
		public void UpdatePersonnelList()
		{
			TIFactionState activePlayer = GameControl.control.activePlayer;
			List<TIOfficerState> list = new List<TIOfficerState>();
			List<TIOfficerState> list2 = new List<TIOfficerState>();
			if (activePlayer == this.shipState.faction)
			{
				list = new List<TIOfficerState>(this.shipState.officers);
				list2 = new List<TIOfficerState>();
				if (GameControl.spaceCombat.combatState.deadOfficers.ContainsKey(this.shipState))
				{
					list2 = GameControl.spaceCombat.combatState.deadOfficers[this.shipState].ToList<TIOfficerState>();
					list.AddRange(list2);
				}
				list = list.OrderBy<TIOfficerState, int>((TIOfficerState x) => x.template.sortOrder).ToList<TIOfficerState>();
			}
			List<TICouncilorState> list3 = this.shipState.CouncilorStatesPresentAndKnownToFaction(activePlayer);
			List<CouncilorView> list4 = new List<CouncilorView>();
			foreach (TICouncilorState ticouncilorState in list3)
			{
				list4.Add(activePlayer.GetViewofCouncilor(ticouncilorState));
			}
			int num = 0;
			int num2 = list4.Count + list.Count;
			this.personnelIconGrid.SetListSize<ShipPersonnelGridItemController>(num2, false, false);
			using (IEnumerator<object> enumerator2 = this.personnelIconGrid.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (CombatantListItemController.<>o__78.<>p__0 == null)
					{
						CombatantListItemController.<>o__78.<>p__0 = CallSite<Func<CallSite, object, ShipPersonnelGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ShipPersonnelGridItemController), typeof(CombatantListItemController)));
					}
					ShipPersonnelGridItemController shipPersonnelGridItemController = CombatantListItemController.<>o__78.<>p__0.Target(CombatantListItemController.<>o__78.<>p__0, enumerator2.Current);
					if (num < list4.Count)
					{
						shipPersonnelGridItemController.UpdateGridItem(list4[num]);
					}
					else
					{
						int num3 = num - list4.Count;
						shipPersonnelGridItemController.UpdateGridItem(list[num3], list2.Contains(list[num3]));
					}
					num++;
				}
			}
			GridLayoutGroup component = this.personnelIconGrid.GetComponent<GridLayoutGroup>();
			if (num2 > 6)
			{
				float num4 = component.cellSize.x - component.cellSize.x * (float)num2 / 6f;
				component.spacing = new Vector2(num4, 0f);
				return;
			}
			this.personnelIconGrid.GetComponent<GridLayoutGroup>().spacing = new Vector2(0f, 0f);
		}

		// Token: 0x06006260 RID: 25184 RVA: 0x002DD948 File Offset: 0x002DBB48
		protected virtual void UpdateShipListItem()
		{
			CombatantListItemController.SetNoseImage(this.shipState, this.noseImage);
			CombatantListItemController.SetMidImage(this.shipState, this.lateralImage);
			CombatantListItemController.SetTailImage(this.shipState, this.tailImage);
			if (!this.shipState.hull.alien)
			{
				CombatantListItemController.SetRadiatorImage(this.shipState, this.radiatorImage);
				CombatantListItemController.SetDriveImage(this.shipState, this.driveImage);
				this.radiatorImage.enabled = true;
				this.driveImage.enabled = true;
			}
			else
			{
				this.radiatorImage.enabled = false;
				this.driveImage.enabled = false;
			}
			this.UpdatePersonnelList();
		}

		// Token: 0x06006261 RID: 25185 RVA: 0x002DD9F4 File Offset: 0x002DBBF4
		protected virtual void UpdateHabModuleListItem()
		{
			CombatantListItemController.SetMidImage(this.combatantController.ref_habModuleController, this.lateralImage);
		}

		// Token: 0x06006262 RID: 25186 RVA: 0x002DDA0C File Offset: 0x002DBC0C
		private static string CombatModuleUIPath(TIHabModuleState habModule)
		{
			if (habModule.IsAlien())
			{
				switch (habModule.moduleTemplate.tier)
				{
				case 1:
					return "ui_spacecombat/OBJ_battle_alien_T1_point_defense_array_small_";
				case 2:
					return "ui_spacecombat/OBJ_battle_alien_T2_layered_defense_array_small_";
				case 3:
					return "ui_spacecombat/OBJ_battle_alien_T3_battlestations_small_";
				}
			}
			else
			{
				switch (habModule.moduleTemplate.tier)
				{
				case 1:
					return "ui_spacecombat/OBJ_battle_earth_T1_point_defense_array_small_";
				case 2:
					return "ui_spacecombat/OBJ_battle_earth_T2_layered_defense_array_small_";
				case 3:
					return "ui_spacecombat/OBJ_battle_earth_T3_battlestations_small_";
				}
			}
			return string.Empty;
		}

		// Token: 0x06006263 RID: 25187 RVA: 0x002DDA8E File Offset: 0x002DBC8E
		public static string BuildRawDamageTooltip()
		{
			return new StringBuilder(Loc.T("UI.SpaceCombat.RawDamage")).ToString().Trim();
		}

		// Token: 0x06006264 RID: 25188 RVA: 0x002DDAA9 File Offset: 0x002DBCA9
		public static string BuildAbsorbedDamageTooltip()
		{
			return new StringBuilder(Loc.T("UI.SpaceCombat.AbsorbedDamage")).ToString().Trim();
		}

		// Token: 0x06006265 RID: 25189 RVA: 0x002DDAC4 File Offset: 0x002DBCC4
		public static string BuildPenetratedDamageTooltip()
		{
			return new StringBuilder(Loc.T("UI.SpaceCombat.PenetratedDamage")).ToString().Trim();
		}

		// Token: 0x06006266 RID: 25190 RVA: 0x002DDADF File Offset: 0x002DBCDF
		public static string BuildRadiationDamageTooltip()
		{
			return new StringBuilder(Loc.T("UI.SpaceCombat.RadiationDamage")).ToString().Trim();
		}

		// Token: 0x06006267 RID: 25191 RVA: 0x002DDAFC File Offset: 0x002DBCFC
		public void OnManeuverTargetSelected()
		{
			if (this.masterController.selectedFriendlyShip != null && this.masterController.selectedFriendlyShip.maneuverTarget != null)
			{
				this.maneuverTargetImage.enabled = this.masterController.selectedFriendlyShip.maneuverTarget == this.combatantController;
				this.maneuverTargetTip.SetText("BodyText", Loc.T("UI.SpaceCombat.Warning.ManeuverTarget", new object[] { this.masterController.selectedFriendlyShip.ShipState.displayName }));
			}
		}

		// Token: 0x06006268 RID: 25192 RVA: 0x002DDB92 File Offset: 0x002DBD92
		public void ClearManeuverTarget()
		{
			this.maneuverTargetImage.enabled = false;
		}

		// Token: 0x06006269 RID: 25193 RVA: 0x002DDBA0 File Offset: 0x002DBDA0
		public void OnPointerClick(PointerEventData e)
		{
			this._clickCount += 1f;
			if (this._clickCount == 1f)
			{
				this._lastClickTime = Time.time;
			}
			if (this._clickCount > 1f && Time.time - this._lastClickTime <= this._doubleClickWindow)
			{
				this._clickCount = 0f;
				this._lastClickTime = 0f;
				this.OnDoubleClick();
				return;
			}
			this._clickCount = 1f;
			this._lastClickTime = Time.time;
		}

		// Token: 0x0600626A RID: 25194 RVA: 0x002DDC2B File Offset: 0x002DBE2B
		public virtual void OnDoubleClick()
		{
		}

		// Token: 0x0600626B RID: 25195 RVA: 0x002DDC30 File Offset: 0x002DBE30
		public void OnPointerEnter(PointerEventData e)
		{
			if (this.combatantController.GetCombatantType() == IDamageableType.Ship)
			{
				ShipModelController modelController = this.combatantController.ref_shipController.ModelController;
				if (!this.combatantController.UIController().maintainAnimation || !modelController.selectionAnimating)
				{
					modelController.StartSelectionAnimation();
				}
				if (this.combatantController.ref_shipController.visualizationController.UIController.UIcanvas != null)
				{
					this.combatantController.ref_shipController.visualizationController.UIController.UIcanvas.enabled = true;
					return;
				}
			}
			else if (this.combatantController.GetCombatantType() == IDamageableType.StationModule)
			{
				HabModuleUIElementController habModuleUIElementController = (HabModuleUIElementController)this.combatantController.ref_habModuleController.UIController();
				if (habModuleUIElementController.canvas != null)
				{
					habModuleUIElementController.canvas.enabled = true;
				}
			}
		}

		// Token: 0x0600626C RID: 25196 RVA: 0x002DDCFC File Offset: 0x002DBEFC
		public void OnPointerExit(PointerEventData e)
		{
			if (this.combatantController.GetCombatantType() == IDamageableType.Ship)
			{
				if (!this.combatantController.UIController().maintainAnimation)
				{
					this.combatantController.ref_shipController.ModelController.StopSelectionAnimation();
				}
				if (this.combatantController.ref_shipController.visualizationController.UIController.UIcanvas != null)
				{
					this.combatantController.ref_shipController.visualizationController.UIController.UIcanvas.enabled = false;
					return;
				}
			}
			else if (this.combatantController.GetCombatantType() == IDamageableType.StationModule)
			{
				HabModuleUIElementController habModuleUIElementController = (HabModuleUIElementController)this.combatantController.ref_habModuleController.UIController();
				if (habModuleUIElementController.canvas != null)
				{
					habModuleUIElementController.canvas.enabled = false;
				}
			}
		}

		// Token: 0x0600626D RID: 25197 RVA: 0x002DDDC0 File Offset: 0x002DBFC0
		private void RemoveListeners()
		{
			GameControl.eventManager.RemoveListener<CompleteExtendRadiatorsEvent>(new EventManager.EventDelegate<CompleteExtendRadiatorsEvent>(this.SetRadiatorImageOn), null);
			GameControl.eventManager.RemoveListener<CompleteRetractRadiatorsEvent>(new EventManager.EventDelegate<CompleteRetractRadiatorsEvent>(this.SetRadiatorImageOff), null);
			GameControl.eventManager.RemoveListener<ShipPartDamageChange>(new EventManager.EventDelegate<ShipPartDamageChange>(this.OnShipPartDamageChange), null);
			GameControl.eventManager.RemoveListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.OnShipSystemDamageChange), null);
			GameControl.eventManager.RemoveListener<ShipArmorFacingStruckInCombat>(new EventManager.EventDelegate<ShipArmorFacingStruckInCombat>(this.OnArmorHit), null);
			GameControl.eventManager.RemoveListener<HabModuleDamagedInCombat>(new EventManager.EventDelegate<HabModuleDamagedInCombat>(this.OnHabModuleHit), null);
			GameControl.eventManager.RemoveListener<ShipOfficerKilled>(new EventManager.EventDelegate<ShipOfficerKilled>(this.OnShipOfficerKilled), null);
		}

		// Token: 0x0600626E RID: 25198 RVA: 0x002DDE6F File Offset: 0x002DC06F
		public virtual void OnDisable()
		{
			this.RemoveListeners();
		}

		// Token: 0x0600626F RID: 25199 RVA: 0x002DDE77 File Offset: 0x002DC077
		public virtual void OnDestroy()
		{
			base.StopAllCoroutines();
			this.RemoveListeners();
		}

		// Token: 0x04004506 RID: 17670
		protected SpaceCombatCanvasController masterController;

		// Token: 0x04004507 RID: 17671
		protected SpaceCombatManager spaceCombat;

		// Token: 0x0400450A RID: 17674
		public TMP_Text shipName;

		// Token: 0x0400450B RID: 17675
		public TMP_Text className;

		// Token: 0x0400450C RID: 17676
		public Image noseImage;

		// Token: 0x0400450D RID: 17677
		public Image lateralImage;

		// Token: 0x0400450E RID: 17678
		public Image tailImage;

		// Token: 0x0400450F RID: 17679
		public Image driveImage;

		// Token: 0x04004510 RID: 17680
		public Image radiatorImage;

		// Token: 0x04004511 RID: 17681
		public Image noseArmorImage;

		// Token: 0x04004512 RID: 17682
		public Image portArmorImage;

		// Token: 0x04004513 RID: 17683
		public Image starboardArmorImage;

		// Token: 0x04004514 RID: 17684
		public Image tailArmorImage;

		// Token: 0x04004515 RID: 17685
		public Button button;

		// Token: 0x04004516 RID: 17686
		public Image frameImage;

		// Token: 0x04004517 RID: 17687
		public ListManagerBase personnelIconGrid;

		// Token: 0x04004518 RID: 17688
		public GameObject hitReportObject;

		// Token: 0x04004519 RID: 17689
		public TMP_Text rawDamageTxt;

		// Token: 0x0400451A RID: 17690
		public TMP_Text absorbedDamageTxt;

		// Token: 0x0400451B RID: 17691
		public TMP_Text penetratedDamageTxt;

		// Token: 0x0400451C RID: 17692
		public TMP_Text radiationDamageText;

		// Token: 0x0400451D RID: 17693
		public TMP_Text critText;

		// Token: 0x0400451E RID: 17694
		public GameObject highlightObject;

		// Token: 0x0400451F RID: 17695
		public Image radiationDamageImage;

		// Token: 0x04004520 RID: 17696
		public Image maneuverTargetImage;

		// Token: 0x04004521 RID: 17697
		public Color redDamageColor;

		// Token: 0x04004522 RID: 17698
		public Color normalDamageColor;

		// Token: 0x04004524 RID: 17700
		public TooltipTrigger shipSummaryTip;

		// Token: 0x04004525 RID: 17701
		public TooltipTrigger rawDamageTip;

		// Token: 0x04004526 RID: 17702
		public TooltipTrigger absorbedDamageTip;

		// Token: 0x04004527 RID: 17703
		public TooltipTrigger penetratedDamageTip;

		// Token: 0x04004528 RID: 17704
		public TooltipTrigger radiationDamageTip;

		// Token: 0x04004529 RID: 17705
		public TooltipTrigger maneuverTargetTip;

		// Token: 0x0400452A RID: 17706
		private float _clickCount;

		// Token: 0x0400452B RID: 17707
		private float _lastClickTime;

		// Token: 0x0400452C RID: 17708
		private float _doubleClickWindow = 0.5f;

		// Token: 0x0400452D RID: 17709
		private int _shipTooltipMinWidth = 350;

		// Token: 0x0400452E RID: 17710
		protected TISpaceShipState shipState;

		// Token: 0x0400452F RID: 17711
		protected TIHabModuleState habModuleState;

		// Token: 0x04004530 RID: 17712
		private static WaitForSeconds delay8 = new WaitForSeconds(8f);
	}
}
