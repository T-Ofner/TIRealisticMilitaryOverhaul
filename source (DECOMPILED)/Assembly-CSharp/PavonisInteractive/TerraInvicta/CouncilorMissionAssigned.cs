using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005EE RID: 1518
	public class CouncilorMissionAssigned : GameEvent
	{
		// Token: 0x060027E6 RID: 10214 RVA: 0x000D8DBF File Offset: 0x000D6FBF
		public CouncilorMissionAssigned(TICouncilorState councilor, TIMissionState mission)
		{
			this.councilor = councilor;
			this.mission = mission;
		}

		// Token: 0x04001DA4 RID: 7588
		public TICouncilorState councilor;

		// Token: 0x04001DA5 RID: 7589
		public TIMissionState mission;
	}
}
