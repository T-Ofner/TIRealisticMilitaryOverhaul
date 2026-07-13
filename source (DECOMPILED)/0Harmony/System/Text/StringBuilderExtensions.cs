using System;
using System.Runtime.CompilerServices;

namespace System.Text
{
	// Token: 0x02000466 RID: 1126
	internal static class StringBuilderExtensions
	{
		// Token: 0x0600188F RID: 6287 RVA: 0x0005147A File Offset: 0x0004F67A
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static StringBuilder Clear(this StringBuilder builder)
		{
			ThrowHelper.ThrowIfArgumentNull(builder, "builder", null);
			return builder.Clear();
		}
	}
}
