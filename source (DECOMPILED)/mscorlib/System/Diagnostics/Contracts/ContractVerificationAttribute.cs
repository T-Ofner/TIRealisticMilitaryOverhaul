using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A84 RID: 2692
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property)]
	[Conditional("CONTRACTS_FULL")]
	public sealed class ContractVerificationAttribute : Attribute
	{
		// Token: 0x06006220 RID: 25120 RVA: 0x00140F1C File Offset: 0x0013F11C
		public ContractVerificationAttribute(bool value)
		{
			this._value = value;
		}

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06006221 RID: 25121 RVA: 0x00140F2B File Offset: 0x0013F12B
		public bool Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x040030EF RID: 12527
		private bool _value;
	}
}
