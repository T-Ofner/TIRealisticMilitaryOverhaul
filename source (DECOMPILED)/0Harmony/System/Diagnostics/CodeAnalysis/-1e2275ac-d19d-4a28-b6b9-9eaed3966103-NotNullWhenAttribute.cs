using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020005E4 RID: 1508
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1e2275ac-d19d-4a28-b6b9-9eaed3966103>NotNullWhenAttribute : Attribute
	{
		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06001F71 RID: 8049 RVA: 0x00063ECB File Offset: 0x000620CB
		public bool ReturnValue { get; }

		// Token: 0x06001F72 RID: 8050 RVA: 0x00063ED3 File Offset: 0x000620D3
		public <1e2275ac-d19d-4a28-b6b9-9eaed3966103>NotNullWhenAttribute(bool returnValue)
		{
			this.ReturnValue = returnValue;
		}
	}
}
