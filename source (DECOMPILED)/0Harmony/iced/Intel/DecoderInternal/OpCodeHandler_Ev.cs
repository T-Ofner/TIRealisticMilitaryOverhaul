using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006E3 RID: 1763
	internal sealed class OpCodeHandler_Ev : OpCodeHandlerModRM
	{
		// Token: 0x06002398 RID: 9112 RVA: 0x000778E0 File Offset: 0x00075AE0
		public OpCodeHandler_Ev(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x000778F6 File Offset: 0x00075AF6
		public OpCodeHandler_Ev(Code code16, Code code32, Code code64, HandlerFlags flags)
		{
			this.codes = new Code3(code16, code32, code64);
			this.flags = flags;
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x00077914 File Offset: 0x00075B14
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = ((int)uintPtr << 4) + (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.AX;
				return;
			}
			decoder.state.zs.flags = decoder.state.zs.flags | (StateFlags)((this.flags & HandlerFlags.Lock) << 10);
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040036BE RID: 14014
		private readonly Code3 codes;

		// Token: 0x040036BF RID: 14015
		private readonly HandlerFlags flags;
	}
}
