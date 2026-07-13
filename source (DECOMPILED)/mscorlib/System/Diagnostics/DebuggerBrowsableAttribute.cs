using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x02000A67 RID: 2663
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	public sealed class DebuggerBrowsableAttribute : Attribute
	{
		// Token: 0x06006174 RID: 24948 RVA: 0x001402B3 File Offset: 0x0013E4B3
		public DebuggerBrowsableAttribute(DebuggerBrowsableState state)
		{
			if (state < DebuggerBrowsableState.Never || state > DebuggerBrowsableState.RootHidden)
			{
				throw new ArgumentOutOfRangeException("state");
			}
			this.state = state;
		}

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06006175 RID: 24949 RVA: 0x001402D5 File Offset: 0x0013E4D5
		public DebuggerBrowsableState State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x040030B1 RID: 12465
		private DebuggerBrowsableState state;
	}
}
