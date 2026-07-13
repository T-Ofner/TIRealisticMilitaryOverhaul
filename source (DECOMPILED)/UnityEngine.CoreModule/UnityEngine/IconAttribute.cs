using System;
using System.Diagnostics;

namespace UnityEngine
{
	// Token: 0x020001CA RID: 458
	[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
	[Conditional("UNITY_EDITOR")]
	internal class IconAttribute : Attribute
	{
		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06001482 RID: 5250 RVA: 0x00021445 File Offset: 0x0001F645
		public string path
		{
			get
			{
				return this.m_IconPath;
			}
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x00002059 File Offset: 0x00000259
		private IconAttribute()
		{
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x0002144D File Offset: 0x0001F64D
		public IconAttribute(string path)
		{
			this.m_IconPath = path;
		}

		// Token: 0x0400073B RID: 1851
		private string m_IconPath;
	}
}
