using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000729 RID: 1833
	internal sealed class OpCodeHandler_Sw_M : OpCodeHandlerModRM
	{
		// Token: 0x06002428 RID: 9256 RVA: 0x0007AB9A File Offset: 0x00078D9A
		public OpCodeHandler_Sw_M(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x0007ABA9 File Offset: 0x00078DA9
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = decoder.ReadOpSegReg();
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003748 RID: 14152
		private readonly Code code;
	}
}
