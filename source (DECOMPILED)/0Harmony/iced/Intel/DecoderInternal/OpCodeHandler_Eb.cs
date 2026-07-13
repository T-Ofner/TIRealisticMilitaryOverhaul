using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000739 RID: 1849
	internal sealed class OpCodeHandler_Eb : OpCodeHandlerModRM
	{
		// Token: 0x06002449 RID: 9289 RVA: 0x0007B551 File Offset: 0x00079751
		public OpCodeHandler_Eb(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x0007B560 File Offset: 0x00079760
		public OpCodeHandler_Eb(Code code, HandlerFlags flags)
		{
			this.code = code;
			this.flags = flags;
		}

		// Token: 0x0600244B RID: 9291 RVA: 0x0007B578 File Offset: 0x00079778
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			if (decoder.state.mod == 3U)
			{
				uint num = decoder.state.rm + decoder.state.zs.extraBaseRegisterBase;
				if ((decoder.state.zs.flags & StateFlags.HasRex) != (StateFlags)0U && num >= 4U)
				{
					num += 4U;
				}
				instruction.Op0Register = (int)num + Register.AL;
				return;
			}
			decoder.state.zs.flags = decoder.state.zs.flags | (StateFlags)((this.flags & HandlerFlags.Lock) << 10);
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003766 RID: 14182
		private readonly Code code;

		// Token: 0x04003767 RID: 14183
		private readonly HandlerFlags flags;
	}
}
