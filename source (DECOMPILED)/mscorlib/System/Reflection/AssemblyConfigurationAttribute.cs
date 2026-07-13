using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002C7 RID: 711
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyConfigurationAttribute : Attribute
	{
		// Token: 0x0600202F RID: 8239 RVA: 0x0007E18C File Offset: 0x0007C38C
		public AssemblyConfigurationAttribute(string configuration)
		{
			this.m_configuration = configuration;
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06002030 RID: 8240 RVA: 0x0007E19B File Offset: 0x0007C39B
		public string Configuration
		{
			get
			{
				return this.m_configuration;
			}
		}

		// Token: 0x0400116A RID: 4458
		private string m_configuration;
	}
}
