using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000120 RID: 288
	[RequiredByNativeCode]
	public struct Resolution
	{
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0000DE98 File Offset: 0x0000C098
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
		public int width
		{
			get
			{
				return this.m_Width;
			}
			set
			{
				this.m_Width = value;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x0000DEBC File Offset: 0x0000C0BC
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x0000DED4 File Offset: 0x0000C0D4
		public int height
		{
			get
			{
				return this.m_Height;
			}
			set
			{
				this.m_Height = value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x0000DEE0 File Offset: 0x0000C0E0
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x0000DEF8 File Offset: 0x0000C0F8
		public int refreshRate
		{
			get
			{
				return this.m_RefreshRate;
			}
			set
			{
				this.m_RefreshRate = value;
			}
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0000DF04 File Offset: 0x0000C104
		public override string ToString()
		{
			return UnityString.Format("{0} x {1} @ {2}Hz", new object[] { this.m_Width, this.m_Height, this.m_RefreshRate });
		}

		// Token: 0x04000382 RID: 898
		private int m_Width;

		// Token: 0x04000383 RID: 899
		private int m_Height;

		// Token: 0x04000384 RID: 900
		private int m_RefreshRate;
	}
}
