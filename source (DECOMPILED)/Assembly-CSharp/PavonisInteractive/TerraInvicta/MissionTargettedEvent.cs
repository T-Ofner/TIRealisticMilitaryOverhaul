using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200066F RID: 1647
	public class MissionTargettedEvent : GameEvent
	{
		// Token: 0x0600286A RID: 10346 RVA: 0x000D980F File Offset: 0x000D7A0F
		public MissionTargettedEvent(TIGameState target, TICouncilorState councilor, TIMissionTemplate mission)
		{
			this.target = target;
			this.councilor = councilor;
			this.mission = mission;
		}

		// Token: 0x04001E64 RID: 7780
		public TIGameState target;

		// Token: 0x04001E65 RID: 7781
		public TIMissionTemplate mission;

		// Token: 0x04001E66 RID: 7782
		public TICouncilorState councilor;
	}
}
