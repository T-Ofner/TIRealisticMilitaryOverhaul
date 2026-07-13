using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x0200095D RID: 2397
	[AttributeUsage(AttributeTargets.Delegate | AttributeTargets.ReturnValue, AllowMultiple = false, Inherited = false)]
	public sealed class ReturnValueNameAttribute : Attribute
	{
		// Token: 0x06005936 RID: 22838 RVA: 0x0012AEDB File Offset: 0x001290DB
		public ReturnValueNameAttribute(string name)
		{
			this.m_Name = name;
		}

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x06005937 RID: 22839 RVA: 0x0012AEEA File Offset: 0x001290EA
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x04002E0C RID: 11788
		private string m_Name;
	}
}
