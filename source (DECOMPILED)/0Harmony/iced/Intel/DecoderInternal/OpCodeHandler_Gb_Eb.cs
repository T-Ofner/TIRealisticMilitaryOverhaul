using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200073B RID: 1851
	internal sealed class OpCodeHandler_Gb_Eb : OpCodeHandlerModRM
	{
		// Token: 0x0600244F RID: 9295 RVA: 0x0007B713 File Offset: 0x00079913
		public OpCodeHandler_Gb_Eb(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x0007B724 File Offset: 0x00079924
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			uint num = decoder.state.reg + decoder.state.zs.extraRegisterBase;
			if ((decoder.state.zs.flags & StateFlags.HasRex) != (StateFlags)0U && num >= 4U)
			{
				num += 4U;
			}
			instruction.Op0Register = (int)num + Register.AL;
			if (decoder.state.mod == 3U)
			{
				num = decoder.state.rm + decoder.state.zs.extraBaseRegisterBase;
				if ((decoder.state.zs.flags & StateFlags.HasRex) != (StateFlags)0U && num >= 4U)
				{
					num += 4U;
				}
				instruction.Op1Register = (int)num + Register.AL;
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x0400376A RID: 14186
		private readonly Code code;
	}
}
