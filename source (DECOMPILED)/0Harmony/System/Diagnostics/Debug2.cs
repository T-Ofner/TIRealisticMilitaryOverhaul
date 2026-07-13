using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Diagnostics
{
	// Token: 0x020007BE RID: 1982
	internal static class Debug2
	{
		// Token: 0x06002582 RID: 9602 RVA: 0x000193CD File Offset: 0x000175CD
		[Conditional("DEBUG")]
		public static void Assert([<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturnIf(false)] bool condition)
		{
		}
	}
}
