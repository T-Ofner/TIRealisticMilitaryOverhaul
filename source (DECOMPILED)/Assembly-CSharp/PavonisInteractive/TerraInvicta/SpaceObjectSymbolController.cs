using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200059C RID: 1436
	public class SpaceObjectSymbolController : MonoBehaviour
	{
		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x060026DA RID: 9946 RVA: 0x000D4364 File Offset: 0x000D2564
		// (set) Token: 0x060026DB RID: 9947 RVA: 0x000D436C File Offset: 0x000D256C
		public bool visible { get; private set; }

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060026DC RID: 9948 RVA: 0x000D4375 File Offset: 0x000D2575
		// (set) Token: 0x060026DD RID: 9949 RVA: 0x000D437D File Offset: 0x000D257D
		public float scaleSize { get; private set; }

		// Token: 0x060026DE RID: 9950 RVA: 0x000D4388 File Offset: 0x000D2588
		public void InitializeSymbol(TISpaceObjectState spaceObject, SpaceObjectController parentController)
		{
			this.SetActivePlayer();
			this.parentSpaceObjectController = parentController;
			this.selectionAnimObject.SetActive(false);
			this.spaceObject = spaceObject;
			this.topSectorPanel.SetActive(false);
			this.topSectorConnector.SetActive(false);
			this.bottomSectorPanel.SetActive(false);
			this.bottomSectorConnector.SetActive(false);
			this.rightSectorPanel.SetActive(false);
			this.leftSectorPanel.SetActive(false);
			this.rightSectorConnector.SetActive(false);
			this.leftSectorConnector.SetActive(false);
			this.habSectorsPanel.SetActive(false);
			this.probeImage.gameObject.SetActive(false);
			this.assaultCarrierIcon.gameObject.SetActive(false);
			this.fleetsPanel.SetActive(false);
			this.councilorsPanel.SetActive(false);
			this.stationsPanel.SetActive(false);
			this.basesPanel.SetActive(false);
			this.habClassificationIconImage.gameObject.SetActive(false);
			this.playerTagImage.gameObject.SetActive(false);
			switch (spaceObject.objectType)
			{
			case SpaceObjectType.Star:
				this.symbolType = SpaceObjectSymbolType.Star;
				base.gameObject.SetActive(false);
				this.primaryCanvas.enabled = false;
				this.primaryCanvasRaycaster.enabled = false;
				this.outline.enabled = false;
				this.buttonImage.enabled = false;
				break;
			case SpaceObjectType.Planet:
			case SpaceObjectType.DwarfPlanet:
			case SpaceObjectType.Asteroid:
			case SpaceObjectType.Comet:
			case SpaceObjectType.PlanetaryMoon:
			case SpaceObjectType.AsteroidalMoon:
				this.symbolType = SpaceObjectSymbolType.SpaceBody;
				this.spaceBody = spaceObject.ref_spaceBody;
				this.outline.enabled = false;
				this.buttonImage.enabled = true;
				break;
			case SpaceObjectType.Fleet:
				this.symbolType = SpaceObjectSymbolType.Fleet;
				this.fleet = spaceObject.ref_fleet;
				if (this.fleet.faction == this.activePlayer)
				{
					this.hoverImage.sprite = GeneralControlsController.redReticle;
				}
				else
				{
					this.hoverImage.sprite = GeneralControlsController.greenReticle;
				}
				this.outline.enabled = true;
				this.buttonImage.enabled = true;
				break;
			case SpaceObjectType.Hab:
				if (spaceObject.ref_hab.IsStation)
				{
					this.symbolType = SpaceObjectSymbolType.Station;
					this.station = spaceObject.ref_hab;
					this.outline.enabled = true;
					this.buttonImage.enabled = true;
				}
				break;
			case SpaceObjectType.LagrangePoint:
				this.symbolType = SpaceObjectSymbolType.LagrangePoint;
				this.lagrangePoint = spaceObject.ref_lagrangePoint;
				this.outline.enabled = false;
				this.buttonImage.enabled = true;
				break;
			default:
				Log.Error("Bad space object type passed to spaceObjectSymbolController:" + spaceObject.displayName, Array.Empty<object>());
				return;
			}
			this.scaleSize = this.GetCanvasScaleSize() / 45f;
			this.SetAllSymbolInformation();
			if (spaceObject.isNaturalSpaceObjectState)
			{
				ViewControl.naturalSpaceSymbolTooltips.Add(this.tooltip);
			}
			this.selectionAnimating = false;
			this.SetSelected(false);
			this.SetListeners();
			if (GameControl.control.skirmishMode)
			{
				base.gameObject.SetActive(false);
			}
			else
			{
				this.SetVisible(this.symbolType == SpaceObjectSymbolType.SpaceBody);
			}
			this.selection = World.Active.GetExistingManager<SpaceObjectSelection>();
			this.UpdateUIScale();
			Loc.SwapFonts(base.gameObject);
			this.initialized = true;
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x000D46CA File Offset: 0x000D28CA
		private void OnDestroy()
		{
			ViewControl.naturalSpaceSymbolTooltips.Remove(this.tooltip);
			this.RemoveListeners();
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x000D46E4 File Offset: 0x000D28E4
		private void OnDisable()
		{
			if (this.initialized && this.selection != null && this.selection.spaceObjectStateSelected == this.spaceObject && this.spaceObject.isSpaceAssetState && !GeneralControlsController.IsCurrentlySelectedGameState(this.spaceObject) && !this.parentSpaceObjectController.modelLink.activeInHierarchy)
			{
				this.selection.SelectObject(this.spaceObject.barycenter.gameObjectLink, false, false);
			}
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x000D4762 File Offset: 0x000D2962
		public void SetVisible(bool displaySymbol)
		{
			this.visible = displaySymbol;
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x000D476C File Offset: 0x000D296C
		public void VisibilityChange()
		{
			switch (this.symbolType)
			{
			case SpaceObjectSymbolType.SpaceBody:
				if (this.visible)
				{
					this.SetAllSymbolInformation();
				}
				if (this.spaceBody.isaMoon)
				{
					GameControl.eventManager.TriggerEvent(new MoonSymbolVisibilityChange(this.spaceBody, this.visible), null, new object[]
					{
						this.spaceBody,
						this.spaceBody.barycenter
					});
					return;
				}
				break;
			case SpaceObjectSymbolType.LagrangePoint:
				if (this.visible)
				{
					this.SetAllSymbolInformation();
				}
				break;
			case SpaceObjectSymbolType.Fleet:
			{
				EventManager eventManager = GameControl.eventManager;
				GameEvent gameEvent = new FleetSymbolVisibilityChange(this.fleet, this.visible);
				string text = null;
				object[] array = new object[4];
				array[0] = this.fleet;
				array[1] = this.fleet.ref_naturalSpaceObject;
				int num = 2;
				Trajectory trajectory = this.fleet.trajectory;
				object obj;
				if (trajectory == null)
				{
					obj = null;
				}
				else
				{
					TIOrbitState originOrbit = trajectory.originOrbit;
					obj = ((originOrbit != null) ? originOrbit.ref_naturalSpaceObject : null);
				}
				array[num] = obj;
				int num2 = 3;
				Trajectory trajectory2 = this.fleet.trajectory;
				object obj2;
				if (trajectory2 == null)
				{
					obj2 = null;
				}
				else
				{
					TIOrbitState destinationOrbit = trajectory2.destinationOrbit;
					obj2 = ((destinationOrbit != null) ? destinationOrbit.ref_naturalSpaceObject : null);
				}
				array[num2] = obj2;
				eventManager.TriggerEvent(gameEvent, text, (from x in array.Distinct<object>()
					where x != null
					select x).ToArray<object>());
				return;
			}
			case SpaceObjectSymbolType.Station:
				if (this.visible)
				{
					this.SetAllSymbolInformation();
				}
				GameControl.eventManager.TriggerEvent(new StationSymbolVisibilityChange(this.station, this.visible), null, new object[]
				{
					this.station,
					this.station.ref_naturalSpaceObject,
					this.station.ref_naturalSpaceObject.barycenter
				});
				return;
			default:
				return;
			}
		}

		// Token: 0x060026E3 RID: 9955 RVA: 0x000D490C File Offset: 0x000D2B0C
		private void SetListeners()
		{
			GameControl.eventManager.AddListener<UIScaleSettingChange>(new EventManager.EventDelegate<UIScaleSettingChange>(this.OnUIScaleChanged), null, null, true, false);
			switch (this.symbolType)
			{
			case SpaceObjectSymbolType.SpaceBody:
				GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.FleetInfoUpdate), null, this.spaceBody, true, false);
				GameControl.eventManager.AddListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.HabInfoUpdate), null, this.spaceBody, true, false);
				GameControl.eventManager.AddListener<SpaceAssetDetected>(new EventManager.EventDelegate<SpaceAssetDetected>(this.AssetInfoUpdate), null, this.spaceBody, true, false);
				GameControl.eventManager.AddListener<StationSymbolVisibilityChange>(new EventManager.EventDelegate<StationSymbolVisibilityChange>(this.HabInfoUpdate), null, this.spaceBody, true, false);
				GameControl.eventManager.AddListener<FleetSymbolVisibilityChange>(new EventManager.EventDelegate<FleetSymbolVisibilityChange>(this.FleetInfoUpdate), null, this.spaceBody, true, false);
				GameControl.eventManager.AddListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.FleetInfoUpdate), null, this.spaceBody, true, false);
				GameControl.eventManager.AddListener<SpaceBodyTagChanged>(new EventManager.EventDelegate<SpaceBodyTagChanged>(this.SetPlayerTagIcon), null, this.spaceBody, true, false);
				GameControl.eventManager.AddListener<ResetShowAllColonizedNames>(new EventManager.EventDelegate<ResetShowAllColonizedNames>(this.SetShowName), null, null, true, false);
				GameControl.eventManager.AddListener<HabDestroyed>(new EventManager.EventDelegate<HabDestroyed>(this.OnHabDestroyed), null, this.spaceBody, true, false);
				if (this.spaceBody.habSites.Length != 0)
				{
					GameControl.eventManager.AddListener<ProspectingBody>(new EventManager.EventDelegate<ProspectingBody>(this.SetProspectedStatusIcon), null, this.spaceBody, true, false);
					GameControl.eventManager.AddListener<SpaceBodyProspected>(new EventManager.EventDelegate<SpaceBodyProspected>(this.SetProspectedStatusIcon), null, this.spaceBody, true, false);
					GameControl.eventManager.AddListener<FactionExplorationRangeChanged>(new EventManager.EventDelegate<FactionExplorationRangeChanged>(this.SetProspectedStatusIcon), null, this.spaceBody, true, false);
					GameControl.eventManager.AddListener<ResetProspectSymbols>(new EventManager.EventDelegate<ResetProspectSymbols>(this.SetProspectedStatusIcon), null, null, true, false);
				}
				if (this.spaceBody.isaMoon || this.spaceBody.naturalSatellites.Count > 0)
				{
					GameControl.eventManager.AddListener<MoonSymbolVisibilityChange>(new EventManager.EventDelegate<MoonSymbolVisibilityChange>(this.SpaceBodyInfoUpdate), null, this.spaceBody, true, false);
					return;
				}
				break;
			case SpaceObjectSymbolType.LagrangePoint:
				GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.FleetInfoUpdate), null, this.lagrangePoint, true, false);
				GameControl.eventManager.AddListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.HabInfoUpdate), null, this.station, true, false);
				GameControl.eventManager.AddListener<SpaceAssetDetected>(new EventManager.EventDelegate<SpaceAssetDetected>(this.AssetInfoUpdate), null, this.lagrangePoint, true, false);
				GameControl.eventManager.AddListener<FleetSymbolVisibilityChange>(new EventManager.EventDelegate<FleetSymbolVisibilityChange>(this.FleetInfoUpdate), null, this.lagrangePoint, true, false);
				GameControl.eventManager.AddListener<StationSymbolVisibilityChange>(new EventManager.EventDelegate<StationSymbolVisibilityChange>(this.HabInfoUpdate), null, this.lagrangePoint, true, false);
				GameControl.eventManager.AddListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.FleetInfoUpdate), null, this.lagrangePoint, true, false);
				GameControl.eventManager.AddListener<HabDestroyed>(new EventManager.EventDelegate<HabDestroyed>(this.OnHabDestroyed), null, this.lagrangePoint, true, false);
				return;
			case SpaceObjectSymbolType.Fleet:
				GameControl.eventManager.AddListener<ShipsAddedToFleet>(new EventManager.EventDelegate<ShipsAddedToFleet>(this.FleetInfoUpdate), null, this.fleet, true, false);
				GameControl.eventManager.AddListener<ShipsRemovedFromFleet>(new EventManager.EventDelegate<ShipsRemovedFromFleet>(this.FleetInfoUpdate), null, this.fleet, true, false);
				GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.FleetInfoUpdate), null, this.fleet, true, false);
				GameControl.eventManager.AddListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.FleetInfoUpdate), null, this.fleet, true, false);
				GameControl.eventManager.AddListener<SpaceAssetDetected>(new EventManager.EventDelegate<SpaceAssetDetected>(this.AssetInfoUpdate), null, this.fleet, true, false);
				GameControl.eventManager.AddListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.FleetInfoUpdate), null, this.fleet, true, false);
				return;
			case SpaceObjectSymbolType.Station:
				GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.FleetInfoUpdate), null, this.station, true, false);
				GameControl.eventManager.AddListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.FleetInfoUpdate), null, this.station, true, false);
				GameControl.eventManager.AddListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.HabInfoUpdate), null, this.station, true, false);
				GameControl.eventManager.AddListener<SpaceAssetDetected>(new EventManager.EventDelegate<SpaceAssetDetected>(this.AssetInfoUpdate), null, this.station, true, false);
				GameControl.eventManager.AddListener<HabDestroyed>(new EventManager.EventDelegate<HabDestroyed>(this.OnHabDestroyed), null, this.station, true, false);
				GameControl.eventManager.AddListener<HabSymbolAssigned>(new EventManager.EventDelegate<HabSymbolAssigned>(this.HabInfoUpdate), null, this.station, true, false);
				break;
			default:
				return;
			}
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x000D4D7C File Offset: 0x000D2F7C
		private void RemoveListeners()
		{
			GameControl.eventManager.RemoveListener<UIScaleSettingChange>(new EventManager.EventDelegate<UIScaleSettingChange>(this.OnUIScaleChanged), null);
			switch (this.symbolType)
			{
			case SpaceObjectSymbolType.SpaceBody:
				GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.HabInfoUpdate), null);
				GameControl.eventManager.RemoveListener<SpaceAssetDetected>(new EventManager.EventDelegate<SpaceAssetDetected>(this.AssetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<StationSymbolVisibilityChange>(new EventManager.EventDelegate<StationSymbolVisibilityChange>(this.HabInfoUpdate), null);
				GameControl.eventManager.RemoveListener<FleetSymbolVisibilityChange>(new EventManager.EventDelegate<FleetSymbolVisibilityChange>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<SpaceBodyTagChanged>(new EventManager.EventDelegate<SpaceBodyTagChanged>(this.SetPlayerTagIcon), null);
				GameControl.eventManager.RemoveListener<ResetShowAllColonizedNames>(new EventManager.EventDelegate<ResetShowAllColonizedNames>(this.SetShowName), null);
				if (this.spaceBody.habSites.Length != 0)
				{
					GameControl.eventManager.RemoveListener<FactionExplorationRangeChanged>(new EventManager.EventDelegate<FactionExplorationRangeChanged>(this.SetProspectedStatusIcon), null);
					GameControl.eventManager.RemoveListener<ProspectingBody>(new EventManager.EventDelegate<ProspectingBody>(this.SetProspectedStatusIcon), null);
					GameControl.eventManager.RemoveListener<SpaceBodyProspected>(new EventManager.EventDelegate<SpaceBodyProspected>(this.SetProspectedStatusIcon), null);
					GameControl.eventManager.RemoveListener<ResetProspectSymbols>(new EventManager.EventDelegate<ResetProspectSymbols>(this.SetProspectedStatusIcon), null);
				}
				if (this.spaceBody.isaMoon || this.spaceBody.naturalSatellites.Count > 0)
				{
					GameControl.eventManager.RemoveListener<MoonSymbolVisibilityChange>(new EventManager.EventDelegate<MoonSymbolVisibilityChange>(this.SpaceBodyInfoUpdate), null);
					return;
				}
				break;
			case SpaceObjectSymbolType.LagrangePoint:
				GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.HabInfoUpdate), null);
				GameControl.eventManager.RemoveListener<SpaceAssetDetected>(new EventManager.EventDelegate<SpaceAssetDetected>(this.AssetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<FleetSymbolVisibilityChange>(new EventManager.EventDelegate<FleetSymbolVisibilityChange>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<StationSymbolVisibilityChange>(new EventManager.EventDelegate<StationSymbolVisibilityChange>(this.HabInfoUpdate), null);
				GameControl.eventManager.RemoveListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.FleetInfoUpdate), null);
				return;
			case SpaceObjectSymbolType.Fleet:
				GameControl.eventManager.RemoveListener<ShipsAddedToFleet>(new EventManager.EventDelegate<ShipsAddedToFleet>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<ShipsRemovedFromFleet>(new EventManager.EventDelegate<ShipsRemovedFromFleet>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<SpaceAssetDetected>(new EventManager.EventDelegate<SpaceAssetDetected>(this.AssetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.FleetInfoUpdate), null);
				return;
			case SpaceObjectSymbolType.Station:
				GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.HabInfoUpdate), null);
				GameControl.eventManager.RemoveListener<SpaceAssetDetected>(new EventManager.EventDelegate<SpaceAssetDetected>(this.AssetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<FleetSymbolVisibilityChange>(new EventManager.EventDelegate<FleetSymbolVisibilityChange>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<HabDestroyed>(new EventManager.EventDelegate<HabDestroyed>(this.OnHabDestroyed), null);
				GameControl.eventManager.RemoveListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.FleetInfoUpdate), null);
				GameControl.eventManager.RemoveListener<HabSymbolAssigned>(new EventManager.EventDelegate<HabSymbolAssigned>(this.HabInfoUpdate), null);
				break;
			default:
				return;
			}
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x000D50D4 File Offset: 0x000D32D4
		public bool ShouldShowDisplayName()
		{
			switch (this.symbolType)
			{
			case SpaceObjectSymbolType.SpaceBody:
				if (this.spaceBody.mass_kg >= 3E+19)
				{
					return true;
				}
				if (GameControl.solarSystem.showAllColonizedNames)
				{
					return this.anyVisibleBases(this.spaceBody) || this.anyVisibleStations(this.spaceBody);
				}
				return this.spaceBody.habs.Any<TIHabState>((TIHabState x) => x.faction == this.activePlayer);
			case SpaceObjectSymbolType.Fleet:
				return true;
			}
			return false;
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x000D5164 File Offset: 0x000D3364
		public void ShowDisplayName()
		{
			if (this.symbolType == SpaceObjectSymbolType.Fleet)
			{
				if (this.fleet.dockedAtStation)
				{
					int num = this.fleet.ref_hab.dockedFleets.IndexOf(this.fleet) + 1;
					this.objectName.transform.localPosition = new Vector3(0f, (float)(-64 + num * -32), 0f);
				}
				else
				{
					this.objectName.transform.localPosition = new Vector3(0f, -64f, 0f);
				}
			}
			this.objectName.SetText(this.spaceObject.GetDisplayName(this.activePlayer));
			this.objectName.enabled = true;
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x000D521A File Offset: 0x000D341A
		public void HideDisplayName()
		{
			this.objectName.enabled = false;
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x000D5228 File Offset: 0x000D3428
		public void SetDisplayName()
		{
			if (this.ShouldShowDisplayName())
			{
				this.ShowDisplayName();
				return;
			}
			this.HideDisplayName();
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x000D5240 File Offset: 0x000D3440
		public void SetHoverImage()
		{
			SpaceObjectSymbolType spaceObjectSymbolType = this.symbolType;
			if (spaceObjectSymbolType == SpaceObjectSymbolType.Fleet)
			{
				this.hoverImage.sprite = ((this.fleet.faction == this.activePlayer) ? GeneralControlsController.greenReticle : GeneralControlsController.redReticle);
				return;
			}
			if (spaceObjectSymbolType != SpaceObjectSymbolType.Station)
			{
				this.hoverImage.sprite = GeneralControlsController.cyanReticle;
				return;
			}
			this.hoverImage.sprite = ((this.station.faction == this.activePlayer) ? GeneralControlsController.greenReticle : GeneralControlsController.redReticle);
		}

		// Token: 0x060026EA RID: 9962 RVA: 0x000D52CE File Offset: 0x000D34CE
		private bool anyVisibleBases(TISpaceBodyState spaceBody)
		{
			return spaceBody.surfaceBases.Any<TIHabState>((TIHabState x) => x.VisibleToFaction(this.activePlayer));
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x000D52E7 File Offset: 0x000D34E7
		private bool anyVisibleStations(TINaturalSpaceObjectState naturalSpaceSpaceobject)
		{
			return naturalSpaceSpaceobject.stationsInOrbit.Any<TIHabState>((TIHabState x) => x.VisibleToFaction(this.activePlayer));
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x000D5300 File Offset: 0x000D3500
		private IEnumerable<TICouncilorState> visibleCouncilors(TISpaceFleetState fleet)
		{
			return fleet.CouncilorsPresentAndKnownToFaction(this.activePlayer);
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x000D530E File Offset: 0x000D350E
		private IEnumerable<TICouncilorState> visibleCouncilors(TIHabState hab)
		{
			return hab.CouncilorsPresentAndKnownToFaction(this.activePlayer, false, null);
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x000D5320 File Offset: 0x000D3520
		private bool ShouldShowSymbol()
		{
			switch (this.symbolType)
			{
			case SpaceObjectSymbolType.Star:
				return false;
			case SpaceObjectSymbolType.Fleet:
				return this.fleet.VisibleToFaction(this.activePlayer);
			case SpaceObjectSymbolType.Station:
				return this.station.VisibleToFaction(this.activePlayer);
			}
			return true;
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x000D5377 File Offset: 0x000D3577
		public void SetActivePlayer()
		{
			this.activePlayer = GameControl.control.activePlayer;
			this.SetAllSymbolInformation();
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x000D538F File Offset: 0x000D358F
		private void SetPrimaryImage()
		{
			this.buttonImage.sprite = this.spaceObject.icon;
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x000D53A8 File Offset: 0x000D35A8
		private void SetTooltip()
		{
			SpaceObjectSymbolType spaceObjectSymbolType = this.symbolType;
			if (spaceObjectSymbolType - SpaceObjectSymbolType.SpaceBody <= 1)
			{
				this.tooltip.SetDelegate("BodyText", () => this.spaceObject.ref_naturalSpaceObject.SummaryTooltip(this.activePlayer));
				return;
			}
			if (spaceObjectSymbolType == SpaceObjectSymbolType.Fleet)
			{
				this.tooltip.SetDelegate("BodyText", () => this.spaceObject.ref_fleet.FleetQuickDescription(this.activePlayer));
				return;
			}
			this.tooltip.SetDelegate("BodyText", () => this.spaceObject.GetDisplayName(this.activePlayer));
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x000D541C File Offset: 0x000D361C
		private void SetAllSymbolInformation()
		{
			if (!this.ShouldShowSymbol())
			{
				if (this.primaryCanvas != null)
				{
					this.primaryCanvas.enabled = false;
					this.primaryCanvasRaycaster.enabled = false;
				}
				return;
			}
			this.primaryCanvas.enabled = true;
			this.primaryCanvasRaycaster.enabled = true;
			this.SetDisplayName();
			this.SetPrimaryImage();
			this.SetHoverImage();
			this.SetTooltip();
			switch (this.symbolType)
			{
			case SpaceObjectSymbolType.SpaceBody:
				this.UpdateFleetsWithinObjectBounds();
				this.UpdateHabsWithinObjectBounds();
				this.UpdateCouncilorsWithinObjectBounds();
				this.SetProspectedStatusIcon();
				this.SetPlayerTagIcon();
				return;
			case SpaceObjectSymbolType.LagrangePoint:
				this.UpdateFleetsWithinObjectBounds();
				this.UpdateHabsWithinObjectBounds();
				this.UpdateCouncilorsWithinObjectBounds();
				return;
			case SpaceObjectSymbolType.Fleet:
				this.UpdateCouncilorsWithinObjectBounds();
				this.UpdateAssaultCarrierIcon();
				return;
			case SpaceObjectSymbolType.Station:
				this.HabInfoUpdate(this.station);
				this.UpdateFleetsWithinObjectBounds();
				this.UpdateCouncilorsWithinObjectBounds();
				return;
			default:
				return;
			}
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x000D5504 File Offset: 0x000D3704
		private void AssetInfoUpdate(SpaceAssetDetected e)
		{
			if (e.faction == this.activePlayer)
			{
				if (e.asset.isSpaceFleetState)
				{
					this.FleetInfoUpdate(e.asset.ref_fleet);
					return;
				}
				if (e.asset.isHabState)
				{
					this.HabInfoUpdate(e.asset.ref_hab);
				}
			}
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x000D5561 File Offset: 0x000D3761
		private void FleetInfoUpdate(FleetArrivesAtDestination e)
		{
			this.FleetInfoUpdate(e.fleet);
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x000D556F File Offset: 0x000D376F
		private void FleetInfoUpdate(ShipsAddedToFleet e)
		{
			this.FleetInfoUpdate(e.fleet);
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x000D557D File Offset: 0x000D377D
		private void FleetInfoUpdate(ShipsRemovedFromFleet e)
		{
			this.FleetInfoUpdate(e.fleet);
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x000D558B File Offset: 0x000D378B
		private void FleetInfoUpdate(FleetSymbolVisibilityChange e)
		{
			this.FleetInfoUpdate(e.fleet);
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x000D5599 File Offset: 0x000D3799
		private void FleetInfoUpdate(FleetCoreStatusChange e)
		{
			this.FleetInfoUpdate(e.fleet);
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x000D55A7 File Offset: 0x000D37A7
		private void FleetInfoUpdate(FleetUndocks e)
		{
			this.FleetInfoUpdate(e.fleet);
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x000D55B8 File Offset: 0x000D37B8
		private void FleetInfoUpdate(TISpaceFleetState updatedFleet)
		{
			switch (this.symbolType)
			{
			case SpaceObjectSymbolType.SpaceBody:
				this.UpdateFleetsWithinObjectBounds();
				return;
			case SpaceObjectSymbolType.LagrangePoint:
				this.UpdateFleetsWithinObjectBounds();
				return;
			case SpaceObjectSymbolType.Fleet:
				this.SetAllSymbolInformation();
				return;
			case SpaceObjectSymbolType.Station:
				this.UpdateFleetsWithinObjectBounds();
				return;
			default:
				return;
			}
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x000D5600 File Offset: 0x000D3800
		private void CouncilorInfoUpdate()
		{
			switch (this.symbolType)
			{
			case SpaceObjectSymbolType.SpaceBody:
				if (!this.spaceBody.isEarth)
				{
					this.UpdateCouncilorsWithinObjectBounds();
					return;
				}
				break;
			case SpaceObjectSymbolType.LagrangePoint:
				this.UpdateCouncilorsWithinObjectBounds();
				return;
			case SpaceObjectSymbolType.Fleet:
				this.UpdateCouncilorsWithinObjectBounds();
				return;
			case SpaceObjectSymbolType.Station:
				this.UpdateCouncilorsWithinObjectBounds();
				break;
			default:
				return;
			}
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x000D5655 File Offset: 0x000D3855
		private void SpaceBodyInfoUpdate(MoonSymbolVisibilityChange e)
		{
			this.SetAllSymbolInformation();
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x000D565D File Offset: 0x000D385D
		private void HabInfoUpdate(SectorAssignedToFaction e)
		{
			this.HabInfoUpdate(e.sector.hab);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x000D5670 File Offset: 0x000D3870
		private void HabInfoUpdate(HabSymbolAssigned e)
		{
			this.HabInfoUpdate(e.hab);
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x000D567E File Offset: 0x000D387E
		private void HabInfoUpdate(StationSymbolVisibilityChange e)
		{
			this.HabInfoUpdate(e.hab);
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x000D568C File Offset: 0x000D388C
		private void OnHabDestroyed(HabDestroyed e)
		{
			this.SetAllSymbolInformation();
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x000D5694 File Offset: 0x000D3894
		private void HabInfoUpdate(TIHabState updatedHab)
		{
			switch (this.symbolType)
			{
			case SpaceObjectSymbolType.SpaceBody:
			case SpaceObjectSymbolType.LagrangePoint:
				this.UpdateHabsWithinObjectBounds();
				return;
			case SpaceObjectSymbolType.Fleet:
				break;
			case SpaceObjectSymbolType.Station:
				if (this.station == updatedHab)
				{
					this.SetStationSymbol();
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x000D56DC File Offset: 0x000D38DC
		private void SetStationSymbol()
		{
			this.habSectorsPanel.SetActive(true);
			switch (this.station.tier)
			{
			case 1:
				this.topSectorPanel.SetActive(false);
				this.topSectorConnector.SetActive(false);
				this.bottomSectorPanel.SetActive(false);
				this.bottomSectorConnector.SetActive(false);
				this.rightSectorPanel.SetActive(false);
				this.leftSectorPanel.SetActive(false);
				this.rightSectorConnector.SetActive(false);
				this.leftSectorConnector.SetActive(false);
				break;
			case 2:
				this.topSectorPanel.SetActive(false);
				this.topSectorConnector.SetActive(false);
				this.bottomSectorPanel.SetActive(false);
				this.bottomSectorConnector.SetActive(false);
				this.rightSectorPanel.SetActive(true);
				this.leftSectorPanel.SetActive(true);
				this.rightSectorConnector.SetActive(true);
				this.leftSectorConnector.SetActive(true);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.station.sectors[2].faction.template.habSectorIcon, this.rightSectorImage);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.station.sectors[4].faction.template.habSectorIcon, this.leftSectorImage);
				break;
			case 3:
				this.topSectorPanel.SetActive(true);
				this.topSectorConnector.SetActive(true);
				this.bottomSectorPanel.SetActive(true);
				this.bottomSectorConnector.SetActive(true);
				this.rightSectorPanel.SetActive(true);
				this.leftSectorPanel.SetActive(true);
				this.rightSectorConnector.SetActive(true);
				this.leftSectorConnector.SetActive(true);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.station.sectors[4].faction.template.habSectorIcon, this.leftSectorImage);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.station.sectors[3].faction.template.habSectorIcon, this.bottomSectorImage);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.station.sectors[2].faction.template.habSectorIcon, this.rightSectorImage);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.station.sectors[1].faction.template.habSectorIcon, this.topSectorImage);
				break;
			}
			if (!string.IsNullOrEmpty(this.station.customHabIconResource))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(this.station.customHabIconResource, this.habClassificationIconImage);
				this.habClassificationIconImage.gameObject.SetActive(true);
			}
			else
			{
				this.habClassificationIconImage.gameObject.SetActive(false);
			}
			this.UpdateCouncilorsWithinObjectBounds();
			this.UpdateFleetsWithinObjectBounds();
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x000D59C0 File Offset: 0x000D3BC0
		public void OnSectorClicked(int sectorValue)
		{
			SoundEffectController.PlaySelectSound(this.station.sectors[sectorValue]);
			if (GeneralControlsController.CurrentlyTargetingStateType(typeof(TISectorState)))
			{
				GameControl.eventManager.TriggerEvent(new SectorSelectedEvent(this.station.sectors[sectorValue]), null, new object[] { this.station.sectors[sectorValue] });
				return;
			}
			TIUtilities.GotoGameState(this.station, true, true, true, true, false, -1f);
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x000D5A48 File Offset: 0x000D3C48
		private void UpdateFleetsWithinObjectBounds()
		{
			if (SpaceObjectSymbolController.fleetCache != TIFrameCounter.FrameCount)
			{
				SpaceObjectSymbolController._activePlayerKnownFleets = this.activePlayer.KnownFleets;
				SpaceObjectSymbolController.fleetCache = TIFrameCounter.FrameCount;
			}
			List<TIFactionState> list = new List<TIFactionState>();
			foreach (TISpaceFleetState tispaceFleetState in SpaceObjectSymbolController._activePlayerKnownFleets)
			{
				if (!list.Contains(tispaceFleetState.faction) && TIGameState.Valid(tispaceFleetState))
				{
					SpaceObjectController controller = tispaceFleetState.controller;
					if (controller != null && !controller.symbolController.visible)
					{
						if (tispaceFleetState.barycenter == this.spaceObject)
						{
							list.Add(tispaceFleetState.faction);
						}
						else if (tispaceFleetState.barycenter.isaMoon && tispaceFleetState.barycenter.barycenter == this.spaceObject && tispaceFleetState.barycenter.controller != null && !tispaceFleetState.barycenter.controller.symbolController.visible)
						{
							list.Add(tispaceFleetState.faction);
						}
						else if (tispaceFleetState.inTransfer)
						{
							TIOrbitState originOrbit = tispaceFleetState.trajectory.originOrbit;
							TIGameState tigameState;
							if (originOrbit == null)
							{
								tigameState = null;
							}
							else
							{
								TINaturalSpaceObjectState barycenter = originOrbit.barycenter;
								tigameState = ((barycenter != null) ? barycenter.GetSunOrbitingRelatedObject : null);
							}
							if (!(tigameState == this.spaceObject.GetSunOrbitingRelatedObject))
							{
								TISpaceGameState destination = tispaceFleetState.trajectory.destination;
								TIGameState tigameState2;
								if (destination == null)
								{
									tigameState2 = null;
								}
								else
								{
									TINaturalSpaceObjectState barycenter2 = destination.barycenter;
									tigameState2 = ((barycenter2 != null) ? barycenter2.GetSunOrbitingRelatedObject : null);
								}
								if (!(tigameState2 == this.spaceObject.GetSunOrbitingRelatedObject))
								{
									continue;
								}
							}
							if (tispaceFleetState.InSphereOfInfluence(this.spaceObject))
							{
								list.Add(tispaceFleetState.faction);
							}
						}
					}
				}
			}
			if (list.Count == 0)
			{
				this.fleetsPanel.SetActive(false);
				return;
			}
			list.Sort((TIFactionState a, TIFactionState b) => a.ID.CompareTo(b.ID));
			this.fleetsPanel.SetActive(true);
			this.fleetsList.SetListSize<SpaceObjectSymbolMarkerPanelGridItemController>(list.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator2 = this.fleetsList.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (SpaceObjectSymbolController.<>o__95.<>p__0 == null)
					{
						SpaceObjectSymbolController.<>o__95.<>p__0 = CallSite<Func<CallSite, object, SpaceObjectSymbolMarkerPanelGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(SpaceObjectSymbolMarkerPanelGridItemController), typeof(SpaceObjectSymbolController)));
					}
					SpaceObjectSymbolController.<>o__95.<>p__0.Target(SpaceObjectSymbolController.<>o__95.<>p__0, enumerator2.Current).UpdateFleetGridItem(list[num++]);
				}
			}
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x000D5D18 File Offset: 0x000D3F18
		private void UpdateCouncilorsWithinObjectBounds()
		{
			if (new List<TICouncilorState>().Count == 0)
			{
				this.councilorsPanel.SetActive(false);
				return;
			}
			this.councilorsPanel.SetActive(true);
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x000D5D40 File Offset: 0x000D3F40
		private void UpdateHabsWithinObjectBounds()
		{
			List<TIHabState> list = new List<TIHabState>(this.spaceObject.ref_naturalSpaceObject.habsInSystem);
			if (list.Count > 0)
			{
				switch (this.symbolType)
				{
				case SpaceObjectSymbolType.Star:
				case SpaceObjectSymbolType.LagrangePoint:
					list = list.Intersect<TIHabState>(this.activePlayer.KnownStations).ToList<TIHabState>();
					break;
				case SpaceObjectSymbolType.SpaceBody:
					list = list.Intersect<TIHabState>(this.activePlayer.KnownHabs).ToList<TIHabState>();
					break;
				}
			}
			List<TIFactionState> list2 = new List<TIFactionState>();
			List<TIFactionState> list3 = new List<TIFactionState>();
			foreach (TIHabState tihabState in list)
			{
				if (tihabState.barycenter == this.spaceObject || (tihabState.barycenter.isaMoon && tihabState.barycenter.barycenter == this.spaceObject && tihabState.barycenter.controller != null && !tihabState.barycenter.controller.symbolController.visible))
				{
					if (tihabState.IsStation)
					{
						list2.AddRange(tihabState.ref_factions);
					}
					else
					{
						list3.AddRange(tihabState.ref_factions);
					}
				}
			}
			if (list2.Count == 0)
			{
				this.stationsPanel.SetActive(false);
			}
			else
			{
				list2 = list2.Distinct<TIFactionState>().ToList<TIFactionState>();
				this.stationsPanel.SetActive(true);
				this.stationsList.SetListSize<SpaceObjectSymbolMarkerPanelGridItemController>(list2.Count, false, false);
				int num = 0;
				using (IEnumerator<object> enumerator2 = this.stationsList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (SpaceObjectSymbolController.<>o__97.<>p__0 == null)
						{
							SpaceObjectSymbolController.<>o__97.<>p__0 = CallSite<Func<CallSite, object, SpaceObjectSymbolMarkerPanelGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(SpaceObjectSymbolMarkerPanelGridItemController), typeof(SpaceObjectSymbolController)));
						}
						SpaceObjectSymbolController.<>o__97.<>p__0.Target(SpaceObjectSymbolController.<>o__97.<>p__0, enumerator2.Current).UpdateStationGridItem(list2[num++]);
					}
				}
			}
			if (list3.Count == 0)
			{
				this.basesPanel.SetActive(false);
				return;
			}
			list3 = list3.Distinct<TIFactionState>().ToList<TIFactionState>();
			this.basesPanel.SetActive(true);
			this.basesList.SetListSize<SpaceObjectSymbolMarkerPanelGridItemController>(list3.Count, false, false);
			int num2 = 0;
			using (IEnumerator<object> enumerator2 = this.basesList.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (SpaceObjectSymbolController.<>o__97.<>p__1 == null)
					{
						SpaceObjectSymbolController.<>o__97.<>p__1 = CallSite<Func<CallSite, object, SpaceObjectSymbolMarkerPanelGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(SpaceObjectSymbolMarkerPanelGridItemController), typeof(SpaceObjectSymbolController)));
					}
					SpaceObjectSymbolController.<>o__97.<>p__1.Target(SpaceObjectSymbolController.<>o__97.<>p__1, enumerator2.Current).UpdateBaseGridItem(list3[num2++]);
				}
			}
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x000D6034 File Offset: 0x000D4234
		public void SetSelected(bool selected)
		{
			if (selected)
			{
				SpaceObjectType objectType = this.spaceObject.objectType;
				int num;
				if (objectType - SpaceObjectType.Fleet <= 1)
				{
					num = ((this.spaceObject.ref_spaceAsset.faction == this.activePlayer) ? 0 : 1);
				}
				else
				{
					num = 2;
				}
				this.AssignAnimationToHighlightSprite(num);
				this.StartHighlightAnimation();
				return;
			}
			this.StopHighlightAnimation();
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x000D6090 File Offset: 0x000D4290
		public void AssignAnimationToHighlightSprite(int animationValue)
		{
			Sprite sprite;
			RuntimeAnimatorController runtimeAnimatorController;
			switch (animationValue)
			{
			case 0:
				sprite = Resources.Load<Sprite>("Square Reticle/GreenSquare/GreenSquareReticleSS");
				runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Square Reticle/GreenSquare/GreenAnimator");
				this.selectionAnimatorController = runtimeAnimatorController;
				this.selectionRenderer.sprite = sprite;
				goto IL_0093;
			case 1:
				sprite = Resources.Load<Sprite>("Square Reticle/RedSquare/RedSquareReticleSS");
				runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Square Reticle/RedSquare/RedAnimator");
				this.selectionAnimatorController = runtimeAnimatorController;
				this.selectionRenderer.sprite = sprite;
				goto IL_0093;
			}
			sprite = Resources.Load<Sprite>("Square Reticle/CyanSquare/CyanSquareReticleSS");
			runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Square Reticle/CyanSquare/CyanAnimator");
			this.selectionAnimatorController = runtimeAnimatorController;
			this.selectionRenderer.sprite = sprite;
			IL_0093:
			this.selectionAnim.runtimeAnimatorController = runtimeAnimatorController;
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x000D613C File Offset: 0x000D433C
		public void StartHighlightAnimation()
		{
			this.StopHighlightAnimation();
			this.selectionAnimObject.SetActive(true);
			this.selectionAnimating = true;
			if (this.selectionAnim.isActiveAndEnabled)
			{
				this.selectionAnim.ResetTrigger("Exit");
				this.selectionAnim.SetTrigger("Active");
			}
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x000D6190 File Offset: 0x000D4390
		public void StopHighlightAnimation()
		{
			if (this.selectionAnimating)
			{
				if (this.selectionAnim.isActiveAndEnabled)
				{
					this.selectionAnim.SetTrigger("Exit");
					this.selectionAnim.ResetTrigger("Active");
				}
				this.selectionAnimObject.SetActive(false);
				this.selectionAnimating = false;
			}
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x000D61E5 File Offset: 0x000D43E5
		public void SetButtonTexture(Sprite newTexture)
		{
			if (newTexture != null)
			{
				this.buttonImage.sprite = newTexture;
			}
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x000D61FC File Offset: 0x000D43FC
		private float GetCanvasScaleSize()
		{
			switch (this.symbolType)
			{
			case SpaceObjectSymbolType.Star:
			case SpaceObjectSymbolType.SpaceBody:
				if (this.spaceObject.mass_kg >= 5E+26)
				{
					return 55f;
				}
				if (this.spaceObject.mass_kg >= 1E+25)
				{
					return 50f;
				}
				if (this.spaceObject.mass_kg >= 5E+23)
				{
					return 45f;
				}
				if (this.spaceObject.mass_kg >= 1E+22)
				{
					return 40f;
				}
				if (this.spaceObject.mass_kg >= 5E+20)
				{
					return 35f;
				}
				if (this.spaceObject.mass_kg >= 1E+19)
				{
					return 30f;
				}
				if (this.spaceObject.mass_kg >= 50000000000000000.0)
				{
					return 25f;
				}
				return 20f;
			case SpaceObjectSymbolType.LagrangePoint:
				return 25f;
			case SpaceObjectSymbolType.Fleet:
				return 45f;
			case SpaceObjectSymbolType.Station:
				return 45f;
			default:
				return 30f;
			}
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x000D6310 File Offset: 0x000D4510
		private void OnUIScaleChanged(UIScaleSettingChange e)
		{
			this.UpdateUIScale();
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x000D6318 File Offset: 0x000D4518
		private void UpdateUIScale()
		{
			float num = 24f;
			num *= TIUtilities.UIScaleFactor();
			this.objectName.fontSize = num;
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x000D633F File Offset: 0x000D453F
		private void OnFireMissionOrderReceived(FireMissionOrder e)
		{
			if (this.fleet.ships.Contains(e.ship))
			{
				bool activeInHierarchy = base.gameObject.activeInHierarchy;
			}
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x000D6365 File Offset: 0x000D4565
		private void SetProspectedStatusIcon(FactionExplorationRangeChanged e)
		{
			this.SetProspectedStatusIcon();
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x000D636D File Offset: 0x000D456D
		private void SetProspectedStatusIcon(ProspectingBody e)
		{
			this.SetProspectedStatusIcon();
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x000D6375 File Offset: 0x000D4575
		private void SetProspectedStatusIcon(SpaceBodyProspected e)
		{
			this.SetProspectedStatusIcon();
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x000D637D File Offset: 0x000D457D
		private void SetProspectedStatusIcon(ResetProspectSymbols e)
		{
			this.SetProspectedStatusIcon();
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x000D6385 File Offset: 0x000D4585
		private void SetShowName(ResetShowAllColonizedNames e)
		{
			if (this.ShouldShowSymbol())
			{
				this.SetDisplayName();
			}
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x000D6395 File Offset: 0x000D4595
		private void SetPlayerTagIcon(SpaceBodyTagChanged e)
		{
			this.SetPlayerTagIcon();
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x000D63A0 File Offset: 0x000D45A0
		private void SetPlayerTagIcon()
		{
			switch (this.spaceBody.playerTag)
			{
			case PlayerTag.Red:
				this.playerTagImage.gameObject.SetActive(true);
				this.playerTagImage.color = SpaceObjectSymbolController.PlanetTagRed;
				return;
			case PlayerTag.Green:
				this.playerTagImage.gameObject.SetActive(true);
				this.playerTagImage.color = SpaceObjectSymbolController.PlanetTagGreen;
				return;
			}
			this.playerTagImage.gameObject.SetActive(false);
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x000D6424 File Offset: 0x000D4624
		private void SetProspectedStatusIcon()
		{
			if (!GameControl.solarSystem.showProspectData || this.spaceBody.habSites.Length == 0 || !this.spaceBody.surfaceBases.None<TIHabState>((TIHabState x) => x.faction == this.activePlayer))
			{
				this.probeImage.gameObject.SetActive(false);
				return;
			}
			if (this.activePlayer.Prospected(this.spaceBody))
			{
				this.probeImage.gameObject.SetActive(true);
				this.probeImage.sprite = AssetCacheManager.prospectedIcon;
				return;
			}
			if (this.activePlayer.ProspectorEnRoute(this.spaceBody))
			{
				this.probeImage.gameObject.SetActive(true);
				this.probeImage.sprite = AssetCacheManager.prospectingUnderway;
				return;
			}
			if (this.activePlayer.CanExplore(this.spaceBody))
			{
				this.probeImage.gameObject.SetActive(true);
				this.probeImage.sprite = AssetCacheManager.notProspectedHabSiteIcon;
				return;
			}
			this.probeImage.gameObject.SetActive(false);
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x000D6534 File Offset: 0x000D4734
		private void UpdateAssaultCarrierIcon()
		{
			if (this.fleet.IsAlien())
			{
				this.assaultCarrierIcon.gameObject.SetActive(this.fleet.InvasionFleet());
			}
		}

		// Token: 0x04001C8E RID: 7310
		private TISpaceObjectState spaceObject;

		// Token: 0x04001C8F RID: 7311
		private TIHabState station;

		// Token: 0x04001C90 RID: 7312
		private TISpaceFleetState fleet;

		// Token: 0x04001C91 RID: 7313
		private TILagrangePointState lagrangePoint;

		// Token: 0x04001C92 RID: 7314
		private TISpaceBodyState spaceBody;

		// Token: 0x04001C93 RID: 7315
		public Canvas primaryCanvas;

		// Token: 0x04001C94 RID: 7316
		public GraphicRaycaster primaryCanvasRaycaster;

		// Token: 0x04001C95 RID: 7317
		public GameObject selectionAnimObject;

		// Token: 0x04001C96 RID: 7318
		public Animator selectionAnim;

		// Token: 0x04001C97 RID: 7319
		public SpriteRenderer selectionRenderer;

		// Token: 0x04001C98 RID: 7320
		private RuntimeAnimatorController selectionAnimatorController;

		// Token: 0x04001C99 RID: 7321
		public Image hoverImage;

		// Token: 0x04001C9A RID: 7322
		public Image buttonImage;

		// Token: 0x04001C9B RID: 7323
		public TMP_Text objectName;

		// Token: 0x04001C9C RID: 7324
		public TooltipTrigger tooltip;

		// Token: 0x04001C9D RID: 7325
		private bool selectionAnimating;

		// Token: 0x04001C9F RID: 7327
		public Outline outline;

		// Token: 0x04001CA0 RID: 7328
		public GameObject fleetsPanel;

		// Token: 0x04001CA1 RID: 7329
		public GameObject councilorsPanel;

		// Token: 0x04001CA2 RID: 7330
		public GameObject stationsPanel;

		// Token: 0x04001CA3 RID: 7331
		public GameObject basesPanel;

		// Token: 0x04001CA4 RID: 7332
		public ListManagerBase fleetsList;

		// Token: 0x04001CA5 RID: 7333
		public ListManagerBase councilorsList;

		// Token: 0x04001CA6 RID: 7334
		public ListManagerBase stationsList;

		// Token: 0x04001CA7 RID: 7335
		public ListManagerBase basesList;

		// Token: 0x04001CA8 RID: 7336
		public GameObject habSectorsPanel;

		// Token: 0x04001CA9 RID: 7337
		public GameObject leftSectorPanel;

		// Token: 0x04001CAA RID: 7338
		public Image leftSectorImage;

		// Token: 0x04001CAB RID: 7339
		public GameObject leftSectorConnector;

		// Token: 0x04001CAC RID: 7340
		public GameObject topSectorPanel;

		// Token: 0x04001CAD RID: 7341
		public GameObject topSectorConnector;

		// Token: 0x04001CAE RID: 7342
		public Image topSectorImage;

		// Token: 0x04001CAF RID: 7343
		public GameObject rightSectorPanel;

		// Token: 0x04001CB0 RID: 7344
		public GameObject rightSectorConnector;

		// Token: 0x04001CB1 RID: 7345
		public Image rightSectorImage;

		// Token: 0x04001CB2 RID: 7346
		public GameObject bottomSectorPanel;

		// Token: 0x04001CB3 RID: 7347
		public GameObject bottomSectorConnector;

		// Token: 0x04001CB4 RID: 7348
		public Image bottomSectorImage;

		// Token: 0x04001CB5 RID: 7349
		public Image probeImage;

		// Token: 0x04001CB6 RID: 7350
		public Image habClassificationIconImage;

		// Token: 0x04001CB7 RID: 7351
		public Image assaultCarrierIcon;

		// Token: 0x04001CB8 RID: 7352
		public Image playerTagImage;

		// Token: 0x04001CB9 RID: 7353
		private SpaceObjectController parentSpaceObjectController;

		// Token: 0x04001CBA RID: 7354
		private SpaceObjectSelection selection;

		// Token: 0x04001CBB RID: 7355
		private TIFactionState activePlayer;

		// Token: 0x04001CBD RID: 7357
		[SerializeField]
		private SpaceObjectSymbolType symbolType;

		// Token: 0x04001CBE RID: 7358
		private bool initialized;

		// Token: 0x04001CBF RID: 7359
		private static List<TISpaceFleetState> _activePlayerKnownFleets;

		// Token: 0x04001CC0 RID: 7360
		private static int fleetCache = -2;

		// Token: 0x04001CC1 RID: 7361
		public static readonly Color PlanetTagRed = new Color(0.9254902f, 0.12941177f, 0f);

		// Token: 0x04001CC2 RID: 7362
		public static readonly Color PlanetTagGreen = new Color(0.7058824f, 1f, 0.24313726f);
	}
}
