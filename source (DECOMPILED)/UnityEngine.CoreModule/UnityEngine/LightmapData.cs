using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200011B RID: 283
	[UsedByNativeCode]
	[NativeHeader("Runtime/Graphics/LightmapData.h")]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class LightmapData
	{
		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x0000D910 File Offset: 0x0000BB10
		// (set) Token: 0x060008E3 RID: 2275 RVA: 0x0000D928 File Offset: 0x0000BB28
		[Obsolete("Use lightmapColor property (UnityUpgradable) -> lightmapColor", false)]
		public Texture2D lightmapLight
		{
			get
			{
				return this.m_Light;
			}
			set
			{
				this.m_Light = value;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x0000D934 File Offset: 0x0000BB34
		// (set) Token: 0x060008E5 RID: 2277 RVA: 0x0000D928 File Offset: 0x0000BB28
		public Texture2D lightmapColor
		{
			get
			{
				return this.m_Light;
			}
			set
			{
				this.m_Light = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x0000D94C File Offset: 0x0000BB4C
		// (set) Token: 0x060008E7 RID: 2279 RVA: 0x0000D964 File Offset: 0x0000BB64
		public Texture2D lightmapDir
		{
			get
			{
				return this.m_Dir;
			}
			set
			{
				this.m_Dir = value;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0000D970 File Offset: 0x0000BB70
		// (set) Token: 0x060008E9 RID: 2281 RVA: 0x0000D988 File Offset: 0x0000BB88
		public Texture2D shadowMask
		{
			get
			{
				return this.m_ShadowMask;
			}
			set
			{
				this.m_ShadowMask = value;
			}
		}

		// Token: 0x04000377 RID: 887
		internal Texture2D m_Light;

		// Token: 0x04000378 RID: 888
		internal Texture2D m_Dir;

		// Token: 0x04000379 RID: 889
		internal Texture2D m_ShadowMask;
	}
}
