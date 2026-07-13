using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020008DD RID: 2269
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class MemberNotNullWhenAttribute : Attribute
	{
		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06002F0C RID: 12044 RVA: 0x000A28ED File Offset: 0x000A0AED
		public bool ReturnValue { get; }

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06002F0D RID: 12045 RVA: 0x000A28F5 File Offset: 0x000A0AF5
		public string[] Members { get; }

		// Token: 0x06002F0E RID: 12046 RVA: 0x000A28FD File Offset: 0x000A0AFD
		public MemberNotNullWhenAttribute(bool returnValue, string member)
		{
			this.ReturnValue = returnValue;
			this.Members = new string[] { member };
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x000A291C File Offset: 0x000A0B1C
		public MemberNotNullWhenAttribute(bool returnValue, params string[] members)
		{
			this.ReturnValue = returnValue;
			this.Members = members;
		}
	}
}
