using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core
{
	// Token: 0x020004BF RID: 1215
	[NullableContext(1)]
	[CLSCompliant(true)]
	internal interface IDetourFactory
	{
		// Token: 0x06001A7F RID: 6783
		ICoreDetour CreateDetour(CreateDetourRequest request);

		// Token: 0x06001A80 RID: 6784
		ICoreNativeDetour CreateNativeDetour(CreateNativeDetourRequest request);
	}
}
