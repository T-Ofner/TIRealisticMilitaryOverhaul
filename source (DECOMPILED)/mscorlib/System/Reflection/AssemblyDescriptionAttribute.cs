using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002C5 RID: 709
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyDescriptionAttribute : Attribute
	{
		// Token: 0x0600202B RID: 8235 RVA: 0x0007E15E File Offset: 0x0007C35E
		public AssemblyDescriptionAttribute(string description)
		{
			this.m_description = description;
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600202C RID: 8236 RVA: 0x0007E16D File Offset: 0x0007C36D
		public string Description
		{
			get
			{
				return this.m_description;
			}
		}

		// Token: 0x04001168 RID: 4456
		private string m_description;
	}
}
