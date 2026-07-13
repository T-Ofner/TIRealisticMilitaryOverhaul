using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003E5 RID: 997
	[UsedByNativeCode]
	public struct ShaderKeywordSet
	{
		// Token: 0x0600224D RID: 8781 RVA: 0x0003A000 File Offset: 0x00038200
		private void ComputeSliceAndMask(ShaderKeyword keyword, out uint slice, out uint mask)
		{
			int index = keyword.index;
			slice = (uint)(index / 32);
			mask = 1U << index % 32;
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x0003A028 File Offset: 0x00038228
		public unsafe bool IsEnabled(ShaderKeyword keyword)
		{
			bool flag = !keyword.IsValid();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				uint num;
				uint num2;
				this.ComputeSliceAndMask(keyword, out num, out num2);
				fixed (uint* ptr = &this.m_Bits.FixedElementField)
				{
					uint* ptr2 = ptr;
					flag2 = (ptr2[(ulong)num * 4UL / 4UL] & num2) > 0U;
				}
			}
			return flag2;
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x0003A07C File Offset: 0x0003827C
		public unsafe void Enable(ShaderKeyword keyword)
		{
			bool flag = !keyword.IsValid();
			if (!flag)
			{
				uint num;
				uint num2;
				this.ComputeSliceAndMask(keyword, out num, out num2);
				fixed (uint* ptr = &this.m_Bits.FixedElementField)
				{
					uint* ptr2 = ptr;
					ptr2[(ulong)num * 4UL / 4UL] |= num2;
				}
			}
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x0003A0CC File Offset: 0x000382CC
		public unsafe void Disable(ShaderKeyword keyword)
		{
			bool flag = !keyword.IsValid();
			if (!flag)
			{
				uint num;
				uint num2;
				this.ComputeSliceAndMask(keyword, out num, out num2);
				fixed (uint* ptr = &this.m_Bits.FixedElementField)
				{
					uint* ptr2 = ptr;
					ptr2[(ulong)num * 4UL / 4UL] &= ~num2;
				}
			}
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x0003A11C File Offset: 0x0003831C
		public ShaderKeyword[] GetShaderKeywords()
		{
			ShaderKeyword[] array = new ShaderKeyword[448];
			int num = 0;
			for (int i = 0; i < 448; i++)
			{
				ShaderKeyword shaderKeyword = new ShaderKeyword(i);
				bool flag = this.IsEnabled(shaderKeyword);
				if (flag)
				{
					array[num] = shaderKeyword;
					num++;
				}
			}
			Array.Resize<ShaderKeyword>(ref array, num);
			return array;
		}

		// Token: 0x04000CB9 RID: 3257
		private const int k_SizeInBits = 32;

		// Token: 0x04000CBA RID: 3258
		[FixedBuffer(typeof(uint), 14)]
		internal ShaderKeywordSet.<m_Bits>e__FixedBuffer m_Bits;

		// Token: 0x020003E6 RID: 998
		[UnsafeValueType]
		[CompilerGenerated]
		[StructLayout(LayoutKind.Sequential, Size = 56)]
		public struct <m_Bits>e__FixedBuffer
		{
			// Token: 0x04000CBB RID: 3259
			public uint FixedElementField;
		}
	}
}
