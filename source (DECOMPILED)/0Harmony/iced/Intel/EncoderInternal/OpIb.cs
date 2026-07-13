using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200065F RID: 1631
	internal sealed class OpIb : Op
	{
		// Token: 0x0600227E RID: 8830 RVA: 0x0006FA74 File Offset: 0x0006DC74
		public OpIb(OpKind opKind)
		{
			this.opKind = opKind;
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x0006FA84 File Offset: 0x0006DC84
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			ImmSize immSize = encoder.ImmSize;
			if (immSize != ImmSize.Size1)
			{
				if (immSize != ImmSize.Size2)
				{
					OpKind opKind = instruction.GetOpKind(operand);
					if (!encoder.Verify(operand, this.opKind, opKind))
					{
						return;
					}
					encoder.ImmSize = ImmSize.Size1;
					encoder.Immediate = (uint)instruction.Immediate8;
					return;
				}
				else
				{
					if (!encoder.Verify(operand, OpKind.Immediate8_2nd, instruction.GetOpKind(operand)))
					{
						return;
					}
					encoder.ImmSize = ImmSize.Size2_1;
					encoder.ImmediateHi = (uint)instruction.Immediate8_2nd;
					return;
				}
			}
			else
			{
				if (!encoder.Verify(operand, OpKind.Immediate8_2nd, instruction.GetOpKind(operand)))
				{
					return;
				}
				encoder.ImmSize = ImmSize.Size1_1;
				encoder.ImmediateHi = (uint)instruction.Immediate8_2nd;
				return;
			}
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x0006FB1A File Offset: 0x0006DD1A
		public override OpKind GetImmediateOpKind()
		{
			return this.opKind;
		}

		// Token: 0x04003453 RID: 13395
		private readonly OpKind opKind;
	}
}
