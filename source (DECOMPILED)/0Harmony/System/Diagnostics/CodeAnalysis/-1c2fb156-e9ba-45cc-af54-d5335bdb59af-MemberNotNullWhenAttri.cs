using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020004A5 RID: 1189
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1c2fb156-e9ba-45cc-af54-d5335bdb59af>MemberNotNullWhenAttribute : Attribute
	{
		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001A18 RID: 6680 RVA: 0x00055293 File Offset: 0x00053493
		public bool ReturnValue { get; }

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001A19 RID: 6681 RVA: 0x0005529B File Offset: 0x0005349B
		public string[] Members { get; }

		// Token: 0x06001A1A RID: 6682 RVA: 0x000552A3 File Offset: 0x000534A3
		public <1c2fb156-e9ba-45cc-af54-d5335bdb59af>MemberNotNullWhenAttribute(bool returnValue, string member)
		{
			this.ReturnValue = returnValue;
			this.Members = new string[] { member };
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x000552C2 File Offset: 0x000534C2
		public <1c2fb156-e9ba-45cc-af54-d5335bdb59af>MemberNotNullWhenAttribute(bool returnValue, params string[] members)
		{
			this.ReturnValue = returnValue;
			this.Members = members;
		}
	}
}
