using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020004A7 RID: 1191
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1c2fb156-e9ba-45cc-af54-d5335bdb59af>NotNullIfNotNullAttribute : Attribute
	{
		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001A1D RID: 6685 RVA: 0x000552D8 File Offset: 0x000534D8
		public string ParameterName { get; }

		// Token: 0x06001A1E RID: 6686 RVA: 0x000552E0 File Offset: 0x000534E0
		public <1c2fb156-e9ba-45cc-af54-d5335bdb59af>NotNullIfNotNullAttribute(string parameterName)
		{
			this.ParameterName = parameterName;
		}
	}
}
