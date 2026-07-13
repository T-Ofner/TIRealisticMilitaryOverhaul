using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A80 RID: 2688
	[Conditional("CONTRACTS_FULL")]
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class ContractClassForAttribute : Attribute
	{
		// Token: 0x0600621B RID: 25115 RVA: 0x00140F05 File Offset: 0x0013F105
		public ContractClassForAttribute(Type typeContractsAreFor)
		{
			this._typeIAmAContractFor = typeContractsAreFor;
		}

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x0600621C RID: 25116 RVA: 0x00140F14 File Offset: 0x0013F114
		public Type TypeContractsAreFor
		{
			get
			{
				return this._typeIAmAContractFor;
			}
		}

		// Token: 0x040030EE RID: 12526
		private Type _typeIAmAContractFor;
	}
}
