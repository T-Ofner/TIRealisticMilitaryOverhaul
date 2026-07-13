using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002CC RID: 716
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyVersionAttribute : Attribute
	{
		// Token: 0x06002039 RID: 8249 RVA: 0x0007E20D File Offset: 0x0007C40D
		public AssemblyVersionAttribute(string version)
		{
			this.m_version = version;
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x0600203A RID: 8250 RVA: 0x0007E21C File Offset: 0x0007C41C
		public string Version
		{
			get
			{
				return this.m_version;
			}
		}

		// Token: 0x0400116F RID: 4463
		private string m_version;
	}
}
