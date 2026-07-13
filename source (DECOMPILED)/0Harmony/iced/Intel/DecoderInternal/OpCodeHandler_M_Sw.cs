using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000726 RID: 1830
	internal sealed class OpCodeHandler_M_Sw : OpCodeHandlerModRM
	{
		// Token: 0x06002422 RID: 9250 RVA: 0x0007A9F1 File Offset: 0x00078BF1
		public OpCodeHandler_M_Sw(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x0007AA00 File Offset: 0x00078C00
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = decoder.ReadOpSegReg();
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003745 RID: 14149
		private readonly Code code;
	}
}
