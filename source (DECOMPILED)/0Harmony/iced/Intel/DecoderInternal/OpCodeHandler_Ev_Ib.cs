using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006DF RID: 1759
	internal sealed class OpCodeHandler_Ev_Ib : OpCodeHandlerModRM
	{
		// Token: 0x0600238E RID: 9102 RVA: 0x00077590 File Offset: 0x00075790
		public OpCodeHandler_Ev_Ib(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x0600238F RID: 9103 RVA: 0x000775A6 File Offset: 0x000757A6
		public OpCodeHandler_Ev_Ib(Code code16, Code code32, Code code64, HandlerFlags flags)
		{
			this.codes = new Code3(code16, code32, code64);
			this.flags = flags;
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x000775C4 File Offset: 0x000757C4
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
			if ((uint)uintPtr == 1U)
			{
				instruction.Op1Kind = OpKind.Immediate8to32;
			}
			else if ((uint)uintPtr == 2U)
			{
				instruction.Op1Kind = OpKind.Immediate8to64;
			}
			else
			{
				instruction.Op1Kind = OpKind.Immediate8to16;
			}
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040036B8 RID: 14008
		private readonly Code3 codes;

		// Token: 0x040036B9 RID: 14009
		private readonly HandlerFlags flags;
	}
}
