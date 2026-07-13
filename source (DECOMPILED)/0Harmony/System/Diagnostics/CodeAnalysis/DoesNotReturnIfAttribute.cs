using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020008D9 RID: 2265
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class DoesNotReturnIfAttribute : Attribute
	{
		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06002F04 RID: 12036 RVA: 0x000A2890 File Offset: 0x000A0A90
		public bool ParameterValue { get; }

		// Token: 0x06002F05 RID: 12037 RVA: 0x000A2898 File Offset: 0x000A0A98
		public DoesNotReturnIfAttribute(bool parameterValue)
		{
			this.ParameterValue = parameterValue;
		}
	}
}
