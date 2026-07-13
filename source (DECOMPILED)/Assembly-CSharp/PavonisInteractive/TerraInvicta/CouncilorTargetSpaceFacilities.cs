using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000690 RID: 1680
	public class CouncilorTargetSpaceFacilities : GameEvent
	{
		// Token: 0x0600288B RID: 10379 RVA: 0x000D9A1B File Offset: 0x000D7C1B
		public CouncilorTargetSpaceFacilities(TICouncilorState councilor, TIMissionTemplate missionTemplate)
		{
			this.councilor = councilor;
			this.missionTemplate = missionTemplate;
		}

		// Token: 0x04001E89 RID: 7817
		public TICouncilorState councilor;

		// Token: 0x04001E8A RID: 7818
		public TIMissionTemplate missionTemplate;
	}
}
