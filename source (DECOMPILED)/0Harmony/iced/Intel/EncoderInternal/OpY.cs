using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000665 RID: 1637
	internal sealed class OpY : Op
	{
		// Token: 0x06002291 RID: 8849 RVA: 0x0006FDA4 File Offset: 0x0006DFA4
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			int yregSize = OpX.GetYRegSize(instruction.GetOpKind(operand));
			if (yregSize == 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 4);
				defaultInterpolatedStringHandler.AppendLiteral("Operand ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand);
				defaultInterpolatedStringHandler.AppendLiteral(": expected OpKind = ");
				defaultInterpolatedStringHandler.AppendFormatted("MemoryESDI");
				defaultInterpolatedStringHandler.AppendLiteral(", ");
				defaultInterpolatedStringHandler.AppendFormatted("MemoryESEDI");
				defaultInterpolatedStringHandler.AppendLiteral(" or ");
				defaultInterpolatedStringHandler.AppendFormatted("MemoryESRDI");
				encoder.ErrorMessage = defaultInterpolatedStringHandler.ToStringAndClear();
				return;
			}
			Code code = instruction.Code;
			if (code - Code.Cmpsb_m8_m8 <= 3)
			{
				int xregSize = OpX.GetXRegSize(instruction.Op0Kind);
				if (xregSize != yregSize)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 2);
					defaultInterpolatedStringHandler.AppendLiteral("Same sized register must be used: reg #1 size = ");
					defaultInterpolatedStringHandler.AppendFormatted<int>(xregSize * 8);
					defaultInterpolatedStringHandler.AppendLiteral(", reg #2 size = ");
					defaultInterpolatedStringHandler.AppendFormatted<int>(yregSize * 8);
					encoder.ErrorMessage = defaultInterpolatedStringHandler.ToStringAndClear();
					return;
				}
			}
			encoder.SetAddrSize(yregSize);
		}
	}
}
