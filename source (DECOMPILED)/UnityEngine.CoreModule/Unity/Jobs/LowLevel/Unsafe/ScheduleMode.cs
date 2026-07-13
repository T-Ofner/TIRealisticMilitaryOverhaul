using System;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x0200005C RID: 92
	public enum ScheduleMode
	{
		// Token: 0x0400014E RID: 334
		Run,
		// Token: 0x0400014F RID: 335
		[Obsolete("Batched is obsolete, use Parallel or Single depending on job type. (UnityUpgradable) -> Parallel", false)]
		Batched,
		// Token: 0x04000150 RID: 336
		Parallel = 1,
		// Token: 0x04000151 RID: 337
		Single
	}
}
