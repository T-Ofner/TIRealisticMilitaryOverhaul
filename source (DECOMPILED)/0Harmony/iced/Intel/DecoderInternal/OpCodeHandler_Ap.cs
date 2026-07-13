using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200072A RID: 1834
	internal sealed class OpCodeHandler_Ap : OpCodeHandler
	{
		// Token: 0x0600242A RID: 9258 RVA: 0x0007ABE8 File Offset: 0x00078DE8
		public OpCodeHandler_Ap(Code code16, Code code32)
		{
			this.code16 = code16;
			this.code32 = code32;
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x0007AC00 File Offset: 0x00078E00
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code16);
			}
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.Op0Kind = OpKind.FarBranch32;
				instruction.FarBranch32 = decoder.ReadUInt32();
			}
			else
			{
				instruction.Op0Kind = OpKind.FarBranch16;
				instruction.InternalFarBranch16 = decoder.ReadUInt16();
			}
			instruction.InternalFarBranchSelector = decoder.ReadUInt16();
		}

		// Token: 0x04003749 RID: 14153
		private readonly Code code16;

		// Token: 0x0400374A RID: 14154
		private readonly Code code32;
	}
}
