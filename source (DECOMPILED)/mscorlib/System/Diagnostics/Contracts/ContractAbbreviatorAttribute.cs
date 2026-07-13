using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A87 RID: 2695
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	[Conditional("CONTRACTS_FULL")]
	public sealed class ContractAbbreviatorAttribute : Attribute
	{
	}
}
