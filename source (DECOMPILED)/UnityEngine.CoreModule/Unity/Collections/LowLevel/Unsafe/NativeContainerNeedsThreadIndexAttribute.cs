using System;
using UnityEngine.Scripting;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000092 RID: 146
	[AttributeUsage(AttributeTargets.Struct)]
	[RequiredByNativeCode]
	[Obsolete("Use NativeSetThreadIndexAttribute instead")]
	public sealed class NativeContainerNeedsThreadIndexAttribute : Attribute
	{
	}
}
