using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200075A RID: 1882
	internal sealed class OpCodeHandler_B_MIB : OpCodeHandlerModRM
	{
		// Token: 0x06002491 RID: 9361 RVA: 0x0007CB6D File Offset: 0x0007AD6D
		public OpCodeHandler_B_MIB(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x0007CB7C File Offset: 0x0007AD7C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.reg > 3U || (decoder.state.zs.extraRegisterBase & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)decoder.state.reg + Register.BND0;
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem_MPX(ref instruction);
			if (decoder.invalidCheckMask != 0U && instruction.MemoryBase == Register.RIP)
			{
				decoder.SetInvalidInstruction();
			}
		}

		// Token: 0x04003799 RID: 14233
		private readonly Code code;
	}
}
