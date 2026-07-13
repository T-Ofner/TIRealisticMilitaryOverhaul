using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002CE RID: 718
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyDelaySignAttribute : Attribute
	{
		// Token: 0x0600203D RID: 8253 RVA: 0x0007E23B File Offset: 0x0007C43B
		public AssemblyDelaySignAttribute(bool delaySign)
		{
			this.m_delaySign = delaySign;
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x0600203E RID: 8254 RVA: 0x0007E24A File Offset: 0x0007C44A
		public bool DelaySign
		{
			get
			{
				return this.m_delaySign;
			}
		}

		// Token: 0x04001171 RID: 4465
		private bool m_delaySign;
	}
}
