using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002CD RID: 717
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyKeyFileAttribute : Attribute
	{
		// Token: 0x0600203B RID: 8251 RVA: 0x0007E224 File Offset: 0x0007C424
		public AssemblyKeyFileAttribute(string keyFile)
		{
			this.m_keyFile = keyFile;
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x0600203C RID: 8252 RVA: 0x0007E233 File Offset: 0x0007C433
		public string KeyFile
		{
			get
			{
				return this.m_keyFile;
			}
		}

		// Token: 0x04001170 RID: 4464
		private string m_keyFile;
	}
}
