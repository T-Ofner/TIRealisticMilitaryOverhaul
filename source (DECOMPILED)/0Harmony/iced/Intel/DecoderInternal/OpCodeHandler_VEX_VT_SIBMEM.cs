using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000799 RID: 1945
	internal sealed class OpCodeHandler_VEX_VT_SIBMEM : OpCodeHandlerModRM
	{
		// Token: 0x06002514 RID: 9492 RVA: 0x0007FC70 File Offset: 0x0007DE70
		public OpCodeHandler_VEX_VT_SIBMEM(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x0007FC80 File Offset: 0x0007DE80
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (((decoder.state.vvvv_invalidCheck | decoder.state.zs.extraRegisterBase) & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)decoder.state.reg + Register.TMM0;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMemSib(ref instruction);
		}

		// Token: 0x0400381B RID: 14363
		private readonly Code code;
	}
}
