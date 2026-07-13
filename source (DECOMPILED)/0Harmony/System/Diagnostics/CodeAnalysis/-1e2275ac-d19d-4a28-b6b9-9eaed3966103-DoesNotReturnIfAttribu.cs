using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020005DD RID: 1501
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1e2275ac-d19d-4a28-b6b9-9eaed3966103>DoesNotReturnIfAttribute : Attribute
	{
		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001F62 RID: 8034 RVA: 0x00063E12 File Offset: 0x00062012
		public bool ParameterValue { get; }

		// Token: 0x06001F63 RID: 8035 RVA: 0x00063E1A File Offset: 0x0006201A
		public <1e2275ac-d19d-4a28-b6b9-9eaed3966103>DoesNotReturnIfAttribute(bool parameterValue)
		{
			this.ParameterValue = parameterValue;
		}
	}
}
