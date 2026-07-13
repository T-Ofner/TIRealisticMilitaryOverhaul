using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000139 RID: 313
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.All, Inherited = true, AllowMultiple = false)]
	[Serializable]
	public sealed class CLSCompliantAttribute : Attribute
	{
		// Token: 0x06000B94 RID: 2964 RVA: 0x00035ADB File Offset: 0x00033CDB
		public CLSCompliantAttribute(bool isCompliant)
		{
			this.m_compliant = isCompliant;
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x00035AEA File Offset: 0x00033CEA
		public bool IsCompliant
		{
			get
			{
				return this.m_compliant;
			}
		}

		// Token: 0x040007D4 RID: 2004
		private bool m_compliant;
	}
}
