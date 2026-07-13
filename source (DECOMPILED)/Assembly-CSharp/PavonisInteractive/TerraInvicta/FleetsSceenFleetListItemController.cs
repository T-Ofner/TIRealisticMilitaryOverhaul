using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000844 RID: 2116
	public class FleetsSceenFleetListItemController : MonoBehaviour
	{
		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06004CA1 RID: 19617 RVA: 0x00207EF4 File Offset: 0x002060F4
		private TIFactionState activePlayer
		{
			get
			{
				return this.controller.activePlayer;
			}
		}

		// Token: 0x06004CA2 RID: 19618 RVA: 0x00207F04 File Offset: 0x00206104
		public void Init(FleetsScreenController controller)
		{
			this.controller = controller;
			this.setAlarmTooltip.SetText("BodyText", Loc.T("UI.Alarm.FleetApproachingQuery"));
			this.RevertRename();
			this.shipSummaryTooltip.SetDelegate("BodyText", () => this.ship.template.quickSummary(this.ship.isAlien && !GameControl.control.activePlayer.finishedProjectNames.Contains("Project_TheirWarships"), this.ship, TISpaceObjectState.ExactDistanceBetweenTwoSpaceObjects_m(GameStateManager.Sol(), this.ship.fleet) > 149597870700.0 * (double)(1.02f + TIEffectsState.SumEffectsModifiers(Context.OuterExplorationRange_AU, this.activePlayer, 1.02f, null)), false, false));
		}

		// Token: 0x06004CA3 RID: 19619 RVA: 0x00207F54 File Offset: 0x00206154
		public static bool ShouldShowTransitData(TIGameState state)
		{
			if (state != null && state.isSpaceShipState)
			{
				state = state.ref_fleet;
			}
			return state != null && state.isSpaceFleetState && state.ref_fleet.transferAssigned && (state.ref_fleet.faction.permanentAlly(GameControl.control.activePlayer) || state.ref_fleet.trajectory.launched);
		}

		// Token: 0x06004CA4 RID: 19620 RVA: 0x00207FC0 File Offset: 0x002061C0
		public void RefreshTransitData()
		{
			if (this.fleet != null && FleetsSceenFleetListItemController.ShouldShowTransitData(this.fleet))
			{
				this.UpdateTransitData(this.fleet);
				return;
			}
			if (this.ship != null)
			{
				this.UpdateTransitData(this.ship);
			}
		}

		// Token: 0x06004CA5 RID: 19621 RVA: 0x00208010 File Offset: 0x00206210
		private void AddFleetListeners()
		{
			this.RemoveFleetListeners();
			GameControl.eventManager.AddListener<ShipsAddedToFleet>(new EventManager.EventDelegate<ShipsAddedToFleet>(this.OnMajorMyFleetUpdate), null, this.fleet, true, false);
			GameControl.eventManager.AddListener<ShipsRemovedFromFleet>(new EventManager.EventDelegate<ShipsRemovedFromFleet>(this.OnMajorMyFleetUpdate), null, this.fleet, true, false);
			GameControl.eventManager.AddListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.OnMajorMyFleetUpdate), null, this.fleet, true, false);
			GameControl.eventManager.AddListener<StartFleetOperation>(new EventManager.EventDelegate<StartFleetOperation>(this.OnMyFleetUpdate), null, this.fleet, true, false);
			GameControl.eventManager.AddListener<OperationExecuted>(new EventManager.EventDelegate<OperationExecuted>(this.OnMyFleetUpdate), null, this.fleet, true, false);
			GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.OnMyFleetUpdate), null, this.fleet, true, false);
			GameControl.eventManager.AddListener<CouncilorDepartsShip>(new EventManager.EventDelegate<CouncilorDepartsShip>(this.OnMyFleetUpdate), null, this.fleet, true, false);
			GameControl.eventManager.AddListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.OnMyFleetUpdate), null, this.fleet, true, false);
			GameControl.eventManager.AddListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.OnMyFleetUpdate), null, this.fleet, true, false);
			GameControl.eventManager.AddListener<ShipResupplied>(new EventManager.EventDelegate<ShipResupplied>(this.OnMyFleetUpdate), null, this.fleet, true, false);
			GameControl.eventManager.AddListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.OnMyFleetUpdate), null, this.fleet, true, false);
			GameControl.eventManager.AddListener<FleetAvailabilityChange>(new EventManager.EventDelegate<FleetAvailabilityChange>(this.OnMyFleetUpdate), null, this.fleet, true, false);
		}

		// Token: 0x06004CA6 RID: 19622 RVA: 0x00208198 File Offset: 0x00206398
		private void RemoveFleetListeners()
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
		}

		// Token: 0x06004CA7 RID: 19623 RVA: 0x002082B9 File Offset: 0x002064B9
		private void OnMajorMyFleetUpdate(ShipsAddedToFleet e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CA8 RID: 19624 RVA: 0x002082C8 File Offset: 0x002064C8
		private void OnMajorMyFleetUpdate(ShipsRemovedFromFleet e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CA9 RID: 19625 RVA: 0x002082D7 File Offset: 0x002064D7
		private void OnMajorMyFleetUpdate(CombatEnds e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CAA RID: 19626 RVA: 0x002082E6 File Offset: 0x002064E6
		private void OnMyFleetUpdate(StartFleetOperation e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CAB RID: 19627 RVA: 0x002082F5 File Offset: 0x002064F5
		private void OnMyFleetUpdate(OperationExecuted e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CAC RID: 19628 RVA: 0x00208304 File Offset: 0x00206504
		private void OnMyFleetUpdate(FleetArrivesAtDestination e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CAD RID: 19629 RVA: 0x00208313 File Offset: 0x00206513
		private void OnMyFleetUpdate(CouncilorDepartsShip e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CAE RID: 19630 RVA: 0x00208322 File Offset: 0x00206522
		private void OnMyFleetUpdate(CouncilorVisibilityChanged e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CAF RID: 19631 RVA: 0x00208331 File Offset: 0x00206531
		private void OnMyFleetUpdate(CouncilorPositionUpdated e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CB0 RID: 19632 RVA: 0x00208340 File Offset: 0x00206540
		private void OnMyFleetUpdate(ShipResupplied e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CB1 RID: 19633 RVA: 0x0020834F File Offset: 0x0020654F
		private void OnMyFleetUpdate(FleetUndocks e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CB2 RID: 19634 RVA: 0x0020835E File Offset: 0x0020655E
		private void OnMyFleetUpdate(FleetAvailabilityChange e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004CB3 RID: 19635 RVA: 0x0020836D File Offset: 0x0020656D
		private void OnEnable()
		{
		}

		// Token: 0x06004CB4 RID: 19636 RVA: 0x00208370 File Offset: 0x00206570
		private void UpdateFleet()
		{
			if (this.fleetDataDirty && this.fleet != null && this.controller.Canvas.enabled && this.fleetLineObject != null && this.fleetLineObject.activeInHierarchy)
			{
				this.UpdateListItem(this.fleet);
			}
		}

		// Token: 0x06004CB5 RID: 19637 RVA: 0x002083CC File Offset: 0x002065CC
		public void UpdateTransitData(TIGameState gameState)
		{
			if (gameState.isSpaceFleetState)
			{
				this.transferTextDetail.SetText(SpaceObjectDetailController.FleetTransferTwoLiner(gameState.ref_fleet, gameState.ref_faction != GameControl.control.activePlayer));
				if (this.transferProgressIcon != null && this.transferProgressIcon.rectTransform != null)
				{
					this.transferProgressIcon.rectTransform.localPosition = new Vector2(this.fleetTransferSliderZeroPoint + (float)(this.fleet.TrajectoryFractionCompleted() * (double)this.fleetTransferSliderRange), this.transferProgressIcon.rectTransform.localPosition.y);
				}
				if (this.transferPendingCombatIcon != null)
				{
					SpaceObjectDetailController.UpdatePendingCombatIcon(this.transferPendingCombatIcon, this.fleet);
				}
				this.deltaVText.SetText(Loc.T("UI.Fleets.DVValue", new object[]
				{
					TIUtilities.FormatBigOrSmallNumber(this.fleet.currentDeltaV_kps, 1, 7, 0, false, false),
					TIUtilities.FormatBigOrSmallNumber(this.fleet.maxDeltaV_kps, 1, 7, 0, false, false)
				}));
				return;
			}
			this.shipDeltaV.SetText(Loc.T("UI.Fleets.TwoColumn", new object[]
			{
				Loc.T("UI.Fleets.DVValue", new object[]
				{
					TIUtilities.FormatBigOrSmallNumber(this.ship.currentDeltaV_kps, 1, 3, 0, false, false),
					TIUtilities.FormatBigOrSmallNumber(this.ship.currentMaxDeltaV_kps, 1, 3, 0, false, false)
				}),
				this.ship.drive.PropellantIcons(true, this.ship.faction)
			}));
		}

		// Token: 0x06004CB6 RID: 19638 RVA: 0x00208564 File Offset: 0x00206764
		public void UpdateListItem(TIGameState gameState)
		{
			if (this.fleet != gameState && gameState != null)
			{
				this.RemoveFleetListeners();
			}
			this.ship = null;
			this.fleet = null;
			this.faction = null;
			this.gotoButton.SetActive(true);
			this.editButton.SetActive(true);
			this.dvIcon.enabled = true;
			this.accelIcon.enabled = true;
			this.isGroupItem = false;
			this.BGImage.color = Color.white;
			this.operationDetailBG.enabled = true;
			bool flag = this.activePlayer.victoryTemplate.GetConditionBlockingSpaceAssets(this.activePlayer).Contains(gameState);
			if (gameState.isSpaceFleetState && gameState.ref_fleet.ships.Count > 0)
			{
				this.fleet = gameState.ref_fleet;
				this.fleetTransferSliderZeroPoint = 0f;
				this.fleetTransferSliderRange = this.fleetTransferProgressLine.sizeDelta.x - this.fleetTransferSliderZeroPoint;
				this.fleetLineObject.SetActive(true);
				this.shipLineObject.SetActive(false);
				string text;
				if (!this.fleet.faction.permanentAlly(this.activePlayer))
				{
					TIOrbitState tiorbitState;
					if (this.fleet.inTransfer)
					{
						tiorbitState = this.fleet.trajectory.destinationOrbit;
					}
					else
					{
						tiorbitState = this.fleet.orbitState;
					}
					if (tiorbitState != null)
					{
						switch (tiorbitState.OrbitInterestLevel(this.activePlayer))
						{
						case 1:
							text = TIUtilities.YellowLine(this.fleet.GetDisplayName(this.activePlayer));
							break;
						case 2:
							text = TIUtilities.HighlightLine(this.fleet.GetDisplayName(this.activePlayer));
							break;
						case 3:
							text = TIUtilities.RedLine(this.fleet.GetDisplayName(this.activePlayer));
							break;
						default:
							text = this.fleet.GetDisplayName(this.activePlayer);
							break;
						}
					}
					else
					{
						text = this.fleet.GetDisplayName(this.activePlayer);
					}
				}
				else
				{
					text = this.fleet.GetDisplayName(this.activePlayer);
				}
				if (flag)
				{
					text = new StringBuilder(text).Append(TIGlobalConfig.globalConfig.victoryItemInlineSpritePath).ToString();
				}
				this.fleetName.SetText(text);
				this.fleetShipsCount.SetText(this.fleet.ships.Count.ToString());
				this.fleetShipsCombatScore.SetText(TIUtilities.FormatBigNumber((double)this.fleet.SpaceCombatValue(), 1, false));
				this.fleetIcon.sprite = this.fleet.icon;
				this.fleetPendingCombat.enabled = false;
				this.damagedShipsInFleet.enabled = this.fleet.ships.Any<TISpaceShipState>((TISpaceShipState x) => x.damaged);
				if (FleetsSceenFleetListItemController.ShouldShowTransitData(this.fleet))
				{
					if (this.fleet.trajectory.originOrbit != null)
					{
						this.transferOriginIcon.sprite = this.fleet.trajectory.originOrbit.barycenter.icon;
					}
					else
					{
						this.transferDestinationIcon.sprite = GameControl.assetLoader.LoadAsset<Sprite>("icons_2d/ICO_none");
					}
					this.o1 = this.fleet.trajectory.originOrbit;
					TISpaceFleetState destinationFleet = this.fleet.trajectory.destinationFleet;
					if (destinationFleet != null && destinationFleet.inTransfer)
					{
						this.transferDestinationIcon.sprite = this.fleet.trajectory.destinationFleet.icon;
						this.d1 = this.fleet.trajectory.destinationFleet;
						this.transferDestinationDetailIcon.enabled = false;
					}
					else if (this.fleet.trajectory.endsInCrash)
					{
						this.transferDestinationIcon.sprite = this.fleet.trajectory.collisionTarget.icon;
						this.d1 = this.fleet.trajectory.collisionTarget;
					}
					else if (this.fleet.trajectory.exitsSolarSystem)
					{
						this.transferDestinationIcon.sprite = GameControl.assetLoader.LoadAsset<Sprite>("icons_2d/ICO_none");
						this.d1 = GameStateManager.Sol();
					}
					else if (this.fleet.trajectory.destinationOrbit != null)
					{
						this.transferDestinationIcon.sprite = this.fleet.trajectory.destinationOrbit.barycenter.icon;
						this.d1 = this.fleet.trajectory.destinationOrbit;
						if (this.fleet.trajectory.destinationFleet != null)
						{
							this.transferDestinationDetailIcon.sprite = this.fleet.trajectory.destinationFleet.icon;
							this.d2 = this.fleet.trajectory.destinationFleet;
							this.transferDestinationDetailIcon.enabled = true;
						}
						else if (this.fleet.trajectory.destinationStation != null)
						{
							this.transferDestinationDetailIcon.sprite = this.fleet.trajectory.destinationStation.icon;
							this.d2 = this.fleet.trajectory.destinationStation;
							this.transferDestinationDetailIcon.enabled = true;
						}
						else
						{
							this.transferDestinationDetailIcon.enabled = false;
						}
					}
					else if (this.fleet.trajectory.destinationFleet != null)
					{
						this.transferDestinationIcon.sprite = this.fleet.trajectory.destinationFleet.icon;
						this.d1 = this.fleet.trajectory.destinationFleet;
						this.transferDestinationDetailIcon.enabled = false;
					}
					else if (this.fleet.trajectory.destinationStation != null)
					{
						this.transferDestinationIcon.sprite = this.fleet.trajectory.destinationStation.icon;
						this.d1 = this.fleet.trajectory.destinationStation;
						this.transferDestinationDetailIcon.enabled = false;
					}
					else
					{
						this.transferDestinationDetailIcon.enabled = false;
					}
					this.UpdateTransitData(this.fleet);
					this.transferDataPanel.SetActive(true);
					this.genericOpDetailPanel.SetActive(false);
					this.setAlarmButtonObject.SetActive(this.fleet.faction != this.activePlayer && this.fleet.trajectory.launched);
					if (this.setAlarmButtonObject.activeSelf)
					{
						this.setAlarmText.SetText(SpaceObjectDetailController.GetFleetAlarmText(this.activePlayer, this.fleet));
					}
				}
				else
				{
					this.setAlarmButtonObject.SetActive(false);
					this.genericOpLine1.SetText(this.fleet.GetLocationDescription(this.activePlayer, true, true));
					if (this.fleet.CurrentOperations().Count > 0 && (this.fleet.faction.isActivePlayer || !(this.fleet.CurrentOperations()[0].operation is TransferOperation)))
					{
						TIOrbitState ref_orbit = this.fleet.ref_orbit;
						this.o1 = ((ref_orbit != null) ? ref_orbit.barycenter : null) ?? this.fleet;
						OperationData operationData = this.fleet.CurrentOperations()[0];
						GameControl.assetLoader.LoadAssetForImageAssignment(operationData.operation.GetOperationIconImagePath_Off(), this.genericOpImage);
						StringBuilder stringBuilder = new StringBuilder(operationData.operation.GetDisplayName());
						if (operationData.target != null)
						{
							stringBuilder.Append("/").Append(operationData.target.GetDisplayName(this.activePlayer));
						}
						if (operationData.completionDate != null)
						{
							stringBuilder.Append("/").Append(operationData.completionDate.ToCustomDateString());
						}
						this.genericOpLine2.SetText(stringBuilder.ToString());
						this.genericOpImageSmall.enabled = false;
						if (this.fleet.bombarding)
						{
							this.o2 = this.fleet.bombardmentTarget.ref_spaceBody;
							if (this.o2 != null)
							{
								this.genericOpImageSmall.sprite = this.fleet.bombardmentTarget.ref_spaceBody.icon;
								this.genericOpImageSmall.enabled = true;
							}
						}
					}
					else
					{
						this.o1 = this.fleet.ref_naturalSpaceObject;
						this.genericOpImage.sprite = this.fleet.ref_naturalSpaceObject.icon;
						if (this.fleet.dockedAtHab)
						{
							this.o2 = this.fleet.ref_hab;
							this.genericOpImageSmall.sprite = this.fleet.ref_hab.icon;
							this.genericOpImageSmall.enabled = true;
						}
						else
						{
							this.genericOpImageSmall.enabled = false;
						}
						if (this.fleet.unavailableForOperations)
						{
							this.genericOpLine2.SetText(Loc.T("UI.Space.Fleet.Unavailable", new object[] { this.fleet.returnToOperationsTime.ToShortTimeString() }));
						}
						else
						{
							this.genericOpLine2.SetText(string.Empty);
						}
					}
					this.deltaVText.SetText(Loc.T("UI.Fleets.DVValue", new object[]
					{
						TIUtilities.FormatBigOrSmallNumber(this.fleet.currentDeltaV_kps, 1, 7, 0, false, false),
						TIUtilities.FormatBigOrSmallNumber(this.fleet.maxDeltaV_kps, 1, 7, 0, false, false)
					}));
					this.transferDataPanel.SetActive(false);
					this.genericOpDetailPanel.SetActive(true);
				}
				this.accelerationText.SetText(FleetsScreenController.accelerationStr((double)this.fleet.cruiseAcceleration_gs, false, false, true));
				List<CouncilorView> list = this.fleet.CouncilorViewsPresentAndKnownToFaction(this.activePlayer);
				if (!this.fleet.IsAlien())
				{
					List<IOperation> list2 = (from x in this.fleet.VisibleOperationList(null)
						where x is TISpaceFleetOperationTemplate_Special
						select x).ToList<IOperation>();
					this.fleetOperationsGrid.SetListSize<FleetsScreenFleetOperationGridItemController>(list2.Count, false, false);
					int num = 0;
					if (list2.Count > 7 || list.Count > 0)
					{
						this.fleetOperationsGrid.GetComponent<GridLayoutGroup>().cellSize = new Vector2(19f, 19f);
					}
					else
					{
						this.fleetOperationsGrid.GetComponent<GridLayoutGroup>().cellSize = new Vector2(38f, 38f);
					}
					using (IEnumerator<object> enumerator = this.fleetOperationsGrid.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (FleetsSceenFleetListItemController.<>o__88.<>p__0 == null)
							{
								FleetsSceenFleetListItemController.<>o__88.<>p__0 = CallSite<Func<CallSite, object, FleetsScreenFleetOperationGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FleetsScreenFleetOperationGridItemController), typeof(FleetsSceenFleetListItemController)));
							}
							FleetsSceenFleetListItemController.<>o__88.<>p__0.Target(FleetsSceenFleetListItemController.<>o__88.<>p__0, enumerator.Current).SetGridItem(list2[num++]);
						}
						goto IL_0B19;
					}
				}
				this.fleetOperationsGrid.SetListSize<FleetsScreenFleetOperationGridItemController>(0, true, false);
				IL_0B19:
				if (this.fleet.faction == this.activePlayer && this.fleet.homeport != null)
				{
					this.fleetHomeportText.SetText(TIUtilities.GetLocationString(this.fleet.homeport, true, false));
					this.fleetHomeportObject.SetActive(true);
				}
				else
				{
					this.fleetHomeportObject.SetActive(false);
				}
				this.fleetCouncilorIconGrid.SetListSize<CombatShipCouncilorGridItemController>(list.Count, false, false);
				int num2 = 0;
				if (list.Count <= 7)
				{
					if (!this.fleet.IsAlien())
					{
						if ((from x in this.fleet.VisibleOperationList(null)
							where x is TISpaceFleetOperationTemplate_Special
							select x).ToList<IOperation>().Count > 0)
						{
							goto IL_0BE3;
						}
					}
					this.fleetCouncilorIconGrid.GetComponent<GridLayoutGroup>().cellSize = new Vector2(38f, 38f);
					goto IL_0C23;
				}
				IL_0BE3:
				this.fleetCouncilorIconGrid.GetComponent<GridLayoutGroup>().cellSize = new Vector2(19f, 19f);
				IL_0C23:
				using (IEnumerator<object> enumerator = this.fleetCouncilorIconGrid.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (FleetsSceenFleetListItemController.<>o__88.<>p__1 == null)
						{
							FleetsSceenFleetListItemController.<>o__88.<>p__1 = CallSite<Func<CallSite, object, CombatShipCouncilorGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CombatShipCouncilorGridItemController), typeof(FleetsSceenFleetListItemController)));
						}
						FleetsSceenFleetListItemController.<>o__88.<>p__1.Target(FleetsSceenFleetListItemController.<>o__88.<>p__1, enumerator.Current).SetGridItem(list[num2++]);
					}
				}
				this.fleetDataDirty = false;
				this.AddFleetListeners();
				return;
			}
			if (gameState.isSpaceShipState)
			{
				this.ship = gameState.ref_ship;
				this.fleetLineObject.SetActive(false);
				this.shipName.SetText(this.ship.NameWithDamageIcons());
				this.shipClass.SetText(this.ship.template.fullClassName);
				this.shipRole.SetText(Loc.T(new StringBuilder("UI.Fleets.").Append(this.ship.role.ToString()).ToString()));
				this.shipAcceleration.SetText(FleetsScreenController.dualAccelerationStr(this.ship));
				this.shipCombatScore.SetText(this.ship.SpaceCombatValue(false, 0f).ToString("N0"));
				List<CouncilorView> list3 = this.ship.CouncilorViewsPresentAndKnownToFaction(this.activePlayer);
				CombatantListItemController.SetNoseImage(this.ship, this.nose);
				CombatantListItemController.SetMidImage(this.ship, this.hull);
				CombatantListItemController.SetTailImage(this.ship, this.tail);
				if (this.ship.isAlien)
				{
					this.radiator.enabled = false;
					this.drive.enabled = false;
				}
				else
				{
					CombatantListItemController.SetRadiatorImage(this.ship, this.radiator);
					CombatantListItemController.SetDriveImage(this.ship, this.drive);
					this.radiator.enabled = true;
					this.drive.enabled = true;
				}
				this.UpdateTransitData(this.ship);
				int num3 = 0;
				if (list3.Count == 0)
				{
					this.shipCouncilorIconGrid.gameObject.SetActive(false);
				}
				else
				{
					this.shipCouncilorIconGrid.SetListSize<CombatShipCouncilorGridItemController>(list3.Count, false, false);
					using (IEnumerator<object> enumerator = this.shipCouncilorIconGrid.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (FleetsSceenFleetListItemController.<>o__88.<>p__2 == null)
							{
								FleetsSceenFleetListItemController.<>o__88.<>p__2 = CallSite<Func<CallSite, object, CombatShipCouncilorGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CombatShipCouncilorGridItemController), typeof(FleetsSceenFleetListItemController)));
							}
							FleetsSceenFleetListItemController.<>o__88.<>p__2.Target(FleetsSceenFleetListItemController.<>o__88.<>p__2, enumerator.Current).SetGridItem(list3[num3++]);
						}
					}
					this.shipCouncilorIconGrid.gameObject.SetActive(true);
				}
				if (!this.ship.isAlien)
				{
					this.shipOfficerIconGrid.SetListSize<ShipOfficerGridItemController>(this.ship.officers.Count, false, false);
					num3 = 0;
					List<TIOfficerState> list4 = this.ship.officers.OrderBy<TIOfficerState, int>((TIOfficerState x) => x.template.sortOrder).ToList<TIOfficerState>();
					using (IEnumerator<object> enumerator = this.shipOfficerIconGrid.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (FleetsSceenFleetListItemController.<>o__88.<>p__3 == null)
							{
								FleetsSceenFleetListItemController.<>o__88.<>p__3 = CallSite<Func<CallSite, object, ShipOfficerGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ShipOfficerGridItemController), typeof(FleetsSceenFleetListItemController)));
							}
							FleetsSceenFleetListItemController.<>o__88.<>p__3.Target(FleetsSceenFleetListItemController.<>o__88.<>p__3, enumerator.Current).UpdateGridItem(list4[num3++]);
						}
						goto IL_0FEE;
					}
				}
				this.shipOfficerIconGrid.SetListSize<ShipOfficerGridItemController>(0, false, false);
				IL_0FEE:
				this.shipLineObject.SetActive(true);
				this.setAlarmButtonObject.SetActive(false);
			}
		}

		// Token: 0x06004CB7 RID: 19639 RVA: 0x002095AC File Offset: 0x002077AC
		public void OnClickToggleAlarm()
		{
			if (this.activePlayer.alarms.Any<Alarm>((Alarm x) => x.associatedGameState == this.fleet))
			{
				this.activePlayer.playerControl.StartAction(new DeleteFleetAlarm(this.activePlayer, this.fleet));
			}
			else if (SpaceObjectDetailController.CreateFleetAlarm(this.activePlayer, this.fleet))
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			}
			else
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
			}
			this.setAlarmText.SetText(SpaceObjectDetailController.GetFleetAlarmText(this.activePlayer, this.fleet));
		}

		// Token: 0x06004CB8 RID: 19640 RVA: 0x00209644 File Offset: 0x00207844
		public void CreateGroupItem(TIFactionState faction)
		{
			this.isGroupItem = true;
			this.fleet = null;
			this.ship = null;
			this.faction = faction;
			this.fleetName.SetText(faction.displayNameCapitalized);
			this.fleetLineObject.SetActive(true);
			float num = 0f;
			int num2 = 0;
			foreach (TISpaceFleetState tispaceFleetState in faction.fleets)
			{
				if (tispaceFleetState.VisibleToFaction(this.activePlayer))
				{
					num += tispaceFleetState.SpaceCombatValue();
					num2 += tispaceFleetState.ships.Count;
				}
			}
			this.fleetShipsCount.SetText(num2.ToString());
			this.BGImage.color = new Color32(80, 160, 171, byte.MaxValue);
			this.fleetIcon.sprite = faction.factionIcon128;
			this.shipLineObject.SetActive(false);
			this.damagedShipsInFleet.enabled = false;
			this.fleetShipsCombatScore.SetText(num.ToString("N0"));
			this.transferDataPanel.SetActive(false);
			this.accelerationText.SetText("");
			this.fleetHomeportObject.SetActive(false);
			this.fleetHomeportText.SetText(string.Empty);
			this.deltaVText.SetText("");
			this.renameMyFleetPanel.SetActive(false);
			this.fleetCouncilorIconGrid.SetListSize<CombatShipCouncilorGridItemController>(0, true, false);
			this.fleetOperationsGrid.SetListSize<FleetsScreenFleetOperationGridItemController>(0, true, false);
			this.gotoButton.SetActive(false);
			this.editButton.SetActive(false);
			this.genericOpDetailPanel.SetActive(false);
			this.operationDetailBG.enabled = false;
			this.dvIcon.enabled = false;
			this.accelIcon.enabled = false;
			this.fleetPendingCombat.enabled = false;
			this.setAlarmButtonObject.SetActive(false);
		}

		// Token: 0x06004CB9 RID: 19641 RVA: 0x00209840 File Offset: 0x00207A40
		private void ToggleCollapsed()
		{
			this.controller.ToggleFactionFleets(this.faction);
		}

		// Token: 0x06004CBA RID: 19642 RVA: 0x00209854 File Offset: 0x00207A54
		public void OnGotoFleetButtonPressed()
		{
			if (this.fleet.faction == GameControl.control.activePlayer)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_MyFleetSelect", false, false);
			}
			else if (this.fleet.faction == GameStateManager.AlienFaction())
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_AlienFleetSelect", false, false);
			}
			else
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OtherHumanFleetSelect", false, false);
			}
			TIUtilities.GotoGameState(this.fleet, true, true, true, true, false, -1f);
		}

		// Token: 0x06004CBB RID: 19643 RVA: 0x002098D4 File Offset: 0x00207AD4
		public void OnClickRename()
		{
			if (this.fleet == null || this.fleet.faction == null)
			{
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			this.nameInputField.text = this.fleet.GetDisplayName(this.fleet.faction);
			this.ShowRenameMyFleetPanel();
		}

		// Token: 0x06004CBC RID: 19644 RVA: 0x00209936 File Offset: 0x00207B36
		public void OnClickRevertRename()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.RevertRename();
		}

		// Token: 0x06004CBD RID: 19645 RVA: 0x0020994A File Offset: 0x00207B4A
		public void RevertRename()
		{
			this.renameMyFleetPanel.SetActive(false);
			this.nameInputField.text = "";
		}

		// Token: 0x06004CBE RID: 19646 RVA: 0x00209968 File Offset: 0x00207B68
		public void OnClickSaveName()
		{
			this.renameMyFleetPanel.SetActive(false);
			this.fleet.faction.playerControl.StartAction(new ChangeFleetBio(this.fleet, this.activePlayer, this.nameInputField.text));
			this.UpdateFleet();
			this.controller.UpdateFleetsList();
			GameControl.eventManager.TriggerEvent(new GameStateNameChanged(this.fleet), null, Array.Empty<object>());
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
		}

		// Token: 0x06004CBF RID: 19647 RVA: 0x002099EA File Offset: 0x00207BEA
		public void ShowRenameMyFleetPanel()
		{
			this.renameMyFleetPanel.SetActive(true);
			this.nameInputField.Select();
		}

		// Token: 0x06004CC0 RID: 19648 RVA: 0x00209A03 File Offset: 0x00207C03
		public void OnSelectInputBox()
		{
			TIInputManager.BlockKeybindings();
		}

		// Token: 0x06004CC1 RID: 19649 RVA: 0x00209A0A File Offset: 0x00207C0A
		public void OnDeSelectInputBox()
		{
			TIInputManager.RestoreKeybindings();
		}

		// Token: 0x06004CC2 RID: 19650 RVA: 0x00209A11 File Offset: 0x00207C11
		public void OnOpenFleetButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.FleetButtonClicked();
		}

		// Token: 0x06004CC3 RID: 19651 RVA: 0x00209A28 File Offset: 0x00207C28
		public void FleetButtonClicked()
		{
			this.controller.fleetScreenFleetListAdapter.idToBringIsGroup = this.isGroupItem;
			if (this.isGroupItem)
			{
				this.ToggleCollapsed();
				return;
			}
			this.controller.fleetScreenFleetListAdapter.idToBringToView = this.fleet.ref_gameState.ID;
			this.controller.fleetOpenedStatus[this.fleet] = !this.controller.fleetOpenedStatus[this.fleet];
			this.controller.UpdateFleetsList();
		}

		// Token: 0x06004CC4 RID: 19652 RVA: 0x00209AB4 File Offset: 0x00207CB4
		public void ShipButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.controller.ShowIndividualDataScreen(this.ship, true);
		}

		// Token: 0x06004CC5 RID: 19653 RVA: 0x00209AD4 File Offset: 0x00207CD4
		public void LocationButtonPressed()
		{
			if (this.o1 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
				this.controller.CloseInfoScreen(false);
				TIUtilities.GotoGameState(this.o1, true, true, true, true, false, -1f);
			}
		}

		// Token: 0x06004CC6 RID: 19654 RVA: 0x00209B11 File Offset: 0x00207D11
		public void SmallLocationButtonPressed()
		{
			if (this.o2 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
				this.controller.CloseInfoScreen(false);
				TIUtilities.GotoGameState(this.o2, true, true, true, true, false, -1f);
			}
		}

		// Token: 0x06004CC7 RID: 19655 RVA: 0x00209B4E File Offset: 0x00207D4E
		public void BigDestinationButtonPressed()
		{
			if (this.d1 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
				this.controller.CloseInfoScreen(false);
				TIUtilities.GotoGameState(this.d1, true, true, true, true, false, -1f);
			}
		}

		// Token: 0x06004CC8 RID: 19656 RVA: 0x00209B8B File Offset: 0x00207D8B
		public void SmallDestinationButtonPressed()
		{
			if (this.d2 != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
				this.controller.CloseInfoScreen(false);
				TIUtilities.GotoGameState(this.d2, true, true, true, true, false, -1f);
			}
		}

		// Token: 0x06004CC9 RID: 19657 RVA: 0x00209BC8 File Offset: 0x00207DC8
		private void OnDestroy()
		{
			this.RemoveFleetListeners();
		}

		// Token: 0x04002F2D RID: 12077
		private FleetsScreenController controller;

		// Token: 0x04002F2E RID: 12078
		public TISpaceFleetState fleet;

		// Token: 0x04002F2F RID: 12079
		public TISpaceShipState ship;

		// Token: 0x04002F30 RID: 12080
		private TIFactionState faction;

		// Token: 0x04002F31 RID: 12081
		public bool isGroupItem;

		// Token: 0x04002F32 RID: 12082
		[Header("Fleet Data")]
		public GameObject fleetLineObject;

		// Token: 0x04002F33 RID: 12083
		public Image fleetIcon;

		// Token: 0x04002F34 RID: 12084
		public TMP_Text fleetName;

		// Token: 0x04002F35 RID: 12085
		public TMP_Text fleetShipsCount;

		// Token: 0x04002F36 RID: 12086
		public TMP_Text fleetShipsCombatScore;

		// Token: 0x04002F37 RID: 12087
		public GameObject transferDataPanel;

		// Token: 0x04002F38 RID: 12088
		public Image transferOriginIcon;

		// Token: 0x04002F39 RID: 12089
		public Image transferDestinationIcon;

		// Token: 0x04002F3A RID: 12090
		public Image transferDestinationDetailIcon;

		// Token: 0x04002F3B RID: 12091
		public RectTransform fleetTransferProgressLine;

		// Token: 0x04002F3C RID: 12092
		private float fleetTransferSliderZeroPoint;

		// Token: 0x04002F3D RID: 12093
		private float fleetTransferSliderRange;

		// Token: 0x04002F3E RID: 12094
		public Image transferProgressIcon;

		// Token: 0x04002F3F RID: 12095
		public Image transferPendingCombatIcon;

		// Token: 0x04002F40 RID: 12096
		public TMP_Text transferTextDetail;

		// Token: 0x04002F41 RID: 12097
		public GameObject genericOpDetailPanel;

		// Token: 0x04002F42 RID: 12098
		public Image genericOpImage;

		// Token: 0x04002F43 RID: 12099
		public Image genericOpImageSmall;

		// Token: 0x04002F44 RID: 12100
		public TMP_Text genericOpLine1;

		// Token: 0x04002F45 RID: 12101
		public TMP_Text genericOpLine2;

		// Token: 0x04002F46 RID: 12102
		public GameObject fleetHomeportObject;

		// Token: 0x04002F47 RID: 12103
		public TMP_Text fleetHomeportText;

		// Token: 0x04002F48 RID: 12104
		public GameObject setAlarmButtonObject;

		// Token: 0x04002F49 RID: 12105
		public TooltipTrigger setAlarmTooltip;

		// Token: 0x04002F4A RID: 12106
		public TMP_Text setAlarmText;

		// Token: 0x04002F4B RID: 12107
		public TMP_Text accelerationText;

		// Token: 0x04002F4C RID: 12108
		public TMP_Text deltaVText;

		// Token: 0x04002F4D RID: 12109
		public Image fleetPendingCombat;

		// Token: 0x04002F4E RID: 12110
		public Image damagedShipsInFleet;

		// Token: 0x04002F4F RID: 12111
		public Image dvIcon;

		// Token: 0x04002F50 RID: 12112
		public Image accelIcon;

		// Token: 0x04002F51 RID: 12113
		public Image operationDetailBG;

		// Token: 0x04002F52 RID: 12114
		public Image BGImage;

		// Token: 0x04002F53 RID: 12115
		public GameObject gotoButton;

		// Token: 0x04002F54 RID: 12116
		public GameObject editButton;

		// Token: 0x04002F55 RID: 12117
		private TIGameState o1;

		// Token: 0x04002F56 RID: 12118
		private TIGameState o2;

		// Token: 0x04002F57 RID: 12119
		private TIGameState d1;

		// Token: 0x04002F58 RID: 12120
		private TIGameState d2;

		// Token: 0x04002F59 RID: 12121
		public ListManagerBase fleetOperationsGrid;

		// Token: 0x04002F5A RID: 12122
		public ListManagerBase fleetCouncilorIconGrid;

		// Token: 0x04002F5B RID: 12123
		[Header("My Fleet Customization")]
		public GameObject renameMyFleetPanel;

		// Token: 0x04002F5C RID: 12124
		public TextMeshProUGUI saveNameText;

		// Token: 0x04002F5D RID: 12125
		public TextMeshProUGUI revertNameText;

		// Token: 0x04002F5E RID: 12126
		public TMP_InputField nameInputField;

		// Token: 0x04002F5F RID: 12127
		[Header("Ship Data")]
		public GameObject shipLineObject;

		// Token: 0x04002F60 RID: 12128
		public Image nose;

		// Token: 0x04002F61 RID: 12129
		public Image hull;

		// Token: 0x04002F62 RID: 12130
		public Image tail;

		// Token: 0x04002F63 RID: 12131
		public Image drive;

		// Token: 0x04002F64 RID: 12132
		public Image radiator;

		// Token: 0x04002F65 RID: 12133
		public TMP_Text shipName;

		// Token: 0x04002F66 RID: 12134
		public TMP_Text shipClass;

		// Token: 0x04002F67 RID: 12135
		public TMP_Text shipRole;

		// Token: 0x04002F68 RID: 12136
		public TMP_Text shipCombatScore;

		// Token: 0x04002F69 RID: 12137
		public TMP_Text shipAcceleration;

		// Token: 0x04002F6A RID: 12138
		public TMP_Text shipDeltaV;

		// Token: 0x04002F6B RID: 12139
		public ListManagerBase shipCouncilorIconGrid;

		// Token: 0x04002F6C RID: 12140
		public TooltipTrigger shipSummaryTooltip;

		// Token: 0x04002F6D RID: 12141
		public ListManagerBase shipOfficerIconGrid;

		// Token: 0x04002F6E RID: 12142
		private bool fleetDataDirty;
	}
}
