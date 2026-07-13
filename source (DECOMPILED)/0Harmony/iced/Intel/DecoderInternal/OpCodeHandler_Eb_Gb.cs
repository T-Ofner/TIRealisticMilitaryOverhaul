using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200073A RID: 1850
	internal sealed class OpCodeHandler_Eb_Gb : OpCodeHandlerModRM
	{
		// Token: 0x0600244C RID: 9292 RVA: 0x0007B611 File Offset: 0x00079811
		public OpCodeHandler_Eb_Gb(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x0007B620 File Offset: 0x00079820
		public OpCodeHandler_Eb_Gb(Code code, HandlerFlags flags)
		{
			this.code = code;
			this.flags = flags;
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x0007B638 File Offset: 0x00079838
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			uint num = decoder.state.reg + decoder.state.zs.extraRegisterBase;
			if ((decoder.state.zs.flags & StateFlags.HasRex) != (StateFlags)0U && num >= 4U)
			{
				num += 4U;
			}
			instruction.Op1Register = (int)num + Register.AL;
			if (decoder.state.mod == 3U)
			{
				num = decoder.state.rm + decoder.state.zs.extraBaseRegisterBase;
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

		// Token: 0x04003768 RID: 14184
		private readonly Code code;

		// Token: 0x04003769 RID: 14185
		private readonly HandlerFlags flags;
	}
}
