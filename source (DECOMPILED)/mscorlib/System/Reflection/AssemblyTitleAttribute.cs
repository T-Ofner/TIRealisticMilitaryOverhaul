using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002C6 RID: 710
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyTitleAttribute : Attribute
	{
		// Token: 0x0600202D RID: 8237 RVA: 0x0007E175 File Offset: 0x0007C375
		public AssemblyTitleAttribute(string title)
		{
			this.m_title = title;
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x0600202E RID: 8238 RVA: 0x0007E184 File Offset: 0x0007C384
		public string Title
		{
			get
			{
				return this.m_title;
			}
		}

		// Token: 0x04001169 RID: 4457
		private string m_title;
	}
}
