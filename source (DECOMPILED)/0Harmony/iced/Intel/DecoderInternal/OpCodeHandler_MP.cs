using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000748 RID: 1864
	internal sealed class OpCodeHandler_MP : OpCodeHandlerModRM
	{
		// Token: 0x0600246C RID: 9324 RVA: 0x0007BEDA File Offset: 0x0007A0DA
		public OpCodeHandler_MP(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x0007BEEC File Offset: 0x0007A0EC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)decoder.state.reg + Register.MM0;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x0400377C RID: 14204
		private readonly Code code;
	}
}
