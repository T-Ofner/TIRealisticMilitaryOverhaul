using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000788 RID: 1928
	internal sealed class OpCodeHandler_VEX_VK_RK_Ib : OpCodeHandlerModRM
	{
		// Token: 0x060024F2 RID: 9458 RVA: 0x0007EE7F File Offset: 0x0007D07F
		public OpCodeHandler_VEX_VK_RK_Ib(Code code)
		{
			this.code = code;
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x0007EE90 File Offset: 0x0007D090
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (((decoder.state.vvvv_invalidCheck | decoder.state.zs.extraRegisterBase) & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)decoder.state.reg + Register.K0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)decoder.state.rm + Register.K0;
			}
			else
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op2Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040037F6 RID: 14326
		private readonly Code code;
	}
}
