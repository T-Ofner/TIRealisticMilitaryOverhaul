using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000693 RID: 1683
	public class CouncilorTargetAlienAsset : GameEvent
	{
		// Token: 0x0600288E RID: 10382 RVA: 0x000D9A5D File Offset: 0x000D7C5D
		public CouncilorTargetAlienAsset(TICouncilorState councilor, TIMissionTemplate missionTemplate)
		{
			this.councilor = councilor;
			this.missionTemplate = missionTemplate;
		}

		// Token: 0x04001E8F RID: 7823
		public TICouncilorState councilor;

		// Token: 0x04001E90 RID: 7824
		public TIMissionTemplate missionTemplate;
	}
}
