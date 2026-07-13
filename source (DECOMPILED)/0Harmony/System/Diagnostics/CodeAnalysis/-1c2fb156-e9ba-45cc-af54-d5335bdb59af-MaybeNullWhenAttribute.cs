using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020004A3 RID: 1187
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1c2fb156-e9ba-45cc-af54-d5335bdb59af>MaybeNullWhenAttribute : Attribute
	{
		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001A13 RID: 6675 RVA: 0x0005524D File Offset: 0x0005344D
		public bool ReturnValue { get; }

		// Token: 0x06001A14 RID: 6676 RVA: 0x00055255 File Offset: 0x00053455
		public <1c2fb156-e9ba-45cc-af54-d5335bdb59af>MaybeNullWhenAttribute(bool returnValue)
		{
			this.ReturnValue = returnValue;
		}
	}
}
