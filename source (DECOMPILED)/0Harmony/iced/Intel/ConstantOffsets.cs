using System;

namespace Iced.Intel
{
	// Token: 0x02000604 RID: 1540
	internal struct ConstantOffsets
	{
		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001F99 RID: 8089 RVA: 0x0006475C File Offset: 0x0006295C
		public readonly bool HasDisplacement
		{
			get
			{
				return this.DisplacementSize > 0;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06001F9A RID: 8090 RVA: 0x00064767 File Offset: 0x00062967
		public readonly bool HasImmediate
		{
			get
			{
				return this.ImmediateSize > 0;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06001F9B RID: 8091 RVA: 0x00064772 File Offset: 0x00062972
		public readonly bool HasImmediate2
		{
			get
			{
				return this.ImmediateSize2 > 0;
			}
		}

		// Token: 0x04002914 RID: 10516
		public byte DisplacementOffset;

		// Token: 0x04002915 RID: 10517
		public byte DisplacementSize;

		// Token: 0x04002916 RID: 10518
		public byte ImmediateOffset;

		// Token: 0x04002917 RID: 10519
		public byte ImmediateSize;

		// Token: 0x04002918 RID: 10520
		public byte ImmediateOffset2;

		// Token: 0x04002919 RID: 10521
		public byte ImmediateSize2;

		// Token: 0x0400291A RID: 10522
		private byte pad1;

		// Token: 0x0400291B RID: 10523
		private byte pad2;
	}
}
