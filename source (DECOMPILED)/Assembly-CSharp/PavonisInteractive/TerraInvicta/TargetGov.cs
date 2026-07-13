using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000684 RID: 1668
	public class TargetGov : GameEvent
	{
		// Token: 0x0600287F RID: 10367 RVA: 0x000D9943 File Offset: 0x000D7B43
		public TargetGov(TICouncilorState councilor, TIMissionTemplate missionTemplate)
		{
			this.councilor = councilor;
			this.missionTemplate = missionTemplate;
		}

		// Token: 0x04001E78 RID: 7800
		public TIMissionTemplate missionTemplate;

		// Token: 0x04001E79 RID: 7801
		public TICouncilorState councilor;
	}
}
