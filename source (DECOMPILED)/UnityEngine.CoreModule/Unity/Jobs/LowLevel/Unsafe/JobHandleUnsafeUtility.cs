using System;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x02000059 RID: 89
	public static class JobHandleUnsafeUtility
	{
		// Token: 0x06000157 RID: 343 RVA: 0x0000357C File Offset: 0x0000177C
		public unsafe static JobHandle CombineDependencies(JobHandle* jobs, int count)
		{
			return JobHandle.CombineDependenciesInternalPtr((void*)jobs, count);
		}
	}
}
