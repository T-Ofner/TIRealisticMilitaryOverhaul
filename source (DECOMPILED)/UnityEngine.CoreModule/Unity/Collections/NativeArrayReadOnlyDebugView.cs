using System;

namespace Unity.Collections
{
	// Token: 0x02000086 RID: 134
	internal sealed class NativeArrayReadOnlyDebugView<T> where T : struct
	{
		// Token: 0x0600024D RID: 589 RVA: 0x00004AB2 File Offset: 0x00002CB2
		public NativeArrayReadOnlyDebugView(NativeArray<T>.ReadOnly array)
		{
			this.m_Array = array;
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00004AC3 File Offset: 0x00002CC3
		public T[] Items
		{
			get
			{
				return this.m_Array.ToArray();
			}
		}

		// Token: 0x040001DF RID: 479
		private NativeArray<T>.ReadOnly m_Array;
	}
}
