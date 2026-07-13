using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020007C6 RID: 1990
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <4fe1c23c-62e9-4d46-86e6-3981b46c9304>MemberNotNullWhenAttribute : Attribute
	{
		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x0600258E RID: 9614 RVA: 0x00082E90 File Offset: 0x00081090
		public bool ReturnValue { get; }

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x0600258F RID: 9615 RVA: 0x00082E98 File Offset: 0x00081098
		public string[] Members { get; }

		// Token: 0x06002590 RID: 9616 RVA: 0x00082EA0 File Offset: 0x000810A0
		public <4fe1c23c-62e9-4d46-86e6-3981b46c9304>MemberNotNullWhenAttribute(bool returnValue, string member)
		{
			this.ReturnValue = returnValue;
			this.Members = new string[] { member };
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x00082EBF File Offset: 0x000810BF
		public <4fe1c23c-62e9-4d46-86e6-3981b46c9304>MemberNotNullWhenAttribute(bool returnValue, params string[] members)
		{
			this.ReturnValue = returnValue;
			this.Members = members;
		}
	}
}
