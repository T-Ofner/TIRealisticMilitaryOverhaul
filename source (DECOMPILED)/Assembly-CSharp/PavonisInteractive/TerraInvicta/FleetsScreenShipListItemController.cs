using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000849 RID: 2121
	public class FleetsScreenShipListItemController : MonoBehaviour
	{
		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06004DB1 RID: 19889 RVA: 0x00215EE0 File Offset: 0x002140E0
		private TIFactionState activePlayer
		{
			get
			{
				return this.controller.activePlayer;
			}
		}

		// Token: 0x06004DB2 RID: 19890 RVA: 0x00215EED File Offset: 0x002140ED
		public void Init(FleetsScreenController controller)
		{
			this.controller = controller;
			this.shipSummaryTooltip.SetDelegate("BodyText", () => this.ship.template.quickSummary(this.ship.isAlien && !GameControl.control.activePlayer.finishedProjectNames.Contains("Project_TheirWarships"), this.ship, TISpaceObjectState.ExactDistanceBetweenTwoSpaceObjects_m(GameStateManager.Sol(), this.ship.fleet) > 149597870700.0 * (double)(1.02f + TIEffectsState.SumEffectsModifiers(Context.OuterExplorationRange_AU, this.activePlayer, 1.02f, null)), false, false));
		}

		// Token: 0x06004DB3 RID: 19891 RVA: 0x00215F14 File Offset: 0x00214114
		public static bool ShouldShowTransitData(TIGameState state)
		{
			if (state != null && state.isSpaceShipState)
			{
				state = state.ref_fleet;
			}
			return state != null && state.isSpaceFleetState && state.ref_fleet.transferAssigned && (state.ref_fleet.faction.permanentAlly(GameControl.control.activePlayer) || state.ref_fleet.trajectory.launched);
		}

		// Token: 0x06004DB4 RID: 19892 RVA: 0x00215F80 File Offset: 0x00214180
		public void RefreshTransitData()
		{
			if (this.fleet != null && FleetsScreenShipListItemController.ShouldShowTransitData(this.fleet))
			{
				this.UpdateTransitData(this.fleet);
				return;
			}
			if (this.ship != null)
			{
				this.UpdateTransitData(this.ship);
			}
		}

		// Token: 0x06004DB5 RID: 19893 RVA: 0x00215FD0 File Offset: 0x002141D0
		private void AddFleetListeners()
		{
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

		// Token: 0x06004DB6 RID: 19894 RVA: 0x00216154 File Offset: 0x00214354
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

		// Token: 0x06004DB7 RID: 19895 RVA: 0x00216275 File Offset: 0x00214475
		private void OnMajorMyFleetUpdate(ShipsAddedToFleet e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DB8 RID: 19896 RVA: 0x00216284 File Offset: 0x00214484
		private void OnMajorMyFleetUpdate(ShipsRemovedFromFleet e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DB9 RID: 19897 RVA: 0x00216293 File Offset: 0x00214493
		private void OnMajorMyFleetUpdate(CombatEnds e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DBA RID: 19898 RVA: 0x002162A2 File Offset: 0x002144A2
		private void OnMyFleetUpdate(StartFleetOperation e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DBB RID: 19899 RVA: 0x002162B1 File Offset: 0x002144B1
		private void OnMyFleetUpdate(OperationExecuted e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DBC RID: 19900 RVA: 0x002162C0 File Offset: 0x002144C0
		private void OnMyFleetUpdate(FleetArrivesAtDestination e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DBD RID: 19901 RVA: 0x002162CF File Offset: 0x002144CF
		private void OnMyFleetUpdate(CouncilorDepartsShip e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DBE RID: 19902 RVA: 0x002162DE File Offset: 0x002144DE
		private void OnMyFleetUpdate(CouncilorVisibilityChanged e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DBF RID: 19903 RVA: 0x002162ED File Offset: 0x002144ED
		private void OnMyFleetUpdate(CouncilorPositionUpdated e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DC0 RID: 19904 RVA: 0x002162FC File Offset: 0x002144FC
		private void OnMyFleetUpdate(ShipResupplied e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DC1 RID: 19905 RVA: 0x0021630B File Offset: 0x0021450B
		private void OnMyFleetUpdate(FleetUndocks e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DC2 RID: 19906 RVA: 0x0021631A File Offset: 0x0021451A
		private void OnMyFleetUpdate(FleetAvailabilityChange e)
		{
			this.fleetDataDirty = true;
			this.UpdateFleet();
		}

		// Token: 0x06004DC3 RID: 19907 RVA: 0x00216329 File Offset: 0x00214529
		private void OnEnable()
		{
			this.UpdateFleet();
		}

		// Token: 0x06004DC4 RID: 19908 RVA: 0x00216334 File Offset: 0x00214534
		public void UpdateTransitData(TIGameState gameState)
		{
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

		// Token: 0x06004DC5 RID: 19909 RVA: 0x002163C0 File Offset: 0x002145C0
		public void UpdateListItem(TIGameState gameState)
		{
			if (this.fleet != gameState && gameState != null)
			{
				this.RemoveFleetListeners();
			}
			this.ship = null;
			this.fleet = null;
			this.faction = null;
			this.isGroupItem = false;
			if (gameState.isSpaceShipState)
			{
				this.ship = gameState.ref_ship;
				RectTransform component = base.GetComponent<RectTransform>();
				component.sizeDelta = new Vector2(component.sizeDelta.x, 20f);
				this.shipName.SetText(this.ship.NameWithDamageIcons());
				this.shipClass.SetText(this.ship.template.fullClassName);
				this.shipRole.SetText(Loc.T(new StringBuilder("UI.Fleets.").Append(this.ship.role.ToString()).ToString()));
				this.shipAcceleration.SetText(FleetsScreenController.dualAccelerationStr(this.ship));
				this.shipCombatScore.SetText(this.ship.SpaceCombatValue(false, 0f).ToString("N0"));
				List<CouncilorView> list = this.ship.CouncilorViewsPresentAndKnownToFaction(this.activePlayer);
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
				int num = 0;
				if (list.Count == 0)
				{
					this.shipCouncilorIconGrid.gameObject.SetActive(false);
				}
				else
				{
					this.shipCouncilorIconGrid.SetListSize<CombatShipCouncilorGridItemController>(list.Count, false, false);
					using (IEnumerator<object> enumerator = this.shipCouncilorIconGrid.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (FleetsScreenShipListItemController.<>o__42.<>p__0 == null)
							{
								FleetsScreenShipListItemController.<>o__42.<>p__0 = CallSite<Func<CallSite, object, CombatShipCouncilorGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CombatShipCouncilorGridItemController), typeof(FleetsScreenShipListItemController)));
							}
							FleetsScreenShipListItemController.<>o__42.<>p__0.Target(FleetsScreenShipListItemController.<>o__42.<>p__0, enumerator.Current).SetGridItem(list[num++]);
						}
					}
					this.shipCouncilorIconGrid.gameObject.SetActive(true);
				}
				if (!this.ship.isAlien)
				{
					this.shipOfficerIconGrid.SetListSize<ShipOfficerGridItemController>(this.ship.officers.Count, false, false);
					num = 0;
					List<TIOfficerState> list2 = this.ship.officers.OrderBy<TIOfficerState, int>((TIOfficerState x) => x.template.sortOrder).ToList<TIOfficerState>();
					using (IEnumerator<object> enumerator = this.shipOfficerIconGrid.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (FleetsScreenShipListItemController.<>o__42.<>p__1 == null)
							{
								FleetsScreenShipListItemController.<>o__42.<>p__1 = CallSite<Func<CallSite, object, ShipOfficerGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ShipOfficerGridItemController), typeof(FleetsScreenShipListItemController)));
							}
							FleetsScreenShipListItemController.<>o__42.<>p__1.Target(FleetsScreenShipListItemController.<>o__42.<>p__1, enumerator.Current).UpdateGridItem(list2[num++]);
						}
						goto IL_0381;
					}
				}
				this.shipOfficerIconGrid.SetListSize<ShipOfficerGridItemController>(0, false, false);
				IL_0381:
				this.shipLineObject.SetActive(true);
			}
		}

		// Token: 0x06004DC6 RID: 19910 RVA: 0x00216778 File Offset: 0x00214978
		private void UpdateFleet()
		{
			if (this.fleetDataDirty && this.fleet != null && this.controller.Canvas.enabled)
			{
				this.UpdateListItem(this.fleet);
			}
		}

		// Token: 0x06004DC7 RID: 19911 RVA: 0x002167AE File Offset: 0x002149AE
		private void ToggleCollapsed()
		{
			this.controller.ToggleFactionFleets(this.faction);
		}

		// Token: 0x06004DC8 RID: 19912 RVA: 0x002167C4 File Offset: 0x002149C4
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

		// Token: 0x06004DC9 RID: 19913 RVA: 0x00216844 File Offset: 0x00214A44
		public void OnOpenFleetButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			if (this.isGroupItem)
			{
				this.ToggleCollapsed();
				this.controller.UpdateFleetsList();
				return;
			}
			this.controller.fleetOpenedStatus[this.fleet] = !this.controller.fleetOpenedStatus[this.fleet];
			this.controller.UpdateFleetsList();
		}

		// Token: 0x06004DCA RID: 19914 RVA: 0x002168B1 File Offset: 0x00214AB1
		public void ShipButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.controller.ShowIndividualDataScreen(this.ship, true);
		}

		// Token: 0x06004DCB RID: 19915 RVA: 0x002168D1 File Offset: 0x00214AD1
		private void OnDestroy()
		{
			this.RemoveFleetListeners();
		}

		// Token: 0x04003125 RID: 12581
		private FleetsScreenController controller;

		// Token: 0x04003126 RID: 12582
		public TISpaceFleetState fleet;

		// Token: 0x04003127 RID: 12583
		public TISpaceShipState ship;

		// Token: 0x04003128 RID: 12584
		private TIFactionState faction;

		// Token: 0x04003129 RID: 12585
		public bool isGroupItem;

		// Token: 0x0400312A RID: 12586
		[Header("Ship Data")]
		public GameObject shipLineObject;

		// Token: 0x0400312B RID: 12587
		public Image nose;

		// Token: 0x0400312C RID: 12588
		public Image hull;

		// Token: 0x0400312D RID: 12589
		public Image tail;

		// Token: 0x0400312E RID: 12590
		public Image drive;

		// Token: 0x0400312F RID: 12591
		public Image radiator;

		// Token: 0x04003130 RID: 12592
		public TMP_Text shipName;

		// Token: 0x04003131 RID: 12593
		public TMP_Text shipClass;

		// Token: 0x04003132 RID: 12594
		public TMP_Text shipRole;

		// Token: 0x04003133 RID: 12595
		public TMP_Text shipCombatScore;

		// Token: 0x04003134 RID: 12596
		public TMP_Text shipAcceleration;

		// Token: 0x04003135 RID: 12597
		public TMP_Text shipDeltaV;

		// Token: 0x04003136 RID: 12598
		public ListManagerBase shipCouncilorIconGrid;

		// Token: 0x04003137 RID: 12599
		public TooltipTrigger shipSummaryTooltip;

		// Token: 0x04003138 RID: 12600
		public ListManagerBase shipOfficerIconGrid;

		// Token: 0x04003139 RID: 12601
		private bool fleetDataDirty;
	}
}
