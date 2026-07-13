using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.SpaceCombat.UI
{
	// Token: 0x020009F8 RID: 2552
	public class PrecombatController : CanvasControllerBase, IHud, ICanvas
	{
		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x060061F2 RID: 25074 RVA: 0x002D6ABA File Offset: 0x002D4CBA
		// (set) Token: 0x060061F3 RID: 25075 RVA: 0x002D6AC2 File Offset: 0x002D4CC2
		public TISpaceCombatState combat { get; private set; }

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x060061F4 RID: 25076 RVA: 0x002D6ACB File Offset: 0x002D4CCB
		private TIHabState activePlayerHab
		{
			get
			{
				if (!(this.combat.hab != null) || !(this.combat.hab.ref_faction == base.activePlayer))
				{
					return null;
				}
				return this.combat.hab;
			}
		}

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x060061F5 RID: 25077 RVA: 0x002D6B0A File Offset: 0x002D4D0A
		private bool side0HabOnly
		{
			get
			{
				return this.combat.fleets[0] == null;
			}
		}

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x060061F6 RID: 25078 RVA: 0x002D6B1F File Offset: 0x002D4D1F
		private bool side1HabOnly
		{
			get
			{
				return this.combat.fleets[1] == null;
			}
		}

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x060061F7 RID: 25079 RVA: 0x002D6B34 File Offset: 0x002D4D34
		public bool activePlayerCombat
		{
			get
			{
				return this.combat.IncludesFaction(base.activePlayer);
			}
		}

		// Token: 0x060061F8 RID: 25080 RVA: 0x002D6B48 File Offset: 0x002D4D48
		public override void Initialize()
		{
			base.Initialize();
			GameControl.eventManager.AddListener<SpaceCombatInitiated>(new EventManager.EventDelegate<SpaceCombatInitiated>(this.OnCombatInitiated), null, null, false, false);
			GameControl.eventManager.AddListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.OnCombatComplete), null, null, false, false);
			GameControl.eventManager.AddListener<CombatSimulationUpdated>(new EventManager.EventDelegate<CombatSimulationUpdated>(this.OnCombatSimulationUpdated), null, null, false, false);
			this.precombatHeader.SetText(Loc.T("UI.Precombat.Header"));
			this.engageButtonText.SetText(Loc.T("UI.Precombat.Engage"));
			this.engageButtonDescription.SetText(Loc.T("UI.Precombat.EngageDetail"));
			this.acceptButtonText.SetText(Loc.T("UI.Precombat.Accept"));
			this.acceptButtonDescription.SetText(Loc.T("UI.Precombat.AcceptDetail"));
			this.evadeButtonText.SetText(Loc.T("UI.Precombat.Flee"));
			this.evadeButtonDescription.SetText(Loc.T("UI.Precombat.FleeDetail"));
			this.bidHeader.SetText(Loc.T("UI.Precombat.BiddingHeader"));
			this.autoResolveButtonText.SetText(Loc.T("UI.Precombat.Autoresolve"));
			this.closeButtonText.SetText(Loc.T("UI.Precombat.Close"));
			this.postCombatCloseButtonText.SetText(Loc.T("UI.Precombat.Close"));
			this.postCombatContinueText.SetText(Loc.T("UI.Notifications.ContinueButtonText"));
			this.postCombatGotoButtonText.SetText(Loc.T("UI.Notifications.GotoButtonText"));
			this.acceptAutoresolveButtonText.SetText(Loc.T("UI.Precombat.AcceptAutoresolve"));
			this.rejectAutoresolveButtonText.SetText(Loc.T("UI.Precombat.RejectAutoresolve"));
			this.addFightersButtonText.SetText(Loc.T("UI.Precombat.AddFightersButton"));
			this.addFightersButtonExplainer.SetText(Loc.T("UI.Precombat.AddFightersDetail", new object[] { TIGlobalConfig.globalConfig.boostInlineSpritePath }));
			this.STOFightersHeader.SetText(Loc.T("UI.Precombat.STOFightersHeader"));
			this.STOFightersExplainer.SetText(Loc.T("UI.Precombat.STOFightersExplainer"));
			this.STOFightersResetButtonText.SetText(Loc.T("UI.Precombat.STOFightersResetButtonText"));
			this.STOFightersLaunchEverybodyButtonText.SetText(Loc.T("UI.Precombat.STOFightersLaunchEverybodyButtonText"));
			this.STOFightersCloseButtonText.SetText(Loc.T("UI.Precombat.Confirm"));
			this.cancelAttackButtonText.SetText(Loc.T("UI.Precombat.CancelLaunch"));
			this.cancelAttackButtonExplainer.SetText(Loc.T("UI.Precombat.CancelLaunchExplainer"));
			this.postCombatUIObject.SetActive(false);
			this.STOFightersCanvasObject.SetActive(false);
		}

		// Token: 0x060061F9 RID: 25081 RVA: 0x002D6DCC File Offset: 0x002D4FCC
		public override void Refresh()
		{
			base.Refresh();
			if (this.progressBar.gameObject.activeInHierarchy)
			{
				float num = Mathf.Max(Mathf.Pow(this.combatProgress, 1f - this.combatProgress), 0.025f);
				float num2 = Mathf.Lerp(this.progressBar.anchorMin.x, 1f - this.progressBar.anchorMin.x, num);
				float num3 = Mathf.Lerp(this.progressBar.anchorMax.x, num2, Time.deltaTime * 1f);
				this.progressBar.anchorMax = new Vector2(num3, this.progressBar.anchorMax.y);
			}
		}

		// Token: 0x060061FA RID: 25082 RVA: 0x002D6E88 File Offset: 0x002D5088
		private void OnCombatInitiated(SpaceCombatInitiated e)
		{
			if (this.postCombatUIObject.activeSelf)
			{
				this.delayedCombatInitiationEvent = e;
				return;
			}
			this.postCombatUIObject.SetActive(false);
			this.extendedPursuitObject.SetActive(false);
			this.combat = e.combat;
			if (GameControl.control.skirmishMode)
			{
				this.preCombatUIObject.SetActive(false);
				return;
			}
			this.preCombatUIObject.SetActive(true);
			this.extendedPursuitToggle.SetIsOnWithoutNotify(false);
			if (this.activePlayerCombat)
			{
				TISpaceFleetState tispaceFleetState = this.combat.fleets[0];
				TIFactionState tifactionState = ((tispaceFleetState != null) ? tispaceFleetState.faction : null) ?? this.combat.hab.faction;
				TISpaceFleetState tispaceFleetState2 = this.combat.fleets[1];
				if (((tispaceFleetState2 != null) ? tispaceFleetState2.faction : null) == null)
				{
					TIFactionState faction = this.combat.hab.faction;
				}
				TIPromptQueueState.AddPromptStatic(base.activePlayer, this.combat, null, "PromptBeginCombat", 0);
				this.FillOutCombatData();
				base.gameTime.PreserveStrategySpeed();
				base.gameTime.Pause();
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CombatAlert", false, false);
				this.activePlayerFleet = ((tifactionState == base.activePlayer) ? this.combat.fleets[0] : this.combat.fleets[1]);
				this.otherFleet = ((tifactionState == base.activePlayer) ? this.combat.fleets[1] : this.combat.fleets[0]);
				this.OpenStanceUI();
				this.Show();
			}
			if (!this.combat.HaveStancesBeenSelected)
			{
				GameControl.eventManager.AddListener<CombatStanceSelected>(new EventManager.EventDelegate<CombatStanceSelected>(this.OnCombatStanceSelected), null, null, false, false);
				return;
			}
			if (this.combat.requiresBidding && !this.combat.HaveBidsBeenSubmitted)
			{
				GameControl.eventManager.AddListener<CombatBidSelected>(new EventManager.EventDelegate<CombatBidSelected>(this.OnCombatBidSelected), null, null, false, false);
				return;
			}
			this.EndPrecombatInteraction();
		}

		// Token: 0x060061FB RID: 25083 RVA: 0x002D7078 File Offset: 0x002D5278
		private void OnCombatStanceSelected(CombatStanceSelected e)
		{
			if (this.combat.HaveStancesBeenSelected)
			{
				this.FillOutCombatData();
				GameControl.eventManager.RemoveListener<CombatStanceSelected>(new EventManager.EventDelegate<CombatStanceSelected>(this.OnCombatStanceSelected), null);
				if (this.activePlayerCombat)
				{
					if (this.combat.requiresBidding)
					{
						this.OpenBiddingUI();
						return;
					}
					this.OpenResolutionUI();
					return;
				}
				else
				{
					if (this.combat.requiresBidding)
					{
						GameControl.eventManager.AddListener<CombatBidSelected>(new EventManager.EventDelegate<CombatBidSelected>(this.OnCombatBidSelected), null, null, false, false);
						return;
					}
					this.EndPrecombatInteraction();
				}
			}
		}

		// Token: 0x060061FC RID: 25084 RVA: 0x002D7100 File Offset: 0x002D5300
		private void OnCombatBidSelected(CombatBidSelected e)
		{
			if (this.combat.HaveBidsBeenSubmitted)
			{
				GameControl.eventManager.RemoveListener<CombatBidSelected>(new EventManager.EventDelegate<CombatBidSelected>(this.OnCombatBidSelected), null);
				if (this.activePlayerCombat)
				{
					this.OpenResolutionUI();
					return;
				}
				this.EndPrecombatInteraction();
			}
		}

		// Token: 0x060061FD RID: 25085 RVA: 0x002D713C File Offset: 0x002D533C
		private void FillOutFleetValues(TISpaceFleetState fleet1, TISpaceFleetState fleet2, TIHabState hab1, TIHabState hab2, bool envelop = false, List<TISpaceShipState> overrideShips = null, int overrideShipsFleet = -1)
		{
			if (fleet1 != null)
			{
				this.fleet1Header.SetText(fleet1.dummyFleet ? fleet1.GetDisplayName(base.activePlayer) : Loc.T("UI.Precombat.FleetName", new object[]
				{
					fleet1.faction.adjective,
					fleet1.GetDisplayName(base.activePlayer)
				}));
				this.fleet1Icon.sprite = fleet1.icon;
				if (overrideShips != null && overrideShipsFleet == 1)
				{
					this.fleet1ShipsCount.SetText(overrideShips.Count.ToString());
					this.fleet1CombatScore.SetText(TIUtilities.FormatBigNumber((double)overrideShips.Sum<TISpaceShipState>((TISpaceShipState x) => x.SpaceCombatValue(false, 0f)), 1, false));
					TMP_Text tmp_Text = this.fleet1DeltaV;
					string text = "UI.Fleets.SingleDV";
					object[] array = new object[1];
					array[0] = TIUtilities.FormatBigNumber((double)overrideShips.Min<TISpaceShipState>((TISpaceShipState x) => x.currentDeltaV_kps), 1, false);
					tmp_Text.SetText(Loc.T(text, array));
					this.fleet1Accel.SetText(FleetsScreenController.accelerationStr((double)overrideShips.Min<TISpaceShipState>((TISpaceShipState x) => x.pursuitAcceleration_gs), true, false, true));
					if (this.activePlayerFleet == fleet1)
					{
						this.currentBidValue.SetText(Loc.T("UI.Precombat.Ourbid", new object[] { TIUtilities.FormatBigOrSmallNumber(TISpaceCombatState.ExtendedDVBurn_kps(overrideShips, fleet1, fleet2, envelop), 1, 7, 0, false, false) }));
					}
					else
					{
						this.currentBidValue.SetText(Loc.T("UI.Precombat.Ourbid", new object[] { TIUtilities.FormatBigOrSmallNumber(this.deltaVBidSlider.value, 1, 7, 0, false, false) }));
					}
				}
				else
				{
					int num = fleet1.ships.Count;
					float num2 = fleet1.SpaceCombatValue();
					float num3 = fleet1.currentDeltaV_kps;
					float num4 = fleet1.pursuitAcceleration_gs;
					if (hab1 != null)
					{
						num2 += hab1.SpaceCombatValue();
					}
					if (this.showFleet1FighterTemplates)
					{
						if (this.combat.STOFighterPlans[fleet1.faction].Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count) > 0)
						{
							num += this.combat.STOFighterPlans[fleet1.faction].Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count);
							num2 += this.combat.STOFighterPlans[fleet1.faction].Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.fighter.TemplateSpaceCombatValue(false, -1f, 1f, false) * (float)x.Value.count);
							if (fleet1.ships.Count > 0)
							{
								num3 = Mathf.Min(num3, this.combat.STOFighterPlans[fleet1.faction].Where<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count > 0).Min<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.fighter.baseCruiseDeltaV_kps(false)));
								num4 = Mathf.Min(num4, this.combat.STOFighterPlans[fleet1.faction].Where<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count > 0).Min<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.fighter.baseCombatAcceleration_gs));
							}
							else
							{
								num3 = this.combat.STOFighterPlans[fleet1.faction].Where<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count > 0).Min<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.fighter.baseCruiseDeltaV_kps(false));
								num4 = this.combat.STOFighterPlans[fleet1.faction].Where<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count > 0).Min<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.fighter.baseCombatAcceleration_gs);
							}
						}
					}
					this.fleet1ShipsCount.SetText(num.ToString());
					string text2 = TIUtilities.FormatBigNumber((double)num2, 1, false);
					this.fleet1CombatScore.SetText(text2);
					this.fleet1DeltaV.SetText(Loc.T("UI.Fleets.SingleDV", new object[] { TIUtilities.FormatBigNumber((double)num3, 1, false) }));
					this.fleet1Accel.SetText(FleetsScreenController.accelerationStr((double)num4, true, false, true));
					if (this.activePlayerFleet == fleet1)
					{
						this.currentBidValue.SetText(Loc.T("UI.Precombat.Ourbid", new object[] { TIUtilities.FormatBigOrSmallNumber(this.deltaVBidSlider.value, 1, 7, 0, false, false) }));
					}
				}
			}
			else
			{
				this.fleet1Header.SetText(hab1.GetDisplayName(base.activePlayer));
				this.fleet1Icon.sprite = hab1.icon;
				this.fleet1ShipsCount.SetText("0");
				this.fleet1CombatScore.SetText(TIUtilities.FormatBigNumber((double)hab1.SpaceCombatValue(), 1, false));
				this.fleet1DeltaV.SetText(Loc.T("UI.Fleets.SingleDV", new object[] { "0" }));
				this.fleet1Accel.SetText(Loc.T("UI.Fleets.Accelgs", new object[] { "0" }));
			}
			if (fleet2 != null && (fleet2.ships.Count > 0 || this.combat.allowNoAttackingFleetAtInitialization))
			{
				this.fleet2Header.SetText(fleet2.dummyFleet ? fleet2.GetDisplayName(base.activePlayer) : Loc.T("UI.Precombat.FleetName", new object[]
				{
					fleet2.faction.adjective,
					fleet2.GetDisplayName(base.activePlayer)
				}));
				this.fleet2Icon.sprite = fleet2.icon;
				if (overrideShips != null && overrideShipsFleet == 2)
				{
					this.fleet2ShipsCount.SetText(overrideShips.Count.ToString());
					this.fleet2CombatScore.SetText(TIUtilities.FormatBigNumber((double)overrideShips.Sum<TISpaceShipState>((TISpaceShipState x) => x.SpaceCombatValue(false, 0f)), 1, false));
					TMP_Text tmp_Text2 = this.fleet2DeltaV;
					string text3 = "UI.Fleets.SingleDV";
					object[] array2 = new object[1];
					array2[0] = TIUtilities.FormatBigNumber((double)overrideShips.Min<TISpaceShipState>((TISpaceShipState x) => x.currentDeltaV_kps), 1, false);
					tmp_Text2.SetText(Loc.T(text3, array2));
					this.fleet2Accel.SetText(FleetsScreenController.accelerationStr((double)overrideShips.Min<TISpaceShipState>((TISpaceShipState x) => x.pursuitAcceleration_gs), true, false, true));
					if (this.activePlayerFleet == fleet2)
					{
						this.currentBidValue.SetText(Loc.T("UI.Precombat.Ourbid", new object[] { TIUtilities.FormatBigOrSmallNumber(TISpaceCombatState.ExtendedDVBurn_kps(overrideShips, fleet2, fleet1, envelop), 1, 7, 0, false, false) }));
						return;
					}
					this.currentBidValue.SetText(Loc.T("UI.Precombat.Ourbid", new object[] { TIUtilities.FormatBigOrSmallNumber(this.deltaVBidSlider.value, 1, 7, 0, false, false) }));
					return;
				}
				else
				{
					int num5 = fleet2.ships.Count;
					float num6 = fleet2.SpaceCombatValue();
					float num7 = fleet2.currentDeltaV_kps;
					float num8 = fleet2.pursuitAcceleration_gs;
					if (hab2 != null)
					{
						num6 += hab2.SpaceCombatValue();
					}
					if (this.showFleet2FighterTemplates)
					{
						if (this.combat.STOFighterPlans[fleet2.faction].Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count) > 0)
						{
							num5 += this.combat.STOFighterPlans[fleet2.faction].Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count);
							num6 += this.combat.STOFighterPlans[fleet2.faction].Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.fighter.TemplateSpaceCombatValue(false, -1f, 1f, false) * (float)x.Value.count);
							if (fleet2.ships.Count > 0)
							{
								num7 = Mathf.Min(num7, this.combat.STOFighterPlans[fleet2.faction].Where<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count > 0).Min<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.fighter.baseCruiseDeltaV_kps(false)));
								num8 = Mathf.Min(num8, this.combat.STOFighterPlans[fleet2.faction].Where<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count > 0).Min<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.fighter.baseCombatAcceleration_gs));
							}
							else
							{
								num7 = this.combat.STOFighterPlans[fleet2.faction].Where<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count > 0).Min<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.fighter.baseCruiseDeltaV_kps(false));
								num8 = this.combat.STOFighterPlans[fleet2.faction].Where<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count > 0).Min<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.fighter.baseCombatAcceleration_gs);
							}
						}
					}
					this.fleet2ShipsCount.SetText(num5.ToString());
					string text4 = TIUtilities.FormatBigNumber((double)num6, 1, false);
					this.fleet2CombatScore.SetText(text4);
					this.fleet2DeltaV.SetText(Loc.T("UI.Fleets.SingleDV", new object[] { TIUtilities.FormatBigNumber((double)num7, 1, false) }));
					this.fleet2Accel.SetText(FleetsScreenController.accelerationStr((double)num8, true, false, true));
					if (this.activePlayerFleet == fleet2)
					{
						this.currentBidValue.SetText(Loc.T("UI.Precombat.Ourbid", new object[] { TIUtilities.FormatBigOrSmallNumber(this.deltaVBidSlider.value, 1, 7, 0, false, false) }));
						return;
					}
				}
			}
			else
			{
				this.fleet2Header.SetText(this.combat.hab.GetDisplayName(base.activePlayer));
				this.fleet2Icon.sprite = this.combat.hab.icon;
				this.fleet2ShipsCount.SetText("0");
				this.fleet2CombatScore.SetText(TIUtilities.FormatBigNumber((double)this.combat.hab.SpaceCombatValue(), 1, false));
				this.fleet2DeltaV.SetText(Loc.T("UI.Fleets.SingleDV", new object[] { "0" }));
				this.fleet2Accel.SetText(Loc.T("UI.Fleets.Accelgs", new object[] { "0" }));
			}
		}

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x060061FE RID: 25086 RVA: 0x002D7CF0 File Offset: 0x002D5EF0
		private bool showFleet1FighterTemplates
		{
			get
			{
				TISpaceFleetState tispaceFleetState = this.combat.fleets[1];
				TISpaceFleetState tispaceFleetState2 = ((((tispaceFleetState != null) ? tispaceFleetState.faction : null) == base.activePlayer) ? this.combat.fleets[1] : this.combat.fleets[0]);
				if (this.combat.fightersInitialized || (!(tispaceFleetState2.faction == base.activePlayer) && !this.bidSelectionObject.activeInHierarchy && !this.resolutionSelectionObject.activeInHierarchy) || !this.combat.STOFighterPlans.ContainsKey(tispaceFleetState2.faction))
				{
					return false;
				}
				Dictionary<TINationState, PlannedFighters> dictionary = this.combat.STOFighterPlans[tispaceFleetState2.faction];
				if (dictionary == null)
				{
					return false;
				}
				return dictionary.Values.Sum<PlannedFighters>((PlannedFighters x) => x.count) > 0;
			}
		}

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x060061FF RID: 25087 RVA: 0x002D7DE0 File Offset: 0x002D5FE0
		private bool showFleet2FighterTemplates
		{
			get
			{
				TISpaceFleetState tispaceFleetState = this.combat.fleets[1];
				TISpaceFleetState tispaceFleetState2 = ((((tispaceFleetState != null) ? tispaceFleetState.faction : null) == base.activePlayer) ? this.combat.fleets[0] : this.combat.fleets[1]);
				if (this.combat.fightersInitialized || !(tispaceFleetState2 != null) || (!(tispaceFleetState2.faction == base.activePlayer) && !this.bidSelectionObject.activeInHierarchy && !this.resolutionSelectionObject.activeInHierarchy) || !this.combat.STOFighterPlans.ContainsKey(tispaceFleetState2.faction))
				{
					return false;
				}
				Dictionary<TINationState, PlannedFighters> dictionary = this.combat.STOFighterPlans[tispaceFleetState2.faction];
				if (dictionary == null)
				{
					return false;
				}
				return dictionary.Values.Sum<PlannedFighters>((PlannedFighters x) => x.count) > 0;
			}
		}

		// Token: 0x06006200 RID: 25088 RVA: 0x002D7EDC File Offset: 0x002D60DC
		public void FillOutCombatData()
		{
			TISpaceFleetState tispaceFleetState = this.combat.fleets[1];
			TISpaceFleetState tispaceFleetState2 = ((((tispaceFleetState != null) ? tispaceFleetState.faction : null) == base.activePlayer) ? this.combat.fleets[1] : this.combat.fleets[0]);
			TISpaceFleetState tispaceFleetState3 = this.combat.fleets[1];
			TISpaceFleetState tispaceFleetState4 = ((((tispaceFleetState3 != null) ? tispaceFleetState3.faction : null) == base.activePlayer) ? this.combat.fleets[0] : this.combat.fleets[1]);
			TIHabState tihabState = null;
			TIHabState tihabState2 = null;
			if (this.combat.hab != null)
			{
				if (tispaceFleetState2 != null)
				{
					TIHabState hab = this.combat.hab;
					if (((hab != null) ? hab.ref_faction : null) == tispaceFleetState2.faction)
					{
						goto IL_00D3;
					}
				}
				if (!(tispaceFleetState2 == null))
				{
					tihabState2 = this.combat.hab;
					goto IL_00ED;
				}
				IL_00D3:
				tihabState = this.combat.hab;
			}
			IL_00ED:
			this.FillOutFleetValues(tispaceFleetState2, tispaceFleetState4, tihabState, tihabState2, false, null, -1);
			ListManagerBase listManagerBase = this.fleet1List;
			int num = tispaceFleetState2.ships.Count + ((tihabState != null) ? 1 : 0);
			int num2;
			if (!this.showFleet1FighterTemplates)
			{
				num2 = 0;
			}
			else
			{
				num2 = this.combat.STOFighterPlans[tispaceFleetState2.faction].Values.Sum<PlannedFighters>((PlannedFighters x) => x.count);
			}
			listManagerBase.SetListSize<PrecombatShipListItemController>(num + num2, false, false);
			List<TIDataClass> list = new List<TIDataClass>();
			if (tihabState != null)
			{
				list.Add(tihabState);
			}
			if (tispaceFleetState2 != null)
			{
				List<TISpaceShipState> list2 = (from x in tispaceFleetState2.ships
					orderby x.hull.length_m descending, x.dryMass_kg descending
					select x).ToList<TISpaceShipState>();
				list.AddRange(list2);
			}
			if (this.showFleet1FighterTemplates)
			{
				foreach (TINationState tinationState in this.combat.STOFighterPlans[tispaceFleetState2.faction].Keys)
				{
					for (int i = 0; i < this.combat.STOFighterPlans[tispaceFleetState2.faction][tinationState].count; i++)
					{
						list.Add(this.combat.STOFighterPlans[tispaceFleetState2.faction][tinationState].fighter);
					}
				}
			}
			int num3 = 0;
			using (IEnumerator<object> enumerator2 = this.fleet1List.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (PrecombatController.<>o__117.<>p__0 == null)
					{
						PrecombatController.<>o__117.<>p__0 = CallSite<Func<CallSite, object, PrecombatShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PrecombatShipListItemController), typeof(PrecombatController)));
					}
					PrecombatShipListItemController precombatShipListItemController = PrecombatController.<>o__117.<>p__0.Target(PrecombatController.<>o__117.<>p__0, enumerator2.Current);
					precombatShipListItemController.SetListItem(list[num3++]);
					precombatShipListItemController.SetListItemShading(false);
				}
			}
			ListManagerBase listManagerBase2 = this.fleet2List;
			int num4 = ((tispaceFleetState4 != null) ? tispaceFleetState4.ships.Count : 0) + ((tihabState2 != null) ? 1 : 0);
			int num5;
			if (!this.showFleet2FighterTemplates)
			{
				num5 = 0;
			}
			else
			{
				num5 = this.combat.STOFighterPlans[tispaceFleetState4.faction].Values.Sum<PlannedFighters>((PlannedFighters x) => x.count);
			}
			listManagerBase2.SetListSize<PrecombatShipListItemController>(num4 + num5, false, false);
			num3 = 0;
			List<TIGameState> list3 = new List<TIGameState>();
			if (tihabState2 != null)
			{
				list3.Add(tihabState2);
			}
			if (tispaceFleetState4 != null)
			{
				List<TISpaceShipState> list4 = (from x in tispaceFleetState4.ships
					orderby x.hull.length_m descending, x.dryMass_kg descending
					select x).ToList<TISpaceShipState>();
				list3.AddRange(list4);
			}
			if (this.showFleet2FighterTemplates)
			{
				foreach (TINationState tinationState2 in this.combat.STOFighterPlans[tispaceFleetState4.faction].Keys)
				{
					for (int j = 0; j < this.combat.STOFighterPlans[tispaceFleetState4.faction][tinationState2].count; j++)
					{
						list.Add(this.combat.STOFighterPlans[tispaceFleetState4.faction][tinationState2].fighter);
					}
				}
			}
			using (IEnumerator<object> enumerator2 = this.fleet2List.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (PrecombatController.<>o__117.<>p__1 == null)
					{
						PrecombatController.<>o__117.<>p__1 = CallSite<Func<CallSite, object, PrecombatShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PrecombatShipListItemController), typeof(PrecombatController)));
					}
					PrecombatController.<>o__117.<>p__1.Target(PrecombatController.<>o__117.<>p__1, enumerator2.Current).SetListItem(list3[num3++]);
				}
			}
		}

		// Token: 0x06006201 RID: 25089 RVA: 0x002D8460 File Offset: 0x002D6660
		public void OpenStanceUI()
		{
			this.stanceSelectionObject.SetActive(true);
			this.acceptButton.interactable = false;
			this.evadeButton.interactable = false;
			this.engageButton.interactable = false;
			using (List<CombatStance>.Enumerator enumerator = this.combat.allowedStances[base.activePlayer].GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					switch (enumerator.Current)
					{
					case CombatStance.Pursue:
						this.engageButton.interactable = true;
						break;
					case CombatStance.Defend:
						this.acceptButton.interactable = true;
						break;
					case CombatStance.Evade:
						this.evadeButton.interactable = true;
						break;
					}
				}
			}
			this.bidSelectionObject.SetActive(false);
			this.resolutionSelectionObject.SetActive(false);
			this.STOFightersCanvasObject.SetActive(false);
			if (this.combat.STOFighterEligibleCombat(base.activePlayer))
			{
				this.addFightersButton.gameObject.SetActive(true);
				if (this.combat.CanContributeSTOFightersToCombat(base.activePlayer))
				{
					this.InitSTOFighterController(base.activePlayer);
					this.addFightersButton.interactable = true;
					GameObject gameObject = this.cancelAttackButton.gameObject;
					bool flag;
					if (this.combat.attacker.faction == base.activePlayer && this.combat.allowNoAttackingFleetAtInitialization)
					{
						flag = this.combat.attacker.ships.Where<TISpaceShipState>((TISpaceShipState x) => !x.hull.simpleHull).Count<TISpaceShipState>() == 0;
					}
					else
					{
						flag = false;
					}
					gameObject.SetActive(flag);
				}
				else
				{
					this.addFightersButton.interactable = false;
					this.cancelAttackButton.gameObject.SetActive(false);
				}
			}
			else
			{
				this.addFightersButton.gameObject.SetActive(false);
				this.cancelAttackButton.gameObject.SetActive(false);
			}
			TIFactionState tifactionState = this.combat.factions.First<TIFactionState>((TIFactionState x) => x != GameControl.control.activePlayer);
			if (this.combat.CanContributeSTOFightersToCombat(tifactionState))
			{
				if (this.combat.FleetFor(tifactionState).dummyFleet)
				{
					this.enemyFighterNotes.SetText(Loc.T("UI.Precombat.EmptyFighters"));
				}
				else
				{
					this.enemyFighterNotes.SetText(Loc.T("UI.Precombat.PossibleFighters"));
				}
				this.enemyFighterNotesObject.SetActive(true);
				return;
			}
			this.enemyFighterNotesObject.SetActive(false);
		}

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06006202 RID: 25090 RVA: 0x002D86F8 File Offset: 0x002D68F8
		private bool extendedPursuit
		{
			get
			{
				return this.extendedPursuitToggle.isOn && this.attackerPursuitShipsToForceCombat.Count > 0;
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06006203 RID: 25091 RVA: 0x002D8717 File Offset: 0x002D6917
		private CombatStance extensionStance
		{
			get
			{
				if (!this.extendedPursuit)
				{
					return CombatStance.NotYetSet;
				}
				if (!this.envelop)
				{
					return CombatStance.ExtendedPursuit_Stretch;
				}
				return CombatStance.ExtendedPursuit_Envelop;
			}
		}

		// Token: 0x06006204 RID: 25092 RVA: 0x002D8730 File Offset: 0x002D6930
		public void OpenBiddingUI()
		{
			this.attackerPursuitShipsToForceCombat.Clear();
			this.bidSubmitButtonText.SetText(Loc.T("UI.Precombat.SubmitBid"));
			GameControl.eventManager.AddListener<CombatBidSelected>(new EventManager.EventDelegate<CombatBidSelected>(this.OnCombatBidSelected), null, null, false, false);
			bool flag = this.combat.stances[base.activePlayer] == CombatStance.Evade;
			this.bidDetail.SetText(Loc.T(flag ? "UI.Precombat.WereFleeing" : "UI.Precombat.WereChasing", new object[] { TISpaceCombatState.GetPursuitDistance_m(this.combat.fleets[0], this.combat.fleets[1]) / 1000f }));
			this.stanceSelectionObject.SetActive(false);
			this.bidSelectionObject.SetActive(true);
			this.resolutionSelectionObject.SetActive(false);
			this.sliderObject.SetActive(true);
			this.maxBidInfoObject.SetActive(true);
			this.currentDVBid_kps = 0f;
			this.deltaVBidSlider.value = 0f;
			this.currentBidValue.SetText(Loc.T("UI.Precombat.Ourbid", new object[] { TIUtilities.FormatBigOrSmallNumber(this.deltaVBidSlider.value, 1, 7, 0, false, false) }));
			TISpaceFleetState tispaceFleetState = this.combat.FleetFor(base.activePlayer);
			TISpaceFleetState tispaceFleetState2 = this.combat.FleetAgainst(base.activePlayer);
			this.maxDVBid_kps = this.combat.MaxDVBidForPursuit_mps(tispaceFleetState, tispaceFleetState2) / 1000f;
			this.deltaVBidSlider.maxValue = this.maxDVBid_kps;
			this.biddingTip.SetText("BodyText", TISpaceCombatState.UseFixedPursuitDistance ? Loc.T("UI.Precombat.ChaseMechanics_Fixed", new object[] { (-0.001f).ToString("N0") }) : Loc.T("UI.Precombat.ChaseMechanics", new object[]
			{
				200f.ToString("N0"),
				(TISpaceCombatState.GetPursuitDistance_m(tispaceFleetState, tispaceFleetState2) / 1000f).ToString("N0")
			}));
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Precombat.AvailableKps", new object[] { TIUtilities.FormatBigOrSmallNumber(this.maxDVBid_kps, 1, 7, 0, false, false) }));
			bool flag2 = TISpaceCombatState.OnTieBidDoesTheFirstFleetWin(tispaceFleetState, tispaceFleetState2);
			this.envelop = false;
			if (flag && flag2)
			{
				this.attackerPursuitShipsToForceCombat = TISpaceCombatState.PursuerSubsetThatCanCatchEnemyFleet(tispaceFleetState2, tispaceFleetState, out this.envelop);
			}
			else if (!flag && !flag2)
			{
				this.attackerPursuitShipsToForceCombat = TISpaceCombatState.PursuerSubsetThatCanCatchEnemyFleet(tispaceFleetState, tispaceFleetState2, out this.envelop);
			}
			if (flag2)
			{
				if (flag)
				{
					stringBuilder.Append(TIUtilities.GreenLine(Loc.T("UI.Precombat.AlwaysFlee")));
					if (this.attackerPursuitShipsToForceCombat.Count > 0)
					{
						this.extendedPursuitObject.SetActive(true);
						this.extendedPursuitToggleObject.SetActive(false);
						this.extendedPursuitWarningRightIconObject.SetActive(true);
						this.extendedPursuitText.SetText(this.envelop ? Loc.T("UI.Precombat.AIExtendedPursuitEnvelop") : Loc.T("UI.Precombat.AIExtendedPursuitNormal"));
					}
				}
				else
				{
					stringBuilder.Append(TIUtilities.GreenLine(Loc.T("UI.Precombat.AlwaysCombat")));
				}
			}
			else if (flag)
			{
				stringBuilder.Append(TIUtilities.RedLine(Loc.T("UI.Precombat.EnemyAlwaysCombat")));
			}
			else
			{
				stringBuilder.Append(TIUtilities.RedLine(Loc.T("UI.Precombat.EnemyAlwaysFlee")));
				if (this.attackerPursuitShipsToForceCombat.Count > 0)
				{
					this.extendedPursuitObject.SetActive(true);
					this.extendedPursuitToggleObject.SetActive(true);
					this.extendedPursuitToggle.isOn = false;
					this.extendedPursuitWarningRightIconObject.SetActive(false);
					this.extendedPursuitText.SetText(this.envelop ? Loc.T("UI.Precombat.ExtendedPursuitEnvelop", new object[] { Loc.T("UI.Precombat.Pincer") }) : Loc.T("UI.Precombat.ExtendedPursuitNormal", new object[] { Loc.T("UI.Precombat.Pincer") }));
				}
			}
			this.maxBidValue.SetText(stringBuilder.ToString());
		}

		// Token: 0x06006205 RID: 25093 RVA: 0x002D8B1C File Offset: 0x002D6D1C
		public void OnDVSliderSet()
		{
			this.currentDVBid_kps = this.deltaVBidSlider.value;
			this.currentBidValue.SetText(Loc.T("UI.Precombat.Ourbid", new object[] { TIUtilities.FormatBigOrSmallNumber(this.deltaVBidSlider.value, 1, 7, 0, false, false) }));
		}

		// Token: 0x06006206 RID: 25094 RVA: 0x002D8B70 File Offset: 0x002D6D70
		public void OnExtendedPursuitToggleChanged()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			if (this.extendedPursuitToggle.isOn)
			{
				this.deltaVBidSlider.value = this.maxDVBid_kps;
				this.sliderObject.SetActive(false);
				this.maxBidInfoObject.SetActive(false);
				using (IEnumerator<object> enumerator = this.fleet1List.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (PrecombatController.<>o__129.<>p__0 == null)
						{
							PrecombatController.<>o__129.<>p__0 = CallSite<Func<CallSite, object, PrecombatShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PrecombatShipListItemController), typeof(PrecombatController)));
						}
						PrecombatShipListItemController precombatShipListItemController = PrecombatController.<>o__129.<>p__0.Target(PrecombatController.<>o__129.<>p__0, enumerator.Current);
						precombatShipListItemController.SetListItemShading(!this.attackerPursuitShipsToForceCombat.Contains(precombatShipListItemController.gameState));
					}
				}
				this.bidSubmitButtonText.SetText(Loc.T("UI.Precombat.Pincer"));
				this.FillOutFleetValues(this.activePlayerFleet, this.otherFleet, this.activePlayerHab, (this.combat.hab != null && this.combat.hab.faction != base.activePlayer) ? this.combat.hab : null, this.envelop, this.attackerPursuitShipsToForceCombat, 1);
				return;
			}
			using (IEnumerator<object> enumerator = this.fleet1List.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (PrecombatController.<>o__129.<>p__1 == null)
					{
						PrecombatController.<>o__129.<>p__1 = CallSite<Func<CallSite, object, PrecombatShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PrecombatShipListItemController), typeof(PrecombatController)));
					}
					PrecombatController.<>o__129.<>p__1.Target(PrecombatController.<>o__129.<>p__1, enumerator.Current).SetListItemShading(false);
				}
			}
			this.FillOutFleetValues(this.activePlayerFleet, this.otherFleet, this.activePlayerHab, (this.combat.hab != null && this.combat.hab.faction != base.activePlayer) ? this.combat.hab : null, false, null, -1);
			this.sliderObject.SetActive(true);
			this.maxBidInfoObject.SetActive(true);
			this.bidSubmitButtonText.SetText(Loc.T("UI.Precombat.SubmitBid"));
		}

		// Token: 0x06006207 RID: 25095 RVA: 0x002D8DD0 File Offset: 0x002D6FD0
		public void OpenResolutionUI()
		{
			if (this.combat.combatOccurs)
			{
				this.playBattleButtonText.SetText(Loc.T(this.activePlayerCombat ? "UI.Precombat.InitiateCombat" : "UI.Precombat.Watch"));
				this.autoResolveButton.SetActive(true);
				this.liveResolveButton.SetActive(true);
				this.closeButton.SetActive(false);
				if (this.combat.requiresBidding)
				{
					foreach (KeyValuePair<TIFactionState, CombatStance> keyValuePair in this.combat.stances)
					{
						Debug.Log(keyValuePair.Key.displayName + ": " + keyValuePair.Value.ToString());
					}
					TISpaceFleetState _chasingFleet = this.combat.chasingFleet;
					TISpaceFleetState tispaceFleetState = this.combat.fleets.FirstOrDefault<TISpaceFleetState>((TISpaceFleetState x) => x.faction != _chasingFleet.faction);
					float num = this.combat.PrecombatDVSpend_kps(_chasingFleet.ships[0], _chasingFleet, tispaceFleetState, this.attackerPursuitShipsToForceCombat);
					float num2 = this.combat.PrecombatDVSpend_kps(tispaceFleetState.ships[0], _chasingFleet, tispaceFleetState, this.attackerPursuitShipsToForceCombat);
					StringBuilder stringBuilder = new StringBuilder();
					if (num == num2)
					{
						stringBuilder.AppendLine(Loc.T("UI.Precombat.Chase", new object[]
						{
							tispaceFleetState.GetDisplayName(base.activePlayer),
							_chasingFleet.GetDisplayName(base.activePlayer),
							Loc.T("UI.Precombat.Spent", new object[] { TIUtilities.FormatBigOrSmallNumber(num, 1, 7, 0, false, false) })
						}));
					}
					else
					{
						stringBuilder.AppendLine(Loc.T("UI.Precombat.Chase", new object[]
						{
							tispaceFleetState.GetDisplayName(base.activePlayer),
							_chasingFleet.GetDisplayName(base.activePlayer),
							Loc.T("UI.Precombat.SpentDiff", new object[]
							{
								TIUtilities.FormatBigOrSmallNumber(num, 1, 7, 0, false, false),
								TIUtilities.FormatBigOrSmallNumber(num2, 1, 7, 0, false, false)
							})
						}));
					}
					if (this.combat.stances[_chasingFleet.faction] == CombatStance.ExtendedPursuit_Stretch)
					{
						stringBuilder.AppendLine().AppendLine(Loc.T("UI.Precombat.SuccessStretch"));
					}
					else if (this.combat.stances[_chasingFleet.faction] == CombatStance.ExtendedPursuit_Envelop)
					{
						stringBuilder.AppendLine().AppendLine(Loc.T("UI.Precombat.SuccessEnvelop"));
					}
					this.preCombatResults.SetText(stringBuilder.ToString());
				}
				else
				{
					StringBuilder stringBuilder2 = new StringBuilder(Loc.T("UI.Precombat.Battle"));
					if (this.activePlayerCombat && this.combat.hab != null)
					{
						if (this.combat.hab.faction != base.activePlayer)
						{
							if (this.combat.hab.SpaceCombatValue() > 0f)
							{
								stringBuilder2.AppendLine(Loc.T("UI.Precombat.EnemyArmedHab", new object[] { this.combat.hab.GetDisplayName(base.activePlayer) }));
							}
							else if (this.combat.fleets.Any<TISpaceFleetState>((TISpaceFleetState x) => ((x != null) ? x.faction : null) != this.combat.attacker.faction && x != null && x.ships.Count > 0))
							{
								stringBuilder2.AppendLine(Loc.T("UI.Precombat.EnemyUnarmedHab", new object[] { this.combat.hab.GetDisplayName(base.activePlayer) }));
							}
							else
							{
								TISpaceFleetState tispaceFleetState2 = this.combat.FleetFor(base.activePlayer);
								bool flag;
								if (tispaceFleetState2 == null)
								{
									flag = false;
								}
								else
								{
									flag = tispaceFleetState2.ships.All<TISpaceShipState>((TISpaceShipState x) => x.hull.simpleHull);
								}
								if (flag)
								{
									stringBuilder2 = new StringBuilder(Loc.T("UI.Precombat.EnemyUnarmedHab_3", new object[] { this.combat.hab.GetDisplayName(base.activePlayer) }));
								}
								else
								{
									stringBuilder2 = new StringBuilder(Loc.T("UI.Precombat.EnemyUnarmedHab_2", new object[] { this.combat.hab.GetDisplayName(base.activePlayer) }));
								}
								this.autoResolveButton.SetActive(false);
								this.liveResolveButton.SetActive(false);
								this.closeButton.SetActive(true);
							}
						}
						else if (this.combat.hab.ActiveCombatModules().Count == 0)
						{
							if (!this.combat.fleets.None<TISpaceFleetState>((TISpaceFleetState x) => ((x != null) ? x.faction : null) == this.combat.hab.faction))
							{
								TISpaceFleetState tispaceFleetState3 = this.combat.FleetFor(this.combat.hab.faction);
								if (tispaceFleetState3 == null || tispaceFleetState3.ships.Count != 0)
								{
									goto IL_0507;
								}
							}
							stringBuilder2 = new StringBuilder(Loc.T("UI.Precombat.BattleButNoDefenders"));
							this.autoResolveButton.SetActive(false);
							this.liveResolveButton.SetActive(false);
							this.closeButton.SetActive(true);
						}
					}
					IL_0507:
					this.preCombatResults.SetText(stringBuilder2.ToString());
				}
			}
			else
			{
				this.autoResolveButton.SetActive(false);
				this.liveResolveButton.SetActive(false);
				this.closeButton.SetActive(true);
				if (this.combat.requiresBidding)
				{
					TISpaceFleetState chasingFleet = this.combat.chasingFleet;
					TISpaceFleetState fleeingFleet = this.combat.fleeingFleet;
					if (this.combat.precombatDuration_s > 0.0)
					{
						TIDateTime tidateTime = TITimeState.Now();
						tidateTime.AddSeconds(this.combat.precombatDuration_s);
						this.preCombatResults.SetText(Loc.T("UI.Precombat.Fled", new object[]
						{
							fleeingFleet.GetDisplayName(base.activePlayer),
							chasingFleet.GetDisplayName(base.activePlayer),
							Loc.T("UI.Precombat.Spent", new object[] { TIUtilities.FormatBigOrSmallNumber(this.combat.LowestPursuitDVBid_kps, 1, 7, 0, false, false) }),
							Loc.T("UI.Precombat.PostChase", new object[] { tidateTime.ToShortTimeString() })
						}));
					}
					else
					{
						this.preCombatResults.SetText(Loc.T("UI.Precombat.Fled", new object[]
						{
							this.combat.fleeingFleet.GetDisplayName(base.activePlayer),
							chasingFleet.GetDisplayName(base.activePlayer),
							Loc.T("UI.Precombat.Spent", new object[] { TIUtilities.FormatBigOrSmallNumber(this.combat.LowestPursuitDVBid_kps, 1, 7, 0, false, false) }),
							string.Empty
						}));
						if (fleeingFleet.faction.isActivePlayer && !chasingFleet.faction.IsActiveHumanFaction)
						{
							fleeingFleet.faction.UnlockAchievement("escapeAlienFleet");
						}
					}
				}
				else
				{
					this.preCombatResults.SetText(Loc.T("UI.Precombat.NoBattle"));
				}
			}
			this.stanceSelectionObject.SetActive(false);
			this.bidSelectionObject.SetActive(false);
			this.resolutionSelectionObject.SetActive(true);
		}

		// Token: 0x06006208 RID: 25096 RVA: 0x002D94F4 File Offset: 0x002D76F4
		public void MinimizePreCombatButtonPressed()
		{
			this.preCombatBodyObject.SetActive(!this.preCombatBodyObject.activeSelf);
			if (this.preCombatBodyObject.activeSelf)
			{
				TIUtilities.UpdateButtonSpritesPlusMinus(this.minimizePrecombatButton, false, false);
				this.preCombatCanvas.sortingOrder = 15;
				return;
			}
			TIUtilities.UpdateButtonSpritesPlusMinus(this.minimizePrecombatButton, true, false);
			this.preCombatCanvas.sortingOrder = 9;
		}

		// Token: 0x06006209 RID: 25097 RVA: 0x002D955C File Offset: 0x002D775C
		public void StanceSubmit(int stanceValue)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			base.activePlayer.playerControl.StartAction(new SelectCombatStance(this.combat, base.activePlayer, (CombatStance)stanceValue));
		}

		// Token: 0x0600620A RID: 25098 RVA: 0x002D958C File Offset: 0x002D778C
		public void BidSubmit()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			base.activePlayer.playerControl.StartAction(new SelectCombatBid(this.combat, base.activePlayer, this.currentDVBid_kps, this.extensionStance, this.attackerPursuitShipsToForceCombat));
		}

		// Token: 0x0600620B RID: 25099 RVA: 0x002D95D8 File Offset: 0x002D77D8
		public void AutoresolveSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.EndPrecombatInteraction();
		}

		// Token: 0x0600620C RID: 25100 RVA: 0x002D95EC File Offset: 0x002D77EC
		public void LiveResolveSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			TIPromptQueueState.RemovePromptStatic(base.activePlayer, this.combat, null, "PromptBeginCombat", 0);
			this.combat.autoresolve = false;
			this.EndPrecombatInteraction();
		}

		// Token: 0x0600620D RID: 25101 RVA: 0x002D9624 File Offset: 0x002D7824
		public void CloseResolveSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseLarge", false, false);
			TIPromptQueueState.RemovePromptStatic(base.activePlayer, this.combat, null, "PromptBeginCombat", 0);
			this.EndPrecombatInteraction();
		}

		// Token: 0x0600620E RID: 25102 RVA: 0x002D9650 File Offset: 0x002D7850
		public void CancelAttackButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseLarge", false, false);
			this.OnClearAllFighterPlans();
			TIPromptQueueState.RemovePromptStatic(base.activePlayer, null, this.combat, "PromptSelectSpaceCombatStance", 0);
			TIPromptQueueState.RemovePromptStatic(base.activePlayer, this.combat, null, "PromptBeginCombat", 0);
			this.preCombatUIObject.SetActive(false);
			this.Hide();
			this.combat.CancelCombat();
			this.combat = null;
			TIUtilities.GotoGameState(GameStateManager.Earth(), false, true, true, false, true, -1f);
		}

		// Token: 0x0600620F RID: 25103 RVA: 0x002D96D8 File Offset: 0x002D78D8
		private void EndPrecombatInteraction()
		{
			if (this.combat != null)
			{
				GameControl.eventManager.TriggerEvent(new PrecombatComplete(this.combat), null, Array.Empty<object>());
				this.preCombatUIObject.SetActive(false);
				this.Hide();
			}
			this.progressBar.anchorMax = new Vector2(this.progressBar.anchorMin.x, this.progressBar.anchorMax.y);
		}

		// Token: 0x06006210 RID: 25104 RVA: 0x002D9750 File Offset: 0x002D7950
		public float AvailableBoostWithFighterPlan(TIFactionState faction)
		{
			return faction.GetCurrentResourceAmount(FactionResource.Boost) - this.STOFighterPlan.Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.boostCost);
		}

		// Token: 0x06006211 RID: 25105 RVA: 0x002D9784 File Offset: 0x002D7984
		public void UpdateSTOFighterTotals()
		{
			this.STOFightersTotalCount.SetText(this.STOFighterPlan.Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count).ToString("N0") + "/" + base.activePlayer.EarthSTOFightersAvailable.ToString("N0"));
			this.STOFightersTotalBoostSpend.SetText(this.STOFighterPlan.Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.boostCost).ToString("N1"));
			Selectable selectable = this.engageButton;
			bool flag;
			if (this.combat.allowedStances[base.activePlayer].Contains(CombatStance.Pursue))
			{
				if (this.combat.allowNoAttackingFleetAtInitialization)
				{
					if (this.STOFighterPlan.Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count) <= 0)
					{
						TISpaceFleetState fleet = this.combat.GetFleet(base.activePlayer);
						flag = fleet != null && fleet.ships.Count > 0;
						goto IL_012F;
					}
				}
				flag = true;
			}
			else
			{
				flag = false;
			}
			IL_012F:
			selectable.interactable = flag;
			Selectable selectable2 = this.acceptButton;
			bool flag2;
			if (this.combat.allowedStances[base.activePlayer].Contains(CombatStance.Defend))
			{
				if (this.combat.allowNoAttackingFleetAtInitialization)
				{
					if (this.STOFighterPlan.Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count) <= 0 && !(this.combat.attacker.faction != base.activePlayer))
					{
						TISpaceFleetState fleet2 = this.combat.GetFleet(base.activePlayer);
						flag2 = fleet2 != null && fleet2.ships.Count > 0;
						goto IL_01DD;
					}
				}
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			IL_01DD:
			selectable2.interactable = flag2;
			this.UpdateAllSTOFighterButtons();
		}

		// Token: 0x06006212 RID: 25106 RVA: 0x002D997C File Offset: 0x002D7B7C
		public void UpdateAllSTOFighterButtons()
		{
			if (this.STOFighterPlan.Sum<KeyValuePair<TINationState, PlannedFighters>>((KeyValuePair<TINationState, PlannedFighters> x) => x.Value.count) > 0)
			{
				using (IEnumerator<object> enumerator = this.STONationsLaunchList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (PrecombatController.<>o__142.<>p__0 == null)
						{
							PrecombatController.<>o__142.<>p__0 = CallSite<Func<CallSite, object, STOFighterNationListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(STOFighterNationListItemController), typeof(PrecombatController)));
						}
						PrecombatController.<>o__142.<>p__0.Target(PrecombatController.<>o__142.<>p__0, enumerator.Current).SetButtons();
					}
				}
			}
		}

		// Token: 0x06006213 RID: 25107 RVA: 0x002D9A34 File Offset: 0x002D7C34
		public void OnClick_OpenSTOFIghterControllerButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.OpenSTOFighterController(GameControl.control.activePlayer);
		}

		// Token: 0x06006214 RID: 25108 RVA: 0x002D9A52 File Offset: 0x002D7C52
		public void OpenSTOFighterController(TIFactionState faction)
		{
			this.STOFightersCanvasObject.SetActive(true);
		}

		// Token: 0x06006215 RID: 25109 RVA: 0x002D9A60 File Offset: 0x002D7C60
		public void InitSTOFighterController(TIFactionState faction)
		{
			this.STOFighterPlan = new Dictionary<TINationState, PlannedFighters>();
			List<TINationState> list = (from x in faction.executiveNations
				where x.numSTOFighters > 0
				orderby x.GDP descending
				select x).ToList<TINationState>();
			this.STONationsLaunchList.SetListSize<STOFighterNationListItemController>(list.Count<TINationState>(), false, false);
			int num = 0;
			List<TIShipWeaponTemplate> list2 = faction.AllowedFighterHullWeapons();
			using (IEnumerator<object> enumerator = this.STONationsLaunchList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (PrecombatController.<>o__145.<>p__0 == null)
					{
						PrecombatController.<>o__145.<>p__0 = CallSite<Func<CallSite, object, STOFighterNationListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(STOFighterNationListItemController), typeof(PrecombatController)));
					}
					STOFighterNationListItemController stofighterNationListItemController = PrecombatController.<>o__145.<>p__0.Target(PrecombatController.<>o__145.<>p__0, enumerator.Current);
					this.STOFighterPlan.Add(list[num], new PlannedFighters());
					stofighterNationListItemController.SetListItem(list[num], this, list2);
					num++;
				}
			}
			this.UpdateSTOFighterTotals();
		}

		// Token: 0x06006216 RID: 25110 RVA: 0x002D9B90 File Offset: 0x002D7D90
		public void CloseSTOFighterController()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			if (this.STOFighterPlan.Values.Sum<PlannedFighters>((PlannedFighters x) => x.count) > 0)
			{
				base.activePlayer.playerControl.StartAction(new SetSTOFightersForCombatAction(this.combat, base.activePlayer, this.STOFighterPlan));
			}
			this.FillOutCombatData();
			this.STOFightersCanvasObject.SetActive(false);
		}

		// Token: 0x06006217 RID: 25111 RVA: 0x002D9C14 File Offset: 0x002D7E14
		public void OnClearAllFighterPlans()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			using (IEnumerator<object> enumerator = this.STONationsLaunchList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (PrecombatController.<>o__147.<>p__0 == null)
					{
						PrecombatController.<>o__147.<>p__0 = CallSite<Func<CallSite, object, STOFighterNationListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(STOFighterNationListItemController), typeof(PrecombatController)));
					}
					PrecombatController.<>o__147.<>p__0.Target(PrecombatController.<>o__147.<>p__0, enumerator.Current).ExternalFighterCountChange(0);
				}
			}
		}

		// Token: 0x06006218 RID: 25112 RVA: 0x002D9CAC File Offset: 0x002D7EAC
		public void MaxOutAllFighterPlans()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			using (IEnumerator<object> enumerator = this.STONationsLaunchList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (PrecombatController.<>o__148.<>p__0 == null)
					{
						PrecombatController.<>o__148.<>p__0 = CallSite<Func<CallSite, object, STOFighterNationListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(STOFighterNationListItemController), typeof(PrecombatController)));
					}
					STOFighterNationListItemController stofighterNationListItemController = PrecombatController.<>o__148.<>p__0.Target(PrecombatController.<>o__148.<>p__0, enumerator.Current);
					float num = this.AvailableBoostWithFighterPlan(base.activePlayer);
					int num2 = Mathf.Min(stofighterNationListItemController.nation.availableSTOFighters - this.STOFighterPlan[stofighterNationListItemController.nation].count, (int)Math.Truncate((double)(num / this.STOFighterPlan[stofighterNationListItemController.nation].singleFighterBoostCost)));
					if (num2 > 0)
					{
						stofighterNationListItemController.ExternalFighterCountChange(this.STOFighterPlan[stofighterNationListItemController.nation].count + num2);
					}
				}
			}
		}

		// Token: 0x06006219 RID: 25113 RVA: 0x002D9DBC File Offset: 0x002D7FBC
		public void OnCombatSimulationUpdated(CombatSimulationUpdated e)
		{
			if (this.combat == null)
			{
				return;
			}
			if (!e.simulatedCombat.Factions.Contains(GameControl.control.activePlayer))
			{
				TISpaceCombatState combat = this.combat;
				if (((combat != null) ? combat.AutoresolveSecondsElapsed : 0f) <= 1f)
				{
					return;
				}
			}
			SimulatedCombat simulatedCombat = e.simulatedCombat;
			TISpaceCombatState combat2 = this.combat;
			this.DisplayCombatResults(simulatedCombat.GetCombatRecord((combat2 != null) ? combat2.combatRecord : default(CombatRecord)), e.progress, true);
		}

		// Token: 0x0600621A RID: 25114 RVA: 0x002D9E43 File Offset: 0x002D8043
		public void OnCombatComplete(CombatEnds e)
		{
			if (GameControl.control.skirmishMode)
			{
				this.combat = e.combat;
			}
			this.DisplayCombatResults(e.combat.combatRecord, 1f, false);
			this.combat = null;
		}

		// Token: 0x0600621B RID: 25115 RVA: 0x002D9E7C File Offset: 0x002D807C
		public void DisplayCombatResults(CombatRecord combatRecord, float progress, bool isSimulationResult)
		{
			TIFactionState faction1 = combatRecord.faction1;
			TIFactionState faction2 = combatRecord.faction2;
			bool flag = faction1 == base.activePlayer || faction2 == base.activePlayer;
			if (flag || progress < 1f)
			{
				base.gameTime.Pause();
				this.Show();
				this.postCombatButtonPanel.SetActive(!isSimulationResult);
				this.progressBar.gameObject.SetActive(isSimulationResult);
				if (isSimulationResult)
				{
					this.combatProgress = progress;
					if (this.combatProgress >= 1f)
					{
						this.progressBar.gameObject.SetActive(false);
						if (!this.combat.mayRejectAutoresolve)
						{
							this.OnAcceptAutoresolveSelected();
							return;
						}
						this.autoresoveButtonPanel.SetActive(true);
					}
				}
				List<CombatRecord.SingleAssetCombatRecord> list = combatRecord.singleAssetRecords.Where<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.faction == faction1).ToList<CombatRecord.SingleAssetCombatRecord>();
				List<CombatRecord.SingleAssetCombatRecord> list2 = combatRecord.singleAssetRecords.Where<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.faction != faction1).ToList<CombatRecord.SingleAssetCombatRecord>();
				this.postCombatHeader.SetText(combatRecord.combatName);
				this.postCombatFleet1Header.SetText((combatRecord.Hab != null && list.Count <= 1 && combatRecord.Hab.faction == faction1) ? combatRecord.habName : combatRecord.fleet1Name);
				this.postCombatFleet2Header.SetText((combatRecord.Hab != null && list2.Count <= 1 && combatRecord.Hab.faction == faction2) ? combatRecord.habName : combatRecord.fleet2Name);
				this.postCombatFleet1Icon.sprite = faction1.factionIcon64;
				this.postCombatFleet2Icon.sprite = faction2.factionIcon64;
				list = list.OrderByDescending<CombatRecord.SingleAssetCombatRecord, bool>((CombatRecord.SingleAssetCombatRecord x) => x.asset.isHabState).ThenByDescending<CombatRecord.SingleAssetCombatRecord, float?>(delegate(CombatRecord.SingleAssetCombatRecord x)
				{
					TISpaceShipState ref_ship = x.asset.ref_ship;
					if (ref_ship == null)
					{
						return null;
					}
					return new float?(ref_ship.hull.length_m);
				}).ThenByDescending<CombatRecord.SingleAssetCombatRecord, double?>(delegate(CombatRecord.SingleAssetCombatRecord x)
				{
					TISpaceShipState ref_ship2 = x.asset.ref_ship;
					if (ref_ship2 == null)
					{
						return null;
					}
					return new double?(ref_ship2.dryMass_kg);
				})
					.ToList<CombatRecord.SingleAssetCombatRecord>();
				list2 = list2.OrderByDescending<CombatRecord.SingleAssetCombatRecord, bool>((CombatRecord.SingleAssetCombatRecord x) => x.asset.isHabState).ThenByDescending<CombatRecord.SingleAssetCombatRecord, float?>(delegate(CombatRecord.SingleAssetCombatRecord x)
				{
					TISpaceShipState ref_ship3 = x.asset.ref_ship;
					if (ref_ship3 == null)
					{
						return null;
					}
					return new float?(ref_ship3.hull.length_m);
				}).ThenByDescending<CombatRecord.SingleAssetCombatRecord, double?>(delegate(CombatRecord.SingleAssetCombatRecord x)
				{
					TISpaceShipState ref_ship4 = x.asset.ref_ship;
					if (ref_ship4 == null)
					{
						return null;
					}
					return new double?(ref_ship4.dryMass_kg);
				})
					.ToList<CombatRecord.SingleAssetCombatRecord>();
				int num = 0;
				this.postCombatFleet1List.SetListSize<PostcombatShipListItemController>(list.Count, false, false);
				using (IEnumerator<object> enumerator = this.postCombatFleet1List.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (PrecombatController.<>o__152.<>p__0 == null)
						{
							PrecombatController.<>o__152.<>p__0 = CallSite<Func<CallSite, object, PostcombatShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PostcombatShipListItemController), typeof(PrecombatController)));
						}
						PostcombatShipListItemController postcombatShipListItemController = PrecombatController.<>o__152.<>p__0.Target(PrecombatController.<>o__152.<>p__0, enumerator.Current);
						CombatRecord.SingleAssetCombatRecord singleAssetCombatRecord = list[num++];
						TISpaceCombatState combat = this.combat;
						postcombatShipListItemController.SetListItem(singleAssetCombatRecord, combat != null && combat.autoDestroyHab);
					}
				}
				num = 0;
				this.postCombatFleet2List.SetListSize<PostcombatShipListItemController>(list2.Count, false, false);
				using (IEnumerator<object> enumerator = this.postCombatFleet2List.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (PrecombatController.<>o__152.<>p__1 == null)
						{
							PrecombatController.<>o__152.<>p__1 = CallSite<Func<CallSite, object, PostcombatShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PostcombatShipListItemController), typeof(PrecombatController)));
						}
						PostcombatShipListItemController postcombatShipListItemController2 = PrecombatController.<>o__152.<>p__1.Target(PrecombatController.<>o__152.<>p__1, enumerator.Current);
						CombatRecord.SingleAssetCombatRecord singleAssetCombatRecord2 = list2[num++];
						TISpaceCombatState combat2 = this.combat;
						postcombatShipListItemController2.SetListItem(singleAssetCombatRecord2, combat2 != null && combat2.autoDestroyHab);
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				if (isSimulationResult)
				{
					if (progress >= 1f)
					{
						stringBuilder.Append(Loc.T("UI.SpaceCombat.AutoresolveComplete"));
					}
					else if (flag)
					{
						stringBuilder.Append(Loc.T("UI.SpaceCombat.CombatInProgress"));
					}
					else
					{
						stringBuilder.Append(Loc.T("UI.SpaceCombat.MajorCombatInProgress"));
					}
				}
				else
				{
					if (this.combat.bothSidesDestroyed)
					{
						stringBuilder.Append(Loc.T("UI.SpaceCombat.Outcome.MAD"));
					}
					else if (this.combat.draw)
					{
						stringBuilder.Append(Loc.T("UI.SpaceCombat.Outcome.Indecisive"));
					}
					else
					{
						TIHabState hab = this.combat.hab;
						TIFactionState tifactionState = ((hab != null) ? hab.faction : null);
						if (tifactionState != null && this.combat.winner == tifactionState)
						{
							stringBuilder.Append(Loc.T("UI.SpaceCombat.Outcome.StationDefended", new object[]
							{
								this.combat.winner.GetDisplayName(tifactionState),
								this.combat.hab.GetDisplayName(tifactionState)
							}));
						}
						else
						{
							stringBuilder.Append(Loc.T("UI.SpaceCombat.Outcome.Victor", new object[] { this.combat.winner.GetDisplayName(base.activePlayer) }));
						}
					}
					if (!GameControl.control.skirmishMode)
					{
						if (this.combat.factions.Contains(base.activePlayer))
						{
							if (!this.combat.autoDestroyHab)
							{
								if (!combatRecord.singleAssetRecords.Any<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.asset is TIHabState && x.outcome == SingleAssetCombatOutcome.Destroyed))
								{
									if (this.combat.winner == faction1)
									{
										if (combatRecord.singleAssetRecords.Where<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.faction == faction2).Any<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.outcome == SingleAssetCombatOutcome.HabDisabled || x.outcome == SingleAssetCombatOutcome.HabNoncombatant))
										{
											stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.Outcome.DockedAtHab", new object[]
											{
												combatRecord.fleet1Name,
												this.combat.hab.GetDisplayName(base.activePlayer)
											}));
											goto IL_0746;
										}
									}
									if (!(this.combat.winner == faction2))
									{
										goto IL_0746;
									}
									if (combatRecord.singleAssetRecords.Where<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.faction == faction1).Any<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.outcome == SingleAssetCombatOutcome.HabDisabled || x.outcome == SingleAssetCombatOutcome.HabNoncombatant))
									{
										stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.Outcome.DockedAtHab", new object[]
										{
											combatRecord.fleet2Name,
											this.combat.hab.GetDisplayName(base.activePlayer)
										}));
										goto IL_0746;
									}
									goto IL_0746;
								}
							}
							stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.Outcome.HabDestroyed", new object[] { combatRecord.habName }));
							IL_0746:
							if (this.combat.winner == base.activePlayer && combatRecord.winnerSalvage != null && combatRecord.winnerSalvage.anyDebit)
							{
								stringBuilder.AppendLine().AppendLine(Loc.T("UI.SpaceCombat.Outcome.Salvage", new object[] { combatRecord.winnerSalvage.ToString("Relevant", false, false, null, false, FactionResource.None) }));
							}
							List<CombatRecord.SingleAssetCombatRecord> list3 = combatRecord.singleAssetRecords.Where<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.faction == this.activePlayer).ToList<CombatRecord.SingleAssetCombatRecord>();
							if (list3.Count > 0)
							{
								int num2 = list3.Count<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.outcome == SingleAssetCombatOutcome.MissionKilled);
								if (num2 == 1)
								{
									stringBuilder.AppendLine().AppendLine(Loc.T("UI.SpaceCombat.Outcome.MissionKilledOne"));
								}
								else if (num2 > 1)
								{
									stringBuilder.AppendLine().AppendLine(Loc.T("UI.SpaceCombat.Outcome.MissionKilledMultiple"));
								}
							}
						}
						this.gotoSpaceObject = null;
						if (TIGameState.Valid(this.combat.winningFleet) && this.combat.winningFleet.ships.Count > 0 && this.combat.winningFleet.faction == base.activePlayer)
						{
							this.gotoSpaceObject = this.combat.winningFleet;
						}
						else if (TIGameState.Valid(this.combat.losingFleet) && this.combat.losingFleet.ships.Count > 0 && this.combat.losingFleet.faction == base.activePlayer)
						{
							this.gotoSpaceObject = this.combat.losingFleet;
						}
						else if (this.combat.hab != null && !this.combat.hab.deleted)
						{
							this.gotoSpaceObject = this.combat.hab;
						}
						else if (TIGameState.Valid(this.combat.winningFleet) && this.combat.winningFleet.ships.Count > 0)
						{
							this.gotoSpaceObject = this.combat.winningFleet;
						}
						else if (this.combat.nearbyNaturalSpaceObject != null && !this.combat.nearbyNaturalSpaceObject.isSun)
						{
							this.gotoSpaceObject = this.combat.nearbyNaturalSpaceObject;
						}
					}
				}
				this.gotoSpaceObjectButton.SetActive(this.gotoSpaceObject != null && !GameControl.control.skirmishMode);
				this.continueSpaceObjectButton.SetActive(!GameControl.control.skirmishMode);
				stringBuilder.AppendLine();
				Dictionary<TIFactionState, List<TIOfficerState>> dictionary;
				Dictionary<TIFactionState, List<string>> dictionary2;
				if (isSimulationResult)
				{
					dictionary = new Dictionary<TIFactionState, List<TIOfficerState>>();
					dictionary2 = this.combat.SimulatedCombat.SimulatedOfficerDeathsRecord;
				}
				else
				{
					dictionary = this.combat.officerPromotions;
					dictionary2 = this.combat.officerDeathsRecord;
				}
				if (dictionary.ContainsKey(base.activePlayer) && dictionary[base.activePlayer].Count > 0)
				{
					stringBuilder.AppendLine().AppendLine(TIOfficerTemplate.BuildOfficerPromotionReport(dictionary[base.activePlayer], base.activePlayer));
				}
				if (dictionary2.ContainsKey(base.activePlayer) && dictionary2[base.activePlayer].Count > 0)
				{
					stringBuilder.AppendLine().AppendLine(Loc.T("UI.Precombat.OfficerKilled_Header"));
					foreach (string text in dictionary2[base.activePlayer])
					{
						stringBuilder.AppendLine(text);
					}
				}
				this.postCombatReportText.SetText(stringBuilder.ToString());
				this.postCombatUIObject.SetActive(true);
				return;
			}
			this.Hide();
			this.postCombatUIObject.SetActive(false);
			if (this.delayedCombatInitiationEvent != null)
			{
				this.OnCombatInitiated(this.delayedCombatInitiationEvent);
				this.delayedCombatInitiationEvent = null;
				return;
			}
			base.gameTime.Play();
		}

		// Token: 0x0600621C RID: 25116 RVA: 0x002DA9B4 File Offset: 0x002D8BB4
		public void OnClosePostCombatButtonSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.postCombatUIObject.SetActive(false);
			if (GameControl.control.skirmishMode)
			{
				TemplateManager.ClearSkirmishModeTemplates();
				GameControl.control.viewMgr.GotoView(ViewType.MainMenu);
				return;
			}
			if (this.delayedCombatInitiationEvent != null)
			{
				this.OnCombatInitiated(this.delayedCombatInitiationEvent);
				this.delayedCombatInitiationEvent = null;
				return;
			}
			this.Hide();
		}

		// Token: 0x0600621D RID: 25117 RVA: 0x002DAA20 File Offset: 0x002D8C20
		public void OnRejectAutoresolveSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			TIPromptQueueState.RemovePromptStatic(base.activePlayer, this.combat, null, "PromptBeginCombat", 0);
			this.autoresoveButtonPanel.SetActive(false);
			this.combat.autoresolve = false;
			GameControl.spaceCombat.AutoresolveRejected();
		}

		// Token: 0x0600621E RID: 25118 RVA: 0x002DAA73 File Offset: 0x002D8C73
		public void OnAcceptAutoresolveSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			TIPromptQueueState.RemovePromptStatic(base.activePlayer, this.combat, null, "PromptBeginCombat", 0);
			this.autoresoveButtonPanel.SetActive(false);
			this.combat.ApplySimulatedCombat();
		}

		// Token: 0x0600621F RID: 25119 RVA: 0x002DAAB0 File Offset: 0x002D8CB0
		public void OnGotoPostCombatButtonSelected()
		{
			SoundEffectController.PlaySelectSound(this.gotoSpaceObject);
			TIUtilities.GotoGameState(this.gotoSpaceObject, true, true, true, true, false, -1f);
			this.OnClosePostCombatButtonSelected();
		}

		// Token: 0x06006220 RID: 25120 RVA: 0x002DAAD8 File Offset: 0x002D8CD8
		public void OnContinueButtonSelected()
		{
			this.OnClosePostCombatButtonSelected();
			base.gameTime.Play();
		}

		// Token: 0x04004490 RID: 17552
		private TISpaceFleetState activePlayerFleet;

		// Token: 0x04004491 RID: 17553
		private TISpaceFleetState otherFleet;

		// Token: 0x04004492 RID: 17554
		[Header("Precombat")]
		public GameObject preCombatUIObject;

		// Token: 0x04004493 RID: 17555
		public GameObject preCombatBodyObject;

		// Token: 0x04004494 RID: 17556
		public Canvas preCombatCanvas;

		// Token: 0x04004495 RID: 17557
		public ListManagerBase fleet1List;

		// Token: 0x04004496 RID: 17558
		public ListManagerBase fleet2List;

		// Token: 0x04004497 RID: 17559
		public TMP_Text precombatHeader;

		// Token: 0x04004498 RID: 17560
		public TMP_Text fleet1Header;

		// Token: 0x04004499 RID: 17561
		public TMP_Text fleet2Header;

		// Token: 0x0400449A RID: 17562
		public Image fleet1Icon;

		// Token: 0x0400449B RID: 17563
		public Image fleet2Icon;

		// Token: 0x0400449C RID: 17564
		public TMP_Text fleet1ShipsCount;

		// Token: 0x0400449D RID: 17565
		public TMP_Text fleet2ShipsCount;

		// Token: 0x0400449E RID: 17566
		public TMP_Text fleet1CombatScore;

		// Token: 0x0400449F RID: 17567
		public TMP_Text fleet2CombatScore;

		// Token: 0x040044A0 RID: 17568
		public TMP_Text fleet1Accel;

		// Token: 0x040044A1 RID: 17569
		public TMP_Text fleet2Accel;

		// Token: 0x040044A2 RID: 17570
		public TMP_Text fleet1DeltaV;

		// Token: 0x040044A3 RID: 17571
		public TMP_Text fleet2DeltaV;

		// Token: 0x040044A4 RID: 17572
		public GameObject stanceSelectionObject;

		// Token: 0x040044A5 RID: 17573
		public GameObject enemyFighterNotesObject;

		// Token: 0x040044A6 RID: 17574
		public TMP_Text enemyFighterNotes;

		// Token: 0x040044A7 RID: 17575
		public Button engageButton;

		// Token: 0x040044A8 RID: 17576
		public TMP_Text engageButtonText;

		// Token: 0x040044A9 RID: 17577
		public TMP_Text engageButtonDescription;

		// Token: 0x040044AA RID: 17578
		public Button acceptButton;

		// Token: 0x040044AB RID: 17579
		public TMP_Text acceptButtonText;

		// Token: 0x040044AC RID: 17580
		public TMP_Text acceptButtonDescription;

		// Token: 0x040044AD RID: 17581
		public Button evadeButton;

		// Token: 0x040044AE RID: 17582
		public TMP_Text evadeButtonText;

		// Token: 0x040044AF RID: 17583
		public TMP_Text evadeButtonDescription;

		// Token: 0x040044B0 RID: 17584
		public GameObject bidSelectionObject;

		// Token: 0x040044B1 RID: 17585
		public TMP_Text bidHeader;

		// Token: 0x040044B2 RID: 17586
		public TMP_Text bidDetail;

		// Token: 0x040044B3 RID: 17587
		public Slider deltaVBidSlider;

		// Token: 0x040044B4 RID: 17588
		public TMP_Text currentBidValue;

		// Token: 0x040044B5 RID: 17589
		public TMP_Text maxBidValue;

		// Token: 0x040044B6 RID: 17590
		public TMP_Text bidSubmitButtonText;

		// Token: 0x040044B7 RID: 17591
		public TooltipTrigger biddingTip;

		// Token: 0x040044B8 RID: 17592
		public GameObject sliderObject;

		// Token: 0x040044B9 RID: 17593
		public GameObject maxBidInfoObject;

		// Token: 0x040044BA RID: 17594
		public GameObject resolutionSelectionObject;

		// Token: 0x040044BB RID: 17595
		public TMP_Text preCombatResults;

		// Token: 0x040044BC RID: 17596
		public TMP_Text autoResolveButtonText;

		// Token: 0x040044BD RID: 17597
		public TMP_Text playBattleButtonText;

		// Token: 0x040044BE RID: 17598
		public TMP_Text closeButtonText;

		// Token: 0x040044BF RID: 17599
		public GameObject autoResolveButton;

		// Token: 0x040044C0 RID: 17600
		public GameObject liveResolveButton;

		// Token: 0x040044C1 RID: 17601
		public GameObject closeButton;

		// Token: 0x040044C2 RID: 17602
		public GameObject extendedPursuitObject;

		// Token: 0x040044C3 RID: 17603
		public TMP_Text extendedPursuitText;

		// Token: 0x040044C4 RID: 17604
		public Toggle extendedPursuitToggle;

		// Token: 0x040044C5 RID: 17605
		public GameObject extendedPursuitToggleObject;

		// Token: 0x040044C6 RID: 17606
		public GameObject extendedPursuitWarningRightIconObject;

		// Token: 0x040044C7 RID: 17607
		public Button minimizePrecombatButton;

		// Token: 0x040044C8 RID: 17608
		public Button addFightersButton;

		// Token: 0x040044C9 RID: 17609
		public TMP_Text addFightersButtonText;

		// Token: 0x040044CA RID: 17610
		public TMP_Text addFightersButtonExplainer;

		// Token: 0x040044CB RID: 17611
		public Button cancelAttackButton;

		// Token: 0x040044CC RID: 17612
		public TMP_Text cancelAttackButtonText;

		// Token: 0x040044CD RID: 17613
		public TMP_Text cancelAttackButtonExplainer;

		// Token: 0x040044CE RID: 17614
		[Header("STO Fighters")]
		public GameObject STOFightersCanvasObject;

		// Token: 0x040044CF RID: 17615
		public TMP_Text STOFightersHeader;

		// Token: 0x040044D0 RID: 17616
		public TMP_Text STOFightersExplainer;

		// Token: 0x040044D1 RID: 17617
		public TMP_Text STOFightersTotalCount;

		// Token: 0x040044D2 RID: 17618
		public TMP_Text STOFightersTotalBoostSpend;

		// Token: 0x040044D3 RID: 17619
		public TMP_Text STOFightersCloseButtonText;

		// Token: 0x040044D4 RID: 17620
		public TMP_Text STOFightersResetButtonText;

		// Token: 0x040044D5 RID: 17621
		public TMP_Text STOFightersLaunchEverybodyButtonText;

		// Token: 0x040044D6 RID: 17622
		public ListManagerBase STONationsLaunchList;

		// Token: 0x040044D7 RID: 17623
		[Header("PostCombat")]
		public GameObject postCombatUIObject;

		// Token: 0x040044D8 RID: 17624
		public TMP_Text postCombatHeader;

		// Token: 0x040044D9 RID: 17625
		public GameObject postCombatCloseButton;

		// Token: 0x040044DA RID: 17626
		public TMP_Text postCombatContinueText;

		// Token: 0x040044DB RID: 17627
		public TMP_Text postCombatCloseButtonText;

		// Token: 0x040044DC RID: 17628
		public TMP_Text postCombatGotoButtonText;

		// Token: 0x040044DD RID: 17629
		public TMP_Text postCombatReportText;

		// Token: 0x040044DE RID: 17630
		public Image postCombatFleet1Icon;

		// Token: 0x040044DF RID: 17631
		public Image postCombatFleet2Icon;

		// Token: 0x040044E0 RID: 17632
		public ListManagerBase postCombatFleet1List;

		// Token: 0x040044E1 RID: 17633
		public ListManagerBase postCombatFleet2List;

		// Token: 0x040044E2 RID: 17634
		public TMP_Text postCombatFleet1Header;

		// Token: 0x040044E3 RID: 17635
		public TMP_Text postCombatFleet2Header;

		// Token: 0x040044E4 RID: 17636
		public GameObject postCombatButtonPanel;

		// Token: 0x040044E5 RID: 17637
		public RectTransform progressBar;

		// Token: 0x040044E6 RID: 17638
		public GameObject gotoSpaceObjectButton;

		// Token: 0x040044E7 RID: 17639
		private TISpaceObjectState gotoSpaceObject;

		// Token: 0x040044E8 RID: 17640
		public GameObject continueSpaceObjectButton;

		// Token: 0x040044E9 RID: 17641
		public GameObject autoresoveButtonPanel;

		// Token: 0x040044EA RID: 17642
		public GameObject acceptAutoresolveButton;

		// Token: 0x040044EB RID: 17643
		public GameObject rejectAutoresolveButton;

		// Token: 0x040044EC RID: 17644
		public TMP_Text acceptAutoresolveButtonText;

		// Token: 0x040044ED RID: 17645
		public TMP_Text rejectAutoresolveButtonText;

		// Token: 0x040044EE RID: 17646
		private SpaceCombatInitiated delayedCombatInitiationEvent;

		// Token: 0x040044EF RID: 17647
		private float maxDVBid_kps;

		// Token: 0x040044F0 RID: 17648
		private float currentDVBid_kps;

		// Token: 0x040044F1 RID: 17649
		private bool envelop;

		// Token: 0x040044F2 RID: 17650
		private List<TISpaceShipState> attackerPursuitShipsToForceCombat = new List<TISpaceShipState>();

		// Token: 0x040044F3 RID: 17651
		public Dictionary<TINationState, PlannedFighters> STOFighterPlan;

		// Token: 0x040044F4 RID: 17652
		private float combatProgress;
	}
}
