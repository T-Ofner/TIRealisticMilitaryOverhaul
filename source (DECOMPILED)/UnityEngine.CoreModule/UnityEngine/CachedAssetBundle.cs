using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000DB RID: 219
	[UsedByNativeCode]
	public struct CachedAssetBundle
	{
		// Token: 0x060003DF RID: 991 RVA: 0x0000693E File Offset: 0x00004B3E
		public CachedAssetBundle(string name, Hash128 hash)
		{
			this.m_Name = name;
			this.m_Hash = hash;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00006950 File Offset: 0x00004B50
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x00006968 File Offset: 0x00004B68
		public string name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00006974 File Offset: 0x00004B74
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0000698C File Offset: 0x00004B8C
		public Hash128 hash
		{
			get
			{
				return this.m_Hash;
			}
			set
			{
				this.m_Hash = value;
			}
		}

		// Token: 0x040002CB RID: 715
		private string m_Name;

		// Token: 0x040002CC RID: 716
		private Hash128 m_Hash;
	}
}
