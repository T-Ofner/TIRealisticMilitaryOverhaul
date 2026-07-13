using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000664 RID: 1636
	internal sealed class OpX : Op
	{
		// Token: 0x0600228D RID: 8845 RVA: 0x0006FC73 File Offset: 0x0006DE73
		internal static int GetXRegSize(OpKind opKind)
		{
			if (opKind == OpKind.MemorySegRSI)
			{
				return 8;
			}
			if (opKind == OpKind.MemorySegESI)
			{
				return 4;
			}
			if (opKind == OpKind.MemorySegSI)
			{
				return 2;
			}
			return 0;
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x0006FC8B File Offset: 0x0006DE8B
		internal static int GetYRegSize(OpKind opKind)
		{
			if (opKind == OpKind.MemoryESRDI)
			{
				return 8;
			}
			if (opKind == OpKind.MemoryESEDI)
			{
				return 4;
			}
			if (opKind == OpKind.MemoryESDI)
			{
				return 2;
			}
			return 0;
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x0006FCA4 File Offset: 0x0006DEA4
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			int xregSize = OpX.GetXRegSize(instruction.GetOpKind(operand));
			if (xregSize == 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 4);
				defaultInterpolatedStringHandler.AppendLiteral("Operand ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand);
				defaultInterpolatedStringHandler.AppendLiteral(": expected OpKind = ");
				defaultInterpolatedStringHandler.AppendFormatted("MemorySegSI");
				defaultInterpolatedStringHandler.AppendLiteral(", ");
				defaultInterpolatedStringHandler.AppendFormatted("MemorySegESI");
				defaultInterpolatedStringHandler.AppendLiteral(" or ");
				defaultInterpolatedStringHandler.AppendFormatted("MemorySegRSI");
				encoder.ErrorMessage = defaultInterpolatedStringHandler.ToStringAndClear();
				return;
			}
			Code code = instruction.Code;
			if (code - Code.Movsb_m8_m8 <= 3)
			{
				int yregSize = OpX.GetYRegSize(instruction.Op0Kind);
				if (xregSize != yregSize)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 2);
					defaultInterpolatedStringHandler.AppendLiteral("Same sized register must be used: reg #1 size = ");
					defaultInterpolatedStringHandler.AppendFormatted<int>(yregSize * 8);
					defaultInterpolatedStringHandler.AppendLiteral(", reg #2 size = ");
					defaultInterpolatedStringHandler.AppendFormatted<int>(xregSize * 8);
					encoder.ErrorMessage = defaultInterpolatedStringHandler.ToStringAndClear();
					return;
				}
			}
			encoder.SetAddrSize(xregSize);
		}
	}
}
