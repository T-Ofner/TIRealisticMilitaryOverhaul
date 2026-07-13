using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200088E RID: 2190
	public class RegionListItem_Data
	{
		// Token: 0x0600528D RID: 21133 RVA: 0x002491CC File Offset: 0x002473CC
		public void SetRegionData(TIRegionState region, bool isClaim, bool isHostileClaim_Perm, bool isHostileClaim_Temp, TINationState viewingNation)
		{
			this.regionState = region;
			this.claim = isClaim;
			this.hostileClaim_perm = isHostileClaim_Perm;
			this.hostileClaim_temp = isHostileClaim_Temp;
			this.viewingNation = viewingNation;
			this.regionNameString = new StringBuilder(region.displayName).Append("  ").Append(region.IconString(GameControl.control.activePlayer)).ToString();
			this.claimsOnRegion = (from x in region.NationsWithClaim(false, true, this.claim, false)
				orderby x.regions.Contains(region)
				select x).ToList<TINationState>();
			if (GameControl.control.activePlayer.permanentAlly(GameStateManager.AlienFaction()))
			{
				if (GameControl.control.activePlayer.councilors.Any<TICouncilorState>((TICouncilorState x) => x.GetPossibleMissionList(false, false, false, null, false).Contains(TIFactionState.abductionsMission)) && region.abductions > 0)
				{
					this.abductionsEnabled = true;
					this.abductionsText = ((region.abductions >= TemplateManager.global.minAbductionsinRegionForFacility) ? TIUtilities.GreenLine(region.abductions.ToString("N0")) : TIUtilities.RedLine(region.abductions.ToString("N0")));
					return;
				}
			}
			this.abductionsEnabled = false;
		}

		// Token: 0x04003777 RID: 14199
		public TINationState viewingNation;

		// Token: 0x04003778 RID: 14200
		public bool showInList;

		// Token: 0x04003779 RID: 14201
		public TIRegionState regionState;

		// Token: 0x0400377A RID: 14202
		public bool claim;

		// Token: 0x0400377B RID: 14203
		public bool hostileClaim_perm;

		// Token: 0x0400377C RID: 14204
		public bool hostileClaim_temp;

		// Token: 0x0400377D RID: 14205
		public List<TINationState> claimsOnRegion = new List<TINationState>();

		// Token: 0x0400377E RID: 14206
		public bool abductionsEnabled;

		// Token: 0x0400377F RID: 14207
		public string abductionsText;

		// Token: 0x04003780 RID: 14208
		public string regionNameString;
	}
}
