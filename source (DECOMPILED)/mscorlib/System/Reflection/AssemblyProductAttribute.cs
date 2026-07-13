using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002C3 RID: 707
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyProductAttribute : Attribute
	{
		// Token: 0x06002027 RID: 8231 RVA: 0x0007E130 File Offset: 0x0007C330
		public AssemblyProductAttribute(string product)
		{
			this.m_product = product;
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06002028 RID: 8232 RVA: 0x0007E13F File Offset: 0x0007C33F
		public string Product
		{
			get
			{
				return this.m_product;
			}
		}

		// Token: 0x04001166 RID: 4454
		private string m_product;
	}
}
