using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200066C RID: 1644
	internal sealed class OpImm : Op
	{
		// Token: 0x060022A3 RID: 8867 RVA: 0x0007000E File Offset: 0x0006E20E
		public OpImm(byte value)
		{
			this.value = value;
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x00070020 File Offset: 0x0006E220
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			if (!encoder.Verify(operand, OpKind.Immediate8, instruction.GetOpKind(operand)))
			{
				return;
			}
			if (instruction.Immediate8 != this.value)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 3);
				defaultInterpolatedStringHandler.AppendLiteral("Operand ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand);
				defaultInterpolatedStringHandler.AppendLiteral(": Expected 0x");
				defaultInterpolatedStringHandler.AppendFormatted<byte>(this.value, "X2");
				defaultInterpolatedStringHandler.AppendLiteral(", actual: 0x");
				defaultInterpolatedStringHandler.AppendFormatted<byte>(instruction.Immediate8, "X2");
				encoder.ErrorMessage = defaultInterpolatedStringHandler.ToStringAndClear();
				return;
			}
		}

		// Token: 0x060022A5 RID: 8869 RVA: 0x0003E1AB File Offset: 0x0003C3AB
		public override OpKind GetImmediateOpKind()
		{
			return OpKind.Immediate8;
		}

		// Token: 0x0400345A RID: 13402
		private readonly byte value;
	}
}
