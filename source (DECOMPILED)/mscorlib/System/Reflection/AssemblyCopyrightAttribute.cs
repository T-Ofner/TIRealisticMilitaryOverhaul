using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002C1 RID: 705
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyCopyrightAttribute : Attribute
	{
		// Token: 0x06002023 RID: 8227 RVA: 0x0007E102 File Offset: 0x0007C302
		public AssemblyCopyrightAttribute(string copyright)
		{
			this.m_copyright = copyright;
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06002024 RID: 8228 RVA: 0x0007E111 File Offset: 0x0007C311
		public string Copyright
		{
			get
			{
				return this.m_copyright;
			}
		}

		// Token: 0x04001164 RID: 4452
		private string m_copyright;
	}
}
