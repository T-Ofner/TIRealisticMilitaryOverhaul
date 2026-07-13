using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000BE RID: 190
	[Obsolete("Use [ContractAnnotation('=> halt')] instead")]
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class TerminatesProgramAttribute : Attribute
	{
	}
}
