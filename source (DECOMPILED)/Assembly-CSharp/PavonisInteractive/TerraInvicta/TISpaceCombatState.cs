using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using FullSerializer;
using ModestTree;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007A9 RID: 1961
	public class TISpaceCombatState : TIGameState
	{
		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06004252 RID: 16978 RVA: 0x001AB61D File Offset: 0x001A981D
		public static TISpaceCombatState CurrentActiveCombat
		{
			get
			{
				return GameControl.spaceCombat.combatState;
			}
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06004253 RID: 16979 RVA: 0x001AB629 File Offset: 0x001A9829
		public TISpaceCombatTemplate template
		{
			get
			{
				return this.GetMyTemplate<TISpaceCombatTemplate>();
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06004254 RID: 16980 RVA: 0x001AB631 File Offset: 0x001A9831
		// (set) Token: 0x06004255 RID: 16981 RVA: 0x001AB639 File Offset: 0x001A9839
		public Dictionary<TIFactionState, CombatStance> stances { get; private set; }

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06004256 RID: 16982 RVA: 0x001AB642 File Offset: 0x001A9842
		// (set) Token: 0x06004257 RID: 16983 RVA: 0x001AB64A File Offset: 0x001A984A
		public Dictionary<TIFactionState, float> bids_kps { get; private set; }

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06004258 RID: 16984 RVA: 0x001AB653 File Offset: 0x001A9853
		// (set) Token: 0x06004259 RID: 16985 RVA: 0x001AB65B File Offset: 0x001A985B
		public double precombatDuration_s { get; private set; }

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x0600425A RID: 16986 RVA: 0x001AB664 File Offset: 0x001A9864
		// (set) Token: 0x0600425B RID: 16987 RVA: 0x001AB66C File Offset: 0x001A986C
		public float combatBalance { get; private set; }

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x0600425C RID: 16988 RVA: 0x001AB675 File Offset: 0x001A9875
		// (set) Token: 0x0600425D RID: 16989 RVA: 0x001AB67D File Offset: 0x001A987D
		public bool initialized { get; private set; }

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x0600425E RID: 16990 RVA: 0x001AB686 File Offset: 0x001A9886
		// (set) Token: 0x0600425F RID: 16991 RVA: 0x001AB68E File Offset: 0x001A988E
		public bool fightersInitialized { get; private set; }

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06004260 RID: 16992 RVA: 0x001AB697 File Offset: 0x001A9897
		public TISpaceFleetState attacker
		{
			get
			{
				return this.fleets[0];
			}
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06004261 RID: 16993 RVA: 0x001AB6A1 File Offset: 0x001A98A1
		public TIFactionState attackingFaction
		{
			get
			{
				return this.fleets[0].faction;
			}
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06004262 RID: 16994 RVA: 0x001AB6B0 File Offset: 0x001A98B0
		public TIFactionState defendingFaction
		{
			get
			{
				TISpaceFleetState tispaceFleetState = this.fleets[1];
				return ((tispaceFleetState != null) ? tispaceFleetState.faction : null) ?? this.hab.faction;
			}
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06004263 RID: 16995 RVA: 0x001AB6D5 File Offset: 0x001A98D5
		// (set) Token: 0x06004264 RID: 16996 RVA: 0x001AB6DD File Offset: 0x001A98DD
		public TIFactionState winner { get; private set; }

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06004265 RID: 16997 RVA: 0x001AB6E6 File Offset: 0x001A98E6
		// (set) Token: 0x06004266 RID: 16998 RVA: 0x001AB6EE File Offset: 0x001A98EE
		public TIFactionState loser { get; private set; }

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06004267 RID: 16999 RVA: 0x001AB6F8 File Offset: 0x001A98F8
		public TISpaceFleetState winningFleet
		{
			get
			{
				if (this.draw)
				{
					return null;
				}
				if (this.fleets[0] != null && this.fleets[0].faction == this.winner)
				{
					return this.fleets[0];
				}
				if (this.fleets[1] != null && this.fleets[1].faction == this.winner)
				{
					return this.fleets[1];
				}
				return null;
			}
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06004268 RID: 17000 RVA: 0x001AB778 File Offset: 0x001A9978
		public TISpaceFleetState losingFleet
		{
			get
			{
				if (this.draw)
				{
					return null;
				}
				if (this.fleets[0] != null && this.fleets[0].faction == this.loser)
				{
					return this.fleets[0];
				}
				if (this.fleets[1] != null && this.fleets[1].faction == this.loser)
				{
					return this.fleets[1];
				}
				return null;
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06004269 RID: 17001 RVA: 0x001AB7F6 File Offset: 0x001A99F6
		// (set) Token: 0x0600426A RID: 17002 RVA: 0x001AB7FE File Offset: 0x001A99FE
		public bool draw { get; private set; }

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x0600426B RID: 17003 RVA: 0x001AB807 File Offset: 0x001A9A07
		// (set) Token: 0x0600426C RID: 17004 RVA: 0x001AB80F File Offset: 0x001A9A0F
		public bool bothSidesDestroyed { get; private set; }

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x0600426D RID: 17005 RVA: 0x001AB818 File Offset: 0x001A9A18
		// (set) Token: 0x0600426E RID: 17006 RVA: 0x001AB820 File Offset: 0x001A9A20
		public bool oneSideDestroyed { get; private set; }

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x0600426F RID: 17007 RVA: 0x001AB829 File Offset: 0x001A9A29
		public override List<TIFactionState> ref_factions
		{
			get
			{
				return this.factions.ToList<TIFactionState>();
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06004270 RID: 17008 RVA: 0x001AB836 File Offset: 0x001A9A36
		public override TIOrbitState ref_orbit
		{
			get
			{
				if (!(this.hab != null))
				{
					return this.fleets[0].ref_orbit;
				}
				return this.hab.ref_orbit;
			}
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06004271 RID: 17009 RVA: 0x001AB85F File Offset: 0x001A9A5F
		public override TIHabState ref_hab
		{
			get
			{
				return this.hab;
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06004272 RID: 17010 RVA: 0x001AB867 File Offset: 0x001A9A67
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				TIOrbitState ref_orbit = this.ref_orbit;
				if (ref_orbit == null)
				{
					return null;
				}
				return ref_orbit.ref_naturalSpaceObject;
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06004273 RID: 17011 RVA: 0x001AB87A File Offset: 0x001A9A7A
		public override TILagrangePointState ref_lagrangePoint
		{
			get
			{
				TIOrbitState ref_orbit = this.ref_orbit;
				if (ref_orbit == null)
				{
					return null;
				}
				return ref_orbit.ref_lagrangePoint;
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06004274 RID: 17012 RVA: 0x001AB88D File Offset: 0x001A9A8D
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				TIOrbitState ref_orbit = this.ref_orbit;
				if (ref_orbit == null)
				{
					return null;
				}
				return ref_orbit.ref_spaceBody;
			}
		}

		// Token: 0x06004275 RID: 17013 RVA: 0x001AB8A0 File Offset: 0x001A9AA0
		public TIFactionState primaryCombatFaction(TIFactionState faction)
		{
			if (!this.factions.Contains(faction))
			{
				return this.factions.First<TIFactionState>((TIFactionState x) => x.permanentAlly(faction));
			}
			return faction;
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06004276 RID: 17014 RVA: 0x001AB8EB File Offset: 0x001A9AEB
		public override bool inSpace
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06004277 RID: 17015 RVA: 0x001AB8EE File Offset: 0x001A9AEE
		public bool HaveStancesBeenSelected
		{
			get
			{
				if (this.stances.Count == 2)
				{
					return this.stances.None<KeyValuePair<TIFactionState, CombatStance>>((KeyValuePair<TIFactionState, CombatStance> x) => x.Value == CombatStance.NotYetSet);
				}
				return false;
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06004278 RID: 17016 RVA: 0x001AB92A File Offset: 0x001A9B2A
		public bool HaveBidsBeenSubmitted
		{
			get
			{
				return this.bids_kps.Count == 2;
			}
		}

		// Token: 0x06004279 RID: 17017 RVA: 0x001AB93C File Offset: 0x001A9B3C
		public TISpaceFleetState GetFleet(TIFactionState faction)
		{
			if (!(faction != null))
			{
				return null;
			}
			TISpaceAssetState tispaceAssetState = this.assets[faction].FirstOrDefault<TISpaceAssetState>((TISpaceAssetState x) => x.objectType == SpaceObjectType.Fleet);
			return ((tispaceAssetState != null) ? tispaceAssetState.ref_fleet : null) ?? null;
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x0600427A RID: 17018 RVA: 0x001AB995 File Offset: 0x001A9B95
		public TISpaceFleetState fleeingFleet
		{
			get
			{
				return this.GetFleet(this.stances.Keys.FirstOrDefault<TIFactionState>((TIFactionState x) => this.stances[x] == CombatStance.Evade));
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x0600427B RID: 17019 RVA: 0x001AB9B9 File Offset: 0x001A9BB9
		public TISpaceFleetState chasingFleet
		{
			get
			{
				return this.GetFleet(this.stances.Keys.FirstOrDefault<TIFactionState>((TIFactionState x) => this.stances[x] == CombatStance.Pursue || this.stances[x] == CombatStance.ExtendedPursuit_Stretch || this.stances[x] == CombatStance.ExtendedPursuit_Envelop));
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x0600427C RID: 17020 RVA: 0x001AB9DD File Offset: 0x001A9BDD
		public float LowestPursuitDVBid_kps
		{
			get
			{
				Dictionary<TIFactionState, float>.ValueCollection values = this.bids_kps.Values;
				if (values == null)
				{
					return 0f;
				}
				return values.Min();
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x0600427D RID: 17021 RVA: 0x001AB9F9 File Offset: 0x001A9BF9
		// (set) Token: 0x0600427E RID: 17022 RVA: 0x001ABA01 File Offset: 0x001A9C01
		public Dictionary<TIFactionState, List<CombatStance>> allowedStances { get; private set; }

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x0600427F RID: 17023 RVA: 0x001ABA0A File Offset: 0x001A9C0A
		// (set) Token: 0x06004280 RID: 17024 RVA: 0x001ABA12 File Offset: 0x001A9C12
		[fsIgnore]
		public bool requiresBidding { get; private set; }

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06004281 RID: 17025 RVA: 0x001ABA1B File Offset: 0x001A9C1B
		// (set) Token: 0x06004282 RID: 17026 RVA: 0x001ABA23 File Offset: 0x001A9C23
		[fsIgnore]
		public bool combatOccurs { get; private set; }

		// Token: 0x06004283 RID: 17027 RVA: 0x001ABA2C File Offset: 0x001A9C2C
		public TIHabState AlliedHab(CombatWeaponCarrierState combatant)
		{
			if (!(this.hab != null) || !combatant.GetFaction().permanentAlly(this.hab.faction))
			{
				return null;
			}
			return this.hab;
		}

		// Token: 0x06004284 RID: 17028 RVA: 0x001ABA5C File Offset: 0x001A9C5C
		public TIHabState AlliedHab(CombatTargetableState combatant)
		{
			if (!(this.hab != null) || !combatant.GetTargetableState().ref_faction.permanentAlly(this.hab.faction))
			{
				return null;
			}
			return this.hab;
		}

		// Token: 0x06004285 RID: 17029 RVA: 0x001ABA91 File Offset: 0x001A9C91
		public TIHabState AlliedHab(TIFactionState faction)
		{
			if (!(this.hab != null) || !faction.permanentAlly(this.hab.faction))
			{
				return null;
			}
			return this.hab;
		}

		// Token: 0x06004286 RID: 17030 RVA: 0x001ABABC File Offset: 0x001A9CBC
		public override bool Initialize()
		{
			this.shipWaypoints = new Dictionary<TISpaceShipState, List<TISpaceCombatWaypointState>>();
			this.fleets = new TISpaceFleetState[2];
			this.factions = new TIFactionState[2];
			this.stances = new Dictionary<TIFactionState, CombatStance>();
			this.bids_kps = new Dictionary<TIFactionState, float>();
			this.assets = new Dictionary<TIFactionState, List<TISpaceAssetState>>();
			this.allowedStances = new Dictionary<TIFactionState, List<CombatStance>>();
			this.active = false;
			this.precombatDuration_s = 0.0;
			this.preservedFleetCompositions = new Dictionary<TIFactionState, List<PreservedFleetRecord>>();
			return true;
		}

		// Token: 0x06004287 RID: 17031 RVA: 0x001ABB3A File Offset: 0x001A9D3A
		public override void PostGlobalGameStateCreateInit_2()
		{
			if (this.preservedFleetCompositions == null)
			{
				this.preservedFleetCompositions = new Dictionary<TIFactionState, List<PreservedFleetRecord>>();
			}
		}

		// Token: 0x06004288 RID: 17032 RVA: 0x001ABB50 File Offset: 0x001A9D50
		public override void PostInitializationInit_4()
		{
			if (this.bids_kps == null)
			{
				this.bids_kps = new Dictionary<TIFactionState, float>();
			}
		}

		// Token: 0x06004289 RID: 17033 RVA: 0x001ABB72 File Offset: 0x001A9D72
		public bool STOFighterEligibleCombat(TIFactionState faction)
		{
			TIOrbitState ref_orbit = this.ref_orbit;
			return ref_orbit != null && ref_orbit.isEarthLEO && ((faction.IsAlienFaction && GameStateManager.AlienNation().extant) || TIGlobalValuesState.CanAnyHumanNationUsePriority(PriorityType.Military_BuildSTOSquadron));
		}

		// Token: 0x0600428A RID: 17034 RVA: 0x001ABBA7 File Offset: 0x001A9DA7
		public bool CanContributeSTOFightersToCombat(TIFactionState faction)
		{
			TIOrbitState ref_orbit = this.ref_orbit;
			return ref_orbit != null && ref_orbit.isEarthLEO && faction.EarthSTOFightersAvailable > 0;
		}

		// Token: 0x0600428B RID: 17035 RVA: 0x001ABBC8 File Offset: 0x001A9DC8
		public void AddFightersToCombat(TIFactionState faction, Dictionary<TINationState, PlannedFighters> fighterPlan)
		{
			this.STOFighterPlans[faction] = fighterPlan;
		}

		// Token: 0x0600428C RID: 17036 RVA: 0x001ABBD8 File Offset: 0x001A9DD8
		public void CreateFighterGameStates()
		{
			this.fightersInitialized = true;
			using (Dictionary<TIFactionState, Dictionary<TINationState, PlannedFighters>>.KeyCollection.Enumerator enumerator = this.STOFighterPlans.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIFactionState faction = enumerator.Current;
					Func<TISpaceFleetState, bool> <>9__0;
					foreach (TINationState tinationState in this.STOFighterPlans[faction].Keys)
					{
						int count = this.STOFighterPlans[faction][tinationState].count;
						if (count > 0)
						{
							TISpaceShipTemplate fighter = this.STOFighterPlans[faction][tinationState].fighter;
							TemplateManager.Add(fighter, typeof(TISpaceShipTemplate), true);
							List<TISpaceShipState> list = new List<TISpaceShipState>();
							for (int i = 0; i < count; i++)
							{
								TIResourcesCost tiresourcesCost = new TIResourcesCost();
								tiresourcesCost.AddCost(FactionResource.Boost, fighter.wetMass_tons * TemplateManager.global.spaceResourceToTons, true);
								if (tiresourcesCost.CanAfford(faction, 1f, null, float.PositiveInfinity))
								{
									tiresourcesCost.PayCost(faction, "Fighter Launch");
									TISpaceShipState tispaceShipState = (TISpaceShipState)fighter.CreateGameState();
									tispaceShipState.InitWithTemplate(fighter);
									TIGameState tigameState = tispaceShipState;
									string text = "UI.Precombat.FighterCallsign";
									object[] array = new object[2];
									array[0] = fighter.displayName;
									int num = 1;
									int j = i + 1;
									array[num] = j.ToString();
									tigameState.displayName = Loc.T(text, array);
									list.Add(tispaceShipState);
									this.STOFighterPlans[faction][tinationState].AddFighterState(tispaceShipState);
								}
								else
								{
									this.STOFighterPlans[faction][tinationState].count--;
								}
							}
							IEnumerable<TISpaceFleetState> enumerable = this.fleets;
							Func<TISpaceFleetState, bool> func;
							if ((func = <>9__0) == null)
							{
								func = (<>9__0 = delegate(TISpaceFleetState x)
								{
									TIFactionState faction2 = x.faction;
									return faction2 != null && faction2.permanentAlly(faction);
								});
							}
							TISpaceFleetState tispaceFleetState = enumerable.First<TISpaceFleetState>(func);
							TISpaceFleetState tispaceFleetState2 = TISpaceFleetState.CreateAtRunTime(faction, list, this.GetLocation(faction).ref_orbit, tispaceFleetState, null, false, true, null);
							this.dummyFleetStates.Add(tispaceFleetState2);
							tispaceFleetState.AddShipsToFleet(new List<TISpaceShipState>(list), tispaceFleetState2, false, false);
						}
					}
				}
			}
			foreach (TIFactionState tifactionState in this.factions)
			{
				foreach (TISpaceAssetState tispaceAssetState in this.assets[tifactionState].ToList<TISpaceAssetState>())
				{
					if (tispaceAssetState.isSpaceFleetState)
					{
						List<TISpaceShipState> ships = tispaceAssetState.ref_fleet.ships;
						if (ships != null && ships.Count == 0)
						{
							TISpaceFleetState ref_fleet = tispaceAssetState.ref_fleet;
							this.assets[tifactionState].Remove(ref_fleet);
						}
					}
				}
			}
		}

		// Token: 0x0600428D RID: 17037 RVA: 0x001ABF38 File Offset: 0x001AA138
		public void CleanUpFighterGameStates()
		{
			List<TISpaceShipTemplate> list = new List<TISpaceShipTemplate>();
			using (Dictionary<TIFactionState, Dictionary<TINationState, PlannedFighters>>.KeyCollection.Enumerator enumerator = this.STOFighterPlans.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIFactionState faction = enumerator.Current;
					Func<TIFactionState, bool> <>9__1;
					foreach (TINationState tinationState in this.STOFighterPlans[faction].Keys)
					{
						foreach (TISpaceShipState tispaceShipState in this.STOFighterPlans[faction][tinationState].fighterStates)
						{
							if (!TIGameState.Valid(tispaceShipState) || tispaceShipState.ShipDestroyed())
							{
								tinationState.regions.Where<TIRegionState>((TIRegionState x) => x.numSTOFighters > 0).SelectRandomItem<TIRegionState>().numSTOFighters--;
								if (tispaceShipState != null)
								{
									TISpaceShipState tispaceShipState2 = tispaceShipState;
									bool flag = false;
									IEnumerable<TIFactionState> enumerable = this.factions;
									Func<TIFactionState, bool> func;
									if ((func = <>9__1) == null)
									{
										func = (<>9__1 = (TIFactionState x) => !x.permanentAlly(faction));
									}
									tispaceShipState2.DestroyShip(flag, enumerable.FirstOrDefault<TIFactionState>(func));
								}
							}
							else if (tispaceShipState.badlyDamaged)
							{
								tispaceShipState.DestroyShip(false, null);
								tinationState.regions.Where<TIRegionState>((TIRegionState x) => x.numSTOFighters > 0).SelectRandomItem<TIRegionState>().SetSTOFighterOnCooldown(14);
							}
							else
							{
								tispaceShipState.DestroyShip(false, null);
								tinationState.regions.Where<TIRegionState>((TIRegionState x) => x.numSTOFighters > 0).SelectRandomItem<TIRegionState>().SetSTOFighterOnCooldown(7);
							}
						}
						list.AddUnique(this.STOFighterPlans[faction][tinationState].fighter);
					}
				}
			}
			list.ForEach(delegate(TISpaceShipTemplate x)
			{
				TemplateManager.Remove<TISpaceShipTemplate>(x);
			});
		}

		// Token: 0x0600428E RID: 17038 RVA: 0x001AC1D4 File Offset: 0x001AA3D4
		public void CacheCombatValues()
		{
			this.fleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x != null).SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships).ToList<TISpaceShipState>()
				.ForEach(delegate(TISpaceShipState ship)
				{
					this.maxDeltaVAvailableForCombat_kps.Add(ship, ship.AvailableDeltaVForCombat_kps());
				});
			foreach (TISpaceFleetState tispaceFleetState in this.fleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x != null))
			{
				Dictionary<TIFactionState, float> dictionary = this.initialFactionFleetStrengths;
				TIFactionState faction = tispaceFleetState.faction;
				dictionary[faction] += tispaceFleetState.SpaceCombatValue();
			}
			float num = this.assets[this.factions[0]].Sum<TISpaceAssetState>((TISpaceAssetState x) => x.SpaceCombatValue());
			float num2 = this.assets[this.factions[0]].Sum<TISpaceAssetState>((TISpaceAssetState x) => x.SpaceCombatValue()) + this.assets[this.factions[1]].Sum<TISpaceAssetState>((TISpaceAssetState x) => x.SpaceCombatValue());
			this.combatBalance = ((num2 == 0f) ? 10f : (num / num2));
		}

		// Token: 0x0600428F RID: 17039 RVA: 0x001AC38C File Offset: 0x001AA58C
		public void SetRequiresBidding()
		{
			if (!this.HaveStancesBeenSelected)
			{
				return;
			}
			this.CreateFighterGameStates();
			this.CacheCombatValues();
			CombatStance[] array = this.stances.Values.ToArray<CombatStance>();
			this.requiresBidding = (array[0] == CombatStance.Pursue && array[1] == CombatStance.Evade) || (array[0] == CombatStance.Evade && array[1] == CombatStance.Pursue);
		}

		// Token: 0x06004290 RID: 17040 RVA: 0x001AC3E3 File Offset: 0x001AA5E3
		public static bool OnTieBidDoesTheFirstFleetWin(TISpaceFleetState fleet0, TISpaceFleetState fleet1)
		{
			return TISpaceCombatState.OnTieBidDoesTheFirstFleetWin(fleet0.pursuitAcceleration_mps2, fleet0.availableDeltaVforPrecombat_mps, fleet1.pursuitAcceleration_mps2, fleet1.availableDeltaVforPrecombat_mps, TISpaceCombatState.GetPursuitDistance_m(fleet0, fleet1));
		}

		// Token: 0x06004291 RID: 17041 RVA: 0x001AC40C File Offset: 0x001AA60C
		public static bool OnTieBidDoesTheFirstFleetWin(float fleet0_accel_mps2, float fleet0_DV_mps, float fleet1_accel_mps2, float fleet1_DV_mps, float distancePursuitCovers_m)
		{
			float num = Mathf.Min(fleet0_DV_mps, fleet1_DV_mps);
			float num2 = TISpaceCombatState.MaxDVBidForPursuit_mps(fleet0_accel_mps2, fleet0_DV_mps, fleet1_accel_mps2, fleet1_DV_mps, distancePursuitCovers_m);
			if (num <= num2)
			{
				return fleet0_DV_mps > fleet1_DV_mps;
			}
			return fleet0_accel_mps2 > fleet1_accel_mps2;
		}

		// Token: 0x06004292 RID: 17042 RVA: 0x001AC438 File Offset: 0x001AA638
		public static List<TISpaceShipState> PursuerSubsetThatCanCatchEnemyFleet(TISpaceFleetState pursuingFleet, TISpaceFleetState fleeingFleet, out bool envelopment)
		{
			List<TISpaceShipState> shipsCanCatch = new List<TISpaceShipState>();
			float pursuitDistance_m = TISpaceCombatState.GetPursuitDistance_m(pursuingFleet, fleeingFleet);
			float pursuitAcceleration_mps = fleeingFleet.pursuitAcceleration_mps2;
			float availableDeltaVforPrecombat_mps = fleeingFleet.availableDeltaVforPrecombat_mps;
			foreach (TISpaceShipState tispaceShipState in pursuingFleet.ships)
			{
				if (TISpaceCombatState.OnTieBidDoesTheFirstFleetWin(tispaceShipState.pursuitAcceleration_mps2, tispaceShipState.AvailableDeltaVForCombat_kps(), pursuitAcceleration_mps, availableDeltaVforPrecombat_mps, pursuitDistance_m))
				{
					shipsCanCatch.Add(tispaceShipState);
				}
			}
			float num = Mathf.Min(pursuitAcceleration_mps, pursuingFleet.ships.Max<TISpaceShipState>((TISpaceShipState x) => x.combatAcceleration_mps2));
			Dictionary<int, List<TISpaceShipState>> dictionary = new Dictionary<int, List<TISpaceShipState>>();
			if (num > 0f)
			{
				int num2 = 0;
				using (IEnumerator<float> enumerator2 = pursuingFleet.ships.Select<TISpaceShipState, float>((TISpaceShipState x) => x.combatAcceleration_mps2).Distinct<float>().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						float accelerationTesting_mps = enumerator2.Current;
						List<TISpaceShipState> list = pursuingFleet.ships.Where<TISpaceShipState>((TISpaceShipState x) => x.combatAcceleration_mps2 >= accelerationTesting_mps && x.AvailableDeltaVForCombat_kps() > 0f).ToList<TISpaceShipState>();
						if (list.Count > 0)
						{
							float num3 = TISpaceCombatState.DVBurnToEnvelop_kps(list, pursuingFleet, fleeingFleet);
							foreach (TISpaceShipState tispaceShipState2 in list.ToList<TISpaceShipState>())
							{
								if (tispaceShipState2.AvailableDeltaVForCombat_kps() <= num3)
								{
									list.Remove(tispaceShipState2);
								}
							}
							dictionary.Add(num2, new List<TISpaceShipState>());
							if (list.Count > 0)
							{
								float num4 = accelerationTesting_mps / pursuitAcceleration_mps;
								ulong num5 = (ulong)Mathf.Max(3f, 1f + Mathf.Round(Mathf.Pow(1f / num4, 3.1415927f)));
								if (num5 < 2147483647UL)
								{
									int num6 = (int)num5;
									if (list.Count / num6 >= 1)
									{
										list = list.OrderByDescending<TISpaceShipState, float>((TISpaceShipState x) => x.SpaceCombatValue(false, 0f)).ToList<TISpaceShipState>();
										Dictionary<int, List<TISpaceShipState>> dictionary2 = new Dictionary<int, List<TISpaceShipState>>();
										for (int i = 0; i < num6; i++)
										{
											dictionary2.Add(i, new List<TISpaceShipState>());
										}
										int num7 = 0;
										bool flag = false;
										foreach (TISpaceShipState tispaceShipState3 in list.ToList<TISpaceShipState>())
										{
											dictionary2[num7].Add(tispaceShipState3);
											if (flag)
											{
												num7--;
												if (num7 < 0)
												{
													num7 = 0;
													flag = false;
												}
											}
											else
											{
												num7++;
												if (num7 >= num6)
												{
													num7 = num6 - 1;
													flag = true;
												}
											}
										}
										dictionary[num2].AddRange(dictionary2.Values.SelectRandomItem<List<TISpaceShipState>>());
									}
								}
							}
						}
						num2++;
					}
				}
			}
			List<TISpaceShipState> list2 = new List<TISpaceShipState>();
			if (dictionary.Values.Any<List<TISpaceShipState>>((List<TISpaceShipState> x) => x.Count > 0))
			{
				list2 = dictionary.Values.MaxBy<List<TISpaceShipState>, float>((List<TISpaceShipState> x) => x.Sum<TISpaceShipState>((TISpaceShipState x) => x.SpaceCombatValue(false, 0f)));
				if (shipsCanCatch.Count == 0 || (list2.Count > 0 && list2.Sum<TISpaceShipState>((TISpaceShipState x) => x.SpaceCombatValue(false, TISpaceCombatState.ExtendedDVBurn_kps(shipsCanCatch, pursuingFleet, fleeingFleet, true))) > shipsCanCatch.Sum<TISpaceShipState>((TISpaceShipState x) => x.SpaceCombatValue(false, TISpaceCombatState.ExtendedDVBurn_kps(shipsCanCatch, pursuingFleet, fleeingFleet, false)))))
				{
					envelopment = true;
					return list2;
				}
			}
			envelopment = false;
			return shipsCanCatch;
		}

		// Token: 0x06004293 RID: 17043 RVA: 0x001AC8A0 File Offset: 0x001AAAA0
		public void RemoveShipsFromBattleInExtendedPursuit(List<TISpaceShipState> shipsStayingInBattle, TISpaceFleetState battleFleet)
		{
			this.newFleetsCreatedByExtendedPursuit = new List<TISpaceFleetState>();
			Dictionary<TIFactionState, List<TISpaceShipState>> dictionary = new Dictionary<TIFactionState, List<TISpaceShipState>>();
			using (List<TISpaceShipState>.Enumerator enumerator = battleFleet.ships.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TISpaceShipState ship = enumerator.Current;
					if (!shipsStayingInBattle.Contains(ship))
					{
						TIFactionState tifactionState = null;
						if (this.preservedFleetCompositions.Count > 0)
						{
							Func<PreservedFleetRecord, bool> <>9__1;
							tifactionState = this.preservedFleetCompositions.Keys.FirstOrDefault<TIFactionState>(delegate(TIFactionState x)
							{
								IEnumerable<PreservedFleetRecord> enumerable = this.preservedFleetCompositions[x];
								Func<PreservedFleetRecord, bool> func;
								if ((func = <>9__1) == null)
								{
									func = (<>9__1 = (PreservedFleetRecord x) => x.ships.Contains(ship));
								}
								return enumerable.Any<PreservedFleetRecord>(func);
							});
						}
						if (tifactionState == null)
						{
							tifactionState = ship.faction;
						}
						if (!dictionary.ContainsKey(tifactionState))
						{
							dictionary.Add(tifactionState, new List<TISpaceShipState>());
						}
						dictionary[tifactionState].Add(ship);
					}
				}
			}
			foreach (TIFactionState tifactionState2 in dictionary.Keys)
			{
				this.newFleetsCreatedByExtendedPursuit.Add(TISpaceFleetState.CreateAtRunTime(tifactionState2, dictionary[tifactionState2], this.GetLocation(tifactionState2), battleFleet, null, false, false, null));
			}
		}

		// Token: 0x06004294 RID: 17044 RVA: 0x001AC9F0 File Offset: 0x001AABF0
		private bool Approximately(float a, float b)
		{
			return Mathf.Abs(a - b) < 1E-05f;
		}

		// Token: 0x06004295 RID: 17045 RVA: 0x001ACA04 File Offset: 0x001AAC04
		public void SetRequiresCombat()
		{
			if (!this.HaveStancesBeenSelected)
			{
				return;
			}
			if (this.requiresBidding && !this.HaveBidsBeenSubmitted)
			{
				return;
			}
			if (this.requiresBidding)
			{
				if (this.stances.Values.Any<CombatStance>((CombatStance x) => x == CombatStance.ExtendedPursuit_Envelop || x == CombatStance.ExtendedPursuit_Stretch))
				{
					this.combatOccurs = true;
					return;
				}
				if (this.stances[this.factions[0]] == CombatStance.Pursue)
				{
					if (this.Approximately(this.bids_kps[this.factions[0]], this.bids_kps[this.factions[1]]) && this.Approximately(this.bids_kps[this.factions[0]], this.MaxDVBidForPursuit_mps(this.FleetFor(this.factions[0]), this.FleetFor(this.factions[1])) / 1000f))
					{
						this.combatOccurs = TISpaceCombatState.OnTieBidDoesTheFirstFleetWin(this.FleetFor(this.factions[0]), this.FleetFor(this.factions[1]));
						return;
					}
					this.combatOccurs = this.bids_kps[this.factions[0]] > this.bids_kps[this.factions[1]];
					return;
				}
				else if (this.stances[this.factions[1]] == CombatStance.Pursue)
				{
					if (this.Approximately(this.bids_kps[this.factions[0]], this.bids_kps[this.factions[1]]) && this.Approximately(this.bids_kps[this.factions[0]], this.MaxDVBidForPursuit_mps(this.FleetFor(this.factions[0]), this.FleetFor(this.factions[1])) / 1000f))
					{
						this.combatOccurs = TISpaceCombatState.OnTieBidDoesTheFirstFleetWin(this.FleetFor(this.factions[1]), this.FleetFor(this.factions[0]));
						return;
					}
					this.combatOccurs = this.bids_kps[this.factions[1]] > this.bids_kps[this.factions[0]];
					return;
				}
			}
			else
			{
				this.combatOccurs = this.stances[this.factions[0]] == CombatStance.Pursue || this.stances[this.factions[1]] == CombatStance.Pursue;
			}
		}

		// Token: 0x06004296 RID: 17046 RVA: 0x001ACC68 File Offset: 0x001AAE68
		public bool IncludesFaction(TIFactionState faction)
		{
			return this.factions.Any<TIFactionState>((TIFactionState x) => x == faction);
		}

		// Token: 0x06004297 RID: 17047 RVA: 0x001ACC9C File Offset: 0x001AAE9C
		public TISpaceFleetState FleetFor(TIFactionState faction)
		{
			return this.fleets.SingleOrDefault<TISpaceFleetState>((TISpaceFleetState fleet) => ((fleet != null) ? fleet.faction : null) == faction);
		}

		// Token: 0x06004298 RID: 17048 RVA: 0x001ACCD0 File Offset: 0x001AAED0
		public TISpaceFleetState FleetAgainst(TIFactionState faction)
		{
			return this.fleets.SingleOrDefault<TISpaceFleetState>((TISpaceFleetState fleet) => ((fleet != null) ? fleet.faction : null) != faction);
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06004299 RID: 17049 RVA: 0x001ACD01 File Offset: 0x001AAF01
		// (set) Token: 0x0600429A RID: 17050 RVA: 0x001ACD09 File Offset: 0x001AAF09
		public TISpaceFleetState cachedFleet1 { get; private set; }

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x0600429B RID: 17051 RVA: 0x001ACD12 File Offset: 0x001AAF12
		// (set) Token: 0x0600429C RID: 17052 RVA: 0x001ACD1A File Offset: 0x001AAF1A
		public TISpaceFleetState cachedFleet2 { get; private set; }

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x0600429D RID: 17053 RVA: 0x001ACD23 File Offset: 0x001AAF23
		// (set) Token: 0x0600429E RID: 17054 RVA: 0x001ACD2B File Offset: 0x001AAF2B
		public TIHabState cachedHab { get; private set; }

		// Token: 0x0600429F RID: 17055 RVA: 0x001ACD34 File Offset: 0x001AAF34
		public void CacheCombatAssets(TISpaceFleetState fleet1, TISpaceFleetState fleet2, TIHabState hab)
		{
			this.cachedFleet1 = fleet1;
			this.cachedFleet2 = fleet2;
			this.cachedHab = hab;
			this.active = false;
			if (GameStateManager.GetAllGameStates<TISpaceCombatState>(true).All<TISpaceCombatState>((TISpaceCombatState x) => !x.active) && !TIPromptQueueState.ActivePlayerHasSaveBlockingPrompt() && (fleet1.faction == GameControl.control.activePlayer || (fleet2 != null && fleet2.faction == GameControl.control.activePlayer) || (hab != null && hab.faction == GameControl.control.activePlayer && hab.ActiveCombatModules().Count > 0)))
			{
				GameStateManager.SaveAllGameStates(StartMenuController.combatAutoSaveFilepath, false);
			}
		}

		// Token: 0x060042A0 RID: 17056 RVA: 0x001ACE04 File Offset: 0x001AB004
		public void StartCombatFromStrategyLayer()
		{
			bool flag = false;
			bool flag2 = TIGameState.Valid(this.cachedFleet1) && (this.cachedFleet1.ships.Count > 0 || this.allowNoAttackingFleetAtInitialization);
			bool flag3 = TIGameState.Valid(this.cachedFleet2) && this.cachedFleet2.ships.Count > 0;
			bool flag4 = TIGameState.Valid(this.cachedHab);
			if (!flag4)
			{
				this.cachedHab = null;
			}
			if (flag2 && (flag3 || flag4))
			{
				List<TIFactionState> list = new List<TIFactionState> { this.cachedFleet1.faction };
				if (flag3)
				{
					list.AddUnique(this.cachedFleet2.faction);
				}
				else if (flag4)
				{
					list.AddUnique(this.cachedHab.coreFaction);
					if (this.cachedHab.ref_orbit.isEarthLEO && this.cachedHab.coreFaction.EarthSTOFightersAvailable > 0)
					{
						TISpaceFleetState dummyFleet = TISpaceFleetState.CreateAtRunTime(this.cachedHab.ref_faction, new List<TISpaceShipState>(), this.cachedHab.ref_orbit, null, null, false, true, null);
						dummyFleet.dummyFleet = true;
						this.dummyFleetStates.Add(dummyFleet);
						GameStateManager.AllFactions().ForEach<TIFactionState>(delegate(TIFactionState x)
						{
							dummyFleet.ForceDisplayName(x, Loc.T("LaunchSTOInterceptorsOperation.dummyFleetName", new object[] { this.cachedHab.ref_faction.adjective }));
						});
						this.cachedFleet2 = dummyFleet;
					}
				}
				if (list.None<TIFactionState>((TIFactionState x) => x == null) && list.Count == 2)
				{
					flag = true;
					for (int i = 0; i < list.Count; i++)
					{
						TIFactionState tifactionState = list[i];
						if (tifactionState != null && tifactionState.isActivePlayer)
						{
							Mood.TriggerEvent(Mood.Event.SDKL_Alarm);
							break;
						}
					}
				}
			}
			if (!flag)
			{
				if (this.cachedFleet1 != null)
				{
					this.cachedFleet1.inCombat = false;
					this.cachedFleet1.combatState = null;
					if (this.cachedFleet1.dummyFleet)
					{
						this.cachedFleet1.RemoveShipsFromFleet(this.cachedFleet1.ships, null);
					}
				}
				if (this.cachedFleet2 != null)
				{
					this.cachedFleet2.inCombat = false;
					this.cachedFleet2.combatState = null;
					if (this.cachedFleet2.dummyFleet)
					{
						this.cachedFleet2.RemoveShipsFromFleet(this.cachedFleet2.ships, null);
					}
				}
				TIHabState cachedHab = this.cachedHab;
				if (cachedHab != null && cachedHab.inCombat)
				{
					this.cachedHab.inCombat = false;
				}
				base.ArchiveState(true);
				GameStateManager.RemoveGameState<TISpaceCombatState>(base.ID, false);
				GameControl.spaceCombat.SetCombat(null);
				return;
			}
			List<TISpaceShipState> list2 = new List<TISpaceShipState>();
			if (this.cachedFleet1 != null)
			{
				list2.AddRange(this.cachedFleet1.ships);
			}
			if (this.cachedFleet2 != null)
			{
				list2.AddRange(this.cachedFleet2.ships);
			}
			this.combatLog = new TIFactionState.CombatLog(list2, this.cachedHab);
			List<TISpaceCombatState> list3 = new List<TISpaceCombatState>();
			foreach (TISpaceCombatState tispaceCombatState in from x in GameStateManager.IterateByClass<TISpaceCombatState>(false)
				where x != this
				select x)
			{
				if (tispaceCombatState.cachedFleet1 == this.cachedFleet1 && tispaceCombatState.cachedFleet2 == this.cachedFleet2 && tispaceCombatState.cachedHab == this.cachedHab && !tispaceCombatState.archived && !tispaceCombatState.active)
				{
					Log.Error("Duplicate combatState setup found. Removing. Gameplay should continue but please report circumstances of save/load.", Array.Empty<object>());
					list3.Add(tispaceCombatState);
				}
				if (!tispaceCombatState.cachedFleet1.archived)
				{
					TISpaceFleetState cachedFleet = tispaceCombatState.cachedFleet2;
					if (cachedFleet == null || !cachedFleet.archived)
					{
						TIHabState cachedHab2 = tispaceCombatState.cachedHab;
						if (cachedHab2 == null || !cachedHab2.archived)
						{
							continue;
						}
					}
				}
				list3.Add(tispaceCombatState);
			}
			foreach (TISpaceCombatState tispaceCombatState2 in list3)
			{
				tispaceCombatState2.ArchiveState(true);
				GameStateManager.RemoveGameState<TISpaceCombatState>(tispaceCombatState2.ID, false);
			}
			this.active = this.InitializeCombat(this.cachedFleet1, this.cachedFleet2, this.cachedHab);
			TISpaceFleetState cachedFleet2 = this.cachedFleet1;
			if (cachedFleet2 != null)
			{
				cachedFleet2.AddFleetLog("PreCombat");
			}
			TISpaceFleetState cachedFleet3 = this.cachedFleet2;
			if (cachedFleet3 == null)
			{
				return;
			}
			cachedFleet3.AddFleetLog("PreCombat");
		}

		// Token: 0x060042A1 RID: 17057 RVA: 0x001AD2A8 File Offset: 0x001AB4A8
		public bool InitializeCombat(TISpaceFleetState fleet1, TISpaceFleetState fleet2, TIHabState hab)
		{
			if (this.initialized)
			{
				Log.Error("Combat already initialized", Array.Empty<object>());
			}
			if (this.assets.Count > 0)
			{
				Log.Error("Combat has assets set already.", Array.Empty<object>());
				this.Initialize();
			}
			this.precombatDuration_s = 0.0;
			this.fleets[0] = fleet1;
			this.factions[0] = fleet1.faction;
			this.assets.Add(this.factions[0], new List<TISpaceAssetState> { this.fleets[0] });
			this.fleets[1] = fleet2;
			this.hab = hab;
			if ((fleet2 != null && (fleet2.ships == null || (fleet2.ships.Count < 1 && !fleet2.dummyFleet))) || (fleet1.ships.Count < 1 && !this.allowNoAttackingFleetAtInitialization))
			{
				Log.Warn("canceling combat, invalid fleetstate with no ships", Array.Empty<object>());
				base.ArchiveState(true);
				GameStateManager.RemoveGameState<TISpaceCombatState>(base.ID, false);
				return false;
			}
			if (fleet2 != null)
			{
				this.factions[1] = fleet2.faction;
			}
			else
			{
				this.factions[1] = hab.ref_faction;
			}
			this.assets.Add(this.factions[1], new List<TISpaceAssetState>());
			if (fleet2 != null)
			{
				this.assets[this.factions[1]].Add(fleet2);
			}
			if (hab != null)
			{
				hab.inCombat = true;
				if (GameControl.control.skirmishMode)
				{
					this.assets[this.factions[(hab.faction == this.factions[0]) ? 0 : 1]].Add(hab);
				}
				else
				{
					this.assets[this.factions[1]].Add(hab);
				}
			}
			this.fleets[0].inCombat = true;
			this.fleets[0].combatState = this;
			if (this.fleets[1] != null)
			{
				this.fleets[1].inCombat = true;
				this.fleets[1].combatState = this;
			}
			this.allowedStances.Add(this.factions[0], new List<CombatStance> { CombatStance.Defend });
			this.combatOccurs = GameControl.control.skirmishMode;
			this.requiresBidding = false;
			if (this.allowNoAttackingFleetAtInitialization)
			{
				this.allowedStances[this.factions[0]].Add(CombatStance.Pursue);
			}
			else if (this.fleets[0].pursuitAcceleration_mps2 > 0f && this.fleets[0].allShipsHaveDeltaV)
			{
				this.allowedStances[this.factions[0]].Add(CombatStance.Pursue);
				this.allowedStances[this.factions[0]].Add(CombatStance.Evade);
			}
			this.allowedStances.Add(this.factions[1], new List<CombatStance> { CombatStance.Defend });
			if (hab == null && !this.fleets[1].MustAcceptCombatAsDefender())
			{
				this.allowedStances[this.factions[1]].Add(CombatStance.Pursue);
				this.allowedStances[this.factions[1]].Add(CombatStance.Evade);
			}
			else if (hab != null)
			{
				TISpaceFleetState tispaceFleetState = this.fleets[1];
				bool flag;
				if (tispaceFleetState == null)
				{
					flag = false;
				}
				else
				{
					List<TISpaceShipState> ships = tispaceFleetState.ships;
					int? num = ((ships != null) ? new int?(ships.Count) : null);
					int num2 = 0;
					flag = (num.GetValueOrDefault() > num2) & (num != null);
				}
				if (flag)
				{
					this.allowedStances[this.factions[1]].AddUnique(CombatStance.Pursue);
				}
			}
			this.autoresolve = !GameControl.control.skirmishMode;
			this.combatStartDateTime = TITimeState.Now();
			if (hab != null)
			{
				this.displayName = Loc.T("UI.SpaceCombat.BattleName", new object[] { hab.GetDisplayName(GameControl.control.activePlayer) });
				this.nearbyNaturalSpaceObject = hab.ref_naturalSpaceObject;
			}
			else
			{
				TINaturalSpaceObjectState sphereOfInfluence = this.fleets[0].GetSphereOfInfluence(true);
				this.nearbyNaturalSpaceObject = sphereOfInfluence;
				if (sphereOfInfluence.isSun)
				{
					this.displayName = Loc.T("UI.SpaceCombat.BattleNameDeepSpace");
				}
				else
				{
					this.displayName = Loc.T("UI.SpaceCombat.BattleName", new object[] { sphereOfInfluence.displayName });
				}
			}
			this.combatGlobalPosition = this.fleets[0].ToGlobalCartesianStateAtTime(this.combatStartDateTime);
			this.combatRecord = new CombatRecord
			{
				combatName = this.displayName,
				fleet1Name = this.fleets[0].GetDisplayName(GameControl.control.activePlayer),
				faction1 = this.fleets[0].faction,
				habName = (((hab != null) ? hab.displayName : null) ?? "No Hab")
			};
			if (fleet2 != null)
			{
				this.combatRecord.fleet2Name = this.fleets[1].GetDisplayName(GameControl.control.activePlayer);
				this.combatRecord.faction2 = this.fleets[1].faction;
			}
			else
			{
				this.combatRecord.fleet2Name = hab.GetDisplayName(GameControl.control.activePlayer);
				this.combatRecord.faction2 = hab.faction;
			}
			this.maxDeltaVAvailableForCombat_kps = new Dictionary<TISpaceShipState, float>();
			this.initialFactionFleetStrengths = this.factions.Where<TIFactionState>((TIFactionState x) => x != null).ToDictionary<TIFactionState, TIFactionState, float>((TIFactionState x) => x, (TIFactionState x) => 0f);
			this.initialHabStrength = ((hab != null) ? hab.SpaceCombatValue() : 0f);
			GameControl.eventManager.TriggerEvent(new SpaceCombatInitiated(this), null, Array.Empty<object>());
			if (hab != null)
			{
				GameControl.eventManager.TriggerEvent(new HabEntersCombat(this, hab), null, new object[] { hab });
			}
			if (GameControl.control.skirmishMode)
			{
				this.CacheCombatValues();
			}
			this.initialized = true;
			return true;
		}

		// Token: 0x060042A2 RID: 17058 RVA: 0x001AD8CA File Offset: 0x001ABACA
		public void UpdateMaxDeltaVForShip(TISpaceShipState ship)
		{
			if (this.maxDeltaVAvailableForCombat_kps.ContainsKey(ship))
			{
				this.maxDeltaVAvailableForCombat_kps[ship] = ship.AvailableDeltaVForCombat_kps();
				GameControl.eventManager.TriggerEvent(new ShipDeltaVChange(ship), null, new object[] { this });
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x060042A3 RID: 17059 RVA: 0x001AD907 File Offset: 0x001ABB07
		public static bool UseFixedPursuitDistance
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060042A4 RID: 17060 RVA: 0x001AD90A File Offset: 0x001ABB0A
		public static float GetPursuitDistance_m(TISpaceFleetState fleet1, TISpaceFleetState fleet2)
		{
			if (!TISpaceCombatState.UseFixedPursuitDistance)
			{
				return Mathf.Max(fleet1.CombatRange_km(), fleet2.CombatRange_km()) * 1000f * 200f;
			}
			return -1f;
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x001AD938 File Offset: 0x001ABB38
		public float MaxDVBidForPursuit_mps(TISpaceFleetState myFleet, TISpaceFleetState otherFleet)
		{
			float pursuitDistance_m = TISpaceCombatState.GetPursuitDistance_m(myFleet, otherFleet);
			return TISpaceCombatState.MaxDVBidForPursuit_mps(myFleet.pursuitAcceleration_mps2, myFleet.availableDeltaVforPrecombat_kps * 1000f, otherFleet.pursuitAcceleration_mps2, otherFleet.availableDeltaVforPrecombat_kps * 1000f, pursuitDistance_m);
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x001AD978 File Offset: 0x001ABB78
		protected static float MaxDVBidForPursuit_mps(float fleet0_accel_mps2, float fleet0_DV_mps, float fleet1_accel_mps2, float fleet1_DV_mps, float distancePursuitCovers_m)
		{
			float num = Mathf.Min(fleet0_accel_mps2, fleet1_accel_mps2);
			float num2 = Mathf.Max(fleet0_accel_mps2, fleet1_accel_mps2);
			float num3 = num2 - num;
			float num4 = Mathf.Sqrt(2f * distancePursuitCovers_m * num / (num3 * (num3 + num))) * num2;
			if (float.IsNaN(num4))
			{
				return Mathf.Min(fleet0_DV_mps, fleet1_DV_mps);
			}
			return Mathf.Clamp(num4, 0f, Mathf.Min(fleet0_DV_mps, fleet1_DV_mps));
		}

		// Token: 0x060042A7 RID: 17063 RVA: 0x001AD9D4 File Offset: 0x001ABBD4
		public static float ExtendedDVBurn_kps(List<TISpaceShipState> extendingShips, TISpaceFleetState chasingFleet, TISpaceFleetState fleeingFleet, bool envelop)
		{
			float num = extendingShips.Min<TISpaceShipState>((TISpaceShipState x) => x.pursuitAcceleration_mps2);
			float num2 = extendingShips.Min<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() / 1000f);
			float num3 = fleeingFleet.ships.Min<TISpaceShipState>((TISpaceShipState x) => x.pursuitAcceleration_mps2);
			float num4 = fleeingFleet.ships.Min<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() / 1000f);
			float pursuitDistance_m = TISpaceCombatState.GetPursuitDistance_m(chasingFleet, fleeingFleet);
			float num5 = TISpaceCombatState.MaxDVBidForPursuit_mps(num, num2, num3, num4, pursuitDistance_m) / 1000f;
			if (envelop)
			{
				return TISpaceCombatState.DVBurnToEnvelop_kps(extendingShips, chasingFleet, fleeingFleet);
			}
			return num5;
		}

		// Token: 0x060042A8 RID: 17064 RVA: 0x001ADAAC File Offset: 0x001ABCAC
		public static float DVBurnToEnvelop_kps(List<TISpaceShipState> envelopingShips, TISpaceFleetState chasingFleet, TISpaceFleetState fleeingFleet)
		{
			float num = envelopingShips.Min<TISpaceShipState>((TISpaceShipState x) => x.pursuitAcceleration_mps2);
			float num2 = fleeingFleet.ships.Min<TISpaceShipState>((TISpaceShipState x) => x.pursuitAcceleration_mps2);
			float num3 = Mathf.Min(num, num2);
			float num4 = Mathf.Max(num, num2);
			float pursuitDistance_m = TISpaceCombatState.GetPursuitDistance_m(chasingFleet, fleeingFleet);
			float num5 = Mathf.Max(num4 - num3, 1f);
			float num6 = Mathf.Min(0.5f * num4 * Mathf.Sqrt(pursuitDistance_m * num3 / (num5 * (num5 + num3))), fleeingFleet.availableDeltaVforPrecombat_mps);
			if (num > num2)
			{
				num6 *= 0.25f;
			}
			return num6 / 1000f;
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x001ADB6A File Offset: 0x001ABD6A
		public float PrecombatDVSpend_kps(TISpaceShipState ship, TISpaceFleetState chasingFleet, TISpaceFleetState fleeingFleet, TISpaceFleetState extendingFleet)
		{
			return this.PrecombatDVSpend_kps(ship, chasingFleet, fleeingFleet, ((extendingFleet != null) ? extendingFleet.ships : null) ?? null);
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x001ADB88 File Offset: 0x001ABD88
		public float PrecombatDVSpend_kps(TISpaceShipState ship, TISpaceFleetState chasingFleet, TISpaceFleetState fleeingFleet, List<TISpaceShipState> extendingFleet)
		{
			if (!this.requiresBidding)
			{
				return 0f;
			}
			if (!this.combatOccurs)
			{
				return this.LowestPursuitDVBid_kps;
			}
			CombatStance combatStance = this.stances[chasingFleet.faction];
			if (combatStance != CombatStance.ExtendedPursuit_Envelop)
			{
				if (combatStance != CombatStance.ExtendedPursuit_Stretch)
				{
					return this.LowestPursuitDVBid_kps;
				}
				if (fleeingFleet.ships.Contains(ship))
				{
					return this.LowestPursuitDVBid_kps;
				}
				if (extendingFleet.Contains(ship))
				{
					return TISpaceCombatState.ExtendedDVBurn_kps(extendingFleet, chasingFleet, fleeingFleet, false);
				}
				this.newFleetsCreatedByExtendedPursuit.SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships).Contains(ship);
				return this.LowestPursuitDVBid_kps;
			}
			else if (fleeingFleet.ships.Contains(ship))
			{
				if (TISpaceCombatState.ExtendedDVBurn_kps(extendingFleet, chasingFleet, fleeingFleet, true) == 0f)
				{
					return 0f;
				}
				return Mathf.Min(this.LowestPursuitDVBid_kps * 0.25f, TISpaceCombatState.ExtendedDVBurn_kps(extendingFleet, chasingFleet, fleeingFleet, true));
			}
			else
			{
				if (extendingFleet.Contains(ship))
				{
					return TISpaceCombatState.ExtendedDVBurn_kps(extendingFleet, chasingFleet, fleeingFleet, true);
				}
				if (this.newFleetsCreatedByExtendedPursuit.SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships).Contains(ship))
				{
					return Mathf.Min(this.LowestPursuitDVBid_kps * 0.25f, TISpaceCombatState.ExtendedDVBurn_kps(extendingFleet, chasingFleet, fleeingFleet, true));
				}
				return this.LowestPursuitDVBid_kps;
			}
		}

		// Token: 0x060042AB RID: 17067 RVA: 0x001ADCE8 File Offset: 0x001ABEE8
		public void HandlePrecombat()
		{
			TISpaceFleetState tispaceFleetState = null;
			if (this.requiresBidding && this.combatOccurs && (this.stances[this.chasingFleet.faction] == CombatStance.ExtendedPursuit_Stretch || this.stances[this.chasingFleet.faction] == CombatStance.ExtendedPursuit_Envelop))
			{
				tispaceFleetState = this.chasingFleet;
			}
			List<TISpaceFleetState> list = new List<TISpaceFleetState>(this.fleets);
			list.AddRangeUnique<TISpaceFleetState>(this.newFleetsCreatedByExtendedPursuit);
			list = list.Where<TISpaceFleetState>((TISpaceFleetState x) => TIGameState.Valid(x)).ToList<TISpaceFleetState>();
			foreach (TISpaceFleetState tispaceFleetState2 in list)
			{
				if (tispaceFleetState2.ships.Count > 0)
				{
					float num = this.PrecombatDVSpend_kps(tispaceFleetState2.ships[0], this.requiresBidding ? this.chasingFleet : null, this.requiresBidding ? this.fleeingFleet : null, tispaceFleetState);
					if (num > 0f)
					{
						foreach (TISpaceShipState tispaceShipState in tispaceFleetState2.ships)
						{
							tispaceShipState.ConsumeDeltaV(num, true);
						}
					}
				}
			}
			if (this.requiresBidding)
			{
				int num2 = 3600;
				float num3 = this.fleets.Min<TISpaceFleetState>((TISpaceFleetState x) => x.pursuitAcceleration_mps2);
				if (this.LowestPursuitDVBid_kps > 0f && num3 > 0f)
				{
					if (Mathf.Approximately(this.fleets[0].pursuitAcceleration_mps2, this.fleets[1].pursuitAcceleration_mps2))
					{
						this.SetPrecombatDuration((double)Mathf.Max(this.LowestPursuitDVBid_kps / num3, (float)num2));
					}
					else
					{
						float num4 = Mathf.Sqrt(2f * TISpaceCombatState.GetPursuitDistance_m(this.fleets[0], this.fleets[1]) / (Mathf.Max(this.fleets[0].pursuitAcceleration_mps2, this.fleets[1].pursuitAcceleration_mps2) - Mathf.Min(this.fleets[0].pursuitAcceleration_mps2, this.fleets[1].pursuitAcceleration_mps2)));
						this.SetPrecombatDuration((double)Mathf.Max((float)num2, num4));
					}
				}
				else
				{
					this.SetPrecombatDuration((double)num2);
				}
			}
			if ((this.requiresBidding && this.LowestPursuitDVBid_kps > 0f) || this.combatOccurs)
			{
				foreach (TISpaceFleetState tispaceFleetState3 in list)
				{
					List<OperationData> list2 = tispaceFleetState3.CurrentOperations();
					List<OperationData> list3 = new List<OperationData>();
					foreach (OperationData operationData in list2)
					{
						if ((operationData.operation as TISpaceFleetOperationTemplate).CancelUponCombat())
						{
							list3.Add(operationData);
						}
					}
					foreach (OperationData operationData2 in list3)
					{
						tispaceFleetState3.CancelOperation(operationData2);
					}
				}
			}
			if (this.combatOccurs && this.hab != null && this.stances.ContainsKey(this.hab.faction) && (this.stances[this.hab.faction] == CombatStance.Pursue || this.stances[this.hab.faction] == CombatStance.ExtendedPursuit_Stretch || this.stances[this.hab.faction] == CombatStance.ExtendedPursuit_Envelop))
			{
				if (this.stances.Any<KeyValuePair<TIFactionState, CombatStance>>((KeyValuePair<TIFactionState, CombatStance> x) => x.Value == CombatStance.Evade))
				{
					this.hab = null;
				}
			}
			if (this.combatOccurs && this.hab != null && this.hab.ActiveCombatModules().Count == 0)
			{
				if (!this.fleets.None<TISpaceFleetState>((TISpaceFleetState x) => ((x != null) ? x.faction : null) == this.hab.faction))
				{
					TISpaceFleetState tispaceFleetState4 = this.FleetFor(this.hab.faction);
					if (tispaceFleetState4 == null || tispaceFleetState4.ships.Count != 0)
					{
						return;
					}
				}
				if (this.attacker.ships.All<TISpaceShipState>((TISpaceShipState x) => x.hull.simpleHull) && this.defendingFaction.permanentAlly(this.hab.faction))
				{
					this.autoDestroyHab = true;
					return;
				}
				this.combatOccurs = false;
			}
		}

		// Token: 0x060042AC RID: 17068 RVA: 0x001AE1E4 File Offset: 0x001AC3E4
		public void SetPrecombatDuration(double precombatDuration_s)
		{
			this.precombatDuration_s = precombatDuration_s;
		}

		// Token: 0x060042AD RID: 17069 RVA: 0x001AE1F0 File Offset: 0x001AC3F0
		public void GainCombatFactionHate(TISpaceAssetState victim, TIFactionState causingFaction, float value)
		{
			if (!GameControl.control.skirmishMode && victim != null && causingFaction != null)
			{
				if (victim.isSpaceFleetState)
				{
					TISpaceFleetState ref_fleet = victim.ref_fleet;
					ref_fleet.AssignedGoal();
					List<ValueTuple<GoalType, TIGameState, TIFactionState>> recentGoalInfo = ref_fleet.GetRecentGoalInfo(14f);
					bool flag;
					if (ref_fleet.faction.enemyWarFactions.Contains(causingFaction))
					{
						flag = recentGoalInfo.Any<ValueTuple<GoalType, TIGameState, TIFactionState>>(([TupleElementNames(new string[] { "Type", "Target", "TargetFaction" })] ValueTuple<GoalType, TIGameState, TIFactionState> x) => x.Item1 == GoalType.AttackWithFleet);
					}
					else
					{
						flag = false;
					}
					bool flag2 = flag;
					bool flag3 = (from x in recentGoalInfo
						where TIFactionGoalState.OffensiveFleetGoals.Contains(x.Item1)
						where x.Item3 == causingFaction
						select x).Any<ValueTuple<GoalType, TIGameState, TIFactionState>>();
					bool flag4 = victim.ref_fleet == this.attacker;
					bool flag5 = this.hab != null && this.hab.faction == causingFaction;
					if (!flag4 && !flag3 && !flag2 && !flag5)
					{
						ref_fleet.faction.GainFactionHate(causingFaction, value, false, "Space Combat", true);
						return;
					}
				}
				else
				{
					victim.faction.GainFactionHate(causingFaction, value, false, "Space Combat", true);
				}
			}
		}

		// Token: 0x060042AE RID: 17070 RVA: 0x001AE350 File Offset: 0x001AC550
		public void RecordOfficerKilled(TIOfficerState officer)
		{
			TISpaceShipState ship = officer.ship;
			TISpaceFleetState fleet = ship.fleet;
			TIFactionState faction = fleet.faction;
			if (!fleet.combatState.deadOfficers.ContainsKey(ship))
			{
				fleet.combatState.deadOfficers.Add(ship, new List<TIOfficerState>());
			}
			fleet.combatState.deadOfficers[ship].Add(officer);
			if (!fleet.combatState.officerDeathsRecord.ContainsKey(faction))
			{
				fleet.combatState.officerDeathsRecord.Add(faction, new List<string>());
			}
			fleet.combatState.officerDeathsRecord[faction].Add(officer.DisplayNameAndShipAndJob);
		}

		// Token: 0x060042AF RID: 17071 RVA: 0x001AE3F7 File Offset: 0x001AC5F7
		public void RecordShipDisengaged(TISpaceShipState disengagedShip)
		{
			this.combatRecord.AddAssetSurvivedRecord(disengagedShip, true, SingleAssetCombatOutcome.None);
		}

		// Token: 0x060042B0 RID: 17072 RVA: 0x001AE408 File Offset: 0x001AC608
		public void RecordShipDestroyed(TISpaceShipState destroyedShip, TIGameState killer, TIFactionState killerFaction, TIShipWeaponTemplate killerWeapon)
		{
			if (killerFaction != null && !killerFaction.permanentAlly(destroyedShip.faction))
			{
				if (killer != null)
				{
					TISpaceShipState ref_ship = killer.ref_ship;
					if (ref_ship != null)
					{
						ref_ship.RecordKill(destroyedShip.hull);
					}
				}
				this.GainCombatFactionHate(destroyedShip.fleet, killerFaction, (float)destroyedShip.hull.structuralIntegrity * TemplateManager.global.factionHateSIFactorPerShipDestroyed);
				if (killerFaction.isActivePlayer && destroyedShip.hull.dataName == "AlienMothership")
				{
					killerFaction.UnlockAchievement("destroyMothership");
				}
			}
			if (destroyedShip.officers.Count > 0)
			{
				if (!this.officerDeathsRecord.ContainsKey(destroyedShip.faction))
				{
					this.officerDeathsRecord.Add(destroyedShip.faction, new List<string>());
				}
				foreach (TIOfficerState tiofficerState in destroyedShip.officers)
				{
					this.officerDeathsRecord[destroyedShip.faction].Add(tiofficerState.DisplayNameAndShipAndJob);
				}
			}
			if (this.ref_orbit != null && !this.ref_orbit.isAdHocOrbit)
			{
				this.ref_orbit.DestroyedAssetsChange(1);
			}
			this.combatRecord.AddAssetDestroyedRecord(destroyedShip, killer, killerWeapon);
			this.shipDestructionsRecorded++;
		}

		// Token: 0x060042B1 RID: 17073 RVA: 0x001AE564 File Offset: 0x001AC764
		public void RecordSurvivors()
		{
			foreach (TISpaceFleetState tispaceFleetState in this.fleets)
			{
				if (tispaceFleetState != null)
				{
					foreach (TISpaceShipState tispaceShipState in tispaceFleetState.ships)
					{
						if (!tispaceShipState.hasDisengaged && !tispaceShipState.ShipDestroyed())
						{
							this.combatRecord.AddAssetSurvivedRecord(tispaceShipState, false, SingleAssetCombatOutcome.None);
						}
					}
				}
			}
			if (this.hab != null)
			{
				if (this.autoDestroyHab)
				{
					this.combatRecord.singleAssetRecords.Add(new CombatRecord.SingleAssetCombatRecord
					{
						faction = this.hab.ref_faction,
						assetName = this.hab.GetDisplayName(GameControl.control.activePlayer),
						outcome = SingleAssetCombatOutcome.Destroyed,
						fled = false,
						asset = this.hab,
						assetSummary = this.hab.GetLocalizedHabModuleList()
					});
					return;
				}
				this.combatRecord.AddAssetSurvivedRecord(this.hab, false, SingleAssetCombatOutcome.None);
			}
		}

		// Token: 0x060042B2 RID: 17074 RVA: 0x001AE698 File Offset: 0x001AC898
		public void SetWinnerAndLoser()
		{
			this.bothSidesDestroyed = false;
			this.draw = false;
			this.winner = null;
			this.loser = null;
			if (this.combatOccurs)
			{
				TISpaceCombatState.<>c__DisplayClass177_0 CS$<>8__locals1 = new TISpaceCombatState.<>c__DisplayClass177_0();
				List<CombatRecord.SingleAssetCombatRecord> singleAssetRecords = this.combatRecord.singleAssetRecords;
				List<CombatRecord.SingleAssetCombatRecord> list = ((singleAssetRecords != null) ? singleAssetRecords.Where<CombatRecord.SingleAssetCombatRecord>(delegate(CombatRecord.SingleAssetCombatRecord x)
				{
					TIFactionState faction3 = x.faction;
					return faction3 != null && faction3.permanentAlly(this.factions[0]);
				}).ToList<CombatRecord.SingleAssetCombatRecord>() : null);
				List<CombatRecord.SingleAssetCombatRecord> singleAssetRecords2 = this.combatRecord.singleAssetRecords;
				List<CombatRecord.SingleAssetCombatRecord> list2 = ((singleAssetRecords2 != null) ? singleAssetRecords2.Where<CombatRecord.SingleAssetCombatRecord>(delegate(CombatRecord.SingleAssetCombatRecord x)
				{
					TIFactionState faction2 = x.faction;
					return faction2 != null && faction2.permanentAlly(this.factions[1]);
				}).ToList<CombatRecord.SingleAssetCombatRecord>() : null);
				bool flag = list2.All<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord y) => y.outcome == SingleAssetCombatOutcome.Destroyed || y.outcome == SingleAssetCombatOutcome.HabDisabled || y.outcome == SingleAssetCombatOutcome.HabNoncombatant || y.fled);
				bool flag2 = list.All<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord y) => y.outcome == SingleAssetCombatOutcome.Destroyed || y.outcome == SingleAssetCombatOutcome.HabDisabled || y.outcome == SingleAssetCombatOutcome.HabNoncombatant || y.fled);
				TISpaceCombatState.<>c__DisplayClass177_0 CS$<>8__locals2 = CS$<>8__locals1;
				TIHabState tihabState = this.hab;
				CS$<>8__locals2.habFaction = ((tihabState != null) ? tihabState.faction : null);
				if (flag && flag2)
				{
					if (CS$<>8__locals1.habFaction == null)
					{
						this.bothSidesDestroyed = true;
					}
					else
					{
						this.winner = CS$<>8__locals1.habFaction;
						this.loser = this.factions.First<TIFactionState>((TIFactionState x) => x != CS$<>8__locals1.habFaction);
					}
				}
				else if (!flag && !flag2)
				{
					if (CS$<>8__locals1.habFaction == null)
					{
						if (this.votedEndCombatFirst == this.factions[0])
						{
							this.loser = this.factions[0];
							this.winner = this.factions[1];
						}
						else if (this.votedEndCombatFirst == this.factions[1])
						{
							this.winner = this.factions[0];
							this.loser = this.factions[1];
						}
						else
						{
							this.draw = true;
						}
					}
					else
					{
						this.winner = CS$<>8__locals1.habFaction;
						this.loser = this.factions.First<TIFactionState>((TIFactionState x) => x != CS$<>8__locals1.habFaction);
					}
				}
				else
				{
					this.oneSideDestroyed = true;
					if (flag)
					{
						this.winner = this.factions[0];
						this.loser = this.factions[1];
						if (this.loser.isActivePlayer && !GameControl.control.skirmishMode)
						{
							if (list2.All<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord o) => o.outcome == SingleAssetCombatOutcome.Destroyed))
							{
								this.loser.UnlockAchievement("loseCombatNoSurvivors");
							}
						}
						if (this.winner.isActivePlayer && !GameControl.control.skirmishMode)
						{
							if (list.None<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord o) => o.outcome == SingleAssetCombatOutcome.Destroyed))
							{
								this.winner.UnlockAchievement("winCombatNoLosses");
							}
						}
					}
					else
					{
						this.winner = this.factions[1];
						this.loser = this.factions[0];
						if (this.loser.isActivePlayer && this.factions.Contains(this.loser) && !GameControl.control.skirmishMode)
						{
							if (list.All<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord o) => o.outcome == SingleAssetCombatOutcome.Destroyed))
							{
								this.loser.UnlockAchievement("loseCombatNoSurvivors");
							}
						}
						if (this.winner.isActivePlayer && this.factions.Contains(this.winner) && !GameControl.control.skirmishMode)
						{
							if (list2.None<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord o) => o.outcome == SingleAssetCombatOutcome.Destroyed))
							{
								this.winner.UnlockAchievement("winCombatNoLosses");
							}
						}
					}
				}
				if (!GameControl.control.skirmishMode && this.winner != null && this.winner.isActivePlayer && this.factions.Contains(this.winner))
				{
					this.winner.UnlockAchievement("winCombat");
					if (this.initialFactionFleetStrengths[this.loser] != 0f && this.initialFactionFleetStrengths[this.winner] != 0f && this.initialFactionFleetStrengths[this.loser] / this.initialFactionFleetStrengths[this.winner] >= 5f)
					{
						this.winner.UnlockAchievement("winBattleOutmatched");
					}
				}
			}
			else if (this.stances[this.factions[0]] == this.stances[this.factions[1]])
			{
				this.draw = true;
			}
			else if (this.stances[this.factions[0]] == CombatStance.Evade)
			{
				this.winner = this.factions[1];
				this.loser = this.factions[0];
			}
			else
			{
				this.winner = this.factions[0];
				this.loser = this.factions[1];
			}
			List<TIFactionState> list3 = this.factions.Where<TIFactionState>((TIFactionState x) => x != null).ToList<TIFactionState>();
			if (!this.combatOccurs || list3.Count != 2)
			{
				return;
			}
			using (List<TIFactionState>.Enumerator enumerator = list3.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIFactionState faction = enumerator.Current;
					float num = this.initialFactionFleetStrengths[faction];
					TIFactionState tifactionState = list3.First<TIFactionState>((TIFactionState x) => x != faction);
					float perceivedEnemyFleetStrengthFactor = faction.GetPerceivedEnemyFleetStrengthFactor(tifactionState);
					float num2 = this.initialFactionFleetStrengths[tifactionState] * perceivedEnemyFleetStrengthFactor;
					if (num2 != 0f)
					{
						float num3 = num2;
						if (this.hab != null)
						{
							if (this.hab.faction == faction)
							{
								num += this.initialHabStrength;
							}
							else
							{
								num3 += this.initialHabStrength;
							}
						}
						bool flag3 = num > num3;
						bool flag4 = this.winner == faction;
						float num4 = 1f;
						if (flag3 != flag4 || this.draw)
						{
							float num5 = 1f + (num - num3) / num2;
							num5 = Mathf.Max(num5, 0.1f);
							float num6 = num / num3;
							if (num6 >= 1f)
							{
								num6 /= num5;
							}
							else
							{
								num6 = num5 / num6;
							}
							num6 *= 0.1f;
							if (this.draw)
							{
								num6 /= 2f;
							}
							if (num5 >= 1f)
							{
								num4 = Mathf.Lerp(1f, num5, num6);
							}
							else
							{
								num4 = 1f / Mathf.Lerp(1f, 1f / num5, num6);
							}
						}
						else if (flag3)
						{
							num4 = 0.99f;
						}
						num4 = Mathf.Clamp(num4, 0.86956525f, 1.15f);
						faction.AdjustPerceivedEnemyFleetStrengthFactor(tifactionState, num4);
					}
				}
			}
		}

		// Token: 0x060042B3 RID: 17075 RVA: 0x001AEDD0 File Offset: 0x001ACFD0
		public void EndCombatForStrategyGame(double combatDuration_s)
		{
			this.SetWinnerAndLoser();
			if (this.winner != null && this.oneSideDestroyed)
			{
				this.combatLog.Winner = this.winner;
			}
			this.factions[0].AddCombatLog(this.combatLog);
			List<TISpaceFleetState> list = this.fleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x != null).ToList<TISpaceFleetState>();
			foreach (TISpaceFleetState tispaceFleetState in list)
			{
				tispaceFleetState.AddFleetLog("PostCombat");
			}
			if (this.combatOccurs && this.hab != null && !this.autoDestroyHab)
			{
				this.GainCombatFactionHate(this.hab, this.factions.FirstOrDefault<TIFactionState>((TIFactionState x) => this.primaryCombatFaction(this.hab.faction) != x), (float)(this.hab.tier * 2));
				if (this.hab.faction == this.loser)
				{
					TIOrbitState ref_orbit = this.ref_orbit;
					if (ref_orbit != null && ref_orbit.isEarthLEO)
					{
						List<CombatRecord.SingleAssetCombatRecord> singleAssetRecords = this.combatRecord.singleAssetRecords;
						bool? flag;
						if (singleAssetRecords == null)
						{
							flag = null;
						}
						else
						{
							IEnumerable<CombatRecord.SingleAssetCombatRecord> enumerable = singleAssetRecords.Where<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.faction == this.factions[0]);
							if (enumerable == null)
							{
								flag = null;
							}
							else
							{
								flag = new bool?(enumerable.Any<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.asset.isSpaceShipState && x.asset.ref_ship.hull.simpleHull && x.outcome != SingleAssetCombatOutcome.Destroyed && !x.fled));
							}
						}
						bool? flag2 = flag;
						bool valueOrDefault = flag2.GetValueOrDefault();
						List<CombatRecord.SingleAssetCombatRecord> singleAssetRecords2 = this.combatRecord.singleAssetRecords;
						bool? flag3;
						if (singleAssetRecords2 == null)
						{
							flag3 = null;
						}
						else
						{
							IEnumerable<CombatRecord.SingleAssetCombatRecord> enumerable2 = singleAssetRecords2.Where<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.faction == this.factions[0]);
							if (enumerable2 == null)
							{
								flag3 = null;
							}
							else
							{
								flag3 = new bool?(enumerable2.None<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.asset.isSpaceShipState && !x.asset.ref_ship.hull.simpleHull && x.outcome != SingleAssetCombatOutcome.Destroyed));
							}
						}
						flag2 = flag3;
						bool valueOrDefault2 = flag2.GetValueOrDefault();
						if (valueOrDefault && valueOrDefault2)
						{
							this.autoDestroyHab = true;
						}
					}
					if (this.autoDestroyHab)
					{
						goto IL_02B8;
					}
					using (List<TIHabModuleState>.Enumerator enumerator2 = this.hab.OkayModules().ToList<TIHabModuleState>().GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							TIHabModuleState tihabModuleState = enumerator2.Current;
							if (tihabModuleState.isCombatModule)
							{
								this.hab.DestroyModule(this.winner, tihabModuleState, true, true, true, 0f, true, false);
							}
						}
						goto IL_02B8;
					}
				}
				List<TISpaceFleetState> list2 = list.Where<TISpaceFleetState>((TISpaceFleetState x) => x.faction == this.loser).ToList<TISpaceFleetState>();
				if (list2.Count > 0)
				{
					list2.ForEach(delegate(TISpaceFleetState x)
					{
						x.RecordFailedAttackOnTarget(this.hab, 1f, true);
					});
				}
			}
			IL_02B8:
			if (this.combatOccurs)
			{
				List<CombatRecord.SingleAssetCombatRecord> singleAssetRecords3 = this.combatRecord.singleAssetRecords;
				int? num;
				if (singleAssetRecords3 == null)
				{
					num = null;
				}
				else
				{
					IEnumerable<CombatRecord.SingleAssetCombatRecord> enumerable3 = singleAssetRecords3.Where<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.faction == this.factions[0]);
					if (enumerable3 == null)
					{
						num = null;
					}
					else
					{
						num = new int?(enumerable3.Count<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.outcome == SingleAssetCombatOutcome.Destroyed));
					}
				}
				int? num2 = num;
				int valueOrDefault3 = num2.GetValueOrDefault();
				List<CombatRecord.SingleAssetCombatRecord> singleAssetRecords4 = this.combatRecord.singleAssetRecords;
				int? num3;
				if (singleAssetRecords4 == null)
				{
					num3 = null;
				}
				else
				{
					IEnumerable<CombatRecord.SingleAssetCombatRecord> enumerable4 = singleAssetRecords4.Where<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.faction == this.factions[1]);
					if (enumerable4 == null)
					{
						num3 = null;
					}
					else
					{
						num3 = new int?(enumerable4.Count<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.outcome == SingleAssetCombatOutcome.Destroyed));
					}
				}
				num2 = num3;
				int valueOrDefault4 = num2.GetValueOrDefault();
				if (this.combatRecord.singleAssetRecords.Any<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.outcome == SingleAssetCombatOutcome.Destroyed))
				{
					this.officerPromotions = new Dictionary<TIFactionState, List<TIOfficerState>>();
					float num4 = Mathf.Pow(2f * (1f - this.combatBalance), 2f);
					float num5 = Mathf.Pow(2f * this.combatBalance, 2f);
					foreach (TISpaceFleetState tispaceFleetState2 in list)
					{
						if (tispaceFleetState2.faction != null && tispaceFleetState2.ships.Count > 0)
						{
							if (!this.officerPromotions.ContainsKey(tispaceFleetState2.faction))
							{
								this.officerPromotions.Add(tispaceFleetState2.faction, new List<TIOfficerState>());
							}
							foreach (TISpaceShipState tispaceShipState in tispaceFleetState2.ships.ToList<TISpaceShipState>().Shuffle<TISpaceShipState>())
							{
								if (!tispaceShipState.ShipDestroyed())
								{
									this.officerPromotions[tispaceFleetState2.faction].AddRange(tispaceShipState.CheckForOfficerPromotionEvent(OfficerSpawnEventType.SurviveCombat, (tispaceFleetState2.faction == this.factions[0]) ? num4 : num5, true, this.officerPromotions[tispaceFleetState2.faction].ToList<TIOfficerState>()));
									if (tispaceFleetState2.faction == this.winner)
									{
										this.officerPromotions[tispaceFleetState2.faction].AddRange(tispaceShipState.CheckForOfficerPromotionEvent(OfficerSpawnEventType.WinCombat, (tispaceFleetState2.faction == this.factions[0]) ? num4 : num5, true, this.officerPromotions[tispaceFleetState2.faction].ToList<TIOfficerState>()));
									}
								}
							}
							foreach (CombatRecord.SingleAssetCombatRecord singleAssetCombatRecord in this.combatRecord.singleAssetRecords.Shuffle<CombatRecord.SingleAssetCombatRecord>())
							{
								if (singleAssetCombatRecord.outcome == SingleAssetCombatOutcome.Destroyed && TIGameState.Valid(singleAssetCombatRecord.killer) && singleAssetCombatRecord.killer.isSpaceShipState && !singleAssetCombatRecord.killer.ref_ship.ShipDestroyed() && singleAssetCombatRecord.killer.ref_faction != singleAssetCombatRecord.faction)
								{
									this.officerPromotions[tispaceFleetState2.faction].AddRange(singleAssetCombatRecord.killer.ref_ship.CheckForOfficerPromotionEvent(OfficerSpawnEventType.CombatKill, 0f, false, this.officerPromotions[tispaceFleetState2.faction].ToList<TIOfficerState>()));
									if (!string.IsNullOrEmpty(singleAssetCombatRecord.killerWeaponTemplateName))
									{
										TIShipWeaponTemplate tishipWeaponTemplate = TemplateManager.Find<TIShipWeaponTemplate>(singleAssetCombatRecord.killerWeaponTemplateName, true);
										if (tishipWeaponTemplate != null)
										{
											if (tishipWeaponTemplate.isBeamWeapon)
											{
												this.officerPromotions[tispaceFleetState2.faction].AddRange(singleAssetCombatRecord.killer.ref_ship.CheckForOfficerPromotionEvent(OfficerSpawnEventType.CombatKill_Beam, 0f, false, this.officerPromotions[tispaceFleetState2.faction].ToList<TIOfficerState>()));
											}
											else if (tishipWeaponTemplate.isGunTypeWeapon)
											{
												this.officerPromotions[tispaceFleetState2.faction].AddRange(singleAssetCombatRecord.killer.ref_ship.CheckForOfficerPromotionEvent(OfficerSpawnEventType.CombatKill_Guns, 0f, false, this.officerPromotions[tispaceFleetState2.faction].ToList<TIOfficerState>()));
											}
											else if (tishipWeaponTemplate.isMissileWeapon)
											{
												this.officerPromotions[tispaceFleetState2.faction].AddRange(singleAssetCombatRecord.killer.ref_ship.CheckForOfficerPromotionEvent(OfficerSpawnEventType.CombatKill_Missiles, 0f, false, this.officerPromotions[tispaceFleetState2.faction].ToList<TIOfficerState>()));
											}
										}
									}
								}
							}
						}
					}
				}
				TINotificationQueueState.LogSpaceBattleTakesPlace(this.factions[0], this.factions[1], this.winner, this.loser, this.fleets.FirstOrDefault<TISpaceFleetState>(), this.fleets.LastOrDefault<TISpaceFleetState>(), this.hab, (this.hab == null) ? this.nearbyNaturalSpaceObject.ref_spaceObject : this.hab.ref_spaceObject, this.displayName, valueOrDefault3, valueOrDefault4);
			}
			else
			{
				TISpaceObjectState tispaceObjectState = ((this.hab == null) ? this.nearbyNaturalSpaceObject.ref_spaceObject : this.hab.ref_spaceObject);
				if (tispaceObjectState.isLagrangePointState)
				{
					tispaceObjectState = tispaceObjectState.ref_lagrangePoint.ref_spaceBody;
				}
				TINotificationQueueState.LogNoSpaceBattleTakesPlace(this.factions[0], this.factions[1], tispaceObjectState, this.displayName);
			}
			List<TISpaceFleetState> list3 = new List<TISpaceFleetState>(list);
			foreach (TIFactionState tifactionState in this.preservedFleetCompositions.Keys)
			{
				TIGameState location = this.GetLocation(tifactionState);
				foreach (PreservedFleetRecord preservedFleetRecord in this.preservedFleetCompositions[tifactionState])
				{
					if (preservedFleetRecord.ships.Any<TISpaceShipState>((TISpaceShipState x) => x.exists && !x.ShipDestroyed()))
					{
						TISpaceFleetState originFleet = null;
						if (location != null && location.isSpaceFleetState)
						{
							originFleet = location.ref_fleet;
						}
						TISpaceFleetState tispaceFleetState3 = TISpaceFleetState.CreateAtRunTime(tifactionState, preservedFleetRecord.ships.Where<TISpaceShipState>((TISpaceShipState x) => originFleet.ships.Contains(x) && x.exists && !x.ShipDestroyed()).ToList<TISpaceShipState>(), location, originFleet, null, false, false, null);
						if (TIGameState.Valid(preservedFleetRecord.homeport))
						{
							tispaceFleetState3.SetHomePort(preservedFleetRecord.homeport);
						}
						FactionGoal_Fleet goal = preservedFleetRecord.goal;
						if (goal != null)
						{
							goal.AssignFleet(tispaceFleetState3);
						}
						foreach (TIFactionState tifactionState2 in preservedFleetRecord.namesByFaction.Keys.ToList<TIFactionState>())
						{
							tispaceFleetState3.ForceDisplayName(tifactionState2, preservedFleetRecord.namesByFaction[tifactionState2]);
						}
						list3.Add(tispaceFleetState3);
					}
				}
			}
			list3 = list3.Where<TISpaceFleetState>((TISpaceFleetState x) => TIGameState.Valid(x)).ToList<TISpaceFleetState>();
			if (this.newFleetsCreatedByExtendedPursuit != null)
			{
				MergeFleetOperation mergeFleetOperation = new MergeFleetOperation();
				foreach (TISpaceFleetState tispaceFleetState4 in this.newFleetsCreatedByExtendedPursuit)
				{
					if (TIGameState.Valid(tispaceFleetState4) && TIGameState.Valid(tispaceFleetState4.parentFleet))
					{
						list3.AddUnique(tispaceFleetState4.parentFleet);
						list3.Remove(tispaceFleetState4);
						mergeFleetOperation.OnOperationExecute(tispaceFleetState4.parentFleet, tispaceFleetState4);
					}
				}
			}
			list3 = list3.Where<TISpaceFleetState>((TISpaceFleetState x) => TIGameState.Valid(x)).ToList<TISpaceFleetState>();
			if (!this.draw)
			{
				list3 = list3.OrderBy<TISpaceFleetState, int>(delegate(TISpaceFleetState x)
				{
					if (!x.faction.permanentAlly(this.loser))
					{
						return 1;
					}
					return 0;
				}).ToList<TISpaceFleetState>();
			}
			foreach (TISpaceFleetState tispaceFleetState5 in list3)
			{
				tispaceFleetState5.PostCombat(this, this.precombatDuration_s + combatDuration_s, !tispaceFleetState5.inTransfer && (tispaceFleetState5.faction == this.loser || (this.draw && this.fleets.IndexOf(tispaceFleetState5) == 1)));
				if (tispaceFleetState5.returnToOperationsTime != null && tispaceFleetState5.returnToOperationsTime <= TITimeState.Now())
				{
					tispaceFleetState5.CombatRecovery();
				}
			}
			if (this.autoDestroyHab)
			{
				this.hab.DestroyHab(this.factions.First<TIFactionState>((TIFactionState x) => x != this.hab.faction), 0f, false, this.fleets.First<TISpaceFleetState>((TISpaceFleetState x) => x.faction != this.hab.faction), 0f);
			}
			else if (TIGameState.Valid(this.hab))
			{
				this.hab.PostCombat();
			}
			this.CleanUpFighterGameStates();
			if (this.combatOccurs)
			{
				if (this.winner != null && this.combatRecord.winnerSalvage != null)
				{
					TIResourcesCost winnerSalvage = this.combatRecord.winnerSalvage;
					float num6 = 0.2f;
					TISpaceFleetState winningFleet = this.winningFleet;
					this.combatRecord.winnerSalvage = winnerSalvage.MultiplyCost((num6 + ((winningFleet != null) ? new float?(winningFleet.SalvageBonus()) : null)).GetValueOrDefault());
					this.combatRecord.winnerSalvage.RefundCost(this.winner, "Salvage");
				}
				TIFactionState loser = this.loser;
				if (loser != null && loser.IsAlienFaction)
				{
					if (this.combatRecord.singleAssetRecords.Any<CombatRecord.SingleAssetCombatRecord>((CombatRecord.SingleAssetCombatRecord x) => x.outcome == SingleAssetCombatOutcome.Destroyed && x.faction.IsAlienFaction))
					{
						this.winner.CompleteMilestone(CampaignMilestone.AccessAlienShip);
					}
					TIGlobalValuesState.GlobalValues.CheckGlobalMilestone(GlobalMilestone.FirstSpaceCombatVictoryAgainstAliens, this.winner, this.winner);
				}
				GameControl.eventManager.TriggerEvent(new CombatEnds(this), null, Array.Empty<object>());
			}
			this.active = false;
			foreach (TISpaceCombatProjectileState tispaceCombatProjectileState in GameStateManager.IterateByClass<TISpaceCombatProjectileState>(false).ToList<TISpaceCombatProjectileState>())
			{
				GameStateManager.RemoveGameState<TISpaceCombatProjectileState>(tispaceCombatProjectileState.ID, false);
			}
			base.ArchiveState(true);
			GameStateManager.RemoveGameState<TISpaceCombatState>(base.ID, false);
			foreach (TISpaceFleetState tispaceFleetState6 in list3.ToList<TISpaceFleetState>())
			{
				if (tispaceFleetState6 != null && tispaceFleetState6.deleted)
				{
					Log.Info("Post Combat Deleted Fleet: " + tispaceFleetState6.ID.ToString(), Array.Empty<object>());
					foreach (TIFactionState tifactionState3 in GameStateManager.AllFactions())
					{
						if (tifactionState3.fleets.Contains(tispaceFleetState6))
						{
							tifactionState3.fleets.Remove(tispaceFleetState6);
							Log.Error("Was NOT removed from faction list.", Array.Empty<object>());
						}
					}
				}
				if (tispaceFleetState6 != null && tispaceFleetState6.dummyFleet)
				{
					tispaceFleetState6.RemoveShipsFromFleet(tispaceFleetState6.ships, null);
				}
			}
		}

		// Token: 0x060042B4 RID: 17076 RVA: 0x001AFD88 File Offset: 0x001ADF88
		public void CancelCombat()
		{
			this.active = false;
			foreach (TISpaceFleetState tispaceFleetState in this.fleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x != null).ToList<TISpaceFleetState>().ToList<TISpaceFleetState>())
			{
				tispaceFleetState.PostCombat(this, 0.0, false);
			}
			GameStateManager.RemoveGameState<TISpaceCombatState>(base.ID, false);
		}

		// Token: 0x060042B5 RID: 17077 RVA: 0x001AFE28 File Offset: 0x001AE028
		public TIGameState GetLocation(TIFactionState faction)
		{
			List<TISpaceFleetState> list = this.fleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x != null).ToList<TISpaceFleetState>();
			TISpaceFleetState tispaceFleetState = list.FirstOrDefault<TISpaceFleetState>(delegate(TISpaceFleetState x)
			{
				TIFactionState faction2 = x.faction;
				return faction2 != null && faction2.permanentAlly(faction);
			});
			TIGameState tigameState = ((tispaceFleetState != null) ? tispaceFleetState.ref_gameState : null);
			if (tigameState == null)
			{
				if (this.hab != null)
				{
					tigameState = this.hab;
				}
				if (tigameState == null)
				{
					TISpaceFleetState tispaceFleetState2 = list.FirstOrDefault<TISpaceFleetState>();
					tigameState = ((tispaceFleetState2 != null) ? tispaceFleetState2.ref_gameState : null);
					if (tigameState == null)
					{
						TISpaceFleetState tispaceFleetState3 = list.FirstOrDefault<TISpaceFleetState>((TISpaceFleetState x) => x.orbitState != null);
						tigameState = ((tispaceFleetState3 != null) ? tispaceFleetState3.ref_orbit : null);
						if (tigameState == null)
						{
							tigameState = (faction.IsAlienFaction ? GameStateManager.AlienFaction().primaryHab.ref_spaceBody.orbits[0] : GameStateManager.Earth().orbits[0]);
							Log.Error("Could not find location for " + faction.displayName + " preserved fleets.", Array.Empty<object>());
						}
					}
				}
			}
			return tigameState;
		}

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x060042B6 RID: 17078 RVA: 0x001AFF77 File Offset: 0x001AE177
		public float AutoresolveSecondsElapsed
		{
			get
			{
				Stopwatch stopwatch = this.autoResolveStopwatch;
				return (float)((stopwatch != null) ? stopwatch.GetElapsedSeconds() : 0.0);
			}
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x060042B7 RID: 17079 RVA: 0x001AFF94 File Offset: 0x001AE194
		// (set) Token: 0x060042B8 RID: 17080 RVA: 0x001AFF9C File Offset: 0x001AE19C
		public SimulatedCombat SimulatedCombat { get; private set; }

		// Token: 0x060042B9 RID: 17081 RVA: 0x001AFFA8 File Offset: 0x001AE1A8
		public void Autoresolve()
		{
			if (this.fleets[1] != null || this.hab != null)
			{
				this.autoResolveStopwatch = Stopwatch.StartNew();
				this.autoresolving = true;
				this.SimulatedCombat = SimulatedCombat.Simulate(this, 7200f, delegate(SimulatedCombat simulatedCombat)
				{
					if (this.attackingFaction.isActivePlayer || this.defendingFaction.isActivePlayer)
					{
						GameControl.eventManager.TriggerEvent(new CombatSimulationUpdated(simulatedCombat, 1f), null, Array.Empty<object>());
					}
					else
					{
						this.ApplySimulatedCombat();
					}
					this.autoresolving = false;
					Log.Debug("Autoresolve() : " + this.autoResolveStopwatch.GetElapsedSeconds().ToString() + "s", Array.Empty<object>());
				});
				return;
			}
			this.<Autoresolve>g__EndCombat|193_0(0f);
		}

		// Token: 0x060042BA RID: 17082 RVA: 0x001B0010 File Offset: 0x001AE210
		public void ApplySimulatedCombat()
		{
			foreach (SimulatedCombat.SimulatedCombatHabModule simulatedCombatHabModule in this.SimulatedCombat.CombatHabModules.Where<SimulatedCombat.SimulatedCombatHabModule>((SimulatedCombat.SimulatedCombatHabModule x) => x.isDestroyed))
			{
				simulatedCombatHabModule.Module.hab.DestroyModule(this.attackingFaction, simulatedCombatHabModule.Module, true, true, true, 0f, true, false);
			}
			using (List<SimulatedCombat.SimulatedShip>.Enumerator enumerator2 = this.SimulatedCombat.ShipsA.Concat<SimulatedCombat.SimulatedShip>(this.SimulatedCombat.ShipsB).ToList<SimulatedCombat.SimulatedShip>().GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					SimulatedCombat.SimulatedShip simulatedShip = enumerator2.Current;
					foreach (TIOfficerState tiofficerState in simulatedShip.DeadSimulatedOfficers.Select<TIOfficerState, TIOfficerState>((TIOfficerState x) => simulatedShip.SimulatedOfficersToRealOfficers[x]).ToList<TIOfficerState>())
					{
						tiofficerState.DeleteOfficer(true);
						this.RecordOfficerKilled(tiofficerState);
					}
					simulatedShip.OriginalShip.BecomeCopyOf(simulatedShip.CopyShip);
					if (simulatedShip.isDestroyed)
					{
						SimulatedCombat.SimulatedCombatant destroyer = simulatedShip.Destroyer;
						TIFactionState tifactionState = ((destroyer != null) ? destroyer.GetFaction() : null);
						TISpaceShipState originalShip = simulatedShip.OriginalShip;
						SimulatedCombat.SimulatedCombatant destroyer2 = simulatedShip.Destroyer;
						TIGameState tigameState = ((destroyer2 != null) ? destroyer2.OriginalGameState : null);
						SimulatedCombat.SimulatedWeapon destroyerWeapon = simulatedShip.DestroyerWeapon;
						TIFactionState tifactionState2 = ((destroyerWeapon != null) ? destroyerWeapon.Combatant.GetFaction() : null);
						SimulatedCombat.SimulatedWeapon destroyerWeapon2 = simulatedShip.DestroyerWeapon;
						this.RecordShipDestroyed(originalShip, tigameState, tifactionState2, (destroyerWeapon2 != null) ? destroyerWeapon2.Template : null);
						simulatedShip.OriginalShip.DestroyShip(true, tifactionState);
					}
				}
			}
			foreach (TISpaceFleetState tispaceFleetState in this.fleets.Where<TISpaceFleetState>((TISpaceFleetState x) => TIGameState.Valid(x)))
			{
				tispaceFleetState.TeleportAllToFormation(false, false);
			}
			this.RecordSurvivors();
			this.EndCombatForStrategyGame((double)this.SimulatedCombat.ElapsedTime_s);
			GameControl.spaceCombat.SetCombat(null);
		}

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x060042BB RID: 17083 RVA: 0x001B02E0 File Offset: 0x001AE4E0
		public CombatInfo CombatInfo
		{
			get
			{
				CombatInfo combatInfo = new CombatInfo();
				combatInfo.Combat = this;
				combatInfo.ships = this.fleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x != null).SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships);
				combatInfo.hab = this.hab;
				combatInfo.combatRecord = this.combatRecord;
				return combatInfo;
			}
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x001B0564 File Offset: 0x001AE764
		[CompilerGenerated]
		private void <Autoresolve>g__EndCombat|193_0(float combatDuration_s)
		{
			this.RecordSurvivors();
			this.EndCombatForStrategyGame((double)combatDuration_s);
			GameControl.spaceCombat.SetCombat(null);
		}

		// Token: 0x04002766 RID: 10086
		public const float PURSUIT_DISTANCE_m = -1f;

		// Token: 0x04002767 RID: 10087
		public const float PURSUIT_DISTANCE_RANGE_MULTIPLIER = 200f;

		// Token: 0x04002768 RID: 10088
		public TIDateTime combatStartDateTime;

		// Token: 0x04002769 RID: 10089
		[SerializeField]
		public CartesianState combatGlobalPosition;

		// Token: 0x0400276A RID: 10090
		public TINaturalSpaceObjectState nearbyNaturalSpaceObject;

		// Token: 0x0400276B RID: 10091
		public TISpaceFleetState[] fleets;

		// Token: 0x0400276C RID: 10092
		public TIHabState hab;

		// Token: 0x0400276D RID: 10093
		public TIFactionState[] factions;

		// Token: 0x0400276E RID: 10094
		public Dictionary<TIFactionState, List<TISpaceAssetState>> assets;

		// Token: 0x0400276F RID: 10095
		private List<TISpaceFleetState> dummyFleetStates = new List<TISpaceFleetState>();

		// Token: 0x04002770 RID: 10096
		public bool active;

		// Token: 0x04002771 RID: 10097
		public Dictionary<TIFactionState, float> initialFactionFleetStrengths;

		// Token: 0x04002772 RID: 10098
		public float initialHabStrength;

		// Token: 0x04002777 RID: 10103
		public bool autoresolve;

		// Token: 0x04002778 RID: 10104
		public bool autoDestroyHab;

		// Token: 0x0400277B RID: 10107
		public Dictionary<TISpaceShipState, List<TISpaceCombatWaypointState>> shipWaypoints;

		// Token: 0x0400277C RID: 10108
		public Dictionary<TIFactionState, bool> votedEndCombat = new Dictionary<TIFactionState, bool>();

		// Token: 0x0400277D RID: 10109
		public TIFactionState votedEndCombatFirst;

		// Token: 0x0400277E RID: 10110
		public int shipDestroyedTriggers;

		// Token: 0x0400277F RID: 10111
		public int shipDestructionsRecorded;

		// Token: 0x04002780 RID: 10112
		public Dictionary<TIFactionState, List<PreservedFleetRecord>> preservedFleetCompositions;

		// Token: 0x04002781 RID: 10113
		private List<TISpaceFleetState> newFleetsCreatedByExtendedPursuit = new List<TISpaceFleetState>();

		// Token: 0x04002782 RID: 10114
		public bool allowNoAttackingFleetAtInitialization;

		// Token: 0x04002788 RID: 10120
		public Dictionary<TISpaceShipState, float> maxDeltaVAvailableForCombat_kps = new Dictionary<TISpaceShipState, float>();

		// Token: 0x04002789 RID: 10121
		public Dictionary<TIFactionState, Dictionary<TINationState, PlannedFighters>> STOFighterPlans = new Dictionary<TIFactionState, Dictionary<TINationState, PlannedFighters>>();

		// Token: 0x0400278A RID: 10122
		public TIFactionState.CombatLog combatLog;

		// Token: 0x0400278C RID: 10124
		public CombatRecord combatRecord;

		// Token: 0x04002792 RID: 10130
		public Dictionary<TIFactionState, List<TIOfficerState>> officerPromotions = new Dictionary<TIFactionState, List<TIOfficerState>>();

		// Token: 0x04002793 RID: 10131
		public Dictionary<TIFactionState, List<string>> officerDeathsRecord = new Dictionary<TIFactionState, List<string>>();

		// Token: 0x04002794 RID: 10132
		public Dictionary<TISpaceShipState, List<TIOfficerState>> deadOfficers = new Dictionary<TISpaceShipState, List<TIOfficerState>>();

		// Token: 0x04002795 RID: 10133
		private Stopwatch autoResolveStopwatch;

		// Token: 0x04002796 RID: 10134
		public bool autoresolving;

		// Token: 0x04002797 RID: 10135
		public bool mayRejectAutoresolve = true;
	}
}
