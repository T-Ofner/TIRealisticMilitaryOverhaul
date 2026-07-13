using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A81 RID: 2689
	[Conditional("CONTRACTS_FULL")]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	public sealed class ContractInvariantMethodAttribute : Attribute
	{
	}
}
