using System;
using System.Runtime.InteropServices;

namespace Unity.Profiling.LowLevel.Unsafe
{
	// Token: 0x02000046 RID: 70
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	public struct ProfilerMarkerData
	{
		// Token: 0x0400011E RID: 286
		[FieldOffset(0)]
		public byte Type;

		// Token: 0x0400011F RID: 287
		[FieldOffset(1)]
		private readonly byte reserved0;

		// Token: 0x04000120 RID: 288
		[FieldOffset(2)]
		private readonly ushort reserved1;

		// Token: 0x04000121 RID: 289
		[FieldOffset(4)]
		public uint Size;

		// Token: 0x04000122 RID: 290
		[FieldOffset(8)]
		public unsafe void* Ptr;
	}
}
