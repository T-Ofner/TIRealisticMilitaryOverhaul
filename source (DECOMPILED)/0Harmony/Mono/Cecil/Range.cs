using System;

namespace Mono.Cecil
{
	// Token: 0x0200024A RID: 586
	internal struct Range
	{
		// Token: 0x06000CEC RID: 3308 RVA: 0x0002B058 File Offset: 0x00029258
		public Range(uint index, uint length)
		{
			this.Start = index;
			this.Length = length;
		}

		// Token: 0x04000389 RID: 905
		public uint Start;

		// Token: 0x0400038A RID: 906
		public uint Length;
	}
}
