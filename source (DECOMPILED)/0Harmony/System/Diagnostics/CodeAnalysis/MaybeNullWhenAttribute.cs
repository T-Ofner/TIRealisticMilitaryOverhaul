using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020008DB RID: 2267
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class MaybeNullWhenAttribute : Attribute
	{
		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06002F07 RID: 12039 RVA: 0x000A28A7 File Offset: 0x000A0AA7
		public bool ReturnValue { get; }

		// Token: 0x06002F08 RID: 12040 RVA: 0x000A28AF File Offset: 0x000A0AAF
		public MaybeNullWhenAttribute(bool returnValue)
		{
			this.ReturnValue = returnValue;
		}
	}
}
