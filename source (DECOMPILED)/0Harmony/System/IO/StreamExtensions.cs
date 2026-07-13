using System;
using System.Runtime.CompilerServices;

namespace System.IO
{
	// Token: 0x02000469 RID: 1129
	[NullableContext(1)]
	[Nullable(0)]
	internal static class StreamExtensions
	{
		// Token: 0x060018C5 RID: 6341 RVA: 0x0005192F File Offset: 0x0004FB2F
		public static void CopyTo(this Stream src, Stream destination)
		{
			ThrowHelper.ThrowIfArgumentNull(src, "src", null);
			src.CopyTo(destination);
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x00051944 File Offset: 0x0004FB44
		public static void CopyTo(this Stream src, Stream destination, int bufferSize)
		{
			ThrowHelper.ThrowIfArgumentNull(src, "src", null);
			src.CopyTo(destination, bufferSize);
		}
	}
}
