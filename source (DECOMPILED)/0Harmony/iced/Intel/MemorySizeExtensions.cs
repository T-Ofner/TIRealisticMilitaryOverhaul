using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x02000629 RID: 1577
	internal static class MemorySizeExtensions
	{
		// Token: 0x060021EF RID: 8687 RVA: 0x0006E2FA File Offset: 0x0006C4FA
		public static bool IsBroadcast(this MemorySize memorySize)
		{
			return memorySize >= MemorySize.Broadcast32_Float16;
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x0006E304 File Offset: 0x0006C504
		private unsafe static MemorySizeInfo[] GetMemorySizeInfos()
		{
			global::System.ReadOnlySpan<byte> readOnlySpan = new global::System.ReadOnlySpan<byte>((void*)(&<4fe1c23c-62e9-4d46-86e6-3981b46c9304><PrivateImplementationDetails>.9F8A914BAE36A263FB33BFC11BF247BB2AACC1F65E65F5B3AB22B8DC6991FD68), 486);
			ushort[] array = new ushort[]
			{
				0, 1, 2, 4, 6, 8, 10, 14, 16, 28,
				32, 48, 64, 94, 108, 512
			};
			MemorySizeInfo[] array2 = new MemorySizeInfo[162];
			int i = 0;
			int num = 0;
			while (i < array2.Length)
			{
				MemorySize memorySize = (MemorySize)(*readOnlySpan[num]);
				uint num2 = (uint)(((int)(*readOnlySpan[num + 2]) << 8) | (int)(*readOnlySpan[num + 1]));
				ushort num3 = array[(int)(num2 & 31U)];
				ushort num4 = array[(int)((num2 >> 5) & 31U)];
				array2[i] = new MemorySizeInfo((MemorySize)i, (int)num3, (int)num4, memorySize, (num2 & 32768U) > 0U, i >= 112);
				i++;
				num += 3;
			}
			return array2;
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x0006E3BC File Offset: 0x0006C5BC
		public static MemorySizeInfo GetInfo(this MemorySize memorySize)
		{
			MemorySizeInfo[] memorySizeInfos = MemorySizeExtensions.MemorySizeInfos;
			if (memorySize >= (MemorySize)memorySizeInfos.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_memorySize();
			}
			return memorySizeInfos[(int)memorySize];
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x0006E3E4 File Offset: 0x0006C5E4
		public static int GetSize(this MemorySize memorySize)
		{
			return memorySize.GetInfo().Size;
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x0006E400 File Offset: 0x0006C600
		public static int GetElementSize(this MemorySize memorySize)
		{
			return memorySize.GetInfo().ElementSize;
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x0006E41C File Offset: 0x0006C61C
		public static MemorySize GetElementType(this MemorySize memorySize)
		{
			return memorySize.GetInfo().ElementType;
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x0006E438 File Offset: 0x0006C638
		public static MemorySizeInfo GetElementTypeInfo(this MemorySize memorySize)
		{
			return memorySize.GetInfo().ElementType.GetInfo();
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x0006E458 File Offset: 0x0006C658
		public static bool IsSigned(this MemorySize memorySize)
		{
			return memorySize.GetInfo().IsSigned;
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x0006E474 File Offset: 0x0006C674
		public static bool IsPacked(this MemorySize memorySize)
		{
			return memorySize.GetInfo().IsPacked;
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x0006E490 File Offset: 0x0006C690
		public static int GetElementCount(this MemorySize memorySize)
		{
			return memorySize.GetInfo().ElementCount;
		}

		// Token: 0x04002AD1 RID: 10961
		[Nullable(1)]
		internal static readonly MemorySizeInfo[] MemorySizeInfos = MemorySizeExtensions.GetMemorySizeInfos();
	}
}
