using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002C2 RID: 706
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyTrademarkAttribute : Attribute
	{
		// Token: 0x06002025 RID: 8229 RVA: 0x0007E119 File Offset: 0x0007C319
		public AssemblyTrademarkAttribute(string trademark)
		{
			this.m_trademark = trademark;
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06002026 RID: 8230 RVA: 0x0007E128 File Offset: 0x0007C328
		public string Trademark
		{
			get
			{
				return this.m_trademark;
			}
		}

		// Token: 0x04001165 RID: 4453
		private string m_trademark;
	}
}
