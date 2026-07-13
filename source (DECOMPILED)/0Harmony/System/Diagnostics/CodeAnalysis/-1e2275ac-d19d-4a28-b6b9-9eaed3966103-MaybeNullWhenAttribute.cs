using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020005DF RID: 1503
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhenAttribute : Attribute
	{
		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06001F65 RID: 8037 RVA: 0x00063E29 File Offset: 0x00062029
		public bool ReturnValue { get; }

		// Token: 0x06001F66 RID: 8038 RVA: 0x00063E31 File Offset: 0x00062031
		public <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhenAttribute(bool returnValue)
		{
			this.ReturnValue = returnValue;
		}
	}
}
