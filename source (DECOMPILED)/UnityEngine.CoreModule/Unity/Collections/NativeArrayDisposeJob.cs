using System;
using Unity.Jobs;

namespace Unity.Collections
{
	// Token: 0x02000084 RID: 132
	internal struct NativeArrayDisposeJob : IJob
	{
		// Token: 0x0600024A RID: 586 RVA: 0x00004A85 File Offset: 0x00002C85
		public void Execute()
		{
			this.Data.Dispose();
		}

		// Token: 0x040001DD RID: 477
		internal NativeArrayDispose Data;
	}
}
