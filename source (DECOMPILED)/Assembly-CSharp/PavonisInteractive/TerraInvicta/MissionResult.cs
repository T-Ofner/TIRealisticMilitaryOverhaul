using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000759 RID: 1881
	public struct MissionResult
	{
		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060034BE RID: 13502 RVA: 0x0012D170 File Offset: 0x0012B370
		public bool Success
		{
			get
			{
				return this.missionOutcome == TIMissionOutcome.CriticalSuccess || this.missionOutcome == TIMissionOutcome.Success;
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060034BF RID: 13503 RVA: 0x0012D186 File Offset: 0x0012B386
		public bool Failed
		{
			get
			{
				return this.missionOutcome == TIMissionOutcome.Failure || this.missionOutcome == TIMissionOutcome.CriticalFailure;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060034C0 RID: 13504 RVA: 0x0012D19C File Offset: 0x0012B39C
		public bool NotAttempted
		{
			get
			{
				return this.missionOutcome == TIMissionOutcome.Aborted || this.missionOutcome == TIMissionOutcome.None;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060034C1 RID: 13505 RVA: 0x0012D1B2 File Offset: 0x0012B3B2
		public bool Attempted
		{
			get
			{
				return !this.NotAttempted;
			}
		}

		// Token: 0x0400234B RID: 9035
		public TICouncilorState councilor;

		// Token: 0x0400234C RID: 9036
		public TIMissionTemplate missionTemplate;

		// Token: 0x0400234D RID: 9037
		public TIGameState target;

		// Token: 0x0400234E RID: 9038
		public float successChance;

		// Token: 0x0400234F RID: 9039
		public TIMissionOutcome missionOutcome;

		// Token: 0x04002350 RID: 9040
		public float roll;

		// Token: 0x04002351 RID: 9041
		public string valueChange;

		// Token: 0x04002352 RID: 9042
		public float noiseModifier;
	}
}
