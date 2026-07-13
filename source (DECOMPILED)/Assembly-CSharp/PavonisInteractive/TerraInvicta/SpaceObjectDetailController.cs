using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008D1 RID: 2257
	public class SpaceObjectDetailController : CanvasControllerBase
	{
		// Token: 0x06005637 RID: 22071 RVA: 0x00275E40 File Offset: 0x00274040
		public override void Initialize()
		{
			base.Initialize();
			this.naturalBodyPanel.gameObject.SetActive(true);
			this.naturalBodyPanel.enabled = false;
			this.enemySpaceFleetPanel.gameObject.SetActive(true);
			this.enemySpaceFleetPanel.enabled = false;
			this.mySpaceFleetPanel.gameObject.SetActive(true);
			this.mySpaceFleetPanel.enabled = false;
			this.habPanel.gameObject.SetActive(true);
			this.habPanel.enabled = false;
			this.lagrangePointPanel.gameObject.SetActive(true);
			this.lagrangePointPanel.enabled = false;
			this.fleetName.SetText(Loc.T("UI.Space.Fleet.Header.Name"));
			this.fleetAltitude.SetText(Loc.T("UI.Space.AltitudeKM"));
			this.stationHeaderName.SetText(Loc.T("UI.Space.Stations.Header.Name"));
			this.stationHeaderAltitude.SetText(Loc.T("UI.Space.AltitudeKM"));
			this.stationHeaderControlPoints.SetText(Loc.T("UI.Space.Stations.Header.Sectors"));
			this.lagrange_stationHeaderName.SetText(Loc.T("UI.Space.Stations.Header.Name"));
			this.lagrange_stationHeaderAltitude.SetText(Loc.T("UI.Space.AltitudeKM"));
			this.lagrange_stationHeaderControlPoints.SetText(Loc.T("UI.Space.Stations.Header.Sectors"));
			this.fleetDVHeader.SetText(Loc.T("UI.Space.kps", new object[] { "" }).Trim());
			this.fleetSmallShipsHeader.SetText(Loc.T("UI.Space.FleetHeaderSmallShips"));
			this.fleetMediumShipsHeader.SetText(Loc.T("UI.Space.FleetHeaderMediumShips"));
			this.fleetLargeShipsHeader.SetText(Loc.T("UI.Space.FleetHeaderLargeShips"));
			this.moonsHeaderName.SetText(Loc.T("UI.Space.Moons.Header.Name"));
			this.moonsHeaderType.SetText(Loc.T("UI.Space.Moons.Header.Type"));
			this.moonsHeaderBases.SetText(Loc.T("UI.Space.Moons.Header.Bases"));
			this.councilorHeaderName.SetText(Loc.T("UI.Space.Councilors.Header.Name"));
			this.councilorHeaderLocation.SetText(Loc.T(string.Empty));
			this.lagrange_councilorHeaderName.SetText(Loc.T("UI.Space.Councilors.Header.Name"));
			this.lagrange_councilorHeaderLocation.SetText(string.Empty);
			this.natural_orbitHeaderName.SetText(Loc.T("UI.Space.Orbits.Header.Name"));
			this.natural_orbitHeaderAltitude.SetText(Loc.T("UI.Space.AltitudeKM"));
			this.lagrange_orbitHeaderName.SetText(Loc.T("UI.Space.Orbits.Header.Name"));
			this.lagrange_orbitHeaderAltitude.SetText(Loc.T("UI.Space.AltitudeKM"));
			this.habSectorHeaderName.SetText(Loc.T("UI.Space.Hab.Header.SectorName"));
			this.habCouncilorHeaderLocation.SetText(Loc.T("UI.Space.Councilors.Header.Location"));
			this.maxTierTip.SetDelegate("BodyText", delegate
			{
				string text = "UI.Space.MaxTier_SpaceBody";
				object[] array = new object[1];
				int num = 0;
				TIGameState tigameState = this.selectedSpaceObject;
				object obj;
				if (tigameState == null)
				{
					obj = null;
				}
				else
				{
					TINaturalSpaceObjectState ref_naturalSpaceObject = tigameState.ref_naturalSpaceObject;
					obj = ((ref_naturalSpaceObject != null) ? ref_naturalSpaceObject.maxHabTier.ToString() : null);
				}
				array[num] = obj;
				return Loc.T(text, array);
			});
			this.lp_maxTierTip.SetDelegate("BodyText", delegate
			{
				string text2 = "UI.Space.MaxTier_LagrangePoint";
				object[] array2 = new object[1];
				int num2 = 0;
				TIGameState tigameState2 = this.selectedSpaceObject;
				object obj2;
				if (tigameState2 == null)
				{
					obj2 = null;
				}
				else
				{
					TINaturalSpaceObjectState ref_naturalSpaceObject2 = tigameState2.ref_naturalSpaceObject;
					obj2 = ((ref_naturalSpaceObject2 != null) ? ref_naturalSpaceObject2.maxHabTier.ToString() : null);
				}
				array2[num2] = obj2;
				return Loc.T(text2, array2);
			});
			this.hab_fleetName.SetText(Loc.T("UI.Space.Fleet.Header.Name"));
			this.hab_fleetAltitudeHeader.SetText(Loc.T("UI.Space.Altitude"));
			this.hab_fleetDVHeader.SetText(Loc.T("UI.Space.kps", new object[] { "" }).Trim());
			this.hab_fleetSmallShipsHeader.SetText(Loc.T("UI.Space.FleetHeaderSmallShips"));
			this.hab_fleetMediumShipsHeader.SetText(Loc.T("UI.Space.FleetHeaderMediumShips"));
			this.hab_fleetLargeShipsHeader.SetText(Loc.T("UI.Space.FleetHeaderLargeShips"));
			this.lp_fleetName.SetText(Loc.T("UI.Space.Fleet.Header.Name"));
			this.lp_fleetAltitudeHeader.SetText(Loc.T("UI.Space.Altitude"));
			this.lp_fleetDVHeader.SetText(Loc.T("UI.Space.kps", new object[] { "" }).Trim());
			this.lp_fleetSmallShipsHeader.SetText(Loc.T("UI.Space.FleetHeaderSmallShips"));
			this.lp_fleetMediumShipsHeader.SetText(Loc.T("UI.Space.FleetHeaderMediumShips"));
			this.lp_fleetLargeShipsHeader.SetText(Loc.T("UI.Space.FleetHeaderLargeShips"));
			this.natural_orbitHeaderGs.SetText("BodyText", Loc.T("UI.Space.OrbitAccelGs"));
			this.lagrange_orbitHeaderGs.SetText("BodyText", Loc.T("UI.Space.OrbitAccelGs"));
			this.natural_amatHeader.SetText("BodyText", Loc.T("UI.Space.AMAT", new object[] { TemplateManager.global.antimatterInlineSpritePath }));
			this.assaultCombatTip.SetText("BodyText", Loc.T("UI.Habs.TwoAssaultValues"));
			GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathWaterIcon, this.waterIcon);
			GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathVolatilesIcon, this.volatilesIcon);
			GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathBaseMetalsIcon, this.metalsIcon);
			GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathNobleMetalsIcon, this.noblesIcon);
			GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathFissilesIcon, this.fissilesIcon);
			base.canvasManager.RegisterAssetPanelDisableOrder(AssetPanel.MyFleet, new Action(this.DisablePlayerFleetPanel));
			base.canvasManager.RegisterInfoPanelDisableOrder(InfoPanel.HabDetail, new Action(this.DisableHabPanel));
			base.canvasManager.RegisterInfoPanelDisableOrder(InfoPanel.LagrangeDetail, new Action(this.DisableLagrangePointPanel));
			base.canvasManager.RegisterInfoPanelDisableOrder(InfoPanel.SpaceBodyDetail, new Action(this.DisableNaturalSpaceBodyPanel));
			base.canvasManager.RegisterInfoPanelDisableOrder(InfoPanel.FleetDetail, new Action(this.DisableEnemyFleetPanel));
			this.lagrangeDescription.SetText(Loc.T("UI.Space.LagrangePoint"));
			this.lagrangeDescriptionLine2.SetText(Loc.T("UI.Space.LagrangePointDesc"));
			this.lagrangeOrbitTooltip.SetText("BodyText", Loc.T("UI.Space.SemimajorAxisTooltip", new object[]
			{
				string.Empty,
				string.Empty
			}));
			this.lagrange_orbitHeaderAMAT.SetText("BodyText", Loc.T("UI.Space.AMAT", new object[] { TemplateManager.global.antimatterInlineSpritePath }));
			this.myFleetShipsTabButtonText.SetText(Loc.T("UI.Space.Fleet.ShipDetailTab"));
			this.myFleetRefitButtonText.SetText(Loc.T("UI.Space.Fleet.RefitButton"));
			this.myFleetTransferSliderZeroPoint = this.myFleetTransferProgressLine.localPosition.x;
			this.myFleetTransferSliderRange = this.myFleetTransferProgressLine.sizeDelta.x - this.myFleetTransferSliderZeroPoint;
			this.gravityTip.SetText("BodyText", Loc.T("UI.Space.SurfaceGravityTooltip"));
			this.orbitTip.SetDelegate("BodyText", () => SpaceObjectDetailController.SemimajorAxisTooltip(this.selectedSpaceObject.ref_spaceBody));
			this.diameterTip.SetText("BodyText", Loc.T("UI.Space.DimensionsTooltip"));
			this.escapeVelocityTip.SetText("BodyText", Loc.T("UI.Space.OrbitalVelocityTooltip"));
			this.orbitPeriodTip.SetDelegate("BodyText", () => SpaceObjectDetailController.OrbitalPeriodTooltip(this.selectedSpaceObject.ref_spaceBody));
			this.enemyFleetShipsTabButtonText.SetText(Loc.T("UI.Space.Fleet.ShipDetailTab"));
			this.enemyFleetTransferSliderZeroPoint = this.enemyFleetTransferProgressLine.localPosition.x;
			this.enemyFleetTransferSliderRange = this.enemyFleetTransferProgressLine.sizeDelta.x - this.enemyFleetTransferSliderZeroPoint;
			this.alertFleetButtonTip.SetText("BodyText", Loc.T("UI.Alarm.FleetApproachingQuery"));
			this.shipListObject.SetActive(false);
			this.probeDataPanel.SetActive(false);
			this.populationPanel.SetActive(false);
			this.lp_populationPanel.SetActive(false);
			this.pusherTransform.sizeDelta = new Vector2(this.pusherTransform.sizeDelta.x, 465f);
			this.enemyFleetHeader.SetText(Loc.T("UI.Space.Fleet.Header"));
			this.myFleetHeader.SetText(Loc.T("UI.Space.Fleet.Header"));
			this.saveNameText.SetText(Loc.T("UI.Options.SaveName"));
			this.revertNameText.SetText(Loc.T("UI.Options.RevertName"));
			this.saveHabNameText.SetText(Loc.T("UI.Options.SaveName"));
			this.revertHabNameText.SetText(Loc.T("UI.Options.RevertName"));
			this.solarTip.SetDelegate("BodyText", delegate
			{
				TIGameState tigameState3 = this.selectedSpaceObject;
				if (tigameState3 == null)
				{
					return null;
				}
				TINaturalSpaceObjectState ref_naturalSpaceObject3 = tigameState3.ref_naturalSpaceObject;
				if (ref_naturalSpaceObject3 == null)
				{
					return null;
				}
				return ref_naturalSpaceObject3.SolarTip();
			});
			this.lagrangeSolarTip.SetDelegate("BodyText", delegate
			{
				TIGameState tigameState4 = this.selectedSpaceObject;
				if (tigameState4 == null)
				{
					return null;
				}
				TINaturalSpaceObjectState ref_naturalSpaceObject4 = tigameState4.ref_naturalSpaceObject;
				if (ref_naturalSpaceObject4 == null)
				{
					return null;
				}
				return ref_naturalSpaceObject4.SolarTip();
			});
			for (int i = 1; i <= 4; i++)
			{
				this.habSectorFactionImages[i].enabled = false;
			}
			this.DebugPanel.SetActive(false);
		}

		// Token: 0x06005638 RID: 22072 RVA: 0x002766CC File Offset: 0x002748CC
		public override void Show()
		{
			GameControl.eventManager.AddListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.OnInfoScreenOpened), null, null, true, false);
			base.Show();
			TIGameState uiselectedAssetState = GeneralControlsController.UISelectedAssetState;
			if (uiselectedAssetState != null && uiselectedAssetState.isSpaceFleetState)
			{
				this.UpdatePlayerFleetObjectCanvas(GeneralControlsController.UISelectedAssetState.ref_fleet);
			}
			this.mySpaceFleetPanel.gameObject.SetActive(true);
			this.enemySpaceFleetPanel.gameObject.SetActive(true);
			this.lagrangePointPanel.gameObject.SetActive(true);
			this.naturalBodyPanel.gameObject.SetActive(true);
			this.habPanel.gameObject.SetActive(true);
			this.Refresh();
		}

		// Token: 0x06005639 RID: 22073 RVA: 0x00276778 File Offset: 0x00274978
		public override void Hide()
		{
			GameControl.eventManager.RemoveListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.OnInfoScreenOpened), null);
			this.naturalBodyPanel.gameObject.SetActive(false);
			this.enemySpaceFleetPanel.gameObject.SetActive(false);
			this.mySpaceFleetPanel.gameObject.SetActive(false);
			this.habPanel.gameObject.SetActive(false);
			this.lagrangePointPanel.gameObject.SetActive(false);
			if (this.modelInstance != null)
			{
				this.modelInstance.SetActive(false);
			}
			if (this.assetModelInstance != null)
			{
				this.assetModelInstance.SetActive(false);
			}
			if (this.selectionCameraInstance != null)
			{
				global::UnityEngine.Object.Destroy(this.selectionCameraInstance);
			}
			if (this.assetCameraInstance != null)
			{
				global::UnityEngine.Object.Destroy(this.assetCameraInstance);
			}
			base.Hide();
		}

		// Token: 0x0600563A RID: 22074 RVA: 0x00276860 File Offset: 0x00274A60
		public override void Refresh()
		{
			if (this.mySpaceFleetPanel.enabled)
			{
				if (this.myFleetDataDirtyMinor || this.myFleetDataDirtyMajor)
				{
					this.UpdatePlayerFleetObjectCanvas(this.selectedAsset);
					if (this.myFleetDataDirtyMajor && this.mySpaceFleetPanel.enabled)
					{
						this.UpdateAssetPanelImage(this.selectedAsset, true);
					}
				}
				else if (this.selectedAsset.inTransfer && TIFrameCounter.FrameCount % 293 == 0)
				{
					this.UpdatePlayerFleetTransferData(this.selectedAsset);
				}
			}
			if (this.enemySpaceFleetPanel.enabled)
			{
				if (this.enemyFleetDataDirtyMinor || this.enemyFleetDataDirtyMajor)
				{
					this.UpdateEnemyFleetObjectCanvas(this.selectedSpaceObject.ref_fleet);
					if (this.enemyFleetDataDirtyMajor && this.enemySpaceFleetPanel.enabled)
					{
						this.UpdateInfoPanelImage(this.selectedSpaceObject.ref_fleet, true);
					}
				}
				else if (this.selectedSpaceObject.ref_fleet.inTransfer && TIFrameCounter.FrameCount % 293 == 0)
				{
					this.UpdateEnemyFleetTransferData(this.selectedSpaceObject.ref_fleet);
				}
			}
			else if (this.habPanel.enabled && (this.habDataDirtyMinor || this.habDataDirtyMajor))
			{
				this.UpdateHabCanvas(this.selectedSpaceObject.ref_hab);
				if (this.habDataDirtyMajor && this.habPanel.enabled)
				{
					this.UpdateInfoPanelImage(this.selectedSpaceObject.ref_hab, true);
				}
			}
			else if (this.naturalBodyPanel.enabled)
			{
				if (this.spaceBodyDataDirtyMajor)
				{
					this.UpdateNaturalSpaceBodyCanvas(this.selectedSpaceObject.ref_spaceBody);
				}
				else if (this.spaceBodyDataDirtyMinor)
				{
					this.UpdateNaturalSpaceBodyCanvasTransientData(this.selectedSpaceObject.ref_spaceBody);
				}
				else if (TIFrameCounter.FrameCount % 1321 == 0)
				{
					this.UpdateNaturalSpaceObjectLaunchWindowData(this.selectedSpaceObject.ref_spaceBody, this.naturalSpaceBodyLaunchWindow);
				}
			}
			else if (this.lagrangePointPanel.enabled)
			{
				if (this.lagrangeDataDirtyMinor)
				{
					this.UpdateLagrangePointCanvasTransientData(this.selectedSpaceObject.ref_lagrangePoint);
				}
				else if (TIFrameCounter.FrameCount % 1321 == 0)
				{
					this.UpdateNaturalSpaceObjectLaunchWindowData(this.selectedSpaceObject.ref_lagrangePoint, this.lagrangePointNextLaunchWindow);
				}
			}
			this.UpdateSpaceObjectBackButtons();
			this.myFleetDataDirtyMajor = false;
			this.myFleetDataDirtyMinor = false;
			this.enemyFleetDataDirtyMinor = false;
			this.enemyFleetDataDirtyMajor = false;
			this.habDataDirtyMajor = false;
			this.habDataDirtyMinor = false;
			this.spaceBodyDataDirtyMajor = false;
			this.spaceBodyDataDirtyMinor = false;
			this.lagrangeDataDirtyMinor = false;
		}

		// Token: 0x0600563B RID: 22075 RVA: 0x00276ADB File Offset: 0x00274CDB
		private void OnInfoScreenOpened(InfoScreenOpened e)
		{
			if (this.Visible())
			{
				this.Hide();
				GameControl.eventManager.AddListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreSpaceObjectDetailCanvas), null, null, true, false);
			}
		}

		// Token: 0x0600563C RID: 22076 RVA: 0x00276B08 File Offset: 0x00274D08
		private void RestoreSpaceObjectDetailCanvas(InfoScreenClosed e)
		{
			this.Show();
			TISpaceObjectState tispaceObjectState = GeneralControlsController.UIOtherSelectedState as TISpaceObjectState;
			if (TIGameState.Valid(tispaceObjectState) && (tispaceObjectState.ref_hab != null || tispaceObjectState.ref_fleet != null || tispaceObjectState.ref_spaceBody != null) && (this.habPanel.enabled || this.naturalBodyPanel.enabled || this.enemySpaceFleetPanel.enabled))
			{
				this.UpdateInfoPanelImage(tispaceObjectState, true);
			}
			TIGameState uiselectedAssetState = GeneralControlsController.UISelectedAssetState;
			if (uiselectedAssetState != null && uiselectedAssetState.isSpaceFleetState && this.mySpaceFleetPanel.enabled)
			{
				this.UpdateAssetPanelImage(GeneralControlsController.UISelectedAssetState.ref_fleet, true);
			}
			GameControl.eventManager.RemoveListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreSpaceObjectDetailCanvas), null);
		}

		// Token: 0x0600563D RID: 22077 RVA: 0x00276BD0 File Offset: 0x00274DD0
		private void OnGameStateArchived(GameStateArchived e)
		{
			if (e.gameState == this.selectedSpaceObject)
			{
				base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
				return;
			}
			if (e.gameState == this.selectedAsset)
			{
				base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
				return;
			}
			TIGameState tigameState = e.gameState as TISpaceAssetState;
			TICouncilorState ticouncilorState = e.gameState as TICouncilorState;
			if (tigameState != null || (ticouncilorState != null && (ticouncilorState.faction != null || ticouncilorState.status == CouncilorStatus.Dead)))
			{
				this.SetAllDirty();
			}
		}

		// Token: 0x0600563E RID: 22078 RVA: 0x00276C6C File Offset: 0x00274E6C
		private void SetAllDirty()
		{
			if (this.mySpaceFleetPanel.enabled)
			{
				this.myFleetDataDirtyMajor = true;
				this.myFleetDataDirtyMinor = true;
			}
			if (this.enemySpaceFleetPanel.enabled)
			{
				this.enemyFleetDataDirtyMinor = true;
				this.enemyFleetDataDirtyMajor = true;
				return;
			}
			if (this.habPanel.enabled)
			{
				this.habDataDirtyMajor = true;
				this.habDataDirtyMinor = true;
				return;
			}
			if (this.naturalBodyPanel.enabled)
			{
				this.spaceBodyDataDirtyMajor = true;
				this.spaceBodyDataDirtyMinor = true;
				return;
			}
			if (this.lagrangePointPanel.enabled)
			{
				this.lagrangeDataDirtyMinor = true;
			}
		}

		// Token: 0x0600563F RID: 22079 RVA: 0x00276CFC File Offset: 0x00274EFC
		private void OnMajorMyFleetUpdate(ShipsAddedToFleet e)
		{
			this.myFleetDataDirtyMajor = true;
		}

		// Token: 0x06005640 RID: 22080 RVA: 0x00276D05 File Offset: 0x00274F05
		private void OnMajorMyFleetUpdate(ShipsRemovedFromFleet e)
		{
			this.myFleetDataDirtyMajor = true;
		}

		// Token: 0x06005641 RID: 22081 RVA: 0x00276D0E File Offset: 0x00274F0E
		private void OnMajorMyFleetUpdate(CombatEnds e)
		{
			this.myFleetDataDirtyMajor = true;
		}

		// Token: 0x06005642 RID: 22082 RVA: 0x00276D17 File Offset: 0x00274F17
		private void OnMyFleetUpdate(StartFleetOperation e)
		{
			this.myFleetDataDirtyMajor = true;
		}

		// Token: 0x06005643 RID: 22083 RVA: 0x00276D20 File Offset: 0x00274F20
		private void OnMyFleetUpdate(OperationExecuted e)
		{
			this.myFleetDataDirtyMinor = true;
		}

		// Token: 0x06005644 RID: 22084 RVA: 0x00276D29 File Offset: 0x00274F29
		private void OnMyFleetUpdate(FleetArrivesAtDestination e)
		{
			if (e.planetarySurfaceChange)
			{
				this.myFleetDataDirtyMajor = true;
				return;
			}
			this.myFleetDataDirtyMinor = true;
		}

		// Token: 0x06005645 RID: 22085 RVA: 0x00276D42 File Offset: 0x00274F42
		private void OnMyFleetUpdate(CouncilorDepartsShip e)
		{
			this.myFleetDataDirtyMinor = true;
		}

		// Token: 0x06005646 RID: 22086 RVA: 0x00276D4B File Offset: 0x00274F4B
		private void OnMyFleetUpdate(CouncilorVisibilityChanged e)
		{
			this.myFleetDataDirtyMinor = true;
		}

		// Token: 0x06005647 RID: 22087 RVA: 0x00276D54 File Offset: 0x00274F54
		private void OnMyFleetUpdate(CouncilorPositionUpdated e)
		{
			this.myFleetDataDirtyMinor = true;
		}

		// Token: 0x06005648 RID: 22088 RVA: 0x00276D5D File Offset: 0x00274F5D
		private void OnMyFleetUpdate(ShipResupplied e)
		{
			this.myFleetDataDirtyMinor = true;
		}

		// Token: 0x06005649 RID: 22089 RVA: 0x00276D66 File Offset: 0x00274F66
		private void OnMyFleetUpdate(FleetUndocks e)
		{
			this.myFleetDataDirtyMinor = true;
		}

		// Token: 0x0600564A RID: 22090 RVA: 0x00276D6F File Offset: 0x00274F6F
		private void OnMyFleetUpdate(FleetAvailabilityChange e)
		{
			this.myFleetDataDirtyMinor = true;
		}

		// Token: 0x0600564B RID: 22091 RVA: 0x00276D78 File Offset: 0x00274F78
		private void OnMyFleetUpdate(FleetOperationWithDurationComplete e)
		{
			this.myFleetDataDirtyMinor = true;
		}

		// Token: 0x0600564C RID: 22092 RVA: 0x00276D81 File Offset: 0x00274F81
		private void OnMyFleetUpdate(ShipSystemDamageChange e)
		{
			if (TISpaceShipState.visiblyDamagedSystems.Contains(e.system))
			{
				this.myFleetDataDirtyMinor = true;
			}
		}

		// Token: 0x0600564D RID: 22093 RVA: 0x00276D9C File Offset: 0x00274F9C
		public void AddMyFleetListeners()
		{
			GameControl.eventManager.AddListener<ShipsAddedToFleet>(new EventManager.EventDelegate<ShipsAddedToFleet>(this.OnMajorMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<ShipsRemovedFromFleet>(new EventManager.EventDelegate<ShipsRemovedFromFleet>(this.OnMajorMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.OnMajorMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<StartFleetOperation>(new EventManager.EventDelegate<StartFleetOperation>(this.OnMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<OperationExecuted>(new EventManager.EventDelegate<OperationExecuted>(this.OnMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.OnMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<CouncilorDepartsShip>(new EventManager.EventDelegate<CouncilorDepartsShip>(this.OnMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.OnMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.OnMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<ShipResupplied>(new EventManager.EventDelegate<ShipResupplied>(this.OnMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.OnMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<FleetAvailabilityChange>(new EventManager.EventDelegate<FleetAvailabilityChange>(this.OnMyFleetUpdate), null, this.selectedAsset, true, false);
			GameControl.eventManager.AddListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null, this.selectedAsset, false, true);
			GameControl.eventManager.AddListener<FleetOperationWithDurationComplete>(new EventManager.EventDelegate<FleetOperationWithDurationComplete>(this.OnMyFleetUpdate), null, this.selectedAsset, false, false);
			GameControl.eventManager.AddListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.OnMyFleetUpdate), null, this.selectedAsset, true, false);
		}

		// Token: 0x0600564E RID: 22094 RVA: 0x00276F7C File Offset: 0x0027517C
		public void RemoveMyFleetListeners()
		{
			GameControl.eventManager.RemoveListener<ShipsAddedToFleet>(new EventManager.EventDelegate<ShipsAddedToFleet>(this.OnMajorMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<ShipsRemovedFromFleet>(new EventManager.EventDelegate<ShipsRemovedFromFleet>(this.OnMajorMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.OnMajorMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<StartFleetOperation>(new EventManager.EventDelegate<StartFleetOperation>(this.OnMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<OperationExecuted>(new EventManager.EventDelegate<OperationExecuted>(this.OnMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.OnMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorDepartsShip>(new EventManager.EventDelegate<CouncilorDepartsShip>(this.OnMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.OnMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.OnMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<ShipResupplied>(new EventManager.EventDelegate<ShipResupplied>(this.OnMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.OnMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<FleetAvailabilityChange>(new EventManager.EventDelegate<FleetAvailabilityChange>(this.OnMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null);
			GameControl.eventManager.RemoveListener<FleetOperationWithDurationComplete>(new EventManager.EventDelegate<FleetOperationWithDurationComplete>(this.OnMyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.OnMyFleetUpdate), null);
		}

		// Token: 0x0600564F RID: 22095 RVA: 0x002770E2 File Offset: 0x002752E2
		private void OnMajorEnemyFleetUpdate(ShipsAddedToFleet e)
		{
			this.enemyFleetDataDirtyMajor = true;
		}

		// Token: 0x06005650 RID: 22096 RVA: 0x002770EB File Offset: 0x002752EB
		private void OnMajorEnemyFleetUpdate(ShipsRemovedFromFleet e)
		{
			this.enemyFleetDataDirtyMajor = true;
		}

		// Token: 0x06005651 RID: 22097 RVA: 0x002770F4 File Offset: 0x002752F4
		private void OnMajorEnemyFleetUpdate(CombatEnds e)
		{
			this.enemyFleetDataDirtyMajor = true;
		}

		// Token: 0x06005652 RID: 22098 RVA: 0x002770FD File Offset: 0x002752FD
		private void OnEnemyFleetUpdate(StartFleetOperation e)
		{
			this.enemyFleetDataDirtyMinor = true;
		}

		// Token: 0x06005653 RID: 22099 RVA: 0x00277106 File Offset: 0x00275306
		private void OnEnemyFleetUpdate(OperationExecuted e)
		{
			this.enemyFleetDataDirtyMinor = true;
		}

		// Token: 0x06005654 RID: 22100 RVA: 0x0027710F File Offset: 0x0027530F
		private void OnEnemyFleetUpdate(FleetArrivesAtDestination e)
		{
			if (e.planetarySurfaceChange)
			{
				this.enemyFleetDataDirtyMajor = true;
				return;
			}
			this.enemyFleetDataDirtyMinor = true;
		}

		// Token: 0x06005655 RID: 22101 RVA: 0x00277128 File Offset: 0x00275328
		private void OnEnemyFleetUpdate(CouncilorDepartsShip e)
		{
			this.enemyFleetDataDirtyMinor = true;
		}

		// Token: 0x06005656 RID: 22102 RVA: 0x00277131 File Offset: 0x00275331
		private void OnEnemyFleetUpdate(CouncilorVisibilityChanged e)
		{
			this.enemyFleetDataDirtyMinor = true;
		}

		// Token: 0x06005657 RID: 22103 RVA: 0x0027713A File Offset: 0x0027533A
		private void OnEnemyFleetUpdate(CouncilorPositionUpdated e)
		{
			this.enemyFleetDataDirtyMinor = true;
		}

		// Token: 0x06005658 RID: 22104 RVA: 0x00277143 File Offset: 0x00275343
		private void OnEnemyFleetUpdate(ShipResupplied e)
		{
			this.enemyFleetDataDirtyMinor = true;
		}

		// Token: 0x06005659 RID: 22105 RVA: 0x0027714C File Offset: 0x0027534C
		private void OnEnemyFleetUpdate(FleetUndocks e)
		{
			this.enemyFleetDataDirtyMinor = true;
		}

		// Token: 0x0600565A RID: 22106 RVA: 0x00277155 File Offset: 0x00275355
		private void OnEnemyFleetUpdate(FleetAvailabilityChange e)
		{
			this.enemyFleetDataDirtyMinor = true;
		}

		// Token: 0x0600565B RID: 22107 RVA: 0x0027715E File Offset: 0x0027535E
		private void OnEnemyFleetUpdate(FleetOperationWithDurationComplete e)
		{
			this.enemyFleetDataDirtyMinor = true;
		}

		// Token: 0x0600565C RID: 22108 RVA: 0x00277167 File Offset: 0x00275367
		private void OnEnemyFleetShipDamaged(ShipSystemDamageChange e)
		{
			if (TISpaceShipState.visiblyDamagedSystems.Contains(e.system))
			{
				this.myFleetDataDirtyMinor = true;
			}
		}

		// Token: 0x0600565D RID: 22109 RVA: 0x00277184 File Offset: 0x00275384
		private void AddEnemyFleetListeners()
		{
			GameControl.eventManager.AddListener<ShipsAddedToFleet>(new EventManager.EventDelegate<ShipsAddedToFleet>(this.OnMajorEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<ShipsRemovedFromFleet>(new EventManager.EventDelegate<ShipsRemovedFromFleet>(this.OnMajorEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.OnMajorEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<StartFleetOperation>(new EventManager.EventDelegate<StartFleetOperation>(this.OnEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<OperationExecuted>(new EventManager.EventDelegate<OperationExecuted>(this.OnEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.OnEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<CouncilorDepartsShip>(new EventManager.EventDelegate<CouncilorDepartsShip>(this.OnEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.OnEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.OnEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<ShipResupplied>(new EventManager.EventDelegate<ShipResupplied>(this.OnEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.OnEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<FleetAvailabilityChange>(new EventManager.EventDelegate<FleetAvailabilityChange>(this.OnEnemyFleetUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null, this.selectedSpaceObject, false, true);
			GameControl.eventManager.AddListener<FleetOperationWithDurationComplete>(new EventManager.EventDelegate<FleetOperationWithDurationComplete>(this.OnEnemyFleetUpdate), null, this.selectedSpaceObject, false, false);
			GameControl.eventManager.AddListener<AlarmTriggered>(new EventManager.EventDelegate<AlarmTriggered>(this.OnFleetAlarmTriggered), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.OnEnemyFleetShipDamaged), null, this.selectedAsset, true, false);
		}

		// Token: 0x0600565E RID: 22110 RVA: 0x00277384 File Offset: 0x00275584
		private void RemoveEnemyFleetListeners()
		{
			GameControl.eventManager.RemoveListener<ShipsAddedToFleet>(new EventManager.EventDelegate<ShipsAddedToFleet>(this.OnMajorEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<ShipsRemovedFromFleet>(new EventManager.EventDelegate<ShipsRemovedFromFleet>(this.OnMajorEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.OnMajorEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<StartFleetOperation>(new EventManager.EventDelegate<StartFleetOperation>(this.OnEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<OperationExecuted>(new EventManager.EventDelegate<OperationExecuted>(this.OnEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.OnEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorDepartsShip>(new EventManager.EventDelegate<CouncilorDepartsShip>(this.OnEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.OnEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.OnEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<ShipResupplied>(new EventManager.EventDelegate<ShipResupplied>(this.OnEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.OnEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null);
			GameControl.eventManager.RemoveListener<FleetOperationWithDurationComplete>(new EventManager.EventDelegate<FleetOperationWithDurationComplete>(this.OnEnemyFleetUpdate), null);
			GameControl.eventManager.RemoveListener<AlarmTriggered>(new EventManager.EventDelegate<AlarmTriggered>(this.OnFleetAlarmTriggered), null);
			GameControl.eventManager.RemoveListener<ShipSystemDamageChange>(new EventManager.EventDelegate<ShipSystemDamageChange>(this.OnEnemyFleetShipDamaged), null);
		}

		// Token: 0x0600565F RID: 22111 RVA: 0x002774EA File Offset: 0x002756EA
		private void OnSpaceBodyUpdate(HabCreated e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x06005660 RID: 22112 RVA: 0x002774F3 File Offset: 0x002756F3
		private void OnSpaceBodyUpdate(HabDestroyed e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x06005661 RID: 22113 RVA: 0x002774FC File Offset: 0x002756FC
		private void OnSpaceBodyUpdate(HabModuleConstructionStatusChange e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x06005662 RID: 22114 RVA: 0x00277505 File Offset: 0x00275705
		private void OnSpaceBodyUpdate(SectorAssignedToFaction e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x06005663 RID: 22115 RVA: 0x0027750E File Offset: 0x0027570E
		private void OnSpaceBodyUpdate(HabModuleDestroyed e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x06005664 RID: 22116 RVA: 0x00277517 File Offset: 0x00275717
		private void OnSpaceBodyUpdate(CouncilorVisibilityChanged e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x06005665 RID: 22117 RVA: 0x00277520 File Offset: 0x00275720
		private void OnSpaceBodyUpdate(CouncilorPositionUpdated e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x06005666 RID: 22118 RVA: 0x00277529 File Offset: 0x00275729
		private void OnSpaceBodyUpdate(ProspectingBody e)
		{
			this.spaceBodyDataDirtyMajor = true;
		}

		// Token: 0x06005667 RID: 22119 RVA: 0x00277532 File Offset: 0x00275732
		private void OnSpaceBodyUpdate(SpaceBodyProspected e)
		{
			this.spaceBodyDataDirtyMajor = true;
		}

		// Token: 0x06005668 RID: 22120 RVA: 0x0027753B File Offset: 0x0027573B
		private void OnSpaceBodyUpdate(FleetArrivesAtDestination e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x06005669 RID: 22121 RVA: 0x00277544 File Offset: 0x00275744
		private void OnSpaceBodyUpdate(ShipsAddedToFleet e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x0600566A RID: 22122 RVA: 0x0027754D File Offset: 0x0027574D
		private void OnSpaceBodyUpdate(ShipsRemovedFromFleet e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x0600566B RID: 22123 RVA: 0x00277556 File Offset: 0x00275756
		private void OnSpaceBodyUpdate(FleetUndocks e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x0600566C RID: 22124 RVA: 0x0027755F File Offset: 0x0027575F
		private void OnSpaceBodyUpdate(SpaceBodyTagChanged e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x0600566D RID: 22125 RVA: 0x00277568 File Offset: 0x00275768
		private void OnSpaceBodyUpdate(BeginBombardment e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x0600566E RID: 22126 RVA: 0x00277571 File Offset: 0x00275771
		private void OnSpaceBodyUpdate(EndBombardment e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x0600566F RID: 22127 RVA: 0x0027757A File Offset: 0x0027577A
		private void OnSpaceBodyUpdate(BeginHabAssault e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x06005670 RID: 22128 RVA: 0x00277583 File Offset: 0x00275783
		private void OnSpaceBodyUpdate(EndHabAssault e)
		{
			this.spaceBodyDataDirtyMinor = true;
		}

		// Token: 0x06005671 RID: 22129 RVA: 0x0027758C File Offset: 0x0027578C
		private void AddNaturalSpaceBodyListeners()
		{
			GameControl.eventManager.AddListener<HabCreated>(new EventManager.EventDelegate<HabCreated>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<HabDestroyed>(new EventManager.EventDelegate<HabDestroyed>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<HabModuleDestroyed>(new EventManager.EventDelegate<HabModuleDestroyed>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<ProspectingBody>(new EventManager.EventDelegate<ProspectingBody>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<SpaceBodyProspected>(new EventManager.EventDelegate<SpaceBodyProspected>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<ShipsAddedToFleet>(new EventManager.EventDelegate<ShipsAddedToFleet>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<ShipsRemovedFromFleet>(new EventManager.EventDelegate<ShipsRemovedFromFleet>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<SpaceBodyTagChanged>(new EventManager.EventDelegate<SpaceBodyTagChanged>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<BeginBombardment>(new EventManager.EventDelegate<BeginBombardment>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<EndBombardment>(new EventManager.EventDelegate<EndBombardment>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<BeginHabAssault>(new EventManager.EventDelegate<BeginHabAssault>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<EndHabAssault>(new EventManager.EventDelegate<EndHabAssault>(this.OnSpaceBodyUpdate), null, this.selectedSpaceObject, true, false);
		}

		// Token: 0x06005672 RID: 22130 RVA: 0x002777C8 File Offset: 0x002759C8
		private void RemoveNaturalSpaceBodyListeners()
		{
			GameControl.eventManager.RemoveListener<HabCreated>(new EventManager.EventDelegate<HabCreated>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<HabDestroyed>(new EventManager.EventDelegate<HabDestroyed>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<HabModuleDestroyed>(new EventManager.EventDelegate<HabModuleDestroyed>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<ProspectingBody>(new EventManager.EventDelegate<ProspectingBody>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<SpaceBodyProspected>(new EventManager.EventDelegate<SpaceBodyProspected>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<ShipsAddedToFleet>(new EventManager.EventDelegate<ShipsAddedToFleet>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<ShipsRemovedFromFleet>(new EventManager.EventDelegate<ShipsRemovedFromFleet>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<SpaceBodyTagChanged>(new EventManager.EventDelegate<SpaceBodyTagChanged>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<BeginBombardment>(new EventManager.EventDelegate<BeginBombardment>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<EndBombardment>(new EventManager.EventDelegate<EndBombardment>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<BeginHabAssault>(new EventManager.EventDelegate<BeginHabAssault>(this.OnSpaceBodyUpdate), null);
			GameControl.eventManager.RemoveListener<EndHabAssault>(new EventManager.EventDelegate<EndHabAssault>(this.OnSpaceBodyUpdate), null);
		}

		// Token: 0x06005673 RID: 22131 RVA: 0x00277973 File Offset: 0x00275B73
		private void OnHabStructureUpdate(HabModuleConstructionStatusChange e)
		{
			this.habDataDirtyMajor = true;
		}

		// Token: 0x06005674 RID: 22132 RVA: 0x0027797C File Offset: 0x00275B7C
		private void OnHabStructureUpdate(HabModuleDestroyed e)
		{
			this.habDataDirtyMajor = true;
		}

		// Token: 0x06005675 RID: 22133 RVA: 0x00277985 File Offset: 0x00275B85
		private void OnHabStructureUpdate(HabDestroyed e)
		{
			this.habDataDirtyMajor = true;
		}

		// Token: 0x06005676 RID: 22134 RVA: 0x0027798E File Offset: 0x00275B8E
		private void OnHabUpdate(FleetArrivesAtDestination e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x06005677 RID: 22135 RVA: 0x00277997 File Offset: 0x00275B97
		private void OnHabUpdate(FleetUndocks e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x06005678 RID: 22136 RVA: 0x002779A0 File Offset: 0x00275BA0
		private void OnHabUpdate(FleetDisbanded e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x06005679 RID: 22137 RVA: 0x002779A9 File Offset: 0x00275BA9
		private void OnHabUpdate(SectorAssignedToFaction e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x0600567A RID: 22138 RVA: 0x002779B2 File Offset: 0x00275BB2
		private void OnHabUpdate(CouncilorDepartsHab e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x0600567B RID: 22139 RVA: 0x002779BB File Offset: 0x00275BBB
		private void OnHabUpdate(CouncilorVisibilityChanged e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x0600567C RID: 22140 RVA: 0x002779C4 File Offset: 0x00275BC4
		private void OnHabUpdate(CouncilorPositionUpdated e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x0600567D RID: 22141 RVA: 0x002779CD File Offset: 0x00275BCD
		private void OnHabUpdate(HabDefendInterestsUpdated e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x0600567E RID: 22142 RVA: 0x002779D6 File Offset: 0x00275BD6
		private void OnHabUpdate(BeginBombardment e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x0600567F RID: 22143 RVA: 0x002779DF File Offset: 0x00275BDF
		private void OnHabUpdate(EndBombardment e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x06005680 RID: 22144 RVA: 0x002779E8 File Offset: 0x00275BE8
		private void OnHabUpdate(BeginHabAssault e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x06005681 RID: 22145 RVA: 0x002779F1 File Offset: 0x00275BF1
		private void OnHabUpdate(EndHabAssault e)
		{
			this.habDataDirtyMinor = true;
		}

		// Token: 0x06005682 RID: 22146 RVA: 0x002779FC File Offset: 0x00275BFC
		private void AddHabListeners()
		{
			GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<FleetDisbanded>(new EventManager.EventDelegate<FleetDisbanded>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.OnHabStructureUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<HabModuleDestroyed>(new EventManager.EventDelegate<HabModuleDestroyed>(this.OnHabStructureUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<CouncilorDepartsHab>(new EventManager.EventDelegate<CouncilorDepartsHab>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<HabDestroyed>(new EventManager.EventDelegate<HabDestroyed>(this.OnHabStructureUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null, this.selectedSpaceObject, false, true);
			GameControl.eventManager.AddListener<HabDefendInterestsUpdated>(new EventManager.EventDelegate<HabDefendInterestsUpdated>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<BeginBombardment>(new EventManager.EventDelegate<BeginBombardment>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<EndBombardment>(new EventManager.EventDelegate<EndBombardment>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<BeginHabAssault>(new EventManager.EventDelegate<BeginHabAssault>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<EndHabAssault>(new EventManager.EventDelegate<EndHabAssault>(this.OnHabUpdate), null, this.selectedSpaceObject, true, false);
		}

		// Token: 0x06005683 RID: 22147 RVA: 0x00277BFC File Offset: 0x00275DFC
		private void RemoveHabListeners()
		{
			GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.OnHabUpdate), null);
			GameControl.eventManager.RemoveListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.OnHabUpdate), null);
			GameControl.eventManager.RemoveListener<FleetDisbanded>(new EventManager.EventDelegate<FleetDisbanded>(this.OnHabUpdate), null);
			GameControl.eventManager.RemoveListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.OnHabStructureUpdate), null);
			GameControl.eventManager.RemoveListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.OnHabUpdate), null);
			GameControl.eventManager.RemoveListener<HabModuleDestroyed>(new EventManager.EventDelegate<HabModuleDestroyed>(this.OnHabStructureUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorDepartsHab>(new EventManager.EventDelegate<CouncilorDepartsHab>(this.OnHabUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.OnHabUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.OnHabUpdate), null);
			GameControl.eventManager.RemoveListener<HabDestroyed>(new EventManager.EventDelegate<HabDestroyed>(this.OnHabStructureUpdate), null);
			GameControl.eventManager.RemoveListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null);
			GameControl.eventManager.RemoveListener<HabDefendInterestsUpdated>(new EventManager.EventDelegate<HabDefendInterestsUpdated>(this.OnHabUpdate), null);
			GameControl.eventManager.RemoveListener<BeginBombardment>(new EventManager.EventDelegate<BeginBombardment>(this.OnHabUpdate), null);
			GameControl.eventManager.RemoveListener<EndBombardment>(new EventManager.EventDelegate<EndBombardment>(this.OnHabUpdate), null);
			GameControl.eventManager.RemoveListener<BeginHabAssault>(new EventManager.EventDelegate<BeginHabAssault>(this.OnHabUpdate), null);
			GameControl.eventManager.RemoveListener<EndHabAssault>(new EventManager.EventDelegate<EndHabAssault>(this.OnHabUpdate), null);
		}

		// Token: 0x06005684 RID: 22148 RVA: 0x00277D79 File Offset: 0x00275F79
		private void OnLagrangePointUpdate(HabCreated e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x06005685 RID: 22149 RVA: 0x00277D82 File Offset: 0x00275F82
		private void OnLagrangePointUpdate(HabDestroyed e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x06005686 RID: 22150 RVA: 0x00277D8B File Offset: 0x00275F8B
		private void OnLagrangePointUpdate(HabModuleConstructionStatusChange e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x06005687 RID: 22151 RVA: 0x00277D94 File Offset: 0x00275F94
		private void OnLagrangePointUpdate(SectorAssignedToFaction e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x06005688 RID: 22152 RVA: 0x00277D9D File Offset: 0x00275F9D
		private void OnLagrangePointUpdate(HabModuleDestroyed e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x06005689 RID: 22153 RVA: 0x00277DA6 File Offset: 0x00275FA6
		private void OnLagrangePointUpdate(CouncilorVisibilityChanged e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x0600568A RID: 22154 RVA: 0x00277DAF File Offset: 0x00275FAF
		private void OnLagrangePointUpdate(CouncilorPositionUpdated e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x0600568B RID: 22155 RVA: 0x00277DB8 File Offset: 0x00275FB8
		private void OnLagrangePointUpdate(FleetArrivesAtDestination e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x0600568C RID: 22156 RVA: 0x00277DC1 File Offset: 0x00275FC1
		private void OnLagrangePointUpdate(ShipsAddedToFleet e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x0600568D RID: 22157 RVA: 0x00277DCA File Offset: 0x00275FCA
		private void OnLagrangePointUpdate(ShipsRemovedFromFleet e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x0600568E RID: 22158 RVA: 0x00277DD3 File Offset: 0x00275FD3
		private void OnLagrangePointUpdate(FleetUndocks e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x0600568F RID: 22159 RVA: 0x00277DDC File Offset: 0x00275FDC
		private void OnLagrangePointUpdate(BeginHabAssault e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x06005690 RID: 22160 RVA: 0x00277DE5 File Offset: 0x00275FE5
		private void OnLagrangePointUpdate(EndHabAssault e)
		{
			this.lagrangeDataDirtyMinor = true;
		}

		// Token: 0x06005691 RID: 22161 RVA: 0x00277DF0 File Offset: 0x00275FF0
		private void AddLagrangePointListeners()
		{
			GameControl.eventManager.AddListener<HabCreated>(new EventManager.EventDelegate<HabCreated>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<HabDestroyed>(new EventManager.EventDelegate<HabDestroyed>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<HabModuleDestroyed>(new EventManager.EventDelegate<HabModuleDestroyed>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<ShipsAddedToFleet>(new EventManager.EventDelegate<ShipsAddedToFleet>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<ShipsRemovedFromFleet>(new EventManager.EventDelegate<ShipsRemovedFromFleet>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<BeginHabAssault>(new EventManager.EventDelegate<BeginHabAssault>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
			GameControl.eventManager.AddListener<EndHabAssault>(new EventManager.EventDelegate<EndHabAssault>(this.OnLagrangePointUpdate), null, this.selectedSpaceObject, true, false);
		}

		// Token: 0x06005692 RID: 22162 RVA: 0x00277F90 File Offset: 0x00276190
		private void RemoveLagrangePointListeners()
		{
			GameControl.eventManager.RemoveListener<HabCreated>(new EventManager.EventDelegate<HabCreated>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<HabDestroyed>(new EventManager.EventDelegate<HabDestroyed>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<HabModuleDestroyed>(new EventManager.EventDelegate<HabModuleDestroyed>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<ShipsAddedToFleet>(new EventManager.EventDelegate<ShipsAddedToFleet>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<ShipsRemovedFromFleet>(new EventManager.EventDelegate<ShipsRemovedFromFleet>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<BeginHabAssault>(new EventManager.EventDelegate<BeginHabAssault>(this.OnLagrangePointUpdate), null);
			GameControl.eventManager.RemoveListener<EndHabAssault>(new EventManager.EventDelegate<EndHabAssault>(this.OnLagrangePointUpdate), null);
		}

		// Token: 0x06005693 RID: 22163 RVA: 0x002780C8 File Offset: 0x002762C8
		public void NaturalBodyExitButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
		}

		// Token: 0x06005694 RID: 22164 RVA: 0x002780E7 File Offset: 0x002762E7
		public void EnemyFleetExitButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
		}

		// Token: 0x06005695 RID: 22165 RVA: 0x00278106 File Offset: 0x00276306
		public void HabExitButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
		}

		// Token: 0x06005696 RID: 22166 RVA: 0x00278125 File Offset: 0x00276325
		public void LagrangePointExitButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
		}

		// Token: 0x06005697 RID: 22167 RVA: 0x00278144 File Offset: 0x00276344
		public void MyFleetExitButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
		}

		// Token: 0x06005698 RID: 22168 RVA: 0x00278163 File Offset: 0x00276363
		public void GotoOtherButtonClicked()
		{
			SoundEffectController.PlaySelectSound(this.UIOtherSelectedState);
			TIUtilities.GotoGameState(this.UIOtherSelectedState, true, true, true, true, false, -1f);
		}

		// Token: 0x06005699 RID: 22169 RVA: 0x00278185 File Offset: 0x00276385
		public void GotoMyButtonClicked()
		{
			SoundEffectController.PlaySelectSound(this.UISelectedAssetState);
			TIUtilities.GotoGameState(this.UISelectedAssetState, true, true, true, true, false, -1f);
		}

		// Token: 0x0600569A RID: 22170 RVA: 0x002781A8 File Offset: 0x002763A8
		public void GotoParentButtonClicked()
		{
			if (this.habPanel.enabled && this.selectedSpaceObject.ref_hab.IsBase)
			{
				SoundEffectController.PlaySelectSound(this.UIOtherSelectedState.ref_spaceBody);
				TIUtilities.GotoGameState(this.UIOtherSelectedState.ref_spaceBody, true, true, true, true, false, -1f);
				return;
			}
			SoundEffectController.PlaySelectSound(this.UIOtherSelectedState.ref_spaceObject.barycenter);
			TIUtilities.GotoGameState(this.UIOtherSelectedState.ref_spaceObject.barycenter, true, true, true, true, false, -1f);
		}

		// Token: 0x0600569B RID: 22171 RVA: 0x00278233 File Offset: 0x00276433
		public void GotoSecondaryButtonClicked()
		{
			SoundEffectController.PlaySelectSound(this.UIOtherSelectedState.ref_lagrangePoint.secondaryObject);
			TIUtilities.GotoGameState(this.UIOtherSelectedState.ref_lagrangePoint.secondaryObject, true, true, true, true, false, -1f);
		}

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x0600569C RID: 22172 RVA: 0x00278269 File Offset: 0x00276469
		private TIGameState UIOtherSelectedState
		{
			get
			{
				return GeneralControlsController.UIOtherSelectedState;
			}
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x0600569D RID: 22173 RVA: 0x00278270 File Offset: 0x00276470
		private TIGameState UISelectedAssetState
		{
			get
			{
				return GeneralControlsController.UISelectedAssetState;
			}
		}

		// Token: 0x0600569E RID: 22174 RVA: 0x00278278 File Offset: 0x00276478
		private void CheckForCloseCanvas()
		{
			if (this.mySpaceFleetPanel != null && this.enemySpaceFleetPanel != null && this.naturalBodyPanel != null && this.habPanel != null && this.lagrangePointPanel != null && !this.mySpaceFleetPanel.enabled && !this.enemySpaceFleetPanel.enabled && !this.naturalBodyPanel.enabled && !this.habPanel.enabled && !this.lagrangePointPanel.enabled)
			{
				this.Hide();
			}
		}

		// Token: 0x0600569F RID: 22175 RVA: 0x00278314 File Offset: 0x00276514
		public void ViewSpaceObject(TISpaceObjectState spaceObject, bool updatePrevious = true)
		{
			if (!spaceObject.isSun)
			{
				if (!this.Visible())
				{
					this.Show();
				}
				GeneralControlsController.SetSelectedState(spaceObject, true);
				if (updatePrevious)
				{
					this.AddClickedPreviousSpacebody(spaceObject);
				}
				switch (spaceObject.objectType)
				{
				case SpaceObjectType.Planet:
				case SpaceObjectType.DwarfPlanet:
				case SpaceObjectType.Asteroid:
				case SpaceObjectType.Comet:
				case SpaceObjectType.PlanetaryMoon:
				case SpaceObjectType.AsteroidalMoon:
					this.LaunchNaturalSpaceBodyDetail(spaceObject.ref_spaceBody);
					return;
				case SpaceObjectType.Fleet:
				{
					TISpaceFleetState tispaceFleetState = spaceObject as TISpaceFleetState;
					if (!(tispaceFleetState.faction == base.activePlayer))
					{
						this.LaunchDetailEnemyFleet(tispaceFleetState);
						return;
					}
					bool flag;
					if (GeneralControlsController.UIPlayerInTargetingMode)
					{
						if (!GeneralControlsController.CurrentValidTarget(tispaceFleetState))
						{
							flag = tispaceFleetState.ships.Any<TISpaceShipState>((TISpaceShipState x) => GeneralControlsController.CurrentValidTarget(x));
						}
						else
						{
							flag = true;
						}
					}
					else
					{
						flag = false;
					}
					if (!flag)
					{
						this.LaunchDetailPlayerFleet(tispaceFleetState);
						return;
					}
					break;
				}
				case SpaceObjectType.Hab:
					this.LaunchDetailHab(spaceObject.ref_hab);
					return;
				case SpaceObjectType.LagrangePoint:
					this.LaunchDetailLagrangePoint(spaceObject.ref_lagrangePoint);
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060056A0 RID: 22176 RVA: 0x00278410 File Offset: 0x00276610
		public void ViewSpaceObject(GameObject selectedObject)
		{
			if (selectedObject != null)
			{
				SpaceObjectController component = selectedObject.GetComponent<SpaceObjectController>();
				if (component != null && component.spaceObjectState != null && component.spaceObjectState.objectType != SpaceObjectType.Star)
				{
					this.ViewSpaceObject(component.spaceObjectState, true);
				}
			}
		}

		// Token: 0x060056A1 RID: 22177 RVA: 0x00278460 File Offset: 0x00276660
		private void LaunchDetailPlayerFleet(TISpaceFleetState fleet)
		{
			if (this.mySpaceFleetPanel != null && !this.mySpaceFleetPanel.enabled)
			{
				this.mySpaceFleetPanel.enabled = true;
				base.canvasManager.SetActiveAssetPanel(AssetPanel.MyFleet, this.upperPanelTransform.sizeDelta.y + (this.playerFleetShipListOpen ? this.shipListTransform.sizeDelta.y : 0f));
			}
			else
			{
				this.RemoveMyFleetListeners();
			}
			this.selectedAsset = fleet;
			this.RevertRename();
			this.AddMyFleetListeners();
			this.UpdatePlayerFleetObjectCanvas(fleet);
			this.UpdateAssetPanelImage(fleet, false);
		}

		// Token: 0x060056A2 RID: 22178 RVA: 0x002784FC File Offset: 0x002766FC
		private void DisablePlayerFleetPanel()
		{
			if (this.mySpaceFleetPanel != null)
			{
				this.mySpaceFleetPanel.enabled = false;
				this.HideTutorials();
			}
			GeneralControlsController.ConditionalCancelSelectedOtherState(this.selectedAsset);
			this.selectedAsset = null;
			this.assetPanelImageState = null;
			this.RevertRename();
			this.RemoveMyFleetListeners();
			this.CheckForCloseCanvas();
		}

		// Token: 0x060056A3 RID: 22179 RVA: 0x00278554 File Offset: 0x00276754
		private void LaunchDetailEnemyFleet(TISpaceFleetState fleet)
		{
			if (this.enemySpaceFleetPanel != null && !this.enemySpaceFleetPanel.enabled)
			{
				this.enemySpaceFleetPanel.enabled = true;
				this.enemyFleetUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_SpaceObjectDetailCanvas_EnemyFleet, false, true);
				base.canvasManager.SetActiveInfoPanel(InfoPanel.FleetDetail, 0f);
			}
			else
			{
				this.RemoveEnemyFleetListeners();
			}
			this.selectedSpaceObject = fleet;
			this.AddEnemyFleetListeners();
			this.UpdateEnemyFleetObjectCanvas(fleet);
			this.UpdateInfoPanelImage(fleet, false);
		}

		// Token: 0x060056A4 RID: 22180 RVA: 0x002785D0 File Offset: 0x002767D0
		private void DisableEnemyFleetPanel()
		{
			this.enemySpaceFleetPanel.enabled = false;
			this.HideTutorials();
			GeneralControlsController.ConditionalCancelSelectedOtherState(this.selectedSpaceObject);
			TISpaceFleetState ref_fleet = this.selectedSpaceObject.ref_fleet;
			TISpaceGameState tispaceGameState;
			if (ref_fleet != null && ref_fleet.dockedAtStation)
			{
				TISpaceFleetState ref_fleet2 = this.selectedSpaceObject.ref_fleet;
				tispaceGameState = ((ref_fleet2 != null) ? ref_fleet2.dockedLocation : null);
			}
			else
			{
				TISpaceObjectState ref_spaceObject = this.selectedSpaceObject.ref_spaceObject;
				tispaceGameState = ((ref_spaceObject != null) ? ref_spaceObject.barycenter : null);
			}
			bool inTransfer = this.selectedSpaceObject.ref_fleet.inTransfer;
			this.selectedSpaceObject = null;
			this.infoPanelImageState = null;
			this.RemoveEnemyFleetListeners();
			this.CheckForCloseCanvas();
			if (!inTransfer && GeneralControlsController.UIOtherSelectedState == null && tispaceGameState != null)
			{
				TIUtilities.GotoGameState(tispaceGameState, false, false, false, false, true, -1f);
			}
			this.DebugPanel.gameObject.SetActive(false);
		}

		// Token: 0x060056A5 RID: 22181 RVA: 0x002786A8 File Offset: 0x002768A8
		private void LaunchNaturalSpaceBodyDetail(TISpaceBodyState spaceBody)
		{
			if (this.naturalBodyPanel != null && !this.naturalBodyPanel.enabled)
			{
				this.naturalBodyPanel.enabled = true;
				if (!spaceBody.isEarth)
				{
					this.spacebodyUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_SpaceObjectDetailCanvas_Spacebody, false, true);
				}
				base.canvasManager.SetActiveInfoPanel(InfoPanel.SpaceBodyDetail, 0f);
			}
			else
			{
				this.RemoveNaturalSpaceBodyListeners();
			}
			this.selectedSpaceObject = spaceBody;
			this.AddNaturalSpaceBodyListeners();
			this.UpdateNaturalSpaceBodyCanvas(spaceBody);
			this.UpdateInfoPanelImage(spaceBody, false);
		}

		// Token: 0x060056A6 RID: 22182 RVA: 0x0027872C File Offset: 0x0027692C
		private void DisableNaturalSpaceBodyPanel()
		{
			if (this.naturalBodyPanel != null)
			{
				this.naturalBodyPanel.enabled = false;
			}
			this.HideTutorials();
			GeneralControlsController.ConditionalCancelSelectedOtherState(this.selectedSpaceObject);
			this.selectedSpaceObject = null;
			this.infoPanelImageState = null;
			this.RemoveNaturalSpaceBodyListeners();
			this.CheckForCloseCanvas();
		}

		// Token: 0x060056A7 RID: 22183 RVA: 0x00278780 File Offset: 0x00276980
		private void LaunchDetailLagrangePoint(TILagrangePointState lagrangePoint)
		{
			if (this.lagrangePointPanel != null && !this.lagrangePointPanel.enabled)
			{
				this.lagrangePointPanel.enabled = true;
				this.lagrangeUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_SpaceObjectDetailCanvas_Lagrange, false, true);
				base.canvasManager.SetActiveInfoPanel(InfoPanel.LagrangeDetail, 0f);
			}
			else
			{
				this.RemoveLagrangePointListeners();
			}
			this.selectedSpaceObject = lagrangePoint;
			this.AddLagrangePointListeners();
			this.UpdateLagrangePointCanvas(lagrangePoint);
		}

		// Token: 0x060056A8 RID: 22184 RVA: 0x002787F3 File Offset: 0x002769F3
		private void DisableLagrangePointPanel()
		{
			if (this.lagrangePointPanel != null)
			{
				this.lagrangePointPanel.enabled = false;
			}
			this.HideTutorials();
			GeneralControlsController.ConditionalCancelSelectedOtherState(this.selectedSpaceObject);
			this.selectedSpaceObject = null;
			this.RemoveLagrangePointListeners();
			this.CheckForCloseCanvas();
		}

		// Token: 0x060056A9 RID: 22185 RVA: 0x00278834 File Offset: 0x00276A34
		private void LaunchDetailHab(TIHabState hab)
		{
			if (this.habPanel != null && !this.habPanel.enabled)
			{
				this.habPanel.enabled = true;
				this.habUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_SpaceObjectDetailCanvas_Hab, false, true);
				base.canvasManager.SetActiveInfoPanel(InfoPanel.HabDetail, 0f);
			}
			else
			{
				this.RemoveHabListeners();
			}
			this.selectedSpaceObject = hab;
			this.RevertHabRename();
			this.AddHabListeners();
			this.UpdateHabCanvas(hab);
			this.UpdateInfoPanelImage(hab, false);
		}

		// Token: 0x060056AA RID: 22186 RVA: 0x002788B8 File Offset: 0x00276AB8
		private void DisableHabPanel()
		{
			if (this.habPanel != null)
			{
				this.habPanel.enabled = false;
			}
			this.HideTutorials();
			GeneralControlsController.ConditionalCancelSelectedOtherState(this.selectedSpaceObject);
			this.selectedSpaceObject = null;
			this.RevertHabRename();
			this.RemoveHabListeners();
			this.infoPanelImageState = null;
			this.CheckForCloseCanvas();
		}

		// Token: 0x060056AB RID: 22187 RVA: 0x00278910 File Offset: 0x00276B10
		public void HideTutorials()
		{
			this.enemyFleetUITutorialController.HideTutorial();
			this.habUITutorialController.HideTutorial();
			this.lagrangeUITutorialController.HideTutorial();
			this.spacebodyUITutorialController.HideTutorial();
		}

		// Token: 0x060056AC RID: 22188 RVA: 0x00278940 File Offset: 0x00276B40
		private void SetRotationRate()
		{
			TIGameState uiotherSelectedState = this.UIOtherSelectedState;
			SpaceObjectType? spaceObjectType;
			if (uiotherSelectedState == null)
			{
				spaceObjectType = null;
			}
			else
			{
				TISpaceObjectState ref_spaceObject = uiotherSelectedState.ref_spaceObject;
				spaceObjectType = ((ref_spaceObject != null) ? new SpaceObjectType?(ref_spaceObject.objectType) : null);
			}
			SpaceObjectType? spaceObjectType2 = spaceObjectType;
			if (spaceObjectType2 != null)
			{
				switch (spaceObjectType2.GetValueOrDefault())
				{
				case SpaceObjectType.Star:
				case SpaceObjectType.Planet:
				case SpaceObjectType.DwarfPlanet:
				case SpaceObjectType.Asteroid:
				case SpaceObjectType.Comet:
				case SpaceObjectType.PlanetaryMoon:
				case SpaceObjectType.AsteroidalMoon:
					this.modelRotationRate = 1.5f / (float)this.UIOtherSelectedState.ref_spaceBody.rotationPeriod_Hours;
					this.modelRotationAxis = -this.UIOtherSelectedState.ref_spaceBody.tilt_Deg * Vector3.down;
					this.modelRotationAxis = Quaternion.AngleAxis(this.UIOtherSelectedState.ref_spaceBody.tilt_Deg, Vector3.forward) * Vector3.down;
					return;
				case SpaceObjectType.Hab:
					this.modelRotationRate = 0.02f;
					this.modelRotationAxis = Vector3.up;
					return;
				}
			}
			this.modelRotationRate = 0f;
			this.modelRotationAxis = Vector3.down;
		}

		// Token: 0x060056AD RID: 22189 RVA: 0x00278A5C File Offset: 0x00276C5C
		private Image BaseModuleIcon(int sector, int moduleNum)
		{
			switch (sector)
			{
			case 0:
				switch (moduleNum)
				{
				case 0:
					return this.S0M0;
				case 1:
					return this.S0M1;
				case 2:
					return this.S0M2;
				case 3:
					return this.S0M3;
				case 4:
					return this.S0M4;
				}
				break;
			case 1:
				switch (moduleNum)
				{
				case 0:
					return this.S1M0;
				case 1:
					return this.S1M1;
				case 2:
					return this.S1M2;
				case 3:
					return this.S1M3;
				}
				break;
			case 2:
				switch (moduleNum)
				{
				case 0:
					return this.S2M0;
				case 1:
					return this.S2M1;
				case 2:
					return this.S2M2;
				case 3:
					return this.S2M3;
				}
				break;
			case 3:
				switch (moduleNum)
				{
				case 0:
					return this.S3M0;
				case 1:
					return this.S3M1;
				case 2:
					return this.S3M2;
				case 3:
					return this.S3M3;
				}
				break;
			case 4:
				switch (moduleNum)
				{
				case 0:
					return this.S4M0;
				case 1:
					return this.S4M1;
				case 2:
					return this.S4M2;
				case 3:
					return this.S4M3;
				}
				break;
			}
			Log.Error("Bad sector/module passed", Array.Empty<object>());
			return null;
		}

		// Token: 0x060056AE RID: 22190 RVA: 0x00278BB0 File Offset: 0x00276DB0
		public static void TurnOffNaughtyShaderForUI(GameObject gameObject)
		{
			foreach (MeshRenderer meshRenderer in gameObject.GetComponentsInChildren<MeshRenderer>().ToList<MeshRenderer>())
			{
				int[] badIndices = (from i in meshRenderer.sharedMaterials.Select<Material, int>(delegate(Material x, int i)
					{
						if (!(x.shader.name == "FORGE3D/Planets HD/Atmosphere"))
						{
							return -1;
						}
						return i;
					})
					where i != -1
					select i).ToArray<int>();
				meshRenderer.sharedMaterials = meshRenderer.sharedMaterials.Where<Material>((Material x, int i) => !badIndices.Contains(i)).ToArray<Material>();
			}
		}

		// Token: 0x060056AF RID: 22191 RVA: 0x00278C88 File Offset: 0x00276E88
		private void UpdateInfoPanelImage(TISpaceObjectState spaceObjectState, bool forceUpdate = false)
		{
			if (this.infoPanelImageState == spaceObjectState && !forceUpdate)
			{
				return;
			}
			if (spaceObjectState.isSpaceBodyState || spaceObjectState.isSpaceFleetState || (spaceObjectState.isHabState && spaceObjectState.ref_hab.IsStation))
			{
				if (this.selectionCameraInstance == null)
				{
					this.selectionCameraInstance = global::UnityEngine.Object.Instantiate<GameObject>(this.selectionCamera);
					this.previewPosition = this.selectionCameraInstance.transform.Find("InfoPanelPreviewPosition").gameObject;
					this.originalPreviewPosition = this.previewPosition.transform.localPosition;
					this.originalPreviewRotation = this.previewPosition.transform.localRotation.eulerAngles;
				}
				this.previewPosition.transform.localPosition = this.originalPreviewPosition;
				this.previewPosition.transform.localRotation = Quaternion.Euler(this.originalPreviewRotation);
				foreach (object obj in this.previewPosition.transform)
				{
					Transform transform = (Transform)obj;
					transform.parent = null;
					global::UnityEngine.Object.Destroy(transform.gameObject);
				}
				float num = 0.25f;
				GameObject gameObject;
				if (spaceObjectState.isSpaceBodyState)
				{
					gameObject = GameControl.assetLoader.LoadAsset<GameObject>(spaceObjectState.modelResource);
				}
				else
				{
					GameObject gameObject2 = spaceObjectState.gameObjectLink;
					if (gameObject2 == null)
					{
						Transform transform2 = GameControl.solarSystem.FindObject(spaceObjectState.ID.ToString());
						if (!(transform2 != null))
						{
							return;
						}
						gameObject2 = transform2.gameObject;
					}
					if (spaceObjectState.isSpaceFleetState)
					{
						Transform transform3 = gameObject2.transform.Find(string.Format("{0} Container", spaceObjectState.ID));
						if (!(transform3 != null))
						{
							return;
						}
						gameObject = transform3.gameObject;
					}
					else
					{
						if (!spaceObjectState.isHabState)
						{
							return;
						}
						Transform transform4 = gameObject2.transform.Find("Model");
						if (!(transform4 != null))
						{
							return;
						}
						gameObject = transform4.gameObject;
					}
				}
				if (!spaceObjectState.isSpaceFleetState)
				{
					this.modelInstance = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, this.previewPosition.transform);
					if (spaceObjectState.isEarth)
					{
						EarthNightLightShaderDriver componentInChildren = this.modelInstance.GetComponentInChildren<EarthNightLightShaderDriver>(true);
						componentInChildren.enabled = true;
						componentInChildren.Initialize();
						componentInChildren.enabled = false;
					}
					if (spaceObjectState.objectType == SpaceObjectType.Comet)
					{
						CometController cometController = global::UnityEngine.Object.Instantiate<CometController>(spaceObjectState.controller.GetComponentInChildren<CometController>(true));
						cometController.transform.SetParent(this.modelInstance.transform, false);
						cometController.transform.localPosition = Vector3.zero;
						cometController.InitiateOverrideRenderMode(spaceObjectState.ref_spaceBody, this.selectionCamera.GetComponent<Camera>(), true);
					}
				}
				else
				{
					this.modelInstance = new GameObject();
					this.modelInstance.transform.SetParent(this.previewPosition.transform);
					this.modelInstance.name = gameObject.name;
					this.modelInstance.transform.localPosition = gameObject.transform.localPosition;
					this.modelInstance.transform.localScale = gameObject.transform.localScale;
					for (int i = 0; i < gameObject.transform.childCount; i++)
					{
						if (i < 20)
						{
							global::UnityEngine.Object.Instantiate<Transform>(gameObject.transform.GetChild(i), this.modelInstance.transform).localRotation = Quaternion.identity;
						}
					}
				}
				this.modelInstance.SetActive(true);
				this.habRawImageObject.SetActive(true);
				if (spaceObjectState.isSpaceBodyState)
				{
					num = (float)(20.0 / (double)spaceObjectState.modelScale);
					this.modelInstance.transform.Rotate(spaceObjectState.ref_spaceBody.tilt_Deg, spaceObjectState.ref_spaceBody.rotationOffset_Deg, 0f);
					this.modelInstance.transform.localPosition = Vector3.zero;
					this.naturalSpaceBodyBackgroundImage.sprite = World.Active.GetExistingManager<CameraManager>().skyboxBackdrop;
					this.naturalSpaceBodyBackgroundImage.rectTransform.localPosition = new Vector3((float)global::UnityEngine.Random.Range(-208, 208), (float)global::UnityEngine.Random.Range(-185, 0), 0f);
					this.naturalSpaceBodyBackgroundImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, (float)global::UnityEngine.Random.Range(0, 359));
					SpaceObjectDetailController.TurnOffNaughtyShaderForUI(this.modelInstance);
					this.previewPosition.transform.localPosition = new Vector3(0f, 0f, 55f);
				}
				else if (spaceObjectState.isHabState)
				{
					this.baseIllustrationObject.SetActive(false);
					TIHabState ref_hab = spaceObjectState.ref_hab;
					num = ((ref_hab != null && ref_hab.activeSectors.Count == 1) ? 0.25f : 0.075f);
					this.modelInstance.transform.Rotate(Vector3.right, 155f);
					this.modelInstance.transform.Rotate(Vector3.forward, 180f);
					this.modelInstance.transform.localPosition = Vector3.zero;
					this.habBackgroundImage.sprite = World.Active.GetExistingManager<CameraManager>().skyboxBackdrop;
					this.habBackgroundImage.rectTransform.localPosition = new Vector3((float)global::UnityEngine.Random.Range(-208, 208), (float)global::UnityEngine.Random.Range(-185, 0), 0f);
					this.habBackgroundImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, (float)global::UnityEngine.Random.Range(0, 359));
					this.modelInstance.name = "Hab Model Duplicate";
					HabModelController component = this.modelInstance.GetComponent<HabModelController>();
					component.Initialize(spaceObjectState.ref_hab, false, null);
					component.GetModuleControllers().ForEach(delegate(HabModuleController x)
					{
						x.DuplicateMaterialsForUIDisplay();
					});
				}
				else if (spaceObjectState.isSpaceFleetState)
				{
					TISpaceFleetState ref_fleet = spaceObjectState.ref_fleet;
					for (int j = 0; j < this.modelInstance.transform.childCount; j++)
					{
						Transform transform5 = this.modelInstance.transform.GetChild(j).transform;
						if (transform5.childCount > 0)
						{
							ShipVisController visController = transform5.GetChild(0).GetComponent<ShipVisController>();
							if (visController != null)
							{
								visController.SetAsUIVisualization(ref_fleet.ships.SingleOrDefault<TISpaceShipState>((TISpaceShipState x) => x.ID.ToString() == visController.name), true);
							}
						}
					}
					if (ref_fleet.landed)
					{
						num = 0.15f;
						this.modelInstance.transform.Rotate(Vector3.right, 270f);
						GameControl.assetLoader.LoadAssetForImageAssignment(ref_fleet.ref_habSite.template.backgroundPath, this.enemyFleetBackgroundImage);
						this.enemyFleetBackgroundImage.rectTransform.localPosition = new Vector3(0f, 0f, 0f);
						this.enemyFleetBackgroundImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 0f);
					}
					else
					{
						num = 0.3f;
						this.modelInstance.transform.Rotate(Vector3.right, 170f);
						this.modelInstance.transform.Rotate(Vector3.forward, 180f);
						this.enemyFleetBackgroundImage.sprite = World.Active.GetExistingManager<CameraManager>().skyboxBackdrop;
						this.enemyFleetBackgroundImage.rectTransform.localPosition = new Vector3((float)global::UnityEngine.Random.Range(-208, 208), (float)global::UnityEngine.Random.Range(-185, 0), 0f);
						this.enemyFleetBackgroundImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, (float)global::UnityEngine.Random.Range(0, 359));
						this.previewPosition.transform.localPosition = new Vector3(5f, 0f, 40f);
						this.previewPosition.transform.localRotation = Quaternion.Euler(-10f, 0f, 0f);
						float num2 = 150f;
						int num3 = 0;
						int num4 = 1;
						Vector3[] pipPosition = ref_fleet.pipPosition;
						for (int k = 0; k < this.modelInstance.transform.childCount; k++)
						{
							if (k > 20)
							{
								this.modelInstance.transform.GetChild(k).gameObject.SetActive(false);
							}
							else
							{
								if (this.modelInstance.transform.GetChild(k).ActiveChildCount() > 0)
								{
									this.modelInstance.transform.GetChild(k).localPosition = new Vector3(num2 * pipPosition[num3].x * (float)num4, num2 * pipPosition[num3].y * (float)num4, num2 * pipPosition[num3].z * (float)num4);
									this.modelInstance.transform.GetChild(k).GetChild(0).transform.localPosition = Vector3.zero;
									this.modelInstance.transform.GetChild(k).GetChild(0).transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
									num3++;
								}
								if (num3 == 5)
								{
									num3 = 1;
									num4++;
								}
							}
						}
					}
				}
				this.modelInstance.transform.SetLayer(10, true);
				this.modelInstance.transform.localScale = Vector3.one * num;
				Collider[] componentsInChildren = this.modelInstance.transform.GetComponentsInChildren<Collider>();
				for (int l = 0; l < componentsInChildren.Length; l++)
				{
					componentsInChildren[l].enabled = false;
				}
				ShipUIController[] componentsInChildren2 = this.modelInstance.transform.GetComponentsInChildren<ShipUIController>();
				for (int l = 0; l < componentsInChildren2.Length; l++)
				{
					componentsInChildren2[l].gameObject.SetActive(false);
				}
				SpaceCouncilorController[] componentsInChildren3 = this.modelInstance.transform.GetComponentsInChildren<SpaceCouncilorController>();
				for (int l = 0; l < componentsInChildren3.Length; l++)
				{
					componentsInChildren3[l].gameObject.SetActive(false);
				}
				this.SetRotationRate();
				this.selectionCameraInstance.SetActive(true);
			}
			else
			{
				TIHabState ref_hab2 = spaceObjectState.ref_hab;
				this.habRawImageObject.SetActive(false);
				GameControl.assetLoader.LoadAssetForImageAssignment(ref_hab2.habSite.template.backgroundPath, this.habBackgroundImage);
				this.habBackgroundImage.rectTransform.localPosition = new Vector3(0f, 0f, 0f);
				this.habBackgroundImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 0f);
				for (int m = 0; m <= 4; m++)
				{
					TISectorState tisectorState = ref_hab2.sectors[m];
					for (int n = 0; n < tisectorState.habModules.Count; n++)
					{
						TIHabModuleState tihabModuleState = tisectorState.habModules[n];
						Image image = this.BaseModuleIcon(m, n);
						if (tihabModuleState.empty)
						{
							image.enabled = false;
						}
						else
						{
							GameControl.assetLoader.LoadAssetForImageAssignment(tihabModuleState.underConstruction ? tihabModuleState.moduleTemplate.constructionIconResource(HabType.Base) : tihabModuleState.moduleTemplate.baseIconResource, image);
							switch (tihabModuleState.moduleTemplate.tier)
							{
							case 1:
								image.rectTransform.sizeDelta = (tihabModuleState.moduleTemplate.mine ? new Vector2(40f, 10f) : new Vector2(10f, 10f));
								break;
							case 2:
								image.rectTransform.sizeDelta = (tihabModuleState.moduleTemplate.mine ? new Vector2(48f, 12f) : new Vector2(12f, 12f));
								break;
							case 3:
								image.rectTransform.sizeDelta = (tihabModuleState.moduleTemplate.mine ? new Vector2(64f, 16f) : new Vector2(16f, 16f));
								break;
							}
							image.enabled = true;
						}
					}
				}
				this.C034T.enabled = false;
				this.C04T.enabled = false;
				this.C03T.enabled = false;
				this.C24C.enabled = false;
				this.C13C.enabled = false;
				this.baseIllustrationObject.SetActive(true);
			}
			this.infoPanelImageState = spaceObjectState;
		}

		// Token: 0x060056B0 RID: 22192 RVA: 0x00279958 File Offset: 0x00277B58
		public void UpdateAssetPanelImage(TISpaceFleetState fleet, bool forceUpdate = false)
		{
			if ((this.assetPanelImageState == fleet && !forceUpdate) || fleet.ships.Count < 1 || fleet.archived)
			{
				return;
			}
			if (this.assetCameraInstance == null)
			{
				this.assetCameraInstance = global::UnityEngine.Object.Instantiate<GameObject>(this.mySelectedObjectCamera);
				this.assetPosition = this.assetCameraInstance.transform.Find("AssetPanelPreviewPosition").gameObject;
				this.originalAssetPreviewPosition = this.assetPosition.transform.localPosition;
				this.originalAssetPreviewRotation = this.assetPosition.transform.localRotation.eulerAngles;
			}
			this.assetPosition.transform.localPosition = this.originalAssetPreviewPosition;
			this.assetPosition.transform.localRotation = Quaternion.Euler(this.originalAssetPreviewRotation);
			foreach (object obj in this.assetPosition.transform)
			{
				Transform transform = (Transform)obj;
				transform.parent = null;
				global::UnityEngine.Object.Destroy(transform.gameObject);
			}
			GameObject gameObject = fleet.gameObjectLink;
			if (base.gameObject == null)
			{
				gameObject = GameObject.Find(fleet.ID.ToString());
			}
			if (gameObject != null)
			{
				GameObject gameObject2 = gameObject.transform.Find(string.Format("{0} Container", fleet.ID)).gameObject;
				this.assetModelInstance = new GameObject();
				this.assetModelInstance.transform.SetParent(this.assetPosition.transform);
				this.assetModelInstance.name = gameObject2.name;
				this.assetModelInstance.transform.localPosition = gameObject2.transform.localPosition;
				this.assetModelInstance.transform.localScale = gameObject2.transform.localScale;
				for (int i = 0; i < gameObject2.transform.childCount; i++)
				{
					if (i < 20)
					{
						global::UnityEngine.Object.Instantiate<Transform>(gameObject2.transform.GetChild(i), this.assetModelInstance.transform).localRotation = Quaternion.identity;
					}
				}
				this.assetModelInstance.SetActive(false);
				float num = (fleet.landed ? 0.15f : (0.6f / ((float)fleet.ships.Count / 2f)));
				this.assetModelInstance.transform.localPosition = Vector3.zero;
				this.assetModelInstance.transform.SetLayer(10, true);
				this.assetModelInstance.transform.localScale = Vector3.one * num;
				for (int j = 0; j < this.assetModelInstance.transform.childCount; j++)
				{
					if (this.assetModelInstance.transform.GetChild(j).transform.childCount > 0)
					{
						ShipVisController visController = this.assetModelInstance.transform.GetChild(j).transform.GetChild(0).GetComponent<ShipVisController>();
						if (visController != null)
						{
							visController.SetAsUIVisualization(fleet.ships.SingleOrDefault<TISpaceShipState>((TISpaceShipState x) => x.ID.ToString() == visController.name), true);
						}
					}
				}
				if (fleet.landed)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(fleet.ref_habSite.template.backgroundPath, this.myFleetBackgroundImage);
					this.assetModelInstance.transform.Rotate(Vector3.right, 270f);
					this.myFleetBackgroundImage.rectTransform.localPosition = new Vector3(0f, 0f, 0f);
					this.myFleetBackgroundImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 0f);
				}
				else
				{
					this.myFleetBackgroundImage.sprite = World.Active.GetExistingManager<CameraManager>().skyboxBackdrop;
					this.assetModelInstance.transform.Rotate(Vector3.right, 170f);
					this.assetModelInstance.transform.Rotate(Vector3.forward, 180f);
					this.myFleetBackgroundImage.rectTransform.localPosition = new Vector3((float)global::UnityEngine.Random.Range(-180, 180), (float)global::UnityEngine.Random.Range(-90, 90), 0f);
					this.myFleetBackgroundImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, (float)global::UnityEngine.Random.Range(0, 359));
					this.assetPosition.transform.localPosition = new Vector3(5f, 0f, 40f);
					this.assetPosition.transform.localRotation = Quaternion.Euler(-10f, 0f, 0f);
					float num2 = 150f;
					int num3 = 0;
					int num4 = 1;
					Vector3[] pipPosition = fleet.pipPosition;
					for (int k = 0; k < this.assetModelInstance.transform.childCount; k++)
					{
						if (k > 20)
						{
							this.assetModelInstance.transform.GetChild(k).gameObject.SetActive(false);
						}
						else
						{
							if (this.assetModelInstance.transform.GetChild(k).ActiveChildCount() > 0)
							{
								this.assetModelInstance.transform.GetChild(k).localPosition = new Vector3(num2 * pipPosition[num3].x * (float)num4, num2 * pipPosition[num3].y * (float)num4, num2 * pipPosition[num3].z * (float)num4);
								this.assetModelInstance.transform.GetChild(k).GetChild(0).transform.localPosition = Vector3.zero;
								this.assetModelInstance.transform.GetChild(k).GetChild(0).transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
								num3++;
							}
							if (num3 == 5)
							{
								num3 = 1;
								num4++;
							}
						}
					}
				}
				Collider[] componentsInChildren = this.assetModelInstance.transform.GetComponentsInChildren<Collider>();
				for (int l = 0; l < componentsInChildren.Length; l++)
				{
					componentsInChildren[l].enabled = false;
				}
				ShipUIController[] componentsInChildren2 = this.assetModelInstance.transform.GetComponentsInChildren<ShipUIController>();
				for (int l = 0; l < componentsInChildren2.Length; l++)
				{
					componentsInChildren2[l].gameObject.SetActive(false);
				}
				SpaceCouncilorController[] componentsInChildren3 = this.assetModelInstance.transform.GetComponentsInChildren<SpaceCouncilorController>();
				for (int l = 0; l < componentsInChildren3.Length; l++)
				{
					componentsInChildren3[l].gameObject.SetActive(false);
				}
				this.assetModelInstance.SetActive(true);
				this.assetCameraInstance.SetActive(true);
				this.assetPanelImageState = fleet;
				return;
			}
		}

		// Token: 0x060056B1 RID: 22193 RVA: 0x0027A054 File Offset: 0x00278254
		public static Sprite GetParentBodyIconResource(TISpaceFleetState fleet, out TIGameState parentState)
		{
			if (fleet.inTransfer)
			{
				parentState = null;
				return null;
			}
			if (!fleet.dockedOrLanded)
			{
				parentState = fleet.orbitState.barycenter;
				return fleet.orbitState.barycenter.icon;
			}
			if (fleet.dockedLocation.isHabState)
			{
				TIHabState ref_hab = fleet.dockedLocation.ref_hab;
				if (ref_hab.IsBase)
				{
					parentState = ref_hab.habSite.parentBody;
					return ref_hab.habSite.parentBody.icon;
				}
				parentState = ref_hab.orbitState.barycenter;
				return ref_hab.orbitState.barycenter.icon;
			}
			else
			{
				if (fleet.dockedLocation.isHabSiteState)
				{
					TIHabSiteState ref_habSite = fleet.dockedLocation.ref_habSite;
					parentState = ref_habSite.parentBody;
					return ref_habSite.parentBody.icon;
				}
				parentState = null;
				return null;
			}
		}

		// Token: 0x060056B2 RID: 22194 RVA: 0x0027A128 File Offset: 0x00278328
		public void OnClickRename(int which)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			if (this.selectedAsset != null)
			{
				this.nameInputField.text = this.selectedAsset.GetDisplayName(this.selectedAsset.faction);
			}
			this.ShowRenameMyFleetPanel();
		}

		// Token: 0x060056B3 RID: 22195 RVA: 0x0027A176 File Offset: 0x00278376
		public void OnClickRevertRename()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.RevertRename();
		}

		// Token: 0x060056B4 RID: 22196 RVA: 0x0027A18A File Offset: 0x0027838A
		public void RevertRename()
		{
			this.renameMyFleetPanel.SetActive(false);
			this.nameInputField.text = "";
		}

		// Token: 0x060056B5 RID: 22197 RVA: 0x0027A1A8 File Offset: 0x002783A8
		public void OnClickSaveName()
		{
			if (this.selectedAsset == null)
			{
				this.RevertRename();
				return;
			}
			this.renameMyFleetPanel.SetActive(false);
			this.selectedAsset.faction.playerControl.StartAction(new ChangeFleetBio(this.selectedAsset, this.selectedAsset.faction, this.nameInputField.text));
			base.canvasManager.SpaceObjectDetail.Refresh();
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.UpdatePlayerFleetObjectCanvas(this.selectedAsset);
		}

		// Token: 0x060056B6 RID: 22198 RVA: 0x0027A234 File Offset: 0x00278434
		public void ShowRenameMyFleetPanel()
		{
			this.renameMyFleetPanel.SetActive(true);
			this.nameInputField.Select();
		}

		// Token: 0x060056B7 RID: 22199 RVA: 0x0027A250 File Offset: 0x00278450
		public void OnClickHabRename()
		{
			TIGameState tigameState = this.selectedSpaceObject;
			if (((tigameState != null) ? tigameState.ref_hab : null) != null)
			{
				if (this.selectedSpaceObject.ref_hab.faction != base.activePlayer)
				{
					return;
				}
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
				this.habNameInputField.text = this.selectedSpaceObject.ref_hab.displayName;
				this.ShowRenameMyHabPanel();
			}
		}

		// Token: 0x060056B8 RID: 22200 RVA: 0x0027A2C2 File Offset: 0x002784C2
		public void OnClickRevertHabRename()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.RevertHabRename();
		}

		// Token: 0x060056B9 RID: 22201 RVA: 0x0027A2D6 File Offset: 0x002784D6
		public void RevertHabRename()
		{
			this.renameHabPanel.SetActive(false);
			this.habNameInputField.text = "";
		}

		// Token: 0x060056BA RID: 22202 RVA: 0x0027A2F4 File Offset: 0x002784F4
		public void OnClickSaveHabName()
		{
			TIGameState tigameState = this.selectedSpaceObject;
			if (((tigameState != null) ? tigameState.ref_hab : null) == null)
			{
				this.RevertHabRename();
				return;
			}
			this.renameHabPanel.SetActive(false);
			this.selectedSpaceObject.ref_hab.faction.playerControl.StartAction(new ChangeHabBio(this.selectedSpaceObject.ref_hab, this.habNameInputField.text, this.selectedSpaceObject.ref_hab.customHabIconResource));
			base.canvasManager.SpaceObjectDetail.Refresh();
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.UpdateHabCanvas(this.selectedSpaceObject.ref_hab);
			GameControl.eventManager.TriggerEvent(new GameStateNameChanged(this.selectedSpaceObject.ref_hab), null, Array.Empty<object>());
		}

		// Token: 0x060056BB RID: 22203 RVA: 0x0027A3C0 File Offset: 0x002785C0
		public void ShowRenameMyHabPanel()
		{
			this.renameHabPanel.SetActive(true);
			this.habNameInputField.Select();
		}

		// Token: 0x060056BC RID: 22204 RVA: 0x0027A3D9 File Offset: 0x002785D9
		public void OnSelectInputBox()
		{
			TIInputManager.BlockKeybindings();
		}

		// Token: 0x060056BD RID: 22205 RVA: 0x0027A3E0 File Offset: 0x002785E0
		public void OnDeSelectInputBox()
		{
			TIInputManager.RestoreKeybindings();
		}

		// Token: 0x060056BE RID: 22206 RVA: 0x0027A3E8 File Offset: 0x002785E8
		public void CleanupTextures()
		{
			this.HabExitButtonClicked();
			this.EnemyFleetExitButtonClicked();
			this.MyFleetExitButtonClicked();
			this.LagrangePointExitButtonClicked();
			this.NaturalBodyExitButtonClicked();
			this.mySelectedObjectCamera = null;
			this.selectionCamera = null;
			if (this.assetCameraInstance != null)
			{
				Camera component = this.assetCameraInstance.GetComponent<Camera>();
				if (component.targetTexture != null)
				{
					RenderTexture targetTexture = component.targetTexture;
					component.targetTexture = null;
					targetTexture.Release();
				}
			}
			if (this.selectionCameraInstance != null)
			{
				Camera component2 = this.selectionCameraInstance.GetComponent<Camera>();
				if (component2.targetTexture != null)
				{
					RenderTexture targetTexture2 = component2.targetTexture;
					component2.targetTexture = null;
					targetTexture2.Release();
				}
			}
		}

		// Token: 0x060056BF RID: 22207 RVA: 0x0027A49C File Offset: 0x0027869C
		public static void UpdatePendingCombatIcon(Image icon, TISpaceFleetState fleet)
		{
			TIFactionState tifactionState = null;
			Trajectory trajectory = fleet.trajectory;
			if (((trajectory != null) ? trajectory.destinationFleet : null) != null)
			{
				Trajectory trajectory2 = fleet.trajectory;
				tifactionState = ((trajectory2 != null) ? trajectory2.destinationFleet.ref_faction : null);
			}
			else
			{
				Trajectory trajectory3 = fleet.trajectory;
				if (((trajectory3 != null) ? trajectory3.destinationStation : null) != null)
				{
					Trajectory trajectory4 = fleet.trajectory;
					tifactionState = ((trajectory4 != null) ? trajectory4.destinationStation.ref_faction : null);
				}
			}
			if (tifactionState != null)
			{
				icon.enabled = tifactionState != fleet.ref_faction && !fleet.ref_faction.permanentAlly(tifactionState);
				return;
			}
			icon.enabled = false;
		}

		// Token: 0x060056C0 RID: 22208 RVA: 0x0027A548 File Offset: 0x00278748
		private void UpdateEnemyFleetTransferData(TISpaceFleetState fleet)
		{
			this.enemyFleetDeltaV.SetText(Loc.T("UI.Fleets.DVValue", new object[]
			{
				TIUtilities.FormatBigOrSmallNumber(fleet.currentDeltaV_kps, 1, 7, 0, false, false),
				TIUtilities.FormatBigOrSmallNumber(fleet.maxDeltaV_kps, 1, 7, 0, false, false)
			}));
			if (FleetsSceenFleetListItemController.ShouldShowTransitData(fleet))
			{
				this.enemyTransferProgressIcon.rectTransform.localPosition = new Vector2(this.enemyFleetTransferSliderZeroPoint + (float)(fleet.TrajectoryFractionCompleted() * (double)this.enemyFleetTransferSliderRange), this.enemyTransferProgressIcon.rectTransform.localPosition.y);
				SpaceObjectDetailController.UpdatePendingCombatIcon(this.enemyTransferPendingCombatIcon, fleet);
				int num = 0;
				using (IEnumerator<object> enumerator = this.enemyFleetDetailList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (SpaceObjectDetailController.<>o__489.<>p__0 == null)
						{
							SpaceObjectDetailController.<>o__489.<>p__0 = CallSite<Func<CallSite, object, ShipsInFleetListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ShipsInFleetListItemController), typeof(SpaceObjectDetailController)));
						}
						SpaceObjectDetailController.<>o__489.<>p__0.Target(SpaceObjectDetailController.<>o__489.<>p__0, enumerator.Current).SetListItem(fleet.ships[num++]);
					}
				}
			}
		}

		// Token: 0x060056C1 RID: 22209 RVA: 0x0027A684 File Offset: 0x00278884
		private void UpdateEnemyFleetObjectCanvas(TISpaceFleetState fleet)
		{
			if (!TIGameState.Valid(fleet) || fleet.ships.Count == 0)
			{
				base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
				return;
			}
			this.enemyFleetName.SetText(fleet.GetDisplayName(base.activePlayer));
			this.enemyFleetFactionIcon.sprite = fleet.faction.factionIcon64;
			GameControl.assetLoader.LoadAssetForImageAssignment(fleet.faction.template.gradientPath, this.enemyFleetFactionGradient);
			this.enemyFleetDeltaV.SetText(Loc.T("UI.Fleets.DVValue", new object[]
			{
				TIUtilities.FormatBigOrSmallNumber(fleet.currentDeltaV_kps, 1, 7, 0, false, false),
				TIUtilities.FormatBigOrSmallNumber(fleet.maxDeltaV_kps, 1, 7, 0, false, false)
			}));
			this.enemyFleetSize.SetText(fleet.ships.Count.ToString("N0"));
			this.enemyFleetAcceleration.SetText(Loc.T(FleetsScreenController.accelerationStr((double)fleet.cruiseAcceleration_gs, false, false, false)));
			this.enemyFleetCombatScore.SetText(TIUtilities.FormatBigOrSmallNumber(fleet.SpaceCombatValue(), 1, 0, 0, false, false));
			float num = fleet.AssaultCombatValue(false);
			this.enemyFleetAssaultScore.SetText(num.ToString("N0"));
			if (FleetsSceenFleetListItemController.ShouldShowTransitData(fleet))
			{
				this.alertFleetButtonContainerObject.SetActive(true);
				this.alertFleetButtonText.SetText(SpaceObjectDetailController.GetFleetAlarmText(base.activePlayer, fleet));
				this.enemyTransferOriginIcon.sprite = fleet.trajectory.originOrbit.barycenter.icon;
				this.eo1 = fleet.trajectory.originOrbit;
				TISpaceFleetState destinationFleet = fleet.trajectory.destinationFleet;
				if (destinationFleet != null && destinationFleet.inTransfer)
				{
					this.enemyTransferDestinationIcon.sprite = fleet.trajectory.destinationFleet.icon;
					this.ed1 = fleet.trajectory.destinationFleet;
					this.enemyTransferDestinationDetailIcon.enabled = false;
				}
				else
				{
					Trajectory trajectory = fleet.trajectory;
					if (trajectory.nextTrajectory != null)
					{
						trajectory = trajectory.nextTrajectory;
					}
					if (trajectory.endsInCrash)
					{
						this.enemyTransferDestinationIcon.sprite = trajectory.collisionTarget.icon;
						this.d1 = trajectory.collisionTarget;
						this.enemyTransferDestinationIcon.enabled = false;
					}
					else if (trajectory.exitsSolarSystem)
					{
						this.enemyTransferDestinationIcon.sprite = GameControl.assetLoader.LoadAsset<Sprite>("icons_2d/ICO_none");
					}
					else
					{
						if (TIGameState.Valid(trajectory.destinationOrbit))
						{
							this.enemyTransferDestinationIcon.sprite = trajectory.destinationOrbit.barycenter.icon;
							this.ed1 = trajectory.destinationOrbit;
						}
						if (trajectory.destinationFleet != null)
						{
							if (trajectory.destinationFleet.deleted)
							{
								this.enemyTransferDestinationDetailIcon.sprite = trajectory.GetBarycenterAtTime(new TIDateTime(trajectory.arrivalTime, -1.0)).icon;
								this.ed2 = trajectory.destinationFleet;
								this.enemyTransferDestinationDetailIcon.enabled = true;
							}
							else
							{
								this.enemyTransferDestinationDetailIcon.sprite = trajectory.destinationFleet.icon;
								this.ed2 = trajectory.destinationFleet;
								this.enemyTransferDestinationDetailIcon.enabled = true;
							}
						}
						else if (TIGameState.Valid(fleet.trajectory.destinationStation))
						{
							this.enemyTransferDestinationDetailIcon.sprite = trajectory.destinationStation.icon;
							this.ed2 = trajectory.destinationStation;
							this.enemyTransferDestinationDetailIcon.enabled = true;
						}
						else
						{
							this.enemyTransferDestinationDetailIcon.enabled = false;
						}
					}
				}
				this.enemyTransferTextDetail.SetText(SpaceObjectDetailController.FleetTransferTwoLiner(fleet, true));
				this.enemyTransferProgressIcon.rectTransform.localPosition = new Vector2(this.enemyFleetTransferSliderZeroPoint + (float)(fleet.TrajectoryFractionCompleted() * (double)this.enemyFleetTransferSliderRange), this.enemyTransferProgressIcon.rectTransform.localPosition.y);
				SpaceObjectDetailController.UpdatePendingCombatIcon(this.enemyTransferPendingCombatIcon, fleet);
				this.enemyTransferObject.SetActive(true);
				this.enemyGenericOpDetailObject.SetActive(false);
			}
			else
			{
				this.alertFleetButtonContainerObject.SetActive(false);
				this.enemyGenericOpLine1.SetText(fleet.GetLocationDescription(base.activePlayer, true, true));
				if (fleet.CurrentOperations().Count > 0 && !(fleet.CurrentOperations()[0].operation is TransferOperation))
				{
					TIOrbitState ref_orbit = fleet.ref_orbit;
					this.eo1 = ((ref_orbit != null) ? ref_orbit.barycenter : null) ?? fleet;
					OperationData operationData = fleet.CurrentOperations()[0];
					GameControl.assetLoader.LoadAssetForImageAssignment(operationData.operation.GetOperationIconImagePath_Off(), this.enemyGenericOpImage);
					StringBuilder stringBuilder = new StringBuilder(operationData.operation.GetDisplayName());
					if (fleet.bombarding)
					{
						this.eo2 = fleet.bombardmentTarget;
						if (this.eo2 != null)
						{
							this.enemyGenericOpSmallImage.sprite = this.eo2.ref_spaceBody.icon;
							this.enemyGenericOpSmallImage.enabled = true;
							stringBuilder.Append(" / ").Append(operationData.target.GetDisplayName(base.activePlayer));
						}
						else
						{
							this.enemyGenericOpSmallImage.enabled = false;
						}
					}
					else if (operationData.target != null && operationData.target != fleet)
					{
						stringBuilder.Append(" / ").Append(operationData.target.GetDisplayName(base.activePlayer));
						this.eo2 = operationData.target.ref_naturalSpaceObject;
						this.enemyGenericOpSmallImage.sprite = operationData.target.ref_naturalSpaceObject.icon;
						this.enemyGenericOpSmallImage.enabled = true;
					}
					else if (this.eo1 != null)
					{
						this.eo2 = this.eo1.ref_naturalSpaceObject;
						if (this.eo2 != null)
						{
							this.enemyGenericOpSmallImage.sprite = this.eo2.ref_naturalSpaceObject.icon;
							this.enemyGenericOpSmallImage.enabled = true;
						}
						else
						{
							this.enemyGenericOpSmallImage.enabled = false;
						}
					}
					else
					{
						this.enemyGenericOpImage.enabled = false;
					}
					if (operationData.completionDate != null)
					{
						stringBuilder.Append(" / ").Append(operationData.completionDate.ToCustomDateString());
					}
					this.enemyGenericOpLine2.SetText(stringBuilder.ToString());
				}
				else
				{
					this.eo1 = fleet.ref_naturalSpaceObject;
					this.enemyGenericOpImage.sprite = fleet.ref_naturalSpaceObject.icon;
					if (fleet.dockedAtHab)
					{
						this.eo2 = fleet.ref_hab;
						this.enemyGenericOpSmallImage.sprite = fleet.ref_hab.icon;
						this.enemyGenericOpSmallImage.enabled = true;
					}
					else
					{
						this.enemyGenericOpSmallImage.enabled = false;
					}
					if (fleet.unavailableForOperations)
					{
						if (Mathd.Abs(fleet.returnToOperationsTime.DifferenceInDays(TITimeState.Now())) >= 1.0)
						{
							this.enemyGenericOpLine2.SetText(Loc.T("UI.Space.Fleet.Unavailable", new object[] { fleet.returnToOperationsTime.ToCustomDateString() }));
						}
						else
						{
							this.enemyGenericOpLine2.SetText(Loc.T("UI.Space.Fleet.Unavailable", new object[] { fleet.returnToOperationsTime.ToShortTimeString() }));
						}
					}
					else
					{
						this.enemyGenericOpLine2.SetText(Loc.T("UI.Space.NoOp"));
					}
				}
				this.enemyTransferObject.SetActive(false);
				this.enemyGenericOpDetailObject.SetActive(true);
			}
			this.enemyFleetShipsGridList.SetListSize<FleetShipGridItemController>(Mathf.Min(fleet.ships.Count, 20), false, false);
			int num2 = 0;
			using (IEnumerator<object> enumerator = this.enemyFleetShipsGridList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceObjectDetailController.<>o__490.<>p__0 == null)
					{
						SpaceObjectDetailController.<>o__490.<>p__0 = CallSite<Func<CallSite, object, FleetShipGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FleetShipGridItemController), typeof(SpaceObjectDetailController)));
					}
					SpaceObjectDetailController.<>o__490.<>p__0.Target(SpaceObjectDetailController.<>o__490.<>p__0, enumerator.Current).SetGridItem((num2 >= 20 && fleet.ships.Count > 20) ? null : fleet.ships[num2++], fleet, true);
				}
			}
			List<TISpaceShipState> ships = fleet.ships;
			this.enemyFleetDetailList.SetListSize<ShipsInFleetListItemController>(ships.Count, false, false);
			num2 = 0;
			using (IEnumerator<object> enumerator = this.enemyFleetDetailList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceObjectDetailController.<>o__490.<>p__1 == null)
					{
						SpaceObjectDetailController.<>o__490.<>p__1 = CallSite<Func<CallSite, object, ShipsInFleetListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ShipsInFleetListItemController), typeof(SpaceObjectDetailController)));
					}
					SpaceObjectDetailController.<>o__490.<>p__1.Target(SpaceObjectDetailController.<>o__490.<>p__1, enumerator.Current).SetListItem(ships[num2++]);
				}
			}
			this.enemyShipListTransform.sizeDelta = new Vector2(this.enemyShipListTransform.sizeDelta.x, (float)Mathf.Min(32 + ships.Count * 47, 435));
			List<CouncilorView> list = fleet.CouncilorViewsPresentAndKnownToFaction(base.activePlayer);
			this.enemyFleetCouncilorsGrid.SetListSize<CombatShipCouncilorGridItemController>(list.Count, false, false);
			num2 = 0;
			using (IEnumerator<object> enumerator = this.enemyFleetCouncilorsGrid.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceObjectDetailController.<>o__490.<>p__2 == null)
					{
						SpaceObjectDetailController.<>o__490.<>p__2 = CallSite<Func<CallSite, object, CombatShipCouncilorGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CombatShipCouncilorGridItemController), typeof(SpaceObjectDetailController)));
					}
					SpaceObjectDetailController.<>o__490.<>p__2.Target(SpaceObjectDetailController.<>o__490.<>p__2, enumerator.Current).SetGridItem(list[num2++]);
				}
			}
		}

		// Token: 0x060056C2 RID: 22210 RVA: 0x0027B060 File Offset: 0x00279260
		public void OnEnemyFleetImagePressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OtherHumanFleetSelect", false, false);
			GameControl.eventManager.TriggerEvent(new FleetDetailRequested(this.UIOtherSelectedState.ref_fleet), null, Array.Empty<object>());
		}

		// Token: 0x060056C3 RID: 22211 RVA: 0x0027B090 File Offset: 0x00279290
		public void OnPressEnemyFleetShipsDetailButton()
		{
			this.enemyFleetShipListOpen = !this.enemyFleetShipListOpen;
			if (this.enemyFleetShipListOpen)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenFinder", false, false);
				this.enemyShipListObject.SetActive(true);
			}
			else
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseFinder", false, false);
				this.enemyShipListObject.SetActive(false);
			}
			base.canvasManager.ActiveInfoPanelResized(this.enemyFleetUpperPanelTransform.sizeDelta.y + (this.enemyFleetShipListOpen ? this.enemyShipListTransform.sizeDelta.y : 0f));
		}

		// Token: 0x060056C4 RID: 22212 RVA: 0x0027B121 File Offset: 0x00279321
		public void OnEnemyFleetTransferOriginClicked()
		{
			if (this.eo1 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
				TIUtilities.GotoGameState(this.eo1, false, true, true, true, false, -1f);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060056C5 RID: 22213 RVA: 0x0027B15F File Offset: 0x0027935F
		public void OnEnemyFleetDestinationClicked()
		{
			if (this.ed1 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
				TIUtilities.GotoGameState(this.ed1, false, true, true, true, false, -1f);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060056C6 RID: 22214 RVA: 0x0027B19D File Offset: 0x0027939D
		public void OnEnemyFleetSpecificDestinationClicked()
		{
			if (this.ed2 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
				TIUtilities.GotoGameState(this.ed2, false, true, true, true, false, -1f);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060056C7 RID: 22215 RVA: 0x0027B1DB File Offset: 0x002793DB
		public void OnEnemyFleetOpLocationClicked()
		{
			if (this.eo1 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
				TIUtilities.GotoGameState(this.eo1, true, true, true, true, false, -1f);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060056C8 RID: 22216 RVA: 0x0027B219 File Offset: 0x00279419
		public void OnEnemyFleetSmallOpLocationClicked()
		{
			if (this.eo2 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
				TIUtilities.GotoGameState(this.eo2, true, true, true, true, false, -1f);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060056C9 RID: 22217 RVA: 0x0027B258 File Offset: 0x00279458
		public void OnAlertFleetClicked()
		{
			if (base.activePlayer.alarms.Any<Alarm>((Alarm x) => x.associatedGameState == this.selectedSpaceObject))
			{
				base.activePlayer.playerControl.StartAction(new DeleteFleetAlarm(base.activePlayer, this.selectedSpaceObject));
			}
			else if (SpaceObjectDetailController.CreateFleetAlarm(base.activePlayer, this.selectedSpaceObject.ref_fleet))
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			}
			else
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
			}
			this.alertFleetButtonText.SetText(SpaceObjectDetailController.GetFleetAlarmText(base.activePlayer, this.selectedSpaceObject.ref_fleet));
		}

		// Token: 0x060056CA RID: 22218 RVA: 0x0027B2FC File Offset: 0x002794FC
		public static bool CreateFleetAlarm(TIFactionState settingPlayer, TISpaceFleetState enemyFleet)
		{
			if (enemyFleet != null && enemyFleet.transferAssigned)
			{
				double num = enemyFleet.trajectory.durationFromLaunchToFinalArrival_s * 0.949999988079071;
				TIDateTime tidateTime = new TIDateTime(enemyFleet.trajectory.launchTime);
				tidateTime.AddSeconds(num);
				if (tidateTime < TITimeState.Now() || tidateTime >= enemyFleet.trajectory.finalArrivalTime)
				{
					num = enemyFleet.trajectory.finalArrivalTime.DifferenceInSeconds(TITimeState.Now()) * 0.5;
					tidateTime = TITimeState.Now();
					tidateTime.AddSeconds(num);
				}
				settingPlayer.playerControl.StartAction(new SetUserAlarmAction(settingPlayer, enemyFleet, AlarmType.FleetApproaching, tidateTime, string.Empty));
				return true;
			}
			return false;
		}

		// Token: 0x060056CB RID: 22219 RVA: 0x0027B3B4 File Offset: 0x002795B4
		public static string GetFleetAlarmText(TIFactionState settingPlayer, TISpaceFleetState enemyFleet)
		{
			if (enemyFleet != null)
			{
				foreach (Alarm alarm in settingPlayer.alarms)
				{
					if (alarm.associatedGameState == enemyFleet && alarm.alarmType == AlarmType.FleetApproaching)
					{
						return Loc.T("UI.Alarm.FleetApproachingSummary", new object[]
						{
							alarm.alarmEvent.time.ToCustomTimeString(),
							alarm.alarmEvent.time.ToCustomDateString()
						});
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x060056CC RID: 22220 RVA: 0x0027B460 File Offset: 0x00279660
		public void OnFleetAlarmTriggered(AlarmTriggered e)
		{
			this.alertFleetButtonText.SetText(SpaceObjectDetailController.GetFleetAlarmText(base.activePlayer, this.selectedSpaceObject.ref_fleet));
		}

		// Token: 0x060056CD RID: 22221 RVA: 0x0027B484 File Offset: 0x00279684
		private void UpdatePlayerFleetTransferData(TISpaceFleetState playerFleet)
		{
			this.myFleetDeltaV.SetText(Loc.T("UI.Fleets.DVValue", new object[]
			{
				TIUtilities.FormatBigOrSmallNumber(playerFleet.currentDeltaV_kps, 1, 7, 0, false, false),
				TIUtilities.FormatBigOrSmallNumber(playerFleet.maxDeltaV_kps, 1, 7, 0, false, false)
			}));
			if (playerFleet.inTransfer)
			{
				this.transferProgressIcon.rectTransform.localPosition = new Vector2(this.myFleetTransferSliderZeroPoint + (float)(playerFleet.TrajectoryFractionCompleted() * (double)this.myFleetTransferSliderRange), this.transferProgressIcon.rectTransform.localPosition.y);
				SpaceObjectDetailController.UpdatePendingCombatIcon(this.transferPendingCombatIcon, playerFleet);
				int num = 0;
				using (IEnumerator<object> enumerator = this.myFleetShipsFullList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (SpaceObjectDetailController.<>o__502.<>p__0 == null)
						{
							SpaceObjectDetailController.<>o__502.<>p__0 = CallSite<Func<CallSite, object, ShipsInFleetListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ShipsInFleetListItemController), typeof(SpaceObjectDetailController)));
						}
						SpaceObjectDetailController.<>o__502.<>p__0.Target(SpaceObjectDetailController.<>o__502.<>p__0, enumerator.Current).SetListItem(playerFleet.ships[num++]);
					}
				}
			}
		}

		// Token: 0x060056CE RID: 22222 RVA: 0x0027B5C0 File Offset: 0x002797C0
		private void UpdatePlayerFleetObjectCanvas(TISpaceFleetState playerFleet)
		{
			if (playerFleet != null && !playerFleet.archived && playerFleet.ships.Count > 0)
			{
				this.selectedAsset = playerFleet;
				this.myFleetName.SetText(playerFleet.GetDisplayName(base.activePlayer));
				this.myFleetDeltaV.SetText(Loc.T("UI.Fleets.DVValue", new object[]
				{
					TIUtilities.FormatBigOrSmallNumber(playerFleet.currentDeltaV_kps, 1, 7, 0, false, false),
					TIUtilities.FormatBigOrSmallNumber(playerFleet.maxDeltaV_kps, 1, 7, 0, false, false)
				}));
				this.myFleetSize.SetText(playerFleet.ships.Count.ToString("N0"));
				this.myFleetAcceleration.SetText(Loc.T(FleetsScreenController.accelerationStr((double)playerFleet.cruiseAcceleration_gs, false, false, false)));
				this.myFleetCombatScore.SetText(TIUtilities.FormatBigOrSmallNumber(playerFleet.SpaceCombatValue(), 1, 0, 0, false, false));
				this.myFleetAssaultScore.SetText(playerFleet.AssaultCombatValue(false).ToString("N0"));
				if (playerFleet.GetFlagship().FleetMissionControlMultiplier() < 1f)
				{
					this.myFleetMissionControlConsumption.SetText(TIUtilities.GreenLine(playerFleet.MissionControlConsumption().ToString("N0")));
				}
				else
				{
					this.myFleetMissionControlConsumption.SetText(playerFleet.MissionControlConsumption().ToString("N0"));
				}
				this.myFleetCouncilIcon.sprite = playerFleet.faction.factionIcon64;
				GameControl.assetLoader.LoadAssetForImageAssignment(playerFleet.faction.template.gradientPath, this.myFleetCouncilGradient);
				if (playerFleet.homeport != null)
				{
					this.myFleetHomeport.SetText(playerFleet.homeport.displayName);
					this.myFleetHomeportObject.SetActive(true);
				}
				else
				{
					this.myFleetHomeportObject.SetActive(false);
				}
				if (playerFleet.inTransfer)
				{
					this.transferOriginIcon.sprite = playerFleet.trajectory.originOrbit.barycenter.icon;
					this.o1 = playerFleet.trajectory.originOrbit;
					TISpaceFleetState destinationFleet = playerFleet.trajectory.destinationFleet;
					if (destinationFleet != null && destinationFleet.inTransfer)
					{
						this.transferDestinationIcon.sprite = playerFleet.trajectory.destinationFleet.icon;
						this.d1 = playerFleet.trajectory.destinationFleet;
						this.transferDestinationDetailIcon.enabled = false;
					}
					else
					{
						Trajectory trajectory = playerFleet.trajectory;
						if (trajectory.nextTrajectory != null)
						{
							trajectory = trajectory.nextTrajectory;
						}
						if (trajectory.endsInCrash)
						{
							this.transferDestinationIcon.sprite = trajectory.collisionTarget.icon;
							this.d1 = trajectory.collisionTarget;
							this.transferDestinationIcon.enabled = false;
						}
						else if (trajectory.exitsSolarSystem)
						{
							this.transferDestinationIcon.sprite = GameControl.assetLoader.LoadAsset<Sprite>("icons_2d/ICO_none");
						}
						else
						{
							if (TIGameState.Valid(trajectory.destinationOrbit))
							{
								this.transferDestinationIcon.sprite = trajectory.destinationOrbit.barycenter.icon;
								this.d1 = trajectory.destinationOrbit;
							}
							if (TIGameState.Valid(trajectory.destinationFleet))
							{
								this.transferDestinationDetailIcon.sprite = trajectory.destinationFleet.icon;
								this.d2 = trajectory.destinationFleet;
								this.transferDestinationDetailIcon.enabled = true;
							}
							else if (TIGameState.Valid(trajectory.destinationStation))
							{
								this.transferDestinationDetailIcon.sprite = trajectory.destinationStation.icon;
								this.d2 = trajectory.destinationStation;
								this.transferDestinationDetailIcon.enabled = true;
							}
							else
							{
								this.transferDestinationDetailIcon.enabled = false;
							}
						}
					}
					this.transferTextDetail.SetText(SpaceObjectDetailController.FleetTransferTwoLiner(playerFleet, false));
					this.transferProgressIcon.rectTransform.localPosition = new Vector2(this.myFleetTransferSliderZeroPoint + (float)(playerFleet.TrajectoryFractionCompleted() * (double)this.myFleetTransferSliderRange), this.transferProgressIcon.rectTransform.localPosition.y);
					SpaceObjectDetailController.UpdatePendingCombatIcon(this.transferPendingCombatIcon, playerFleet);
					this.transferObject.SetActive(true);
					this.genericOpDetailObject.SetActive(false);
				}
				else
				{
					this.genericOpLine1.SetText(playerFleet.GetLocationDescription(base.activePlayer, true, true));
					if (playerFleet.CurrentOperations().Count > 0)
					{
						TIOrbitState ref_orbit = playerFleet.ref_orbit;
						this.o1 = ((ref_orbit != null) ? ref_orbit.barycenter : null) ?? playerFleet;
						OperationData operationData = playerFleet.CurrentOperations()[0];
						GameControl.assetLoader.LoadAssetForImageAssignment(operationData.operation.GetOperationIconImagePath_Off(), this.genericOpImage);
						StringBuilder stringBuilder = new StringBuilder(operationData.operation.GetDisplayName());
						if (operationData.target != null && operationData.target != playerFleet)
						{
							stringBuilder.Append(" / ").Append(operationData.target.GetDisplayName(base.activePlayer));
						}
						if (operationData.completionDate != null)
						{
							stringBuilder.Append(" / ").Append(operationData.completionDate.ToCustomDateString());
						}
						this.genericOpLine2.SetText(stringBuilder.ToString());
						this.genericOpSmallImage.enabled = false;
						if (playerFleet.bombarding)
						{
							this.o2 = playerFleet.bombardmentTarget.ref_spaceBody;
							if (this.o2 != null)
							{
								this.genericOpSmallImage.sprite = playerFleet.bombardmentTarget.ref_spaceBody.icon;
								this.genericOpSmallImage.enabled = true;
							}
							else
							{
								this.genericOpSmallImage.enabled = false;
							}
						}
					}
					else
					{
						this.o1 = playerFleet.ref_naturalSpaceObject;
						this.genericOpImage.sprite = playerFleet.ref_naturalSpaceObject.icon;
						if (playerFleet.dockedOrLanded && !playerFleet.landedInOutback)
						{
							this.o2 = playerFleet.ref_hab;
							this.genericOpSmallImage.sprite = playerFleet.ref_hab.icon;
							this.genericOpSmallImage.enabled = true;
						}
						else
						{
							this.genericOpSmallImage.enabled = false;
						}
						if (playerFleet.unavailableForOperations)
						{
							if (Mathd.Abs(playerFleet.returnToOperationsTime.DifferenceInDays(TITimeState.Now())) >= 1.0)
							{
								this.genericOpLine2.SetText(Loc.T("UI.Space.Fleet.Unavailable", new object[] { playerFleet.returnToOperationsTime.ToCustomDateString() }));
							}
							else
							{
								this.genericOpLine2.SetText(Loc.T("UI.Space.Fleet.Unavailable", new object[] { playerFleet.returnToOperationsTime.ToShortTimeString() }));
							}
						}
						else
						{
							this.genericOpLine2.SetText(Loc.T("UI.Space.NoOp"));
						}
					}
					this.transferObject.SetActive(false);
					this.fleetStandingOrderObject.SetActive(playerFleet.huntingXenofauna);
					this.genericOpDetailObject.SetActive(true);
				}
				if (playerFleet.dockedAtHab && playerFleet.dockedLocation.ref_hab.CompletedShipyards().Count > 0 && playerFleet.dockedLocation.ref_hab.faction == base.activePlayer)
				{
					bool flag = false;
					foreach (TISpaceShipState tispaceShipState in playerFleet.ships)
					{
						flag = (tispaceShipState.CanRefit || tispaceShipState.NeedsRefit) && !base.activePlayer.obsoleteShipDesigns.Contains(tispaceShipState.BestExistingRefit.dataName);
						if (flag)
						{
							break;
						}
					}
					this.myFleetRefitButton.gameObject.SetActive(flag);
					this.validRefitFleet = (flag ? playerFleet : null);
				}
				else
				{
					this.myFleetRefitButton.gameObject.SetActive(false);
					this.validRefitFleet = null;
				}
				this.myFleetShipsGridList.SetListSize<FleetShipGridItemController>(Mathf.Min(playerFleet.ships.Count, 20), false, false);
				int num = 0;
				using (IEnumerator<object> enumerator2 = this.myFleetShipsGridList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (SpaceObjectDetailController.<>o__503.<>p__0 == null)
						{
							SpaceObjectDetailController.<>o__503.<>p__0 = CallSite<Func<CallSite, object, FleetShipGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FleetShipGridItemController), typeof(SpaceObjectDetailController)));
						}
						SpaceObjectDetailController.<>o__503.<>p__0.Target(SpaceObjectDetailController.<>o__503.<>p__0, enumerator2.Current).SetGridItem((num >= 20 && playerFleet.ships.Count > 20) ? null : playerFleet.ships[num++], playerFleet, true);
					}
				}
				this.myFleetShipsFullList.SetListSize<ShipsInFleetListItemController>(playerFleet.ships.Count, false, false);
				this.shipListTransform.sizeDelta = new Vector2(this.shipListTransform.sizeDelta.x, Mathf.Min(382f * ((TIPlayerProfileManager.uiScaleSetting > 0) ? 0.86f : 1f), (float)(32 + playerFleet.ships.Count * 47)));
				num = 0;
				using (IEnumerator<object> enumerator2 = this.myFleetShipsFullList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (SpaceObjectDetailController.<>o__503.<>p__1 == null)
						{
							SpaceObjectDetailController.<>o__503.<>p__1 = CallSite<Func<CallSite, object, ShipsInFleetListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ShipsInFleetListItemController), typeof(SpaceObjectDetailController)));
						}
						SpaceObjectDetailController.<>o__503.<>p__1.Target(SpaceObjectDetailController.<>o__503.<>p__1, enumerator2.Current).SetListItem(playerFleet.ships[num++]);
					}
				}
				List<CouncilorView> list = playerFleet.CouncilorViewsPresentAndKnownToFaction(base.activePlayer);
				this.myFleetCouncilorsGrid.SetListSize<CombatShipCouncilorGridItemController>(list.Count, false, false);
				num = 0;
				using (IEnumerator<object> enumerator2 = this.myFleetCouncilorsGrid.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (SpaceObjectDetailController.<>o__503.<>p__2 == null)
						{
							SpaceObjectDetailController.<>o__503.<>p__2 = CallSite<Func<CallSite, object, CombatShipCouncilorGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CombatShipCouncilorGridItemController), typeof(SpaceObjectDetailController)));
						}
						SpaceObjectDetailController.<>o__503.<>p__2.Target(SpaceObjectDetailController.<>o__503.<>p__2, enumerator2.Current).SetGridItem(list[num++]);
					}
				}
				base.canvasManager.ActiveAssetPanelResized(this.upperPanelTransform.sizeDelta.y + (this.playerFleetShipListOpen ? this.shipListTransform.sizeDelta.y : 0f));
				return;
			}
			base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
		}

		// Token: 0x060056CF RID: 22223 RVA: 0x0027C04C File Offset: 0x0027A24C
		public void RefitMyFleet()
		{
			if (this.validRefitFleet == null)
			{
				this.myFleetRefitButton.gameObject.SetActive(false);
				return;
			}
			FleetsScreenController.gotoConstructionManager = true;
			GeneralControlsController.Singleton.Fleets();
			FleetsScreenController infoScreen = World.Active.GetExistingManager<CanvasManager>().GetInfoScreen<FleetsScreenController>();
			if (infoScreen != null)
			{
				infoScreen.ShowRefitTabWithFleetSelection(this.validRefitFleet);
			}
		}

		// Token: 0x060056D0 RID: 22224 RVA: 0x0027C0B0 File Offset: 0x0027A2B0
		public static string FleetTransferTwoLiner(TISpaceFleetState fleet, bool obfuscate)
		{
			if (fleet.trajectory.exitsSolarSystem)
			{
				return Loc.T("UI.Space.Fleet.LeavingSolarSystemWithDate", new object[] { fleet.trajectory.finalArrivalTime.ToCustomTimeDateString() });
			}
			if (fleet.trajectory.endsInCrash)
			{
				return Loc.T("UI.Space.Fleet.CrashingWithDate", new object[]
				{
					fleet.GetLocationDescription(GameControl.control.activePlayer, true, true),
					fleet.trajectory.finalArrivalTime.ToCustomTimeDateString()
				});
			}
			TimeSpan timeSpan = fleet.trajectory.finalArrivalTime - TITimeState.Now();
			string text;
			if (timeSpan.TotalDays >= 1.0)
			{
				text = Loc.T("UI.Operations.Duration_days", new object[] { timeSpan.TotalDays.ToString("N1") });
			}
			else if (timeSpan.TotalHours >= 1.0)
			{
				text = Loc.T("UI.Operations.Duration_hours", new object[] { timeSpan.TotalHours.ToString("N1") });
			}
			else
			{
				text = Loc.T("UI.Operations.Duration_minutes", new object[] { timeSpan.TotalMinutes.ToString("N2") });
			}
			return Loc.T("UI.Space.Fleet.Arrival", new object[]
			{
				fleet.GetLocationDescription(GameControl.control.activePlayer, true, true),
				fleet.trajectory.finalArrivalTime.ToCustomTimeDateString(),
				text
			});
		}

		// Token: 0x060056D1 RID: 22225 RVA: 0x0027C228 File Offset: 0x0027A428
		public void OnPressPlayerFleetShipsDetailButton()
		{
			this.playerFleetShipListOpen = !this.playerFleetShipListOpen;
			if (this.playerFleetShipListOpen)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenFinder", false, false);
				this.shipListObject.SetActive(true);
				this.pusherTransform.sizeDelta = new Vector2(this.pusherTransform.sizeDelta.x, (float)Mathf.Min(465, this.selectedAsset.ships.Count * 50));
			}
			else
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseFinder", false, false);
				this.shipListObject.SetActive(false);
				this.pusherTransform.sizeDelta = new Vector2(this.pusherTransform.sizeDelta.x, 465f);
			}
			base.canvasManager.ActiveAssetPanelResized(this.upperPanelTransform.sizeDelta.y + (this.playerFleetShipListOpen ? this.shipListTransform.sizeDelta.y : 0f));
		}

		// Token: 0x060056D2 RID: 22226 RVA: 0x0027C31C File Offset: 0x0027A51C
		public void CycleSiteHeader()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.showSiteNames = !this.showSiteNames;
			this.sitesHeaderName.SetText(Loc.T(this.showSiteNames ? "UI.Space.Sites.Header.SiteName" : "UI.Space.Sites.Header.BaseName"));
			using (IEnumerator<object> enumerator = this.siteList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceObjectDetailController.<>o__507.<>p__0 == null)
					{
						SpaceObjectDetailController.<>o__507.<>p__0 = CallSite<Func<CallSite, object, BaseSiteListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(BaseSiteListItemController), typeof(SpaceObjectDetailController)));
					}
					BaseSiteListItemController baseSiteListItemController = SpaceObjectDetailController.<>o__507.<>p__0.Target(SpaceObjectDetailController.<>o__507.<>p__0, enumerator.Current);
					if (baseSiteListItemController.gameObject.activeInHierarchy)
					{
						baseSiteListItemController.SetSiteNameText(this.showSiteNames);
					}
				}
			}
		}

		// Token: 0x060056D3 RID: 22227 RVA: 0x0027C3FC File Offset: 0x0027A5FC
		public void OnMyFleetImageClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_MyFleetSelect", false, false);
			GameControl.eventManager.TriggerEvent(new FleetDetailRequested(this.UISelectedAssetState.ref_fleet), null, Array.Empty<object>());
		}

		// Token: 0x060056D4 RID: 22228 RVA: 0x0027C42A File Offset: 0x0027A62A
		public void OnMyFleetTransferOriginClicked()
		{
			if (this.o1 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
				TIUtilities.GotoGameState(this.o1, false, true, true, true, false, -1f);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060056D5 RID: 22229 RVA: 0x0027C468 File Offset: 0x0027A668
		public void OnMyFleetDestinationClicked()
		{
			if (this.d1 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
				TIUtilities.GotoGameState(this.d1, false, true, true, true, false, -1f);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060056D6 RID: 22230 RVA: 0x0027C4A6 File Offset: 0x0027A6A6
		public void OnMyFleetSpecificDestinationClicked()
		{
			if (this.d2 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
				TIUtilities.GotoGameState(this.d2, false, true, true, true, false, -1f);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060056D7 RID: 22231 RVA: 0x0027C4E4 File Offset: 0x0027A6E4
		public void OnMyFleetOpLocationClicked()
		{
			if (this.o1 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
				TIUtilities.GotoGameState(this.o1, true, true, true, true, false, -1f);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060056D8 RID: 22232 RVA: 0x0027C522 File Offset: 0x0027A722
		public void OnMyFleetSmallOpLocationClicked()
		{
			if (this.o2 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
				TIUtilities.GotoGameState(this.o2, true, true, true, true, false, -1f);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060056D9 RID: 22233 RVA: 0x0027C560 File Offset: 0x0027A760
		public void OnMyHomeportClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
			bool flag = GeneralControlsController.CurrentlyTargetingStateType(typeof(TIHabState));
			TIUtilities.GotoGameState(this.UISelectedAssetState.ref_fleet.homeport, !flag, true, true, !flag, !flag, -1f);
		}

		// Token: 0x060056DA RID: 22234 RVA: 0x0027C5B4 File Offset: 0x0027A7B4
		private void UpdateNaturalSpaceBodyCanvasTransientData(TISpaceBodyState spaceBody)
		{
			this.SetPlanetTag();
			List<TIHabState> list = (from z in spaceBody.stationsInOrbit
				where z.VisibleToFaction(this.activePlayer)
				select z into q
				orderby q.altitude
				select q).ToList<TIHabState>();
			List<TISpaceFleetState> list2 = (from z in spaceBody.fleetsInOrbit
				where z.VisibleToFaction(this.activePlayer)
				select z into q
				orderby q.semiMajorAxis_km
				select q).Union<TISpaceFleetState>(spaceBody.landedFleets.Where<TISpaceFleetState>((TISpaceFleetState z) => z.VisibleToFaction(this.activePlayer))).ToList<TISpaceFleetState>();
			if (spaceBody.naturalSatellites.Count > 0)
			{
				List<TISpaceFleetState> list3 = new List<TISpaceFleetState>();
				list3.AddRange(from z in spaceBody.naturalSatellites.SelectMany<TISpaceBodyState, TISpaceFleetState>((TISpaceBodyState x) => x.fleetsInOrbit.Union<TISpaceFleetState>(x.landedFleets))
					where z.VisibleToFaction(this.activePlayer)
					select z);
				list3.AddRange(from z in spaceBody.lagrangePoints.SelectMany<TILagrangePointState, TISpaceFleetState>((TILagrangePointState x) => x.fleetsInOrbit)
					where z.VisibleToFaction(this.activePlayer)
					select z);
				list3 = (from x in list3
					orderby x.ref_naturalSpaceObject.semiMajorAxis_km, x.semiMajorAxis_km
					select x).ToList<TISpaceFleetState>();
				list2.AddRange(list3);
				List<TIHabState> list4 = new List<TIHabState>();
				list4.AddRange(from z in spaceBody.naturalSatellites.SelectMany<TISpaceBodyState, TIHabState>((TISpaceBodyState x) => x.stationsInOrbit)
					where z.VisibleToFaction(this.activePlayer)
					select z);
				list4.AddRange(from z in spaceBody.lagrangePoints.SelectMany<TILagrangePointState, TIHabState>((TILagrangePointState x) => x.stationsInOrbit)
					where z.VisibleToFaction(this.activePlayer)
					select z);
				list4 = (from x in list4
					orderby x.ref_naturalSpaceObject.semiMajorAxis_km, x.semiMajorAxis_km
					select x).ToList<TIHabState>();
				list.AddRange(list4);
			}
			List<TICouncilorState> list5 = (from x in GameControl.control.activePlayer.CurrentKnownCouncilors(false, null, false, true)
				where x.location.ref_spaceBody == spaceBody
				select x).ToList<TICouncilorState>();
			List<TIOrbitState> list6 = spaceBody.orbits.Where<TIOrbitState>((TIOrbitState x) => !x.isAdHocOrbit).ToList<TIOrbitState>();
			List<TISpaceBodyState> list7 = spaceBody.naturalSatellites.OrderBy<TISpaceBodyState, double>((TISpaceBodyState q) => q.semiMajorAxis_km).ToList<TISpaceBodyState>();
			if (list5.Count == 0)
			{
				this.councilorsButton.gameObject.SetActive(false);
				if (this.naturalBodyTabManager.activeTab == this.councilorsTab)
				{
					this.naturalBodyTabManager.Toggle(this.naturalBodyTabManager.activeTab);
					this.naturalBodyTabManager.ClearActiveTab();
				}
			}
			else
			{
				this.councilorsTabHeader.SetText(Loc.T("UI.Space.CouncilorsTabHeader", new object[] { list5.Count.ToString() }));
				this.councilorsButton.gameObject.SetActive(true);
				this.UpdateCouncilorsList(this.councilorList, list5, null, false);
				this.councilorsTab.SetSize(30f, 27f, 23f, list5.Count);
			}
			if (list2.Count == 0)
			{
				this.fleetsButton.gameObject.SetActive(false);
				if (this.naturalBodyTabManager.activeTab == this.fleetsTab)
				{
					this.naturalBodyTabManager.Toggle(this.naturalBodyTabManager.activeTab);
					this.naturalBodyTabManager.ClearActiveTab();
				}
			}
			else
			{
				if (list2.Count == 1)
				{
					this.fleetsTabHeader.SetText(Loc.T("UI.Space.FleetsTabHeader_One"));
				}
				else
				{
					this.fleetsTabHeader.SetText(Loc.T("UI.Space.FleetsTabHeader", new object[] { list2.Count.ToString() }));
				}
				this.fleetsButton.gameObject.SetActive(true);
				this.UpdateFleetsList(this.fleetList, list2);
				this.fleetsTab.SetSize(30f, 27f, 23f, list2.Count);
			}
			if (list.Count == 0)
			{
				this.stationsButton.gameObject.SetActive(false);
				if (this.naturalBodyTabManager.activeTab == this.stationsTab)
				{
					this.naturalBodyTabManager.Toggle(this.naturalBodyTabManager.activeTab);
					this.naturalBodyTabManager.ClearActiveTab();
				}
			}
			else
			{
				if (list.Count == 1)
				{
					this.stationsTabHeader.SetText(Loc.T("UI.Space.StationsTabHeader_One"));
				}
				else
				{
					this.stationsTabHeader.SetText(Loc.T("UI.Space.StationsTabHeader", new object[] { list.Count.ToString() }));
				}
				this.stationsButton.gameObject.SetActive(true);
				this.UpdateStationsList(this.stationList, list);
				this.stationsTab.SetSize(30f, 27f, 23f, list.Count);
			}
			if (spaceBody.habSites.Length != 0)
			{
				this.UpdateSiteList(spaceBody.habSites.ToList<TIHabSiteState>());
				this.sitesTab.SetSize(30f, 27f, 23f, spaceBody.habSites.Length);
				this.sitesHeaderName.SetText(Loc.T(this.showSiteNames ? "UI.Space.Sites.Header.SiteName" : "UI.Space.Sites.Header.BaseName"));
			}
			if (list6.Count == 0)
			{
				this.orbitsButton.gameObject.SetActive(false);
				if (this.naturalBodyTabManager.activeTab == this.orbitsTab)
				{
					this.naturalBodyTabManager.Toggle(this.naturalBodyTabManager.activeTab);
					this.naturalBodyTabManager.ClearActiveTab();
				}
			}
			else
			{
				if (list6.Count == 1)
				{
					this.orbitsTabHeader.SetText(Loc.T("UI.Space.OrbitsTabHeader_One"));
				}
				else
				{
					this.orbitsTabHeader.SetText(Loc.T("UI.Space.OrbitsTabHeader", new object[] { list6.Count.ToString() }));
				}
				this.orbitsButton.gameObject.SetActive(true);
				this.UpdateOrbitsList(this.orbitsList, list6);
				this.orbitsTab.SetSize(30f, 27f, 23f, list6.Count);
			}
			if (list7.Count > 0)
			{
				this.UpdateMoonList(spaceBody, list7);
				this.moonsTab.SetSize(30f, 27f, 23f, list7.Count);
			}
			if (this.naturalBodyTabManager.activeTab != null)
			{
				this.naturalBodyTabManager.activeTab.UpdateSize();
			}
			this.UpdateNaturalSpaceObjectLaunchWindowData(spaceBody, this.naturalSpaceBodyLaunchWindow);
		}

		// Token: 0x060056DB RID: 22235 RVA: 0x0027CD68 File Offset: 0x0027AF68
		private void UpdateNaturalSpaceObjectLaunchWindowData(TINaturalSpaceObjectState spaceObject, TMP_Text text)
		{
			if (!spaceObject.isEarth && !spaceObject.barycenter.isEarth)
			{
				TILagrangePointState ref_lagrangePoint = spaceObject.ref_lagrangePoint;
				if (ref_lagrangePoint == null || !ref_lagrangePoint.secondaryObject.isEarth)
				{
					double num;
					TIDateTime nextHohmannLaunchWindowDate = TINaturalSpaceObjectState.GetNextHohmannLaunchWindowDate(base.activePlayer, GameStateManager.Earth(), spaceObject, TITimeState.Now(), out num);
					bool flag;
					double hohmannTimePenaltyFraction = TISpaceObjectState.GetHohmannTimePenaltyFraction(base.activePlayer, nextHohmannLaunchWindowDate, num, out flag);
					if (hohmannTimePenaltyFraction < 0.03)
					{
						text.SetText(TIUtilities.GreenLine(Loc.T("UI.Space.EarthLaunchWindowNow")));
						return;
					}
					text.SetText(Loc.T("UI.Space.EarthLaunchWindow", new object[]
					{
						nextHohmannLaunchWindowDate.ToCustomDateString(),
						hohmannTimePenaltyFraction.ToPercent("P0"),
						flag ? TemplateManager.global.upRedArrowInlineSpritePath : TemplateManager.global.downGreenArrowInlineSpritePath
					}));
					return;
				}
			}
			text.SetText(string.Empty);
		}

		// Token: 0x060056DC RID: 22236 RVA: 0x0027CE44 File Offset: 0x0027B044
		public static string SetTimePenaltyTip(TINaturalSpaceObjectState naturalObject)
		{
			double num;
			TIDateTime nextHohmannLaunchWindowDate = TINaturalSpaceObjectState.GetNextHohmannLaunchWindowDate(GameControl.control.activePlayer, GameStateManager.Earth(), naturalObject, TITimeState.Now(), out num);
			bool flag;
			double hohmannTimePenaltyFraction = TISpaceObjectState.GetHohmannTimePenaltyFraction(GameControl.control.activePlayer, nextHohmannLaunchWindowDate, num, out flag);
			return Loc.T("UI.Space.TimePenalty", new object[]
			{
				naturalObject.displayName,
				nextHohmannLaunchWindowDate.ToCustomDateString(),
				hohmannTimePenaltyFraction.ToPercent("P0"),
				TemplateManager.global.downGreenArrowInlineSpritePath,
				TemplateManager.global.upRedArrowInlineSpritePath
			});
		}

		// Token: 0x060056DD RID: 22237 RVA: 0x0027CECC File Offset: 0x0027B0CC
		private void UpdateNaturalSpaceBodyCanvas(TISpaceBodyState spaceBody)
		{
			this.naturalBodyTabContainer.SetActive(true);
			this.spaceBodyName.SetText(spaceBody.displayName);
			TIHabSiteState[] habSites = spaceBody.habSites;
			this.naturalSpaceBodyQuickDescription.SetText(spaceBody.template.descriptor1);
			this.naturalSpaceBodyMiningProfile.SetText(spaceBody.GetMiningPotentialString());
			this.naturalSpaceBodyDiameter.SetText(SpaceObjectDetailController.SpaceBodyDiameterText(spaceBody));
			this.naturalSpaceBodyOrbit.SetText(SpaceObjectDetailController.OrbitAxisText(spaceBody));
			if (spaceBody.isEarth)
			{
				TMP_Text tmp_Text = this.naturalSpaceBodyLaunchWindow;
				string text = "UI.Space.Masskg";
				object[] array = new object[1];
				int num = 0;
				double num2 = spaceBody.mass_kg;
				array[num] = num2.ToString("E2");
				tmp_Text.SetText(Loc.T(text, array));
				this.naturalSpaceBodySurfaceGravity.SetText(new StringBuilder(TIGlobalConfig.globalConfig.gravityInlineSpritePath).Append(" ").Append(Loc.T("UI.Space.gravg", new object[] { "1" })));
			}
			else
			{
				TMP_Text tmp_Text2 = this.naturalSpaceBodySurfaceGravity;
				StringBuilder stringBuilder = new StringBuilder(TIGlobalConfig.globalConfig.gravityInlineSpritePath).Append(" ");
				string text2 = "UI.Space.gravg";
				object[] array2 = new object[1];
				int num3 = 0;
				double num2 = spaceBody.surfaceGravity_g;
				array2[num3] = num2.ToString((spaceBody.surfaceGravity_g > 0.02) ? "N2" : "N4");
				tmp_Text2.SetText(stringBuilder.Append(Loc.T(text2, array2)));
			}
			this.naturalSpaceBodyEscapeVelocity.SetText(Loc.T("UI.Space.kps", new object[] { TIUtilities.FormatSmallNumber(spaceBody.escapeVelocity_kps, 3, 0, true, false) }));
			this.naturalSpaceBodyOrbitPeriod.SetText(SpaceObjectDetailController.OrbitPeriodText(spaceBody));
			if (!base.activePlayer.Prospected(spaceBody))
			{
				if (base.activePlayer.ProspectorEnRoute(spaceBody))
				{
					TMP_Text tmp_Text3 = this.probeArrivalDate;
					string text3 = "UI.Space.ProbeArrival";
					object[] array3 = new object[1];
					int num4 = 0;
					TIDateTime tidateTime = base.activePlayer.ProspectorArrival(spaceBody);
					array3[num4] = ((tidateTime != null) ? tidateTime.ToCustomDateString() : null) ?? "ERROR";
					tmp_Text3.SetText(Loc.T(text3, array3));
					this.probeDataPanel.SetActive(true);
					this.probeIcon.sprite = AssetCacheManager.prospectingUnderway;
				}
				else
				{
					bool flag = false;
					foreach (TISpaceFleetState tispaceFleetState in base.activePlayer.fleets)
					{
						foreach (OperationData operationData in tispaceFleetState.CurrentOperations())
						{
							if (operationData.target == spaceBody && operationData.operationDataName == typeof(SurveyPlanetFromFleetOperation).ToString())
							{
								flag = true;
								this.probeArrivalDate.SetText(Loc.T("UI.Space.ProbeArrival", new object[] { operationData.completionDate.ToCustomDateString() }));
								this.probeIcon.sprite = AssetCacheManager.prospectingUnderway;
								this.probeDataPanel.SetActive(true);
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
					if (!flag)
					{
						if (base.activePlayer.CanExplore(spaceBody) && base.activePlayer.AlienTerritoryToAvoid(spaceBody))
						{
							this.probeIcon.sprite = GameStateManager.AlienFaction().factionIcon64;
							this.probeArrivalDate.SetText(Loc.T("UI.Space.AlienTerritoryShort"));
							this.probeDataPanel.SetActive(true);
						}
						else
						{
							this.probeDataPanel.SetActive(false);
						}
					}
				}
			}
			else
			{
				this.probeIcon.sprite = AssetCacheManager.prospectedIcon;
				this.probeArrivalDate.SetText(string.Empty);
				this.probeDataPanel.SetActive(true);
			}
			ulong population = spaceBody.population;
			if (population > 0UL)
			{
				this.populationValue.SetText(Loc.T("UI.Space.Population", new object[]
				{
					TIGlobalConfig.globalConfig.populationInlineSpritePath,
					population.ToString("N0")
				}));
				this.populationPanel.SetActive(true);
			}
			else
			{
				this.populationPanel.SetActive(false);
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(spaceBody.GetMaxTierIconPath(), this.maxTierIcon);
			this.maxTierIcon.gameObject.SetActive(true);
			if (spaceBody.isaMoon)
			{
				this.gotoParentButton.SetActive(true);
				this.parentIcon.sprite = spaceBody.barycenter.icon;
			}
			else
			{
				this.gotoParentButton.SetActive(false);
			}
			if (spaceBody.naturalSatellites.Count > 0)
			{
				this.satellitesButton.gameObject.SetActive(true);
				if (spaceBody.naturalSatellites.Count == 1)
				{
					this.satellitesTabHeader.SetText(Loc.T("UI.Space.SatellitesTabHeader_One", new object[] { spaceBody.naturalSatellites.Count.ToString() }));
				}
				else
				{
					this.satellitesTabHeader.SetText(Loc.T("UI.Space.SatellitesTabHeader", new object[] { spaceBody.naturalSatellites.Count.ToString() }));
				}
			}
			else
			{
				this.satellitesButton.gameObject.SetActive(false);
				if (this.naturalBodyTabManager.activeTab == this.moonsTab)
				{
					this.naturalBodyTabManager.Toggle(this.naturalBodyTabManager.activeTab);
					this.naturalBodyTabManager.ClearActiveTab();
				}
			}
			if (habSites.Length == 0)
			{
				this.baseSitesButton.gameObject.SetActive(false);
				if (this.naturalBodyTabManager.activeTab == this.sitesTab)
				{
					this.naturalBodyTabManager.Toggle(this.naturalBodyTabManager.activeTab);
					this.naturalBodyTabManager.ClearActiveTab();
				}
				this.waterPotentialObject.SetActive(false);
				this.volatilesPotentialObject.SetActive(false);
				this.metalsPotentialObject.SetActive(false);
				this.noblesPotentialObject.SetActive(false);
				this.fissilesPotentialObject.SetActive(false);
			}
			else
			{
				if (habSites.Length == 1)
				{
					this.baseSitesTabHeader.SetText(Loc.T("UI.Space.BaseSitesTabHeader_One", new object[] { habSites.Length.ToString() }));
				}
				else
				{
					this.baseSitesTabHeader.SetText(Loc.T("UI.Space.BaseSitesTabHeader", new object[] { habSites.Length.ToString() }));
				}
				this.baseSitesButton.gameObject.SetActive(true);
				bool flag2 = base.activePlayer.Prospected(spaceBody);
				GameControl.assetLoader.LoadAssetForImageAssignment(spaceBody.GetProfileRatingIconPath(FactionResource.Water, false, flag2), this.waterPotential);
				GameControl.assetLoader.LoadAssetForImageAssignment(spaceBody.GetProfileRatingIconPath(FactionResource.Volatiles, false, flag2), this.volatilesPotential);
				GameControl.assetLoader.LoadAssetForImageAssignment(spaceBody.GetProfileRatingIconPath(FactionResource.Metals, false, flag2), this.metalsPotential);
				GameControl.assetLoader.LoadAssetForImageAssignment(spaceBody.GetProfileRatingIconPath(FactionResource.NobleMetals, false, flag2), this.noblesPotential);
				GameControl.assetLoader.LoadAssetForImageAssignment(spaceBody.GetProfileRatingIconPath(FactionResource.Fissiles, false, flag2), this.fissilesPotential);
				this.waterPotentialObject.SetActive(true);
				this.volatilesPotentialObject.SetActive(true);
				this.metalsPotentialObject.SetActive(true);
				this.noblesPotentialObject.SetActive(true);
				this.fissilesPotentialObject.SetActive(true);
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(spaceBody.AtmosphereIconPath(), this.atmoIcon);
			this.atmoTip.SetDelegate("BodyText", () => spaceBody.AtmosphereDescription());
			GameControl.assetLoader.LoadAssetForImageAssignment(spaceBody.SolarInsolationIconPath(false), this.solarPotential);
			this.UpdateNaturalSpaceBodyCanvasTransientData(spaceBody);
			this.habSiteHohmannTip.SetDelegate("BodyText", () => SpaceObjectDetailController.SetTimePenaltyTip(spaceBody));
		}

		// Token: 0x060056DE RID: 22238 RVA: 0x0027D720 File Offset: 0x0027B920
		private void AddClickedPreviousSpacebody(TISpaceObjectState spaceObject)
		{
			this.previousSpacebodies.Add(spaceObject);
			if (this.previousSpacebodies.Count > 11)
			{
				this.previousSpacebodies.RemoveAt(0);
			}
		}

		// Token: 0x060056DF RID: 22239 RVA: 0x0027D74C File Offset: 0x0027B94C
		public void OnClickNaturalSpacebodyBack()
		{
			if ((this.previousSpacebodies != null) & (this.previousSpacebodies.Count > 1))
			{
				TISpaceObjectState tispaceObjectState = this.previousSpacebodies[this.previousSpacebodies.Count - 2];
				if (TIGameState.Valid(tispaceObjectState))
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
					this.ViewSpaceObject(tispaceObjectState, false);
				}
				this.previousSpacebodies.Remove(tispaceObjectState);
			}
			this.UpdateSpaceObjectBackButtons();
		}

		// Token: 0x060056E0 RID: 22240 RVA: 0x0027D7BC File Offset: 0x0027B9BC
		private void UpdateSpaceObjectBackButtons()
		{
			if (this.previousSpacebodies == null || this.previousSpacebodies.Count < 2)
			{
				this.backButtonNaturalSpacebodyDetail.SetActive(false);
				this.backButtonEnemyFleetDetail.SetActive(false);
				this.backButtonHabDetail.SetActive(false);
				this.backButtonLagrangeDetail.SetActive(false);
				return;
			}
			this.backButtonNaturalSpacebodyDetail.SetActive(true);
			this.backButtonEnemyFleetDetail.SetActive(true);
			this.backButtonHabDetail.SetActive(true);
			this.backButtonLagrangeDetail.SetActive(true);
		}

		// Token: 0x060056E1 RID: 22241 RVA: 0x0027D840 File Offset: 0x0027BA40
		private void SetPlanetTag()
		{
			switch (this.selectedSpaceObject.ref_spaceBody.playerTag)
			{
			case PlayerTag.Red:
				this.playerTagButtonImage.color = SpaceObjectSymbolController.PlanetTagRed;
				return;
			case PlayerTag.Green:
				this.playerTagButtonImage.color = SpaceObjectSymbolController.PlanetTagGreen;
				return;
			}
			this.playerTagButtonImage.color = Color.white;
		}

		// Token: 0x060056E2 RID: 22242 RVA: 0x0027D8A4 File Offset: 0x0027BAA4
		public void OnClickPlanetTag()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			int num = (int)(this.selectedSpaceObject.ref_spaceBody.playerTag + 1);
			PlayerTag[] array = (PlayerTag[])Enum.GetValues(typeof(PlayerTag));
			if (num >= array.Length)
			{
				num = 0;
			}
			base.activePlayer.playerControl.StartAction(new SetPlanetTagAction(this.selectedSpaceObject.ref_spaceBody, array[num]));
			this.SetPlanetTag();
		}

		// Token: 0x060056E3 RID: 22243 RVA: 0x0027D918 File Offset: 0x0027BB18
		private void UpdateLagrangePointCanvasTransientData(TILagrangePointState lagrangePoint)
		{
			List<TIHabState> list = (from z in lagrangePoint.stationsInOrbit
				where z.VisibleToFaction(this.activePlayer)
				select z into q
				orderby q.altitude
				select q).ToList<TIHabState>();
			List<TISpaceFleetState> list2 = (from z in lagrangePoint.fleetsInOrbit
				where z.VisibleToFaction(this.activePlayer)
				select z into q
				orderby q.semiMajorAxis_km
				select q).ToList<TISpaceFleetState>();
			List<TICouncilorState> list3 = (from x in GameControl.control.activePlayer.CurrentKnownCouncilors(false, null, false, true)
				where x.location.ref_naturalSpaceObject == lagrangePoint
				select x).ToList<TICouncilorState>();
			List<TIOrbitState> list4 = lagrangePoint.orbits.Where<TIOrbitState>((TIOrbitState x) => !x.isAdHocOrbit).ToList<TIOrbitState>();
			if (list.Count == 0)
			{
				this.lagrangeStationsTabButton.gameObject.SetActive(false);
				if (this.lagrangeTabbedPaneManager.activeTab == this.lagrangeStationsTab)
				{
					this.lagrangeTabbedPaneManager.Toggle(this.lagrangeTabbedPaneManager.activeTab);
					this.lagrangeTabbedPaneManager.ClearActiveTab();
				}
			}
			else
			{
				if (list.Count == 1)
				{
					this.lagrangeStationsTabHeader.SetText(Loc.T("UI.Space.StationsTabHeader_One"));
				}
				else
				{
					this.lagrangeStationsTabHeader.SetText(Loc.T("UI.Space.StationsTabHeader", new object[] { list.Count.ToString() }));
				}
				this.lagrangeStationsTabButton.gameObject.SetActive(true);
				this.UpdateStationsList(this.lagrangeStationsList, list);
				this.lagrangeStationsTab.SetSize(30f, 27f, 23f, list.Count);
			}
			if (list2.Count == 0)
			{
				this.lagrangeFleetsTabButton.gameObject.SetActive(false);
				if (this.lagrangeTabbedPaneManager.activeTab == this.lagrangeFleetsTab)
				{
					this.lagrangeTabbedPaneManager.Toggle(this.lagrangeTabbedPaneManager.activeTab);
					this.lagrangeTabbedPaneManager.ClearActiveTab();
				}
			}
			else
			{
				if (list2.Count == 1)
				{
					this.lagrangeFleetsTabHeader.SetText(Loc.T("UI.Space.FleetsTabHeader_One"));
				}
				else
				{
					this.lagrangeFleetsTabHeader.SetText(Loc.T("UI.Space.FleetsTabHeader", new object[] { list2.Count.ToString() }));
				}
				this.lagrangeFleetsTabButton.gameObject.SetActive(true);
				this.UpdateFleetsList(this.lagrangeFleetsList, list2);
				this.lagrangeFleetsTab.SetSize(30f, 27f, 23f, list2.Count);
			}
			if (list3.Count == 0)
			{
				this.lagrangeCouncilorsTabButton.gameObject.SetActive(false);
				if (this.lagrangeTabbedPaneManager.activeTab == this.lagrangeCouncilorsTab)
				{
					this.lagrangeTabbedPaneManager.Toggle(this.lagrangeTabbedPaneManager.activeTab);
					this.lagrangeTabbedPaneManager.ClearActiveTab();
				}
			}
			else
			{
				this.lagrangeCouncilorsTabHeader.SetText(Loc.T("UI.Space.CouncilorsTabHeader", new object[] { list3.Count.ToString() }));
				this.lagrangeCouncilorsTabButton.gameObject.SetActive(true);
				this.UpdateCouncilorsList(this.lagrangeCouncilorsList, list3, null, false);
				this.lagrangeCouncilorsTab.SetSize(30f, 27f, 23f, list3.Count);
			}
			this.UpdateOrbitsList(this.lagrangeOrbitsList, list4);
			this.lagrangeOrbitsTab.SetSize(30f, 27f, 23f, list4.Count);
			if (this.lagrangeTabbedPaneManager.activeTab != null)
			{
				this.lagrangeTabbedPaneManager.activeTab.UpdateSize();
			}
			this.UpdateNaturalSpaceObjectLaunchWindowData(lagrangePoint, this.lagrangePointNextLaunchWindow);
		}

		// Token: 0x060056E4 RID: 22244 RVA: 0x0027DD18 File Offset: 0x0027BF18
		private void UpdateLagrangePointCanvas(TILagrangePointState lagrangePoint)
		{
			this.lagrangePointName.SetText(lagrangePoint.displayName);
			if (lagrangePoint.barycenter.objectType == SpaceObjectType.Star)
			{
				this.lagrangeOrbitRadius.SetText(Loc.T("UI.Space.DistAU", new object[] { lagrangePoint.semiMajorAxis_AU.ToString("N2") }));
			}
			else
			{
				this.lagrangeOrbitRadius.SetText(Loc.T("UI.Space.Distkm", new object[] { lagrangePoint.semiMajorAxis_km.ToString("N0") }));
			}
			if (!lagrangePoint.barycenter.isSun)
			{
				this.gotoLagrangeParentButton.gameObject.SetActive(true);
				this.lagrangeParentIcon.sprite = lagrangePoint.barycenter.icon;
			}
			else
			{
				this.gotoLagrangeParentButton.gameObject.SetActive(false);
			}
			ulong population = lagrangePoint.population;
			if (population > 0UL)
			{
				this.lp_populationValue.SetText(Loc.T("UI.Space.Population", new object[]
				{
					TIGlobalConfig.globalConfig.populationInlineSpritePath,
					population.ToString("N0")
				}));
				this.lp_populationPanel.SetActive(true);
			}
			else
			{
				this.lp_populationPanel.SetActive(false);
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(lagrangePoint.GetMaxTierIconPath(), this.lp_maxTierIcon);
			this.lagrangeSecondaryIcon.sprite = lagrangePoint.secondaryObject.icon;
			int num = lagrangePoint.orbits.Where<TIOrbitState>((TIOrbitState x) => !x.isAdHocOrbit).Count<TIOrbitState>();
			if (num == 1)
			{
				this.lagrangeOrbitsTabHeader.SetText(Loc.T("UI.Space.OrbitsTabHeader_One"));
			}
			else
			{
				this.lagrangeOrbitsTabHeader.SetText(Loc.T("UI.Space.OrbitsTabHeader", new object[] { num.ToString() }));
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(lagrangePoint.SolarInsolationIconPath(false), this.lagrangeSolarPotential);
			this.UpdateLagrangePointCanvasTransientData(lagrangePoint);
		}

		// Token: 0x060056E5 RID: 22245 RVA: 0x0027DF08 File Offset: 0x0027C108
		public static string SpaceBodyDiameterText(TISpaceBodyState spaceBodyState)
		{
			string text;
			if ((spaceBodyState.objectType == SpaceObjectType.Asteroid || spaceBodyState.objectType == SpaceObjectType.AsteroidalMoon || spaceBodyState.objectType == SpaceObjectType.Comet) && spaceBodyState.dimensionY_km != spaceBodyState.dimensionX_km)
			{
				text = Loc.T("UI.Space.Dimensions", new object[]
				{
					spaceBodyState.dimensionX_km.ToString("N0"),
					spaceBodyState.dimensionY_km.ToString("N0"),
					spaceBodyState.dimensionZ_km.ToString("N0")
				});
			}
			else
			{
				text = Loc.T("UI.Space.DiameterSphere", new object[] { spaceBodyState.dimensionX_km.ToString("N0") });
			}
			return text;
		}

		// Token: 0x060056E6 RID: 22246 RVA: 0x0027DFBC File Offset: 0x0027C1BC
		public static string OrbitAxisText(TISpaceBodyState spaceBodyState)
		{
			if (spaceBodyState.barycenter == null)
			{
				return string.Empty;
			}
			if (spaceBodyState.barycenter.objectType == SpaceObjectType.Star)
			{
				return Loc.T("UI.Space.DistAU", new object[] { spaceBodyState.semiMajorAxis_AU.ToString("N2") });
			}
			return Loc.T("UI.Space.Distkm", new object[] { spaceBodyState.semiMajorAxis_km.ToString("N0") });
		}

		// Token: 0x060056E7 RID: 22247 RVA: 0x0027E038 File Offset: 0x0027C238
		public static string OrbitPeriodText(TISpaceBodyState spaceBody)
		{
			if (spaceBody.orbitalPeriod_Years >= 1.01)
			{
				return Loc.T("UI.Operations.Duration_years", new object[] { spaceBody.orbitalPeriod_Years.ToString("N2") });
			}
			if (spaceBody.orbitalPeriod_Days >= 2.0)
			{
				return Loc.T("UI.Operations.Duration_days", new object[] { spaceBody.orbitalPeriod_Days.ToString("N0") });
			}
			return Loc.T("UI.Operations.Duration_hours", new object[] { spaceBody.orbitalPeriod_Hours.ToString("N0") });
		}

		// Token: 0x060056E8 RID: 22248 RVA: 0x0027E0DC File Offset: 0x0027C2DC
		private void UpdateMoonList(TISpaceBodyState spaceBodyState, List<TISpaceBodyState> moons)
		{
			this.moonList.SetListSize<MoonsListItemController>(spaceBodyState.canHaveMoons ? moons.Count : 0, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.moonList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceObjectDetailController.<>o__529.<>p__0 == null)
					{
						SpaceObjectDetailController.<>o__529.<>p__0 = CallSite<Func<CallSite, object, MoonsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(MoonsListItemController), typeof(SpaceObjectDetailController)));
					}
					SpaceObjectDetailController.<>o__529.<>p__0.Target(SpaceObjectDetailController.<>o__529.<>p__0, enumerator.Current).SetListItem(moons[num++]);
				}
			}
		}

		// Token: 0x060056E9 RID: 22249 RVA: 0x0027E194 File Offset: 0x0027C394
		private void UpdateSiteList(List<TIHabSiteState> habSites)
		{
			this.siteList.SetListSize<BaseSiteListItemController>(habSites.Count, false, false);
			int num = 0;
			List<TISpaceAssetState> conditionBlockingSpaceAssets = base.activePlayer.victoryTemplate.GetConditionBlockingSpaceAssets(base.activePlayer);
			using (IEnumerator<object> enumerator = this.siteList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceObjectDetailController.<>o__530.<>p__0 == null)
					{
						SpaceObjectDetailController.<>o__530.<>p__0 = CallSite<Func<CallSite, object, BaseSiteListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(BaseSiteListItemController), typeof(SpaceObjectDetailController)));
					}
					SpaceObjectDetailController.<>o__530.<>p__0.Target(SpaceObjectDetailController.<>o__530.<>p__0, enumerator.Current).SetListItem(habSites[num], base.activePlayer, this.showSiteNames, habSites[num].hasOperatingBase && conditionBlockingSpaceAssets.Contains(habSites[num].hab), this);
					num++;
				}
			}
		}

		// Token: 0x060056EA RID: 22250 RVA: 0x0027E28C File Offset: 0x0027C48C
		private void UpdateOrbitsList(ListManagerBase orbitsList, List<TIOrbitState> orbits)
		{
			orbitsList.SetListSize<OrbitsListItemController>(orbits.Count, false, false);
			int num = 0;
			List<TIOrbitState> list = orbits.OrderBy<TIOrbitState, double>((TIOrbitState x) => x.altitude_m).ToList<TIOrbitState>();
			using (IEnumerator<object> enumerator = orbitsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceObjectDetailController.<>o__531.<>p__0 == null)
					{
						SpaceObjectDetailController.<>o__531.<>p__0 = CallSite<Func<CallSite, object, OrbitsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OrbitsListItemController), typeof(SpaceObjectDetailController)));
					}
					OrbitsListItemController orbitsListItemController = SpaceObjectDetailController.<>o__531.<>p__0.Target(SpaceObjectDetailController.<>o__531.<>p__0, enumerator.Current);
					orbitsListItemController.Init(list[num++]);
					orbitsListItemController.UpdateListItem();
				}
			}
		}

		// Token: 0x060056EB RID: 22251 RVA: 0x0027E360 File Offset: 0x0027C560
		private void UpdateStationsList(ListManagerBase stationsList, List<TIHabState> stations)
		{
			stationsList.SetListSize<StationsListItemController>(stations.Count, false, false);
			int num = 0;
			List<TISpaceAssetState> conditionBlockingSpaceAssets = base.activePlayer.victoryTemplate.GetConditionBlockingSpaceAssets(base.activePlayer);
			using (IEnumerator<object> enumerator = stationsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceObjectDetailController.<>o__532.<>p__0 == null)
					{
						SpaceObjectDetailController.<>o__532.<>p__0 = CallSite<Func<CallSite, object, StationsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(StationsListItemController), typeof(SpaceObjectDetailController)));
					}
					SpaceObjectDetailController.<>o__532.<>p__0.Target(SpaceObjectDetailController.<>o__532.<>p__0, enumerator.Current).UpdateListItem(stations[num], this.selectedSpaceObject.ref_naturalSpaceObject, conditionBlockingSpaceAssets.Contains(stations[num]), this);
					num++;
				}
			}
		}

		// Token: 0x060056EC RID: 22252 RVA: 0x0027E430 File Offset: 0x0027C630
		private void UpdateCouncilorsList(ListManagerBase councilorsList, List<TICouncilorState> councilors, List<TIOfficerState> officers, bool showProfession)
		{
			councilorsList.SetListSize<SpaceDetailCouncilorsListItemController>(councilors.Count + ((officers != null) ? officers.Count : 0), false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = councilorsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceObjectDetailController.<>o__533.<>p__0 == null)
					{
						SpaceObjectDetailController.<>o__533.<>p__0 = CallSite<Func<CallSite, object, SpaceDetailCouncilorsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(SpaceDetailCouncilorsListItemController), typeof(SpaceObjectDetailController)));
					}
					SpaceDetailCouncilorsListItemController spaceDetailCouncilorsListItemController = SpaceObjectDetailController.<>o__533.<>p__0.Target(SpaceObjectDetailController.<>o__533.<>p__0, enumerator.Current);
					if (num < councilors.Count)
					{
						spaceDetailCouncilorsListItemController.SetListItem(councilors[num++], showProfession);
					}
					else
					{
						spaceDetailCouncilorsListItemController.SetListItem(officers[num - councilors.Count]);
						num++;
					}
				}
			}
		}

		// Token: 0x060056ED RID: 22253 RVA: 0x0027E508 File Offset: 0x0027C708
		private void UpdateFleetsList(ListManagerBase fleetsList, List<TISpaceFleetState> fleets)
		{
			fleetsList.SetListSize<FleetsInOrbitListItemController>(fleets.Count, false, false);
			int num = 0;
			List<TISpaceAssetState> conditionBlockingSpaceAssets = base.activePlayer.victoryTemplate.GetConditionBlockingSpaceAssets(base.activePlayer);
			using (IEnumerator<object> enumerator = fleetsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceObjectDetailController.<>o__534.<>p__0 == null)
					{
						SpaceObjectDetailController.<>o__534.<>p__0 = CallSite<Func<CallSite, object, FleetsInOrbitListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FleetsInOrbitListItemController), typeof(SpaceObjectDetailController)));
					}
					FleetsInOrbitListItemController fleetsInOrbitListItemController = SpaceObjectDetailController.<>o__534.<>p__0.Target(SpaceObjectDetailController.<>o__534.<>p__0, enumerator.Current);
					TISpaceFleetState tispaceFleetState = fleets[num];
					fleetsInOrbitListItemController.UpdateListItem(tispaceFleetState, this.selectedSpaceObject.ref_naturalSpaceObject, conditionBlockingSpaceAssets.Contains(tispaceFleetState));
					num++;
				}
			}
		}

		// Token: 0x060056EE RID: 22254 RVA: 0x0027E5D4 File Offset: 0x0027C7D4
		public void OnShipyardButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			GameControl.eventManager.TriggerEvent(new ShipyardUIRequested(base.activePlayer), null, new object[] { base.activePlayer });
		}

		// Token: 0x060056EF RID: 22255 RVA: 0x0027E607 File Offset: 0x0027C807
		public void OnSellSpaceResourcesClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			GameControl.eventManager.TriggerEvent(new SellSpaceResourcesRequested(base.activePlayer), null, new object[] { base.activePlayer });
		}

		// Token: 0x060056F0 RID: 22256 RVA: 0x0027E63C File Offset: 0x0027C83C
		private void UpdateHabCanvas(TIHabState hab)
		{
			if (hab == null || hab.archived || hab.AllModules().Count == 0)
			{
				base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
				return;
			}
			this.habName.SetText(hab.displayName);
			this.habParentIcon.sprite = hab.barycenter.icon;
			this.habHeaderText.SetText(Loc.T(hab.IsStation ? "UI.Space.StationFactionDescriptor" : "UI.Space.BaseFactionDescriptor", new object[] { hab.faction.adjective }));
			StringBuilder stringBuilder = new StringBuilder(hab.description);
			if (base.activePlayer.victoryTemplate.GetConditionBlockingSpaceAssets(base.activePlayer).Contains(hab))
			{
				stringBuilder.Append(TIGlobalConfig.globalConfig.victoryItemInlineSpritePath);
			}
			if (hab.underAssault || (hab.IsBase && hab.underBombardment) || (hab.IsStation && hab.dockedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => !x.faction.permanentAlly(hab.faction))))
			{
				stringBuilder.Append(TIGlobalConfig.globalConfig.armyBattleInlineSpritePath);
			}
			this.habSizeDescriptor.SetText(stringBuilder.ToString());
			if (hab.IsStation)
			{
				this.habOrbitDescriptor.SetText(TIUtilities.GetLocationString(hab.orbitState, true, false));
			}
			else
			{
				this.habOrbitDescriptor.SetText(TIUtilities.GetLocationString(hab.habSite, true, false));
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(hab.sectors[0].faction.template.stationIcon, this.habSectorFactionImages[0]);
			this.activePlayerShipyard.SetActive(hab.AllowsShipConstruction(base.activePlayer, true, false));
			this.activePlayerResupply.SetActive(hab.AllowsResupply(base.activePlayer, false, true));
			this.activePlayerConstruction.SetActive(hab.HabConstructHabOptions(base.activePlayer, true, false).Count > 0);
			this.activePlayerSellResourcesButtonObject.SetActive(hab.CanSellResources(base.activePlayer));
			this.habCombatScore.SetText(TIUtilities.FormatBigOrSmallNumber(hab.SpaceCombatValue(), 1, 0, 0, false, false));
			if (hab.IsBase)
			{
				float num = hab.ModifiedDefenseCombatValue(false);
				float num2 = hab.ModifiedDefenseCombatValue(true);
				if (num != num2)
				{
					this.habAssaultScore.SetText(Loc.T("UI.Space.Stations", new object[]
					{
						num.ToString("N0"),
						num2.ToString("N0")
					}));
					this.assaultCombatTip.enabled = true;
				}
				else
				{
					this.habAssaultScore.SetText(num.ToString("N0"));
					this.assaultCombatTip.enabled = false;
				}
			}
			else
			{
				this.habAssaultScore.SetText(hab.ModifiedDefenseCombatValue(false).ToString("N0"));
				this.assaultCombatTip.enabled = false;
			}
			TMP_Text tmp_Text = this.habSectorsTabButtonText;
			string text = "UI.Space.Sectors";
			object[] array = new object[1];
			array[0] = hab.AllModules().Count<TIHabModuleState>((TIHabModuleState x) => x.hasModule);
			tmp_Text.SetText(Loc.T(text, array));
			this.UpdateHabSectorsList(hab);
			List<TICouncilorState> list = hab.CouncilorsPresentAndKnownToFaction(base.activePlayer, false, null);
			List<TIOfficerState> list2 = (hab.ref_factions.Contains(base.activePlayer) ? hab.officersOnBoard : new List<TIOfficerState>());
			int num3 = list.Count + list2.Count;
			if (num3 > 0)
			{
				this.habCouncilorsTabButtonObject.SetActive(true);
				this.habCouncilorsTabButtonText.SetText(Loc.T("UI.Space.PersonnelTabHeader", new object[] { num3 }));
				this.UpdateCouncilorsList(this.habCouncilorsListManager, list, list2, true);
				this.habCouncilorsPaneController.SetSize(30f, 27f, 23f, num3);
			}
			else
			{
				this.habCouncilorsTabButtonObject.SetActive(false);
				if (this.habCouncilorsPaneController.isActiveAndEnabled && this.habPaneManager.activeTab == this.habCouncilorsPaneController)
				{
					this.habPaneManager.Toggle(this.habCouncilorsPaneController);
				}
			}
			IEnumerable<TISpaceFleetState> enumerable = hab.dockedFleets.Where<TISpaceFleetState>((TISpaceFleetState z) => z.VisibleToFaction(this.activePlayer));
			List<TISpaceFleetState> list3 = ((enumerable != null) ? enumerable.ToList<TISpaceFleetState>() : null);
			if (list3.Count > 0)
			{
				this.habDockedFleetsTabButtonObject.SetActive(true);
				this.habDockedfleetsTabButtonText.SetText(Loc.T("UI.Space.FleetsTabHeader", new object[] { list3.Count }));
				this.UpdateFleetsList(this.habFleetsListManager, list3);
				this.habFleetsPaneController.SetSize(30f, 27f, 23f, list3.Count);
			}
			else
			{
				this.habDockedFleetsTabButtonObject.SetActive(false);
				if (this.habFleetsPaneController.isActiveAndEnabled && this.habPaneManager.activeTab == this.habFleetsPaneController)
				{
					this.habPaneManager.Toggle(this.habFleetsPaneController);
				}
			}
			if (this.habPaneManager.activeTab != null)
			{
				this.habPaneManager.activeTab.UpdateSize();
			}
			if (hab.IsStation)
			{
				this.localgravity_gs.SetText(new StringBuilder(TIGlobalConfig.globalConfig.gravityInlineSpritePath).Append(" ").Append(FleetsScreenController.accelerationStr(hab.ref_orbit.localGravity_gs, false, false, true)).ToString());
				this.localGravityTip.SetText("BodyText", Loc.T("UI.Space.OrbitAccelGs"));
			}
			else
			{
				this.localgravity_gs.SetText(new StringBuilder(TIGlobalConfig.globalConfig.gravityInlineSpritePath).Append(" ").Append(FleetsScreenController.accelerationStr(hab.habSite.surfaceGravity_g, false, false, true)).ToString());
				this.localGravityTip.SetText("BodyText", Loc.T("UI.Space.SurfaceGravityTooltip"));
			}
			this.habCoreDefendInterest.SetActive(hab.coreDefended);
		}

		// Token: 0x060056F1 RID: 22257 RVA: 0x0027ECE8 File Offset: 0x0027CEE8
		private static string SemimajorAxisTooltip(TISpaceBodyState spaceBodyState)
		{
			string text;
			string text2;
			if (spaceBodyState.isaMoon)
			{
				text = spaceBodyState.periapsis_km.ToString("N0");
				text2 = spaceBodyState.apoapsis_km.ToString("N0");
			}
			else
			{
				text = spaceBodyState.periapsis_AU.ToString("N2");
				text2 = spaceBodyState.apoapsis_AU.ToString("N2");
			}
			string text3;
			if (spaceBodyState.inclination_Rad * 57.295780181884766 > 1.0)
			{
				text3 = Loc.T("UI.Space.Inclination", new object[] { (spaceBodyState.inclination_Rad * 57.295780181884766).ToString("N0") });
			}
			else
			{
				text3 = string.Empty;
			}
			if (Mathd.Approximately(spaceBodyState.ecc, 0.0) || text == text2)
			{
				return Loc.T("UI.Space.SemimajorAxisTooltip", new object[]
				{
					string.Empty,
					text3
				});
			}
			if (spaceBodyState.isaMoon)
			{
				return Loc.T("UI.Space.SemimajorAxisTooltip", new object[]
				{
					Loc.T("UI.Space.ApsesTooltip_KM", new object[] { text, text2 }),
					text3
				});
			}
			return Loc.T("UI.Space.SemimajorAxisTooltip", new object[]
			{
				Loc.T("UI.Space.ApsesTooltip_AU", new object[] { text, text2 }),
				text3
			});
		}

		// Token: 0x060056F2 RID: 22258 RVA: 0x0027EE46 File Offset: 0x0027D046
		private static string OrbitalPeriodTooltip(TISpaceBodyState body)
		{
			if (body.barycenter != null)
			{
				return Loc.T("UI.Space.OrbitalPeriodTooltip", new object[] { body.barycenter.displayName });
			}
			return "The Sun orbits the center of the galaxy every 230,000,000 years.";
		}

		// Token: 0x060056F3 RID: 22259 RVA: 0x0027EE7C File Offset: 0x0027D07C
		private void UpdateHabSectorsList(TIHabState hab)
		{
			List<TISectorState> list = (from x in hab.sectors
				where x.active
				orderby TISectorState.sectorDisplayNum(x.sectorNum, hab.habType)
				select x).ToList<TISectorState>();
			List<TIHabModuleState> list2 = (from x in list.SelectMany<TISectorState, TIHabModuleState>((TISectorState x) => x.habModules)
				where x.hasModule
				orderby TISectorState.sectorDisplayNum(x.sector.sectorNum, hab.habType)
				select x).ToList<TIHabModuleState>();
			int num = list.Count + list2.Count;
			this.sectorsList.SetListSize<SectorsListItemController>(num, false, false);
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			List<int> list3 = new List<int> { 0 };
			for (int i = 1; i < list.Count; i++)
			{
				list3.Add(list3[i - 1] + list[i - 1].habModules.Where<TIHabModuleState>((TIHabModuleState x) => !x.empty).Count<TIHabModuleState>() + 1);
			}
			using (IEnumerator<object> enumerator = this.sectorsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceObjectDetailController.<>o__540.<>p__0 == null)
					{
						SpaceObjectDetailController.<>o__540.<>p__0 = CallSite<Func<CallSite, object, SectorsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(SectorsListItemController), typeof(SpaceObjectDetailController)));
					}
					SectorsListItemController sectorsListItemController = SpaceObjectDetailController.<>o__540.<>p__0.Target(SpaceObjectDetailController.<>o__540.<>p__0, enumerator.Current);
					if (list3.Contains(num2))
					{
						sectorsListItemController.UpdateHeaderItem(list[num3++]);
					}
					else
					{
						sectorsListItemController.UpdateListItem(list2[num4++]);
					}
					num2++;
				}
			}
			this.sectorsPaneController.SetSize(30f, 27f, 23f, num);
		}

		// Token: 0x060056F4 RID: 22260 RVA: 0x0027F0AC File Offset: 0x0027D2AC
		public void HabImageClicked()
		{
			this.Hide();
			SoundEffectController.PlaySelectSound(GeneralControlsController.UIOtherSelectedState);
			TIUtilities.GotoGameState(GeneralControlsController.UIOtherSelectedState, true, true, true, true, false, -1f);
			GameControl.eventManager.TriggerEvent(new HabDetailRequested(this.UIOtherSelectedState.ref_hab, true), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreSpaceObjectDetailCanvas), null, null, true, false);
		}

		// Token: 0x060056F5 RID: 22261 RVA: 0x0027F118 File Offset: 0x0027D318
		public void HabSelectedFromSiteList(TIHabState hab)
		{
			this.Hide();
			TIUtilities.GotoGameState(hab, false, true, true, false, true, -1f);
			GameControl.eventManager.TriggerEvent(new HabDetailRequested(hab, true), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreSpaceObjectDetailCanvas), null, null, true, false);
		}

		// Token: 0x060056F6 RID: 22262 RVA: 0x0027F16C File Offset: 0x0027D36C
		private void LateUpdate()
		{
			if (!TIGlobalValuesState.isSpaceCombatEnabled && (this.naturalBodyPanel.enabled || this.habPanel.enabled) && this.modelInstance != null && this.modelRotationRate != 0f)
			{
				this.modelInstance.transform.Rotate(this.modelRotationAxis, this.modelRotationRate, Space.World);
			}
		}

		// Token: 0x060056F7 RID: 22263 RVA: 0x0027F1D2 File Offset: 0x0027D3D2
		public override void UpdateUIScaling()
		{
			base.UpdateUIScaling();
			this.UpdatePlayerFleetObjectCanvas(this.selectedAsset);
		}

		// Token: 0x04003D4A RID: 15690
		public static bool DisplayExtendedFleetUI;

		// Token: 0x04003D4B RID: 15691
		public GameObject selectionCamera;

		// Token: 0x04003D4C RID: 15692
		public GameObject mySelectedObjectCamera;

		// Token: 0x04003D4D RID: 15693
		private TIGameState selectedSpaceObject;

		// Token: 0x04003D4E RID: 15694
		private TISpaceFleetState selectedAsset;

		// Token: 0x04003D4F RID: 15695
		public Canvas naturalBodyPanel;

		// Token: 0x04003D50 RID: 15696
		public Canvas enemySpaceFleetPanel;

		// Token: 0x04003D51 RID: 15697
		public Canvas mySpaceFleetPanel;

		// Token: 0x04003D52 RID: 15698
		public Canvas habPanel;

		// Token: 0x04003D53 RID: 15699
		public Canvas lagrangePointPanel;

		// Token: 0x04003D54 RID: 15700
		[Header("Tutorials")]
		public UITutorialController spacebodyUITutorialController;

		// Token: 0x04003D55 RID: 15701
		public UITutorialController lagrangeUITutorialController;

		// Token: 0x04003D56 RID: 15702
		public UITutorialController habUITutorialController;

		// Token: 0x04003D57 RID: 15703
		public UITutorialController enemyFleetUITutorialController;

		// Token: 0x04003D58 RID: 15704
		[Header("Natural Space Body Panel")]
		public TMP_Text spaceBodyName;

		// Token: 0x04003D59 RID: 15705
		public Button gotoButton;

		// Token: 0x04003D5A RID: 15706
		public GameObject backButtonNaturalSpacebodyDetail;

		// Token: 0x04003D5B RID: 15707
		public Image naturalSpaceBodyBackgroundImage;

		// Token: 0x04003D5C RID: 15708
		public GameObject gotoParentButton;

		// Token: 0x04003D5D RID: 15709
		public Image parentIcon;

		// Token: 0x04003D5E RID: 15710
		public TMP_Text naturalSpaceBodyQuickDescription;

		// Token: 0x04003D5F RID: 15711
		public TMP_Text naturalSpaceBodyMiningProfile;

		// Token: 0x04003D60 RID: 15712
		public TMP_Text naturalSpaceBodyDiameter;

		// Token: 0x04003D61 RID: 15713
		public TMP_Text naturalSpaceBodyOrbit;

		// Token: 0x04003D62 RID: 15714
		public TMP_Text naturalSpaceBodyLaunchWindow;

		// Token: 0x04003D63 RID: 15715
		public TMP_Text naturalSpaceBodyEscapeVelocity;

		// Token: 0x04003D64 RID: 15716
		public TMP_Text naturalSpaceBodySurfaceGravity;

		// Token: 0x04003D65 RID: 15717
		public TMP_Text naturalSpaceBodyOrbitPeriod;

		// Token: 0x04003D66 RID: 15718
		public TooltipTrigger diameterTip;

		// Token: 0x04003D67 RID: 15719
		public TooltipTrigger orbitTip;

		// Token: 0x04003D68 RID: 15720
		public TooltipTrigger gravityTip;

		// Token: 0x04003D69 RID: 15721
		public TooltipTrigger escapeVelocityTip;

		// Token: 0x04003D6A RID: 15722
		public TooltipTrigger orbitPeriodTip;

		// Token: 0x04003D6B RID: 15723
		public Button satellitesButton;

		// Token: 0x04003D6C RID: 15724
		public Button baseSitesButton;

		// Token: 0x04003D6D RID: 15725
		public Button orbitsButton;

		// Token: 0x04003D6E RID: 15726
		public Button councilorsButton;

		// Token: 0x04003D6F RID: 15727
		public Button fleetsButton;

		// Token: 0x04003D70 RID: 15728
		public Button stationsButton;

		// Token: 0x04003D71 RID: 15729
		public TMP_Text satellitesTabHeader;

		// Token: 0x04003D72 RID: 15730
		public TMP_Text baseSitesTabHeader;

		// Token: 0x04003D73 RID: 15731
		public TMP_Text orbitsTabHeader;

		// Token: 0x04003D74 RID: 15732
		public TMP_Text stationsTabHeader;

		// Token: 0x04003D75 RID: 15733
		public TMP_Text councilorsTabHeader;

		// Token: 0x04003D76 RID: 15734
		public TMP_Text fleetsTabHeader;

		// Token: 0x04003D77 RID: 15735
		public Image solarIcon;

		// Token: 0x04003D78 RID: 15736
		public TooltipTrigger solarTip;

		// Token: 0x04003D79 RID: 15737
		public Image atmoIcon;

		// Token: 0x04003D7A RID: 15738
		public TooltipTrigger atmoTip;

		// Token: 0x04003D7B RID: 15739
		public Image waterIcon;

		// Token: 0x04003D7C RID: 15740
		public Image volatilesIcon;

		// Token: 0x04003D7D RID: 15741
		public Image metalsIcon;

		// Token: 0x04003D7E RID: 15742
		public Image noblesIcon;

		// Token: 0x04003D7F RID: 15743
		public Image fissilesIcon;

		// Token: 0x04003D80 RID: 15744
		public Image solarPotential;

		// Token: 0x04003D81 RID: 15745
		public Image waterPotential;

		// Token: 0x04003D82 RID: 15746
		public Image volatilesPotential;

		// Token: 0x04003D83 RID: 15747
		public Image metalsPotential;

		// Token: 0x04003D84 RID: 15748
		public Image noblesPotential;

		// Token: 0x04003D85 RID: 15749
		public Image fissilesPotential;

		// Token: 0x04003D86 RID: 15750
		public GameObject solarPotentialObject;

		// Token: 0x04003D87 RID: 15751
		public GameObject waterPotentialObject;

		// Token: 0x04003D88 RID: 15752
		public GameObject volatilesPotentialObject;

		// Token: 0x04003D89 RID: 15753
		public GameObject metalsPotentialObject;

		// Token: 0x04003D8A RID: 15754
		public GameObject noblesPotentialObject;

		// Token: 0x04003D8B RID: 15755
		public GameObject fissilesPotentialObject;

		// Token: 0x04003D8C RID: 15756
		public GameObject naturalBodyTabContainer;

		// Token: 0x04003D8D RID: 15757
		public TabbedPaneManager naturalBodyTabManager;

		// Token: 0x04003D8E RID: 15758
		public TabbedPaneController orbitsTab;

		// Token: 0x04003D8F RID: 15759
		public TabbedPaneController moonsTab;

		// Token: 0x04003D90 RID: 15760
		public TabbedPaneController councilorsTab;

		// Token: 0x04003D91 RID: 15761
		public TabbedPaneController sitesTab;

		// Token: 0x04003D92 RID: 15762
		public TabbedPaneController fleetsTab;

		// Token: 0x04003D93 RID: 15763
		public TabbedPaneController stationsTab;

		// Token: 0x04003D94 RID: 15764
		public TMP_Text moonsHeaderName;

		// Token: 0x04003D95 RID: 15765
		public TMP_Text moonsHeaderType;

		// Token: 0x04003D96 RID: 15766
		public TMP_Text moonsHeaderBases;

		// Token: 0x04003D97 RID: 15767
		private bool showSiteNames = true;

		// Token: 0x04003D98 RID: 15768
		public TMP_Text sitesHeaderName;

		// Token: 0x04003D99 RID: 15769
		public TMP_Text natural_orbitHeaderName;

		// Token: 0x04003D9A RID: 15770
		public TMP_Text natural_orbitHeaderAltitude;

		// Token: 0x04003D9B RID: 15771
		public TMP_Text stationHeaderName;

		// Token: 0x04003D9C RID: 15772
		public TMP_Text stationHeaderAltitude;

		// Token: 0x04003D9D RID: 15773
		public TMP_Text stationHeaderControlPoints;

		// Token: 0x04003D9E RID: 15774
		public ListManagerBase moonList;

		// Token: 0x04003D9F RID: 15775
		public ListManagerBase siteList;

		// Token: 0x04003DA0 RID: 15776
		public ListManagerBase orbitsList;

		// Token: 0x04003DA1 RID: 15777
		public ListManagerBase stationList;

		// Token: 0x04003DA2 RID: 15778
		public ListManagerBase fleetList;

		// Token: 0x04003DA3 RID: 15779
		public ListManagerBase councilorList;

		// Token: 0x04003DA4 RID: 15780
		public TMP_Text councilorHeaderName;

		// Token: 0x04003DA5 RID: 15781
		public TMP_Text councilorHeaderLocation;

		// Token: 0x04003DA6 RID: 15782
		public TMP_Text fleetName;

		// Token: 0x04003DA7 RID: 15783
		public TMP_Text fleetAltitude;

		// Token: 0x04003DA8 RID: 15784
		public TMP_Text fleetDVHeader;

		// Token: 0x04003DA9 RID: 15785
		public TMP_Text fleetSmallShipsHeader;

		// Token: 0x04003DAA RID: 15786
		public TMP_Text fleetMediumShipsHeader;

		// Token: 0x04003DAB RID: 15787
		public TMP_Text fleetLargeShipsHeader;

		// Token: 0x04003DAC RID: 15788
		public TooltipTrigger natural_orbitHeaderGs;

		// Token: 0x04003DAD RID: 15789
		public TooltipTrigger natural_amatHeader;

		// Token: 0x04003DAE RID: 15790
		public GameObject probeDataPanel;

		// Token: 0x04003DAF RID: 15791
		public Image probeIcon;

		// Token: 0x04003DB0 RID: 15792
		public TMP_Text probeArrivalDate;

		// Token: 0x04003DB1 RID: 15793
		public GameObject populationPanel;

		// Token: 0x04003DB2 RID: 15794
		public TMP_Text populationValue;

		// Token: 0x04003DB3 RID: 15795
		public Image maxTierIcon;

		// Token: 0x04003DB4 RID: 15796
		public TooltipTrigger maxTierTip;

		// Token: 0x04003DB5 RID: 15797
		public TooltipTrigger habSiteHohmannTip;

		// Token: 0x04003DB6 RID: 15798
		public Image playerTagButtonImage;

		// Token: 0x04003DB7 RID: 15799
		[Header("Enemy Fleet Detail Panel")]
		public TMP_Text enemyFleetHeader;

		// Token: 0x04003DB8 RID: 15800
		public TMP_Text enemyFleetName;

		// Token: 0x04003DB9 RID: 15801
		public Image enemyFleetFactionIcon;

		// Token: 0x04003DBA RID: 15802
		public Image enemyFleetFactionGradient;

		// Token: 0x04003DBB RID: 15803
		public GameObject backButtonEnemyFleetDetail;

		// Token: 0x04003DBC RID: 15804
		public TMP_Text enemyFleetSize;

		// Token: 0x04003DBD RID: 15805
		public TMP_Text enemyFleetAcceleration;

		// Token: 0x04003DBE RID: 15806
		public TMP_Text enemyFleetDeltaV;

		// Token: 0x04003DBF RID: 15807
		public TMP_Text enemyFleetCombatScore;

		// Token: 0x04003DC0 RID: 15808
		public TMP_Text enemyFleetAssaultScore;

		// Token: 0x04003DC1 RID: 15809
		public RectTransform enemyFleetTransferProgressLine;

		// Token: 0x04003DC2 RID: 15810
		private float enemyFleetTransferSliderRange;

		// Token: 0x04003DC3 RID: 15811
		private float enemyFleetTransferSliderZeroPoint;

		// Token: 0x04003DC4 RID: 15812
		public Image enemyTransferOriginIcon;

		// Token: 0x04003DC5 RID: 15813
		public Image enemyTransferDestinationIcon;

		// Token: 0x04003DC6 RID: 15814
		public Image enemyTransferDestinationDetailIcon;

		// Token: 0x04003DC7 RID: 15815
		public Image enemyTransferProgressIcon;

		// Token: 0x04003DC8 RID: 15816
		public Image enemyTransferPendingCombatIcon;

		// Token: 0x04003DC9 RID: 15817
		public TMP_Text enemyTransferTextDetail;

		// Token: 0x04003DCA RID: 15818
		public Image enemyGenericOpImage;

		// Token: 0x04003DCB RID: 15819
		public Image enemyGenericOpSmallImage;

		// Token: 0x04003DCC RID: 15820
		public TMP_Text enemyGenericOpLine1;

		// Token: 0x04003DCD RID: 15821
		public TMP_Text enemyGenericOpLine2;

		// Token: 0x04003DCE RID: 15822
		public GameObject enemyTransferObject;

		// Token: 0x04003DCF RID: 15823
		public GameObject enemyGenericOpDetailObject;

		// Token: 0x04003DD0 RID: 15824
		public ListManagerBase enemyFleetShipsGridList;

		// Token: 0x04003DD1 RID: 15825
		public TMP_Text enemyFleetShipsTabButtonText;

		// Token: 0x04003DD2 RID: 15826
		public GameObject enemyFleetRawCameraImageObject;

		// Token: 0x04003DD3 RID: 15827
		public Image enemyFleetBackgroundImage;

		// Token: 0x04003DD4 RID: 15828
		private bool enemyFleetShipListOpen;

		// Token: 0x04003DD5 RID: 15829
		private TIGameState eo1;

		// Token: 0x04003DD6 RID: 15830
		private TIGameState eo2;

		// Token: 0x04003DD7 RID: 15831
		private TIGameState ed1;

		// Token: 0x04003DD8 RID: 15832
		private TIGameState ed2;

		// Token: 0x04003DD9 RID: 15833
		public GameObject enemyShipListObject;

		// Token: 0x04003DDA RID: 15834
		public RectTransform enemyFleetUpperPanelTransform;

		// Token: 0x04003DDB RID: 15835
		public RectTransform enemyShipListTransform;

		// Token: 0x04003DDC RID: 15836
		public ListManagerBase enemyFleetCouncilorsGrid;

		// Token: 0x04003DDD RID: 15837
		public ListManagerBase enemyFleetDetailList;

		// Token: 0x04003DDE RID: 15838
		public GameObject alertFleetButtonContainerObject;

		// Token: 0x04003DDF RID: 15839
		public TMP_Text alertFleetButtonText;

		// Token: 0x04003DE0 RID: 15840
		public TooltipTrigger alertFleetButtonTip;

		// Token: 0x04003DE1 RID: 15841
		[Header("My Fleet Detail Panel")]
		public TMP_Text myFleetHeader;

		// Token: 0x04003DE2 RID: 15842
		public TMP_Text myFleetAcceleration;

		// Token: 0x04003DE3 RID: 15843
		public TMP_Text myFleetDeltaV;

		// Token: 0x04003DE4 RID: 15844
		public TMP_Text myFleetSize;

		// Token: 0x04003DE5 RID: 15845
		public TMP_Text myFleetCombatScore;

		// Token: 0x04003DE6 RID: 15846
		public TMP_Text myFleetAssaultScore;

		// Token: 0x04003DE7 RID: 15847
		public TMP_Text myFleetMissionControlConsumption;

		// Token: 0x04003DE8 RID: 15848
		public GameObject myFleetHomeportObject;

		// Token: 0x04003DE9 RID: 15849
		public TMP_Text myFleetHomeport;

		// Token: 0x04003DEA RID: 15850
		public TMP_Text myFleetName;

		// Token: 0x04003DEB RID: 15851
		public Image myFleetCouncilIcon;

		// Token: 0x04003DEC RID: 15852
		public Image myFleetCouncilGradient;

		// Token: 0x04003DED RID: 15853
		public Button myFleetRefitButton;

		// Token: 0x04003DEE RID: 15854
		public TMP_Text myFleetRefitButtonText;

		// Token: 0x04003DEF RID: 15855
		private TISpaceFleetState validRefitFleet;

		// Token: 0x04003DF0 RID: 15856
		public GameObject transferObject;

		// Token: 0x04003DF1 RID: 15857
		public Image transferOriginIcon;

		// Token: 0x04003DF2 RID: 15858
		public Image transferDestinationIcon;

		// Token: 0x04003DF3 RID: 15859
		public Image transferDestinationDetailIcon;

		// Token: 0x04003DF4 RID: 15860
		public RectTransform myFleetTransferProgressLine;

		// Token: 0x04003DF5 RID: 15861
		private float myFleetTransferSliderZeroPoint;

		// Token: 0x04003DF6 RID: 15862
		private float myFleetTransferSliderRange;

		// Token: 0x04003DF7 RID: 15863
		public Image transferProgressIcon;

		// Token: 0x04003DF8 RID: 15864
		public Image transferPendingCombatIcon;

		// Token: 0x04003DF9 RID: 15865
		public TMP_Text transferTextDetail;

		// Token: 0x04003DFA RID: 15866
		public GameObject genericOpDetailObject;

		// Token: 0x04003DFB RID: 15867
		public Image genericOpImage;

		// Token: 0x04003DFC RID: 15868
		public Image genericOpSmallImage;

		// Token: 0x04003DFD RID: 15869
		public TMP_Text genericOpLine1;

		// Token: 0x04003DFE RID: 15870
		public TMP_Text genericOpLine2;

		// Token: 0x04003DFF RID: 15871
		public GameObject fleetStandingOrderObject;

		// Token: 0x04003E00 RID: 15872
		public ListManagerBase myFleetShipsGridList;

		// Token: 0x04003E01 RID: 15873
		public TMP_Text myFleetShipsTabButtonText;

		// Token: 0x04003E02 RID: 15874
		public ListManagerBase myFleetShipsFullList;

		// Token: 0x04003E03 RID: 15875
		private bool playerFleetShipListOpen;

		// Token: 0x04003E04 RID: 15876
		public GameObject pusherObject;

		// Token: 0x04003E05 RID: 15877
		public RectTransform pusherTransform;

		// Token: 0x04003E06 RID: 15878
		public RectTransform upperPanelTransform;

		// Token: 0x04003E07 RID: 15879
		public GameObject shipListObject;

		// Token: 0x04003E08 RID: 15880
		public RectTransform shipListTransform;

		// Token: 0x04003E09 RID: 15881
		public GameObject myFleetRawCameraImageObject;

		// Token: 0x04003E0A RID: 15882
		public Image myFleetBackgroundImage;

		// Token: 0x04003E0B RID: 15883
		public ListManagerBase myFleetCouncilorsGrid;

		// Token: 0x04003E0C RID: 15884
		private TIGameState d1;

		// Token: 0x04003E0D RID: 15885
		private TIGameState d2;

		// Token: 0x04003E0E RID: 15886
		private TIGameState o1;

		// Token: 0x04003E0F RID: 15887
		private TIGameState o2;

		// Token: 0x04003E10 RID: 15888
		[Header("My Fleet Customization")]
		public GameObject renameMyFleetPanel;

		// Token: 0x04003E11 RID: 15889
		public TextMeshProUGUI saveNameText;

		// Token: 0x04003E12 RID: 15890
		public TextMeshProUGUI revertNameText;

		// Token: 0x04003E13 RID: 15891
		public TMP_InputField nameInputField;

		// Token: 0x04003E14 RID: 15892
		[Header("Hab Detail Panel")]
		public TMP_Text habHeaderText;

		// Token: 0x04003E15 RID: 15893
		public TMP_Text habName;

		// Token: 0x04003E16 RID: 15894
		public Button gotoHabParentButton;

		// Token: 0x04003E17 RID: 15895
		public Button sellSpaceResourcesButton;

		// Token: 0x04003E18 RID: 15896
		public GameObject backButtonHabDetail;

		// Token: 0x04003E19 RID: 15897
		public Image habParentIcon;

		// Token: 0x04003E1A RID: 15898
		public GameObject habCoreDefendInterest;

		// Token: 0x04003E1B RID: 15899
		public TMP_Text habSizeDescriptor;

		// Token: 0x04003E1C RID: 15900
		public TMP_Text habOrbitDescriptor;

		// Token: 0x04003E1D RID: 15901
		public TMP_Text habSectorsTabButtonText;

		// Token: 0x04003E1E RID: 15902
		public TMP_Text habCouncilorsTabButtonText;

		// Token: 0x04003E1F RID: 15903
		public TMP_Text habDockedfleetsTabButtonText;

		// Token: 0x04003E20 RID: 15904
		public GameObject habCouncilorsTabButtonObject;

		// Token: 0x04003E21 RID: 15905
		public GameObject habDockedFleetsTabButtonObject;

		// Token: 0x04003E22 RID: 15906
		public Image[] habSectorFactionImages;

		// Token: 0x04003E23 RID: 15907
		public GameObject activePlayerShipyard;

		// Token: 0x04003E24 RID: 15908
		public GameObject activePlayerResupply;

		// Token: 0x04003E25 RID: 15909
		public GameObject activePlayerConstruction;

		// Token: 0x04003E26 RID: 15910
		public GameObject activePlayerSellResourcesButtonObject;

		// Token: 0x04003E27 RID: 15911
		public GameObject baseIllustrationObject;

		// Token: 0x04003E28 RID: 15912
		public TMP_Text habCombatScore;

		// Token: 0x04003E29 RID: 15913
		public TMP_Text habAssaultScore;

		// Token: 0x04003E2A RID: 15914
		public TooltipTrigger assaultCombatTip;

		// Token: 0x04003E2B RID: 15915
		public Image habBackgroundImage;

		// Token: 0x04003E2C RID: 15916
		public Image S0M0;

		// Token: 0x04003E2D RID: 15917
		public Image S0M1;

		// Token: 0x04003E2E RID: 15918
		public Image S0M2;

		// Token: 0x04003E2F RID: 15919
		public Image S0M3;

		// Token: 0x04003E30 RID: 15920
		public Image S0M4;

		// Token: 0x04003E31 RID: 15921
		public Image S1M0;

		// Token: 0x04003E32 RID: 15922
		public Image S1M1;

		// Token: 0x04003E33 RID: 15923
		public Image S1M2;

		// Token: 0x04003E34 RID: 15924
		public Image S1M3;

		// Token: 0x04003E35 RID: 15925
		public Image S2M0;

		// Token: 0x04003E36 RID: 15926
		public Image S2M1;

		// Token: 0x04003E37 RID: 15927
		public Image S2M2;

		// Token: 0x04003E38 RID: 15928
		public Image S2M3;

		// Token: 0x04003E39 RID: 15929
		public Image S3M0;

		// Token: 0x04003E3A RID: 15930
		public Image S3M1;

		// Token: 0x04003E3B RID: 15931
		public Image S3M2;

		// Token: 0x04003E3C RID: 15932
		public Image S3M3;

		// Token: 0x04003E3D RID: 15933
		public Image S4M0;

		// Token: 0x04003E3E RID: 15934
		public Image S4M1;

		// Token: 0x04003E3F RID: 15935
		public Image S4M2;

		// Token: 0x04003E40 RID: 15936
		public Image S4M3;

		// Token: 0x04003E41 RID: 15937
		public Image C034T;

		// Token: 0x04003E42 RID: 15938
		public Image C04T;

		// Token: 0x04003E43 RID: 15939
		public Image C03T;

		// Token: 0x04003E44 RID: 15940
		public Image C24C;

		// Token: 0x04003E45 RID: 15941
		public Image C13C;

		// Token: 0x04003E46 RID: 15942
		public GameObject habRawImageObject;

		// Token: 0x04003E47 RID: 15943
		public ListManagerBase sectorsList;

		// Token: 0x04003E48 RID: 15944
		public ListManagerBase habCouncilorsListManager;

		// Token: 0x04003E49 RID: 15945
		public ListManagerBase habFleetsListManager;

		// Token: 0x04003E4A RID: 15946
		public TabbedPaneManager habPaneManager;

		// Token: 0x04003E4B RID: 15947
		public TabbedPaneController sectorsPaneController;

		// Token: 0x04003E4C RID: 15948
		public TabbedPaneController habCouncilorsPaneController;

		// Token: 0x04003E4D RID: 15949
		public TabbedPaneController habFleetsPaneController;

		// Token: 0x04003E4E RID: 15950
		public TMP_Text habSectorHeaderName;

		// Token: 0x04003E4F RID: 15951
		public TMP_Text habCouncilorHeaderLocation;

		// Token: 0x04003E50 RID: 15952
		public TMP_Text hab_fleetName;

		// Token: 0x04003E51 RID: 15953
		public TMP_Text hab_fleetAltitudeHeader;

		// Token: 0x04003E52 RID: 15954
		public TMP_Text hab_fleetDVHeader;

		// Token: 0x04003E53 RID: 15955
		public TMP_Text hab_fleetSmallShipsHeader;

		// Token: 0x04003E54 RID: 15956
		public TMP_Text hab_fleetMediumShipsHeader;

		// Token: 0x04003E55 RID: 15957
		public TMP_Text hab_fleetLargeShipsHeader;

		// Token: 0x04003E56 RID: 15958
		public GameObject habGravityPanel;

		// Token: 0x04003E57 RID: 15959
		public TMP_Text localgravity_gs;

		// Token: 0x04003E58 RID: 15960
		public TooltipTrigger localGravityTip;

		// Token: 0x04003E59 RID: 15961
		[Header("Selected Hab Customization")]
		public GameObject renameHabPanel;

		// Token: 0x04003E5A RID: 15962
		public TextMeshProUGUI saveHabNameText;

		// Token: 0x04003E5B RID: 15963
		public TextMeshProUGUI revertHabNameText;

		// Token: 0x04003E5C RID: 15964
		public TMP_InputField habNameInputField;

		// Token: 0x04003E5D RID: 15965
		[Header("Lagrange Point Panel")]
		public TMP_Text lagrangePointName;

		// Token: 0x04003E5E RID: 15966
		public TMP_Text lagrangeOrbitRadius;

		// Token: 0x04003E5F RID: 15967
		public TMP_Text lagrangeDescription;

		// Token: 0x04003E60 RID: 15968
		public TMP_Text lagrangeDescriptionLine2;

		// Token: 0x04003E61 RID: 15969
		public TMP_Text lagrangePointNextLaunchWindow;

		// Token: 0x04003E62 RID: 15970
		public ListManagerBase lagrangeOrbitsList;

		// Token: 0x04003E63 RID: 15971
		public ListManagerBase lagrangeStationsList;

		// Token: 0x04003E64 RID: 15972
		public ListManagerBase lagrangeCouncilorsList;

		// Token: 0x04003E65 RID: 15973
		public ListManagerBase lagrangeFleetsList;

		// Token: 0x04003E66 RID: 15974
		public TMP_Text lagrangeStationsTabHeader;

		// Token: 0x04003E67 RID: 15975
		public TMP_Text lagrangeOrbitsTabHeader;

		// Token: 0x04003E68 RID: 15976
		public TMP_Text lagrangeCouncilorsTabHeader;

		// Token: 0x04003E69 RID: 15977
		public TMP_Text lagrangeFleetsTabHeader;

		// Token: 0x04003E6A RID: 15978
		public Button lagrangeOrbitsTabButton;

		// Token: 0x04003E6B RID: 15979
		public Button lagrangeFleetsTabButton;

		// Token: 0x04003E6C RID: 15980
		public Button lagrangeCouncilorsTabButton;

		// Token: 0x04003E6D RID: 15981
		public Button lagrangeStationsTabButton;

		// Token: 0x04003E6E RID: 15982
		public GameObject backButtonLagrangeDetail;

		// Token: 0x04003E6F RID: 15983
		public TabbedPaneManager lagrangeTabbedPaneManager;

		// Token: 0x04003E70 RID: 15984
		public TabbedPaneController lagrangeOrbitsTab;

		// Token: 0x04003E71 RID: 15985
		public TabbedPaneController lagrangeFleetsTab;

		// Token: 0x04003E72 RID: 15986
		public TabbedPaneController lagrangeCouncilorsTab;

		// Token: 0x04003E73 RID: 15987
		public TabbedPaneController lagrangeStationsTab;

		// Token: 0x04003E74 RID: 15988
		public Button gotoLagrangeParentButton;

		// Token: 0x04003E75 RID: 15989
		public Button gotoLagrangeSecondaryButton;

		// Token: 0x04003E76 RID: 15990
		public Image lagrangeParentIcon;

		// Token: 0x04003E77 RID: 15991
		public Image lagrangeSecondaryIcon;

		// Token: 0x04003E78 RID: 15992
		public TooltipTrigger lagrangeOrbitTooltip;

		// Token: 0x04003E79 RID: 15993
		public TMP_Text lagrange_orbitHeaderName;

		// Token: 0x04003E7A RID: 15994
		public TMP_Text lagrange_orbitHeaderAltitude;

		// Token: 0x04003E7B RID: 15995
		public TooltipTrigger lagrange_orbitHeaderGs;

		// Token: 0x04003E7C RID: 15996
		public TooltipTrigger lagrange_orbitHeaderAMAT;

		// Token: 0x04003E7D RID: 15997
		public TMP_Text lagrange_stationHeaderName;

		// Token: 0x04003E7E RID: 15998
		public TMP_Text lagrange_stationHeaderAltitude;

		// Token: 0x04003E7F RID: 15999
		public TMP_Text lagrange_stationHeaderControlPoints;

		// Token: 0x04003E80 RID: 16000
		public TMP_Text lagrange_councilorHeaderName;

		// Token: 0x04003E81 RID: 16001
		public TMP_Text lagrange_councilorHeaderLocation;

		// Token: 0x04003E82 RID: 16002
		public TMP_Text lp_fleetName;

		// Token: 0x04003E83 RID: 16003
		public TMP_Text lp_fleetAltitudeHeader;

		// Token: 0x04003E84 RID: 16004
		public TMP_Text lp_fleetDVHeader;

		// Token: 0x04003E85 RID: 16005
		public TMP_Text lp_fleetSmallShipsHeader;

		// Token: 0x04003E86 RID: 16006
		public TMP_Text lp_fleetMediumShipsHeader;

		// Token: 0x04003E87 RID: 16007
		public TMP_Text lp_fleetLargeShipsHeader;

		// Token: 0x04003E88 RID: 16008
		public GameObject lp_populationPanel;

		// Token: 0x04003E89 RID: 16009
		public TMP_Text lp_populationValue;

		// Token: 0x04003E8A RID: 16010
		public Image lp_maxTierIcon;

		// Token: 0x04003E8B RID: 16011
		public TooltipTrigger lp_maxTierTip;

		// Token: 0x04003E8C RID: 16012
		public Image lagrangeSolarPotential;

		// Token: 0x04003E8D RID: 16013
		public TooltipTrigger lagrangeSolarTip;

		// Token: 0x04003E8E RID: 16014
		[Header("Cameras")]
		[SerializeField]
		private GameObject selectionCameraInstance;

		// Token: 0x04003E8F RID: 16015
		[SerializeField]
		private GameObject previewPosition;

		// Token: 0x04003E90 RID: 16016
		[SerializeField]
		private GameObject modelInstance;

		// Token: 0x04003E91 RID: 16017
		private Vector3 originalPreviewPosition;

		// Token: 0x04003E92 RID: 16018
		private Vector3 originalPreviewRotation;

		// Token: 0x04003E93 RID: 16019
		private float modelRotationRate;

		// Token: 0x04003E94 RID: 16020
		private Vector3 modelRotationAxis;

		// Token: 0x04003E95 RID: 16021
		private TIGameState infoPanelImageState;

		// Token: 0x04003E96 RID: 16022
		[SerializeField]
		private GameObject assetCameraInstance;

		// Token: 0x04003E97 RID: 16023
		[SerializeField]
		private GameObject assetPosition;

		// Token: 0x04003E98 RID: 16024
		[SerializeField]
		private GameObject assetModelInstance;

		// Token: 0x04003E99 RID: 16025
		private Vector3 originalAssetPreviewPosition;

		// Token: 0x04003E9A RID: 16026
		private Vector3 originalAssetPreviewRotation;

		// Token: 0x04003E9B RID: 16027
		private TIGameState assetPanelImageState;

		// Token: 0x04003E9C RID: 16028
		private List<TISpaceObjectState> previousSpacebodies = new List<TISpaceObjectState>();

		// Token: 0x04003E9D RID: 16029
		private bool myFleetDataDirtyMajor;

		// Token: 0x04003E9E RID: 16030
		private bool myFleetDataDirtyMinor;

		// Token: 0x04003E9F RID: 16031
		private bool enemyFleetDataDirtyMajor;

		// Token: 0x04003EA0 RID: 16032
		private bool enemyFleetDataDirtyMinor;

		// Token: 0x04003EA1 RID: 16033
		private bool spaceBodyDataDirtyMajor;

		// Token: 0x04003EA2 RID: 16034
		private bool spaceBodyDataDirtyMinor;

		// Token: 0x04003EA3 RID: 16035
		private bool habDataDirtyMajor;

		// Token: 0x04003EA4 RID: 16036
		private bool habDataDirtyMinor;

		// Token: 0x04003EA5 RID: 16037
		private bool lagrangeDataDirtyMinor;

		// Token: 0x04003EA6 RID: 16038
		[Header("Debug")]
		public GameObject DebugPanel;

		// Token: 0x04003EA7 RID: 16039
		public TMP_Text DebugText;
	}
}
