using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004D8 RID: 1240
	[NullableContext(2)]
	internal interface IAltEntryFactory
	{
		// Token: 0x06001B32 RID: 6962
		IntPtr CreateAlternateEntrypoint(IntPtr entrypoint, int minLength, out IDisposable handle);
	}
}
