using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000689 RID: 1673
	public class TargetOpenControlPoint : GameEvent
	{
		// Token: 0x06002884 RID: 10372 RVA: 0x000D999C File Offset: 0x000D7B9C
		public TargetOpenControlPoint(TICouncilorState councilor, TIMissionTemplate missionTemplate, IList<TIGameState> validTargets)
		{
			this.councilor = councilor;
			this.missionTemplate = missionTemplate;
			this.validTargets = validTargets;
		}

		// Token: 0x04001E7F RID: 7807
		public TICouncilorState councilor;

		// Token: 0x04001E80 RID: 7808
		public TIMissionTemplate missionTemplate;

		// Token: 0x04001E81 RID: 7809
		public IList<TIGameState> validTargets;
	}
}
