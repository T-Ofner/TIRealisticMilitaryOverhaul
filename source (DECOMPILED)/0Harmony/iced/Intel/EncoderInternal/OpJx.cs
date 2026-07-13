using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000668 RID: 1640
	internal sealed class OpJx : Op
	{
		// Token: 0x06002298 RID: 8856 RVA: 0x0006FF83 File Offset: 0x0006E183
		public OpJx(int immSize)
		{
			this.immSize = immSize;
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x0006FF92 File Offset: 0x0006E192
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.AddBranchX(this.immSize, in instruction, operand);
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x0006FFA2 File Offset: 0x0006E1A2
		public override OpKind GetNearBranchOpKind()
		{
			return base.GetNearBranchOpKind();
		}

		// Token: 0x04003457 RID: 13399
		private readonly int immSize;
	}
}
