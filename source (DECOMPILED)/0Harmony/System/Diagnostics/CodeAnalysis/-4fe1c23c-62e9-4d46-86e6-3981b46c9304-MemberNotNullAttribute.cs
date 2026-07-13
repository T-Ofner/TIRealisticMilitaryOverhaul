using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020007C5 RID: 1989
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <4fe1c23c-62e9-4d46-86e6-3981b46c9304>MemberNotNullAttribute : Attribute
	{
		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x0600258B RID: 9611 RVA: 0x00082E61 File Offset: 0x00081061
		public string[] Members { get; }

		// Token: 0x0600258C RID: 9612 RVA: 0x00082E69 File Offset: 0x00081069
		public <4fe1c23c-62e9-4d46-86e6-3981b46c9304>MemberNotNullAttribute(string member)
		{
			this.Members = new string[] { member };
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x00082E81 File Offset: 0x00081081
		public <4fe1c23c-62e9-4d46-86e6-3981b46c9304>MemberNotNullAttribute(params string[] members)
		{
			this.Members = members;
		}
	}
}
