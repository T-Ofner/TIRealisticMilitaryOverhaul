using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000206 RID: 518
	[ComVisible(true)]
	public class AssemblyLoadEventArgs : EventArgs
	{
		// Token: 0x06001830 RID: 6192 RVA: 0x0005D90B File Offset: 0x0005BB0B
		public AssemblyLoadEventArgs(Assembly loadedAssembly)
		{
			this.m_loadedAssembly = loadedAssembly;
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06001831 RID: 6193 RVA: 0x0005D91A File Offset: 0x0005BB1A
		public Assembly LoadedAssembly
		{
			get
			{
				return this.m_loadedAssembly;
			}
		}

		// Token: 0x04000C80 RID: 3200
		private Assembly m_loadedAssembly;
	}
}
