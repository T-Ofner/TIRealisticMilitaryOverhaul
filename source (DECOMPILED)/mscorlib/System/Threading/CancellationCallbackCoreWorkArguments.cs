using System;

namespace System.Threading
{
	// Token: 0x02000451 RID: 1105
	internal struct CancellationCallbackCoreWorkArguments
	{
		// Token: 0x06003504 RID: 13572 RVA: 0x000C4330 File Offset: 0x000C2530
		public CancellationCallbackCoreWorkArguments(SparselyPopulatedArrayFragment<CancellationCallbackInfo> currArrayFragment, int currArrayIndex)
		{
			this.m_currArrayFragment = currArrayFragment;
			this.m_currArrayIndex = currArrayIndex;
		}

		// Token: 0x04001C40 RID: 7232
		internal SparselyPopulatedArrayFragment<CancellationCallbackInfo> m_currArrayFragment;

		// Token: 0x04001C41 RID: 7233
		internal int m_currArrayIndex;
	}
}
