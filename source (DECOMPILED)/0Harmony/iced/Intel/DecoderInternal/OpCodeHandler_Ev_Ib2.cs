using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006E0 RID: 1760
	internal sealed class OpCodeHandler_Ev_Ib2 : OpCodeHandlerModRM
	{
		// Token: 0x06002391 RID: 9105 RVA: 0x00077697 File Offset: 0x00075897
		public OpCodeHandler_Ev_Ib2(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x06002392 RID: 9106 RVA: 0x000776AD File Offset: 0x000758AD
		public OpCodeHandler_Ev_Ib2(Code code16, Code code32, Code code64, HandlerFlags flags)
		{
			this.codes = new Code3(code16, code32, code64);
			this.flags = flags;
		}

		// Token: 0x06002393 RID: 9107 RVA: 0x000776CC File Offset: 0x000758CC
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = ((int)uintPtr << 4) + (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.AX;
			}
			else
			{
				decoder.state.zs.flags = decoder.state.zs.flags | (StateFlags)((this.flags & HandlerFlags.Lock) << 10);
				instruction.Op0Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
			instruction.Op1Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040036BA RID: 14010
		private readonly Code3 codes;

		// Token: 0x040036BB RID: 14011
		private readonly HandlerFlags flags;
	}
}
