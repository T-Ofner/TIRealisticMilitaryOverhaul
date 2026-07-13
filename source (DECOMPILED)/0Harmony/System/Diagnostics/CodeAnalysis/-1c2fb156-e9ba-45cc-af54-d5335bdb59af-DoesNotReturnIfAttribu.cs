using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020004A1 RID: 1185
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturnIfAttribute : Attribute
	{
		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001A10 RID: 6672 RVA: 0x00055236 File Offset: 0x00053436
		public bool ParameterValue { get; }

		// Token: 0x06001A11 RID: 6673 RVA: 0x0005523E File Offset: 0x0005343E
		public <1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturnIfAttribute(bool parameterValue)
		{
			this.ParameterValue = parameterValue;
		}
	}
}
