using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000772 RID: 1906
	public class TIWarState : TIGameState
	{
		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06003AE8 RID: 15080 RVA: 0x0015B56B File Offset: 0x0015976B
		// (set) Token: 0x06003AE9 RID: 15081 RVA: 0x0015B573 File Offset: 0x00159773
		public TINationState originalAttacker { get; private set; }

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06003AEA RID: 15082 RVA: 0x0015B57C File Offset: 0x0015977C
		// (set) Token: 0x06003AEB RID: 15083 RVA: 0x0015B584 File Offset: 0x00159784
		public TINationState originalDefender { get; private set; }

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06003AEC RID: 15084 RVA: 0x0015B58D File Offset: 0x0015978D
		// (set) Token: 0x06003AED RID: 15085 RVA: 0x0015B595 File Offset: 0x00159795
		public TINationState attacker { get; private set; }

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06003AEE RID: 15086 RVA: 0x0015B59E File Offset: 0x0015979E
		// (set) Token: 0x06003AEF RID: 15087 RVA: 0x0015B5A6 File Offset: 0x001597A6
		public TINationState defender { get; private set; }

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06003AF0 RID: 15088 RVA: 0x0015B5AF File Offset: 0x001597AF
		// (set) Token: 0x06003AF1 RID: 15089 RVA: 0x0015B5B7 File Offset: 0x001597B7
		public TIDateTime startDate { get; private set; }

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06003AF2 RID: 15090 RVA: 0x0015B5C0 File Offset: 0x001597C0
		// (set) Token: 0x06003AF3 RID: 15091 RVA: 0x0015B5C8 File Offset: 0x001597C8
		public List<TIRegionState> nukedRegions { get; private set; }

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06003AF4 RID: 15092 RVA: 0x0015B5D1 File Offset: 0x001597D1
		// (set) Token: 0x06003AF5 RID: 15093 RVA: 0x0015B5D9 File Offset: 0x001597D9
		public List<TIRegionState> annexedRegions { get; private set; }

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06003AF6 RID: 15094 RVA: 0x0015B5E2 File Offset: 0x001597E2
		// (set) Token: 0x06003AF7 RID: 15095 RVA: 0x0015B5EA File Offset: 0x001597EA
		public int defensiveNukes { get; private set; }

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06003AF8 RID: 15096 RVA: 0x0015B5F3 File Offset: 0x001597F3
		// (set) Token: 0x06003AF9 RID: 15097 RVA: 0x0015B5FB File Offset: 0x001597FB
		public TIDateTime dateOfLastFighting { get; private set; }

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06003AFA RID: 15098 RVA: 0x0015B604 File Offset: 0x00159804
		public TINationState attackingAllianceLeader
		{
			get
			{
				return this._attackingAlliance.MaxBy<TINationState, float>((TINationState x) => x.militaryStrength);
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06003AFB RID: 15099 RVA: 0x0015B630 File Offset: 0x00159830
		public TINationState defendingAllianceLeader
		{
			get
			{
				return this._defendingAlliance.MaxBy<TINationState, float>((TINationState x) => x.militaryStrength);
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06003AFC RID: 15100 RVA: 0x0015B65C File Offset: 0x0015985C
		public List<TINationState> allBelligerents
		{
			get
			{
				return this._attackingAlliance.Union<TINationState>(this._defendingAlliance).ToList<TINationState>();
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06003AFD RID: 15101 RVA: 0x0015B674 File Offset: 0x00159874
		public string displayNameWithArticle
		{
			get
			{
				return Loc.T("UI.Intel.WarNameWithArticle", new object[] { this.displayName });
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06003AFE RID: 15102 RVA: 0x0015B68F File Offset: 0x0015988F
		public override bool isWarState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06003AFF RID: 15103 RVA: 0x0015B692 File Offset: 0x00159892
		public override TIWarState ref_war
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06003B00 RID: 15104 RVA: 0x0015B695 File Offset: 0x00159895
		public bool stalemate
		{
			get
			{
				return TITimeState.Now().DifferenceInDays(this.dateOfLastFighting) > 150.0;
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06003B01 RID: 15105 RVA: 0x0015B6B2 File Offset: 0x001598B2
		public float stalemateDuration_days
		{
			get
			{
				return Mathf.Max(0f, (float)TITimeState.Now().DifferenceInDays(this.dateOfLastFighting) - 150f);
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06003B02 RID: 15106 RVA: 0x0015B6D8 File Offset: 0x001598D8
		public override List<TIFactionState> ref_factions
		{
			get
			{
				List<TINationState> list = new List<TINationState>(this.attackingAlliance);
				list.AddRange(this.defendingAlliance);
				return list.SelectMany<TINationState, TIFactionState>((TINationState x) => x.ref_factions).Distinct<TIFactionState>().ToList<TIFactionState>();
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06003B03 RID: 15107 RVA: 0x0015B72A File Offset: 0x0015992A
		public IReadOnlyList<TINationState> attackingAlliance
		{
			get
			{
				return this._attackingAlliance.AsReadOnly();
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06003B04 RID: 15108 RVA: 0x0015B737 File Offset: 0x00159937
		public IReadOnlyList<TINationState> defendingAlliance
		{
			get
			{
				return this._defendingAlliance.AsReadOnly();
			}
		}

		// Token: 0x06003B05 RID: 15109 RVA: 0x0015B744 File Offset: 0x00159944
		public override void PostGlobalGameStateCreateInit_2()
		{
			if (this.nukedRegions == null)
			{
				this.nukedRegions = new List<TIRegionState>();
			}
			if (this.cohesionGainByNation == null)
			{
				this.cohesionGainByNation = new Dictionary<TINationState, float>();
			}
			if (this.annexedRegions == null)
			{
				this.annexedRegions = new List<TIRegionState>();
			}
			if (this.dateOfLastFighting == null)
			{
				this.dateOfLastFighting = TITimeState.Now();
			}
		}

		// Token: 0x06003B06 RID: 15110 RVA: 0x0015B7A8 File Offset: 0x001599A8
		public void SetWarData(TINationState attacker, TINationState defender, List<TINationState> attackingAlliance, List<TINationState> defendingAlliance, TIDateTime startDate)
		{
			this.originalAttacker = attacker;
			this.originalDefender = defender;
			this.attacker = attacker;
			this.defender = defender;
			this._attackingAlliance = new List<TINationState>(attackingAlliance);
			this._defendingAlliance = new List<TINationState>(defendingAlliance);
			this._attackingAlliance.OrderByDescending<TINationState, float>((TINationState x) => x.militaryStrength);
			this._defendingAlliance.OrderByDescending<TINationState, float>((TINationState x) => x.militaryStrength);
			this.startDate = startDate;
			this.displayName = Loc.T("UI.Intel.WarName", new object[] { attacker.displayName, defender.displayName });
			this.nukedRegions = new List<TIRegionState>();
			this.dateOfLastFighting = new TIDateTime(startDate);
			if (this.cohesionGainByNation == null)
			{
				this.cohesionGainByNation = new Dictionary<TINationState, float>();
			}
			if (this.annexedRegions == null)
			{
				this.annexedRegions = new List<TIRegionState>();
			}
			foreach (TINationState tinationState in attackingAlliance)
			{
				this.cohesionGainByNation.Add(tinationState, 0f);
			}
			foreach (TINationState tinationState2 in defendingAlliance)
			{
				this.cohesionGainByNation.Add(tinationState2, 0f);
			}
		}

		// Token: 0x06003B07 RID: 15111 RVA: 0x0015B944 File Offset: 0x00159B44
		public bool DuplicateWar(TIWarState war)
		{
			if (war != this && this.startDate <= war.startDate)
			{
				IEnumerable<TINationState> enumerable = this.attackingAlliance.Except<TINationState>(war.attackingAlliance).ToList<TINationState>();
				List<TINationState> list = war.attackingAlliance.Except<TINationState>(this.attackingAlliance).ToList<TINationState>();
				if (!enumerable.Any<TINationState>() && !list.Any<TINationState>())
				{
					IEnumerable<TINationState> enumerable2 = this.defendingAlliance.Except<TINationState>(war.defendingAlliance).ToList<TINationState>();
					List<TINationState> list2 = war.defendingAlliance.Except<TINationState>(this.defendingAlliance).ToList<TINationState>();
					if (!enumerable2.Any<TINationState>() && !list2.Any<TINationState>())
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06003B08 RID: 15112 RVA: 0x0015B9EC File Offset: 0x00159BEC
		public TIWarState AgglomerateDuplicateWars()
		{
			List<TIWarState> list = new List<TIWarState>();
			foreach (TIWarState tiwarState in TIGlobalValuesState.GlobalValues.interstateWars.OrderBy<TIWarState, TIDateTime>((TIWarState x) => x.startDate).ToList<TIWarState>())
			{
				if (this.DuplicateWar(tiwarState))
				{
					list.Add(tiwarState);
				}
			}
			foreach (TIWarState tiwarState2 in list)
			{
				this.nukedRegions.AddRange(tiwarState2.nukedRegions);
				foreach (KeyValuePair<TINationState, List<TIDateTime>> keyValuePair in tiwarState2.peaceOfferHistory)
				{
					if (this.peaceOfferHistory.ContainsKey(keyValuePair.Key))
					{
						this.peaceOfferHistory[keyValuePair.Key].AddRange(keyValuePair.Value);
					}
					else
					{
						this.peaceOfferHistory.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
				foreach (TINationState tinationState in tiwarState2.cohesionGainByNation.Keys)
				{
					if (!this.cohesionGainByNation.ContainsKey(tinationState))
					{
						this.cohesionGainByNation.Add(tinationState, 0f);
					}
					Dictionary<TINationState, float> dictionary = this.cohesionGainByNation;
					TINationState tinationState2 = tinationState;
					dictionary[tinationState2] += tiwarState2.cohesionGainByNation[tinationState];
				}
				foreach (TINationState tinationState3 in tiwarState2.attackingAlliance)
				{
					foreach (TINationState tinationState4 in tiwarState2.defendingAlliance)
					{
						this.attacker.wars.Remove(tinationState4);
						this.defender.wars.Remove(tinationState3);
					}
				}
				TIGlobalValuesState.GlobalValues.DeleteWar(tiwarState2);
			}
			return this;
		}

		// Token: 0x06003B09 RID: 15113 RVA: 0x0015BCD4 File Offset: 0x00159ED4
		public void JoinAttackers(TINationState nation)
		{
			this._attackingAlliance.Add(nation);
			this._attackingAlliance = this._attackingAlliance.OrderByDescending<TINationState, float>((TINationState x) => x.militaryStrength).ToList<TINationState>();
			if (!this.cohesionGainByNation.ContainsKey(nation))
			{
				this.cohesionGainByNation.Add(nation, 0f);
			}
		}

		// Token: 0x06003B0A RID: 15114 RVA: 0x0015BD44 File Offset: 0x00159F44
		public void JoinDefenders(TINationState nation)
		{
			this._defendingAlliance.Add(nation);
			this._defendingAlliance = this._defendingAlliance.OrderByDescending<TINationState, float>((TINationState x) => x.militaryStrength).ToList<TINationState>();
			if (!this.cohesionGainByNation.ContainsKey(nation))
			{
				this.cohesionGainByNation.Add(nation, 0f);
			}
		}

		// Token: 0x06003B0B RID: 15115 RVA: 0x0015BDB1 File Offset: 0x00159FB1
		public bool LeaveWar(TINationState nation)
		{
			if (this.attackingAlliance.Contains(nation))
			{
				return this.LeaveAttackers(nation);
			}
			return this.defendingAlliance.Contains(nation) && this.LeaveDefenders(nation);
		}

		// Token: 0x06003B0C RID: 15116 RVA: 0x0015BDE0 File Offset: 0x00159FE0
		private bool LeaveAttackers(TINationState nation)
		{
			this._attackingAlliance.Remove(nation);
			if (this._attackingAlliance.Count > 0 && nation == this.attacker)
			{
				this.attacker = this.attackingAllianceLeader;
			}
			return this._attackingAlliance.Count == 0;
		}

		// Token: 0x06003B0D RID: 15117 RVA: 0x0015BE30 File Offset: 0x0015A030
		private bool LeaveDefenders(TINationState nation)
		{
			this._defendingAlliance.Remove(nation);
			if (this._defendingAlliance.Count > 0 && nation == this.defender)
			{
				this.defender = this.defendingAllianceLeader;
			}
			return this._defendingAlliance.Count == 0;
		}

		// Token: 0x06003B0E RID: 15118 RVA: 0x0015BE80 File Offset: 0x0015A080
		public List<TINationState> WarLeaders()
		{
			return new List<TINationState> { this.attackingAllianceLeader, this.defendingAllianceLeader };
		}

		// Token: 0x06003B0F RID: 15119 RVA: 0x0015BEA0 File Offset: 0x0015A0A0
		public List<TINationState> WarNationsWithNavalFreedom()
		{
			float num = this.attackingAlliance.Sum<TINationState>((TINationState x) => x.nationNavalScore);
			float num2 = this.defendingAlliance.Sum<TINationState>((TINationState x) => x.nationNavalScore);
			if (num > num2)
			{
				return this.attackingAlliance.ToList<TINationState>();
			}
			if (num2 > num)
			{
				return this.defendingAlliance.ToList<TINationState>();
			}
			List<TINationState> list = new List<TINationState>(this.attackingAlliance);
			list.AddRange(this.defendingAlliance);
			return list;
		}

		// Token: 0x06003B10 RID: 15120 RVA: 0x0015BF3A File Offset: 0x0015A13A
		public TINationState AllianceWarLeader(TINationState nation)
		{
			if (this.attackingAlliance.Contains(nation))
			{
				return this.attackingAllianceLeader;
			}
			if (this.defendingAlliance.Contains(nation))
			{
				return this.defendingAllianceLeader;
			}
			return null;
		}

		// Token: 0x06003B11 RID: 15121 RVA: 0x0015BF67 File Offset: 0x0015A167
		public IReadOnlyList<TINationState> Alliance(TINationState nation)
		{
			if (this.attackingAlliance.Contains(nation))
			{
				return this.attackingAlliance;
			}
			if (this.defendingAlliance.Contains(nation))
			{
				return this.defendingAlliance;
			}
			return new List<TINationState>();
		}

		// Token: 0x06003B12 RID: 15122 RVA: 0x0015BF98 File Offset: 0x0015A198
		public IReadOnlyList<TINationState> ProspectiveAlliance(TINationState nation)
		{
			bool flag = nation.allies.Any<TINationState>((TINationState x) => this.attackingAlliance.Contains(x));
			bool flag2 = nation.allies.Any<TINationState>((TINationState x) => this.defendingAlliance.Contains(x));
			if (flag == flag2)
			{
				return new List<TINationState>();
			}
			if (flag)
			{
				return this.attackingAlliance;
			}
			return this.defendingAlliance;
		}

		// Token: 0x06003B13 RID: 15123 RVA: 0x0015BFF0 File Offset: 0x0015A1F0
		public TINationState EnemyWarLeader(TINationState nation, bool includeNonWarringAlliances = false)
		{
			if (this.attackingAlliance.Contains(nation))
			{
				return this.defendingAllianceLeader;
			}
			if (this.defendingAlliance.Contains(nation))
			{
				return this.attackingAllianceLeader;
			}
			if (includeNonWarringAlliances)
			{
				if (this.defender.InThisWar(this))
				{
					if (this.defendingAlliance.SelectMany<TINationState, TINationState>((TINationState x) => x.allies).Contains(nation))
					{
						return this.attackingAllianceLeader;
					}
				}
				if (this.attacker.InThisWar(this))
				{
					if (this.attackingAlliance.SelectMany<TINationState, TINationState>((TINationState x) => x.allies).Contains(nation))
					{
						return this.defendingAllianceLeader;
					}
				}
			}
			return null;
		}

		// Token: 0x06003B14 RID: 15124 RVA: 0x0015C0BC File Offset: 0x0015A2BC
		public IReadOnlyList<TINationState> EnemyAlliance(TINationState nation)
		{
			if (this.attackingAlliance.Contains(nation))
			{
				return this.defendingAlliance;
			}
			if (this.defendingAlliance.Contains(nation))
			{
				return this.attackingAlliance;
			}
			return new List<TINationState>();
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x0015C0F0 File Offset: 0x0015A2F0
		public IReadOnlyList<TINationState> ProspectiveEnemyAlliance(TINationState nation)
		{
			bool flag = nation.allies.Any<TINationState>((TINationState x) => this.attackingAlliance.Contains(x));
			bool flag2 = nation.allies.Any<TINationState>((TINationState x) => this.defendingAlliance.Contains(x));
			if (flag == flag2)
			{
				return new List<TINationState>();
			}
			if (flag)
			{
				return this.defendingAlliance;
			}
			return this.attackingAlliance;
		}

		// Token: 0x06003B16 RID: 15126 RVA: 0x0015C147 File Offset: 0x0015A347
		public void TallyDefensiveNuke()
		{
			this.defensiveNukes++;
		}

		// Token: 0x06003B17 RID: 15127 RVA: 0x0015C157 File Offset: 0x0015A357
		public void AddNukedRegion(TIRegionState region)
		{
			this.nukedRegions.Add(region);
		}

		// Token: 0x06003B18 RID: 15128 RVA: 0x0015C165 File Offset: 0x0015A365
		public void LogPeaceOffer(TINationState offerer)
		{
			if (!this.peaceOfferHistory.ContainsKey(offerer))
			{
				this.peaceOfferHistory[offerer] = new List<TIDateTime>();
			}
			this.peaceOfferHistory[offerer].Add(TITimeState.Now());
		}

		// Token: 0x06003B19 RID: 15129 RVA: 0x0015C19C File Offset: 0x0015A39C
		public IEnumerable<TIDateTime> GetPeaceOffers(TINationState offerer)
		{
			if (!this.peaceOfferHistory.ContainsKey(offerer))
			{
				return Enumerable.Empty<TIDateTime>();
			}
			return this.peaceOfferHistory[offerer];
		}

		// Token: 0x06003B1A RID: 15130 RVA: 0x0015C1BE File Offset: 0x0015A3BE
		public void FightingOccurs()
		{
			this.dateOfLastFighting = TITimeState.Now();
		}

		// Token: 0x06003B1B RID: 15131 RVA: 0x0015C1CC File Offset: 0x0015A3CC
		public List<TIRegionState> ActiveOccupations(TINationState allianceMember, bool includeIncompleteOccupations, bool includeLiberations)
		{
			IReadOnlyList<TINationState> readOnlyList = this.Alliance(allianceMember);
			IReadOnlyList<TINationState> enemies = this.EnemyAlliance(allianceMember);
			List<TIRegionState> list = new List<TIRegionState>();
			foreach (TIRegionState tiregionState in enemies.SelectMany<TINationState, TIRegionState>((TINationState x) => x.regions))
			{
				if (tiregionState.IsFullyOccupied() && readOnlyList.Contains(tiregionState.GetLeadOccupierInFullOccupation()))
				{
					list.Add(tiregionState);
				}
				else if (includeIncompleteOccupations && tiregionState.OccupationUnderwayButNotComplete())
				{
					TINationState tinationState;
					List<TINationState> list2;
					tiregionState.GetHighestWarAllianceOccupationValue(out tinationState, out list2);
					if (list2.Count == readOnlyList.Count && list2.All<TINationState>(new Func<TINationState, bool>(readOnlyList.Contains<TINationState>)))
					{
						list.AddUnique(tiregionState);
					}
				}
			}
			if (includeLiberations)
			{
				IEnumerable<TIRegionState> enumerable = readOnlyList.SelectMany<TINationState, TIRegionState>((TINationState x) => x.regions);
				Func<KeyValuePair<TINationState, float>, bool> <>9__3;
				foreach (TIArmyState tiarmyState in readOnlyList.SelectMany<TINationState, TIArmyState>((TINationState x) => x.armies))
				{
					if (enumerable.Contains(tiarmyState.currentRegion) && tiarmyState.OccupyingRegion(true))
					{
						IEnumerable<KeyValuePair<TINationState, float>> occupations = tiarmyState.currentRegion.occupations;
						Func<KeyValuePair<TINationState, float>, bool> func;
						if ((func = <>9__3) == null)
						{
							func = (<>9__3 = (KeyValuePair<TINationState, float> x) => x.Value > 0f && enemies.Contains(x.Key));
						}
						if (occupations.Any<KeyValuePair<TINationState, float>>(func))
						{
							list.AddUnique(tiarmyState.currentRegion);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x04002544 RID: 9540
		[SerializeField]
		private Dictionary<TINationState, List<TIDateTime>> peaceOfferHistory = new Dictionary<TINationState, List<TIDateTime>>();

		// Token: 0x0400254A RID: 9546
		[SerializeField]
		private List<TINationState> _attackingAlliance;

		// Token: 0x0400254B RID: 9547
		[SerializeField]
		private List<TINationState> _defendingAlliance;

		// Token: 0x04002550 RID: 9552
		public const float stalemate_days = 150f;

		// Token: 0x04002551 RID: 9553
		public Dictionary<TINationState, float> cohesionGainByNation;
	}
}
