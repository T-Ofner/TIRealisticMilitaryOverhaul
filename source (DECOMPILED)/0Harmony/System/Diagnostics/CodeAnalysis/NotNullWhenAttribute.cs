using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020008E0 RID: 2272
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class NotNullWhenAttribute : Attribute
	{
		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06002F13 RID: 12051 RVA: 0x000A2949 File Offset: 0x000A0B49
		public bool ReturnValue { get; }

		// Token: 0x06002F14 RID: 12052 RVA: 0x000A2951 File Offset: 0x000A0B51
		public NotNullWhenAttribute(bool returnValue)
		{
			this.ReturnValue = returnValue;
		}
	}
}
