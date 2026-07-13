using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020005E3 RID: 1507
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1e2275ac-d19d-4a28-b6b9-9eaed3966103>NotNullIfNotNullAttribute : Attribute
	{
		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001F6F RID: 8047 RVA: 0x00063EB4 File Offset: 0x000620B4
		public string ParameterName { get; }

		// Token: 0x06001F70 RID: 8048 RVA: 0x00063EBC File Offset: 0x000620BC
		public <1e2275ac-d19d-4a28-b6b9-9eaed3966103>NotNullIfNotNullAttribute(string parameterName)
		{
			this.ParameterName = parameterName;
		}
	}
}
