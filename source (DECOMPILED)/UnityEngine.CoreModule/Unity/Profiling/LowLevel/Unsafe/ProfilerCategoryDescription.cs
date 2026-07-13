using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Unity.Profiling.LowLevel.Unsafe
{
	// Token: 0x02000047 RID: 71
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	public readonly struct ProfilerCategoryDescription
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00002F3B File Offset: 0x0000113B
		public string Name
		{
			get
			{
				return ProfilerUnsafeUtility.Utf8ToString(this.NameUtf8, this.NameUtf8Len);
			}
		}

		// Token: 0x04000123 RID: 291
		[FieldOffset(0)]
		public readonly ushort Id;

		// Token: 0x04000124 RID: 292
		[FieldOffset(4)]
		public readonly Color32 Color;

		// Token: 0x04000125 RID: 293
		[FieldOffset(8)]
		private readonly int reserved0;

		// Token: 0x04000126 RID: 294
		[FieldOffset(12)]
		public readonly int NameUtf8Len;

		// Token: 0x04000127 RID: 295
		[FieldOffset(16)]
		public unsafe readonly byte* NameUtf8;
	}
}
