using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020004A8 RID: 1192
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1c2fb156-e9ba-45cc-af54-d5335bdb59af>NotNullWhenAttribute : Attribute
	{
		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001A1F RID: 6687 RVA: 0x000552EF File Offset: 0x000534EF
		public bool ReturnValue { get; }

		// Token: 0x06001A20 RID: 6688 RVA: 0x000552F7 File Offset: 0x000534F7
		public <1c2fb156-e9ba-45cc-af54-d5335bdb59af>NotNullWhenAttribute(bool returnValue)
		{
			this.ReturnValue = returnValue;
		}
	}
}
