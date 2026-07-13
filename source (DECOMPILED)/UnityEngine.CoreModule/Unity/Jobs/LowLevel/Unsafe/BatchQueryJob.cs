using System;
using Unity.Collections;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x02000057 RID: 87
	public struct BatchQueryJob<CommandT, ResultT> where CommandT : struct where ResultT : struct
	{
		// Token: 0x06000155 RID: 341 RVA: 0x00003526 File Offset: 0x00001726
		public BatchQueryJob(NativeArray<CommandT> commands, NativeArray<ResultT> results)
		{
			this.commands = commands;
			this.results = results;
		}

		// Token: 0x04000143 RID: 323
		[ReadOnly]
		internal NativeArray<CommandT> commands;

		// Token: 0x04000144 RID: 324
		internal NativeArray<ResultT> results;
	}
}
