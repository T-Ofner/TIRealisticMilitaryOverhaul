using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200075B RID: 1883
	internal sealed class OpCodeHandler_MIB_B : OpCodeHandlerModRM
	{
		// Token: 0x06002493 RID: 9363 RVA: 0x0007CC00 File Offset: 0x0007AE00
		public OpCodeHandler_MIB_B(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x0007CC10 File Offset: 0x0007AE10
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.reg > 3U || (decoder.state.zs.extraRegisterBase & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)decoder.state.reg + Register.BND0;
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem_MPX(ref instruction);
			if (decoder.invalidCheckMask != 0U && instruction.MemoryBase == Register.RIP)
			{
				decoder.SetInvalidInstruction();
			}
		}

		// Token: 0x0400379A RID: 14234
		private readonly Code code;
	}
}
