using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000551 RID: 1361
	public class SeaMarkerController : SingleMarkerController
	{
		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x060023E1 RID: 9185 RVA: 0x000BEB02 File Offset: 0x000BCD02
		public IEnumerable<TIArmyState> Armies
		{
			get
			{
				return this.localArmies;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x060023E2 RID: 9186 RVA: 0x000BEB0A File Offset: 0x000BCD0A
		public IEnumerable<TIGameState> ArmyHandlers
		{
			get
			{
				return this.transportMarkers.Keys;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x060023E3 RID: 9187 RVA: 0x000BEB18 File Offset: 0x000BCD18
		public IEnumerable<TIFactionState> HandlerFactions
		{
			get
			{
				return from x in this.ArmyHandlers
					select x as TIFactionState into x
					where x != null
					select x;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060023E4 RID: 9188 RVA: 0x000BEB74 File Offset: 0x000BCD74
		public IEnumerable<TINationState> HandlerNations
		{
			get
			{
				return from x in this.ArmyHandlers
					select x as TINationState into x
					where x != null
					select x;
			}
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x000BEBCF File Offset: 0x000BCDCF
		public MarkerController GetMarkerController(TIFactionState faction)
		{
			if (!this.transportMarkers.ContainsKey(faction))
			{
				return null;
			}
			return this.transportMarkers[faction];
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x000BEBED File Offset: 0x000BCDED
		public MarkerController GetMarkerController(TINationState nation)
		{
			if (!this.transportMarkers.ContainsKey(nation))
			{
				return null;
			}
			return this.transportMarkers[nation];
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x000BEC0C File Offset: 0x000BCE0C
		public TIArmyState GetTopArmy(TIFactionState faction)
		{
			MarkerController markerController = this.GetMarkerController(faction);
			if (markerController != null)
			{
				return markerController.associatedState.ref_army;
			}
			return null;
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x000BEC38 File Offset: 0x000BCE38
		public TIArmyState GetTopArmy(TINationState nation)
		{
			MarkerController markerController = this.GetMarkerController(nation);
			if (markerController != null)
			{
				return markerController.associatedState.ref_army;
			}
			return null;
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x000BEC63 File Offset: 0x000BCE63
		public void MoveToFront(TIArmyState army)
		{
			if (!this.localArmies.Contains(army))
			{
				return;
			}
			this.localArmies.Remove(army);
			this.localArmies.Add(army);
			this.UpdateMarker();
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x000BEC94 File Offset: 0x000BCE94
		public override void InitializeWithRegion(RegionController regionController, MarkerContainerController container)
		{
			base.InitializeWithRegion(regionController, container);
			GameControl.eventManager.AddListener<MapActivationChangedEvent>(new EventManager.EventDelegate<MapActivationChangedEvent>(this.UpdateMarker), null, null, true, false);
			if (base.region.oceanType == WorldOceanType.Seasonal)
			{
				GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.OnMonthlyUpdate), "MonthlySeasonalUpdate", null, true, false);
			}
			GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.OnArmyEmbarks), base.region.ArmyEmbarkEventName, null, true, false);
			GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.OnArmyTransitsIn), base.region.ArmySeaTransitEventName, null, true, false);
			GameControl.eventManager.AddListener<ArmySeaTransits>(new EventManager.EventDelegate<ArmySeaTransits>(this.OnArmyTransitsOut), null, base.region, true, false);
			GameControl.eventManager.AddListener<ArmySeaTransitCancelled>(new EventManager.EventDelegate<ArmySeaTransitCancelled>(this.OnSeaTransitCancelled), null, base.region, true, false);
			GameControl.eventManager.AddListener<ArmyArrivesInRegion>(new EventManager.EventDelegate<ArmyArrivesInRegion>(this.OnArmyArrivesOnLand), null, base.region, false, false);
			GameControl.eventManager.AddListener<ArmyMajorStatusUpdate>(new EventManager.EventDelegate<ArmyMajorStatusUpdate>(this.OnArmyUpdated), null, base.region, false, false);
			this.localArmies = new List<TIArmyState>();
			this.transportMarkers = new Dictionary<TIGameState, MarkerController>();
			foreach (TIArmyState tiarmyState in GameStateManager.IterateByClass<TIArmyState>(true))
			{
				ArmySeaTransitStage armySeaTransitStage = tiarmyState.SeaTransitStage();
				if ((armySeaTransitStage == ArmySeaTransitStage.Sea_HomeRegion && tiarmyState.currentRegion == base.region) || (armySeaTransitStage == ArmySeaTransitStage.Sea_DestinationRegion && tiarmyState.CurrentOperations()[0].target.ref_region == base.region))
				{
					this.AddArmyToSeaZone(tiarmyState);
				}
			}
			this.UpdateMarker();
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x000BEE54 File Offset: 0x000BD054
		public void Update()
		{
			if (this.markerDataDirty)
			{
				this.UpdateMarker();
				this.markerDataDirty = false;
			}
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x000BEE6B File Offset: 0x000BD06B
		public void AttemptUpdateMarker()
		{
			if (base.gameObject.activeSelf)
			{
				this.markerDataDirty = true;
				return;
			}
			this.UpdateMarker();
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x000BEE88 File Offset: 0x000BD088
		private void AddArmyToSeaZone(TIArmyState army)
		{
			if (this.localArmies.Contains(army))
			{
				Log.Debug("SeaMarkerController.AddArmyToSeaZone: Tried to add duplicate army", Array.Empty<object>());
				return;
			}
			this.localArmies.Add(army);
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x000BEEB4 File Offset: 0x000BD0B4
		private void RemoveArmyFromSeaZone(TIArmyState army)
		{
			if (this.localArmies.Contains(army))
			{
				this.localArmies.Remove(army);
				this.UpdateMarker();
			}
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x000BEED7 File Offset: 0x000BD0D7
		private void OnSeaTransitCancelled(ArmySeaTransitCancelled e)
		{
			this.RemoveArmyFromSeaZone(e.army);
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x000BEEE5 File Offset: 0x000BD0E5
		private void OnArmyUpdated(ArmyMajorStatusUpdate e)
		{
			if (e.army.destroyed)
			{
				this.RemoveArmyFromSeaZone(e.army);
			}
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x000BEF00 File Offset: 0x000BD100
		private void OnArmyEmbarks(TimeEventStart e)
		{
			TIGameState eventObject = e.eventObject;
			TIArmyState tiarmyState = ((eventObject != null) ? eventObject.ref_army : null);
			if (tiarmyState != null && tiarmyState.SeaTransitStage() != ArmySeaTransitStage.None && e.eventObject2 == tiarmyState.CurrentOperations()[0].target)
			{
				this.AddArmyToSeaZone(tiarmyState);
				this.UpdateMarker();
				GameControl.eventManager.TriggerEvent(new ArmyStatusUpdate(tiarmyState, null), tiarmyState.armyStatusUpdateEventName, new object[] { tiarmyState });
			}
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x000BEF80 File Offset: 0x000BD180
		private void OnArmyTransitsIn(TimeEventStart e)
		{
			TIGameState eventObject = e.eventObject;
			TIArmyState tiarmyState = ((eventObject != null) ? eventObject.ref_army : null);
			if (tiarmyState != null && tiarmyState.SeaTransitStage() != ArmySeaTransitStage.None && tiarmyState.CurrentOperations()[0].target == base.region)
			{
				GameControl.eventManager.TriggerEvent(new ArmySeaTransits(tiarmyState, base.region), null, new object[] { tiarmyState.currentRegion });
				this.AddArmyToSeaZone(tiarmyState);
				this.UpdateMarker();
			}
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x000BF002 File Offset: 0x000BD202
		private void OnArmyTransitsOut(ArmySeaTransits e)
		{
			this.RemoveArmyFromSeaZone(e.army);
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x000BF010 File Offset: 0x000BD210
		private void OnArmyArrivesOnLand(ArmyArrivesInRegion e)
		{
			if (this.localArmies.Contains(e.army))
			{
				this.RemoveArmyFromSeaZone(e.army);
			}
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x000BF031 File Offset: 0x000BD231
		private void UpdateMarker(MapActivationChangedEvent e)
		{
			if (e.active)
			{
				this.AttemptUpdateMarker();
			}
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x000BF044 File Offset: 0x000BD244
		public override void UpdateMarker()
		{
			this.transportMarkers.Values.ToList<MarkerController>().ForEach(delegate(MarkerController x)
			{
				base.container.ManageMarkerStack(x, true, MarkerType.NavalTransport, base.region, "", -1, false);
			});
			this.transportMarkers.Clear();
			using (List<TIArmyState>.Enumerator enumerator = this.localArmies.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIArmyState army = enumerator.Current;
					if (army.CurrentOperations().Count != 0)
					{
						TIFactionState faction = army.faction;
						TIGameState tigameState = ((faction != null) ? faction.ref_gameState : null) ?? army.homeNation.ref_gameState;
						if (!this.transportMarkers.ContainsKey(tigameState))
						{
							this.transportMarkers[tigameState] = base.container.ManageMarkerStack(null, false, MarkerType.NavalTransport, base.region, "NavyTransport", -1, false);
							this.transportMarkers[tigameState].SetCentralIcon(army.GetTransportIcon());
							this.transportMarkers[tigameState].SetPrimaryIconBackground(army.GetIconBackgroundSprite, army.GetIconBackgroundResourceColor, ClearFlag.TurnOn);
							this.transportMarkers[tigameState].SetNationImage(army.homeNation.flag, ClearFlag.NoChange);
							this.transportMarkers[tigameState].SetPercentage(army.strength, (army.strength < 1f) ? ClearFlag.TurnOn : ClearFlag.TurnOff);
							this.transportMarkers[tigameState].SetPercentColor((army.strength < 0.5f) ? Color.red : Color.green);
							this.transportMarkers[tigameState].SetButtonPressed(new MarkerController.OnMarkerButtonPressed(this.OnSeaTransportClick));
							this.transportMarkers[tigameState].associatedState = army;
							this.transportMarkers[tigameState].SetHoverSpriteByFaction(army.faction);
							this.transportMarkers[tigameState].SetTopRightIcon(null, ClearFlag.TurnOff);
							if (tigameState.isFactionState)
							{
								this.transportMarkers[tigameState].SetArmyFactionImage(tigameState.ref_faction.factionIcon64, ClearFlag.TurnOn);
							}
							else
							{
								this.transportMarkers[tigameState].SetArmyFactionImage(null, ClearFlag.TurnOff);
							}
							int num = (tigameState.isNationState ? this.localArmies.Count<TIArmyState>((TIArmyState x) => x.homeNation == army.homeNation) : this.localArmies.Count<TIArmyState>((TIArmyState x) => x.faction == army.faction));
							if (num > 1)
							{
								this.transportMarkers[tigameState].SetNumber(num.ToString(), ClearFlag.TurnOn, false);
								this.transportMarkers[tigameState].SetCentralIconShadow(true);
							}
							else
							{
								this.transportMarkers[tigameState].SetNumber(string.Empty, ClearFlag.TurnOff, false);
								this.transportMarkers[tigameState].SetCentralIconShadow(false);
							}
							this.transportMarkers[tigameState].AssignAnimationToCentralIconSprite(army, false, true);
							this.transportMarkers[tigameState].StartAnimations("SeaMove");
							this.transportMarkers[tigameState].SetTooltip(() => this.SeaMarkertooltip(army.ref_faction));
							this.transportMarkers[tigameState].armyMovementArrowImage.enabled = true;
							GameObject armyMovementArrow = this.transportMarkers[tigameState].armyMovementArrow;
							Vector3 heading = ArmyMarkerController.GetHeading(army);
							armyMovementArrow.transform.localRotation = Quaternion.identity;
							float num2 = Vector3.SignedAngle(armyMovementArrow.transform.rotation * Vector3.up, heading, armyMovementArrow.transform.rotation * Vector3.forward);
							armyMovementArrow.transform.localRotation = Quaternion.AngleAxis(num2, Vector3.forward);
							TIRegionState tiregionState = army.CurrentOperations()[0].target as TIRegionState;
							this.transportMarkers[tigameState].armyMovementArrowImage.color = (army.FriendlyRegion(tiregionState) ? new Color32(91, 109, 133, byte.MaxValue) : new Color32(236, 33, 0, byte.MaxValue));
						}
					}
				}
			}
			this.UpdateIceMarker();
			base.container.Refresh();
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x000BF4B4 File Offset: 0x000BD6B4
		private void OnMonthlyUpdate(TimeEventStart e)
		{
			this.UpdateIceMarker();
		}

		// Token: 0x060023F8 RID: 9208 RVA: 0x000BF4BC File Offset: 0x000BD6BC
		private void UpdateIceMarker()
		{
			if (base.region.oceanType == WorldOceanType.Seasonal)
			{
				if (base.region.coastCurrentlyFrozen)
				{
					this.frozenMarker = base.container.ManageMarkerStack(this.frozenMarker, false, MarkerType.Frozen, base.region, "Frozen", -1, false);
					this.frozenMarker.SetCentralIcon("mapicons/ICO_geoscape_ice");
					this.frozenMarker.SetTooltip(() => Loc.T("UI.Markers.FrozenTip"));
					return;
				}
				if (this.frozenMarker != null)
				{
					this.frozenMarker = base.container.ManageMarkerStack(this.frozenMarker, true, MarkerType.Frozen, base.region, "Frozen", -1, false);
					return;
				}
			}
			else if (this.frozenMarker != null)
			{
				this.frozenMarker = base.container.ManageMarkerStack(this.frozenMarker, true, MarkerType.Frozen, base.region, "Frozen", -1, false);
				GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.OnMonthlyUpdate), "MonthlyUpdate");
			}
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x000BF5D0 File Offset: 0x000BD7D0
		private string SeaMarkertooltip(TIFactionState faction)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (TIArmyState tiarmyState in this.localArmies)
			{
				if (tiarmyState.faction == faction)
				{
					if (tiarmyState.faction == null)
					{
						stringBuilder.AppendLine(Loc.T("UI.Markers.NoFactionArmy", new object[]
						{
							tiarmyState.displayName,
							tiarmyState.homeNation.displayName,
							tiarmyState.strength.ToPercent("P0"),
							tiarmyState.GetAttackValue().ToString("N3")
						}));
						stringBuilder.Append("    ").AppendLine(tiarmyState.OperationDescription());
					}
					else
					{
						stringBuilder.AppendLine(Loc.T("UI.Markers.FactionArmy", new object[]
						{
							tiarmyState.displayName,
							tiarmyState.homeNation.displayName,
							tiarmyState.faction.displayNameCapitalizedWithColor,
							tiarmyState.strength.ToPercent("P0"),
							tiarmyState.GetAttackValue().ToString("N3")
						}));
						stringBuilder.Append("    ").AppendLine(tiarmyState.OperationDescription());
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x000BF748 File Offset: 0x000BD948
		private void OnSeaTransportClick(MarkerController controller)
		{
			TIArmyState ref_army = controller.associatedState.ref_army;
			this.localArmies = new List<TIArmyState>(this.localArmies).Except<TIArmyState>(new List<TIArmyState> { ref_army }).ToList<TIArmyState>();
			this.localArmies.Add(ref_army);
			this.UpdateMarker();
			TIArmyState tiarmyState = this.localArmies[0];
			SoundEffectController.PlaySelectSound(tiarmyState);
			GameControl.eventManager.TriggerEvent(new ArmyMapItemSelected(tiarmyState), null, Array.Empty<object>());
			if (controller.associatedState != null)
			{
				TIUtilities.GotoGameState(controller.associatedState, false, true, true, true, false, -1f);
			}
		}

		// Token: 0x04001AD6 RID: 6870
		private List<TIArmyState> localArmies;

		// Token: 0x04001AD7 RID: 6871
		private Dictionary<TIGameState, MarkerController> transportMarkers;

		// Token: 0x04001AD8 RID: 6872
		private bool markerDataDirty;

		// Token: 0x04001AD9 RID: 6873
		private MarkerController frozenMarker;
	}
}
