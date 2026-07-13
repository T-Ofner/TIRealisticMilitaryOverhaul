using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000696 RID: 1686
	internal sealed class OpCodeHandler_EVEX_VkHW_er_ur : OpCodeHandlerModRM
	{
		// Token: 0x060022F5 RID: 8949 RVA: 0x00073B18 File Offset: 0x00071D18
		public OpCodeHandler_EVEX_VkHW_er_ur(Register baseReg, Code code, TupleType tupleType, bool canBroadcast)
		{
			this.baseReg = baseReg;
			this.code = code;
			this.tupleType = tupleType;
			this.canBroadcast = canBroadcast;
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x00073B40 File Offset: 0x00071D40
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			int num = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX);
			instruction.Op0Register = num + this.baseReg;
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				int num2 = (int)(decoder.state.rm + decoder.state.extraBaseRegisterBaseEVEX);
				instruction.Op2Register = num2 + this.baseReg;
				if (decoder.invalidCheckMask != 0U && (num == (int)decoder.state.vvvv || num == num2))
				{
					decoder.SetInvalidInstruction();
				}
				if ((decoder.state.zs.flags & StateFlags.b) != (StateFlags)0U)
				{
					instruction.InternalRoundingControl = decoder.state.vectorLength + 1U;
					return;
				}
			}
			else
			{
				if (decoder.invalidCheckMask != 0U && num == (int)decoder.state.vvvv)
				{
					decoder.SetInvalidInstruction();
				}
				instruction.Op2Kind = OpKind.Memory;
				if ((decoder.state.zs.flags & StateFlags.b) != (StateFlags)0U)
				{
					if (this.canBroadcast)
					{
						instruction.InternalSetIsBroadcast();
					}
					else if (decoder.invalidCheckMask != 0U)
					{
						decoder.SetInvalidInstruction();
					}
				}
				decoder.ReadOpMem(ref instruction, this.tupleType);
			}
		}

		// Token: 0x040035EE RID: 13806
		private readonly Register baseReg;

		// Token: 0x040035EF RID: 13807
		private readonly Code code;

		// Token: 0x040035F0 RID: 13808
		private readonly TupleType tupleType;

		// Token: 0x040035F1 RID: 13809
		private readonly bool canBroadcast;
	}
}
