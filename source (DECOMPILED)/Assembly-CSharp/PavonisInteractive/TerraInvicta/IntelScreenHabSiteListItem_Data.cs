using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000874 RID: 2164
	public class IntelScreenHabSiteListItem_Data
	{
		// Token: 0x060050C2 RID: 20674 RVA: 0x00233F5C File Offset: 0x0023215C
		public void SetData(TIHabSiteState habSite)
		{
			this.habSiteState = habSite;
			this.habsiteName = this.habSiteState.displayName;
			this.spaceBodyName = this.habSiteState.ref_spaceBody.displayName;
			this.siteDescription = this.habSiteState.miningProfile.description;
			this.orbitValue = habSite.parentBody.semiMajorAxis_AU;
			TIHabState hab = this.habSiteState.hab;
			this.habNameSortString = ((hab != null) ? hab.displayName : null) ?? "";
			if (habSite.parentBody.isaMoon)
			{
				this.orbitValue = habSite.parentBody.semiMajorAxis_AU + habSite.parentBody.barycenter.semiMajorAxis_AU;
			}
			if (habSite.ref_spaceBody.barycenter.isEarth || habSite.ref_spaceBody.isEarth)
			{
				this.hasLaunchWindow = false;
				return;
			}
			this.hasLaunchWindow = true;
			double num;
			TIDateTime nextHohmannLaunchWindowDate = TINaturalSpaceObjectState.GetNextHohmannLaunchWindowDate(this.controller.activePlayer, GameStateManager.Earth(), habSite.ref_spaceBody, TITimeState.Now(), out num);
			bool flag;
			double hohmannTimePenaltyFraction = TISpaceObjectState.GetHohmannTimePenaltyFraction(this.controller.activePlayer, nextHohmannLaunchWindowDate, num, out flag);
			this.launchWindowCloserToPrior = flag;
			this.launchWindowPenalty = hohmannTimePenaltyFraction.ToPercent("P0");
			this.launchWindowSort = hohmannTimePenaltyFraction * (double)(flag ? (-1) : 1);
		}

		// Token: 0x040034BD RID: 13501
		public bool showInList;

		// Token: 0x040034BE RID: 13502
		public IntelScreenController controller;

		// Token: 0x040034BF RID: 13503
		public TIHabSiteState habSiteState;

		// Token: 0x040034C0 RID: 13504
		public string habsiteName;

		// Token: 0x040034C1 RID: 13505
		public string spaceBodyName;

		// Token: 0x040034C2 RID: 13506
		public string siteDescription;

		// Token: 0x040034C3 RID: 13507
		public double orbitValue;

		// Token: 0x040034C4 RID: 13508
		public string habNameSortString;

		// Token: 0x040034C5 RID: 13509
		public string launchWindowPenalty;

		// Token: 0x040034C6 RID: 13510
		public double launchWindowSort;

		// Token: 0x040034C7 RID: 13511
		public bool launchWindowCloserToPrior;

		// Token: 0x040034C8 RID: 13512
		public bool hasLaunchWindow;
	}
}
