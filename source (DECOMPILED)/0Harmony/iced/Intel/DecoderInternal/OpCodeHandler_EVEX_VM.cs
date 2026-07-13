using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006A4 RID: 1700
	internal sealed class OpCodeHandler_EVEX_VM : OpCodeHandlerModRM
	{
		// Token: 0x06002316 RID: 8982 RVA: 0x00074C26 File Offset: 0x00072E26
		public OpCodeHandler_EVEX_VM(Register baseReg, Code code, TupleType tupleType)
		{
			this.baseReg = baseReg;
			this.code = code;
			this.tupleType = tupleType;
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x00074C44 File Offset: 0x00072E44
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)decoder.state.vvvv_invalidCheck | (StateFlags)decoder.state.aaa) & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX) + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction, this.tupleType);
		}

		// Token: 0x0400362B RID: 13867
		private readonly Register baseReg;

		// Token: 0x0400362C RID: 13868
		private readonly Code code;

		// Token: 0x0400362D RID: 13869
		private readonly TupleType tupleType;
	}
}
