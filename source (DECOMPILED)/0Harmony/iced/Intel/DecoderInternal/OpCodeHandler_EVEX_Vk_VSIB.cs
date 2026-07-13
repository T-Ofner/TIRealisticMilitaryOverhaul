using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006B9 RID: 1721
	internal sealed class OpCodeHandler_EVEX_Vk_VSIB : OpCodeHandlerModRM
	{
		// Token: 0x06002344 RID: 9028 RVA: 0x000763C2 File Offset: 0x000745C2
		public OpCodeHandler_EVEX_Vk_VSIB(Register baseReg, Register vsibBase, Code code, TupleType tupleType)
		{
			this.baseReg = baseReg;
			this.vsibBase = vsibBase;
			this.code = code;
			this.tupleType = tupleType;
		}

		// Token: 0x06002345 RID: 9029 RVA: 0x000763E8 File Offset: 0x000745E8
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.invalidCheckMask != 0U && (((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)(decoder.state.vvvv_invalidCheck & 15U)) != (StateFlags)0U || decoder.state.aaa == 0U))
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			int num = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX);
			instruction.Op0Register = num + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem_VSIB(ref instruction, this.vsibBase, this.tupleType);
			if (decoder.invalidCheckMask != 0U && num == (instruction.MemoryIndex - Register.XMM0) % 32)
			{
				decoder.SetInvalidInstruction();
			}
		}

		// Token: 0x0400367B RID: 13947
		private readonly Register baseReg;

		// Token: 0x0400367C RID: 13948
		private readonly Register vsibBase;

		// Token: 0x0400367D RID: 13949
		private readonly Code code;

		// Token: 0x0400367E RID: 13950
		private readonly TupleType tupleType;
	}
}
