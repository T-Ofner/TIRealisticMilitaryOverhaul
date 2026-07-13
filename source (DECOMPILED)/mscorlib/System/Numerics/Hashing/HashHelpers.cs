using System;

namespace System.Numerics.Hashing
{
	// Token: 0x02000449 RID: 1097
	internal static class HashHelpers
	{
		// Token: 0x060034A2 RID: 13474 RVA: 0x000C33DB File Offset: 0x000C15DB
		public static int Combine(int h1, int h2)
		{
			return (((h1 << 5) | (int)((uint)h1 >> 27)) + h1) ^ h2;
		}

		// Token: 0x04001C23 RID: 7203
		public static readonly int RandomSeed = new Random().Next(int.MinValue, int.MaxValue);
	}
}
