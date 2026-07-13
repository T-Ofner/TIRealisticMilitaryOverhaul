using System;
using System.Diagnostics;

namespace Internal.Runtime.CompilerServices
{
	// Token: 0x02000009 RID: 9
	[AttributeUsage(AttributeTargets.All)]
	[Conditional("ALWAYSREMOVED")]
	internal class RelocatedTypeAttribute : Attribute
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002180 File Offset: 0x00000380
		public RelocatedTypeAttribute(string originalAssemblySimpleName)
		{
		}
	}
}
