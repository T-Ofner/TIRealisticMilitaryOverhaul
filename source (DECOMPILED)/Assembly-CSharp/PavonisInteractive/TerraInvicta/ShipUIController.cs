using System;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008C7 RID: 2247
	public class ShipUIController : SpaceCombatAssetUIController
	{
		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x060055F9 RID: 22009 RVA: 0x002736D6 File Offset: 0x002718D6
		public TISpaceShipState ship
		{
			get
			{
				return this.shipVisController.shipState;
			}
		}

		// Token: 0x060055FA RID: 22010 RVA: 0x002736E4 File Offset: 0x002718E4
		public void Initialize(ShipVisController shipVisController)
		{
			if (shipVisController.UIVisualizationOnly)
			{
				base.gameObject.SetActive(false);
				return;
			}
			this.shipVisController = shipVisController;
			this.modelController = shipVisController.ModelController;
			Vector3 mouseColliderDimensions = this.modelController.GetMouseColliderDimensions(this.ship.hull);
			this.mouseCollider.radius = Mathf.Max(mouseColliderDimensions.x, 10f);
			this.mouseCollider.height = mouseColliderDimensions.y;
			this.mouseCollider.center = new Vector3(0f, 0f, mouseColliderDimensions.z);
			this.UIcanvas.enabled = false;
			this.UpdateUIScale();
			GameControl.eventManager.RemoveListener<UIScaleSettingChange>(new EventManager.EventDelegate<UIScaleSettingChange>(this.OnUIScaleChanged), null);
			GameControl.eventManager.AddListener<UIScaleSettingChange>(new EventManager.EventDelegate<UIScaleSettingChange>(this.OnUIScaleChanged), null, null, true, false);
			this.groupNumber.enabled = false;
			this.SetShipDamageImages();
			this.shipName.SetText(this.ship.displayName);
			if (this.ship.hull.noShipyardBuild)
			{
				if (this.ship.isAlien)
				{
					this.shipClass.SetText(Loc.T("UI.Precombat.AlienExofighter"));
				}
				else
				{
					this.shipClass.SetText(Loc.T("UI.Precombat.Exofighter"));
				}
			}
			else
			{
				this.shipClass.SetText(this.ship.template.className);
			}
			this.activePlayerShip = GameControl.control.activePlayer == this.ship.faction;
			this.mainCamera = GameControl.control.mainCamera;
			if (this.weaponRangeCone != null)
			{
				this.weaponRangeCone.transform.rotation = this.modelController.transform.rotation;
			}
			if (this.ship.isAlien)
			{
				this.radiatorImage.enabled = false;
				this.driveImage.enabled = false;
			}
			Loc.SwapFonts(base.gameObject);
		}

		// Token: 0x060055FB RID: 22011 RVA: 0x002738E0 File Offset: 0x00271AE0
		public override void InitializeForCombat(CombatantController combatShipController, CombatantListItemController listItemController)
		{
			this.combatShipController = combatShipController.ref_shipController;
			base.combatantListItemController = listItemController;
			if (this.weaponRangeCone != null)
			{
				this.weaponRangeCone.transform.rotation = this.modelController.transform.rotation;
			}
			this.groupNumber.enabled = false;
			this.RemoveListeners();
			GameControl.eventManager.AddListener<CombatShipGroupChange>(new EventManager.EventDelegate<CombatShipGroupChange>(this.OnShipGroupChange), null, this.ship, true, false);
			GameControl.eventManager.AddListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.RemoveCombatListeners), null, null, true, false);
			GameControl.eventManager.RemoveListener<UIScaleSettingChange>(new EventManager.EventDelegate<UIScaleSettingChange>(this.OnUIScaleChanged), null);
			GameControl.eventManager.AddListener<UIScaleSettingChange>(new EventManager.EventDelegate<UIScaleSettingChange>(this.OnUIScaleChanged), null, null, true, false);
		}

		// Token: 0x060055FC RID: 22012 RVA: 0x002739AA File Offset: 0x00271BAA
		public void DisableWeaponRangeVisualizations()
		{
			if (this.weaponRangeCone != null)
			{
				this.weaponRangeCone.SetActive(false);
			}
			if (this.weaponRangeSphere != null)
			{
				this.weaponRangeSphere.SetActive(false);
			}
		}

		// Token: 0x060055FD RID: 22013 RVA: 0x002739E0 File Offset: 0x00271BE0
		public bool IsShipDestroyed()
		{
			return this.combatShipController.isDestroyed;
		}

		// Token: 0x060055FE RID: 22014 RVA: 0x002739F0 File Offset: 0x00271BF0
		public void SetShipDamageImages()
		{
			CombatantListItemController.SetNoseImage(this.ship, this.noseImage);
			CombatantListItemController.SetMidImage(this.ship, this.lateralImage);
			CombatantListItemController.SetTailImage(this.ship, this.tailImage);
			if (!this.ship.isAlien)
			{
				CombatantListItemController.SetRadiatorImage(this.ship, this.radiatorImage);
				CombatantListItemController.SetDriveImage(this.ship, this.driveImage);
			}
		}

		// Token: 0x060055FF RID: 22015 RVA: 0x00273A5F File Offset: 0x00271C5F
		private void ShipDamaged(ShipSystemDamageChange e)
		{
			this.SetShipDamageImages();
		}

		// Token: 0x06005600 RID: 22016 RVA: 0x00273A67 File Offset: 0x00271C67
		private void ShipDamaged(ShipPartDamageChange e)
		{
			this.SetShipDamageImages();
		}

		// Token: 0x06005601 RID: 22017 RVA: 0x00273A6F File Offset: 0x00271C6F
		private void RemoveCombatListeners(CombatEnds e)
		{
			this.RemoveListeners();
		}

		// Token: 0x06005602 RID: 22018 RVA: 0x00273A77 File Offset: 0x00271C77
		private void OnUIScaleChanged(UIScaleSettingChange e)
		{
			this.UpdateUIScale();
		}

		// Token: 0x06005603 RID: 22019 RVA: 0x00273A7F File Offset: 0x00271C7F
		private void UpdateUIScale()
		{
			this.canvasScaler.referenceResolution = new Vector2(1920f, (float)TemplateManager.global.uiScaleValues[TIPlayerProfileManager.uiScaleSetting]);
		}

		// Token: 0x06005604 RID: 22020 RVA: 0x00273AA7 File Offset: 0x00271CA7
		public void TurnOffRangeVisuals()
		{
			if (this.weaponRangeCone != null)
			{
				this.weaponRangeCone.SetActive(false);
			}
			if (this.weaponRangeSphere != null)
			{
				this.weaponRangeSphere.SetActive(false);
			}
		}

		// Token: 0x06005605 RID: 22021 RVA: 0x00273ADD File Offset: 0x00271CDD
		public void OnShipGroupChange(CombatShipGroupChange e)
		{
			this.OnShipGroupChange();
		}

		// Token: 0x06005606 RID: 22022 RVA: 0x00273AE8 File Offset: 0x00271CE8
		public void OnShipGroupChange()
		{
			if (this.combatShipController.controlGroups.Count > 0)
			{
				this.groupNumber.SetText(this.combatShipController.GetGroupMembershipString());
				this.groupNumber.enabled = true;
				return;
			}
			this.groupNumber.enabled = false;
		}

		// Token: 0x06005607 RID: 22023 RVA: 0x00273B38 File Offset: 0x00271D38
		private void OnMouseEnter()
		{
			if (!TIStandaloneInputModule.current.IsPointerOverUIGameObject() && !this.shipVisController.UIVisualizationOnly)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_HoverSpaceShipModel", false, false);
				if (TIGlobalValuesState.isSpaceCombatEnabled)
				{
					if (this.combatShipController.destructionTriggered)
					{
						this.modelController.StopSelectionAnimation();
						GameControl.eventManager.RemoveListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.ShipDamaged), null);
						GameControl.eventManager.RemoveListener<ShipPartDamageChange>(new EventManager.EventDelegate<ShipPartDamageChange>(this.ShipDamaged), null);
						this.UIcanvas.enabled = false;
						this.groupNumber.enabled = false;
						if (base.combatantListItemController != null && base.combatantListItemController.frameImage != null && base.combatantListItemController.button != null)
						{
							base.combatantListItemController.frameImage.color = base.combatantListItemController.button.colors.normalColor;
						}
						return;
					}
					GameControl.eventManager.AddListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.ShipDamaged), null, this.ship, true, false);
					GameControl.eventManager.AddListener<ShipPartDamageChange>(new EventManager.EventDelegate<ShipPartDamageChange>(this.ShipDamaged), null, this.ship, true, false);
					base.combatantListItemController.frameImage.color = base.combatantListItemController.button.colors.highlightedColor;
					this.combatShipController._waypointNavigationController.ToggleHeightLines(true);
					if (TIInputManager.inTargetingMode)
					{
						TIInputManager.SetCursor(TIInputManager.targetCursorValid, true);
					}
				}
				if (!this.maintainAnimation || !this.modelController.selectionAnimating)
				{
					this.modelController.StartSelectionAnimation();
				}
				this.shipName.SetText(this.ship.displayName);
				this.shipClass.SetText(this.ship.template.className);
				this.SetShipDamageImages();
				this.UIcanvas.enabled = true;
			}
		}

		// Token: 0x06005608 RID: 22024 RVA: 0x00273D24 File Offset: 0x00271F24
		private void OnMouseExit()
		{
			if (!this.shipVisController.UIVisualizationOnly)
			{
				if (!this.maintainAnimation)
				{
					this.modelController.StopSelectionAnimation();
				}
				this.UIcanvas.enabled = false;
				if (TIGlobalValuesState.isSpaceCombatEnabled)
				{
					if (base.combatantListItemController.frameImage != null)
					{
						base.combatantListItemController.frameImage.color = base.combatantListItemController.button.colors.normalColor;
					}
					GameControl.eventManager.RemoveListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.ShipDamaged), null);
					GameControl.eventManager.RemoveListener<ShipPartDamageChange>(new EventManager.EventDelegate<ShipPartDamageChange>(this.ShipDamaged), null);
					this.combatShipController._waypointNavigationController.ToggleHeightLines(false);
					if (TIInputManager.inTargetingMode)
					{
						TIInputManager.SetCursor(TIInputManager.targetCursor, true);
					}
				}
			}
		}

		// Token: 0x06005609 RID: 22025 RVA: 0x00273DF6 File Offset: 0x00271FF6
		private void OnMouseDown()
		{
			if (TIStandaloneInputModule.current.IsPointerOverAltWaypointSelectionUI())
			{
				this._selectingAltWaypoint = true;
				return;
			}
			this._selectingAltWaypoint = false;
		}

		// Token: 0x0600560A RID: 22026 RVA: 0x00273E14 File Offset: 0x00272014
		private void OnMouseUpAsButton()
		{
			if (TIStandaloneInputModule.current.IsPointerOverUIGameObject())
			{
				return;
			}
			if (!TIGlobalValuesState.isSpaceCombatEnabled && !GameControl.control.skirmishMode)
			{
				if (!EventSystem.current.IsPointerOverGameObject())
				{
					if (GeneralControlsController.CurrentlyTargetingStateType(typeof(TISpaceFleetState)))
					{
						if (GeneralControlsController.UITargetingMode.GetPossibleTargets.Contains(this.ship.fleet))
						{
							AudioManager.PlayOneShot(this.activePlayerShip ? "event:/SFX/UI_SFX/trig_SFX_MyFleetSelect" : (this.ship.faction.IsAlienFaction ? "event:/SFX/UI_SFX/trig_SFX_AlienFleetSelect" : "event:/SFX/UI_SFX/trig_SFX_OtherHumanFleetSelect"), false, false);
							TIUtilities.GotoGameState(this.ship.fleet, false, this.ship.fleet.faction != GameControl.control.activePlayer, true, true, false, -1f);
							return;
						}
						AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
						return;
					}
					else if (GeneralControlsController.CurrentlyTargetingStateType(typeof(TISpaceShipState)))
					{
						if (GeneralControlsController.UITargetingMode.GetPossibleTargets.Contains(this.ship))
						{
							AudioManager.PlayOneShot(this.activePlayerShip ? "event:/SFX/UI_SFX/trig_SFX_MyFleetSelect" : (this.ship.faction.IsAlienFaction ? "event:/SFX/UI_SFX/trig_SFX_AlienFleetSelect" : "event:/SFX/UI_SFX/trig_SFX_OtherHumanFleetSelect"), false, false);
							TIUtilities.GotoGameState(this.ship, false, this.ship.fleet.faction != GameControl.control.activePlayer, true, true, false, -1f);
							return;
						}
						AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
						return;
					}
					else
					{
						AudioManager.PlayOneShot(this.activePlayerShip ? "event:/SFX/UI_SFX/trig_SFX_MyFleetSelect" : (this.ship.faction.IsAlienFaction ? "event:/SFX/UI_SFX/trig_SFX_AlienFleetSelect" : "event:/SFX/UI_SFX/trig_SFX_OtherHumanFleetSelect"), false, false);
						TIUtilities.GotoGameState(this.ship.fleet, true, true, true, true, true, -1f);
						SpaceObjectSelection.BlockSelectionFrame();
					}
				}
				return;
			}
			if (this._selectingAltWaypoint)
			{
				return;
			}
			SpaceCombatManager spaceCombat = GameControl.spaceCombat;
			if (spaceCombat.IsInFormationSelectionMode)
			{
				GameControl.eventManager.TriggerEvent(new ShipSelectedDuringFormationSetting(this.ship), null, Array.Empty<object>());
				return;
			}
			AudioManager.PlayOneShot(this.activePlayerShip ? "event:/SFX/UI_SFX/trig_SFX_MyFleetSelect" : (this.ship.faction.IsAlienFaction ? "event:/SFX/UI_SFX/trig_SFX_AlienFleetSelect" : "event:/SFX/UI_SFX/trig_SFX_OtherHumanFleetSelect"), false, false);
			if (!GeneralControlsController.UIPlayerInTargetingMode)
			{
				this._doubleClickCount++;
				if (this._doubleClickCount == 1)
				{
					this._lastClickTime = Time.time;
				}
				if (this._doubleClickCount > 1 && Time.time - this._lastClickTime <= this._doubleClickWindow)
				{
					this._doubleClickCount = 0;
					this._lastClickTime = 0f;
					spaceCombat.combatCamera.LookAtCombatant(this.combatShipController);
				}
				else
				{
					this._doubleClickCount = 1;
					this._lastClickTime = Time.time;
				}
			}
			GameControl.eventManager.TriggerEvent(new CombatTargetedableStateSelected(this.ship, false, false), null, Array.Empty<object>());
		}

		// Token: 0x0600560B RID: 22027 RVA: 0x002740F4 File Offset: 0x002722F4
		private void RemoveListeners()
		{
			GameControl.eventManager.RemoveListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.RemoveCombatListeners), null);
			GameControl.eventManager.RemoveListener<CombatShipGroupChange>(new EventManager.EventDelegate<CombatShipGroupChange>(this.OnShipGroupChange), null);
			GameControl.eventManager.RemoveListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.ShipDamaged), null);
			GameControl.eventManager.RemoveListener<ShipPartDamageChange>(new EventManager.EventDelegate<ShipPartDamageChange>(this.ShipDamaged), null);
			GameControl.eventManager.RemoveListener<UIScaleSettingChange>(new EventManager.EventDelegate<UIScaleSettingChange>(this.OnUIScaleChanged), null);
		}

		// Token: 0x0600560C RID: 22028 RVA: 0x00274174 File Offset: 0x00272374
		private void OnDisable()
		{
			this.UIcanvas.enabled = false;
			this.groupNumber.enabled = false;
		}

		// Token: 0x0600560D RID: 22029 RVA: 0x0027418E File Offset: 0x0027238E
		private void OnDestroy()
		{
			this.RemoveListeners();
		}

		// Token: 0x0600560E RID: 22030 RVA: 0x00274198 File Offset: 0x00272398
		private void LateUpdate()
		{
			if (this.UIcanvas.enabled || this.groupNumber.enabled)
			{
				Vector2 vector = Vector2.zero;
				if (TIGlobalValuesState.isSpaceCombatEnabled)
				{
					vector = RectTransformUtility.WorldToScreenPoint(this.mainCamera, this.combatShipController.position);
					float num = Vector3.Distance(this.mainCamera.transform.position, this.combatShipController.position);
					if (this.groupNumber.enabled)
					{
						float num2 = vector.x - 40f + 40f / Mathf.Max(1f, num);
						float num3 = vector.y + 25f + 25f / Mathf.Max(1f, num);
						this.groupNumber.transform.position = new Vector2(num2, num3);
						if (Vector3.Dot(this.mainCamera.transform.forward, (this.combatShipController.position - this.mainCamera.transform.position).normalized) < 0f)
						{
							this.groupNumber.color = Color.clear;
						}
						else
						{
							this.groupNumber.color = TIUtilities.UITextColor;
						}
					}
				}
				else if (this.shipVisController != null)
				{
					vector = RectTransformUtility.WorldToScreenPoint(this.mainCamera, this.shipVisController.transform.position);
				}
				if (this.UIcanvas.enabled)
				{
					this.shipName.transform.position = new Vector2(vector.x, vector.y + this.shipNameYOffset * this.UIcanvas.scaleFactor);
					this.shipClass.transform.position = new Vector2(vector.x, vector.y + this.shipClassYOffset * this.UIcanvas.scaleFactor);
					this.shipImagePanel.transform.position = new Vector2(vector.x, vector.y + this.shipImageYOffset * this.UIcanvas.scaleFactor);
				}
			}
		}

		// Token: 0x04003CE9 RID: 15593
		private CombatShipController combatShipController;

		// Token: 0x04003CEA RID: 15594
		public CapsuleCollider mouseCollider;

		// Token: 0x04003CEB RID: 15595
		private ShipVisController shipVisController;

		// Token: 0x04003CEC RID: 15596
		private ShipModelController modelController;

		// Token: 0x04003CED RID: 15597
		public Canvas UIcanvas;

		// Token: 0x04003CEE RID: 15598
		public CanvasScaler canvasScaler;

		// Token: 0x04003CEF RID: 15599
		public TMP_Text groupNumber;

		// Token: 0x04003CF0 RID: 15600
		public TMP_Text shipName;

		// Token: 0x04003CF1 RID: 15601
		public TMP_Text shipClass;

		// Token: 0x04003CF2 RID: 15602
		public GameObject shipImagePanel;

		// Token: 0x04003CF3 RID: 15603
		public Image noseImage;

		// Token: 0x04003CF4 RID: 15604
		public Image lateralImage;

		// Token: 0x04003CF5 RID: 15605
		public Image tailImage;

		// Token: 0x04003CF6 RID: 15606
		public Image driveImage;

		// Token: 0x04003CF7 RID: 15607
		public Image radiatorImage;

		// Token: 0x04003CF8 RID: 15608
		public GameObject weaponRangeSphere;

		// Token: 0x04003CF9 RID: 15609
		public GameObject weaponRangeCone;

		// Token: 0x04003CFA RID: 15610
		public Material sphere_Material;

		// Token: 0x04003CFB RID: 15611
		public Material cone_Material;

		// Token: 0x04003CFC RID: 15612
		private bool activePlayerShip;

		// Token: 0x04003CFD RID: 15613
		private Camera mainCamera;

		// Token: 0x04003CFE RID: 15614
		[Header("UI Placement")]
		[SerializeField]
		private float shipNameYOffset = -40f;

		// Token: 0x04003CFF RID: 15615
		[SerializeField]
		private float shipClassYOffset = -85f;

		// Token: 0x04003D00 RID: 15616
		[SerializeField]
		private float shipImageYOffset = -65f;

		// Token: 0x04003D01 RID: 15617
		[SerializeField]
		private float formationModeShipNameYOffset = 30f;

		// Token: 0x04003D02 RID: 15618
		[SerializeField]
		private float formationModeClassNameYOffset = -30f;

		// Token: 0x04003D03 RID: 15619
		private const float shipGroupXOffset = 20f;

		// Token: 0x04003D04 RID: 15620
		private const float shipGroupYOffset = 20f;

		// Token: 0x04003D05 RID: 15621
		private bool _selectingAltWaypoint;

		// Token: 0x04003D06 RID: 15622
		private int _doubleClickCount;

		// Token: 0x04003D07 RID: 15623
		private float _lastClickTime;

		// Token: 0x04003D08 RID: 15624
		private float _doubleClickWindow = 0.5f;
	}
}
