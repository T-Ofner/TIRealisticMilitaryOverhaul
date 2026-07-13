using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002C9 RID: 713
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyInformationalVersionAttribute : Attribute
	{
		// Token: 0x06002033 RID: 8243 RVA: 0x0007E1BA File Offset: 0x0007C3BA
		public AssemblyInformationalVersionAttribute(string informationalVersion)
		{
			this.m_informationalVersion = informationalVersion;
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06002034 RID: 8244 RVA: 0x0007E1C9 File Offset: 0x0007C3C9
		public string InformationalVersion
		{
			get
			{
				return this.m_informationalVersion;
			}
		}

		// Token: 0x0400116C RID: 4460
		private string m_informationalVersion;
	}
}
