using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002C8 RID: 712
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyDefaultAliasAttribute : Attribute
	{
		// Token: 0x06002031 RID: 8241 RVA: 0x0007E1A3 File Offset: 0x0007C3A3
		public AssemblyDefaultAliasAttribute(string defaultAlias)
		{
			this.m_defaultAlias = defaultAlias;
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06002032 RID: 8242 RVA: 0x0007E1B2 File Offset: 0x0007C3B2
		public string DefaultAlias
		{
			get
			{
				return this.m_defaultAlias;
			}
		}

		// Token: 0x0400116B RID: 4459
		private string m_defaultAlias;
	}
}
