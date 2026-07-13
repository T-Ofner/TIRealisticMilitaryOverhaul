using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x0200022A RID: 554
	[ComVisible(true)]
	public class ResolveEventArgs : EventArgs
	{
		// Token: 0x06001A5C RID: 6748 RVA: 0x00063B5F File Offset: 0x00061D5F
		public ResolveEventArgs(string name)
		{
			this.m_Name = name;
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x00063B6E File Offset: 0x00061D6E
		public ResolveEventArgs(string name, Assembly requestingAssembly)
		{
			this.m_Name = name;
			this.m_Requesting = requestingAssembly;
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001A5E RID: 6750 RVA: 0x00063B84 File Offset: 0x00061D84
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001A5F RID: 6751 RVA: 0x00063B8C File Offset: 0x00061D8C
		public Assembly RequestingAssembly
		{
			get
			{
				return this.m_Requesting;
			}
		}

		// Token: 0x04000D1C RID: 3356
		private string m_Name;

		// Token: 0x04000D1D RID: 3357
		private Assembly m_Requesting;
	}
}
