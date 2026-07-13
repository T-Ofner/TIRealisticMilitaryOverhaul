using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000749 RID: 1865
	internal sealed class OpCodeHandler_P_Q_Ib : OpCodeHandlerModRM
	{
		// Token: 0x0600246E RID: 9326 RVA: 0x0007BF41 File Offset: 0x0007A141
		public OpCodeHandler_P_Q_Ib(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x0007BF50 File Offset: 0x0007A150
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)decoder.state.reg + Register.MM0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)decoder.state.rm + Register.MM0;
			}
			else
			{
				instruction.Op1Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
			instruction.Op2Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x0400377D RID: 14205
		private readonly Code code;
	}
}
