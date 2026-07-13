using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002DB RID: 731
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	[ComVisible(true)]
	[Serializable]
	public sealed class DefaultMemberAttribute : Attribute
	{
		// Token: 0x06002058 RID: 8280 RVA: 0x0007E2EB File Offset: 0x0007C4EB
		public DefaultMemberAttribute(string memberName)
		{
			this.m_memberName = memberName;
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06002059 RID: 8281 RVA: 0x0007E2FA File Offset: 0x0007C4FA
		public string MemberName
		{
			get
			{
				return this.m_memberName;
			}
		}

		// Token: 0x040011A4 RID: 4516
		private string m_memberName;
	}
}
