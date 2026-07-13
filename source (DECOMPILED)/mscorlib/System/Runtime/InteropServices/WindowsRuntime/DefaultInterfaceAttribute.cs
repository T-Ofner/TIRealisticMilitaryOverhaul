using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x02000958 RID: 2392
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
	public sealed class DefaultInterfaceAttribute : Attribute
	{
		// Token: 0x0600592B RID: 22827 RVA: 0x0012AE6F File Offset: 0x0012906F
		public DefaultInterfaceAttribute(Type defaultInterface)
		{
			this.m_defaultInterface = defaultInterface;
		}

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x0600592C RID: 22828 RVA: 0x0012AE7E File Offset: 0x0012907E
		public Type DefaultInterface
		{
			get
			{
				return this.m_defaultInterface;
			}
		}

		// Token: 0x04002E06 RID: 11782
		private Type m_defaultInterface;
	}
}
