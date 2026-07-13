using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000662 RID: 1634
	internal sealed class OpIq : Op
	{
		// Token: 0x06002287 RID: 8839 RVA: 0x0006FB9C File Offset: 0x0006DD9C
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			if (!encoder.Verify(operand, OpKind.Immediate64, instruction.GetOpKind(operand)))
			{
				return;
			}
			encoder.ImmSize = ImmSize.Size8;
			ulong immediate = instruction.Immediate64;
			encoder.Immediate = (uint)immediate;
			encoder.ImmediateHi = (uint)(immediate >> 32);
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x0006FBDD File Offset: 0x0006DDDD
		public override OpKind GetImmediateOpKind()
		{
			return OpKind.Immediate64;
		}
	}
}
