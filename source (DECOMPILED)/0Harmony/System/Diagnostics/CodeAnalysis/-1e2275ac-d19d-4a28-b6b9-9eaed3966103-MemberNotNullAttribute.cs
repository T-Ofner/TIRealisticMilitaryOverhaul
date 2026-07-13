using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020005E0 RID: 1504
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MemberNotNullAttribute : Attribute
	{
		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06001F67 RID: 8039 RVA: 0x00063E40 File Offset: 0x00062040
		public string[] Members { get; }

		// Token: 0x06001F68 RID: 8040 RVA: 0x00063E48 File Offset: 0x00062048
		public <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MemberNotNullAttribute(string member)
		{
			this.Members = new string[] { member };
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x00063E60 File Offset: 0x00062060
		public <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MemberNotNullAttribute(params string[] members)
		{
			this.Members = members;
		}
	}
}
