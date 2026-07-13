using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020005E1 RID: 1505
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MemberNotNullWhenAttribute : Attribute
	{
		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06001F6A RID: 8042 RVA: 0x00063E6F File Offset: 0x0006206F
		public bool ReturnValue { get; }

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001F6B RID: 8043 RVA: 0x00063E77 File Offset: 0x00062077
		public string[] Members { get; }

		// Token: 0x06001F6C RID: 8044 RVA: 0x00063E7F File Offset: 0x0006207F
		public <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MemberNotNullWhenAttribute(bool returnValue, string member)
		{
			this.ReturnValue = returnValue;
			this.Members = new string[] { member };
		}

		// Token: 0x06001F6D RID: 8045 RVA: 0x00063E9E File Offset: 0x0006209E
		public <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MemberNotNullWhenAttribute(bool returnValue, params string[] members)
		{
			this.ReturnValue = returnValue;
			this.Members = members;
		}
	}
}
