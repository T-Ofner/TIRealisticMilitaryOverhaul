using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200079A RID: 1946
	internal sealed class OpCodeHandler_VEX_SIBMEM_VT : OpCodeHandlerModRM
	{
		// Token: 0x06002516 RID: 9494 RVA: 0x0007FCFF File Offset: 0x0007DEFF
		public OpCodeHandler_VEX_SIBMEM_VT(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x0007FD10 File Offset: 0x0007DF10
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (((decoder.state.vvvv_invalidCheck | decoder.state.zs.extraRegisterBase) & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)decoder.state.reg + Register.TMM0;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMemSib(ref instruction);
		}

		// Token: 0x0400381C RID: 14364
		private readonly Code code;
	}
}
