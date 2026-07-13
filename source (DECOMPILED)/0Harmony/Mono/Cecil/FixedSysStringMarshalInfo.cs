using System;

namespace Mono.Cecil
{
	// Token: 0x02000243 RID: 579
	internal sealed class FixedSysStringMarshalInfo : MarshalInfo
	{
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x0002A6A2 File Offset: 0x000288A2
		// (set) Token: 0x06000CB1 RID: 3249 RVA: 0x0002A6AA File Offset: 0x000288AA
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

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0002A6B3 File Offset: 0x000288B3
		public FixedSysStringMarshalInfo()
			: base(NativeType.FixedSysString)
		{
			this.size = -1;
		}

		// Token: 0x04000381 RID: 897
		internal int size;
	}
}
