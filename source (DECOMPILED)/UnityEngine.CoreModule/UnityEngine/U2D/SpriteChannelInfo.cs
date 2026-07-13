using System;
using UnityEngine.Bindings;

namespace UnityEngine.U2D
{
	// Token: 0x0200024D RID: 589
	[VisibleToOtherModules]
	internal struct SpriteChannelInfo
	{
		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x00028AD4 File Offset: 0x00026CD4
		// (set) Token: 0x06001952 RID: 6482 RVA: 0x00028AF1 File Offset: 0x00026CF1
		public unsafe void* buffer
		{
			get
			{
				return (void*)this.m_Buffer;
			}
			set
			{
				this.m_Buffer = (IntPtr)value;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x00028B00 File Offset: 0x00026D00
		// (set) Token: 0x06001954 RID: 6484 RVA: 0x00028B18 File Offset: 0x00026D18
		public int count
		{
			get
			{
				return this.m_Count;
			}
			set
			{
				this.m_Count = value;
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06001955 RID: 6485 RVA: 0x00028B24 File Offset: 0x00026D24
		// (set) Token: 0x06001956 RID: 6486 RVA: 0x00028B3C File Offset: 0x00026D3C
		public int offset
		{
			get
			{
				return this.m_Offset;
			}
			set
			{
				this.m_Offset = value;
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06001957 RID: 6487 RVA: 0x00028B48 File Offset: 0x00026D48
		// (set) Token: 0x06001958 RID: 6488 RVA: 0x00028B60 File Offset: 0x00026D60
		public int stride
		{
			get
			{
				return this.m_Stride;
			}
			set
			{
				this.m_Stride = value;
			}
		}

		// Token: 0x0400084C RID: 2124
		[NativeName("buffer")]
		private IntPtr m_Buffer;

		// Token: 0x0400084D RID: 2125
		[NativeName("count")]
		private int m_Count;

		// Token: 0x0400084E RID: 2126
		[NativeName("offset")]
		private int m_Offset;

		// Token: 0x0400084F RID: 2127
		[NativeName("stride")]
		private int m_Stride;
	}
}
