using System;

namespace Mono.Cecil
{
	// Token: 0x02000242 RID: 578
	internal sealed class FixedArrayMarshalInfo : MarshalInfo
	{
		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x0002A66E File Offset: 0x0002886E
		// (set) Token: 0x06000CAC RID: 3244 RVA: 0x0002A676 File Offset: 0x00028876
		public NativeType ElementType
		{
			get
			{
				return this.element_type;
			}
			set
			{
				this.element_type = value;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x0002A67F File Offset: 0x0002887F
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x0002A687 File Offset: 0x00028887
		public int Size
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0002A690 File Offset: 0x00028890
		public FixedArrayMarshalInfo()
			: base(NativeType.FixedArray)
		{
			this.element_type = NativeType.None;
		}

		// Token: 0x0400037F RID: 895
		internal NativeType element_type;

		// Token: 0x04000380 RID: 896
		internal int size;
	}
}
