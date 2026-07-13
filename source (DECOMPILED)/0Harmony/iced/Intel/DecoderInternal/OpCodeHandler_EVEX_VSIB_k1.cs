using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006BB RID: 1723
	internal sealed class OpCodeHandler_EVEX_VSIB_k1 : OpCodeHandlerModRM
	{
		// Token: 0x06002348 RID: 9032 RVA: 0x000765A9 File Offset: 0x000747A9
		public OpCodeHandler_EVEX_VSIB_k1(Register vsibIndex, Code code, TupleType tupleType)
		{
			this.vsibIndex = vsibIndex;
			this.code = code;
			this.tupleType = tupleType;
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x000765C8 File Offset: 0x000747C8
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.invalidCheckMask != 0U && (((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)(decoder.state.vvvv_invalidCheck & 15U)) != (StateFlags)0U || decoder.state.aaa == 0U))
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
			decoder.ReadOpMem_VSIB(ref instruction, this.vsibIndex, this.tupleType);
		}

		// Token: 0x04003683 RID: 13955
		private readonly Register vsibIndex;

		// Token: 0x04003684 RID: 13956
		private readonly Code code;

		// Token: 0x04003685 RID: 13957
		private readonly TupleType tupleType;
	}
}
