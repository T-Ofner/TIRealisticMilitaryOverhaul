using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000775 RID: 1909
	internal sealed class OpCodeHandler_VEX_M : OpCodeHandlerModRM
	{
		// Token: 0x060024C8 RID: 9416 RVA: 0x0007DF51 File Offset: 0x0007C151
		public OpCodeHandler_VEX_M(Code code)
		{
			this.code = code;
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x0007DF60 File Offset: 0x0007C160
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.vvvv_invalidCheck & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037CA RID: 14282
		private readonly Code code;
	}
}
