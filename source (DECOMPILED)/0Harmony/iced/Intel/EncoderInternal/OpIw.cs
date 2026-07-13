using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000660 RID: 1632
	internal sealed class OpIw : Op
	{
		// Token: 0x06002281 RID: 8833 RVA: 0x0006FB22 File Offset: 0x0006DD22
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			if (!encoder.Verify(operand, OpKind.Immediate16, instruction.GetOpKind(operand)))
			{
				return;
			}
			encoder.ImmSize = ImmSize.Size2;
			encoder.Immediate = (uint)instruction.Immediate16;
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x00040307 File Offset: 0x0003E507
		public override OpKind GetImmediateOpKind()
		{
			return OpKind.Immediate16;
		}
	}
}
