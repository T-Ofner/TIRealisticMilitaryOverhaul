using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000854 RID: 2132
	public class FinderListItemController : MonoBehaviour
	{
		// Token: 0x06004E14 RID: 19988 RVA: 0x002187CC File Offset: 0x002169CC
		public void Initialize(TIGameState item, GeneralControlsController controller)
		{
			base.name = new StringBuilder(item.displayName).Append(" Finder List Item").ToString();
			this.controller = controller;
			this.RemoveListeners(true);
			if (!TIGameState.Valid(item))
			{
				return;
			}
			this.army = null;
			this.councilor = null;
			this.fleet = null;
			this.hab = null;
			this.gamestate = item;
			if (item.isCouncilorState)
			{
				this.councilor = item.ref_councilor;
				this.itemType = FinderListItemType.Councilor;
				this.itemBackground.enabled = true;
				this.itemLocation.enabled = true;
				this.AddCouncilorListeners();
				this.UpdateListItem(this.councilor, false);
				return;
			}
			if (item.isArmyState)
			{
				this.army = item.ref_army;
				this.itemType = FinderListItemType.Army;
				this.itemIcon.enabled = true;
				this.itemBackground.enabled = true;
				this.itemLocation.enabled = true;
				this.statusIcon.enabled = false;
				this.AddArmyListeners();
				this.UpdateListItem(this.army);
				return;
			}
			if (item.isSpaceFleetState)
			{
				this.fleet = item.ref_fleet;
				this.itemType = FinderListItemType.Fleet;
				this.itemIcon.enabled = true;
				this.itemLocation.enabled = true;
				this.itemBackground.enabled = false;
				this.statusIcon.enabled = false;
				this.itemIcon.sprite = this.fleet.icon;
				this.AddFleetListeners();
				this.UpdateListItem(this.fleet);
				return;
			}
			if (item.isHabState)
			{
				this.hab = item.ref_hab;
				this.itemType = FinderListItemType.Hab;
				this.itemIcon.enabled = true;
				this.itemLocation.enabled = true;
				this.itemBackground.enabled = false;
				this.itemLocation.sprite = this.hab.ref_naturalSpaceObject.icon;
				this.AddHabListeners();
				this.UpdateListItem(this.hab);
			}
		}

		// Token: 0x06004E15 RID: 19989 RVA: 0x002189B8 File Offset: 0x00216BB8
		public void AddCouncilorListeners()
		{
			if (this.councilor != null)
			{
				GameControl.eventManager.AddListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null, this.councilor, false, true);
				GameControl.eventManager.AddListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.UpdateCouncilorListItem), null, this.councilor, true, false);
				GameControl.eventManager.AddListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateCouncilorListItem), null, this.councilor, true, false);
				GameControl.eventManager.AddListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.UpdateCouncilorListItem), null, this.councilor, true, false);
				GameControl.eventManager.AddListener<CouncilorValuesChanged>(new EventManager.EventDelegate<CouncilorValuesChanged>(this.UpdateCouncilorListItem), null, this.councilor, true, false);
			}
		}

		// Token: 0x06004E16 RID: 19990 RVA: 0x00218A74 File Offset: 0x00216C74
		public void RemoveCouncilorListeners(bool noNullCheck = true)
		{
			if (this.councilor != null || noNullCheck)
			{
				GameControl.eventManager.RemoveListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null);
				GameControl.eventManager.RemoveListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.UpdateCouncilorListItem), null);
				GameControl.eventManager.RemoveListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateCouncilorListItem), null);
				GameControl.eventManager.RemoveListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.UpdateCouncilorListItem), null);
				GameControl.eventManager.RemoveListener<CouncilorValuesChanged>(new EventManager.EventDelegate<CouncilorValuesChanged>(this.UpdateCouncilorListItem), null);
			}
		}

		// Token: 0x06004E17 RID: 19991 RVA: 0x00218B04 File Offset: 0x00216D04
		private void UpdateCouncilorListItem(CouncilorPositionUpdated e)
		{
			this.UpdateListItem(this.councilor, false);
		}

		// Token: 0x06004E18 RID: 19992 RVA: 0x00218B13 File Offset: 0x00216D13
		private void UpdateCouncilorListItem(CouncilorMissionUpdated e)
		{
			this.UpdateListItem(this.councilor, false);
		}

		// Token: 0x06004E19 RID: 19993 RVA: 0x00218B22 File Offset: 0x00216D22
		private void UpdateCouncilorListItem(CouncilorVisibilityChanged e)
		{
			this.UpdateListItem(this.councilor, false);
		}

		// Token: 0x06004E1A RID: 19994 RVA: 0x00218B31 File Offset: 0x00216D31
		private void UpdateCouncilorListItem(CouncilorValuesChanged e)
		{
			this.UpdateListItem(this.councilor, true);
		}

		// Token: 0x06004E1B RID: 19995 RVA: 0x00218B40 File Offset: 0x00216D40
		public void AddArmyListeners()
		{
			if (this.army != null)
			{
				GameControl.eventManager.AddListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null, this.army, false, true);
				GameControl.eventManager.AddListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.UpdateArmyListItem), this.army.armyStatusUpdateEventName, this.army, true, false);
				GameControl.eventManager.AddListener<StartArmyOperation>(new EventManager.EventDelegate<StartArmyOperation>(this.UpdateArmyListItem), null, this.army, true, false);
				GameControl.eventManager.AddListener<OperationExecuted>(new EventManager.EventDelegate<OperationExecuted>(this.UpdateArmyListItem), null, this.army, true, false);
			}
		}

		// Token: 0x06004E1C RID: 19996 RVA: 0x00218BE4 File Offset: 0x00216DE4
		public void RemoveArmyListeners(bool noNullCheck = true)
		{
			if (this.army != null)
			{
				GameControl.eventManager.RemoveListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.UpdateArmyListItem), this.army.armyStatusUpdateEventName);
			}
			if (this.army != null || noNullCheck)
			{
				GameControl.eventManager.RemoveListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null);
				GameControl.eventManager.RemoveListener<StartArmyOperation>(new EventManager.EventDelegate<StartArmyOperation>(this.UpdateArmyListItem), null);
				GameControl.eventManager.RemoveListener<OperationExecuted>(new EventManager.EventDelegate<OperationExecuted>(this.UpdateArmyListItem), null);
			}
		}

		// Token: 0x06004E1D RID: 19997 RVA: 0x00218C75 File Offset: 0x00216E75
		private void UpdateArmyListItem(ArmyStatusUpdate e)
		{
			this.UpdateListItem(this.army);
		}

		// Token: 0x06004E1E RID: 19998 RVA: 0x00218C83 File Offset: 0x00216E83
		private void UpdateArmyListItem(StartArmyOperation e)
		{
			this.UpdateListItem(this.army);
		}

		// Token: 0x06004E1F RID: 19999 RVA: 0x00218C91 File Offset: 0x00216E91
		private void UpdateArmyListItem(OperationExecuted e)
		{
			this.UpdateListItem(this.army);
		}

		// Token: 0x06004E20 RID: 20000 RVA: 0x00218C9F File Offset: 0x00216E9F
		private void OnGameStateArchived(GameStateArchived e)
		{
			this.RemoveListeners(true);
			base.gameObject.SetActive(false);
			this.controller.UpdateFinderList();
		}

		// Token: 0x06004E21 RID: 20001 RVA: 0x00218CC0 File Offset: 0x00216EC0
		public void AddHabListeners()
		{
			if (this.hab != null)
			{
				GameControl.eventManager.AddListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null, this.hab, false, true);
				GameControl.eventManager.AddListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.OnHabModuleConstructionStatusChange), null, this.hab, true, false);
				GameControl.eventManager.AddListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.OnSectorAssignedToFaction), null, this.hab, true, false);
				if (this.hab.IsBase)
				{
					GameControl.eventManager.AddListener<BeginBombardment>(new EventManager.EventDelegate<BeginBombardment>(this.OnBeginBombardment), null, this.hab, false, false);
					GameControl.eventManager.AddListener<EndBombardment>(new EventManager.EventDelegate<EndBombardment>(this.OnEndBombardment), null, this.hab, false, false);
				}
				GameControl.eventManager.AddListener<BeginHabAssault>(new EventManager.EventDelegate<BeginHabAssault>(this.OnBeginAssault), null, this.hab, false, false);
				GameControl.eventManager.AddListener<EndHabAssault>(new EventManager.EventDelegate<EndHabAssault>(this.OnEndAssault), null, this.hab, false, false);
			}
		}

		// Token: 0x06004E22 RID: 20002 RVA: 0x00218DC4 File Offset: 0x00216FC4
		public void RemoveHabListeners(bool noNullCheck = true)
		{
			if (this.hab != null || noNullCheck)
			{
				GameControl.eventManager.RemoveListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null);
				GameControl.eventManager.RemoveListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.OnHabModuleConstructionStatusChange), null);
				GameControl.eventManager.RemoveListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.OnSectorAssignedToFaction), null);
				GameControl.eventManager.RemoveListener<BeginBombardment>(new EventManager.EventDelegate<BeginBombardment>(this.OnBeginBombardment), null);
				GameControl.eventManager.RemoveListener<EndBombardment>(new EventManager.EventDelegate<EndBombardment>(this.OnEndBombardment), null);
				GameControl.eventManager.RemoveListener<BeginHabAssault>(new EventManager.EventDelegate<BeginHabAssault>(this.OnBeginAssault), null);
				GameControl.eventManager.RemoveListener<EndHabAssault>(new EventManager.EventDelegate<EndHabAssault>(this.OnEndAssault), null);
			}
		}

		// Token: 0x06004E23 RID: 20003 RVA: 0x00218E88 File Offset: 0x00217088
		public void AddFleetListeners()
		{
			if (this.fleet != null)
			{
				GameControl.eventManager.AddListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null, this.fleet, false, true);
				GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.UpdateFleetListItem), null, this.fleet, true, false);
				GameControl.eventManager.AddListener<StartFleetOperation>(new EventManager.EventDelegate<StartFleetOperation>(this.UpdateFleetListItem), null, this.fleet, true, false);
				GameControl.eventManager.AddListener<OperationExecuted>(new EventManager.EventDelegate<OperationExecuted>(this.UpdateFleetListItem), null, this.fleet, true, false);
				GameControl.eventManager.AddListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.UpdateFleetListItem), null, this.fleet, true, false);
				GameControl.eventManager.AddListener<FleetAvailabilityChange>(new EventManager.EventDelegate<FleetAvailabilityChange>(this.UpdateFleetListItem), null, this.fleet, true, false);
			}
		}

		// Token: 0x06004E24 RID: 20004 RVA: 0x00218F60 File Offset: 0x00217160
		public void RemoveFleetListeners(bool noNullCheck = true)
		{
			if (this.fleet != null || noNullCheck)
			{
				GameControl.eventManager.RemoveListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null);
				GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.UpdateFleetListItem), null);
				GameControl.eventManager.RemoveListener<StartFleetOperation>(new EventManager.EventDelegate<StartFleetOperation>(this.UpdateFleetListItem), null);
				GameControl.eventManager.RemoveListener<OperationExecuted>(new EventManager.EventDelegate<OperationExecuted>(this.UpdateFleetListItem), null);
				GameControl.eventManager.RemoveListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.UpdateFleetListItem), null);
				GameControl.eventManager.RemoveListener<FleetAvailabilityChange>(new EventManager.EventDelegate<FleetAvailabilityChange>(this.UpdateFleetListItem), null);
			}
		}

		// Token: 0x06004E25 RID: 20005 RVA: 0x0021900A File Offset: 0x0021720A
		private void UpdateFleetListItem(FleetArrivesAtDestination e)
		{
			this.UpdateListItem(this.fleet);
		}

		// Token: 0x06004E26 RID: 20006 RVA: 0x00219018 File Offset: 0x00217218
		private void UpdateFleetListItem(StartFleetOperation e)
		{
			this.UpdateListItem(this.fleet);
		}

		// Token: 0x06004E27 RID: 20007 RVA: 0x00219026 File Offset: 0x00217226
		private void UpdateFleetListItem(FleetAvailabilityChange e)
		{
			this.UpdateListItem(this.fleet);
		}

		// Token: 0x06004E28 RID: 20008 RVA: 0x00219034 File Offset: 0x00217234
		private void UpdateFleetListItem(OperationExecuted e)
		{
			if (this.fleet != null && this.fleet.faction == this.controller.activePlayer)
			{
				this.UpdateListItem(this.fleet);
				return;
			}
			this.RemoveFleetListeners(true);
		}

		// Token: 0x06004E29 RID: 20009 RVA: 0x00219080 File Offset: 0x00217280
		private void UpdateFleetListItem(FleetUndocks e)
		{
			this.UpdateListItem(this.fleet);
		}

		// Token: 0x06004E2A RID: 20010 RVA: 0x0021908E File Offset: 0x0021728E
		public void RemoveListeners(bool noNullCheck)
		{
			this.RemoveCouncilorListeners(noNullCheck);
			this.RemoveHabListeners(noNullCheck);
			this.RemoveFleetListeners(noNullCheck);
			this.RemoveArmyListeners(noNullCheck);
		}

		// Token: 0x06004E2B RID: 20011 RVA: 0x002190AC File Offset: 0x002172AC
		public void SelectFinderObject()
		{
			switch (this.itemType)
			{
			case FinderListItemType.Councilor:
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_MyCouncilorSelect", false, false);
				TIUtilities.GotoGameState(this.councilor, false, true, true);
				return;
			case FinderListItemType.Fleet:
				TIUtilities.GotoGameState(this.fleet, false, true, true, true, false, -1f);
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_MyFleetSelect", false, false);
				return;
			case FinderListItemType.Army:
				SoundEffectController.PlaySelectSound(this.army);
				TIUtilities.GotoGameState(this.army, false, true, true, true, false, -1f);
				return;
			case FinderListItemType.Hab:
				TIUtilities.GotoGameState(this.hab, false, true, true, true, false, -1f);
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_MyHabSelect", false, false);
				return;
			default:
				return;
			}
		}

		// Token: 0x06004E2C RID: 20012 RVA: 0x00219158 File Offset: 0x00217358
		public void UpdateListItem(FinderListItem_Data data)
		{
			if (base.gameObject != null)
			{
				this.editModeCanvas.SetActive(data.showEditMode);
				switch (this.itemType)
				{
				case FinderListItemType.Councilor:
					this.UpdateListItem(this.councilor, false);
					return;
				case FinderListItemType.Fleet:
					this.UpdateListItem(this.fleet);
					return;
				case FinderListItemType.Army:
					this.UpdateListItem(this.army);
					return;
				case FinderListItemType.Hab:
					this.UpdateListItem(this.hab);
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06004E2D RID: 20013 RVA: 0x002191D8 File Offset: 0x002173D8
		private void UpdateListItem(TIArmyState army)
		{
			if (army == null || army.archived || army.destroyed || army.faction != this.controller.activePlayer || this.statusIcon == null)
			{
				return;
			}
			this.itemName.SetText(Loc.T("UI.GeneralControls.FinderArmyLine", new object[]
			{
				(army.deploymentType == DeploymentType.Naval) ? new StringBuilder(army.displayName).Append(TemplateManager.global.navyInlineSpritePath).ToString() : army.displayName,
				army.strength.ToPercent("P0")
			}));
			this.itemIcon.sprite = army.GetForegroundIcon();
			this.itemBackground.sprite = army.GetIconBackgroundSprite;
			this.itemBackground.color = army.faction.template.color;
			this.itemLocation.sprite = army.currentRegion.nation.flag;
			List<OperationData> list = army.CurrentOperations();
			if (list != null && list.Count > 0)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(army.CurrentOperations()[0].operation.GetOperationIconImagePath_Off(), this.statusIcon);
				this.statusIcon.enabled = true;
				return;
			}
			if (army.InBattleWithArmiesOrRegionDefenses())
			{
				this.statusIcon.sprite = AssetCacheManager.armyCombatIcon;
				this.statusIcon.enabled = true;
				return;
			}
			if (army.huntingXenofauna)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("operations/ICO_SetHuntXenoformingOperation_off", this.statusIcon);
				this.statusIcon.enabled = true;
				return;
			}
			this.statusIcon.enabled = false;
		}

		// Token: 0x06004E2E RID: 20014 RVA: 0x00219384 File Offset: 0x00217584
		private void UpdateListItem(TICouncilorState councilor, bool forceUpdate = false)
		{
			if (councilor == null || councilor.faction == null || councilor.status == CouncilorStatus.Dead || !TIGameState.Valid(councilor))
			{
				return;
			}
			this.itemName.SetText(councilor.displayName);
			this.itemIcon.sprite = councilor.GetIcon(forceUpdate);
			GameControl.assetLoader.LoadAssetForImageAssignment(councilor.iconBackground, this.itemBackground);
			this.itemBackground.color = councilor.faction.template.color;
			TIGameState tigameState = TIMissionPhaseState.CouncilorLastKnownLocation(GameControl.control.activePlayer, councilor);
			if (tigameState.isRegionState)
			{
				this.itemLocation.sprite = tigameState.ref_nation.flag;
			}
			else if (tigameState.ref_spaceBody != null)
			{
				this.itemLocation.sprite = tigameState.ref_spaceBody.icon;
			}
			else if (tigameState.ref_fleet != null && !tigameState.ref_fleet.archived)
			{
				this.itemLocation.sprite = tigameState.ref_fleet.icon;
			}
			if (councilor.faction == this.controller.activePlayer && councilor.HasMission)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(councilor.GetCurrentMissionIcon(false), this.statusIcon);
				this.statusIcon.enabled = true;
				return;
			}
			if (this.statusIcon != null)
			{
				this.statusIcon.enabled = false;
			}
		}

		// Token: 0x06004E2F RID: 20015 RVA: 0x002194F4 File Offset: 0x002176F4
		private void OnHabModuleConstructionStatusChange(HabModuleConstructionStatusChange e)
		{
			this.UpdateListItem(this.hab);
		}

		// Token: 0x06004E30 RID: 20016 RVA: 0x00219502 File Offset: 0x00217702
		private void OnSectorAssignedToFaction(SectorAssignedToFaction e)
		{
			if (e.sector.coreSector)
			{
				this.UpdateListItem(this.hab);
			}
		}

		// Token: 0x06004E31 RID: 20017 RVA: 0x0021951D File Offset: 0x0021771D
		private void OnBeginBombardment(BeginBombardment e)
		{
			this.statusIcon.sprite = AssetCacheManager.armyCombatIcon;
			this.statusIcon.enabled = true;
		}

		// Token: 0x06004E32 RID: 20018 RVA: 0x0021953B File Offset: 0x0021773B
		private void OnEndBombardment(EndBombardment e)
		{
			if (!this.hab.deleted && this.hab != null && !this.hab.archived)
			{
				this.UpdateListItem(this.hab);
			}
		}

		// Token: 0x06004E33 RID: 20019 RVA: 0x00219571 File Offset: 0x00217771
		private void OnBeginAssault(BeginHabAssault e)
		{
			this.statusIcon.sprite = AssetCacheManager.armyCombatIcon;
			this.statusIcon.enabled = true;
		}

		// Token: 0x06004E34 RID: 20020 RVA: 0x00219590 File Offset: 0x00217790
		private void OnEndAssault(EndHabAssault e)
		{
			if (!this.hab.deleted && this.hab != null && !this.hab.archived && this.hab.faction == GameControl.control.activePlayer)
			{
				this.UpdateListItem(this.hab);
			}
		}

		// Token: 0x06004E35 RID: 20021 RVA: 0x002195F0 File Offset: 0x002177F0
		private void UpdateListItem(TIHabState hab)
		{
			if (!TIGameState.Valid(hab) || hab.archived || this.statusIcon == null)
			{
				return;
			}
			this.itemName.text = hab.displayName;
			if (!string.IsNullOrEmpty(hab.customHabIconResource))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(hab.customHabIconResource, this.itemIcon);
			}
			else
			{
				this.itemIcon.sprite = hab.icon;
			}
			if (hab.underAssault || (hab.IsBase && hab.underBombardment) || (hab.IsStation && hab.dockedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => x.faction != hab.faction)))
			{
				this.statusIcon.sprite = AssetCacheManager.armyCombatIcon;
				this.statusIcon.enabled = true;
				return;
			}
			if (hab.activeSectors.Any<TISectorState>((TISectorState x) => x.habModules.Any<TIHabModuleState>((TIHabModuleState y) => y.underConstruction)))
			{
				this.statusIcon.enabled = true;
				GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathUnderConstructionIcon, this.statusIcon);
				return;
			}
			if (hab.activeSectors.Any<TISectorState>((TISectorState x) => x.habModules.Any<TIHabModuleState>((TIHabModuleState y) => y.empty || y.destroyed)))
			{
				this.statusIcon.enabled = true;
				GameControl.assetLoader.LoadAssetForImageAssignment("icons_2d/ICO_new_module_upgrade", this.statusIcon);
				return;
			}
			if (hab.activeSectors.Any<TISectorState>((TISectorState x) => x.habModules.Any<TIHabModuleState>((TIHabModuleState y) => !y.powered)))
			{
				this.statusIcon.enabled = true;
				GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathHabPowerAlertIcon, this.statusIcon);
				return;
			}
			this.statusIcon.enabled = false;
		}

		// Token: 0x06004E36 RID: 20022 RVA: 0x0021980C File Offset: 0x00217A0C
		public void ForceHighlight(bool highlight = true)
		{
			finderHighlightToggle component = base.GetComponent<finderHighlightToggle>();
			if (highlight)
			{
				ColorBlock colors = this.finderButton.colors;
				colors.normalColor = this.finderButton.colors.highlightedColor;
				this.finderButton.colors = colors;
				component.highlightTimer = 2f;
				component.enabled = true;
				return;
			}
			ColorBlock colors2 = this.finderButton.colors;
			colors2.normalColor = this.finderButton.colors.disabledColor;
			this.finderButton.colors = colors2;
			component.enabled = false;
		}

		// Token: 0x06004E37 RID: 20023 RVA: 0x002198A4 File Offset: 0x00217AA4
		private void UpdateListItem(TISpaceFleetState fleet)
		{
			if (!TIGameState.Valid(fleet) || fleet.dummyFleet || fleet.archived || fleet.ships.Count == 0 || this.statusIcon == null)
			{
				return;
			}
			this.itemName.SetText(fleet.GetDisplayName(fleet.faction));
			if (!fleet.transferAssigned)
			{
				this.itemLocation.sprite = fleet.barycenter.icon;
			}
			else
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathFleetInTransitIcon, this.itemLocation);
			}
			if (fleet.dockedOrLanded)
			{
				this.statusIcon.sprite = (fleet.dockedLocation.isHabState ? fleet.dockedLocation.ref_hab.icon : fleet.dockedLocation.ref_habSite.parentBody.icon);
				this.statusIcon.enabled = true;
				return;
			}
			List<OperationData> list = fleet.CurrentOperations();
			if (list != null && list.Count > 0)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(fleet.CurrentOperations()[0].operation.GetOperationIconImagePath_Off(), this.statusIcon);
				this.statusIcon.enabled = true;
				return;
			}
			if (fleet.unavailableForOperations)
			{
				this.statusIcon.sprite = AssetCacheManager.spaceCombatIcon;
				this.statusIcon.enabled = true;
				return;
			}
			if (fleet.huntingXenofauna)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("operations/ICO_SetContinuousBombardXenoformingOperation_off", this.statusIcon);
				this.statusIcon.enabled = true;
				return;
			}
			this.statusIcon.enabled = false;
		}

		// Token: 0x06004E38 RID: 20024 RVA: 0x00219A30 File Offset: 0x00217C30
		public void OnClickChangeSortValue(int value)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			int finderSortOverride = this.gamestate.finderSortOverride;
			this.gamestate.finderSortOverride += value;
			this.SwapSortIndex(finderSortOverride);
			this.controller.UpdateFinderList();
		}

		// Token: 0x06004E39 RID: 20025 RVA: 0x00219A7C File Offset: 0x00217C7C
		public void OnClickSetMaxSortValue()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			int finderSortOverride = this.gamestate.finderSortOverride;
			this.gamestate.finderSortOverride = 0;
			this.PushSortIndex(true, finderSortOverride);
			this.controller.UpdateFinderList();
		}

		// Token: 0x06004E3A RID: 20026 RVA: 0x00219AC0 File Offset: 0x00217CC0
		public void OnClickSetMinSortValue()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			int finderSortOverride = this.gamestate.finderSortOverride;
			int num = this.SetToMaxSortIndex(finderSortOverride);
			if (num > finderSortOverride)
			{
				this.gamestate.finderSortOverride = num;
				this.PushSortIndex(false, finderSortOverride);
			}
			this.controller.UpdateFinderList();
		}

		// Token: 0x06004E3B RID: 20027 RVA: 0x00219B10 File Offset: 0x00217D10
		public void SwapSortIndex(int originalIndex)
		{
			foreach (TIGameState tigameState in this.controller.FinderItems(false))
			{
				if (this.gamestate.isCouncilorState && tigameState.isCouncilorState && this.gamestate.ID != tigameState.ID && this.gamestate.finderSortOverride == tigameState.finderSortOverride)
				{
					tigameState.finderSortOverride = originalIndex;
					return;
				}
				if (this.gamestate.isArmyState && tigameState.isArmyState && this.gamestate.ID != tigameState.ID && this.gamestate.finderSortOverride == tigameState.finderSortOverride)
				{
					tigameState.finderSortOverride = originalIndex;
					return;
				}
				if (this.gamestate.isHabState && tigameState.isHabState && this.gamestate.ID != tigameState.ID && this.gamestate.finderSortOverride == tigameState.finderSortOverride)
				{
					tigameState.finderSortOverride = originalIndex;
					return;
				}
				if (this.gamestate.isSpaceFleetState && tigameState.isSpaceFleetState && this.gamestate.ID != tigameState.ID && this.gamestate.finderSortOverride == tigameState.finderSortOverride)
				{
					tigameState.finderSortOverride = originalIndex;
					return;
				}
			}
			this.gamestate.finderSortOverride = originalIndex;
		}

		// Token: 0x06004E3C RID: 20028 RVA: 0x00219CAC File Offset: 0x00217EAC
		public void PushSortIndex(bool up, int originalIndex)
		{
			foreach (TIGameState tigameState in this.controller.FinderItems(false))
			{
				if (up)
				{
					if (this.gamestate.isCouncilorState && tigameState.isCouncilorState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride < originalIndex)
					{
						TIGameState tigameState2 = tigameState;
						int num = tigameState2.finderSortOverride;
						tigameState2.finderSortOverride = num + 1;
					}
					if (this.gamestate.isArmyState && tigameState.isArmyState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride < originalIndex)
					{
						TIGameState tigameState3 = tigameState;
						int num = tigameState3.finderSortOverride;
						tigameState3.finderSortOverride = num + 1;
					}
					if (this.gamestate.isHabState && tigameState.isHabState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride < originalIndex)
					{
						TIGameState tigameState4 = tigameState;
						int num = tigameState4.finderSortOverride;
						tigameState4.finderSortOverride = num + 1;
					}
					if (this.gamestate.isSpaceFleetState && tigameState.isSpaceFleetState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride < originalIndex)
					{
						TIGameState tigameState5 = tigameState;
						int num = tigameState5.finderSortOverride;
						tigameState5.finderSortOverride = num + 1;
					}
				}
				else
				{
					if (this.gamestate.isCouncilorState && tigameState.isCouncilorState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride > originalIndex)
					{
						TIGameState tigameState6 = tigameState;
						int num = tigameState6.finderSortOverride;
						tigameState6.finderSortOverride = num - 1;
					}
					if (this.gamestate.isArmyState && tigameState.isArmyState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride > originalIndex)
					{
						TIGameState tigameState7 = tigameState;
						int num = tigameState7.finderSortOverride;
						tigameState7.finderSortOverride = num - 1;
					}
					if (this.gamestate.isHabState && tigameState.isHabState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride > originalIndex)
					{
						TIGameState tigameState8 = tigameState;
						int num = tigameState8.finderSortOverride;
						tigameState8.finderSortOverride = num - 1;
					}
					if (this.gamestate.isSpaceFleetState && tigameState.isSpaceFleetState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride > originalIndex)
					{
						TIGameState tigameState9 = tigameState;
						int num = tigameState9.finderSortOverride;
						tigameState9.finderSortOverride = num - 1;
					}
				}
			}
		}

		// Token: 0x06004E3D RID: 20029 RVA: 0x00219F58 File Offset: 0x00218158
		public int SetToMaxSortIndex(int originalValue)
		{
			int num = -1;
			foreach (TIGameState tigameState in this.controller.FinderItems(false))
			{
				if (this.gamestate.isCouncilorState && tigameState.isCouncilorState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride > num)
				{
					num = tigameState.finderSortOverride;
				}
				if (this.gamestate.isArmyState && tigameState.isArmyState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride > num)
				{
					num = tigameState.finderSortOverride;
				}
				if (this.gamestate.isHabState && tigameState.isHabState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride > num)
				{
					num = tigameState.finderSortOverride;
				}
				if (this.gamestate.isSpaceFleetState && tigameState.isSpaceFleetState && this.gamestate.ID != tigameState.ID && tigameState.finderSortOverride > num)
				{
					num = tigameState.finderSortOverride;
				}
			}
			if (num > originalValue)
			{
				return num;
			}
			return originalValue;
		}

		// Token: 0x06004E3E RID: 20030 RVA: 0x0021A0BC File Offset: 0x002182BC
		private void OnDestroy()
		{
			this.RemoveListeners(true);
		}

		// Token: 0x04003198 RID: 12696
		public Image itemIcon;

		// Token: 0x04003199 RID: 12697
		public Image itemBackground;

		// Token: 0x0400319A RID: 12698
		public TMP_Text itemName;

		// Token: 0x0400319B RID: 12699
		public Image itemLocation;

		// Token: 0x0400319C RID: 12700
		public Image statusIcon;

		// Token: 0x0400319D RID: 12701
		public Button finderButton;

		// Token: 0x0400319E RID: 12702
		public GameObject editModeCanvas;

		// Token: 0x0400319F RID: 12703
		private FinderListItemType itemType;

		// Token: 0x040031A0 RID: 12704
		private GeneralControlsController controller;

		// Token: 0x040031A1 RID: 12705
		private TIGameState gamestate;

		// Token: 0x040031A2 RID: 12706
		private TIArmyState army;

		// Token: 0x040031A3 RID: 12707
		private TICouncilorState councilor;

		// Token: 0x040031A4 RID: 12708
		private TISpaceFleetState fleet;

		// Token: 0x040031A5 RID: 12709
		private TIHabState hab;
	}
}
