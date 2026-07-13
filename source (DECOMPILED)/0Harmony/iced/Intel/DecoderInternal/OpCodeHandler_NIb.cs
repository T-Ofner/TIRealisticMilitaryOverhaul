using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006DC RID: 1756
	internal sealed class OpCodeHandler_NIb : OpCodeHandlerModRM
	{
		// Token: 0x06002387 RID: 9095 RVA: 0x000773B3 File Offset: 0x000755B3
		public OpCodeHandler_NIb(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002388 RID: 9096 RVA: 0x000773C4 File Offset: 0x000755C4
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = (int)decoder.state.rm + Register.MM0;
			}
			else
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op1Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040036B3 RID: 14003
		private readonly Code code;
	}
}
