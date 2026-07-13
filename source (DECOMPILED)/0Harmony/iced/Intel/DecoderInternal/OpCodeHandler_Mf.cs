using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006C1 RID: 1729
	internal sealed class OpCodeHandler_Mf : OpCodeHandlerModRM
	{
		// Token: 0x06002354 RID: 9044 RVA: 0x000769BE File Offset: 0x00074BBE
		public OpCodeHandler_Mf(Code code)
		{
			this.code16 = code;
			this.code32 = code;
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x000769D4 File Offset: 0x00074BD4
		public OpCodeHandler_Mf(Code code16, Code code32)
		{
			this.code16 = code16;
			this.code32 = code32;
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x000769EA File Offset: 0x00074BEA
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code16);
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003692 RID: 13970
		private readonly Code code16;

		// Token: 0x04003693 RID: 13971
		private readonly Code code32;
	}
}
