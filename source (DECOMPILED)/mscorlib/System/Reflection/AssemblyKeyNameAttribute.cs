using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002D3 RID: 723
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyKeyNameAttribute : Attribute
	{
		// Token: 0x0600204D RID: 8269 RVA: 0x0007E2CC File Offset: 0x0007C4CC
		public AssemblyKeyNameAttribute(string keyName)
		{
			this.m_keyName = keyName;
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x0600204E RID: 8270 RVA: 0x0007E2DB File Offset: 0x0007C4DB
		public string KeyName
		{
			get
			{
				return this.m_keyName;
			}
		}

		// Token: 0x04001178 RID: 4472
		private string m_keyName;
	}
}
