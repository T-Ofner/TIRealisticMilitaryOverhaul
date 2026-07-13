using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002C4 RID: 708
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyCompanyAttribute : Attribute
	{
		// Token: 0x06002029 RID: 8233 RVA: 0x0007E147 File Offset: 0x0007C347
		public AssemblyCompanyAttribute(string company)
		{
			this.m_company = company;
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600202A RID: 8234 RVA: 0x0007E156 File Offset: 0x0007C356
		public string Company
		{
			get
			{
				return this.m_company;
			}
		}

		// Token: 0x04001167 RID: 4455
		private string m_company;
	}
}
