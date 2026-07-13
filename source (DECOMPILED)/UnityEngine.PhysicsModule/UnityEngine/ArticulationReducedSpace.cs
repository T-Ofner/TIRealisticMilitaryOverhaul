using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200002F RID: 47
	[NativeHeader("Modules/Physics/ArticulationBody.h")]
	public struct ArticulationReducedSpace
	{
		// Token: 0x170000D4 RID: 212
		public unsafe float this[int i]
		{
			get
			{
				bool flag = i < 0 || i >= this.dofCount;
				if (flag)
				{
					throw new IndexOutOfRangeException();
				}
				return *((ref this.x.FixedElementField) + (IntPtr)i * 4);
			}
			set
			{
				bool flag = i < 0 || i >= this.dofCount;
				if (flag)
				{
					throw new IndexOutOfRangeException();
				}
				*((ref this.x.FixedElementField) + (IntPtr)i * 4) = value;
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00003F3D File Offset: 0x0000213D
		public ArticulationReducedSpace(float a)
		{
			this.x.FixedElementField = a;
			this.dofCount = 1;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00003F54 File Offset: 0x00002154
		public unsafe ArticulationReducedSpace(float a, float b)
		{
			this.x.FixedElementField = a;
			*((ref this.x.FixedElementField) + 4) = b;
			this.dofCount = 2;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00003F7A File Offset: 0x0000217A
		public unsafe ArticulationReducedSpace(float a, float b, float c)
		{
			this.x.FixedElementField = a;
			*((ref this.x.FixedElementField) + 4) = b;
			*((ref this.x.FixedElementField) + (IntPtr)2 * 4) = c;
			this.dofCount = 3;
		}

		// Token: 0x04000089 RID: 137
		[FixedBuffer(typeof(float), 3)]
		private ArticulationReducedSpace.<x>e__FixedBuffer x;

		// Token: 0x0400008A RID: 138
		public int dofCount;

		// Token: 0x02000030 RID: 48
		[UnsafeValueType]
		[CompilerGenerated]
		[StructLayout(LayoutKind.Sequential, Size = 12)]
		public struct <x>e__FixedBuffer
		{
			// Token: 0x0400008B RID: 139
			public float FixedElementField;
		}
	}
}
