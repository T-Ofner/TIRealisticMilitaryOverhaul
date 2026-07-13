using System;

namespace Mono.Cecil
{
	// Token: 0x02000241 RID: 577
	internal sealed class SafeArrayMarshalInfo : MarshalInfo
	{
		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x0002A64C File Offset: 0x0002884C
		// (set) Token: 0x06000CA9 RID: 3241 RVA: 0x0002A654 File Offset: 0x00028854
		public VariantType ElementType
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

		// Token: 0x06000CAA RID: 3242 RVA: 0x0002A65D File Offset: 0x0002885D
		public SafeArrayMarshalInfo()
			: base(NativeType.SafeArray)
		{
			this.element_type = VariantType.None;
		}

		// Token: 0x0400037E RID: 894
		internal VariantType element_type;
	}
}
