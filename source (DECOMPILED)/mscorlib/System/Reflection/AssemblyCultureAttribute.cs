using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002CB RID: 715
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyCultureAttribute : Attribute
	{
		// Token: 0x06002037 RID: 8247 RVA: 0x0007E1F6 File Offset: 0x0007C3F6
		public AssemblyCultureAttribute(string culture)
		{
			this.m_culture = culture;
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06002038 RID: 8248 RVA: 0x0007E205 File Offset: 0x0007C405
		public string Culture
		{
			get
			{
				return this.m_culture;
			}
		}

		// Token: 0x0400116E RID: 4462
		private string m_culture;
	}
}
