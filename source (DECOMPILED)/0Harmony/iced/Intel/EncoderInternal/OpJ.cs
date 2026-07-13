using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000667 RID: 1639
	internal sealed class OpJ : Op
	{
		// Token: 0x06002295 RID: 8853 RVA: 0x0006FF4F File Offset: 0x0006E14F
		public OpJ(OpKind opKind, int immSize)
		{
			this.opKind = opKind;
			this.immSize = immSize;
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x0006FF65 File Offset: 0x0006E165
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.AddBranch(this.opKind, this.immSize, in instruction, operand);
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x0006FF7B File Offset: 0x0006E17B
		public override OpKind GetNearBranchOpKind()
		{
			return this.opKind;
		}

		// Token: 0x04003455 RID: 13397
		private readonly OpKind opKind;

		// Token: 0x04003456 RID: 13398
		private readonly int immSize;
	}
}
