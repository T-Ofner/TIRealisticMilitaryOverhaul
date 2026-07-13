using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200068D RID: 1677
	public class TargetOrgs : GameEvent
	{
		// Token: 0x06002888 RID: 10376 RVA: 0x000D99DF File Offset: 0x000D7BDF
		public TargetOrgs(TICouncilorState councilor, TIMissionTemplate missionTemplate, IList<TIGameState> validTargets, TIOrgState starterTarget)
		{
			this.councilor = councilor;
			this.missionTemplate = missionTemplate;
			this.validTargets = validTargets;
			this.starterTarget = starterTarget;
		}

		// Token: 0x04001E84 RID: 7812
		public TICouncilorState councilor;

		// Token: 0x04001E85 RID: 7813
		public TIMissionTemplate missionTemplate;

		// Token: 0x04001E86 RID: 7814
		public IList<TIGameState> validTargets;

		// Token: 0x04001E87 RID: 7815
		public TIOrgState starterTarget;
	}
}
