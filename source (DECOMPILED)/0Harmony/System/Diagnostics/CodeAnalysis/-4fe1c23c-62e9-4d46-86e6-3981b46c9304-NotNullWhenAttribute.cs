using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020007C9 RID: 1993
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <4fe1c23c-62e9-4d46-86e6-3981b46c9304>NotNullWhenAttribute : Attribute
	{
		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06002595 RID: 9621 RVA: 0x00082EEC File Offset: 0x000810EC
		public bool ReturnValue { get; }

		// Token: 0x06002596 RID: 9622 RVA: 0x00082EF4 File Offset: 0x000810F4
		public <4fe1c23c-62e9-4d46-86e6-3981b46c9304>NotNullWhenAttribute(bool returnValue)
		{
			this.ReturnValue = returnValue;
		}
	}
}
