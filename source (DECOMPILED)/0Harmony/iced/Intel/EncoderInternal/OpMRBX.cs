using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000666 RID: 1638
	internal sealed class OpMRBX : Op
	{
		// Token: 0x06002293 RID: 8851 RVA: 0x0006FEA4 File Offset: 0x0006E0A4
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			if (!encoder.Verify(operand, OpKind.Memory, instruction.GetOpKind(operand)))
			{
				return;
			}
			Register memoryBase = instruction.MemoryBase;
			if (instruction.MemoryDisplSize != 0 || instruction.MemoryDisplacement64 != 0UL || instruction.MemoryIndexScale != 1 || instruction.MemoryIndex != Register.AL || (memoryBase != Register.BX && memoryBase != Register.EBX && memoryBase != Register.RBX))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Operand ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand);
				defaultInterpolatedStringHandler.AppendLiteral(": Operand must be [bx+al], [ebx+al], or [rbx+al]");
				encoder.ErrorMessage = defaultInterpolatedStringHandler.ToStringAndClear();
				return;
			}
			int num;
			if (memoryBase == Register.RBX)
			{
				num = 8;
			}
			else if (memoryBase == Register.EBX)
			{
				num = 4;
			}
			else
			{
				num = 2;
			}
			encoder.SetAddrSize(num);
		}
	}
}
