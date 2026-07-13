using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200069A RID: 1690
	public class TargetRegions : GameEvent
	{
		// Token: 0x06002895 RID: 10389 RVA: 0x000D9AB8 File Offset: 0x000D7CB8
		public TargetRegions(TICouncilorState councilor, TIMissionTemplate missionTemplate)
		{
			this.councilor = councilor;
			this.missionTemplate = missionTemplate;
		}

		// Token: 0x04001E94 RID: 7828
		public TICouncilorState councilor;

		// Token: 0x04001E95 RID: 7829
		public TIMissionTemplate missionTemplate;
	}
}
