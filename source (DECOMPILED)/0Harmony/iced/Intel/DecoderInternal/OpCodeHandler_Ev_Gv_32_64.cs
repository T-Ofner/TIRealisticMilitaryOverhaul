using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006FD RID: 1789
	internal sealed class OpCodeHandler_Ev_Gv_32_64 : OpCodeHandlerModRM
	{
		// Token: 0x060023CE RID: 9166 RVA: 0x00078F0A File Offset: 0x0007710A
		public OpCodeHandler_Ev_Gv_32_64(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x00078F20 File Offset: 0x00077120
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			Register register;
			if (decoder.is64bMode)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
				register = Register.RAX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				register = Register.EAX;
			}
			instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + register;
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040036FB RID: 14075
		private readonly Code code32;

		// Token: 0x040036FC RID: 14076
		private readonly Code code64;
	}
}
