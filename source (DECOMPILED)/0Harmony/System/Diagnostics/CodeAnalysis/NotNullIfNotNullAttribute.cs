using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020008DF RID: 2271
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class NotNullIfNotNullAttribute : Attribute
	{
		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06002F11 RID: 12049 RVA: 0x000A2932 File Offset: 0x000A0B32
		public string ParameterName { get; }

		// Token: 0x06002F12 RID: 12050 RVA: 0x000A293A File Offset: 0x000A0B3A
		public NotNullIfNotNullAttribute(string parameterName)
		{
			this.ParameterName = parameterName;
		}
	}
}
