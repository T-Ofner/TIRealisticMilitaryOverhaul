using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200068B RID: 1675
	public class TargetCouncilors : GameEvent
	{
		// Token: 0x06002886 RID: 10374 RVA: 0x000D99C1 File Offset: 0x000D7BC1
		public TargetCouncilors(TICouncilorState councilor, TIMissionTemplate missionTemplate)
		{
			this.councilor = councilor;
			this.missionTemplate = missionTemplate;
		}

		// Token: 0x04001E82 RID: 7810
		public TICouncilorState councilor;

		// Token: 0x04001E83 RID: 7811
		public TIMissionTemplate missionTemplate;
	}
}
