using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FullSerializer;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007A1 RID: 1953
	public class TIOfficerState : TIGameState
	{
		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x0600409B RID: 16539 RVA: 0x001A0D56 File Offset: 0x0019EF56
		// (set) Token: 0x0600409C RID: 16540 RVA: 0x001A0D5E File Offset: 0x0019EF5E
		public string officerName { get; private set; }

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x0600409D RID: 16541 RVA: 0x001A0D67 File Offset: 0x0019EF67
		// (set) Token: 0x0600409E RID: 16542 RVA: 0x001A0D6F File Offset: 0x0019EF6F
		public int rank { get; private set; }

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x0600409F RID: 16543 RVA: 0x001A0D78 File Offset: 0x0019EF78
		// (set) Token: 0x060040A0 RID: 16544 RVA: 0x001A0D80 File Offset: 0x0019EF80
		public int maxRank { get; private set; }

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x060040A1 RID: 16545 RVA: 0x001A0D89 File Offset: 0x0019EF89
		// (set) Token: 0x060040A2 RID: 16546 RVA: 0x001A0D91 File Offset: 0x0019EF91
		public TISpaceShipState ship { get; private set; }

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x060040A3 RID: 16547 RVA: 0x001A0D9A File Offset: 0x0019EF9A
		// (set) Token: 0x060040A4 RID: 16548 RVA: 0x001A0DA2 File Offset: 0x0019EFA2
		public TIHabState hab { get; private set; }

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x060040A5 RID: 16549 RVA: 0x001A0DAB File Offset: 0x0019EFAB
		// (set) Token: 0x060040A6 RID: 16550 RVA: 0x001A0DB3 File Offset: 0x0019EFB3
		[fsIgnore]
		public TIOfficerTemplate _template { get; private set; }

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x060040A7 RID: 16551 RVA: 0x001A0DBC File Offset: 0x0019EFBC
		// (set) Token: 0x060040A8 RID: 16552 RVA: 0x001A0DC4 File Offset: 0x0019EFC4
		public TIDateTime creationDate { get; private set; }

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x060040A9 RID: 16553 RVA: 0x001A0DCD File Offset: 0x0019EFCD
		// (set) Token: 0x060040AA RID: 16554 RVA: 0x001A0DD5 File Offset: 0x0019EFD5
		public TIDateTime retirementDate { get; private set; }

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x060040AB RID: 16555 RVA: 0x001A0DDE File Offset: 0x0019EFDE
		public override bool isOfficerState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x060040AC RID: 16556 RVA: 0x001A0DE1 File Offset: 0x0019EFE1
		public override TIOfficerState ref_officer
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x060040AD RID: 16557 RVA: 0x001A0DE4 File Offset: 0x0019EFE4
		public override TIFactionState ref_faction
		{
			get
			{
				TISpaceShipState ship = this.ship;
				TIFactionState tifactionState;
				if ((tifactionState = ((ship != null) ? ship.ref_faction : null)) == null)
				{
					TIHabState hab = this.hab;
					if (hab == null)
					{
						return null;
					}
					tifactionState = hab.ref_faction;
				}
				return tifactionState;
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x060040AE RID: 16558 RVA: 0x001A0E0D File Offset: 0x0019F00D
		public override TISpaceFleetState ref_fleet
		{
			get
			{
				TISpaceShipState ship = this.ship;
				if (ship == null)
				{
					return null;
				}
				return ship.ref_fleet;
			}
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x060040AF RID: 16559 RVA: 0x001A0E20 File Offset: 0x0019F020
		public override TISpaceShipState ref_ship
		{
			get
			{
				return this.ship;
			}
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x060040B0 RID: 16560 RVA: 0x001A0E28 File Offset: 0x0019F028
		public override TISpaceObjectState ref_spaceObject
		{
			get
			{
				TISpaceShipState ship = this.ship;
				TISpaceObjectState tispaceObjectState;
				if ((tispaceObjectState = ((ship != null) ? ship.ref_fleet.ref_spaceObject : null)) == null)
				{
					TIHabState hab = this.hab;
					if (hab == null)
					{
						return null;
					}
					tispaceObjectState = hab.ref_spaceObject;
				}
				return tispaceObjectState;
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x060040B1 RID: 16561 RVA: 0x001A0E56 File Offset: 0x0019F056
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				TISpaceShipState ship = this.ship;
				TINaturalSpaceObjectState tinaturalSpaceObjectState;
				if ((tinaturalSpaceObjectState = ((ship != null) ? ship.ref_naturalSpaceObject : null)) == null)
				{
					TIHabState hab = this.hab;
					if (hab == null)
					{
						return null;
					}
					tinaturalSpaceObjectState = hab.ref_naturalSpaceObject;
				}
				return tinaturalSpaceObjectState;
			}
		}

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x060040B2 RID: 16562 RVA: 0x001A0E7F File Offset: 0x0019F07F
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				TISpaceShipState ship = this.ship;
				TISpaceBodyState tispaceBodyState;
				if ((tispaceBodyState = ((ship != null) ? ship.ref_spaceBody : null)) == null)
				{
					TIHabState hab = this.hab;
					if (hab == null)
					{
						return null;
					}
					tispaceBodyState = hab.ref_spaceBody;
				}
				return tispaceBodyState;
			}
		}

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x060040B3 RID: 16563 RVA: 0x001A0EA8 File Offset: 0x0019F0A8
		public override TIOrbitState ref_orbit
		{
			get
			{
				TISpaceShipState ship = this.ship;
				TIOrbitState tiorbitState;
				if ((tiorbitState = ((ship != null) ? ship.ref_orbit : null)) == null)
				{
					TIHabState hab = this.hab;
					if (hab == null)
					{
						return null;
					}
					tiorbitState = hab.ref_orbit;
				}
				return tiorbitState;
			}
		}

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x060040B4 RID: 16564 RVA: 0x001A0ED1 File Offset: 0x0019F0D1
		public override TIHabState ref_hab
		{
			get
			{
				TISpaceShipState ship = this.ship;
				return ((ship != null) ? ship.ref_hab : null) ?? this.hab;
			}
		}

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x060040B5 RID: 16565 RVA: 0x001A0EEF File Offset: 0x0019F0EF
		public override TIHabSiteState ref_habSite
		{
			get
			{
				TISpaceShipState ship = this.ship;
				TIHabSiteState tihabSiteState;
				if ((tihabSiteState = ((ship != null) ? ship.ref_habSite : null)) == null)
				{
					TIHabState hab = this.hab;
					if (hab == null)
					{
						return null;
					}
					tihabSiteState = hab.habSite;
				}
				return tihabSiteState;
			}
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x060040B6 RID: 16566 RVA: 0x001A0F18 File Offset: 0x0019F118
		public override TISpaceAssetState ref_spaceAsset
		{
			get
			{
				TISpaceShipState ship = this.ship;
				return ((ship != null) ? ship.ref_spaceAsset : null) ?? this.hab;
			}
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x060040B7 RID: 16567 RVA: 0x001A0F36 File Offset: 0x0019F136
		public override bool inSpace
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060040B8 RID: 16568 RVA: 0x001A0F3C File Offset: 0x0019F13C
		public override void PostCanvasManagerCreateInit_3()
		{
			this.maxRank = Mathf.Max(this.rank, this.maxRank);
			if (this.retirementDate == null)
			{
				this.retirementDate = TITimeState.Now();
				this.retirementDate.AddYears(15 + 5 * this.maxRank);
			}
		}

		// Token: 0x060040B9 RID: 16569 RVA: 0x001A0F8F File Offset: 0x0019F18F
		public void SetDisplayName()
		{
			this.displayName = (this.template.GetRankString(this.maxRank) + " " + this.officerName).Trim();
		}

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x060040BA RID: 16570 RVA: 0x001A0FC0 File Offset: 0x0019F1C0
		public string DisplayNameAndShipAndJob
		{
			get
			{
				string text = "TIOfficerTemplate.OfficerShipNameAndJob";
				object[] array = new object[3];
				int num = 0;
				TISpaceShipState ship = this.ship;
				string text2;
				if ((text2 = ((ship != null) ? ship.displayName : null)) == null)
				{
					TIHabState hab = this.hab;
					text2 = ((hab != null) ? hab.displayName : null) ?? string.Empty;
				}
				array[num] = text2;
				array[1] = this.displayName;
				array[2] = this.template.displayName;
				return Loc.T(text, array);
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x060040BB RID: 16571 RVA: 0x001A1028 File Offset: 0x0019F228
		public string DisplayNameAndJob
		{
			get
			{
				return Loc.T("TIOfficerTemplate.OfficerNameAndJob", new object[]
				{
					this.displayName,
					this.template.displayName
				});
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x060040BC RID: 16572 RVA: 0x001A1054 File Offset: 0x0019F254
		public string FullDescription
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(this.DisplayNameAndJob);
				stringBuilder.AppendLine(this.template.description);
				stringBuilder.Append(this.template.EffectsAtRankString(this.rank));
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x060040BD RID: 16573 RVA: 0x001A10A4 File Offset: 0x0019F2A4
		public TIOfficerTemplate template
		{
			get
			{
				if (this._template == null)
				{
					this._template = this.GetMyTemplate<TIOfficerTemplate>();
				}
				return this._template;
			}
		}

		// Token: 0x060040BE RID: 16574 RVA: 0x001A10D0 File Offset: 0x0019F2D0
		public string GetIconPath()
		{
			return new StringBuilder(this.template.baseIconPath).Append(this.rank.ToString("N0")).ToString();
		}

		// Token: 0x060040BF RID: 16575 RVA: 0x001A110C File Offset: 0x0019F30C
		public static TIOfficerState CreateOfficer(string templateName, TISpaceShipState ship)
		{
			TIOfficerState tiofficerState = (TIOfficerState)TemplateManager.Find<TIOfficerTemplate>(templateName, false).CreateGameState();
			tiofficerState.templateName = templateName;
			tiofficerState.rank = 1;
			tiofficerState.maxRank = 1;
			tiofficerState.ship = ship;
			tiofficerState.creationDate = TITimeState.Now();
			tiofficerState.retirementDate = tiofficerState.creationDate;
			if (ship.IsAlien())
			{
				tiofficerState.officerName = "Xenoform Sierra";
				tiofficerState.retirementDate.AddYears(100);
			}
			else
			{
				tiofficerState.retirementDate.AddYears(20);
				TIRegionState tiregionState = TICouncilorState.RandomizeRegionWeightedByPopulation(true, ship.faction);
				CouncilorAncestry councilorAncestry = TICouncilorState.RandomizeAncestryFromRegion(tiregionState);
				CouncilorGender councilorGender = TICouncilorState.RandomizeGender(tiregionState);
				Tuple<string, string> tuple = TICouncilorState.GenerateNameFromRegionAncestry(tiregionState, councilorAncestry, councilorGender);
				tiofficerState.officerName = (tuple.Item1 + " " + tuple.Item2).Trim();
			}
			tiofficerState.SetDisplayName();
			ship.officers.Add(tiofficerState);
			tiofficerState.OnOfficerChange();
			GameControl.eventManager.TriggerEvent(new ShipGainsOfficer(tiofficerState), null, new object[] { tiofficerState, ship });
			ship.CheckOfficersOnShipAchievement();
			return tiofficerState;
		}

		// Token: 0x060040C0 RID: 16576 RVA: 0x001A120E File Offset: 0x0019F40E
		public bool OfficerAllowedForShip(TISpaceShipState candidateShip, bool swap, int additionalProposedTransfersToShip)
		{
			return this.OfficerAllowedForShipFail(candidateShip, swap, additionalProposedTransfersToShip).Count == 0;
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x060040C1 RID: 16577 RVA: 0x001A1224 File Offset: 0x0019F424
		public OfficerCarrierState OfficerCarrier
		{
			get
			{
				OfficerCarrierState ship = this.ship;
				return ship ?? this.hab;
			}
		}

		// Token: 0x060040C2 RID: 16578 RVA: 0x001A1243 File Offset: 0x0019F443
		public List<OfficerRequirement> OfficerAllowedForShipFail(TISpaceShipState candidateShip, bool swap, int additionalProposedTransfersToShip)
		{
			return this.template.OfficerTypeAllowedForShipFailReasons(candidateShip, swap, additionalProposedTransfersToShip);
		}

		// Token: 0x060040C3 RID: 16579 RVA: 0x001A1254 File Offset: 0x0019F454
		public bool ProposedTransferIsSwap(OfficerCarrierState other, List<TIOfficerState> proposedNewOfficersOnOther)
		{
			Func<TIOfficerState, bool> <>9__1;
			Func<TIOfficerState, bool> <>9__2;
			return other.GetState().ref_ship != null && this.template.requirements.Any<OfficerRequirement>(delegate(OfficerRequirement x)
			{
				if (x.requirement == OfficerRequirementType.MaxPerShip)
				{
					IEnumerable<TIOfficerState> officers = other.GetState().ref_ship.officers;
					Func<TIOfficerState, bool> func;
					if ((func = <>9__1) == null)
					{
						func = (<>9__1 = (TIOfficerState x) => x.templateName == this.templateName);
					}
					float num = (float)officers.Count<TIOfficerState>(func);
					IEnumerable<TIOfficerState> proposedNewOfficersOnOther2 = proposedNewOfficersOnOther;
					Func<TIOfficerState, bool> func2;
					if ((func2 = <>9__2) == null)
					{
						func2 = (<>9__2 = (TIOfficerState x) => x.templateName == this.templateName);
					}
					return num + (float)proposedNewOfficersOnOther2.Count<TIOfficerState>(func2) >= x.value;
				}
				return false;
			});
		}

		// Token: 0x060040C4 RID: 16580 RVA: 0x001A12B8 File Offset: 0x0019F4B8
		public TIOfficerState ProposedOfficerSwap(TISpaceShipState otherShip, List<TIOfficerState> proposedNewOfficersOnOther)
		{
			if (this.ProposedTransferIsSwap(otherShip, proposedNewOfficersOnOther))
			{
				TIOfficerState tiofficerState = otherShip.officers.FirstOrDefault<TIOfficerState>((TIOfficerState x) => x.templateName == this.templateName);
				if (tiofficerState == null)
				{
					tiofficerState = proposedNewOfficersOnOther.FirstOrDefault<TIOfficerState>((TIOfficerState x) => x.templateName == this.templateName);
				}
				return tiofficerState;
			}
			return null;
		}

		// Token: 0x060040C5 RID: 16581 RVA: 0x001A1300 File Offset: 0x0019F500
		public bool CanTransferOfficer(OfficerCarrierState currentLocation, OfficerCarrierState candidateLocation, bool overrideLocation, bool swap, int additionalProposedTransfersToCandidate)
		{
			TIGameState state = currentLocation.GetState();
			TIGameState state2 = candidateLocation.GetState();
			if (state.ref_faction == state2.ref_faction)
			{
				if (state.isSpaceShipState)
				{
					if (state2.isSpaceShipState)
					{
						return this.CanTransferOfficerBetweenShips(state.ref_ship, state2.ref_ship, overrideLocation, swap, additionalProposedTransfersToCandidate);
					}
					if (state2.isHabState)
					{
						return this.CanTransferOfficerToHab(state2.ref_hab, overrideLocation, swap, additionalProposedTransfersToCandidate);
					}
				}
				if (state.isHabState)
				{
					if (state2.isSpaceShipState)
					{
						return this.CanTransferOfficerFromHab(state.ref_hab, state2.ref_ship, overrideLocation, swap, additionalProposedTransfersToCandidate);
					}
					if (state2.isHabState)
					{
						return this.CanTransferOfficersBetweenHabs(state2.ref_hab, overrideLocation, additionalProposedTransfersToCandidate);
					}
				}
			}
			return false;
		}

		// Token: 0x060040C6 RID: 16582 RVA: 0x001A13B4 File Offset: 0x0019F5B4
		public bool CanTransferOfficerBetweenShips(TISpaceShipState currentShip, TISpaceShipState candidateShip, bool overrideLocation, bool swap, int additionalProposedTransfersToShip)
		{
			return TIGameState.Valid(currentShip) && TIGameState.Valid(candidateShip) && currentShip != candidateShip && (overrideLocation || currentShip.fleet == candidateShip.fleet || (currentShip.faction == candidateShip.faction && currentShip.fleet.dockedOrLanded && currentShip.fleet.dockedLocation == candidateShip.fleet.dockedLocation)) && this.OfficerAllowedForShip(candidateShip, swap, additionalProposedTransfersToShip);
		}

		// Token: 0x060040C7 RID: 16583 RVA: 0x001A143A File Offset: 0x0019F63A
		public bool CanTransferOfficerFromHab(TIHabState hab, TISpaceShipState candidateShip, bool overrideLocation, bool swap, int additionalProposedTransfersToShip)
		{
			return TIGameState.Valid(candidateShip) && TIGameState.Valid(hab) && (overrideLocation || candidateShip.fleet.dockedLocation == hab) && this.OfficerAllowedForShip(candidateShip, swap, additionalProposedTransfersToShip);
		}

		// Token: 0x060040C8 RID: 16584 RVA: 0x001A1470 File Offset: 0x0019F670
		public bool CanTransferOfficerToHab(TIHabState hab, bool overrideLocation, bool swap, int additionalProposedTransfersToHab)
		{
			return TIGameState.Valid(hab) && hab.faction == this.ref_faction && hab.CanStoreOfficer(swap, additionalProposedTransfersToHab) && (overrideLocation || this.ship.fleet.dockedLocation == hab);
		}

		// Token: 0x060040C9 RID: 16585 RVA: 0x001A14C0 File Offset: 0x0019F6C0
		public bool CanTransferOfficersBetweenHabs(TIHabState destination, bool overrideLocation, int additionalProposedTransfersToHab)
		{
			return overrideLocation && TIGameState.Valid(this.hab) && TIGameState.Valid(destination) && this.hab.faction == destination.faction && destination.CanStoreOfficer(false, additionalProposedTransfersToHab);
		}

		// Token: 0x060040CA RID: 16586 RVA: 0x001A14FC File Offset: 0x0019F6FC
		public TIResourcesCost CostToTransfer(OfficerCarrierState destination)
		{
			if (destination.GetState().isSpaceShipState && this.template.GetOfficerEffects(OfficerEffectType.NoCostToTransfer, this.rank).Count == 0)
			{
				return new TIResourcesCost(FactionResource.Influence, TemplateManager.global.officerTransferCostPerRank * (float)this.rank);
			}
			return new TIResourcesCost();
		}

		// Token: 0x060040CB RID: 16587 RVA: 0x001A1550 File Offset: 0x0019F750
		public bool AnyEligibleTransfers(bool allowSwapsAndBigfoots)
		{
			TIHabState testHab = this.hab ?? ((this.ship.fleet.ref_hab != null && this.ship.fleet.ref_hab.faction == this.ship.fleet.faction) ? this.ship.fleet.ref_hab : null);
			List<TISpaceFleetState> list = new List<TISpaceFleetState>();
			if (testHab != null)
			{
				list.AddRange(testHab.dockedFleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x.faction == testHab.faction));
			}
			else
			{
				TISpaceShipState ship = this.ship;
				if (((ship != null) ? ship.fleet : null) != null)
				{
					list.Add(this.ship.fleet);
				}
			}
			List<TISpaceShipState> list2 = list.SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships).ToList<TISpaceShipState>();
			if (this.ship != null)
			{
				list2.Remove(this.ship);
				if (testHab != null && this.hab == null && this.CanTransferOfficerToHab(testHab, false, false, 0))
				{
					return true;
				}
				using (IEnumerator<TISpaceShipState> enumerator = list.SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TISpaceShipState tispaceShipState = enumerator.Current;
						if (this.CanTransferOfficerBetweenShips(this.ship, tispaceShipState, false, allowSwapsAndBigfoots, 0))
						{
							return true;
						}
					}
					return false;
				}
			}
			if (this.hab != null)
			{
				foreach (TISpaceShipState tispaceShipState2 in list.SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships))
				{
					if (this.CanTransferOfficerFromHab(this.hab, tispaceShipState2, false, allowSwapsAndBigfoots, 0))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060040CC RID: 16588 RVA: 0x001A1798 File Offset: 0x0019F998
		public List<OfficerCarrierState> GetEligibleTransfers(bool allowSwapsAndBigfoots)
		{
			List<OfficerCarrierState> list = new List<OfficerCarrierState>();
			TIHabState testHab = this.hab ?? ((this.ship.fleet.ref_hab != null && this.ship.fleet.ref_hab.faction == this.ship.fleet.faction) ? this.ship.fleet.ref_hab : null);
			List<TISpaceFleetState> list2 = new List<TISpaceFleetState>();
			if (testHab != null)
			{
				list2.AddRange(testHab.dockedFleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x.faction == testHab.faction));
			}
			else
			{
				TISpaceShipState ship = this.ship;
				if (((ship != null) ? ship.fleet : null) != null)
				{
					list2.Add(this.ship.fleet);
				}
			}
			List<TISpaceShipState> list3 = list2.SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships).ToList<TISpaceShipState>();
			if (this.ship != null)
			{
				list3.Remove(this.ship);
				if (testHab != null && this.hab == null && this.CanTransferOfficerToHab(testHab, false, false, 0))
				{
					list.Add(testHab);
				}
				using (IEnumerator<TISpaceShipState> enumerator = list2.SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TISpaceShipState tispaceShipState = enumerator.Current;
						if (this.CanTransferOfficerBetweenShips(this.ship, tispaceShipState, false, allowSwapsAndBigfoots, 0))
						{
							list.Add(tispaceShipState);
						}
					}
					return list;
				}
			}
			if (this.hab != null)
			{
				foreach (TISpaceShipState tispaceShipState2 in list2.SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships))
				{
					if (this.CanTransferOfficerFromHab(this.hab, tispaceShipState2, false, allowSwapsAndBigfoots, 0))
					{
						list.Add(tispaceShipState2);
					}
				}
			}
			return list;
		}

		// Token: 0x060040CD RID: 16589 RVA: 0x001A1A00 File Offset: 0x0019FC00
		public bool Promote()
		{
			if (TIGameState.Valid(this.ship))
			{
				int rank = this.rank;
				this.rank = Mathf.Clamp(this.rank + 1, 1, 3);
				if (this.ref_faction.isActivePlayer && this.rank > rank && this.rank == 3 && this.templateName == "Officer_Admiral")
				{
					this.ref_faction.UnlockAchievement("admiral");
				}
				if (this.rank > this.maxRank)
				{
					this.retirementDate.AddYears(5);
				}
				this.maxRank = this.rank;
				if (rank != this.rank)
				{
					GameControl.eventManager.TriggerEvent(new ShipOfficerPromoted(this), null, new object[] { this, this.ship });
					this.SetDisplayName();
					this.OnOfficerChange();
					return true;
				}
			}
			return false;
		}

		// Token: 0x060040CE RID: 16590 RVA: 0x001A1ADC File Offset: 0x0019FCDC
		public void RetireOfficer()
		{
			TINotificationQueueState.LogOfficerRetires(this);
			this.DeleteOfficer(false);
		}

		// Token: 0x060040CF RID: 16591 RVA: 0x001A1AEC File Offset: 0x0019FCEC
		public void DeleteOfficer(bool KIA)
		{
			if (TIGameState.Valid(this.ship))
			{
				if (KIA)
				{
					GameControl.eventManager.TriggerEvent(new ShipOfficerKilled(this.ship, this.officerName, this.DisplayNameAndJob), null, new object[] { this.ship });
				}
				this.OnOfficerChange();
				this.ship.officers.Remove(this);
			}
			else if (TIGameState.Valid(this.hab))
			{
				this.hab.officersOnBoard.Remove(this);
			}
			GameStateManager.RemoveGameState<TIOfficerState>(base.ID, false);
		}

		// Token: 0x060040D0 RID: 16592 RVA: 0x001A1B80 File Offset: 0x0019FD80
		public bool TransferOfficerBetweenShips(TISpaceShipState newShip, bool refitTransfer, bool swap, bool overrideChecks = false)
		{
			if (refitTransfer || overrideChecks || this.CanTransferOfficerBetweenShips(this.ship, newShip, false, swap, 0))
			{
				if (TIGameState.Valid(this.ship))
				{
					this.priorShips.AddUnique(this.ship);
					this.ship.officers.Remove(this);
				}
				if (!refitTransfer)
				{
					this.OnOfficerChange();
				}
				newShip.officers.Add(this);
				newShip.CheckOfficersOnShipAchievement();
				this.ship = newShip;
				this.OnOfficerChange();
				this.hab = null;
				return true;
			}
			return false;
		}

		// Token: 0x060040D1 RID: 16593 RVA: 0x001A1C08 File Offset: 0x0019FE08
		public bool TransferOfficer_FromHabToShip(TISpaceShipState newShip, bool swap, bool skipValidation = false)
		{
			if (skipValidation || this.CanTransferOfficer(this.hab, newShip, skipValidation, swap, 0))
			{
				if (TIGameState.Valid(this.hab))
				{
					this.hab.officersOnBoard.Remove(this);
				}
				this.OnOfficerChange();
				newShip.officers.Add(this);
				newShip.CheckOfficersOnShipAchievement();
				this.ship = newShip;
				this.hab = null;
				this.OnOfficerChange();
				return true;
			}
			return false;
		}

		// Token: 0x060040D2 RID: 16594 RVA: 0x001A1C78 File Offset: 0x0019FE78
		public bool TransferOfficer_ToHab(TIHabState hab, bool overrideLocation, bool swap, bool skipValidation = false)
		{
			if (skipValidation || this.CanTransferOfficerToHab(hab, overrideLocation, swap, 0))
			{
				if (TIGameState.Valid(this.ship))
				{
					this.priorShips.AddUnique(this.ship);
					this.ship.officers.Remove(this);
				}
				hab.officersOnBoard.Add(this);
				this.OnOfficerChange();
				this.ship = null;
				this.hab = hab;
				return true;
			}
			return false;
		}

		// Token: 0x060040D3 RID: 16595 RVA: 0x001A1CE9 File Offset: 0x0019FEE9
		public bool TransferOfficerBetweenHabs(TIHabState destination)
		{
			if (this.CanTransferOfficersBetweenHabs(destination, true, 0))
			{
				this.hab.officersOnBoard.Remove(this);
				destination.officersOnBoard.Add(this);
				this.hab = destination;
				return true;
			}
			return false;
		}

		// Token: 0x060040D4 RID: 16596 RVA: 0x001A1D1E File Offset: 0x0019FF1E
		public bool ValidEscapeHab(TIHabState destination)
		{
			return TIGameState.Valid(destination) && destination != this.hab && destination.faction == this.ref_faction && destination.CanStoreOfficer(false, 0);
		}

		// Token: 0x060040D5 RID: 16597 RVA: 0x001A1D54 File Offset: 0x0019FF54
		public bool Escape(bool allowToSameFleet, bool forceToDockedHab)
		{
			if (!this.location.GetState().isSpaceShipState)
			{
				return false;
			}
			if (forceToDockedHab && this.ship != null && this.ship.fleet.dockedAtHab && this.ship.fleet.dockedLocation.ref_faction == this.ship.faction && this.TransferOfficer_ToHab(this.ship.fleet.dockedLocation.ref_hab, true, false, false))
			{
				return true;
			}
			TINaturalSpaceObjectState ref_naturalSpaceObject = this.ref_naturalSpaceObject;
			List<TIHabState> list = ((ref_naturalSpaceObject != null) ? ref_naturalSpaceObject.habsInSystem.Where<TIHabState>((TIHabState x) => this.ValidEscapeHab(x)).ToList<TIHabState>() : null) ?? new List<TIHabState>();
			if (list.Count <= 0)
			{
				List<TISpaceFleetState> list2 = new List<TISpaceFleetState>();
				if (this.hab != null)
				{
					list2 = this.hab.dockedFleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x.faction == this.ref_faction).ToList<TISpaceFleetState>();
					if (list2.SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships).None<TISpaceShipState>((TISpaceShipState x) => this.OfficerAllowedForShip(x, false, 0)))
					{
						list2 = (from x in this.hab.GetNearbyIdleAlliedFleets(null)
							where x.faction == this.ref_faction
							select x).ToList<TISpaceFleetState>();
					}
				}
				else
				{
					list2 = (from x in this.ship.fleet.GetNearbyIdleAlliedFleets(null)
						where x.faction == this.ref_faction
						select x).ToList<TISpaceFleetState>();
				}
				if (this.ref_fleet != null)
				{
					if (allowToSameFleet)
					{
						list2.AddUnique(this.ref_fleet);
					}
					else
					{
						list2.Remove(this.ref_fleet);
					}
				}
				if (list2.Count > 0)
				{
					List<TISpaceShipState> list3 = new List<TISpaceShipState>();
					if (allowToSameFleet && list2.Contains(this.ref_fleet))
					{
						list3 = this.ref_fleet.ships.Where<TISpaceShipState>((TISpaceShipState x) => x != this.ship && this.OfficerAllowedForShip(x, false, 0)).ToList<TISpaceShipState>();
					}
					if (list3.Count == 0)
					{
						list3 = (from x in list2.SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships)
							where x != this.ship && this.OfficerAllowedForShip(x, false, 0)
							select x).ToList<TISpaceShipState>();
					}
					if (list3.Count > 0)
					{
						if (this.hab != null)
						{
							return this.TransferOfficer_FromHabToShip(list3.SelectRandomItem<TISpaceShipState>(), false, false);
						}
						return this.TransferOfficerBetweenShips(list3.SelectRandomItem<TISpaceShipState>(), false, false, false);
					}
				}
				return false;
			}
			if (this.hab != null)
			{
				return this.TransferOfficerBetweenHabs(list.SelectRandomItem<TIHabState>());
			}
			return this.TransferOfficer_ToHab(list.SelectRandomItem<TIHabState>(), true, false, false);
		}

		// Token: 0x060040D6 RID: 16598 RVA: 0x001A1FEF File Offset: 0x001A01EF
		public void OnOfficerChange()
		{
			if (TIGameState.Valid(this.ship))
			{
				this.ship.SetMissionControlConsumption();
				this.ship.SetPropulsionValuesDirty(true, false);
			}
		}

		// Token: 0x060040D7 RID: 16599 RVA: 0x001A2018 File Offset: 0x001A0218
		public float SumOfficerEffects(OfficerEffectType effectType, float baseValue)
		{
			float num = baseValue;
			foreach (OfficerEffect officerEffect in this.template.GetOfficerEffectsByLevel(this.rank))
			{
				if (officerEffect.effect == effectType)
				{
					switch (TIOfficerTemplate.OfficerEffectOperation[effectType])
					{
					case StatModSetOperation.SetToFixedValue:
						num = officerEffect.value;
						break;
					case StatModSetOperation.IncreaseToValue:
						if (num < officerEffect.value)
						{
							num = officerEffect.value;
						}
						break;
					case StatModSetOperation.DecreaseToValue:
						if (num > officerEffect.value)
						{
							num = officerEffect.value;
						}
						break;
					case StatModSetOperation.Additive:
						num += officerEffect.value;
						break;
					case StatModSetOperation.Multiplicative:
						num *= officerEffect.value;
						break;
					}
				}
			}
			return num - baseValue;
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x060040D8 RID: 16600 RVA: 0x001A20F4 File Offset: 0x001A02F4
		public OfficerCarrierState location
		{
			get
			{
				OfficerCarrierState ship = this.ship;
				return ship ?? this.hab;
			}
		}

		// Token: 0x060040D9 RID: 16601 RVA: 0x001A2114 File Offset: 0x001A0314
		public static string RankStarsInline(int rank)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < rank; i++)
			{
				stringBuilder.Append(TemplateManager.global.starInlineSpritePath);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x060040DA RID: 16602 RVA: 0x001A214A File Offset: 0x001A034A
		// (set) Token: 0x060040DB RID: 16603 RVA: 0x001A2152 File Offset: 0x001A0352
		public bool isDummy { get; private set; }

		// Token: 0x060040DC RID: 16604 RVA: 0x001A215C File Offset: 0x001A035C
		public TIOfficerState CreateDummy(TISpaceShipState ship)
		{
			TIOfficerState tiofficerState = Activator.CreateInstance(typeof(TIOfficerState)) as TIOfficerState;
			tiofficerState.isDummy = true;
			tiofficerState.templateName = this.templateName;
			tiofficerState.rank = this.rank;
			tiofficerState.maxRank = this.maxRank;
			tiofficerState.creationDate = this.creationDate;
			tiofficerState.retirementDate = this.retirementDate;
			tiofficerState.officerName = this.officerName;
			tiofficerState.SetDisplayName();
			tiofficerState.ship = ship;
			ship.officers.Add(tiofficerState);
			return tiofficerState;
		}

		// Token: 0x0400271A RID: 10010
		public List<TISpaceShipState> priorShips = new List<TISpaceShipState>();
	}
}
