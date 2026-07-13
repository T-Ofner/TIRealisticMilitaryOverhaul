using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020008DC RID: 2268
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class MemberNotNullAttribute : Attribute
	{
		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06002F09 RID: 12041 RVA: 0x000A28BE File Offset: 0x000A0ABE
		public string[] Members { get; }

		// Token: 0x06002F0A RID: 12042 RVA: 0x000A28C6 File Offset: 0x000A0AC6
		public MemberNotNullAttribute(string member)
		{
			this.Members = new string[] { member };
		}

		// Token: 0x06002F0B RID: 12043 RVA: 0x000A28DE File Offset: 0x000A0ADE
		public MemberNotNullAttribute(params string[] members)
		{
			this.Members = members;
		}
	}
}
