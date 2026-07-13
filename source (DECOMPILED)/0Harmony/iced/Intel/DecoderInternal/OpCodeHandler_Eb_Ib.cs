using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000736 RID: 1846
	internal sealed class OpCodeHandler_Eb_Ib : OpCodeHandlerModRM
	{
		// Token: 0x06002442 RID: 9282 RVA: 0x0007B33E File Offset: 0x0007953E
		public OpCodeHandler_Eb_Ib(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002443 RID: 9283 RVA: 0x0007B34D File Offset: 0x0007954D
		public OpCodeHandler_Eb_Ib(Code code, HandlerFlags flags)
		{
			this.code = code;
			this.flags = flags;
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x0007B364 File Offset: 0x00079564
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			if (decoder.state.mod < 3U)
			{
				decoder.state.zs.flags = decoder.state.zs.flags | (StateFlags)((this.flags & HandlerFlags.Lock) << 10);
				instruction.Op0Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
			else
			{
				uint num = decoder.state.rm + decoder.state.zs.extraBaseRegisterBase;
				if ((decoder.state.zs.flags & StateFlags.HasRex) != (StateFlags)0U && num >= 4U)
				{
					num += 4U;
				}
				instruction.Op0Register = (int)num + Register.AL;
			}
			instruction.Op1Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x04003762 RID: 14178
		private readonly Code code;

		// Token: 0x04003763 RID: 14179
		private readonly HandlerFlags flags;
	}
}
