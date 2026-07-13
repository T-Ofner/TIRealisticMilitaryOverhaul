using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005ED RID: 1517
	public class CouncilorMissionUpdated : GameEvent
	{
		// Token: 0x060027E5 RID: 10213 RVA: 0x000D8DA9 File Offset: 0x000D6FA9
		public CouncilorMissionUpdated(TICouncilorState councilor, TIMissionState mission)
		{
			this.councilor = councilor;
			this.mission = mission;
		}

		// Token: 0x04001DA2 RID: 7586
		public TICouncilorState councilor;

		// Token: 0x04001DA3 RID: 7587
		public TIMissionState mission;
	}
}
