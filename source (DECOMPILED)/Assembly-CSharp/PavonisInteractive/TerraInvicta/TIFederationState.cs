using System;
using System.Collections.Generic;
using System.Linq;
using FullSerializer;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000760 RID: 1888
	public class TIFederationState : TIPolityState
	{
		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x0600364D RID: 13901 RVA: 0x0013AF0D File Offset: 0x0013910D
		// (set) Token: 0x0600364E RID: 13902 RVA: 0x0013AF15 File Offset: 0x00139115
		public List<TINationState> members { get; private set; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x0600364F RID: 13903 RVA: 0x0013AF1E File Offset: 0x0013911E
		// (set) Token: 0x06003650 RID: 13904 RVA: 0x0013AF26 File Offset: 0x00139126
		[fsIgnore]
		public bool spaceProgram { get; private set; }

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06003651 RID: 13905 RVA: 0x0013AF2F File Offset: 0x0013912F
		public List<TINationState> memberAllies
		{
			get
			{
				return this.members.SelectMany<TINationState, TINationState>((TINationState x) => x.allies).Distinct<TINationState>().ToList<TINationState>();
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06003652 RID: 13906 RVA: 0x0013AF65 File Offset: 0x00139165
		public List<TINationState> memberEnemies
		{
			get
			{
				return this.members.SelectMany<TINationState, TINationState>((TINationState x) => x.enemies).Distinct<TINationState>().ToList<TINationState>();
			}
		}

		// Token: 0x06003653 RID: 13907 RVA: 0x0013AF9C File Offset: 0x0013919C
		public List<TIRegionState> MemberClaims(bool includeHostile)
		{
			if (!includeHostile)
			{
				return this.members.SelectMany<TINationState, TIRegionState>((TINationState x) => x.nonHostileClaims).Distinct<TIRegionState>().ToList<TIRegionState>();
			}
			return this.members.SelectMany<TINationState, TIRegionState>((TINationState x) => x.claims).Distinct<TIRegionState>().ToList<TIRegionState>();
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06003654 RID: 13908 RVA: 0x0013B015 File Offset: 0x00139215
		public TINationState leadNation
		{
			get
			{
				if (this.members.Count <= 0)
				{
					return null;
				}
				return this.members[0];
			}
		}

		// Token: 0x06003655 RID: 13909 RVA: 0x0013B034 File Offset: 0x00139234
		public double GDP(TINationState except = null)
		{
			if (!(except != null) || !this.members.Contains(except))
			{
				return this.members.Sum<TINationState>((TINationState x) => x.GDP);
			}
			return this.members.Except<TINationState>(new List<TINationState> { except }).Sum<TINationState>((TINationState x) => x.GDP);
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06003656 RID: 13910 RVA: 0x0013B0BE File Offset: 0x001392BE
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				return GameStateManager.Earth();
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06003657 RID: 13911 RVA: 0x0013B0C5 File Offset: 0x001392C5
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				return GameStateManager.Earth();
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06003658 RID: 13912 RVA: 0x0013B0CC File Offset: 0x001392CC
		public override TISpaceObjectState ref_spaceObject
		{
			get
			{
				return GameStateManager.Earth();
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06003659 RID: 13913 RVA: 0x0013B0D3 File Offset: 0x001392D3
		public override TINationState ref_nation
		{
			get
			{
				return this.leadNation;
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x0600365A RID: 13914 RVA: 0x0013B0DB File Offset: 0x001392DB
		public override List<TIFactionState> ref_factions
		{
			get
			{
				return this.members.SelectMany<TINationState, TIFactionState>((TINationState x) => x.FactionsWithControlPoint).Distinct<TIFactionState>().ToList<TIFactionState>();
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x0600365B RID: 13915 RVA: 0x0013B111 File Offset: 0x00139311
		public bool hegemonicFederation
		{
			get
			{
				return this.leadNation.democracy < TemplateManager.global.fedLeaderDemocracyScoreToLeaveFederationFreely;
			}
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x0013B12A File Offset: 0x0013932A
		public override bool Initialize()
		{
			this.members = new List<TINationState>();
			return true;
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x0013B138 File Offset: 0x00139338
		public override void PostGlobalGameStateCreateInit_2()
		{
			if (this.lastAttemptToLeaveDarkFederation == null)
			{
				this.lastAttemptToLeaveDarkFederation = new Dictionary<TINationState, TIDateTime>();
			}
			this.SortMembers();
		}

		// Token: 0x0600365E RID: 13918 RVA: 0x0013B153 File Offset: 0x00139353
		public override void PostInitializationInit_4()
		{
			this.SetSpaceProgramValue();
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x0013B15C File Offset: 0x0013935C
		public override void PostAllStartUpInit_5()
		{
			List<TINationState> list = this.members.ToList<TINationState>();
			string displayName = this.displayName;
			foreach (TINationState tinationState in list)
			{
				if (tinationState.federation != this)
				{
					Log.Debug(tinationState.displayName + " is not in " + displayName + ", but it is registered in that federation. Repairing...", Array.Empty<object>());
					this.RemoveNation(null, tinationState, false);
				}
			}
			this.SortMembers();
			this.SetDisplayData();
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x0013B1F8 File Offset: 0x001393F8
		public void SortMembers()
		{
			this.members = (from x in this.members
				orderby x.claims.Count + x.hostileClaims.Count descending, x.GDP descending
				select x).ToList<TINationState>();
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x0013B25E File Offset: 0x0013945E
		public void SetSpaceProgramValue()
		{
			this.spaceProgram = this.members.Any<TINationState>((TINationState x) => x.spaceFlightProgram);
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x0013B290 File Offset: 0x00139490
		public void FoundFederation(TIFactionState actingFaction, List<TINationState> foundingMembers)
		{
			this.members = new List<TINationState>(foundingMembers);
			this.SortMembers();
			this.SetSpaceProgramValue();
			this.members.ForEach(delegate(TINationState x)
			{
				x.SetFederation(actingFaction, this, false, false);
			});
			this.members.ForEach(delegate(TINationState x)
			{
				this.AllyWithFederation(actingFaction, x);
			});
			this.members.SelectMany<TINationState, TIFactionState>((TINationState x) => x.FactionsWithControlPoint).Distinct<TIFactionState>().ToList<TIFactionState>()
				.ForEach(delegate(TIFactionState y)
				{
					y.SetResourceIncomeDataDirty(TIFederationState.federationPooledResources);
				});
			this.SetDisplayData();
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x0013B358 File Offset: 0x00139558
		public bool CanAddNation(TINationState prospectiveNation)
		{
			return prospectiveNation.federation == null && !this.members.Contains(prospectiveNation) && this.memberAllies.Contains(prospectiveNation) && !this.memberEnemies.Contains(prospectiveNation) && prospectiveNation.ExecutivePowerConsolidated && !prospectiveNation.breakaway && this.leadNation.CanImproveRelationsYet(prospectiveNation) && (this.MemberClaims(true).Any<TIRegionState>((TIRegionState x) => x.nation == prospectiveNation) || prospectiveNation.claims.Any<TIRegionState>((TIRegionState x) => this.members.Contains(x.nation))) && this.members.All<TINationState>((TINationState x) => x.allies.Contains(prospectiveNation) || x.CanAlly(prospectiveNation, true));
		}

		// Token: 0x06003664 RID: 13924 RVA: 0x0013B44C File Offset: 0x0013964C
		public void AddNation(TIFactionState actingFaction, TINationState nation, bool startup = false)
		{
			if ((this.CanAddNation(nation) || startup) && !this.members.Contains(nation))
			{
				this.members.Add(nation);
				this.SortMembers();
				this.SetSpaceProgramValue();
				if (nation.federation == null)
				{
					nation.SetFederation(actingFaction, this, startup, false);
				}
				this.AllyWithFederation(actingFaction, nation);
				this.members.SelectMany<TINationState, TIFactionState>((TINationState x) => x.FactionsWithControlPoint).Distinct<TIFactionState>().ToList<TIFactionState>()
					.ForEach(delegate(TIFactionState y)
					{
						y.SetResourceIncomeDataDirty(TIFederationState.federationPooledResources);
					});
				this.SetDisplayData();
			}
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x0013B510 File Offset: 0x00139710
		public void RemoveNation(TIFactionState actingFaction, TINationState nation, bool offerWar)
		{
			if (this.members.Contains(nation))
			{
				this.members.Remove(nation);
				if (nation.federation == this)
				{
					nation.LeaveFederation(actingFaction, nation.extant);
				}
				this.SetSpaceProgramValue();
				nation.FactionsWithControlPoint.ForEach(delegate(TIFactionState x)
				{
					x.SetResourceIncomeDataDirty(TIFederationState.federationPooledResources);
				});
				this.members.SelectMany<TINationState, TIFactionState>((TINationState x) => x.FactionsWithControlPoint).Distinct<TIFactionState>().ToList<TIFactionState>()
					.ForEach(delegate(TIFactionState y)
					{
						y.SetResourceIncomeDataDirty(TIFederationState.federationPooledResources);
					});
				this.SortMembers();
				this.SetDisplayData();
			}
			if (this.members.Count == 1)
			{
				if (this.members[0].federation == this)
				{
					this.members[0].LeaveFederation(actingFaction, false);
				}
				this.members.SelectMany<TINationState, TIFactionState>((TINationState x) => x.FactionsWithControlPoint).Distinct<TIFactionState>().ToList<TIFactionState>()
					.ForEach(delegate(TIFactionState y)
					{
						y.SetResourceIncomeDataDirty(TIFederationState.federationPooledResources);
					});
				this.members.Remove(this.members[0]);
				base.ArchiveState(true);
				GameStateManager.RemoveGameState<TIFederationState>(base.ID, false);
			}
		}

		// Token: 0x06003666 RID: 13926 RVA: 0x0013B6AC File Offset: 0x001398AC
		public void AllyWithFederation(TIFactionState actingFaction, TINationState nation)
		{
			foreach (TINationState tinationState in this.members)
			{
				nation.InitiateAlliance(actingFaction, tinationState);
			}
		}

		// Token: 0x06003667 RID: 13927 RVA: 0x0013B700 File Offset: 0x00139900
		private void SetDisplayData()
		{
			if (this.members.Contains(GameStateManager.AlienNation()))
			{
				TINationState tinationState = GameStateManager.AlienNation();
				this.displayName = tinationState.template.unionDisplayName;
				this.flagResource = tinationState.template.GetUnionFlagResource();
				this.displayNameWithArticle = tinationState.template.unionDisplayNameWithArticle;
				this.displayNameWithArticleCapitalized = Utilities.Capitalize(this.displayNameWithArticle);
				this.adjective = tinationState.template.unionAdjective;
				return;
			}
			foreach (TINationState tinationState2 in this.members)
			{
				if (tinationState2.template.unionTrigger > 0)
				{
					this.displayName = tinationState2.template.unionDisplayName;
					this.flagResource = tinationState2.template.GetUnionFlagResource();
					this.displayNameWithArticle = tinationState2.template.unionDisplayNameWithArticle;
					this.displayNameWithArticleCapitalized = Utilities.Capitalize(this.displayNameWithArticle);
					this.adjective = tinationState2.template.unionAdjective;
					return;
				}
			}
			this.displayName = Loc.T("TINationTemplate.GenericFederationDisplayName", new object[] { this.members[0].nationalAdjective });
			this.displayNameWithArticle = Loc.T("TINationTemplate.GenericFederationDisplayNameWithArticle", new object[] { this.members[0].nationalAdjective });
			this.adjective = Loc.T("TINationTemplate.GenericFederationAdjective", new object[] { this.members[0].nationalAdjective });
			this.flagResource = this.members[0].template.GetUnionFlagResource();
			this.displayNameWithArticleCapitalized = Utilities.Capitalize(this.displayNameWithArticle);
		}

		// Token: 0x06003668 RID: 13928 RVA: 0x0013B8D0 File Offset: 0x00139AD0
		public void RecordAttemptToLeaveDarkFederation(TINationState leavingNation)
		{
			if (this.lastAttemptToLeaveDarkFederation == null)
			{
				this.lastAttemptToLeaveDarkFederation = new Dictionary<TINationState, TIDateTime>();
			}
			if (!this.lastAttemptToLeaveDarkFederation.ContainsKey(leavingNation))
			{
				this.lastAttemptToLeaveDarkFederation.Add(leavingNation, TITimeState.Now());
				return;
			}
			this.lastAttemptToLeaveDarkFederation[leavingNation] = TITimeState.Now();
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x0013B924 File Offset: 0x00139B24
		public bool AttemptedToLeaveDarkFederationSince(TINationState nation, float inTheLastXYears)
		{
			if (this.lastAttemptToLeaveDarkFederation == null)
			{
				this.lastAttemptToLeaveDarkFederation = new Dictionary<TINationState, TIDateTime>();
			}
			return this.lastAttemptToLeaveDarkFederation.ContainsKey(nation) && !(this.lastAttemptToLeaveDarkFederation[nation] == null) && !(this.lastAttemptToLeaveDarkFederation[nation] == null) && TITimeState.Now().DifferenceInJulianYears(this.lastAttemptToLeaveDarkFederation[nation]) <= (double)inTheLastXYears;
		}

		// Token: 0x0600366A RID: 13930 RVA: 0x0013B99C File Offset: 0x00139B9C
		public float MemberPooledResource_Year(TINationState nation, FactionResource resource)
		{
			float num = 0f;
			if (resource != FactionResource.Money)
			{
				if (resource == FactionResource.Boost)
				{
					num = this.members.Sum<TINationState>((TINationState x) => x.currentBoost_year);
				}
			}
			else
			{
				num = this.members.Sum<TINationState>((TINationState x) => x.spaceFunding_year);
			}
			float num2 = (float)this.members.Sum<TINationState>((TINationState x) => x.numControlPoints * x.numControlPoints * x.numControlPoints);
			float num3 = (float)(nation.numControlPoints * nation.numControlPoints * nation.numControlPoints) / num2;
			return num * num3;
		}

		// Token: 0x0600366B RID: 13931 RVA: 0x0013BA58 File Offset: 0x00139C58
		public bool NetTaker(TINationState member, FactionResource resource)
		{
			if (resource != FactionResource.Money)
			{
				return resource == FactionResource.Boost && member.currentBoost_year < this.MemberPooledResource_Year(member, resource);
			}
			return member.spaceFundingIncome_year < this.MemberPooledResource_Year(member, resource);
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x0013BA88 File Offset: 0x00139C88
		public float ECOBonus(TINationState member)
		{
			if (this.members.Contains(member))
			{
				return (float)Mathf.Max(Mathf.RoundToInt((float)Mathd.Pow(this.GDP(member) / 1000000000.0, (double)TemplateManager.global.controlPointCountScaling) / TemplateManager.global.controlPointScalingDivisor), 1);
			}
			return 0f;
		}

		// Token: 0x040023EE RID: 9198
		public string federationName;

		// Token: 0x040023EF RID: 9199
		public string flagResource;

		// Token: 0x040023F0 RID: 9200
		public string displayNameWithArticle;

		// Token: 0x040023F1 RID: 9201
		public string displayNameWithArticleCapitalized;

		// Token: 0x040023F2 RID: 9202
		public string adjective;

		// Token: 0x040023F3 RID: 9203
		public Dictionary<TINationState, TIDateTime> lastAttemptToLeaveDarkFederation;

		// Token: 0x040023F5 RID: 9205
		public static readonly FactionResource[] federationPooledResources = new FactionResource[]
		{
			FactionResource.Money,
			FactionResource.Boost
		};
	}
}
