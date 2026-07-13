using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020004AC RID: 1196
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	internal sealed class UnscopedRefAttribute : Attribute
	{
	}
}
