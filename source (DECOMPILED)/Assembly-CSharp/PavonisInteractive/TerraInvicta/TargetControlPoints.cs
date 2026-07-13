using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000687 RID: 1671
	public class TargetControlPoints : GameEvent
	{
		// Token: 0x06002882 RID: 10370 RVA: 0x000D9977 File Offset: 0x000D7B77
		public TargetControlPoints(TICouncilorState councilor, TIMissionTemplate missionTemplate, IList<TIGameState> validTargets)
		{
			this.councilor = councilor;
			this.missionTemplate = missionTemplate;
			this.validTargets = validTargets;
		}

		// Token: 0x04001E7C RID: 7804
		public TICouncilorState councilor;

		// Token: 0x04001E7D RID: 7805
		public TIMissionTemplate missionTemplate;

		// Token: 0x04001E7E RID: 7806
		public IList<TIGameState> validTargets;
	}
}
