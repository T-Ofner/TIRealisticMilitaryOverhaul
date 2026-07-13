using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200087A RID: 2170
	public class IntelScreenSpacebodyListItem_Data
	{
		// Token: 0x0600511C RID: 20764 RVA: 0x00239AC8 File Offset: 0x00237CC8
		public void SetData(TISpaceBodyState spaceBody)
		{
			this.spacebodyState = spaceBody;
			this.sizeValue = spaceBody.dimensionX_km;
			this.orbitValue = spaceBody.semiMajorAxis_km;
			this.orbitSortWeight = this.spacebodyState.semiMajorAxis_AU;
			if (spaceBody.isaMoon)
			{
				this.orbitSortWeight = spaceBody.semiMajorAxis_AU + spaceBody.barycenter.semiMajorAxis_AU;
			}
			this.DescSortWeight = this.orbitSortWeight;
			if (spaceBody.objectType == SpaceObjectType.Asteroid || spaceBody.objectType == SpaceObjectType.Comet)
			{
				this.DescSortWeight *= 1000.0;
			}
			if (spaceBody.habSites.Length != 0)
			{
				bool flag = GameControl.control.activePlayer.Prospected(spaceBody);
				this.sumWater = spaceBody.GetSiteProfileRating(FactionResource.Water, flag);
				this.sumVolatiles = spaceBody.GetSiteProfileRating(FactionResource.Volatiles, flag);
				this.sumMetals = spaceBody.GetSiteProfileRating(FactionResource.Metals, flag);
				this.sumNobles = spaceBody.GetSiteProfileRating(FactionResource.NobleMetals, flag);
				this.sumFissiles = spaceBody.GetSiteProfileRating(FactionResource.Fissiles, flag);
			}
			this.sumSolar = TIHabModuleState.NaturalSolarPowerMultiplier(spaceBody.orbits.MaxBy<TIOrbitState, float>((TIOrbitState x) => x.solarMultiplier));
			if (spaceBody.barycenter.isEarth || spaceBody.isEarth)
			{
				this.hasLaunchWindow = false;
				return;
			}
			this.hasLaunchWindow = true;
			double num;
			TIDateTime nextHohmannLaunchWindowDate = TINaturalSpaceObjectState.GetNextHohmannLaunchWindowDate(this.controller.activePlayer, GameStateManager.Earth(), spaceBody, TITimeState.Now(), out num);
			bool flag2;
			double hohmannTimePenaltyFraction = TISpaceObjectState.GetHohmannTimePenaltyFraction(this.controller.activePlayer, nextHohmannLaunchWindowDate, num, out flag2);
			this.launchWindowCloserToPrior = flag2;
			this.launchWindowPenalty = hohmannTimePenaltyFraction.ToPercent("P0");
			this.launchWindowSort = hohmannTimePenaltyFraction * (double)(flag2 ? (-1) : 1);
		}

		// Token: 0x0600511D RID: 20765 RVA: 0x00239C74 File Offset: 0x00237E74
		public bool HasFactionHab(TIFactionState faction)
		{
			if (this.spacebodyState.habs.Count == 0)
			{
				return false;
			}
			using (List<TIHabState>.Enumerator enumerator = this.spacebodyState.habs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.faction.Equals(faction))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600511E RID: 20766 RVA: 0x00239CEC File Offset: 0x00237EEC
		public bool HasHumanHab()
		{
			if (this.spacebodyState.habs.Count == 0)
			{
				return false;
			}
			using (List<TIHabState>.Enumerator enumerator = this.spacebodyState.habs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.IsAlien())
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600511F RID: 20767 RVA: 0x00239D60 File Offset: 0x00237F60
		public bool HasHab()
		{
			return this.spacebodyState.habs.Count > 0;
		}

		// Token: 0x04003586 RID: 13702
		public bool showInList;

		// Token: 0x04003587 RID: 13703
		public IntelScreenController controller;

		// Token: 0x04003588 RID: 13704
		public TISpaceBodyState spacebodyState;

		// Token: 0x04003589 RID: 13705
		public double orbitSortWeight;

		// Token: 0x0400358A RID: 13706
		public double DescSortWeight;

		// Token: 0x0400358B RID: 13707
		public double orbitValue;

		// Token: 0x0400358C RID: 13708
		public double sizeValue;

		// Token: 0x0400358D RID: 13709
		public SiteProfileRating sumWater;

		// Token: 0x0400358E RID: 13710
		public SiteProfileRating sumVolatiles;

		// Token: 0x0400358F RID: 13711
		public SiteProfileRating sumMetals;

		// Token: 0x04003590 RID: 13712
		public SiteProfileRating sumNobles;

		// Token: 0x04003591 RID: 13713
		public SiteProfileRating sumFissiles;

		// Token: 0x04003592 RID: 13714
		public float sumSolar;

		// Token: 0x04003593 RID: 13715
		public bool prospectedRecorded;

		// Token: 0x04003594 RID: 13716
		public string launchWindowPenalty;

		// Token: 0x04003595 RID: 13717
		public double launchWindowSort;

		// Token: 0x04003596 RID: 13718
		public bool launchWindowCloserToPrior;

		// Token: 0x04003597 RID: 13719
		public bool hasLaunchWindow;
	}
}
