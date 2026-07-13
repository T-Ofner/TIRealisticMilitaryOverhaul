using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x0200021B RID: 539
	[StructLayout(LayoutKind.Sequential)]
	internal class MonoAsyncCall
	{
		// Token: 0x04000CC1 RID: 3265
		private object msg;

		// Token: 0x04000CC2 RID: 3266
		private IntPtr cb_method;

		// Token: 0x04000CC3 RID: 3267
		private object cb_target;

		// Token: 0x04000CC4 RID: 3268
		private object state;

		// Token: 0x04000CC5 RID: 3269
		private object res;

		// Token: 0x04000CC6 RID: 3270
		private object out_args;
	}
}
