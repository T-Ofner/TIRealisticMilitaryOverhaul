using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000694 RID: 1684
	public class CouncilorTargetAlienActivity : GameEvent
	{
		// Token: 0x0600288F RID: 10383 RVA: 0x000D9A73 File Offset: 0x000D7C73
		public CouncilorTargetAlienActivity(TICouncilorState councilor, TIMissionTemplate missionTemplate)
		{
			this.councilor = councilor;
			this.missionTemplate = missionTemplate;
		}

		// Token: 0x04001E91 RID: 7825
		public TICouncilorState councilor;

		// Token: 0x04001E92 RID: 7826
		public TIMissionTemplate missionTemplate;
	}
}
