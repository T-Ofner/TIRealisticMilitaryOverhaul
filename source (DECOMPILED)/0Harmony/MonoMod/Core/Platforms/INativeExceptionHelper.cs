using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004E1 RID: 1249
	[NullableContext(1)]
	internal interface INativeExceptionHelper
	{
		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001B7A RID: 7034
		GetExceptionSlot GetExceptionSlot { get; }

		// Token: 0x06001B7B RID: 7035
		[NullableContext(2)]
		IntPtr CreateNativeToManagedHelper(IntPtr target, out IDisposable handle);

		// Token: 0x06001B7C RID: 7036
		[NullableContext(2)]
		IntPtr CreateManagedToNativeHelper(IntPtr target, out IDisposable handle);
	}
}
