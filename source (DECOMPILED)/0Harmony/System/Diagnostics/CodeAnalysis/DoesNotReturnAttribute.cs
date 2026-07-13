using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020008D8 RID: 2264
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class DoesNotReturnAttribute : Attribute
	{
	}
}
