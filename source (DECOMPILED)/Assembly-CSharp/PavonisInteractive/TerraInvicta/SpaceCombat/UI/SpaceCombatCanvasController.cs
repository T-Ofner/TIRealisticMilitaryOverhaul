using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using TMPro.Examples;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.SpaceCombat.UI
{
	// Token: 0x020009FF RID: 2559
	public class SpaceCombatCanvasController : CanvasControllerBase, IHud, ICanvas
	{
		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x060062B5 RID: 25269 RVA: 0x002E09A3 File Offset: 0x002DEBA3
		// (set) Token: 0x060062B6 RID: 25270 RVA: 0x002E09AB File Offset: 0x002DEBAB
		[HideInInspector]
		public IDictionary<CombatantController, FriendlyShipListItemController> leftHandCombatants { get; private set; }

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x060062B7 RID: 25271 RVA: 0x002E09B4 File Offset: 0x002DEBB4
		// (set) Token: 0x060062B8 RID: 25272 RVA: 0x002E09BC File Offset: 0x002DEBBC
		[HideInInspector]
		public IDictionary<CombatantController, EnemyShipListItemController> rightHandCombatants { get; private set; }

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x060062B9 RID: 25273 RVA: 0x002E09C5 File Offset: 0x002DEBC5
		public AccelerationConstraints GroupConstraints
		{
			get
			{
				return this._groupConstraints;
			}
		}

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x060062BA RID: 25274 RVA: 0x002E09CD File Offset: 0x002DEBCD
		public SpaceCombatManager combatMgr
		{
			get
			{
				return GameControl.spaceCombat;
			}
		}

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x060062BB RID: 25275 RVA: 0x002E09D4 File Offset: 0x002DEBD4
		public TISpaceCombatState combatState
		{
			get
			{
				return this.combatMgr.combatState;
			}
		}

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x060062BC RID: 25276 RVA: 0x002E09E1 File Offset: 0x002DEBE1
		// (set) Token: 0x060062BD RID: 25277 RVA: 0x002E09E9 File Offset: 0x002DEBE9
		public bool debugHideUI { get; private set; }

		// Token: 0x060062BE RID: 25278 RVA: 0x002E09F4 File Offset: 0x002DEBF4
		public override void Initialize()
		{
			base.Initialize();
			GeneralControlsController.ShutdownUIGlobalTargetingMode(GameControl.control.activePlayer);
			this.groupSelectedFriendlyShips = new List<CombatShipController>();
			this._groupConstraints = new AccelerationConstraints(-1f, -1f, -1f, -1f);
			this.leftHandCombatants = new Dictionary<CombatantController, FriendlyShipListItemController>();
			this.rightHandCombatants = new Dictionary<CombatantController, EnemyShipListItemController>();
			this.friendlyShipList.SetListSize<FriendlyShipListItemController>(0, false, false);
			this.enemyShipList.SetListSize<EnemyShipListItemController>(0, false, false);
			this.reinforcementReorderList.SetListSize<ReinforcementReorderListItemController>(0, false, false);
			this.battleLogCanvas.enabled = false;
			this.ShowReinforcementTimer(false, true);
			this.ShowReinforcementTimer(false, false);
			this.reinforcementReorderPanelHeaderText.SetText(Loc.T("UI.SpaceCombat.ReinforcementReorderPanelHeaderText"));
			this.weaponUIControllers = new Dictionary<ModuleDataEntry, ShipWeaponUIController>();
			this.selectedShipPanel.gameObject.SetActive(true);
			this.selectedShipPanel.enabled = false;
			this.batteryYBottom = this.selectedShipCurrentBatteryCharge.transform.localPosition.y;
			float y = this.selectedShipCurrentBatteryCapacity.transform.localPosition.y;
			this.batteryYRange = y - this.batteryYBottom;
			this.heatYBottom = this.selectedShipCurrentHeat.transform.localPosition.y;
			float y2 = this.selectedShipCurrentHeatCapacity.transform.localPosition.y;
			this.HeatYRange = y2 - this.heatYBottom;
			this.currentDeltaVCoverMaxWidth = this.currentDeltaVCoverImage.sizeDelta.x;
			this.masterDamageGridControllers = new Dictionary<Vector2Int, SpaceCombatDamageGridItemController>();
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.masterDamageGridGroup.transform)
			{
				SpaceCombatDamageGridItemController component = ((Transform)obj).GetComponent<SpaceCombatDamageGridItemController>();
				Vector2Int vector2Int = new Vector2Int(num, num2);
				component.PreInitialize(vector2Int);
				this.masterDamageGridControllers.Add(vector2Int, component);
				num2++;
				if (num2 == 8)
				{
					num++;
					num2 = 0;
				}
			}
			this.fleetManeuverPanel.SetActive(false);
			this.shipManeuverPanel.SetActive(false);
			foreach (Button button in this.shipManeuverPanel.GetComponentsInChildren<Button>(true))
			{
				this.commandButtons.Add(button);
				this.commandTooltips.Add(button.gameObject.GetComponent<TooltipTrigger>());
			}
			foreach (Button button2 in this.fleetManeuverPanel.GetComponentsInChildren<Button>(true))
			{
				this.fleetCommandButtons.Add(button2);
				this.fleetCommandTooltips.Add(button2.gameObject.GetComponent<TooltipTrigger>());
			}
			this.shipManeuverButtonTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.SpecialManeuverPanel"));
			this.fleetManuverButtonTooltip.SetText("BodyText", Loc.T("UI.SpaceCombat.SpecialManeuverPanel"));
			this.fleetCommandTooltips[20].SetText("BodyText", Loc.T("UI.SpaceCombat.SpecialManeuverPanel"));
			this.deltaVTooltip.SetDelegate("BodyText", () => this.DeltaVTooltip());
			this.endBattleTooltip.SetDelegate("BodyText", () => this.EndBattleTooltip());
			this.autoResolveTooltip.SetDelegate("BodyText", () => this.AutoResolveTooltip());
			this.fleetCommandsTargetText.SetText(Loc.T("UI.SpaceCombat.CommandTarget.Fleet"));
			this.confirmFormationButtonText.SetText(Loc.T("UI.Notifications.Confirm"));
			this.commandIconCache = new Dictionary<string, SpaceCombatCanvasController.CommandIconCacheItem>();
			foreach (IShipCommand shipCommand in ShipCommandsManager.shipCommands)
			{
				Sprite sprite = GameControl.assetLoader.LoadAsset<Sprite>(shipCommand.GetCommandIconImagePath_Off());
				Sprite sprite2 = GameControl.assetLoader.LoadAsset<Sprite>(shipCommand.GetCommandIconImagePath_On());
				this.commandIconCache.Add(shipCommand.GetTemplate().dataName, new SpaceCombatCanvasController.CommandIconCacheItem(shipCommand is TIShipManeuverCommandTemplate, sprite2, sprite));
			}
			foreach (IFleetCommand fleetCommand in ShipCommandsManager.fleetCommands)
			{
				Sprite sprite3 = GameControl.assetLoader.LoadAsset<Sprite>(fleetCommand.GetCommandIconImagePath_Off());
				Sprite sprite4 = GameControl.assetLoader.LoadAsset<Sprite>(fleetCommand.GetCommandIconImagePath_On());
				this.commandIconCache.Add(fleetCommand.GetTemplate().dataName, new SpaceCombatCanvasController.CommandIconCacheItem(false, sprite4, sprite3));
			}
			this.groupMembershipList.enabled = false;
			this.shipCommandsDataDirty = false;
			this.fleetCommandsDataDirty = false;
		}

		// Token: 0x060062BF RID: 25279 RVA: 0x002E0EBC File Offset: 0x002DF0BC
		public override void Show()
		{
			base.Show();
			this.SetupShipLists(null);
			bool flag = true;
			CombatFleetController combatFleetController = this.leftHandFleetController;
			this.UpdateReinforcementPanel(flag, (combatFleetController != null) ? combatFleetController.reinforcements : null, GameControl.spaceCombat.GetAvailableReinforcementsCount(this.leftHandFaction));
			bool flag2 = false;
			CombatFleetController combatFleetController2 = this.rightHandFleetController;
			this.UpdateReinforcementPanel(flag2, (combatFleetController2 != null) ? combatFleetController2.reinforcements : null, GameControl.spaceCombat.GetAvailableReinforcementsCount(this.rightHandFaction));
			GameControl.eventManager.AddListener<CombatTargetedableStateSelected>(new EventManager.EventDelegate<CombatTargetedableStateSelected>(this.OnCombatTargetableStateSelected), null, null, false, false);
			GameControl.eventManager.AddListener<CombatTargetedableStateSwap>(new EventManager.EventDelegate<CombatTargetedableStateSwap>(this.OnCombatTargetableStateSwapped), null, null, true, false);
			GameControl.eventManager.AddListener<ShipDestroyed>(new EventManager.EventDelegate<ShipDestroyed>(this.OnShipRemoved), null, null, false, false);
			GameControl.eventManager.AddListener<HabModuleDestroyedInCombat>(new EventManager.EventDelegate<HabModuleDestroyedInCombat>(this.OnHabModuleDestroyed), null, null, true, false);
			GameControl.eventManager.AddListener<FleetCommandExecuted>(new EventManager.EventDelegate<FleetCommandExecuted>(this.OnFleetCommandExecuted), null, null, true, false);
			GameControl.eventManager.AddListener<CompleteExtendRadiatorsEvent>(new EventManager.EventDelegate<CompleteExtendRadiatorsEvent>(this.OnRadiatorsExtended), null, null, true, false);
			GameControl.eventManager.AddListener<CompleteRetractRadiatorsEvent>(new EventManager.EventDelegate<CompleteRetractRadiatorsEvent>(this.OnRadiatorsRetracted), null, null, true, false);
			GameControl.eventManager.AddListener<EndCombatStanceChanged>(new EventManager.EventDelegate<EndCombatStanceChanged>(this.SetEndBattleToggleSprite), null, null, false, false);
			GameControl.eventManager.AddListener<CombatEndTriggered>(new EventManager.EventDelegate<CombatEndTriggered>(this.OnCombatEndTriggered), null, null, false, false);
			GameControl.eventManager.AddListener<ShipSelectedDuringFormationSetting>(new EventManager.EventDelegate<ShipSelectedDuringFormationSetting>(this.OnShipSelectedDuringFormationSetting), null, null, false, false);
			GameControl.eventManager.AddListener<UIScaleSettingChange>(new EventManager.EventDelegate<UIScaleSettingChange>(this.OnUIScaleChanged), null, null, true, false);
			this.playerReinforcementEntryText.text = "";
			this.aiReinforcementEntryText.text = "";
			this.SetEndBattleToggleSprite();
			this.UpdateFleetCommandPanel();
			this.UpdateCommandPanel(this.groupSelectedFriendlyShips.Count > 1);
			this.clockController.UpdateClockDisplay();
			this.battleLogController.Init();
			this.autoResolveButton.gameObject.SetActive(!GameControl.control.skirmishMode);
			TIInputManager.SetDefaultCursor(GameControl.control.skirmishMode);
			this.autoResolveConfirmationPanel.SetActive(false);
			this.ConfigureAutoResolvePanel();
			if (GameControl.spaceCombat.IsInFormationSelectionMode)
			{
				StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.SpaceCombat.ShipSwapping"));
				CombatFleetController combatFleetController3 = this.leftHandFleetController;
				if (combatFleetController3 != null && combatFleetController3.reinforcements.Count > 0)
				{
					stringBuilder.Append(Loc.T("UI.SpaceCombat.ReinforcementSwapping"));
				}
				this.shipSwapInstructionsText.SetText(stringBuilder.ToString());
				CombatFleetController combatFleetController4 = this.leftHandFleetController;
				bool flag3;
				if (combatFleetController4 == null)
				{
					flag3 = false;
				}
				else
				{
					TISpaceFleetState fleetState = combatFleetController4.fleetState;
					int? num;
					if (fleetState == null)
					{
						num = null;
					}
					else
					{
						List<TISpaceShipState> ships = fleetState.ships;
						num = ((ships != null) ? new int?(ships.Count) : null);
					}
					int? num2 = num;
					int num3 = 0;
					flag3 = (num2.GetValueOrDefault() > num3) & (num2 != null);
				}
				if (flag3)
				{
					this.OpenFormationUI();
					this.formationReinforcementSwapPanel.SetActive(true);
				}
				else
				{
					this.ConfirmFormation();
					this.formationReinforcementSwapPanel.SetActive(false);
				}
			}
			else
			{
				this.formationReinforcementSwapPanel.SetActive(false);
			}
			this.SetGroupSelectionButtons(false);
		}

		// Token: 0x060062C0 RID: 25280 RVA: 0x002E11C8 File Offset: 0x002DF3C8
		public override void Hide()
		{
			base.Hide();
			this.friendlyShipList.SetListSize<FriendlyShipListItemController>(0, false, false);
			this.enemyShipList.SetListSize<EnemyShipListItemController>(0, false, false);
			this.leftHandCombatants.Clear();
			this.rightHandCombatants.Clear();
			this.SetGroupSelectionButtons(true);
			this.OnCloseFriendlyShipView(true);
			GameControl.eventManager.RemoveListener<CombatTargetedableStateSelected>(new EventManager.EventDelegate<CombatTargetedableStateSelected>(this.OnCombatTargetableStateSelected), null);
			GameControl.eventManager.RemoveListener<CombatTargetedableStateSwap>(new EventManager.EventDelegate<CombatTargetedableStateSwap>(this.OnCombatTargetableStateSwapped), null);
			GameControl.eventManager.RemoveListener<ShipDestroyed>(new EventManager.EventDelegate<ShipDestroyed>(this.OnShipRemoved), null);
			GameControl.eventManager.RemoveListener<FleetCommandExecuted>(new EventManager.EventDelegate<FleetCommandExecuted>(this.OnFleetCommandExecuted), null);
			GameControl.eventManager.RemoveListener<CompleteExtendRadiatorsEvent>(new EventManager.EventDelegate<CompleteExtendRadiatorsEvent>(this.OnRadiatorsExtended), null);
			GameControl.eventManager.RemoveListener<CompleteRetractRadiatorsEvent>(new EventManager.EventDelegate<CompleteRetractRadiatorsEvent>(this.OnRadiatorsRetracted), null);
			GameControl.eventManager.RemoveListener<HabModuleDestroyedInCombat>(new EventManager.EventDelegate<HabModuleDestroyedInCombat>(this.OnHabModuleDestroyed), null);
			GameControl.eventManager.RemoveListener<EndCombatStanceChanged>(new EventManager.EventDelegate<EndCombatStanceChanged>(this.SetEndBattleToggleSprite), null);
			GameControl.eventManager.RemoveListener<CombatEndTriggered>(new EventManager.EventDelegate<CombatEndTriggered>(this.OnCombatEndTriggered), null);
			GameControl.eventManager.RemoveListener<UIScaleSettingChange>(new EventManager.EventDelegate<UIScaleSettingChange>(this.OnUIScaleChanged), null);
		}

		// Token: 0x060062C1 RID: 25281 RVA: 0x002E1304 File Offset: 0x002DF504
		public override void Refresh()
		{
			if (TIGlobalValuesState.isSpaceCombatEnabled && !GameControl.handlingException)
			{
				bool flag = this.groupSelectedFriendlyShips.Count > 1;
				if (this.shipCommandsDataDirty)
				{
					this.UpdateCommandPanel(flag);
					this.shipCommandsDataDirty = false;
				}
				if (this.fleetCommandsDataDirty)
				{
					if (flag)
					{
						this.UpdateCommandPanel(flag);
					}
					this.UpdateFleetCommandPanel();
					this.fleetCommandsDataDirty = false;
				}
				if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl))
				{
					this.control = true;
				}
				if (Input.GetKeyUp(KeyCode.LeftControl) || Input.GetKeyUp(KeyCode.RightControl))
				{
					this.control = false;
				}
				if (this.control && Input.GetKeyUp(KeyCode.M))
				{
					BusManager.SetVolume(BusManager.Music, 0f);
				}
				if (Input.GetKeyUp(KeyCode.Escape))
				{
					if (this.groupSelectedFriendlyShips.Count > 0)
					{
						this.ClearGroupSelect();
						this.OnCloseFriendlyShipButtonClicked();
					}
					else if (!TIGlobalValuesState.GlobalValues.tutorialMode || !TutorialTip.TipVisible)
					{
						this.ToggleMainMenu();
					}
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.toggleFPSWidget, TIInputManager.KeyPressMode.Up))
				{
					this.ToggleFPSWidget();
				}
				this.UpdateReinforcementText();
			}
		}

		// Token: 0x060062C2 RID: 25282 RVA: 0x002E1420 File Offset: 0x002DF620
		public void PostCombatCleanup()
		{
			this.leftHandFleetController = null;
			this.rightHandFleetController = null;
			foreach (IShipCommand shipCommand in ShipCommandsManager.shipCommands)
			{
				this.commandButtons[shipCommand.IconPosition()].onClick.RemoveAllListeners();
			}
			foreach (IFleetCommand fleetCommand in ShipCommandsManager.fleetCommands)
			{
				this.fleetCommandButtons[fleetCommand.IconPosition()].onClick.RemoveAllListeners();
			}
			GeneralControlsController.ShutdownUIGlobalTargetingMode(base.activePlayer);
			this.ClearGroupSelect();
			this.battleLogController.PostCombatCleanup();
		}

		// Token: 0x060062C3 RID: 25283 RVA: 0x002E1508 File Offset: 0x002DF708
		public void ToggleMainMenu()
		{
			GameControl.eventManager.TriggerEvent(new CombatPauseMenuOpened(), null, Array.Empty<object>());
			if (base.canvasManager.OptionsScreen.Visible())
			{
				base.canvasManager.OptionsScreen.Hide();
				TIInputManager.acceptingInput = true;
				return;
			}
			base.canvasManager.OptionsScreen.Show();
			CodexController.HideCodexPanel();
			TIInputManager.acceptingInput = false;
		}

		// Token: 0x060062C4 RID: 25284 RVA: 0x002E1570 File Offset: 0x002DF770
		public void ToggleFPSWidget()
		{
			TMP_FrameRateCounter component = base.gameObject.GetComponent<TMP_FrameRateCounter>();
			if (component != null)
			{
				if (component.enabled)
				{
					component.Clear();
				}
				component.enabled = !component.enabled;
			}
		}

		// Token: 0x060062C5 RID: 25285 RVA: 0x002E15AF File Offset: 0x002DF7AF
		public void ToggleDebugHideUI()
		{
			this.debugHideUI = !this.debugHideUI;
		}

		// Token: 0x060062C6 RID: 25286 RVA: 0x002E15C0 File Offset: 0x002DF7C0
		private void SetupShipLists(List<CombatShipController> shipsToHighlight)
		{
			if (this.combatState.factions.Contains(base.activePlayer))
			{
				this.leftHandFaction = base.activePlayer;
			}
			else
			{
				this.leftHandFaction = this.combatState.factions[0];
			}
			this.rightHandFaction = this.combatState.factions.First<TIFactionState>((TIFactionState x) => x != this.leftHandFaction);
			List<CombatFleetController> list = new List<CombatFleetController>(this.combatMgr.fleetControllers);
			int num = 0;
			List<CombatantController> list2 = new List<CombatantController>();
			if (list.Any<CombatFleetController>((CombatFleetController x) => x.fleetState.faction == this.leftHandFaction))
			{
				this.leftHandFleetController = this.combatMgr.fleetControllers.Single<CombatFleetController>((CombatFleetController x) => x.fleetState.faction == this.leftHandFaction);
				this.leftHandFleetController.activeShipControllers = (from x in this.leftHandFleetController.activeShipControllers
					orderby x.ShipState.hull.length_m descending, x.ShipState.dryMass_kg descending
					select x).ToList<CombatShipController>();
				list2.AddRange(this.leftHandFleetController.activeShipControllers);
				list.Remove(this.leftHandFleetController);
				num += this.leftHandFleetController.activeShipControllers.Count;
			}
			int num2 = 0;
			List<CombatantController> list3 = new List<CombatantController>();
			if (list.Any<CombatFleetController>((CombatFleetController x) => x.fleetState.faction == this.rightHandFaction))
			{
				this.rightHandFleetController = this.combatMgr.fleetControllers.Single<CombatFleetController>((CombatFleetController x) => x.fleetState.faction == this.rightHandFaction);
				this.rightHandFleetController.activeShipControllers = (from x in this.rightHandFleetController.activeShipControllers
					orderby x.ShipState.hull.length_m descending, x.ShipState.dryMass_kg descending
					select x).ToList<CombatShipController>();
				list3.AddRange(this.rightHandFleetController.activeShipControllers);
				list.Remove(this.rightHandFleetController);
				num2 += this.rightHandFleetController.activeShipControllers.Count;
			}
			if (this.combatState.hab != null)
			{
				this.combatState.hab.ActiveCombatModules();
				if (this.combatState.hab.faction == this.leftHandFaction)
				{
					num += this.combatMgr.combatHabModuleControllers.Count;
					list2.AddRange(this.combatMgr.combatHabModuleControllers);
				}
				else
				{
					num2 += this.combatMgr.combatHabModuleControllers.Count;
					list3.AddRange(this.combatMgr.combatHabModuleControllers);
				}
			}
			List<CombatantController> list4 = new List<CombatantController>();
			for (int i = 0; i < list2.Count; i++)
			{
				if (!list2[i].isDestroyed)
				{
					list4.Add(list2[i]);
				}
				else
				{
					num--;
				}
			}
			int num3 = 0;
			this.friendlyShipList.SetListSize<FriendlyShipListItemController>(num, false, false);
			using (IEnumerator<object> enumerator = this.friendlyShipList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__168.<>p__0 == null)
					{
						SpaceCombatCanvasController.<>o__168.<>p__0 = CallSite<Func<CallSite, object, FriendlyShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FriendlyShipListItemController), typeof(SpaceCombatCanvasController)));
					}
					FriendlyShipListItemController friendlyShipListItemController = SpaceCombatCanvasController.<>o__168.<>p__0.Target(SpaceCombatCanvasController.<>o__168.<>p__0, enumerator.Current);
					friendlyShipListItemController.Init(this, list4[num3], num3);
					this.leftHandCombatants.Add(list4[num3], friendlyShipListItemController);
					list4[num3].UIController().InitializeForCombat(list4[num3], friendlyShipListItemController);
					if (!list4[num3].isDestroyed)
					{
						friendlyShipListItemController.gameObject.SetActive(true);
						if (shipsToHighlight != null && shipsToHighlight.Contains(list4[num3].ref_shipController))
						{
							friendlyShipListItemController.highlightObject.SetActive(true);
						}
					}
					num3++;
				}
			}
			this.friendlyShipListTransform.sizeDelta = new Vector2(this.friendlyShipListTransform.sizeDelta.x, Mathf.Min(base.Canvas.GetComponent<RectTransform>().sizeDelta.y, 106f * (float)num3 + 2f));
			list4 = new List<CombatantController>();
			for (int j = 0; j < list3.Count; j++)
			{
				if (!list3[j].isDestroyed)
				{
					list4.Add(list3[j]);
				}
				else
				{
					num2--;
				}
			}
			num3 = 0;
			this.enemyShipList.SetListSize<EnemyShipListItemController>(num2, false, false);
			using (IEnumerator<object> enumerator = this.enemyShipList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__168.<>p__1 == null)
					{
						SpaceCombatCanvasController.<>o__168.<>p__1 = CallSite<Func<CallSite, object, EnemyShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(EnemyShipListItemController), typeof(SpaceCombatCanvasController)));
					}
					EnemyShipListItemController enemyShipListItemController = SpaceCombatCanvasController.<>o__168.<>p__1.Target(SpaceCombatCanvasController.<>o__168.<>p__1, enumerator.Current);
					enemyShipListItemController.Init(this, list4[num3], num3);
					this.rightHandCombatants.Add(list4[num3], enemyShipListItemController);
					list4[num3].UIController().InitializeForCombat(list4[num3], enemyShipListItemController);
					if (!list4[num3].isDestroyed)
					{
						enemyShipListItemController.gameObject.SetActive(true);
						if (shipsToHighlight != null && shipsToHighlight.Contains(list4[num3].ref_shipController))
						{
							enemyShipListItemController.highlightObject.SetActive(true);
						}
					}
					num3++;
				}
			}
			this.enemyShipListTransform.sizeDelta = new Vector2(this.enemyShipListTransform.sizeDelta.x, Mathf.Min(base.Canvas.GetComponent<RectTransform>().sizeDelta.y, 108f * (float)num3 + 2f));
		}

		// Token: 0x060062C7 RID: 25287 RVA: 0x002E1BD0 File Offset: 0x002DFDD0
		private void OnHabModuleDestroyed(HabModuleDestroyedInCombat e)
		{
			this.OnCombatantRemoved(e.habModule);
		}

		// Token: 0x060062C8 RID: 25288 RVA: 0x002E1BE0 File Offset: 0x002DFDE0
		private void OnShipRemoved(ShipDestroyed e)
		{
			if (e.ship == this.selectedFriendlyShipState)
			{
				this.OnCloseFriendlyShipView(false);
			}
			CombatShipController combatShipController = this.groupSelectedFriendlyShips.Where<CombatShipController>((CombatShipController o) => o.ShipState == e.ship).FirstOrDefault<CombatShipController>();
			if (combatShipController != null)
			{
				this.groupSelectedFriendlyShips.Remove(combatShipController);
			}
			this.shipCommandsDataDirty = true;
			this.fleetCommandsDataDirty = true;
			this.OnCombatantRemoved(e.ship);
			bool flag = true;
			CombatFleetController combatFleetController = this.leftHandFleetController;
			this.UpdateReinforcementPanel(flag, (combatFleetController != null) ? combatFleetController.reinforcements : null, GameControl.spaceCombat.GetAvailableReinforcementsCount(this.leftHandFaction));
			bool flag2 = false;
			CombatFleetController combatFleetController2 = this.rightHandFleetController;
			this.UpdateReinforcementPanel(flag2, (combatFleetController2 != null) ? combatFleetController2.reinforcements : null, GameControl.spaceCombat.GetAvailableReinforcementsCount(this.rightHandFaction));
		}

		// Token: 0x060062C9 RID: 25289 RVA: 0x002E1CC0 File Offset: 0x002DFEC0
		private void OnCombatantRemoved(CombatTargetableState combatantState)
		{
			CombatantController combatantController = this.combatMgr.combatantLookup[combatantState];
			if (this.leftHandCombatants.ContainsKey(combatantController))
			{
				this.leftHandCombatants[combatantController].gameObject.SetActive(false);
				int num = 0;
				foreach (FriendlyShipListItemController friendlyShipListItemController in this.leftHandCombatants.Values)
				{
					if (friendlyShipListItemController != null && friendlyShipListItemController.gameObject != null && friendlyShipListItemController.gameObject.activeSelf)
					{
						num++;
					}
				}
				this.friendlyShipListTransform.sizeDelta = new Vector2(this.friendlyShipListTransform.sizeDelta.x, Mathf.Min(base.Canvas.GetComponent<RectTransform>().sizeDelta.y, 106f * (float)num + 2f));
			}
			else if (this.rightHandCombatants.ContainsKey(combatantController))
			{
				this.rightHandCombatants[combatantController].gameObject.SetActive(false);
				int num2 = 0;
				foreach (EnemyShipListItemController enemyShipListItemController in this.rightHandCombatants.Values)
				{
					if (enemyShipListItemController != null && enemyShipListItemController.gameObject != null && enemyShipListItemController.gameObject.activeSelf)
					{
						num2++;
					}
				}
				this.enemyShipListTransform.sizeDelta = new Vector2(this.enemyShipListTransform.sizeDelta.x, Mathf.Min(base.Canvas.GetComponent<RectTransform>().sizeDelta.y, 108f * (float)num2 + 2f));
			}
			if (this.groupSelectedFriendlyShips.Count > 0 && this.groupSelectedFriendlyShips.Contains(combatantController))
			{
				this.RemoveShipFromGroupSelect(combatantController);
			}
		}

		// Token: 0x060062CA RID: 25290 RVA: 0x002E1EC0 File Offset: 0x002E00C0
		private void OnFleetCommandExecuted(FleetCommandExecuted e)
		{
			this.fleetCommandsDataDirty = true;
		}

		// Token: 0x060062CB RID: 25291 RVA: 0x002E1EC9 File Offset: 0x002E00C9
		private void OnUIScaleChanged(UIScaleSettingChange e)
		{
			base.StartCoroutine(this.RefreshUIScale());
		}

		// Token: 0x060062CC RID: 25292 RVA: 0x002E1ED8 File Offset: 0x002E00D8
		private IEnumerator RefreshUIScale()
		{
			yield return null;
			this.friendlyShipListTransform.sizeDelta = new Vector2(this.friendlyShipListTransform.sizeDelta.x, Mathf.Min(base.Canvas.GetComponent<RectTransform>().sizeDelta.y, 106f * (float)this.friendlyShipList.size + 2f));
			this.enemyShipListTransform.sizeDelta = new Vector2(this.enemyShipListTransform.sizeDelta.x, Mathf.Min(base.Canvas.GetComponent<RectTransform>().sizeDelta.y, 108f * (float)this.enemyShipList.size + 2f));
			yield break;
		}

		// Token: 0x060062CD RID: 25293 RVA: 0x002E1EE7 File Offset: 0x002E00E7
		private IEnumerator ShowMainTutorialDelayed()
		{
			yield return null;
			this.ShowMainTutorial();
			yield break;
		}

		// Token: 0x060062CE RID: 25294 RVA: 0x002E1EF6 File Offset: 0x002E00F6
		private void ShowMainTutorial()
		{
			this.waypointTutorialController.ShowTutorialTips(CampaignMilestone.UITutorial_SpaceCombatCanvas_Waypoints, false, true);
		}

		// Token: 0x060062CF RID: 25295 RVA: 0x002E1F0A File Offset: 0x002E010A
		private void ShowShipSelectedTutorial()
		{
			if (TIGlobalValuesState.GlobalValues.tutorialMode && !TutorialTip.TipVisible)
			{
				this.spaceCombat_ShipSelectedUITutorialController.ShowTutorialTips(CampaignMilestone.UITutorial_SpaceCombatCanvas_FriendlyShipDetail, false, true);
			}
		}

		// Token: 0x060062D0 RID: 25296 RVA: 0x002E1F31 File Offset: 0x002E0131
		private void ShowFormationTutorial()
		{
			this.formationTutorialController.ShowTutorialTips(CampaignMilestone.UITutorial_SpaceCombatCanvas_Formations, false, true);
		}

		// Token: 0x060062D1 RID: 25297 RVA: 0x002E1F48 File Offset: 0x002E0148
		private void UpdateReinforcementText()
		{
			if (this.playerReinforcementEntryTextTimer >= 0f)
			{
				this.playerReinforcementEntryTextTimer -= Time.deltaTime;
				if (this.playerReinforcementEntryTextTimer <= 0f)
				{
					this.playerReinforcementEntryText.SetText("");
				}
			}
			if (this.aiReinforcementEntryTextTimer >= 0f)
			{
				this.aiReinforcementEntryTextTimer -= Time.deltaTime;
				if (this.aiReinforcementEntryTextTimer <= 0f)
				{
					this.aiReinforcementEntryText.SetText("");
				}
			}
		}

		// Token: 0x060062D2 RID: 25298 RVA: 0x002E1FD0 File Offset: 0x002E01D0
		public void UpdateReinforcmentTimerText(float value, bool isPlayer)
		{
			if (isPlayer)
			{
				if (!this.playerReinforcementTimerText.gameObject.activeInHierarchy)
				{
					this.playerReinforcementTimerText.gameObject.SetActive(true);
				}
				this.playerReinforcementTimerText.SetText(Loc.T("UI.SpaceCombat.ReinforcementsTimer", new object[] { value.ToString() }));
				return;
			}
			if (!this.aiReinforcementTimerText.gameObject.activeInHierarchy)
			{
				this.aiReinforcementTimerText.gameObject.SetActive(true);
			}
			this.aiReinforcementTimerText.SetText(Loc.T("UI.SpaceCombat.ReinforcementsTimer", new object[] { value.ToString() }));
		}

		// Token: 0x060062D3 RID: 25299 RVA: 0x002E2071 File Offset: 0x002E0271
		public void ShowReinforcementTimer(bool value, bool isPlayer)
		{
			if (isPlayer)
			{
				this.playerReinforcementTimerText.gameObject.SetActive(value);
				return;
			}
			this.aiReinforcementTimerText.gameObject.SetActive(value);
		}

		// Token: 0x060062D4 RID: 25300 RVA: 0x002E209C File Offset: 0x002E029C
		public void UpdateReinforcementUI(TIFactionState faction, CombatFleetController controller, List<CombatShipController> ships)
		{
			if (faction == base.activePlayer)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_IncomingComms", false, false);
				this.playerReinforcementEntryText.SetText(new StringBuilder(ships[0].ShipState.hull.displayName).Append(" ").Append(ships[0].ShipState.GetDisplayName(faction)).Append(Loc.T("UI.SpaceCombat.ReinforceEntry")));
				this.playerReinforcementEntryTextTimer = this.ReinforcementEntryTextTime;
			}
			else
			{
				this.aiReinforcementEntryText.SetText(new StringBuilder(ships[0].ShipState.hull.displayName).Append(" ").Append(ships[0].ShipState.GetDisplayName(faction)).Append(Loc.T("UI.SpaceCombat.ReinforceEntry")));
				this.aiReinforcementEntryTextTimer = this.ReinforcementEntryTextTime;
			}
			this.UpdateReinforcementPanel(faction == base.activePlayer, controller.reinforcements, this.combatMgr.GetAvailableReinforcementsCount(faction));
			this.UpdateCombatShipList(ships);
			if (faction == base.activePlayer)
			{
				this.SetReinforcementReorderList(false);
			}
		}

		// Token: 0x060062D5 RID: 25301 RVA: 0x002E21CC File Offset: 0x002E03CC
		private string UpdateReinforcementTooltip(IList<TISpaceShipState> reinforcingShips = null, int availableReinforcementCount = -1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.Reinforcements")).AppendLine("");
			int num = 0;
			for (;;)
			{
				int num2 = num;
				int? num3 = ((reinforcingShips != null) ? new int?(reinforcingShips.Count) : null);
				if (!((num2 < num3.GetValueOrDefault()) & (num3 != null)))
				{
					break;
				}
				if (num < availableReinforcementCount)
				{
					stringBuilder.Append(Loc.T("UI.SpaceCombat.ReinforcementReady"));
				}
				stringBuilder.AppendLine(new StringBuilder(reinforcingShips[num].hull.displayName).Append(" ").Append(reinforcingShips[num].GetDisplayName(base.activePlayer)).ToString());
				num++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060062D6 RID: 25302 RVA: 0x002E2294 File Offset: 0x002E0494
		private void UpdateReinforcementPanel(bool isPlayer, IList<TISpaceShipState> reinforcingShips = null, int availableReinforcementCount = -1)
		{
			if (isPlayer)
			{
				if (reinforcingShips == null || reinforcingShips.Count == 0)
				{
					this.playerReinforcmentButton.gameObject.SetActive(false);
					this.playerReinforcmentButton.interactable = false;
					this.CloseReinforcementReorderPanel();
					return;
				}
				if (availableReinforcementCount > 0)
				{
					this.playerReinforcmentButton.interactable = true;
				}
				else
				{
					this.playerReinforcmentButton.interactable = false;
				}
				this.playerReinforcmentButton.gameObject.SetActive(true);
				this.playerReinforcementTooltip.SetDelegate("BodyText", () => this.UpdateReinforcementTooltip(reinforcingShips, availableReinforcementCount));
				this.playerReinforcementTotal.SetText(reinforcingShips.Count.ToString());
				this.playerReinforcementReadyCount.SetText(availableReinforcementCount.ToString());
				return;
			}
			else
			{
				if (reinforcingShips == null || reinforcingShips.Count == 0)
				{
					this.enemyReinforcmentButtonGO.SetActive(false);
					return;
				}
				this.enemyReinforcmentButtonGO.SetActive(true);
				this.enemyReinforcementTooltip.SetDelegate("BodyText", () => this.UpdateReinforcementTooltip(reinforcingShips, availableReinforcementCount));
				this.enemyReinforcementQty.SetText(reinforcingShips.Count.ToString());
				return;
			}
		}

		// Token: 0x060062D7 RID: 25303 RVA: 0x002E23E8 File Offset: 0x002E05E8
		private void UpdateCombatShipList(List<CombatShipController> shipsToHighlight)
		{
			this.friendlyShipList.SetListSize<FriendlyShipListItemController>(0, false, false);
			this.enemyShipList.SetListSize<EnemyShipListItemController>(0, false, false);
			this.leftHandCombatants.Clear();
			this.rightHandCombatants.Clear();
			this.SetupShipLists(shipsToHighlight);
			if (this.selectedFriendlyShip != null)
			{
				using (IEnumerator<object> enumerator = this.enemyShipList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (SpaceCombatCanvasController.<>o__185.<>p__0 == null)
						{
							SpaceCombatCanvasController.<>o__185.<>p__0 = CallSite<Func<CallSite, object, EnemyShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(EnemyShipListItemController), typeof(SpaceCombatCanvasController)));
						}
						SpaceCombatCanvasController.<>o__185.<>p__0.Target(SpaceCombatCanvasController.<>o__185.<>p__0, enumerator.Current).OnPlayerShipSelected();
					}
				}
			}
		}

		// Token: 0x060062D8 RID: 25304 RVA: 0x002E24BC File Offset: 0x002E06BC
		public void OnReinforcementButtonPressed()
		{
			this.combatMgr.SendInPlayerReinforcements();
			this.playerReinforcmentButton.interactable = false;
		}

		// Token: 0x060062D9 RID: 25305 RVA: 0x002E24D5 File Offset: 0x002E06D5
		public void OnPressOpenReorderReinforcementButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.OpenReinforcementReorderPanel();
		}

		// Token: 0x060062DA RID: 25306 RVA: 0x002E24E9 File Offset: 0x002E06E9
		private void OpenReinforcementReorderPanel()
		{
			this.openReinforcementsReorderPanelButtonObject.SetActive(false);
			this.closeReinforcementsReorderPanelButtonObject.SetActive(true);
			this.reinforcementReorderPanel.SetActive(this.leftHandFleetController.reinforcements.Count > 0);
		}

		// Token: 0x060062DB RID: 25307 RVA: 0x002E2521 File Offset: 0x002E0721
		public void OnPressCloseReorderReinforcementButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.CloseReinforcementReorderPanel();
		}

		// Token: 0x060062DC RID: 25308 RVA: 0x002E2535 File Offset: 0x002E0735
		private void CloseReinforcementReorderPanel()
		{
			GameObject gameObject = this.openReinforcementsReorderPanelButtonObject;
			CombatFleetController combatFleetController = this.leftHandFleetController;
			gameObject.SetActive(combatFleetController != null && combatFleetController.reinforcements.Count > 0);
			this.closeReinforcementsReorderPanelButtonObject.SetActive(false);
			this.reinforcementReorderPanel.SetActive(false);
		}

		// Token: 0x060062DD RID: 25309 RVA: 0x002E2574 File Offset: 0x002E0774
		public void SetReinforcementReorderList(bool startup)
		{
			this.reinforcementListItems = new Dictionary<TISpaceShipState, ReinforcementReorderListItemController>();
			if (this.leftHandFleetController != null)
			{
				this.reinforcementReorderList.SetListSize<ReinforcementReorderListItemController>(this.leftHandFleetController.reinforcements.Count, false, false);
			}
			else
			{
				this.reinforcementReorderList.SetListSize<ReinforcementReorderListItemController>(0, false, false);
			}
			int num = 0;
			using (IEnumerator<object> enumerator = this.reinforcementReorderList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__192.<>p__0 == null)
					{
						SpaceCombatCanvasController.<>o__192.<>p__0 = CallSite<Func<CallSite, object, ReinforcementReorderListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ReinforcementReorderListItemController), typeof(SpaceCombatCanvasController)));
					}
					ReinforcementReorderListItemController reinforcementReorderListItemController = SpaceCombatCanvasController.<>o__192.<>p__0.Target(SpaceCombatCanvasController.<>o__192.<>p__0, enumerator.Current);
					reinforcementReorderListItemController.SetListItem(this.leftHandFleetController.reinforcements[num], this);
					this.reinforcementListItems.Add(this.leftHandFleetController.reinforcements[num], reinforcementReorderListItemController);
					num++;
				}
			}
			if (startup)
			{
				this.CloseReinforcementReorderPanel();
			}
		}

		// Token: 0x060062DE RID: 25310 RVA: 0x002E2684 File Offset: 0x002E0884
		public void RepositionShipInReinforcements(TISpaceShipState ship, int order)
		{
			if (order >= 9999)
			{
				this.leftHandFleetController.reinforcements.Remove(ship);
				this.leftHandFleetController.reinforcements.Add(ship);
				this.reinforcementListItems[ship].transform.SetAsLastSibling();
			}
			else if (order <= -9999)
			{
				this.leftHandFleetController.reinforcements.Remove(ship);
				this.leftHandFleetController.reinforcements.Insert(0, ship);
				this.reinforcementListItems[ship].transform.SetAsFirstSibling();
			}
			else
			{
				int num = Mathf.Clamp(Mathf.Max(0, this.leftHandFleetController.reinforcements.IndexOf(ship)) + order, 0, this.leftHandFleetController.reinforcements.Count);
				this.leftHandFleetController.reinforcements.Remove(ship);
				this.leftHandFleetController.reinforcements.Insert(num, ship);
				this.reinforcementListItems[ship].transform.SetSiblingIndex(num);
			}
			using (IEnumerator<object> enumerator = this.reinforcementReorderList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__193.<>p__0 == null)
					{
						SpaceCombatCanvasController.<>o__193.<>p__0 = CallSite<Func<CallSite, object, ReinforcementReorderListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ReinforcementReorderListItemController), typeof(SpaceCombatCanvasController)));
					}
					SpaceCombatCanvasController.<>o__193.<>p__0.Target(SpaceCombatCanvasController.<>o__193.<>p__0, enumerator.Current).SetReorderButtonsInteractable();
				}
			}
		}

		// Token: 0x060062DF RID: 25311 RVA: 0x002E2804 File Offset: 0x002E0A04
		private void OnCombatTargetableStateSelected(CombatTargetedableStateSelected e)
		{
			if (e.target != null && TIInputManager.acceptingInput)
			{
				if (GeneralControlsController.UIPlayerInTargetingMode)
				{
					return;
				}
				TISpaceShipState tispaceShipState = e.target.GetTargetableState() as TISpaceShipState;
				if (((tispaceShipState != null) ? tispaceShipState.faction : null) == base.activePlayer)
				{
					if (TIInputManager.IsControlKeyDown)
					{
						this.DeselectShip(this.combatMgr.combatantLookup[tispaceShipState]);
						return;
					}
					if (TIInputManager.IsAltKeyDown)
					{
						this.SelectAllShipsOfClass(tispaceShipState, !e.boxSelected);
						return;
					}
					this.NewFriendlyShipSelected(this.combatMgr.combatantLookup[tispaceShipState], true, e.boxSelected, e.isGroupSelectPrimarySelection);
				}
			}
		}

		// Token: 0x060062E0 RID: 25312 RVA: 0x002E28B4 File Offset: 0x002E0AB4
		private void OnCombatTargetableStateSwapped(CombatTargetedableStateSwap e)
		{
			if (e.target != null && TIInputManager.acceptingInput)
			{
				TISpaceShipState tispaceShipState = e.target.GetTargetableState() as TISpaceShipState;
				if (((tispaceShipState != null) ? tispaceShipState.faction : null) == base.activePlayer)
				{
					this.NewFriendlyShipSelected(this.combatMgr.combatantLookup[tispaceShipState], false, false, false);
				}
			}
		}

		// Token: 0x060062E1 RID: 25313 RVA: 0x002E2914 File Offset: 0x002E0B14
		public void DeselectShip(CombatantController combatantController)
		{
			CombatShipController ref_shipController = combatantController.ref_shipController;
			if (!this.combatMgr.waypointsVisible && this.selectedFriendlyShip != null && combatantController == this.selectedFriendlyShip)
			{
				this.selectedFriendlyShip.SetWaypointVisualization(false);
			}
			if (this.groupSelectedFriendlyShips.Contains(ref_shipController))
			{
				this.RemoveShipFromGroupSelect(ref_shipController);
				if (this.selectedFriendlyShip == combatantController && this.groupSelectedFriendlyShips.Count > 0)
				{
					this.ClearShipUI(ref_shipController);
					this.SelectPrimaryShip(this.groupSelectedFriendlyShips[0]);
					return;
				}
				if (this.groupSelectedFriendlyShips.Count == 0)
				{
					this.OnCloseFriendlyShipButtonClicked();
					this.ClearGroupSelect();
					return;
				}
			}
			else if (this.selectedFriendlyShip == combatantController)
			{
				this.OnCloseFriendlyShipButtonClicked();
			}
		}

		// Token: 0x060062E2 RID: 25314 RVA: 0x002E29D8 File Offset: 0x002E0BD8
		private void NewFriendlyShipSelected(CombatantController combatantController, bool openPanel = true, bool isAddingFromBoxSelect = false, bool isGroupSelectPrimarySelection = false)
		{
			this.isFleetCommandCardPanelOpen = false;
			CombatShipController ref_shipController = combatantController.ref_shipController;
			CombatShipController combatShipController = this.selectedFriendlyShip;
			if (!isAddingFromBoxSelect || (isAddingFromBoxSelect && isGroupSelectPrimarySelection))
			{
				if (this.selectedFriendlyShip != null)
				{
					this.ClearShipUI(this.selectedFriendlyShip);
				}
				if (ref_shipController != null && !ref_shipController.isDestroyed)
				{
					this.SelectPrimaryShip(ref_shipController);
				}
			}
			this.HandleGroupSelect(combatantController, combatShipController, isAddingFromBoxSelect);
		}

		// Token: 0x060062E3 RID: 25315 RVA: 0x002E2A40 File Offset: 0x002E0C40
		private void SelectAllShipsOfClass(TISpaceShipState selectedShipState, bool clearPrevGroup = true)
		{
			if (clearPrevGroup)
			{
				this.ClearGroupSelect();
			}
			List<CombatShipController> list = new List<CombatShipController>();
			foreach (CombatShipController combatShipController in this.leftHandFleetController.activeShipControllers)
			{
				if (selectedShipState.template.fullClassName.Equals(combatShipController.ShipState.template.fullClassName))
				{
					list.Add(combatShipController);
					if (combatShipController.ShipState == selectedShipState)
					{
						this.NewFriendlyShipSelected(combatShipController, true, true, true);
					}
					else
					{
						this.NewFriendlyShipSelected(combatShipController, true, true, false);
					}
				}
			}
		}

		// Token: 0x060062E4 RID: 25316 RVA: 0x002E2AE8 File Offset: 0x002E0CE8
		public void SelectPrimaryShip(CombatShipController shipController)
		{
			this.selectedFriendlyShip = shipController;
			this.selectedFriendlyShipState = shipController.ShipState;
			this.selectedFriendlyShip.ModelController.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.GreenSquare);
			this.selectedFriendlyShip.UIController().maintainAnimation = true;
			this.selectedFriendlyShip.ModelController.StartSelectionAnimation();
			using (IEnumerator<object> enumerator = this.friendlyShipList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__199.<>p__0 == null)
					{
						SpaceCombatCanvasController.<>o__199.<>p__0 = CallSite<Func<CallSite, object, FriendlyShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FriendlyShipListItemController), typeof(SpaceCombatCanvasController)));
					}
					FriendlyShipListItemController friendlyShipListItemController = SpaceCombatCanvasController.<>o__199.<>p__0.Target(SpaceCombatCanvasController.<>o__199.<>p__0, enumerator.Current);
					if (friendlyShipListItemController.combatantController.GetCombatantType() == IDamageableType.Ship && friendlyShipListItemController.combatantController.ref_shipController.ShipState.ID == this.selectedFriendlyShip.ShipState.ID)
					{
						friendlyShipListItemController.SetPrimarySelected(true);
						break;
					}
				}
			}
			using (IEnumerator<object> enumerator = this.enemyShipList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__199.<>p__1 == null)
					{
						SpaceCombatCanvasController.<>o__199.<>p__1 = CallSite<Func<CallSite, object, EnemyShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(EnemyShipListItemController), typeof(SpaceCombatCanvasController)));
					}
					SpaceCombatCanvasController.<>o__199.<>p__1.Target(SpaceCombatCanvasController.<>o__199.<>p__1, enumerator.Current).OnPlayerShipSelected();
				}
			}
			if (this.selectedFriendlyShip.primaryTarget != null && this.selectedFriendlyShip.primaryTarget.GetCombatantType() == IDamageableType.Ship)
			{
				this.selectedFriendlyShip.primaryTarget.ref_shipController.ModelController.StartSelectionAnimation();
				this.selectedFriendlyShip.primaryTarget.UIController().maintainAnimation = true;
				(this.selectedFriendlyShip.primaryTarget.UIController().combatantListItemController as EnemyShipListItemController).OnPrimaryTargetSelected();
			}
			if (this.selectedFriendlyShip.primaryTarget != null && this.selectedFriendlyShip.primaryTarget.GetCombatantType() == IDamageableType.StationModule)
			{
				(this.selectedFriendlyShip.primaryTarget.UIController().combatantListItemController as EnemyShipListItemController).OnPrimaryTargetSelected();
			}
			if (this.selectedFriendlyShip.maneuverTarget != null)
			{
				this.selectedFriendlyShip.maneuverTarget.UIController().combatantListItemController.OnManeuverTargetSelected();
			}
			this.SetSelectedShipPanel();
			if (!this.selectedShipPanel.enabled)
			{
				this.selectedShipPanel.enabled = true;
			}
			this.selectedFriendlyShip.SetWaypointVisualization(true);
		}

		// Token: 0x060062E5 RID: 25317 RVA: 0x002E2D88 File Offset: 0x002E0F88
		public void OnCloseFriendlyShipButtonClicked()
		{
			this.isFleetCommandCardPanelOpen = true;
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseLarge", false, false);
			this.OnCloseFriendlyShipView(false);
		}

		// Token: 0x060062E6 RID: 25318 RVA: 0x002E2DA4 File Offset: 0x002E0FA4
		public void ClearShipUI(CombatShipController shipController)
		{
			if (shipController == null)
			{
				return;
			}
			shipController.ModelController.StopSelectionAnimation();
			shipController.ModelController.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.CyanSquare);
			shipController.UIController().maintainAnimation = false;
			if (shipController.visualizationController.UIController != null)
			{
				shipController.visualizationController.UIController.DisableWeaponRangeVisualizations();
			}
			using (IEnumerator<object> enumerator = this.friendlyShipList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__201.<>p__0 == null)
					{
						SpaceCombatCanvasController.<>o__201.<>p__0 = CallSite<Func<CallSite, object, FriendlyShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FriendlyShipListItemController), typeof(SpaceCombatCanvasController)));
					}
					FriendlyShipListItemController friendlyShipListItemController = SpaceCombatCanvasController.<>o__201.<>p__0.Target(SpaceCombatCanvasController.<>o__201.<>p__0, enumerator.Current);
					if (friendlyShipListItemController.combatantController.GetCombatantType() == IDamageableType.Ship && friendlyShipListItemController.combatantController.ref_shipController.ShipState.ID == shipController.ShipState.ID)
					{
						friendlyShipListItemController.SetPrimarySelected(false);
					}
				}
			}
			using (IEnumerator<object> enumerator = this.enemyShipList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__201.<>p__1 == null)
					{
						SpaceCombatCanvasController.<>o__201.<>p__1 = CallSite<Func<CallSite, object, EnemyShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(EnemyShipListItemController), typeof(SpaceCombatCanvasController)));
					}
					SpaceCombatCanvasController.<>o__201.<>p__1.Target(SpaceCombatCanvasController.<>o__201.<>p__1, enumerator.Current).OnShipSelectionCleared();
				}
			}
			if (shipController.primaryTarget != null)
			{
				if (shipController.primaryTarget.GetCombatantType() == IDamageableType.Ship)
				{
					shipController.primaryTarget.ref_shipController.ModelController.StopSelectionAnimation();
					shipController.primaryTarget.UIController().maintainAnimation = false;
					(shipController.primaryTarget.UIController().combatantListItemController as EnemyShipListItemController).ClearPrimaryTarget();
				}
				else if (shipController.primaryTarget.GetCombatantType() == IDamageableType.StationModule)
				{
					(shipController.primaryTarget.UIController().combatantListItemController as EnemyShipListItemController).ClearPrimaryTarget();
				}
			}
			if (shipController.maneuverTarget != null)
			{
				shipController.maneuverTarget.UIController().combatantListItemController.ClearManeuverTarget();
			}
			if (!this.combatMgr.waypointsVisible)
			{
				shipController.SetWaypointVisualization(this.groupSelectedFriendlyShips.Count > 0 && this.groupSelectedFriendlyShips.Contains(shipController));
			}
		}

		// Token: 0x060062E7 RID: 25319 RVA: 0x002E3010 File Offset: 0x002E1210
		public void OnCloseFriendlyShipView(bool skipTutorial = false)
		{
			if (this.selectedFriendlyShip != null)
			{
				this.ClearShipUI(this.selectedFriendlyShip);
				this.selectedFriendlyShip = null;
				this.selectedFriendlyShipState = null;
			}
			this.RemoveFriendlyShipListeners();
			this.selectedShipPanel.enabled = false;
			if (!skipTutorial)
			{
				this.ShowMainTutorial();
			}
		}

		// Token: 0x060062E8 RID: 25320 RVA: 0x002E3060 File Offset: 0x002E1260
		private void HandleGroupSelect(CombatantController combatantController, CombatantController previousSelectedShip, bool isAddingFromBoxSelect)
		{
			if (isAddingFromBoxSelect)
			{
				this.groupSelectedFriendlyShips.AddUnique(combatantController.ref_shipController);
				this.UpdateGroupSelectUI();
			}
			else if (TIInputManager.IsShiftKeyDown && !this.groupSelectedFriendlyShips.Contains(combatantController.ref_shipController))
			{
				if (previousSelectedShip != null)
				{
					this.groupSelectedFriendlyShips.AddUnique(previousSelectedShip.ref_shipController);
				}
				this.groupSelectedFriendlyShips.AddUnique(combatantController.ref_shipController);
				this.UpdateGroupSelectUI();
			}
			else if (!TIInputManager.IsShiftKeyDown && this.groupSelectedFriendlyShips.Count > 0)
			{
				this.ClearGroupSelect();
			}
			this.UpdateCommandPanel(this.groupSelectedFriendlyShips.Count > 1);
		}

		// Token: 0x060062E9 RID: 25321 RVA: 0x002E3108 File Offset: 0x002E1308
		public void UpdateGroupSelectUI()
		{
			foreach (CombatShipController combatShipController in this.groupSelectedFriendlyShips)
			{
				combatShipController.ModelController.StartGroupSelectionAnimation();
				using (IEnumerator<object> enumerator2 = this.friendlyShipList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (SpaceCombatCanvasController.<>o__204.<>p__0 == null)
						{
							SpaceCombatCanvasController.<>o__204.<>p__0 = CallSite<Func<CallSite, object, FriendlyShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FriendlyShipListItemController), typeof(SpaceCombatCanvasController)));
						}
						FriendlyShipListItemController friendlyShipListItemController = SpaceCombatCanvasController.<>o__204.<>p__0.Target(SpaceCombatCanvasController.<>o__204.<>p__0, enumerator2.Current);
						if (friendlyShipListItemController.combatantController.GetCombatantType() == IDamageableType.Ship && friendlyShipListItemController.combatantController.ref_shipController.ShipState.ID == combatShipController.ShipState.ID)
						{
							friendlyShipListItemController.SetGroupSelected(true);
						}
					}
				}
				combatShipController.SetWaypointVisualization(true);
			}
			this.UpdateFleetCommandPanel();
			this.UpdateCommandPanel(this.groupSelectedFriendlyShips.Count > 1);
			this.UpdateGroupConstraints();
		}

		// Token: 0x060062EA RID: 25322 RVA: 0x002E3244 File Offset: 0x002E1444
		public void ClearGroupSelect()
		{
			foreach (CombatShipController combatShipController in this.groupSelectedFriendlyShips)
			{
				combatShipController.ModelController.StopGroupSelectionAnimation();
				combatShipController._waypointNavigationController.ClearWaypointGizmos();
				if (!this.combatMgr.waypointsVisible && this.selectedFriendlyShip != combatShipController)
				{
					combatShipController.SetWaypointVisualization(false);
				}
				using (IEnumerator<object> enumerator2 = this.friendlyShipList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (SpaceCombatCanvasController.<>o__205.<>p__0 == null)
						{
							SpaceCombatCanvasController.<>o__205.<>p__0 = CallSite<Func<CallSite, object, FriendlyShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FriendlyShipListItemController), typeof(SpaceCombatCanvasController)));
						}
						FriendlyShipListItemController friendlyShipListItemController = SpaceCombatCanvasController.<>o__205.<>p__0.Target(SpaceCombatCanvasController.<>o__205.<>p__0, enumerator2.Current);
						if (friendlyShipListItemController.combatantController.GetCombatantType() == IDamageableType.Ship && friendlyShipListItemController.combatantController.ref_shipController.ShipState.ID == combatShipController.ShipState.ID)
						{
							friendlyShipListItemController.SetGroupSelected(false);
						}
					}
				}
			}
			this.groupSelectedFriendlyShips.Clear();
			this.UpdateFleetCommandPanel();
			this.UpdateCommandPanel(false);
			this.UpdateGroupConstraints();
		}

		// Token: 0x060062EB RID: 25323 RVA: 0x002E33A4 File Offset: 0x002E15A4
		private void RemoveShipFromGroupSelect(CombatantController combatantController)
		{
			combatantController.ref_shipController.ModelController.StopGroupSelectionAnimation();
			if (!this.combatMgr.waypointsVisible)
			{
				combatantController.ref_shipController.SetWaypointVisualization(false);
			}
			using (IEnumerator<object> enumerator = this.friendlyShipList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__206.<>p__0 == null)
					{
						SpaceCombatCanvasController.<>o__206.<>p__0 = CallSite<Func<CallSite, object, FriendlyShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FriendlyShipListItemController), typeof(SpaceCombatCanvasController)));
					}
					FriendlyShipListItemController friendlyShipListItemController = SpaceCombatCanvasController.<>o__206.<>p__0.Target(SpaceCombatCanvasController.<>o__206.<>p__0, enumerator.Current);
					if (friendlyShipListItemController.combatantController.GetCombatantType() == IDamageableType.Ship && friendlyShipListItemController.combatantController.ref_shipController.ShipState.ID == combatantController.ref_shipController.ShipState.ID)
					{
						friendlyShipListItemController.SetGroupSelected(false);
						break;
					}
				}
			}
			this.groupSelectedFriendlyShips.Remove(combatantController.ref_shipController);
			this.UpdateFleetCommandPanel();
			this.UpdateCommandPanel(this.groupSelectedFriendlyShips.Count > 1);
			this.UpdateGroupConstraints();
		}

		// Token: 0x060062EC RID: 25324 RVA: 0x002E34D0 File Offset: 0x002E16D0
		private void UpdateGroupConstraints()
		{
			this._groupConstraints = TIUtilities.GetAccelerationConstraintsForGroup(this.groupSelectedFriendlyShips, false);
		}

		// Token: 0x060062ED RID: 25325 RVA: 0x002E34E4 File Offset: 0x002E16E4
		public List<TISpaceShipState> GetBatchofShips(TISpaceShipState ship, SpaceCombatCanvasController.ChangeCommandScopeMode inputType)
		{
			List<TISpaceShipState> list = new List<TISpaceShipState>();
			switch (inputType)
			{
			default:
				list.Add(ship);
				return list;
			case SpaceCombatCanvasController.ChangeCommandScopeMode.AllShipsInGroup:
			{
				using (List<CombatShipController>.Enumerator enumerator = this.groupSelectedFriendlyShips.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CombatShipController combatShipController = enumerator.Current;
						list.Add(combatShipController.ShipState);
					}
					return list;
				}
				break;
			}
			case SpaceCombatCanvasController.ChangeCommandScopeMode.AllShipsOfClass:
				break;
			case SpaceCombatCanvasController.ChangeCommandScopeMode.AllShipsInFleet:
				goto IL_00C5;
			}
			using (IEnumerator<CombatShipController> enumerator2 = this.leftHandFleetController.activeShipControllers.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					CombatShipController combatShipController2 = enumerator2.Current;
					if (ship.template.fullClassName.Equals(combatShipController2.ShipState.template.fullClassName))
					{
						list.Add(combatShipController2.ShipState);
					}
				}
				return list;
			}
			IL_00C5:
			list.AddRange(this.leftHandFleetController.activeShipControllers.Select<CombatShipController, TISpaceShipState>((CombatShipController x) => x.ShipState));
			return list;
		}

		// Token: 0x060062EE RID: 25326 RVA: 0x002E3608 File Offset: 0x002E1808
		private void AddFriendlyShipListeners()
		{
			GameControl.eventManager.AddListener<ShipPartDamageChange>(new EventManager.EventDelegate<ShipPartDamageChange>(this.UpdateForDamageChange), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.UpdateForDamageChange), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipPowerSystemsChargeChange>(new EventManager.EventDelegate<ShipPowerSystemsChargeChange>(this.SetPowerStoragePosition), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipHeatChange>(new EventManager.EventDelegate<ShipHeatChange>(this.SetHeatPosition), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipWeaponModeChanged>(new EventManager.EventDelegate<ShipWeaponModeChanged>(this.OnWeaponModeChanged), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipWeaponFired>(new EventManager.EventDelegate<ShipWeaponFired>(this.OnWeaponFired), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipAIControlChange>(new EventManager.EventDelegate<ShipAIControlChange>(this.OnAIControlChange), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipCommandExecuted>(new EventManager.EventDelegate<ShipCommandExecuted>(this.OnCommandExecuted), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipPrimaryTargetSelected>(new EventManager.EventDelegate<ShipPrimaryTargetSelected>(this.OnPrimaryTargetSelected), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipDeltaVChange>(new EventManager.EventDelegate<ShipDeltaVChange>(this.OnDeltaVChange), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<CombatShipPropulsionValuesUpdated>(new EventManager.EventDelegate<CombatShipPropulsionValuesUpdated>(this.OnPropulsionValuesUpdated), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<CombatManeuverComplete>(new EventManager.EventDelegate<CombatManeuverComplete>(this.OnCombatManeuverComplete), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<CombatCollisionAvoidanceStatusChange>(new EventManager.EventDelegate<CombatCollisionAvoidanceStatusChange>(this.OnCollisionStatusUpdate), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipPartBeingRepaired>(new EventManager.EventDelegate<ShipPartBeingRepaired>(this.OnPartBeingRepaired), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipPartNoLongerBeingRepaired>(new EventManager.EventDelegate<ShipPartNoLongerBeingRepaired>(this.OnPartNoLongerBeingRepaired), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipSystemBeingRepaired>(new EventManager.EventDelegate<ShipSystemBeingRepaired>(this.OnSystemBeingRepaired), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipSystemNoLongerBeingRepaired>(new EventManager.EventDelegate<ShipSystemNoLongerBeingRepaired>(this.OnSystemNoLongerBeingRepaired), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<ShipOfficerKilled>(new EventManager.EventDelegate<ShipOfficerKilled>(this.OnShipOfficerKilled), null, this.selectedFriendlyShip, false, false);
			GameControl.eventManager.AddListener<ShipDamageControlRotationStatusChanged>(new EventManager.EventDelegate<ShipDamageControlRotationStatusChanged>(this.OnShipDamageControlRotationStatusChanged), null, this.selectedFriendlyShipState, false, false);
			GameControl.eventManager.AddListener<CombatShipGroupChange>(new EventManager.EventDelegate<CombatShipGroupChange>(this.OnShipGroupChanged), null, null, false, false);
		}

		// Token: 0x060062EF RID: 25327 RVA: 0x002E387C File Offset: 0x002E1A7C
		private void RemoveFriendlyShipListeners()
		{
			GameControl.eventManager.RemoveListener<ShipPowerSystemsChargeChange>(new EventManager.EventDelegate<ShipPowerSystemsChargeChange>(this.SetPowerStoragePosition), null);
			GameControl.eventManager.RemoveListener<ShipHeatChange>(new EventManager.EventDelegate<ShipHeatChange>(this.SetHeatPosition), null);
			GameControl.eventManager.RemoveListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.UpdateForDamageChange), null);
			GameControl.eventManager.RemoveListener<ShipPartDamageChange>(new EventManager.EventDelegate<ShipPartDamageChange>(this.UpdateForDamageChange), null);
			GameControl.eventManager.RemoveListener<ShipWeaponModeChanged>(new EventManager.EventDelegate<ShipWeaponModeChanged>(this.OnWeaponModeChanged), null);
			GameControl.eventManager.RemoveListener<ShipWeaponFired>(new EventManager.EventDelegate<ShipWeaponFired>(this.OnWeaponFired), null);
			GameControl.eventManager.RemoveListener<ShipAIControlChange>(new EventManager.EventDelegate<ShipAIControlChange>(this.OnAIControlChange), null);
			GameControl.eventManager.RemoveListener<ShipCommandExecuted>(new EventManager.EventDelegate<ShipCommandExecuted>(this.OnCommandExecuted), null);
			GameControl.eventManager.RemoveListener<ShipPrimaryTargetSelected>(new EventManager.EventDelegate<ShipPrimaryTargetSelected>(this.OnPrimaryTargetSelected), null);
			GameControl.eventManager.RemoveListener<ShipDeltaVChange>(new EventManager.EventDelegate<ShipDeltaVChange>(this.OnDeltaVChange), null);
			GameControl.eventManager.RemoveListener<CombatShipPropulsionValuesUpdated>(new EventManager.EventDelegate<CombatShipPropulsionValuesUpdated>(this.OnPropulsionValuesUpdated), null);
			GameControl.eventManager.RemoveListener<CombatManeuverComplete>(new EventManager.EventDelegate<CombatManeuverComplete>(this.OnCombatManeuverComplete), null);
			GameControl.eventManager.RemoveListener<CombatCollisionAvoidanceStatusChange>(new EventManager.EventDelegate<CombatCollisionAvoidanceStatusChange>(this.OnCollisionStatusUpdate), null);
			GameControl.eventManager.RemoveListener<ShipPartBeingRepaired>(new EventManager.EventDelegate<ShipPartBeingRepaired>(this.OnPartBeingRepaired), null);
			GameControl.eventManager.RemoveListener<ShipPartNoLongerBeingRepaired>(new EventManager.EventDelegate<ShipPartNoLongerBeingRepaired>(this.OnPartNoLongerBeingRepaired), null);
			GameControl.eventManager.RemoveListener<ShipSystemBeingRepaired>(new EventManager.EventDelegate<ShipSystemBeingRepaired>(this.OnSystemBeingRepaired), null);
			GameControl.eventManager.RemoveListener<ShipSystemNoLongerBeingRepaired>(new EventManager.EventDelegate<ShipSystemNoLongerBeingRepaired>(this.OnSystemNoLongerBeingRepaired), null);
			GameControl.eventManager.RemoveListener<ShipOfficerKilled>(new EventManager.EventDelegate<ShipOfficerKilled>(this.OnShipOfficerKilled), null);
			GameControl.eventManager.RemoveListener<ShipDamageControlRotationStatusChanged>(new EventManager.EventDelegate<ShipDamageControlRotationStatusChanged>(this.OnShipDamageControlRotationStatusChanged), null);
			GameControl.eventManager.RemoveListener<CombatShipGroupChange>(new EventManager.EventDelegate<CombatShipGroupChange>(this.OnShipGroupChanged), null);
		}

		// Token: 0x060062F0 RID: 25328 RVA: 0x002E3A58 File Offset: 0x002E1C58
		public void SetBatteryCapacityPosition()
		{
			this.selectedShipCurrentBatteryCapacity_y = this.batteryYBottom + this.selectedFriendlyShipState.availablePowerStorageFraction * this.batteryYRange;
			this.selectedShipCurrentBatteryCapacity.transform.localPosition = new Vector3(this.selectedShipCurrentBatteryCapacity.transform.localPosition.x, this.selectedShipCurrentBatteryCapacity_y, this.selectedShipCurrentBatteryCapacity.transform.localPosition.z);
			this.selectedShipCurrentBatteryCapacity.color = ((this.selectedFriendlyShipState.CurrentBatteryCapacity_GJ() <= 0f) ? Color.red : Color.white);
		}

		// Token: 0x060062F1 RID: 25329 RVA: 0x002E3AF2 File Offset: 0x002E1CF2
		public void SetPowerStoragePosition(ShipPowerSystemsChargeChange e)
		{
			this.SetBatteryChargePosition();
		}

		// Token: 0x060062F2 RID: 25330 RVA: 0x002E3AFC File Offset: 0x002E1CFC
		public void SetBatteryChargePosition()
		{
			float availablePowerFraction = this.selectedFriendlyShipState.availablePowerFraction;
			this.selectedShipCurrentBatteryCharge_y = this.batteryYBottom + availablePowerFraction * this.batteryYRange;
			this.selectedShipCurrentBatteryCharge.transform.localPosition = new Vector3(this.selectedShipCurrentBatteryCharge.transform.localPosition.x, this.selectedShipCurrentBatteryCharge_y, this.selectedShipCurrentBatteryCharge.transform.localPosition.z);
			this.selectedShipCurrentBatteryCharge.color = ((availablePowerFraction <= 0.1f) ? Color.red : ((availablePowerFraction <= 0.3f) ? Color.yellow : Color.white));
			this.selectedShipBatteryAlert.enabled = availablePowerFraction <= 0.3f;
			if (availablePowerFraction <= 0.1f)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui/ICO_critical", this.selectedShipBatteryAlert);
				return;
			}
			if (availablePowerFraction <= 0.3f)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui/ICO_warning", this.selectedShipBatteryAlert);
			}
		}

		// Token: 0x060062F3 RID: 25331 RVA: 0x002E3BEE File Offset: 0x002E1DEE
		public void SetHeatPosition(ShipHeatChange e)
		{
			if (TIGameState.Valid(e.ship))
			{
				this.SetHeatPosition();
			}
		}

		// Token: 0x060062F4 RID: 25332 RVA: 0x002E3C04 File Offset: 0x002E1E04
		public void SetHeatPosition()
		{
			if (TIGameState.Valid(this.selectedFriendlyShipState))
			{
				float num = Mathf.Min(this.selectedFriendlyShipState.heatFraction, 1f);
				this.selectedShipCurrentHeat_y = this.heatYBottom + num * this.HeatYRange;
				this.selectedShipCurrentHeat.transform.localPosition = new Vector3(this.selectedShipCurrentHeat.transform.localPosition.x, this.selectedShipCurrentHeat_y, this.selectedShipCurrentHeat.transform.localPosition.z);
				float num2 = this.selectedFriendlyShipState.heatCapFraction - num;
				this.selectedShipCurrentHeat.color = ((num2 <= 0.15f) ? Color.red : ((num2 <= 0.45f) ? Color.yellow : Color.cyan));
				this.selectedShipHeatAlert.enabled = num2 <= 0.15f;
				if (num2 <= 0f)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment("ui/ICO_critical", this.selectedShipHeatAlert);
				}
				else if (num2 <= 0.15f)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment("ui/ICO_warning", this.selectedShipHeatAlert);
				}
				SpaceCombatCanvasController.SetHeatIcon(this.selectedFriendlyShipState, this.selectedShipHeatIcon, this.selectedShipCoolingIcon);
			}
		}

		// Token: 0x060062F5 RID: 25333 RVA: 0x002E3D38 File Offset: 0x002E1F38
		public void SetHeatCapacityPosition()
		{
			if (TIGameState.Valid(this.selectedFriendlyShipState))
			{
				this.selectedShipCurrentHeatCapacity_y = this.heatYBottom + this.selectedFriendlyShipState.heatCapFraction * this.HeatYRange;
				this.selectedShipCurrentHeatCapacity.transform.localPosition = new Vector3(this.selectedShipCurrentHeatCapacity.transform.localPosition.x, this.selectedShipCurrentHeatCapacity_y, this.selectedShipCurrentHeatCapacity.transform.localPosition.z);
				this.selectedShipCurrentHeatCapacity.color = ((this.selectedFriendlyShipState.radiatorsExtended && !this.selectedFriendlyShipState.PartDestroyed(this.selectedFriendlyShipState.radiatorModule)) ? Color.white : Color.red);
				SpaceCombatCanvasController.SetHeatIcon(this.selectedFriendlyShipState, this.selectedShipHeatIcon, this.selectedShipCoolingIcon);
			}
		}

		// Token: 0x060062F6 RID: 25334 RVA: 0x002E3E0C File Offset: 0x002E200C
		public void UpdateVelocityValue()
		{
			float magnitude = this.selectedFriendlyShip.velocityVector_kps.magnitude;
			if (magnitude < 1f)
			{
				this.velocityText.SetText(Loc.T("UI.SpaceCombat.velocity_mps", new object[] { (magnitude * 1000f).ToString("N0") }));
				return;
			}
			this.velocityText.SetText(Loc.T("UI.SpaceCombat.velocity_kps", new object[] { magnitude.ToString("N2") }));
		}

		// Token: 0x060062F7 RID: 25335 RVA: 0x002E3E92 File Offset: 0x002E2092
		public void UpdateAccelerationValue()
		{
			this.accelerationText.SetText(FleetsScreenController.accelerationStr((double)this.selectedFriendlyShip.ShipState.combatAcceleration_gs, true, false, true));
		}

		// Token: 0x060062F8 RID: 25336 RVA: 0x002E3EB8 File Offset: 0x002E20B8
		private string DeltaVTooltip()
		{
			return Loc.T("UI.SpaceCombat.DeltaVTooltip", new object[] { TIUtilities.FormatBigOrSmallNumber(this.selectedFriendlyShip.ShipState.AvailableDeltaVForCombat_kps(), 1, 7, 0, false, false) });
		}

		// Token: 0x060062F9 RID: 25337 RVA: 0x002E3EF2 File Offset: 0x002E20F2
		public void OnDeltaVChange(ShipDeltaVChange e)
		{
			this.OnDeltaVChange();
		}

		// Token: 0x060062FA RID: 25338 RVA: 0x002E3EFC File Offset: 0x002E20FC
		public void OnDeltaVChange()
		{
			float num = this.selectedFriendlyShipState.AvailableDeltaVForCombat_kps();
			this.currentDeltaVCoverImage.sizeDelta = new Vector2(this.currentDeltaVCoverMaxWidth * (1f - num / this.combatState.maxDeltaVAvailableForCombat_kps[this.selectedFriendlyShipState]), this.currentDeltaVCoverImage.sizeDelta.y);
			this.UpdateVelocityValue();
			this.currentDeltaVText.SetText(Loc.T("UI.SpaceCombat.DeltaV", new object[] { TIUtilities.FormatBigOrSmallNumber(num, 1, 1, 0, false, false) }));
			this.selectedShipDeltaVAlert.enabled = num <= 0f;
			if (num <= 0f)
			{
				this.fleetCommandsDataDirty = true;
				this.shipCommandsDataDirty = true;
			}
		}

		// Token: 0x060062FB RID: 25339 RVA: 0x002E3FB5 File Offset: 0x002E21B5
		public void OnShipDamageControlRotationStatusChanged(ShipDamageControlRotationStatusChanged e)
		{
			this.SetDamageControlIcons();
		}

		// Token: 0x060062FC RID: 25340 RVA: 0x002E3FC0 File Offset: 0x002E21C0
		public void OnPrimaryTargetSelected(ShipPrimaryTargetSelected e)
		{
			if (this.selectedFriendlyShip.oldPrimaryTarget != null)
			{
				CombatShipController ref_shipController = this.selectedFriendlyShip.oldPrimaryTarget.ref_shipController;
				if (ref_shipController != null)
				{
					ref_shipController.ModelController.StopSelectionAnimation();
				}
				this.selectedFriendlyShip.oldPrimaryTarget.UIController().maintainAnimation = false;
			}
			this.SetPrimaryTargetText();
			this.fleetCommandsDataDirty = true;
			if (this.selectedFriendlyShip.primaryTarget != null)
			{
				CombatShipController ref_shipController2 = this.selectedFriendlyShip.primaryTarget.ref_shipController;
				if (ref_shipController2 != null)
				{
					ref_shipController2.ModelController.StartSelectionAnimation();
				}
				this.selectedFriendlyShip.primaryTarget.UIController().maintainAnimation = true;
			}
		}

		// Token: 0x060062FD RID: 25341 RVA: 0x002E4078 File Offset: 0x002E2278
		public void SetPrimaryTargetText()
		{
			if (this.selectedFriendlyShipState.combatPrimaryTarget == null)
			{
				this.selectedShipPrimaryTargetText.SetText(Loc.T("UI.SpaceCombat.NoPrimaryTarget"));
				return;
			}
			this.selectedShipPrimaryTargetText.SetText(Loc.T("UI.SpaceCombat.PrimaryTarget", new object[] { this.selectedFriendlyShipState.combatPrimaryTarget.GetTargetableState().displayName }));
		}

		// Token: 0x060062FE RID: 25342 RVA: 0x002E40DC File Offset: 0x002E22DC
		public static void SetHeatIcon(TISpaceShipState ship, Image icon, Image coolingIcon)
		{
			float num = ship.heatCapFraction - ship.heatFraction;
			if (ship.overheated)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_thermo_D", icon);
			}
			else if (num <= 0.15f)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_thermo_C", icon);
			}
			else if (num <= 0.45f)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_thermo_B", icon);
			}
			else
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("ui_spacecombat/ICO_battle_thermo_A", icon);
			}
			coolingIcon.enabled = ship.cooling;
		}

		// Token: 0x060062FF RID: 25343 RVA: 0x002E4164 File Offset: 0x002E2364
		public void UpdateForDamageChange(ShipSystemDamageChange e)
		{
			this.systemDamageGrid[e.system].TookDamage(e.systemRepaired);
			this.systemDamageGrid[e.system].UpdateListItem();
			ShipSystem system = e.system;
			if (system != ShipSystem.PowerCoupling)
			{
				if (system == ShipSystem.DriveCoupling || system - ShipSystem.PowerPlant <= 1)
				{
					this.UpdateAccelerationValue();
				}
			}
			else
			{
				this.SetBatteryCapacityPosition();
			}
			this.fleetCommandsDataDirty = true;
		}

		// Token: 0x06006300 RID: 25344 RVA: 0x002E41D0 File Offset: 0x002E23D0
		public void UpdateForDamageChange(ShipPartDamageChange e)
		{
			this.moduleDamageGrid[e.partData].TookDamage(e.partRepaired);
			this.moduleDamageGrid[e.partData].UpdateListItem();
			if (e.partData.moduleTemplate is TIHeatSinkTemplate || e.partData.moduleTemplate is TIRadiatorTemplate)
			{
				this.SetHeatPosition();
				this.SetHeatCapacityPosition();
				SpaceCombatCanvasController.SetHeatIcon(this.selectedFriendlyShipState, this.selectedShipHeatIcon, this.selectedShipCoolingIcon);
			}
			else if (e.partData.moduleTemplate is TIBatteryTemplate)
			{
				this.SetBatteryChargePosition();
				this.SetBatteryCapacityPosition();
			}
			this.fleetCommandsDataDirty = true;
			if (this.selectedFriendlyShip != null && e.ship == this.selectedFriendlyShip.ShipState)
			{
				this.shipCommandsDataDirty = true;
			}
		}

		// Token: 0x06006301 RID: 25345 RVA: 0x002E42AA File Offset: 0x002E24AA
		public void OnArmorHit(ShipArmorFacingStruckInCombat e)
		{
		}

		// Token: 0x06006302 RID: 25346 RVA: 0x002E42AC File Offset: 0x002E24AC
		public void SetDamageControlIcons()
		{
			foreach (DamagedShipPartData damagedShipPartData in this.selectedFriendlyShip.ShipState.prevPartsBeingRepaired)
			{
				this.moduleDamageGrid[damagedShipPartData.module].SetRepairStatus(true, this.selectedFriendlyShip.ShipState.isDamageControlSuspended);
			}
			foreach (ShipSystem shipSystem in this.selectedFriendlyShip.ShipState.prevSystemsBeingRepaired)
			{
				this.systemDamageGrid[shipSystem].SetRepairStatus(true, this.selectedFriendlyShip.ShipState.isDamageControlSuspended);
			}
		}

		// Token: 0x06006303 RID: 25347 RVA: 0x002E4390 File Offset: 0x002E2590
		public void OnPartBeingRepaired(ShipPartBeingRepaired e)
		{
			this.moduleDamageGrid[e.partData].SetRepairStatus(true, this.selectedFriendlyShip.ShipState.isDamageControlSuspended);
		}

		// Token: 0x06006304 RID: 25348 RVA: 0x002E43B9 File Offset: 0x002E25B9
		public void OnPartNoLongerBeingRepaired(ShipPartNoLongerBeingRepaired e)
		{
			this.moduleDamageGrid[e.partData].SetRepairStatus(false, this.selectedFriendlyShip.ShipState.isDamageControlSuspended);
		}

		// Token: 0x06006305 RID: 25349 RVA: 0x002E43E2 File Offset: 0x002E25E2
		public void OnSystemBeingRepaired(ShipSystemBeingRepaired e)
		{
			this.systemDamageGrid[e.system].SetRepairStatus(true, this.selectedFriendlyShip.ShipState.isDamageControlSuspended);
		}

		// Token: 0x06006306 RID: 25350 RVA: 0x002E440B File Offset: 0x002E260B
		public void OnSystemNoLongerBeingRepaired(ShipSystemNoLongerBeingRepaired e)
		{
			this.systemDamageGrid[e.system].SetRepairStatus(false, this.selectedFriendlyShip.ShipState.isDamageControlSuspended);
		}

		// Token: 0x06006307 RID: 25351 RVA: 0x002E4434 File Offset: 0x002E2634
		public void OnAIControlChange(ShipAIControlChange e)
		{
			foreach (ShipWeaponUIController shipWeaponUIController in this.weaponUIControllers.Values)
			{
				shipWeaponUIController.UpdateStatus();
			}
			this.fleetCommandsDataDirty = true;
		}

		// Token: 0x06006308 RID: 25352 RVA: 0x002E4490 File Offset: 0x002E2690
		public void OnWeaponModeChanged(ShipWeaponModeChanged e)
		{
			this.weaponUIControllers[e.weaponData].UpdateFireMode();
		}

		// Token: 0x06006309 RID: 25353 RVA: 0x002E44A8 File Offset: 0x002E26A8
		public void OnWeaponFired(ShipWeaponFired e)
		{
			this.weaponUIControllers[e.weaponData].UpdateGridItem();
		}

		// Token: 0x0600630A RID: 25354 RVA: 0x002E44C0 File Offset: 0x002E26C0
		public void OnCommandExecuted(ShipCommandExecuted e)
		{
			this.shipCommandsDataDirty = true;
			this.fleetCommandsDataDirty = true;
			if (e.command.TriggersManeuver)
			{
				SpaceCombatCanvasController.UpdateManeuverList(this.selectedFriendlyShipState, this.selectedFriendlyShip, this.maneuverList);
			}
		}

		// Token: 0x0600630B RID: 25355 RVA: 0x002E44F4 File Offset: 0x002E26F4
		public void OnCombatManeuverComplete(CombatManeuverComplete e)
		{
			SpaceCombatCanvasController.UpdateManeuverList(this.selectedFriendlyShipState, this.selectedFriendlyShip, this.maneuverList);
			this.shipCommandsDataDirty = true;
			this.fleetCommandsDataDirty = true;
		}

		// Token: 0x0600630C RID: 25356 RVA: 0x002E451B File Offset: 0x002E271B
		public void OnCollisionStatusUpdate(CombatCollisionAvoidanceStatusChange e)
		{
			SpaceCombatCanvasController.UpdateManeuverList(this.selectedFriendlyShipState, this.selectedFriendlyShip, this.maneuverList);
		}

		// Token: 0x0600630D RID: 25357 RVA: 0x002E4534 File Offset: 0x002E2734
		public void OnRadiatorsExtended(CompleteExtendRadiatorsEvent e)
		{
			if (((e.ship != null) & (e.ship.fleet != null)) && base.activePlayer == e.ship.faction)
			{
				this.fleetCommandsDataDirty = true;
				if (this.selectedFriendlyShip != null && e.ship == this.selectedFriendlyShip.ShipState)
				{
					this.SetSelectedShipRadiators();
					this.shipCommandsDataDirty = true;
				}
			}
		}

		// Token: 0x0600630E RID: 25358 RVA: 0x002E45B4 File Offset: 0x002E27B4
		public void OnRadiatorsRetracted(CompleteRetractRadiatorsEvent e)
		{
			if (base.activePlayer == e.ship.faction)
			{
				this.fleetCommandsDataDirty = true;
				if (this.selectedFriendlyShip != null && e.ship == this.selectedFriendlyShip.ShipState)
				{
					this.SetSelectedShipRadiators();
					this.shipCommandsDataDirty = true;
				}
			}
		}

		// Token: 0x0600630F RID: 25359 RVA: 0x002E4614 File Offset: 0x002E2814
		public void SetSelectedShipRadiators()
		{
			if (!this.selectedFriendlyShipState.hull.simpleHull)
			{
				if (this.selectedFriendlyShipState.radiatorsExtended)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(this.selectedFriendlyShipState.radiators.largecombatUI_On(this.selectedFriendlyShipState.hull, this.selectedFriendlyShipState.template.hullAppearanceIndex), this.selectedShipRadiators);
				}
				else
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(this.selectedFriendlyShipState.radiators.largecombatUI_Off(this.selectedFriendlyShipState.hull, this.selectedFriendlyShipState.template.hullAppearanceIndex), this.selectedShipRadiators);
				}
				this.selectedShipRadiators.gameObject.SetActive(true);
				return;
			}
			this.selectedShipRadiators.gameObject.SetActive(false);
		}

		// Token: 0x06006310 RID: 25360 RVA: 0x002E46DE File Offset: 0x002E28DE
		public void OnPropulsionValuesUpdated(CombatShipPropulsionValuesUpdated e)
		{
			this.UpdateAccelerationValue();
			this.OnDeltaVChange();
			if (this.selectedFriendlyShip.ShipState.ManeuverEffectivenessRatio == 0f)
			{
				this.shipCommandsDataDirty = true;
				this.fleetCommandsDataDirty = true;
			}
		}

		// Token: 0x06006311 RID: 25361 RVA: 0x002E4714 File Offset: 0x002E2914
		public static Vector2Int GetModuleDamageControllerPosition(TISpaceShipState ship, ModuleDataEntry module)
		{
			return new Vector2Int(ship.hull.shipModuleSlots[module.slotIndex].slotPosition.x * 2, ship.hull.shipModuleSlots[module.slotIndex].slotPosition.y);
		}

		// Token: 0x06006312 RID: 25362 RVA: 0x002E4774 File Offset: 0x002E2974
		public static Vector2Int GetSystemDamageControllerPosition(TISpaceShipState ship, ShipSystem shipSystem)
		{
			switch (shipSystem)
			{
			case ShipSystem.NoseStructure:
				return new Vector2Int(ship.hull.shipModuleSlots.Max<TIShipHullTemplate.ShipModuleSlot>((TIShipHullTemplate.ShipModuleSlot x) => x.x) * 2, 7);
			case ShipSystem.CentralStructure:
				return new Vector2Int(9, 7);
			case ShipSystem.TailStructure:
				return new Vector2Int(ship.hull.GetUniqueSlotCoordinates(ShipModuleSlotType.Drive).x * 2, 7);
			case ShipSystem.Bridge:
				return new Vector2Int(9, 3);
			case ShipSystem.FireControl:
				return new Vector2Int(9, 4);
			case ShipSystem.SystemsReactor:
				return new Vector2Int(11, 3);
			case ShipSystem.PowerCoupling:
			{
				Vector2Int uniqueSlotCoordinates = ship.hull.GetUniqueSlotCoordinates(ShipModuleSlotType.PowerPlant);
				return new Vector2Int(uniqueSlotCoordinates.x * 2 + 1, uniqueSlotCoordinates.y);
			}
			case ShipSystem.DriveCoupling:
			{
				Vector2Int uniqueSlotCoordinates2 = ship.hull.GetUniqueSlotCoordinates(ShipModuleSlotType.Drive);
				return new Vector2Int(uniqueSlotCoordinates2.x * 2 + 1, uniqueSlotCoordinates2.y);
			}
			case ShipSystem.VectorThrusters:
			{
				Vector2Int uniqueSlotCoordinates3 = ship.hull.GetUniqueSlotCoordinates(ShipModuleSlotType.Drive);
				return new Vector2Int(uniqueSlotCoordinates3.x * 2 + 1, uniqueSlotCoordinates3.y + 1);
			}
			case ShipSystem.LifeSupportMain:
				return new Vector2Int(7, 4);
			case ShipSystem.LifeSupportBackup:
				return new Vector2Int(7, 2);
			case ShipSystem.DamageControl:
				return new Vector2Int(9, 2);
			case ShipSystem.Propellant:
			{
				Vector2Int uniqueSlotCoordinates4 = ship.hull.GetUniqueSlotCoordinates(ShipModuleSlotType.Drive);
				return new Vector2Int(uniqueSlotCoordinates4.x * 2 + 1, uniqueSlotCoordinates4.y - 1);
			}
			case ShipSystem.Sensors:
				return new Vector2Int(7, 3);
			case ShipSystem.Radiators:
			{
				Vector2Int uniqueSlotCoordinates5 = ship.hull.GetUniqueSlotCoordinates(ShipModuleSlotType.Radiator);
				return new Vector2Int(uniqueSlotCoordinates5.x * 2, uniqueSlotCoordinates5.y);
			}
			case ShipSystem.PowerPlant:
			{
				Vector2Int uniqueSlotCoordinates6 = ship.hull.GetUniqueSlotCoordinates(ShipModuleSlotType.PowerPlant);
				return new Vector2Int(uniqueSlotCoordinates6.x * 2, uniqueSlotCoordinates6.y);
			}
			case ShipSystem.Drive:
			{
				Vector2Int uniqueSlotCoordinates7 = ship.hull.GetUniqueSlotCoordinates(ShipModuleSlotType.Drive);
				return new Vector2Int(uniqueSlotCoordinates7.x * 2, uniqueSlotCoordinates7.y);
			}
			}
			return default(Vector2Int);
		}

		// Token: 0x06006313 RID: 25363 RVA: 0x002E4988 File Offset: 0x002E2B88
		public void UpdateCommandPanel(bool groupSelected)
		{
			this.commandButtons.ForEach(delegate(Button x)
			{
				x.enabled = false;
			});
			this.commandButtons.ForEach(delegate(Button x)
			{
				x.image.enabled = false;
			});
			this.commandTooltips.ForEach(delegate(TooltipTrigger x)
			{
				x.enabled = false;
			});
			if (groupSelected)
			{
				this.UpdateCommandPanelForGroup();
				return;
			}
			this.UpdateCommandPanelForSingleShip();
		}

		// Token: 0x06006314 RID: 25364 RVA: 0x002E4A24 File Offset: 0x002E2C24
		private void UpdateCommandPanelForSingleShip()
		{
			using (List<IShipCommand>.Enumerator enumerator = ShipCommandsManager.shipCommands.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IShipCommand command = enumerator.Current;
					if (this.selectedFriendlyShipState != null && command.CommandVisibleToActor(this.selectedFriendlyShipState))
					{
						Button button = this.commandButtons[command.IconPosition()];
						if (button.transition == Selectable.Transition.SpriteSwap)
						{
							SpriteState spriteState = new SpriteState
							{
								highlightedSprite = this.commandIconCache[command.GetTemplate().dataName].commandSprite_on,
								pressedSprite = this.commandIconCache[command.GetTemplate().dataName].commandSprite_on
							};
							button.spriteState = spriteState;
						}
						button.image.sprite = this.commandIconCache[command.GetTemplate().dataName].commandSprite_off;
						button.enabled = true;
						button.image.enabled = true;
						button.onClick.RemoveAllListeners();
						this.commandTooltips[command.IconPosition()].enabled = true;
						this.commandTooltips[command.IconPosition()].SetDelegate("BodyText", () => command.GetTooltipText(this.selectedFriendlyShipState));
						if (command.ActorCanPerformCommand(this.selectedFriendlyShipState))
						{
							button.onClick.AddListener(delegate
							{
								AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_ExecuteShipCommand", false, false);
							});
							button.interactable = true;
							if (command.RequiresTarget())
							{
								button.onClick.AddListener(delegate
								{
									(command as IShipCommandWithTarget).InitiateTargeting(this.selectedFriendlyShipState);
								});
							}
							else
							{
								button.onClick.AddListener(delegate
								{
									command.OnCommandExecute(this.selectedFriendlyShipState, null);
								});
							}
						}
						else
						{
							button.interactable = false;
						}
						button.image.color = (button.interactable ? new Color(1f, 1f, 1f, 1f) : new Color(1f, 1f, 1f, 0.2f));
					}
				}
			}
			this.isDisplayingGroupCommands = false;
			this.commandsTargetText.SetText(Loc.T("UI.SpaceCombat.CommandTarget.Single"));
			if (this.groupSelectedFriendlyShips.Count <= 1)
			{
				this.commandSpinnerLeft.gameObject.SetActive(false);
				this.commandSpinnerRight.gameObject.SetActive(false);
			}
		}

		// Token: 0x06006315 RID: 25365 RVA: 0x002E4CE8 File Offset: 0x002E2EE8
		private void UpdateCommandPanelForGroup()
		{
			List<TISpaceShipState> shipsToRecieveGroupCommands = new List<TISpaceShipState>();
			if (this.groupSelectedFriendlyShips.Count > 1)
			{
				shipsToRecieveGroupCommands = (from x in this.groupSelectedFriendlyShips
					select x.GetCombatantState() as TISpaceShipState into y
					where y != null && !y.ShipDestroyed() && !y.hasDisengaged
					select y).ToList<TISpaceShipState>();
			}
			else
			{
				Debug.LogError("No Group Selected, Should not be attempting to update command panel for group");
			}
			using (List<IFleetCommand>.Enumerator enumerator = ShipCommandsManager.fleetCommands.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IFleetCommand command = enumerator.Current;
					if (this.selectedFriendlyShipState != null && command.CommandVisibleToPlayer(shipsToRecieveGroupCommands))
					{
						Button button = this.commandButtons[command.IconPosition()];
						if (button.transition == Selectable.Transition.SpriteSwap)
						{
							SpriteState spriteState = new SpriteState
							{
								highlightedSprite = this.commandIconCache[command.GetTemplate().dataName].commandSprite_on,
								pressedSprite = this.commandIconCache[command.GetTemplate().dataName].commandSprite_on
							};
							button.spriteState = spriteState;
						}
						button.image.sprite = this.commandIconCache[command.GetTemplate().dataName].commandSprite_off;
						button.enabled = true;
						button.image.enabled = true;
						button.image.color = Color.red;
						button.onClick.RemoveAllListeners();
						this.commandTooltips[command.IconPosition()].enabled = true;
						this.commandTooltips[command.IconPosition()].SetDelegate("BodyText", () => command.GetTooltipText(true));
						if (command.PlayerCanIssueCommand(shipsToRecieveGroupCommands))
						{
							button.onClick.AddListener(delegate
							{
								AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_ExecuteFleetCommand", false, false);
							});
							button.interactable = true;
							if (command.RequiresTarget())
							{
								button.onClick.AddListener(delegate
								{
									(command as IFleetCommandWithTarget).InitiateTargeting(shipsToRecieveGroupCommands);
								});
							}
							else
							{
								button.onClick.AddListener(delegate
								{
									command.OnExecuteFleetCommand(shipsToRecieveGroupCommands, null);
								});
							}
						}
						else
						{
							button.interactable = false;
						}
						button.image.color = (button.interactable ? new Color(1f, 1f, 1f, 1f) : new Color(1f, 1f, 1f, 0.2f));
					}
				}
			}
			this.isDisplayingGroupCommands = true;
			this.commandsTargetText.SetText(Loc.T("UI.SpaceCombat.CommandTarget.Group"));
			this.commandSpinnerLeft.gameObject.SetActive(true);
			this.commandSpinnerRight.gameObject.SetActive(true);
		}

		// Token: 0x06006316 RID: 25366 RVA: 0x002E5040 File Offset: 0x002E3240
		public void ToggleTargetForCommandButtonPanel()
		{
			if (this.isDisplayingGroupCommands)
			{
				this.UpdateCommandPanelForSingleShip();
				return;
			}
			this.UpdateCommandPanelForGroup();
		}

		// Token: 0x06006317 RID: 25367 RVA: 0x002E5058 File Offset: 0x002E3258
		public void ToggleShipManeuverPanel()
		{
			if (!this.shipManeuverPanel.activeInHierarchy)
			{
				this.shipCommandsDataDirty = true;
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
				this.shipManeuverPanel.SetActive(true);
				this.isManeuverPanelOpen = true;
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.shipManeuverPanel.SetActive(false);
			this.isManeuverPanelOpen = false;
		}

		// Token: 0x06006318 RID: 25368 RVA: 0x002E50B8 File Offset: 0x002E32B8
		public void ToggleFleetManeuverPanel()
		{
			if (!this.fleetManeuverPanel.activeInHierarchy)
			{
				this.fleetCommandsDataDirty = true;
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
				this.fleetManeuverPanel.SetActive(true);
				this.isFleetManeuverPanelOpen = true;
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.fleetManeuverPanel.SetActive(false);
			this.isFleetManeuverPanelOpen = false;
		}

		// Token: 0x06006319 RID: 25369 RVA: 0x002E5118 File Offset: 0x002E3318
		public void ToggleFleetCommandCard()
		{
			if (this.shipCommandPanelObject.activeSelf)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
				this.shipCommandPanelObject.SetActive(false);
				this.isFleetCommandCardPanelOpen = true;
				if (this.isManeuverPanelOpen)
				{
					this.shipManeuverPanel.SetActive(false);
					return;
				}
			}
			else
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
				this.shipCommandPanelObject.SetActive(true);
				this.isFleetCommandCardPanelOpen = false;
				if (this.isManeuverPanelOpen)
				{
					this.shipManeuverPanel.SetActive(true);
				}
			}
		}

		// Token: 0x0600631A RID: 25370 RVA: 0x002E519C File Offset: 0x002E339C
		public static void UpdateManeuverList(TISpaceShipState shipState, CombatShipController shipController, ListManagerBase maneuverList)
		{
			List<Sprite> list = new List<Sprite>();
			int num = 0;
			foreach (CombatManeuver combatManeuver in shipState.activeCombatManeuvers)
			{
				list.Add(ShipCommandsManager.maneuverIcons[shipState.activeCombatManeuvers[num++]]);
			}
			if (shipState.canSuicide)
			{
				list.Add(AssetCacheManager.rammingSpeedIcon);
			}
			if (shipController.InCollisionAvoidanceManeuver)
			{
				list.Add(AssetCacheManager.warningIcon);
			}
			if (shipState.disengageFromCombat)
			{
				list.Add(AssetCacheManager.disengageIcon);
			}
			num = 0;
			maneuverList.SetListSize<CombatManeuverListItemController>(list.Count, false, false);
			using (IEnumerator<object> enumerator2 = maneuverList.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__254.<>p__0 == null)
					{
						SpaceCombatCanvasController.<>o__254.<>p__0 = CallSite<Func<CallSite, object, CombatManeuverListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CombatManeuverListItemController), typeof(SpaceCombatCanvasController)));
					}
					SpaceCombatCanvasController.<>o__254.<>p__0.Target(SpaceCombatCanvasController.<>o__254.<>p__0, enumerator2.Current).SetListItem(list[num++]);
				}
			}
		}

		// Token: 0x0600631B RID: 25371 RVA: 0x002E52D8 File Offset: 0x002E34D8
		public void OnShipOfficerKilled(ShipOfficerKilled e)
		{
			this.UpdatePersonnelList();
		}

		// Token: 0x0600631C RID: 25372 RVA: 0x002E52E0 File Offset: 0x002E34E0
		public void UpdatePersonnelList()
		{
			TIFactionState activePlayer = GameControl.control.activePlayer;
			List<TIOfficerState> list = new List<TIOfficerState>(this.selectedFriendlyShip.ShipState.officers);
			List<TIOfficerState> list2 = new List<TIOfficerState>();
			if (GameControl.spaceCombat.combatState.deadOfficers.ContainsKey(this.selectedFriendlyShip.ShipState))
			{
				list2 = GameControl.spaceCombat.combatState.deadOfficers[this.selectedFriendlyShip.ShipState].ToList<TIOfficerState>();
				list.AddRange(list2);
			}
			list = list.OrderBy<TIOfficerState, int>((TIOfficerState x) => x.template.sortOrder).ToList<TIOfficerState>();
			List<TICouncilorState> list3 = this.selectedFriendlyShip.ShipState.CouncilorStatesPresentAndKnownToFaction(activePlayer);
			List<CouncilorView> list4 = new List<CouncilorView>();
			foreach (TICouncilorState ticouncilorState in list3)
			{
				list4.Add(activePlayer.GetViewofCouncilor(ticouncilorState));
			}
			int num = 0;
			int num2 = list4.Count + list.Count;
			this.selectedShipPersonnelList.SetListSize<ShipPersonnelGridItemController>(num2, false, false);
			using (IEnumerator<object> enumerator2 = this.selectedShipPersonnelList.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__256.<>p__0 == null)
					{
						SpaceCombatCanvasController.<>o__256.<>p__0 = CallSite<Func<CallSite, object, ShipPersonnelGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ShipPersonnelGridItemController), typeof(SpaceCombatCanvasController)));
					}
					ShipPersonnelGridItemController shipPersonnelGridItemController = SpaceCombatCanvasController.<>o__256.<>p__0.Target(SpaceCombatCanvasController.<>o__256.<>p__0, enumerator2.Current);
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
			GridLayoutGroup component = this.selectedShipPersonnelList.GetComponent<GridLayoutGroup>();
			if (num2 > 6)
			{
				float num4 = component.cellSize.x - component.cellSize.x * (float)num2 / 6f;
				component.spacing = new Vector2(num4, 0f);
				return;
			}
			this.selectedShipPersonnelList.GetComponent<GridLayoutGroup>().spacing = new Vector2(0f, 0f);
		}

		// Token: 0x0600631D RID: 25373 RVA: 0x002E5544 File Offset: 0x002E3744
		public void SetSelectedShipPanel()
		{
			this.RemoveFriendlyShipListeners();
			this.weaponUIControllers.Clear();
			this.selectedShipName.SetText(new StringBuilder(this.selectedFriendlyShipState.displayName).Append(", ").Append(this.selectedFriendlyShipState.template.fullClassName));
			GameControl.assetLoader.LoadAssetForImageAssignment(this.selectedFriendlyShipState.hull.largeCombatUIPath(this.selectedFriendlyShipState.template.hullAppearanceIndex), this.selectedShipHull);
			this.SetSelectedShipRadiators();
			if (!this.selectedFriendlyShipState.hull.simpleHull)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(this.selectedFriendlyShipState.drive.largeCombatUIPath(this.selectedFriendlyShipState.hull, this.selectedFriendlyShipState.template.hullAppearanceIndex), this.selectedShipDrive);
				this.selectedShipDrive.gameObject.SetActive(true);
			}
			else
			{
				this.selectedShipDrive.gameObject.SetActive(false);
			}
			ListManagerBase listManagerBase = this.selectedShipNoseWeapons;
			List<ModuleDataEntry> noseWeapons = this.selectedFriendlyShipState.noseWeapons;
			listManagerBase.SetListSize<ShipWeaponUIController>((noseWeapons != null) ? noseWeapons.Count : 0, false, false);
			IWeapon[] array = (from x in this.selectedFriendlyShip.hull.IterateByClass<IWeapon>()
				where (x as Weapon).weaponTemplate.noseWeapon
				select x).ToArray<IWeapon>();
			int num = 0;
			using (IEnumerator<object> enumerator = this.selectedShipNoseWeapons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__257.<>p__0 == null)
					{
						SpaceCombatCanvasController.<>o__257.<>p__0 = CallSite<Func<CallSite, object, ShipWeaponUIController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ShipWeaponUIController), typeof(SpaceCombatCanvasController)));
					}
					ShipWeaponUIController shipWeaponUIController = SpaceCombatCanvasController.<>o__257.<>p__0.Target(SpaceCombatCanvasController.<>o__257.<>p__0, enumerator.Current);
					Weapon weapon = array[num++] as Weapon;
					shipWeaponUIController.Initialize(weapon, this);
					this.weaponUIControllers.Add(weapon.weaponData, shipWeaponUIController);
				}
			}
			ListManagerBase listManagerBase2 = this.selectedShipHullWeapons;
			List<ModuleDataEntry> hullWeapons = this.selectedFriendlyShipState.hullWeapons;
			listManagerBase2.SetListSize<ShipWeaponUIController>((hullWeapons != null) ? hullWeapons.Count : 0, false, false);
			IWeapon[] array2 = (from x in this.selectedFriendlyShip.hull.IterateByClass<IWeapon>()
				where (x as Weapon).weaponTemplate.hullWeapon
				select x).ToArray<IWeapon>();
			num = 0;
			using (IEnumerator<object> enumerator = this.selectedShipHullWeapons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__257.<>p__1 == null)
					{
						SpaceCombatCanvasController.<>o__257.<>p__1 = CallSite<Func<CallSite, object, ShipWeaponUIController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ShipWeaponUIController), typeof(SpaceCombatCanvasController)));
					}
					ShipWeaponUIController shipWeaponUIController2 = SpaceCombatCanvasController.<>o__257.<>p__1.Target(SpaceCombatCanvasController.<>o__257.<>p__1, enumerator.Current);
					Weapon weapon2 = array2[num++] as Weapon;
					shipWeaponUIController2.Initialize(weapon2, this);
					this.weaponUIControllers.Add(weapon2.weaponData, shipWeaponUIController2);
				}
			}
			this.SetBatteryCapacityPosition();
			this.SetBatteryChargePosition();
			this.SetHeatCapacityPosition();
			this.SetHeatPosition();
			SpaceCombatCanvasController.SetHeatIcon(this.selectedFriendlyShipState, this.selectedShipHeatIcon, this.selectedShipCoolingIcon);
			this.UpdateAccelerationValue();
			this.OnDeltaVChange();
			this.moduleDamageGrid = new Dictionary<ModuleDataEntry, SpaceCombatDamageGridItemController>();
			this.systemDamageGrid = new Dictionary<ShipSystem, SpaceCombatDamageGridItemController>();
			foreach (SpaceCombatDamageGridItemController spaceCombatDamageGridItemController in this.masterDamageGridControllers.Values)
			{
				spaceCombatDamageGridItemController.Clear();
			}
			foreach (ModuleDataEntry moduleDataEntry in this.selectedFriendlyShipState.AllWeaponModuleData())
			{
				SpaceCombatDamageGridItemController spaceCombatDamageGridItemController2 = this.masterDamageGridControllers[SpaceCombatCanvasController.GetModuleDamageControllerPosition(this.selectedFriendlyShipState, moduleDataEntry)];
				spaceCombatDamageGridItemController2.Initialize(this.selectedFriendlyShipState, moduleDataEntry);
				this.moduleDamageGrid.Add(moduleDataEntry, spaceCombatDamageGridItemController2);
			}
			foreach (ModuleDataEntry moduleDataEntry2 in this.selectedFriendlyShipState.utilityModules)
			{
				SpaceCombatDamageGridItemController spaceCombatDamageGridItemController3 = this.masterDamageGridControllers[SpaceCombatCanvasController.GetModuleDamageControllerPosition(this.selectedFriendlyShipState, moduleDataEntry2)];
				spaceCombatDamageGridItemController3.Initialize(this.selectedFriendlyShipState, moduleDataEntry2);
				this.moduleDamageGrid.Add(moduleDataEntry2, spaceCombatDamageGridItemController3);
			}
			SpaceCombatDamageGridItemController spaceCombatDamageGridItemController4 = this.masterDamageGridControllers[SpaceCombatCanvasController.GetSystemDamageControllerPosition(this.selectedFriendlyShipState, ShipSystem.Drive)];
			ModuleDataEntry driveModule = this.selectedFriendlyShipState.driveModule;
			spaceCombatDamageGridItemController4.Initialize(this.selectedFriendlyShipState, driveModule);
			this.moduleDamageGrid.Add(driveModule, spaceCombatDamageGridItemController4);
			SpaceCombatDamageGridItemController spaceCombatDamageGridItemController5 = this.masterDamageGridControllers[SpaceCombatCanvasController.GetSystemDamageControllerPosition(this.selectedFriendlyShipState, ShipSystem.Radiators)];
			ModuleDataEntry radiatorModule = this.selectedFriendlyShipState.radiatorModule;
			spaceCombatDamageGridItemController5.Initialize(this.selectedFriendlyShipState, radiatorModule);
			this.moduleDamageGrid.Add(radiatorModule, spaceCombatDamageGridItemController5);
			SpaceCombatDamageGridItemController spaceCombatDamageGridItemController6 = this.masterDamageGridControllers[SpaceCombatCanvasController.GetSystemDamageControllerPosition(this.selectedFriendlyShipState, ShipSystem.PowerPlant)];
			ModuleDataEntry powerPlantModule = this.selectedFriendlyShipState.powerPlantModule;
			spaceCombatDamageGridItemController6.Initialize(this.selectedFriendlyShipState, powerPlantModule);
			this.moduleDamageGrid.Add(powerPlantModule, spaceCombatDamageGridItemController6);
			foreach (ShipSystem shipSystem in Enums.DamageableShipSystems)
			{
				SpaceCombatDamageGridItemController spaceCombatDamageGridItemController7 = this.masterDamageGridControllers[SpaceCombatCanvasController.GetSystemDamageControllerPosition(this.selectedFriendlyShipState, shipSystem)];
				spaceCombatDamageGridItemController7.Initialize(this.selectedFriendlyShipState, shipSystem);
				this.systemDamageGrid.Add(shipSystem, spaceCombatDamageGridItemController7);
			}
			this.shipCommandsDataDirty = true;
			this.SetPrimaryTargetText();
			SpaceCombatCanvasController.UpdateManeuverList(this.selectedFriendlyShipState, this.selectedFriendlyShip, this.maneuverList);
			this.UpdatePersonnelList();
			this.UpdateCommandPanel(this.groupSelectedFriendlyShips.Count > 1);
			this.AddFriendlyShipListeners();
			this.ShowShipSelectedTutorial();
			this.SetDamageControlIcons();
			this.SetShipGroupMembershipString();
			this.heatTooltip.SetDelegate("BodyText", () => this.BuildHeatTooltip(this.selectedFriendlyShipState));
			this.batteryTooltip.SetDelegate("BodyText", () => this.BuildBatteryTooltip(this.selectedFriendlyShipState));
		}

		// Token: 0x0600631E RID: 25374 RVA: 0x002E5B94 File Offset: 0x002E3D94
		private void SetShipGroupMembershipString()
		{
			if (this.selectedFriendlyShip.controlGroups.Count > 0)
			{
				this.groupMembershipList.SetText(this.selectedFriendlyShip.GetGroupMembershipString());
				this.groupMembershipList.enabled = true;
				return;
			}
			this.groupMembershipList.enabled = false;
		}

		// Token: 0x0600631F RID: 25375 RVA: 0x002E5BE3 File Offset: 0x002E3DE3
		private void OnShipGroupChanged(CombatShipGroupChange e)
		{
			if (this.selectedFriendlyShipState == e.ship)
			{
				this.SetShipGroupMembershipString();
			}
			this.SetGroupSelectionButtons(false);
		}

		// Token: 0x06006320 RID: 25376 RVA: 0x002E5C08 File Offset: 0x002E3E08
		public void UpdateFleetCommandPanel()
		{
			this.fleetCommandButtons.ForEach(delegate(Button x)
			{
				x.enabled = false;
			});
			this.fleetCommandButtons.ForEach(delegate(Button x)
			{
				x.image.enabled = false;
			});
			this.fleetCommandTooltips.ForEach(delegate(TooltipTrigger x)
			{
				x.enabled = false;
			});
			List<TISpaceShipState> shipsToRecieveFleetCommands = new List<TISpaceShipState>();
			shipsToRecieveFleetCommands = (from x in this.leftHandCombatants.Keys
				select x.GetCombatantState() as TISpaceShipState into y
				where y != null && !y.ShipDestroyed() && !y.hasDisengaged
				select y).ToList<TISpaceShipState>();
			if (shipsToRecieveFleetCommands.Count == 0 && this.fleetManeuverPanel.activeInHierarchy)
			{
				this.ToggleFleetManeuverPanel();
			}
			using (List<IFleetCommand>.Enumerator enumerator = ShipCommandsManager.fleetCommands.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IFleetCommand fleetCommand = enumerator.Current;
					if (fleetCommand.CommandVisibleToPlayer(shipsToRecieveFleetCommands))
					{
						Button button = this.fleetCommandButtons[fleetCommand.IconPosition()];
						TooltipTrigger tooltipTrigger = this.fleetCommandTooltips[fleetCommand.IconPosition()];
						if (button.transition == Selectable.Transition.SpriteSwap)
						{
							SpriteState spriteState = new SpriteState
							{
								highlightedSprite = this.commandIconCache[fleetCommand.GetTemplate().dataName].commandSprite_on,
								pressedSprite = this.commandIconCache[fleetCommand.GetTemplate().dataName].commandSprite_on
							};
							button.spriteState = spriteState;
						}
						button.image.sprite = this.commandIconCache[fleetCommand.GetTemplate().dataName].commandSprite_off;
						button.enabled = true;
						button.image.enabled = true;
						button.onClick.RemoveAllListeners();
						tooltipTrigger.enabled = true;
						tooltipTrigger.SetDelegate("BodyText", () => fleetCommand.GetTooltipText(false));
						if (fleetCommand.PlayerCanIssueCommand(shipsToRecieveFleetCommands))
						{
							button.interactable = true;
							if (fleetCommand.RequiresTarget())
							{
								button.onClick.AddListener(delegate
								{
									(fleetCommand as IFleetCommandWithTarget).InitiateTargeting(shipsToRecieveFleetCommands);
								});
							}
							else
							{
								button.onClick.AddListener(delegate
								{
									fleetCommand.OnExecuteFleetCommand(shipsToRecieveFleetCommands, null);
								});
							}
						}
						else
						{
							button.interactable = false;
						}
						button.image.color = (button.interactable ? new Color(1f, 1f, 1f, 1f) : new Color(1f, 1f, 1f, 0.2f));
					}
				}
			}
		}

		// Token: 0x06006321 RID: 25377 RVA: 0x002E5F4C File Offset: 0x002E414C
		public void PlayFleetCommandButtonAudio()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_ExecuteFleetCommand", false, false);
		}

		// Token: 0x06006322 RID: 25378 RVA: 0x002E5F5A File Offset: 0x002E415A
		public void PlayFleetManuverCommandButtonAudio()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_ExecuteShipCommand", false, false);
		}

		// Token: 0x06006323 RID: 25379 RVA: 0x002E5F68 File Offset: 0x002E4168
		public void SetEndBattleToggleSprite(EndCombatStanceChanged e)
		{
			this.SetEndBattleToggleSprite();
		}

		// Token: 0x06006324 RID: 25380 RVA: 0x002E5F70 File Offset: 0x002E4170
		public void SetEndBattleToggleSprite()
		{
			if (!TIGameState.Valid(this.combatState))
			{
				return;
			}
			bool flag = this.combatState.votedEndCombat[this.leftHandFaction];
			bool flag2 = this.combatState.votedEndCombat[this.rightHandFaction];
			string text;
			string text2;
			if (flag)
			{
				if (flag2)
				{
					text = "ui_spacecombat/BUT_end_battle_RED_RED_off";
					text2 = "ui_spacecombat/BUT_end_battle_RED_RED_on";
				}
				else
				{
					text = "ui_spacecombat/BUT_end_battle_RED_GREEN_off";
					text2 = "ui_spacecombat/BUT_end_battle_RED_GREEN_on";
				}
			}
			else if (flag2)
			{
				text = "ui_spacecombat/BUT_end_battle_GREEN_RED_off";
				text2 = "ui_spacecombat/BUT_end_battle_GREEN_RED_on";
			}
			else
			{
				text = "ui_spacecombat/BUT_end_battle_GREEN_GREEN_off";
				text2 = "ui_spacecombat/BUT_end_battle_GREEN_GREEN_on";
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(text, this.endBattleButtonOffImage);
			Sprite sprite = GameControl.assetLoader.LoadAsset<Sprite>(text2);
			this.endBattleButton.spriteState = new SpriteState
			{
				highlightedSprite = sprite,
				pressedSprite = sprite
			};
		}

		// Token: 0x06006325 RID: 25381 RVA: 0x002E6038 File Offset: 0x002E4238
		public void OnEndBattleToggleSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			base.activePlayer.playerControl.StartAction(new SetEndCombatVoteAction(base.activePlayer, !this.combatState.votedEndCombat[base.activePlayer]));
		}

		// Token: 0x06006326 RID: 25382 RVA: 0x002E6088 File Offset: 0x002E4288
		public string EndBattleTooltip()
		{
			TIFactionState tifactionState = this.combatState.votedEndCombat.Keys.Single<TIFactionState>((TIFactionState x) => x != base.activePlayer);
			return new StringBuilder(Loc.T("UI.SpaceCombat.EndBattleButtonText")).AppendLine().Append(this.combatState.votedEndCombat[tifactionState] ? Loc.T("UI.SpaceCombat.EndBattleButtonTooltipYes") : Loc.T("UI.SpaceCombat.EndBattleButtonTooltipNo")).ToString();
		}

		// Token: 0x06006327 RID: 25383 RVA: 0x002E60FE File Offset: 0x002E42FE
		public void OnCombatEndTriggered(CombatEndTriggered e)
		{
			this.autoResolveButton.interactable = false;
			this.autoResolveButton.image.color = new Color(1f, 1f, 1f, 0.2f);
		}

		// Token: 0x06006328 RID: 25384 RVA: 0x002E6135 File Offset: 0x002E4335
		public void OnAutoResolveBattleSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OptionSelect", false, false);
			TIInputManager.acceptingInput = false;
			this.autoResolveConfirmationPanel.SetActive(true);
			this._wasGamePlayingWhenAutoresolveOpened = !this.clockController.IsPaused;
			this.clockController.Pause();
		}

		// Token: 0x06006329 RID: 25385 RVA: 0x002E6174 File Offset: 0x002E4374
		public void OnAutoResolveConfirmed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			TIInputManager.acceptingInput = true;
			this.combatMgr.EndCombatWithAutoresolve();
		}

		// Token: 0x0600632A RID: 25386 RVA: 0x002E6193 File Offset: 0x002E4393
		public void OnAutoResolveCanceled()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			TIInputManager.acceptingInput = true;
			this.autoResolveConfirmationPanel.SetActive(false);
			if (this._wasGamePlayingWhenAutoresolveOpened)
			{
				this.clockController.Play();
			}
		}

		// Token: 0x0600632B RID: 25387 RVA: 0x002E61C6 File Offset: 0x002E43C6
		public string AutoResolveTooltip()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.AutoResolve"));
			stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.AutoResolve.Description"));
			return stringBuilder.ToString();
		}

		// Token: 0x0600632C RID: 25388 RVA: 0x002E61F4 File Offset: 0x002E43F4
		public void ConfigureAutoResolvePanel()
		{
			this.autoResolveButton.interactable = true;
			this.autoResolveButton.image.color = new Color(1f, 1f, 1f, 1f);
			this.autoResolveQuery.text = Loc.T("UI.SpaceCombat.AutoResolve.Query");
			this.autoResolveConfirm.text = Loc.T("UI.SpaceCombat.AutoResolve");
			this.autoResolveCancel.text = Loc.T("UI.Notifications.Cancel");
		}

		// Token: 0x0600632D RID: 25389 RVA: 0x002E6278 File Offset: 0x002E4478
		public string BuildHeatTooltip(TISpaceShipState state)
		{
			if (!TIGameState.Valid(state))
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Loc.T("UI.Objectives.SpaceCombatCanvas.ShipDetailTemperature.Desc"));
			stringBuilder.AppendLine().AppendLine();
			stringBuilder.Append(Loc.T("UI.Objectives.FleetScreenCanvas.DesignDataShipHeatSink.Name"));
			stringBuilder.Append(Loc.T("UI.Fleets.FracGJ", new object[]
			{
				TIUtilities.FormatSmallNumber(state.accumulatedHeat_GJ, 1, 0, true, false),
				TIUtilities.FormatSmallNumber(state.currentHeatSinkCapacity_GJ, 1, 0, true, false)
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x0600632E RID: 25390 RVA: 0x002E6308 File Offset: 0x002E4508
		public string BuildBatteryTooltip(TISpaceShipState state)
		{
			if (!TIGameState.Valid(state))
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Loc.T("UI.Objectives.SpaceCombatCanvas.ShipDetailBattery.Desc"));
			stringBuilder.AppendLine().AppendLine();
			stringBuilder.Append(Loc.T("UI.Fleets.GJ", new object[] { Loc.T("UI.Fleets.TwoValues", new object[]
			{
				TIUtilities.FormatSmallNumber(state.availablePower_GJ + state.currentBatteryCharge_GJ, 1, 0, true, false),
				TIUtilities.FormatSmallNumber(state.AuxPowerRequriedStorage_GJ + state.CurrentBatteryCapacity_GJ(), 1, 0, true, false)
			}) }));
			return stringBuilder.ToString();
		}

		// Token: 0x0600632F RID: 25391 RVA: 0x002E63A8 File Offset: 0x002E45A8
		public void OnMouseEnterShipList()
		{
			TIInputManager.blockCombatZoom = true;
		}

		// Token: 0x06006330 RID: 25392 RVA: 0x002E63B0 File Offset: 0x002E45B0
		public void OnMouseExitShipList()
		{
			TIInputManager.blockCombatZoom = false;
		}

		// Token: 0x06006331 RID: 25393 RVA: 0x002E63B8 File Offset: 0x002E45B8
		public void OnMouseEnterDropDown()
		{
			TIInputManager.blockCombatZoom = true;
		}

		// Token: 0x06006332 RID: 25394 RVA: 0x002E63C0 File Offset: 0x002E45C0
		public void SetGroupSelectionButtons(bool forceAllOff = false)
		{
			Dictionary<int, List<TISpaceShipState>> controlGroups = this.combatMgr.GetControlGroups();
			int i = 0;
			while (i <= 9)
			{
				if (forceAllOff || !controlGroups.ContainsKey(i))
				{
					goto IL_0048;
				}
				List<TISpaceShipState> list = controlGroups[i];
				if (list == null || list.Count <= 0)
				{
					goto IL_0048;
				}
				this.groupSelectionButtonObjects[i].SetActive(true);
				IL_005A:
				i++;
				continue;
				IL_0048:
				this.groupSelectionButtonObjects[i].SetActive(false);
				goto IL_005A;
			}
		}

		// Token: 0x06006333 RID: 25395 RVA: 0x002E6430 File Offset: 0x002E4630
		public void OnControlGroupButtonPressed(int buttonIdx)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CombatFriendlyShipSelect", false, false);
			this.combatMgr.SelectControlGroup(buttonIdx);
		}

		// Token: 0x06006334 RID: 25396 RVA: 0x002E644C File Offset: 0x002E464C
		private void OpenFormationUI()
		{
			this.fleetCommandPanelObject.SetActive(false);
			this.fleetCommandTargetPanel.SetActive(false);
			this.friendlyShipListTransform.gameObject.SetActive(false);
			this.enemyShipListTransform.gameObject.SetActive(false);
			this.playerReinforcmentPanel.SetActive(false);
			this.enemyReinforcmentPanel.SetActive(false);
			this.openBattleLogButton.SetActive(false);
			this.battleLogCanvas.enabled = false;
			this.formationPatternDictionary = new Dictionary<string, int>();
			this.formationPatternReverseDictionary = new Dictionary<int, string>();
			this.formationConcentrationDropdown.ClearOptions();
			this.formationFocusDropdown.ClearOptions();
			this.formationPatternDropdown.ClearOptions();
			this.formationSpreadDropdown.ClearOptions();
			this.formationPatterns = TemplateManager.IterateByClass<TIFormationTemplate>(true).ToList<TIFormationTemplate>();
			for (int i = 0; i < this.formationPatterns.Count; i++)
			{
				TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData(this.formationPatterns[i].displayName);
				this.formationPatternDropdown.options.Add(optionData);
				this.formationPatternDictionary.Add(this.formationPatterns[i].dataName, i);
				this.formationPatternReverseDictionary.Add(i, this.formationPatterns[i].dataName);
			}
			foreach (object obj in Enum.GetValues(typeof(FormationFocus)))
			{
				TMP_Dropdown.OptionData optionData2 = new TMP_Dropdown.OptionData(Formation.focusName((FormationFocus)obj));
				this.formationFocusDropdown.options.Add(optionData2);
			}
			foreach (object obj2 in Enum.GetValues(typeof(FormationConcentration)))
			{
				TMP_Dropdown.OptionData optionData3 = new TMP_Dropdown.OptionData(Formation.concentrationName((FormationConcentration)obj2));
				this.formationConcentrationDropdown.options.Add(optionData3);
			}
			foreach (object obj3 in Enum.GetValues(typeof(FormationSpacing)))
			{
				TMP_Dropdown.OptionData optionData4 = new TMP_Dropdown.OptionData(Formation.spacingName((FormationSpacing)obj3));
				this.formationSpreadDropdown.options.Add(optionData4);
			}
			TISpaceFleetState fleetState = this.leftHandFleetController.fleetState;
			if (fleetState != null && fleetState.savedFormation.patternDataName != null)
			{
				this.formationFocusDropdown.SetValueWithoutNotify((int)fleetState.savedFormation.focus);
				this.formationConcentrationDropdown.SetValueWithoutNotify((int)fleetState.savedFormation.concentration);
				this.formationSpreadDropdown.SetValueWithoutNotify((int)fleetState.savedFormation.spacing);
				this.formationPatternDropdown.value = this.formationPatternDictionary[fleetState.savedFormation.patternDataName];
			}
			else
			{
				this.formationPatternDropdown.value = this.formationPatternDictionary["Line"];
				this.formationFocusDropdown.value = (int)fleetState.formation.focus;
				this.formationConcentrationDropdown.value = (int)fleetState.formation.concentration;
				this.formationSpreadDropdown.value = (int)fleetState.formation.spacing;
			}
			this.formationPatternDropdown.RefreshShownValue();
			this.formationSpreadDropdown.RefreshShownValue();
			this.formationFocusDropdown.RefreshShownValue();
			this.formationConcentrationDropdown.RefreshShownValue();
			this.formationPatternDropdown.gameObject.SetActive(true);
			this.formationSpreadDropdown.gameObject.SetActive(true);
			this.formationFocusDropdown.gameObject.SetActive(true);
			this.formationConcentrationDropdown.gameObject.SetActive(true);
			this.formationDescription.gameObject.SetActive(true);
			this.formationTitle.SetText(Loc.T("UI.SpaceCombat.FormationTitle"));
			this.initialVelocityText.SetText(Loc.T("UI.SpaceCombat.InitialVelocity"));
			this.formationHabPlacementText.SetText(Loc.T("UI.SpaceCombat.FleetHabPlacement"));
			float magnitude = this.leftHandFleetController.activeShipControllers[0].velocityVector_kps.magnitude;
			this.formationInitialVelocitySlider.value = magnitude * 1000f;
			if (magnitude < 1f)
			{
				this.formationInitialVelocityValue.SetText(Loc.T("UI.SpaceCombat.velocity_mps", new object[] { (magnitude * 1000f).ToString("N0") }));
			}
			else
			{
				this.formationInitialVelocityValue.SetText(Loc.T("UI.SpaceCombat.velocity_kps", new object[] { magnitude.ToString("N2") }));
			}
			if (this.combatState.hab != null && this.combatState.hab.faction == this.leftHandFleetController.fleetState.ref_faction && this.combatState.hab.ActiveCombatModules().Count > 0)
			{
				this.formationHabPlacementPanel.SetActive(true);
			}
			else
			{
				this.formationHabPlacementPanel.SetActive(false);
			}
			this.SetFormation();
			this.formationPanelCanvas.enabled = true;
			this.InitializeFormationSelectionReinforcementList();
			this.ShowFormationTutorial();
		}

		// Token: 0x06006335 RID: 25397 RVA: 0x002E69A0 File Offset: 0x002E4BA0
		public void ConfirmFormation()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			this.UpdateCombatShipList(null);
			this.SetReinforcementReorderList(true);
			this.fleetCommandPanelObject.SetActive(true);
			this.fleetCommandTargetPanel.SetActive(true);
			this.friendlyShipListTransform.gameObject.SetActive(true);
			this.enemyShipListTransform.gameObject.SetActive(true);
			this.playerReinforcmentPanel.SetActive(true);
			this.enemyReinforcmentPanel.SetActive(true);
			this.openBattleLogButton.SetActive(true);
			TIInputManager.blockCombatZoom = false;
			GameControl.spaceCombat.TurnOffFormationSelectionMode();
			base.StartCoroutine(this.ShowMainTutorialDelayed());
			this.formationPanelCanvas.enabled = false;
			this.formationReinforcementSwapPanel.SetActive(false);
			MusicController.Instance.PlayFanfare(this.rightHandFaction.IsAlienFaction ? "event:/Music/Fanfares/trig_Combat_Aliens_Start" : "event:/Music/Fanfares/trig_Combat_Humans_Start");
		}

		// Token: 0x06006336 RID: 25398 RVA: 0x002E6A80 File Offset: 0x002E4C80
		private void SetFormation()
		{
			Formation formation = new Formation(this.formationPatternReverseDictionary[this.formationPatternDropdown.value], (FormationFocus)this.formationFocusDropdown.value, (FormationSpacing)this.formationSpreadDropdown.value, (FormationConcentration)this.formationConcentrationDropdown.value);
			IList<CombatShipController> activeShipControllers = this.leftHandFleetController.activeShipControllers;
			this.leftHandFleetController.fleetState.faction.playerControl.StartAction(new SelectFleetFormationAction(this.leftHandFleetController.fleetState, formation, this.combatState, this.combatMgr.activeShips.Where<CombatShipController>((CombatShipController x) => x.faction == this.leftHandFleetController.fleetState.faction).Count<CombatShipController>(), activeShipControllers, true));
			this.formationDescription.SetText(this.leftHandFleetController.fleetState.formation.description);
			this.combatMgr.ArrangePlayerFleetInFormation(this.leftHandFleetController, this.formationHabPlacementToggle.isOn);
		}

		// Token: 0x06006337 RID: 25399 RVA: 0x002E6B6C File Offset: 0x002E4D6C
		private void SetFormationVelocity(float value_mps)
		{
			foreach (CombatShipController combatShipController in this.leftHandFleetController.activeShipControllers)
			{
				if (Mathf.Abs(value_mps) < 1E-45f)
				{
					value_mps = 0.3f;
				}
				float num = 0.001f * value_mps * 0.05f;
				switch (GameControl.spaceCombat.setup)
				{
				case CombatSetup.Confrontation:
					num = ((this.leftHandFleetController.FleetIndex == 0) ? num : (-num));
					break;
				case CombatSetup.Fleet0ChaseFleet1:
					num = ((this.leftHandFleetController.FleetIndex == 0) ? num : num);
					break;
				case CombatSetup.Fleet1ChaseFleet0:
					num = ((this.leftHandFleetController.FleetIndex == 0) ? (-num) : (-num));
					break;
				}
				combatShipController.SetInitialVelocityVector(new Vector3(0f, 0f, num));
			}
		}

		// Token: 0x06006338 RID: 25400 RVA: 0x002E6C54 File Offset: 0x002E4E54
		public void OnFormationTemplateDropdownChanged()
		{
			this.SetFormation();
		}

		// Token: 0x06006339 RID: 25401 RVA: 0x002E6C5C File Offset: 0x002E4E5C
		public void OnFormationSpacingDropdownChanged()
		{
			this.SetFormation();
		}

		// Token: 0x0600633A RID: 25402 RVA: 0x002E6C64 File Offset: 0x002E4E64
		public void OnFormationConcentrationDropdownChanged()
		{
			this.SetFormation();
		}

		// Token: 0x0600633B RID: 25403 RVA: 0x002E6C6C File Offset: 0x002E4E6C
		public void OnFormationFocusDropdownChanged()
		{
			this.SetFormation();
		}

		// Token: 0x0600633C RID: 25404 RVA: 0x002E6C74 File Offset: 0x002E4E74
		public void OnVelocitySliderValueChanged()
		{
			if (this.formationInitialVelocitySlider.value < 1000f)
			{
				this.formationInitialVelocityValue.SetText(Loc.T("UI.SpaceCombat.velocity_mps", new object[] { this.formationInitialVelocitySlider.value.ToString("N0") }));
				return;
			}
			this.formationInitialVelocityValue.SetText(Loc.T("UI.SpaceCombat.velocity_kps", new object[] { ((double)this.formationInitialVelocitySlider.value * 0.001).ToString("N2") }));
		}

		// Token: 0x0600633D RID: 25405 RVA: 0x002E6D0B File Offset: 0x002E4F0B
		public void OnFormationVelocityChanged()
		{
			this.SetFormationVelocity(this.formationInitialVelocitySlider.value);
		}

		// Token: 0x0600633E RID: 25406 RVA: 0x002E6D1E File Offset: 0x002E4F1E
		public void ToggleFormationHabPlacement()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.SetFormation();
		}

		// Token: 0x0600633F RID: 25407 RVA: 0x002E6D34 File Offset: 0x002E4F34
		private void InitializeFormationSelectionReinforcementList()
		{
			this.formationSelectedShip1 = null;
			this.reinforcementSelectedShip = null;
			this.formationReinforcementShipList.SetListSize<FormationSelectionReinforcementSwapController>(this.leftHandFleetController.fleetState.ships.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.formationReinforcementShipList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__292.<>p__0 == null)
					{
						SpaceCombatCanvasController.<>o__292.<>p__0 = CallSite<Func<CallSite, object, FormationSelectionReinforcementSwapController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FormationSelectionReinforcementSwapController), typeof(SpaceCombatCanvasController)));
					}
					FormationSelectionReinforcementSwapController formationSelectionReinforcementSwapController = SpaceCombatCanvasController.<>o__292.<>p__0.Target(SpaceCombatCanvasController.<>o__292.<>p__0, enumerator.Current);
					TISpaceShipState tispaceShipState = this.leftHandFleetController.fleetState.ships[num];
					formationSelectionReinforcementSwapController.SetListItem(tispaceShipState, this);
					num++;
				}
			}
			this.UpdateInteractableFormationReinforcementButtons();
		}

		// Token: 0x06006340 RID: 25408 RVA: 0x002E6E14 File Offset: 0x002E5014
		private void UpdateInteractableFormationReinforcementButtons()
		{
			using (IEnumerator<object> enumerator = this.formationReinforcementShipList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatCanvasController.<>o__293.<>p__0 == null)
					{
						SpaceCombatCanvasController.<>o__293.<>p__0 = CallSite<Func<CallSite, object, FormationSelectionReinforcementSwapController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FormationSelectionReinforcementSwapController), typeof(SpaceCombatCanvasController)));
					}
					FormationSelectionReinforcementSwapController formationSelectionReinforcementSwapController = SpaceCombatCanvasController.<>o__293.<>p__0.Target(SpaceCombatCanvasController.<>o__293.<>p__0, enumerator.Current);
					formationSelectionReinforcementSwapController.HighlightButtonAfterSelection(this.reinforcementSelectedShip == formationSelectionReinforcementSwapController.ship);
					formationSelectionReinforcementSwapController.SetButtonInteractable(!this.combatMgr.combatantLookup.ContainsKey(formationSelectionReinforcementSwapController.ship));
				}
			}
		}

		// Token: 0x06006341 RID: 25409 RVA: 0x002E6ED4 File Offset: 0x002E50D4
		private void OnShipSelectedDuringFormationSetting(ShipSelectedDuringFormationSetting e)
		{
			if (this.formationSelectedShip1 == null)
			{
				this.formationSelectedShip1 = e.ship;
				CombatShipController combatShipController = this.combatMgr.combatantLookup[this.formationSelectedShip1] as CombatShipController;
				if (this.reinforcementSelectedShip != null)
				{
					this.FormationSetting_SwapShipToReinforcements();
				}
				else
				{
					combatShipController.ModelController.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.GreenSquare);
					combatShipController.UIController().maintainAnimation = true;
					combatShipController.ModelController.StartSelectionAnimation();
				}
			}
			else
			{
				this.combatMgr.Precombat_SwapShipPositions(this.combatMgr.combatantLookup[this.formationSelectedShip1] as CombatShipController, this.combatMgr.combatantLookup[e.ship] as CombatShipController);
				CombatShipController combatShipController2 = this.combatMgr.combatantLookup[this.formationSelectedShip1] as CombatShipController;
				combatShipController2.ModelController.StopSelectionAnimation();
				combatShipController2.ModelController.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.CyanSquare);
				combatShipController2.UIController().maintainAnimation = false;
				this.formationSelectedShip1 = null;
			}
			this.UpdateInteractableFormationReinforcementButtons();
		}

		// Token: 0x06006342 RID: 25410 RVA: 0x002E6FE4 File Offset: 0x002E51E4
		public void FormationSetting_SwapShipToReinforcements()
		{
			CombatShipController combatShipController = this.combatMgr.combatantLookup[this.formationSelectedShip1] as CombatShipController;
			this.combatMgr.Precombat_SwapShipToReinforcements(combatShipController, this.reinforcementSelectedShip);
			this.UpdateCombatShipList(null);
			bool flag = true;
			CombatFleetController combatFleetController = this.leftHandFleetController;
			this.UpdateReinforcementPanel(flag, (combatFleetController != null) ? combatFleetController.reinforcements : null, GameControl.spaceCombat.GetAvailableReinforcementsCount(this.leftHandFaction));
			combatShipController.ModelController.StopSelectionAnimation();
			combatShipController.ModelController.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.CyanSquare);
			combatShipController.UIController().maintainAnimation = false;
			this.formationSelectedShip1 = null;
			this.reinforcementSelectedShip = null;
		}

		// Token: 0x06006343 RID: 25411 RVA: 0x002E7080 File Offset: 0x002E5280
		public void OnFormationSettingReinforcementShipSelected(TISpaceShipState ship)
		{
			this.reinforcementSelectedShip = ship;
			if (this.formationSelectedShip1 != null)
			{
				this.FormationSetting_SwapShipToReinforcements();
			}
			this.UpdateInteractableFormationReinforcementButtons();
		}

		// Token: 0x06006344 RID: 25412 RVA: 0x002E70A3 File Offset: 0x002E52A3
		public void OpenBattleLog()
		{
			if (this.battleLogCanvas.enabled)
			{
				this.CloseBattleLog();
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenLarge", false, false);
			this.battleLogCanvas.enabled = true;
			TIInputManager.blockCombatZoom = true;
		}

		// Token: 0x06006345 RID: 25413 RVA: 0x002E70D7 File Offset: 0x002E52D7
		public void CloseBattleLog()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseLarge", false, false);
			this.battleLogCanvas.enabled = false;
			TIInputManager.blockCombatZoom = false;
		}

		// Token: 0x04004577 RID: 17783
		public UITutorialController spaceCombatUITutorialController;

		// Token: 0x04004578 RID: 17784
		public UITutorialController spaceCombat_ShipSelectedUITutorialController;

		// Token: 0x04004579 RID: 17785
		public UITutorialController waypointTutorialController;

		// Token: 0x0400457A RID: 17786
		public UITutorialController formationTutorialController;

		// Token: 0x0400457B RID: 17787
		public Button endBattleButton;

		// Token: 0x0400457C RID: 17788
		public Image endBattleButtonOffImage;

		// Token: 0x0400457D RID: 17789
		public TooltipTrigger endBattleTooltip;

		// Token: 0x0400457E RID: 17790
		public GameObject fleetCommandPanelObject;

		// Token: 0x0400457F RID: 17791
		public GameObject fleetManeuverPanel;

		// Token: 0x04004580 RID: 17792
		public TooltipTrigger fleetManuverButtonTooltip;

		// Token: 0x04004581 RID: 17793
		public GameObject fleetCommandTargetPanel;

		// Token: 0x04004582 RID: 17794
		public TMP_Text fleetCommandsTargetText;

		// Token: 0x04004583 RID: 17795
		[Header("Autoresolve UI")]
		public Button autoResolveButton;

		// Token: 0x04004584 RID: 17796
		public TooltipTrigger autoResolveTooltip;

		// Token: 0x04004585 RID: 17797
		public GameObject autoResolveConfirmationPanel;

		// Token: 0x04004586 RID: 17798
		public TMP_Text autoResolveQuery;

		// Token: 0x04004587 RID: 17799
		public TMP_Text autoResolveConfirm;

		// Token: 0x04004588 RID: 17800
		public TMP_Text autoResolveCancel;

		// Token: 0x04004589 RID: 17801
		private bool _wasGamePlayingWhenAutoresolveOpened;

		// Token: 0x0400458A RID: 17802
		[Header("Top Bar")]
		public List<Button> fleetCommandButtons;

		// Token: 0x0400458B RID: 17803
		public List<TooltipTrigger> fleetCommandTooltips;

		// Token: 0x0400458C RID: 17804
		public List<GameObject> groupSelectionButtonObjects;

		// Token: 0x0400458D RID: 17805
		[Header("Ship")]
		public Canvas selectedShipPanel;

		// Token: 0x0400458E RID: 17806
		public Image selectedShipHull;

		// Token: 0x0400458F RID: 17807
		public Image selectedShipRadiators;

		// Token: 0x04004590 RID: 17808
		public Image selectedShipDrive;

		// Token: 0x04004591 RID: 17809
		public TMP_Text selectedShipName;

		// Token: 0x04004592 RID: 17810
		public ListManagerBase selectedShipNoseWeapons;

		// Token: 0x04004593 RID: 17811
		public ListManagerBase selectedShipHullWeapons;

		// Token: 0x04004594 RID: 17812
		private Dictionary<ModuleDataEntry, ShipWeaponUIController> weaponUIControllers;

		// Token: 0x04004595 RID: 17813
		public Image selectedShipCurrentBatteryCharge;

		// Token: 0x04004596 RID: 17814
		public Image selectedShipCurrentBatteryCapacity;

		// Token: 0x04004597 RID: 17815
		public Image selectedShipCurrentHeat;

		// Token: 0x04004598 RID: 17816
		public Image selectedShipCurrentHeatCapacity;

		// Token: 0x04004599 RID: 17817
		public Image selectedShipHeatIcon;

		// Token: 0x0400459A RID: 17818
		public Image selectedShipCoolingIcon;

		// Token: 0x0400459B RID: 17819
		public TMP_Text selectedShipPrimaryTargetText;

		// Token: 0x0400459C RID: 17820
		public List<Button> commandButtons;

		// Token: 0x0400459D RID: 17821
		public List<TooltipTrigger> commandTooltips;

		// Token: 0x0400459E RID: 17822
		public GameObject shipCommandPanelObject;

		// Token: 0x0400459F RID: 17823
		public GameObject shipManeuverPanel;

		// Token: 0x040045A0 RID: 17824
		public TooltipTrigger shipManeuverButtonTooltip;

		// Token: 0x040045A1 RID: 17825
		public TMP_Text commandsTargetText;

		// Token: 0x040045A2 RID: 17826
		public Button commandSpinnerLeft;

		// Token: 0x040045A3 RID: 17827
		public Button commandSpinnerRight;

		// Token: 0x040045A4 RID: 17828
		public ListManagerBase maneuverList;

		// Token: 0x040045A5 RID: 17829
		public ListManagerBase selectedShipPersonnelList;

		// Token: 0x040045A6 RID: 17830
		public Image selectedShipHeatAlert;

		// Token: 0x040045A7 RID: 17831
		public Image selectedShipBatteryAlert;

		// Token: 0x040045A8 RID: 17832
		public Image selectedShipDeltaVAlert;

		// Token: 0x040045A9 RID: 17833
		public TMP_Text currentDeltaVText;

		// Token: 0x040045AA RID: 17834
		public RectTransform currentDeltaVCoverImage;

		// Token: 0x040045AB RID: 17835
		private float currentDeltaVCoverMaxWidth;

		// Token: 0x040045AC RID: 17836
		public TooltipTrigger heatTooltip;

		// Token: 0x040045AD RID: 17837
		public TooltipTrigger batteryTooltip;

		// Token: 0x040045AE RID: 17838
		public TMP_Text groupMembershipList;

		// Token: 0x040045AF RID: 17839
		private bool shipCommandsDataDirty;

		// Token: 0x040045B0 RID: 17840
		private bool fleetCommandsDataDirty;

		// Token: 0x040045B1 RID: 17841
		public TMP_Text accelerationText;

		// Token: 0x040045B2 RID: 17842
		public TMP_Text velocityText;

		// Token: 0x040045B3 RID: 17843
		private float batteryYBottom;

		// Token: 0x040045B4 RID: 17844
		private float selectedShipCurrentBatteryCharge_y;

		// Token: 0x040045B5 RID: 17845
		private float selectedShipCurrentBatteryCapacity_y;

		// Token: 0x040045B6 RID: 17846
		private float batteryYRange;

		// Token: 0x040045B7 RID: 17847
		private float heatYBottom;

		// Token: 0x040045B8 RID: 17848
		private float selectedShipCurrentHeat_y;

		// Token: 0x040045B9 RID: 17849
		private float selectedShipCurrentHeatCapacity_y;

		// Token: 0x040045BA RID: 17850
		private float HeatYRange;

		// Token: 0x040045BB RID: 17851
		public TooltipTrigger deltaVTooltip;

		// Token: 0x040045BC RID: 17852
		public GridLayoutGroup masterDamageGridGroup;

		// Token: 0x040045BD RID: 17853
		private Dictionary<Vector2Int, SpaceCombatDamageGridItemController> masterDamageGridControllers;

		// Token: 0x040045BE RID: 17854
		private Dictionary<ModuleDataEntry, SpaceCombatDamageGridItemController> moduleDamageGrid;

		// Token: 0x040045BF RID: 17855
		private Dictionary<ShipSystem, SpaceCombatDamageGridItemController> systemDamageGrid;

		// Token: 0x040045C0 RID: 17856
		[HideInInspector]
		public CombatShipController selectedFriendlyShip;

		// Token: 0x040045C1 RID: 17857
		[HideInInspector]
		public List<CombatShipController> groupSelectedFriendlyShips;

		// Token: 0x040045C2 RID: 17858
		private AccelerationConstraints _groupConstraints;

		// Token: 0x040045C3 RID: 17859
		public ListManagerBase friendlyShipList;

		// Token: 0x040045C4 RID: 17860
		public ListManagerBase enemyShipList;

		// Token: 0x040045C5 RID: 17861
		public RectTransform friendlyShipListTransform;

		// Token: 0x040045C6 RID: 17862
		public RectTransform enemyShipListTransform;

		// Token: 0x040045C7 RID: 17863
		public SpaceCombatSpeedController clockController;

		// Token: 0x040045C8 RID: 17864
		public TISpaceShipState selectedFriendlyShipState;

		// Token: 0x040045C9 RID: 17865
		[Header("Reinforcements")]
		public GameObject playerReinforcmentPanel;

		// Token: 0x040045CA RID: 17866
		public GameObject enemyReinforcmentPanel;

		// Token: 0x040045CB RID: 17867
		public Button playerReinforcmentButton;

		// Token: 0x040045CC RID: 17868
		public GameObject enemyReinforcmentButtonGO;

		// Token: 0x040045CD RID: 17869
		public TMP_Text playerReinforcementTotal;

		// Token: 0x040045CE RID: 17870
		public TMP_Text playerReinforcementReadyCount;

		// Token: 0x040045CF RID: 17871
		public TMP_Text enemyReinforcementQty;

		// Token: 0x040045D0 RID: 17872
		public TooltipTrigger playerReinforcementTooltip;

		// Token: 0x040045D1 RID: 17873
		public TooltipTrigger enemyReinforcementTooltip;

		// Token: 0x040045D2 RID: 17874
		public TMP_Text playerReinforcementEntryText;

		// Token: 0x040045D3 RID: 17875
		public TMP_Text aiReinforcementEntryText;

		// Token: 0x040045D4 RID: 17876
		public TMP_Text playerReinforcementTimerText;

		// Token: 0x040045D5 RID: 17877
		public TMP_Text aiReinforcementTimerText;

		// Token: 0x040045D6 RID: 17878
		private float ReinforcementEntryTextTime = 10f;

		// Token: 0x040045D7 RID: 17879
		private float playerReinforcementEntryTextTimer = 10f;

		// Token: 0x040045D8 RID: 17880
		private float aiReinforcementEntryTextTimer = 10f;

		// Token: 0x040045D9 RID: 17881
		public GameObject reinforcementReorderPanel;

		// Token: 0x040045DA RID: 17882
		public ListManagerBase reinforcementReorderList;

		// Token: 0x040045DB RID: 17883
		public TMP_Text reinforcementReorderPanelHeaderText;

		// Token: 0x040045DC RID: 17884
		public GameObject openReinforcementsReorderPanelButtonObject;

		// Token: 0x040045DD RID: 17885
		public GameObject closeReinforcementsReorderPanelButtonObject;

		// Token: 0x040045DE RID: 17886
		private Dictionary<string, SpaceCombatCanvasController.CommandIconCacheItem> commandIconCache;

		// Token: 0x040045DF RID: 17887
		public CombatFleetController leftHandFleetController;

		// Token: 0x040045E0 RID: 17888
		public CombatFleetController rightHandFleetController;

		// Token: 0x040045E1 RID: 17889
		private TIFactionState leftHandFaction;

		// Token: 0x040045E2 RID: 17890
		private TIFactionState rightHandFaction;

		// Token: 0x040045E3 RID: 17891
		private bool isDisplayingGroupCommands;

		// Token: 0x040045E4 RID: 17892
		private bool isManeuverPanelOpen;

		// Token: 0x040045E5 RID: 17893
		private bool isFleetManeuverPanelOpen;

		// Token: 0x040045E6 RID: 17894
		private bool isFleetCommandCardPanelOpen = true;

		// Token: 0x040045E7 RID: 17895
		private bool control;

		// Token: 0x040045E8 RID: 17896
		[Header("Formation Selection")]
		public GameObject formationPanel;

		// Token: 0x040045E9 RID: 17897
		public Canvas formationPanelCanvas;

		// Token: 0x040045EA RID: 17898
		public TMP_Text formationTitle;

		// Token: 0x040045EB RID: 17899
		public TMP_Dropdown formationPatternDropdown;

		// Token: 0x040045EC RID: 17900
		public TMP_Dropdown formationFocusDropdown;

		// Token: 0x040045ED RID: 17901
		public TMP_Dropdown formationConcentrationDropdown;

		// Token: 0x040045EE RID: 17902
		public TMP_Dropdown formationSpreadDropdown;

		// Token: 0x040045EF RID: 17903
		public TMP_Text formationDescription;

		// Token: 0x040045F0 RID: 17904
		public TMP_Text initialVelocityText;

		// Token: 0x040045F1 RID: 17905
		public Slider formationInitialVelocitySlider;

		// Token: 0x040045F2 RID: 17906
		public TMP_Text formationInitialVelocityValue;

		// Token: 0x040045F3 RID: 17907
		public GameObject formationHabPlacementPanel;

		// Token: 0x040045F4 RID: 17908
		public TMP_Text formationHabPlacementText;

		// Token: 0x040045F5 RID: 17909
		public Toggle formationHabPlacementToggle;

		// Token: 0x040045F6 RID: 17910
		public Button confirmFormationButton;

		// Token: 0x040045F7 RID: 17911
		public TMP_Text confirmFormationButtonText;

		// Token: 0x040045F8 RID: 17912
		public TMP_Text shipSwapInstructionsText;

		// Token: 0x040045F9 RID: 17913
		public GameObject formationReinforcementSwapPanel;

		// Token: 0x040045FA RID: 17914
		public ListManagerBase formationReinforcementShipList;

		// Token: 0x040045FB RID: 17915
		public TISpaceShipState formationSelectedShip1;

		// Token: 0x040045FC RID: 17916
		public TISpaceShipState reinforcementSelectedShip;

		// Token: 0x040045FD RID: 17917
		private List<TIFormationTemplate> formationPatterns = new List<TIFormationTemplate>();

		// Token: 0x040045FE RID: 17918
		private Dictionary<string, int> formationPatternDictionary;

		// Token: 0x040045FF RID: 17919
		private Dictionary<int, string> formationPatternReverseDictionary;

		// Token: 0x04004600 RID: 17920
		[Header("Battle Log")]
		public BattleLogController battleLogController;

		// Token: 0x04004601 RID: 17921
		public GameObject openBattleLogButton;

		// Token: 0x04004602 RID: 17922
		public Canvas battleLogCanvas;

		// Token: 0x04004604 RID: 17924
		private const int ManeuverPanelIndex = 11;

		// Token: 0x04004605 RID: 17925
		private const int SpecialManeuverPanelIndex = 21;

		// Token: 0x04004606 RID: 17926
		public Dictionary<TISpaceShipState, ReinforcementReorderListItemController> reinforcementListItems;

		// Token: 0x0200137C RID: 4988
		public enum ChangeCommandScopeMode
		{
			// Token: 0x0400711E RID: 28958
			JustThisShip,
			// Token: 0x0400711F RID: 28959
			AllShipsInGroup,
			// Token: 0x04007120 RID: 28960
			AllShipsOfClass,
			// Token: 0x04007121 RID: 28961
			AllShipsInFleet
		}

		// Token: 0x0200137D RID: 4989
		private struct CommandIconCacheItem
		{
			// Token: 0x060090AD RID: 37037 RVA: 0x0034057E File Offset: 0x0033E77E
			public CommandIconCacheItem(bool colorChange, Sprite commandSprite_on, Sprite commandSprite_off)
			{
				this.colorChange = colorChange;
				this.commandSprite_on = commandSprite_on;
				this.commandSprite_off = commandSprite_off;
			}

			// Token: 0x04007122 RID: 28962
			public bool colorChange;

			// Token: 0x04007123 RID: 28963
			public Sprite commandSprite_on;

			// Token: 0x04007124 RID: 28964
			public Sprite commandSprite_off;
		}
	}
}
