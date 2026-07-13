using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020007C2 RID: 1986
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturnIfAttribute : Attribute
	{
		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06002586 RID: 9606 RVA: 0x00082E33 File Offset: 0x00081033
		public bool ParameterValue { get; }

		// Token: 0x06002587 RID: 9607 RVA: 0x00082E3B File Offset: 0x0008103B
		public <4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturnIfAttribute(bool parameterValue)
		{
			this.ParameterValue = parameterValue;
		}
	}
}
