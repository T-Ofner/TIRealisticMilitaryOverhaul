using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020007C4 RID: 1988
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <4fe1c23c-62e9-4d46-86e6-3981b46c9304>MaybeNullWhenAttribute : Attribute
	{
		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06002589 RID: 9609 RVA: 0x00082E4A File Offset: 0x0008104A
		public bool ReturnValue { get; }

		// Token: 0x0600258A RID: 9610 RVA: 0x00082E52 File Offset: 0x00081052
		public <4fe1c23c-62e9-4d46-86e6-3981b46c9304>MaybeNullWhenAttribute(bool returnValue)
		{
			this.ReturnValue = returnValue;
		}
	}
}
