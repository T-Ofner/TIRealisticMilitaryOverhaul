using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020007C8 RID: 1992
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <4fe1c23c-62e9-4d46-86e6-3981b46c9304>NotNullIfNotNullAttribute : Attribute
	{
		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06002593 RID: 9619 RVA: 0x00082ED5 File Offset: 0x000810D5
		public string ParameterName { get; }

		// Token: 0x06002594 RID: 9620 RVA: 0x00082EDD File Offset: 0x000810DD
		public <4fe1c23c-62e9-4d46-86e6-3981b46c9304>NotNullIfNotNullAttribute(string parameterName)
		{
			this.ParameterName = parameterName;
		}
	}
}
