using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x020007BC RID: 1980
	internal static class string2
	{
		// Token: 0x06002581 RID: 9601 RVA: 0x00082E2B File Offset: 0x0008102B
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsNullOrEmpty([<4fe1c23c-62e9-4d46-86e6-3981b46c9304>NotNullWhen(false)] string value)
		{
			return string.IsNullOrEmpty(value);
		}
	}
}
