using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200014B RID: 331
public class TradeOffer
{
	// Token: 0x06000513 RID: 1299 RVA: 0x0001647B File Offset: 0x0001467B
	public TradeOffer(TIFactionState offeringFaction)
	{
		this.offeringFaction = offeringFaction;
		this.Blank();
	}

	// Token: 0x06000514 RID: 1300 RVA: 0x00016490 File Offset: 0x00014690
	public TradeOffer()
	{
		this.Blank();
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x000164A0 File Offset: 0x000146A0
	public void ModifyOffer(ResourceValue newValue)
	{
		if (this.resourceValues.Any<ResourceValue>((ResourceValue x) => x.resource == newValue.resource))
		{
			this.resourceValues.Single<ResourceValue>((ResourceValue x) => x.resource == newValue.resource).value = newValue.value;
			return;
		}
		this.resourceValues.Add(newValue);
	}

	// Token: 0x06000516 RID: 1302 RVA: 0x0001650F File Offset: 0x0001470F
	public void ModifyOffer(TIProjectTemplate projectTemplate)
	{
		if (this.projects.Contains(projectTemplate))
		{
			this.projects.Remove(projectTemplate);
			return;
		}
		this.projects.Add(projectTemplate);
	}

	// Token: 0x06000517 RID: 1303 RVA: 0x00016539 File Offset: 0x00014739
	public void ModifyOffer(TISectorState habSector)
	{
		if (this.habSectors.Contains(habSector))
		{
			this.habSectors.Remove(habSector);
			return;
		}
		this.habSectors.Add(habSector);
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x00016563 File Offset: 0x00014763
	public void ModifyOffer(TIOrgState org)
	{
		if (this.orgs.Contains(org))
		{
			this.orgs.Remove(org);
			return;
		}
		this.orgs.Add(org);
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x0001658D File Offset: 0x0001478D
	public void ModifyOffer(TIControlPoint controlPoint)
	{
		if (this.controlPoints.Contains(controlPoint))
		{
			this.controlPoints.Remove(controlPoint);
			return;
		}
		this.controlPoints.Add(controlPoint);
	}

	// Token: 0x0600051A RID: 1306 RVA: 0x000165B8 File Offset: 0x000147B8
	public void ToggleAlienIntelOffer()
	{
		if (this.intelData.Any<TIGameState>((TIGameState x) => x.ref_councilor.isAlien))
		{
			List<TIGameState> list = new List<TIGameState>();
			foreach (TIGameState tigameState in this.intelData)
			{
				if (tigameState.ref_councilor.isAlien)
				{
					list.Add(tigameState);
				}
			}
			using (List<TIGameState>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIGameState tigameState2 = enumerator.Current;
					this.intelData.Remove(tigameState2);
				}
				return;
			}
		}
		List<TICouncilorState> list2 = this.offeringFaction.EnemyCouncilorsIHaveIntelOn(GameStateManager.AlienFaction(), false);
		if (list2.Count > 0)
		{
			this.intelData.AddRange(list2);
		}
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x000166BC File Offset: 0x000148BC
	public void ToggleHumanCouncilorsIntelOffer()
	{
		if (this.intelData.Any<TIGameState>((TIGameState x) => x.ref_councilor.isHuman))
		{
			List<TIGameState> list = new List<TIGameState>();
			foreach (TIGameState tigameState in this.intelData)
			{
				if (tigameState.ref_councilor.isHuman)
				{
					list.Add(tigameState);
				}
			}
			using (List<TIGameState>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIGameState tigameState2 = enumerator.Current;
					this.intelData.Remove(tigameState2);
				}
				return;
			}
		}
		List<TICouncilorState> list2 = this.offeringFaction.EnemyCouncilorsIHaveIntelOn(null, true);
		if (list2.Count > 0)
		{
			this.intelData.AddRange(list2);
		}
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x000167BC File Offset: 0x000149BC
	public void ToggleProspectorData()
	{
		if (this.intelData.Any<TIGameState>((TIGameState x) => x.isSpaceBodyState))
		{
			List<TIGameState> list = new List<TIGameState>();
			foreach (TIGameState tigameState in this.intelData)
			{
				if (tigameState.ref_spaceBody == tigameState)
				{
					list.Add(tigameState);
				}
			}
			using (List<TIGameState>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIGameState tigameState2 = enumerator.Current;
					this.intelData.Remove(tigameState2);
				}
				return;
			}
		}
		List<TISpaceBodyState> list2 = this.offeringFaction.ProspectedSpaceBodies();
		if (list2.Count > 0)
		{
			this.intelData.AddRange(list2);
		}
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x0600051D RID: 1309 RVA: 0x000168BC File Offset: 0x00014ABC
	public IEnumerable<FactionResource> ResourcesOffered
	{
		get
		{
			return this.resourceValues.Select<ResourceValue, FactionResource>((ResourceValue x) => x.resource).Distinct<FactionResource>();
		}
	}

	// Token: 0x0600051E RID: 1310 RVA: 0x000168F0 File Offset: 0x00014AF0
	public float GetResourceQuantityOffered(FactionResource resource)
	{
		TIFactionState tifactionState = this.offeringFaction;
		return this.resourceValues.Where<ResourceValue>((ResourceValue x) => x.resource == resource).Sum<ResourceValue>((ResourceValue x) => x.value);
	}

	// Token: 0x0600051F RID: 1311 RVA: 0x0001694C File Offset: 0x00014B4C
	public TradeOffer MergeWith(TradeOffer otherOffer)
	{
		TradeOffer tradeOffer = new TradeOffer();
		tradeOffer.offeringFaction = this.offeringFaction;
		tradeOffer.resourceValues = (from x in this.resourceValues.Concat<ResourceValue>(otherOffer.resourceValues)
			group x by x.resource into x
			select new ResourceValue(x.Key, x.Sum<ResourceValue>((ResourceValue y) => y.value))).ToList<ResourceValue>();
		tradeOffer.projects = this.projects.Union<TIProjectTemplate>(otherOffer.projects).ToList<TIProjectTemplate>();
		tradeOffer.habSectors = this.habSectors.Union<TISectorState>(otherOffer.habSectors).ToList<TISectorState>();
		tradeOffer.habs = this.habs.Union<TIHabState>(otherOffer.habs).ToList<TIHabState>();
		tradeOffer.controlPoints = this.controlPoints.Union<TIControlPoint>(otherOffer.controlPoints).ToList<TIControlPoint>();
		tradeOffer.orgs = this.orgs.Union<TIOrgState>(otherOffer.orgs).ToList<TIOrgState>();
		tradeOffer.intelData = this.intelData.Union<TIGameState>(otherOffer.intelData).ToList<TIGameState>();
		tradeOffer.treatyType = ((this.treatyType != TradeOffer.TreatyType.None) ? this.treatyType : otherOffer.treatyType);
		tradeOffer.intelExchange = this.intelExchange || otherOffer.intelExchange;
		return tradeOffer;
	}

	// Token: 0x06000520 RID: 1312 RVA: 0x00016AAC File Offset: 0x00014CAC
	public void BecomeCopyOf(TradeOffer offer)
	{
		this.offeringFaction = offer.offeringFaction;
		this.resourceValues = offer.resourceValues.ToList<ResourceValue>();
		this.projects = offer.projects.ToList<TIProjectTemplate>();
		this.habSectors = offer.habSectors.ToList<TISectorState>();
		this.habs = offer.habs.ToList<TIHabState>();
		this.controlPoints = offer.controlPoints.ToList<TIControlPoint>();
		this.orgs = offer.orgs.ToList<TIOrgState>();
		this.intelData = offer.intelData.ToList<TIGameState>();
		this.treatyType = offer.treatyType;
		this.intelExchange = offer.intelExchange;
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x00016B54 File Offset: 0x00014D54
	public TradeOffer Copy()
	{
		TradeOffer tradeOffer = new TradeOffer();
		tradeOffer.BecomeCopyOf(this);
		return tradeOffer;
	}

	// Token: 0x06000522 RID: 1314 RVA: 0x00016B64 File Offset: 0x00014D64
	public void Blank()
	{
		this.resourceValues = new List<ResourceValue>();
		this.orgs = new List<TIOrgState>();
		this.controlPoints = new List<TIControlPoint>();
		this.habSectors = new List<TISectorState>();
		this.habs = new List<TIHabState>();
		this.projects = new List<TIProjectTemplate>();
		this.intelData = new List<TIGameState>();
		this.treatyType = TradeOffer.TreatyType.None;
	}

	// Token: 0x04000245 RID: 581
	public TIFactionState offeringFaction;

	// Token: 0x04000246 RID: 582
	public List<ResourceValue> resourceValues;

	// Token: 0x04000247 RID: 583
	public List<TIProjectTemplate> projects;

	// Token: 0x04000248 RID: 584
	public List<TISectorState> habSectors;

	// Token: 0x04000249 RID: 585
	public List<TIHabState> habs;

	// Token: 0x0400024A RID: 586
	public List<TIControlPoint> controlPoints;

	// Token: 0x0400024B RID: 587
	public List<TIOrgState> orgs;

	// Token: 0x0400024C RID: 588
	public List<TIGameState> intelData;

	// Token: 0x0400024D RID: 589
	public TradeOffer.TreatyType treatyType;

	// Token: 0x0400024E RID: 590
	public bool intelExchange;

	// Token: 0x02000ADF RID: 2783
	public enum TreatyType
	{
		// Token: 0x0400484D RID: 18509
		None,
		// Token: 0x0400484E RID: 18510
		Truce,
		// Token: 0x0400484F RID: 18511
		NAP,
		// Token: 0x04004850 RID: 18512
		Intel
	}

	// Token: 0x02000AE0 RID: 2784
	public struct TradeAgreement
	{
		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x0600660F RID: 26127 RVA: 0x002F3FF9 File Offset: 0x002F21F9
		public IEnumerable<TIFactionState> Factions
		{
			get
			{
				return Enumerable.Empty<TIFactionState>().Append(this.OfferA.offeringFaction).Append(this.OfferB.offeringFaction);
			}
		}

		// Token: 0x06006610 RID: 26128 RVA: 0x002F4020 File Offset: 0x002F2220
		public TradeOffer GetOffer(TIFactionState faction)
		{
			if (this.OfferA.offeringFaction == faction)
			{
				return this.OfferA;
			}
			if (this.OfferB.offeringFaction == faction)
			{
				return this.OfferB;
			}
			throw new Exception("Faction is not a part of this TradeAgreement");
		}

		// Token: 0x06006611 RID: 26129 RVA: 0x002F4060 File Offset: 0x002F2260
		public TradeOffer GetOtherPartysOffer(TIFactionState faction)
		{
			if (this.OfferA.offeringFaction == faction)
			{
				return this.OfferB;
			}
			if (this.OfferB.offeringFaction == faction)
			{
				return this.OfferA;
			}
			throw new Exception("Faction is not a part of this TradeAgreement");
		}

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x06006612 RID: 26130 RVA: 0x002F40A0 File Offset: 0x002F22A0
		public IEnumerable<FactionResource> ResourcesTraded
		{
			get
			{
				return this.OfferA.ResourcesOffered.Union<FactionResource>(this.OfferB.ResourcesOffered);
			}
		}

		// Token: 0x06006613 RID: 26131 RVA: 0x002F40C0 File Offset: 0x002F22C0
		public float GetResourceQuantityReceived(TIFactionState faction, FactionResource resource)
		{
			float resourceQuantityOffered = this.GetOffer(faction).GetResourceQuantityOffered(resource);
			return this.GetOtherPartysOffer(faction).GetResourceQuantityOffered(resource) - resourceQuantityOffered;
		}

		// Token: 0x06006614 RID: 26132 RVA: 0x002F40EC File Offset: 0x002F22EC
		public static implicit operator TradeOffer.TradeAgreement([TupleElementNames(new string[] { "A", "B" })] ValueTuple<TradeOffer, TradeOffer> offers)
		{
			return new TradeOffer.TradeAgreement
			{
				OfferA = offers.Item1,
				OfferB = offers.Item2
			};
		}

		// Token: 0x04004851 RID: 18513
		public TradeOffer OfferA;

		// Token: 0x04004852 RID: 18514
		public TradeOffer OfferB;
	}
}
