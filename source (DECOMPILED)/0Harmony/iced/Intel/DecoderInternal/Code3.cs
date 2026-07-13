using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006C2 RID: 1730
	internal struct Code3
	{
		// Token: 0x06002357 RID: 9047 RVA: 0x00076A23 File Offset: 0x00074C23
		public unsafe Code3(Code code16, Code code32, Code code64)
		{
			this.codes.FixedElementField = (ushort)code16;
			*((ref this.codes.FixedElementField) + 2) = (ushort)code32;
			*((ref this.codes.FixedElementField) + (IntPtr)2 * 2) = (ushort)code64;
		}

		// Token: 0x04003694 RID: 13972
		[FixedBuffer(typeof(ushort), 3)]
		public Code3.<codes>e__FixedBuffer codes;

		// Token: 0x020006C3 RID: 1731
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(LayoutKind.Sequential, Size = 6)]
		public struct <codes>e__FixedBuffer
		{
			// Token: 0x04003695 RID: 13973
			public ushort FixedElementField;
		}
	}
}
