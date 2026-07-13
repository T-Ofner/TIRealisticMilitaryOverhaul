using System;

namespace UnityEngine.Lumin
{
	// Token: 0x0200035C RID: 860
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public sealed class UsesLuminPrivilegeAttribute : Attribute
	{
		// Token: 0x06001CD9 RID: 7385 RVA: 0x0002ECFC File Offset: 0x0002CEFC
		public UsesLuminPrivilegeAttribute(string privilege)
		{
			this.m_Privilege = privilege;
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001CDA RID: 7386 RVA: 0x0002ED10 File Offset: 0x0002CF10
		public string privilege
		{
			get
			{
				return this.m_Privilege;
			}
		}

		// Token: 0x04000955 RID: 2389
		private readonly string m_Privilege;
	}
}
