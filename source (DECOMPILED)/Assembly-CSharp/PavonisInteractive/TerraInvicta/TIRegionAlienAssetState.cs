using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000767 RID: 1895
	public abstract class TIRegionAlienAssetState : TIRegionAlienEntityState
	{
		// Token: 0x06003977 RID: 14711
		public abstract string ResolveAssault(TIGameState assaultingState, TIFactionState assaultingFaction, TIMissionOutcome outcome);

		// Token: 0x06003978 RID: 14712
		public abstract List<CampaignMilestone> CampaignMilestonesGrantedOnCapture(TIFactionState capturingFaction, TIMissionOutcome outcome);

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06003979 RID: 14713 RVA: 0x0015358E File Offset: 0x0015178E
		public override bool isRegionAlienAsset
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x0600397A RID: 14714 RVA: 0x00153591 File Offset: 0x00151791
		public override TIRegionAlienAssetState ref_regionAlienAsset
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600397B RID: 14715
		public abstract float GetArmyAssaultDefenseScore();

		// Token: 0x0600397C RID: 14716 RVA: 0x00153594 File Offset: 0x00151794
		public virtual string GetDestroyedIllustrationPath()
		{
			return "illustrations/Mission_AssaultAlienAsset";
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x0015359B File Offset: 0x0015179B
		public bool UnderArmyAssault()
		{
			return base.region.armies.Any<TIArmyState>((TIArmyState x) => x.CurrentOperations().Count > 0 && x.CurrentOperations()[0].target == this && x.CurrentOperations()[0].operation is AssaultAlienAssetOperation);
		}
	}
}
