using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000661 RID: 1633
	internal sealed class OpId : Op
	{
		// Token: 0x06002284 RID: 8836 RVA: 0x0006FB49 File Offset: 0x0006DD49
		public OpId(OpKind opKind)
		{
			this.opKind = opKind;
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x0006FB58 File Offset: 0x0006DD58
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			OpKind opKind = instruction.GetOpKind(operand);
			if (!encoder.Verify(operand, this.opKind, opKind))
			{
				return;
			}
			encoder.ImmSize = ImmSize.Size4;
			encoder.Immediate = instruction.Immediate32;
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x0006FB91 File Offset: 0x0006DD91
		public override OpKind GetImmediateOpKind()
		{
			return this.opKind;
		}

		// Token: 0x04003454 RID: 13396
		private readonly OpKind opKind;
	}
}
