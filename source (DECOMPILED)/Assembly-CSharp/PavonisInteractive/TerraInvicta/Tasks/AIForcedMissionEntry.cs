using System;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000929 RID: 2345
	public class AIForcedMissionEntry
	{
		// Token: 0x06005997 RID: 22935 RVA: 0x002933CF File Offset: 0x002915CF
		public AIForcedMissionEntry()
		{
		}

		// Token: 0x06005998 RID: 22936 RVA: 0x002933D7 File Offset: 0x002915D7
		public AIForcedMissionEntry(TICouncilorState councilor, TIGameState target, TIMissionTemplate mission)
		{
			this.councilor = councilor;
			this.target = target;
			this.mission = mission;
		}

		// Token: 0x04004079 RID: 16505
		public TICouncilorState councilor;

		// Token: 0x0400407A RID: 16506
		public TIGameState target;

		// Token: 0x0400407B RID: 16507
		public TIMissionTemplate mission;
	}
}
