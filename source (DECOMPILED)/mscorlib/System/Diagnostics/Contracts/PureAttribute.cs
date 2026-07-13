using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A7E RID: 2686
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event | AttributeTargets.Parameter | AttributeTargets.Delegate, AllowMultiple = false, Inherited = true)]
	[Conditional("CONTRACTS_FULL")]
	public sealed class PureAttribute : Attribute
	{
	}
}
