using System;

namespace Unity
{
	// Token: 0x02000B60 RID: 2912
	internal sealed class ThrowStub : ObjectDisposedException
	{
		// Token: 0x06006607 RID: 26119 RVA: 0x000C9071 File Offset: 0x000C7271
		public static void ThrowNotSupportedException()
		{
			throw new PlatformNotSupportedException();
		}
	}
}
