using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006FC RID: 1788
	internal sealed class OpCodeHandler_Ev_Gv : OpCodeHandlerModRM
	{
		// Token: 0x060023CB RID: 9163 RVA: 0x00078E0C File Offset: 0x0007700C
		public OpCodeHandler_Ev_Gv(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x00078E22 File Offset: 0x00077022
		public OpCodeHandler_Ev_Gv(Code code16, Code code32, Code code64, HandlerFlags flags)
		{
			this.codes = new Code3(code16, code32, code64);
			this.flags = flags;
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x00078E40 File Offset: 0x00077040
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			instruction.Op1Register = ((int)uintPtr << 4) + (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.AX;
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = ((int)uintPtr << 4) + (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.AX;
				return;
			}
			decoder.state.zs.flags = decoder.state.zs.flags | (StateFlags)((this.flags & HandlerFlags.Lock) << 10);
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040036F9 RID: 14073
		private readonly Code3 codes;

		// Token: 0x040036FA RID: 14074
		private readonly HandlerFlags flags;
	}
}
