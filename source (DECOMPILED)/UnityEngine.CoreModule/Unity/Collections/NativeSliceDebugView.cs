using System;

namespace Unity.Collections
{
	// Token: 0x0200008A RID: 138
	internal sealed class NativeSliceDebugView<T> where T : struct
	{
		// Token: 0x06000277 RID: 631 RVA: 0x00005015 File Offset: 0x00003215
		public NativeSliceDebugView(NativeSlice<T> array)
		{
			this.m_Array = array;
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00005028 File Offset: 0x00003228
		public T[] Items
		{
			get
			{
				return this.m_Array.ToArray();
			}
		}

		// Token: 0x040001E5 RID: 485
		private NativeSlice<T> m_Array;
	}
}
