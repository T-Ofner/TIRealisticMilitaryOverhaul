using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A7F RID: 2687
	[Conditional("CONTRACTS_FULL")]
	[Conditional("DEBUG")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	public sealed class ContractClassAttribute : Attribute
	{
		// Token: 0x06006219 RID: 25113 RVA: 0x00140EEE File Offset: 0x0013F0EE
		public ContractClassAttribute(Type typeContainingContracts)
		{
			this._typeWithContracts = typeContainingContracts;
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x0600621A RID: 25114 RVA: 0x00140EFD File Offset: 0x0013F0FD
		public Type TypeContainingContracts
		{
			get
			{
				return this._typeWithContracts;
			}
		}

		// Token: 0x040030ED RID: 12525
		private Type _typeWithContracts;
	}
}
