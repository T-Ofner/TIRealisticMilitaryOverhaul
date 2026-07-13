using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000850 RID: 2128
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false, AllowMultiple = false)]
	[Serializable]
	public sealed class RuntimeCompatibilityAttribute : Attribute
	{
		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06005404 RID: 21508 RVA: 0x00127143 File Offset: 0x00125343
		// (set) Token: 0x06005405 RID: 21509 RVA: 0x0012714B File Offset: 0x0012534B
		public bool WrapNonExceptionThrows
		{
			get
			{
				return this.m_wrapNonExceptionThrows;
			}
			set
			{
				this.m_wrapNonExceptionThrows = value;
			}
		}

		// Token: 0x04002BA4 RID: 11172
		private bool m_wrapNonExceptionThrows;
	}
}
