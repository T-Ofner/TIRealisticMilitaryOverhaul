using System;

namespace Unity.Collections
{
	// Token: 0x02000085 RID: 133
	internal sealed class NativeArrayDebugView<T> where T : struct
	{
		// Token: 0x0600024B RID: 587 RVA: 0x00004A94 File Offset: 0x00002C94
		public NativeArrayDebugView(NativeArray<T> array)
		{
			this.m_Array = array;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00004AA5 File Offset: 0x00002CA5
		public T[] Items
		{
			get
			{
				return this.m_Array.ToArray();
			}
		}

		// Token: 0x040001DE RID: 478
		private NativeArray<T> m_Array;
	}
}
