using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200088A RID: 2186
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum MethodImplOptions
	{
		// Token: 0x04002BC7 RID: 11207
		Unmanaged = 4,
		// Token: 0x04002BC8 RID: 11208
		ForwardRef = 16,
		// Token: 0x04002BC9 RID: 11209
		PreserveSig = 128,
		// Token: 0x04002BCA RID: 11210
		InternalCall = 4096,
		// Token: 0x04002BCB RID: 11211
		Synchronized = 32,
		// Token: 0x04002BCC RID: 11212
		NoInlining = 8,
		// Token: 0x04002BCD RID: 11213
		[ComVisible(false)]
		AggressiveInlining = 256,
		// Token: 0x04002BCE RID: 11214
		NoOptimization = 64
	}
}
