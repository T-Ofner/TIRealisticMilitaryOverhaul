using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006F9 RID: 1785
	internal sealed class OpCodeHandler_Jdisp : OpCodeHandler
	{
		// Token: 0x060023C5 RID: 9157 RVA: 0x00078BF4 File Offset: 0x00076DF4
		public OpCodeHandler_Jdisp(Code code16, Code code32)
		{
			this.code16 = code16;
			this.code32 = code32;
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x00078C0C File Offset: 0x00076E0C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				instruction.Op0Kind = OpKind.NearBranch32;
				instruction.NearBranch32 = decoder.ReadUInt32();
				return;
			}
			instruction.InternalSetCodeNoCheck(this.code16);
			instruction.Op0Kind = OpKind.NearBranch16;
			instruction.InternalNearBranch16 = decoder.ReadUInt16();
		}

		// Token: 0x040036F0 RID: 14064
		private readonly Code code16;

		// Token: 0x040036F1 RID: 14065
		private readonly Code code32;
	}
}
