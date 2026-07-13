using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A86 RID: 2694
	[Conditional("CONTRACTS_FULL")]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	public sealed class ContractArgumentValidatorAttribute : Attribute
	{
	}
}
