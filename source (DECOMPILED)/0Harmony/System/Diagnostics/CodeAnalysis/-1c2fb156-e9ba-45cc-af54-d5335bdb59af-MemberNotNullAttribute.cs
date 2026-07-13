using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020004A4 RID: 1188
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1c2fb156-e9ba-45cc-af54-d5335bdb59af>MemberNotNullAttribute : Attribute
	{
		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001A15 RID: 6677 RVA: 0x00055264 File Offset: 0x00053464
		public string[] Members { get; }

		// Token: 0x06001A16 RID: 6678 RVA: 0x0005526C File Offset: 0x0005346C
		public <1c2fb156-e9ba-45cc-af54-d5335bdb59af>MemberNotNullAttribute(string member)
		{
			this.Members = new string[] { member };
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x00055284 File Offset: 0x00053484
		public <1c2fb156-e9ba-45cc-af54-d5335bdb59af>MemberNotNullAttribute(params string[] members)
		{
			this.Members = members;
		}
	}
}
