using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace Unity.Profiling.LowLevel.Unsafe
{
	// Token: 0x02000044 RID: 68
	[UsedByNativeCode]
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	public readonly struct ProfilerRecorderDescription
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00002DBD File Offset: 0x00000FBD
		public ProfilerCategory Category
		{
			get
			{
				return this.category;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00002DC5 File Offset: 0x00000FC5
		public MarkerFlags Flags
		{
			get
			{
				return this.flags;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00002DCD File Offset: 0x00000FCD
		public ProfilerMarkerDataType DataType
		{
			get
			{
				return this.dataType;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00002DD5 File Offset: 0x00000FD5
		public ProfilerMarkerDataUnit UnitType
		{
			get
			{
				return this.unitType;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00002DDD File Offset: 0x00000FDD
		public int NameUtf8Len
		{
			get
			{
				return this.nameUtf8Len;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00002DE5 File Offset: 0x00000FE5
		public unsafe byte* NameUtf8
		{
			get
			{
				return this.nameUtf8;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00002DED File Offset: 0x00000FED
		public string Name
		{
			get
			{
				return ProfilerUnsafeUtility.Utf8ToString(this.nameUtf8, this.nameUtf8Len);
			}
		}

		// Token: 0x04000115 RID: 277
		[FieldOffset(0)]
		private readonly ProfilerCategory category;

		// Token: 0x04000116 RID: 278
		[FieldOffset(2)]
		private readonly MarkerFlags flags;

		// Token: 0x04000117 RID: 279
		[FieldOffset(4)]
		private readonly ProfilerMarkerDataType dataType;

		// Token: 0x04000118 RID: 280
		[FieldOffset(5)]
		private readonly ProfilerMarkerDataUnit unitType;

		// Token: 0x04000119 RID: 281
		[FieldOffset(8)]
		private readonly int reserved0;

		// Token: 0x0400011A RID: 282
		[FieldOffset(12)]
		private readonly int nameUtf8Len;

		// Token: 0x0400011B RID: 283
		[FieldOffset(16)]
		private unsafe readonly byte* nameUtf8;
	}
}
