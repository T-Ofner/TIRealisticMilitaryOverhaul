using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000640 RID: 1600
	internal sealed class LegacyHandler : OpCodeHandler
	{
		// Token: 0x06002251 RID: 8785 RVA: 0x0006EBC8 File Offset: 0x0006CDC8
		private static Op[] CreateOps(EncFlags1 encFlags1)
		{
			int num = (int)(encFlags1 & EncFlags1.Legacy_OpMask);
			int num2 = (int)((encFlags1 >> 7) & EncFlags1.Legacy_OpMask);
			int num3 = (int)((encFlags1 >> 14) & EncFlags1.Legacy_OpMask);
			int num4 = (int)((encFlags1 >> 21) & EncFlags1.Legacy_OpMask);
			if (num4 != 0)
			{
				return new Op[]
				{
					OpHandlerData.LegacyOps[num - 1],
					OpHandlerData.LegacyOps[num2 - 1],
					OpHandlerData.LegacyOps[num3 - 1],
					OpHandlerData.LegacyOps[num4 - 1]
				};
			}
			if (num3 != 0)
			{
				return new Op[]
				{
					OpHandlerData.LegacyOps[num - 1],
					OpHandlerData.LegacyOps[num2 - 1],
					OpHandlerData.LegacyOps[num3 - 1]
				};
			}
			if (num2 != 0)
			{
				return new Op[]
				{
					OpHandlerData.LegacyOps[num - 1],
					OpHandlerData.LegacyOps[num2 - 1]
				};
			}
			if (num != 0)
			{
				return new Op[] { OpHandlerData.LegacyOps[num - 1] };
			}
			return Array2.Empty<Op>();
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x0006EC98 File Offset: 0x0006CE98
		public LegacyHandler(EncFlags1 encFlags1, EncFlags2 encFlags2, EncFlags3 encFlags3)
			: base(encFlags2, encFlags3, false, null, LegacyHandler.CreateOps(encFlags1))
		{
			switch ((encFlags2 >> 17) & EncFlags2.TableMask)
			{
			case EncFlags2.None:
				this.tableByte1 = 0U;
				this.tableByte2 = 0U;
				break;
			case (EncFlags2)1U:
				this.tableByte1 = 15U;
				this.tableByte2 = 0U;
				break;
			case (EncFlags2)2U:
				this.tableByte1 = 15U;
				this.tableByte2 = 56U;
				break;
			case EncFlags2.MandatoryPrefixMask:
				this.tableByte1 = 15U;
				this.tableByte2 = 58U;
				break;
			default:
				throw new InvalidOperationException();
			}
			uint num;
			switch ((encFlags2 >> 20) & EncFlags2.MandatoryPrefixMask)
			{
			case EncFlags2.None:
				num = 0U;
				break;
			case (EncFlags2)1U:
				num = 102U;
				break;
			case (EncFlags2)2U:
				num = 243U;
				break;
			case EncFlags2.MandatoryPrefixMask:
				num = 242U;
				break;
			default:
				throw new InvalidOperationException();
			}
			this.mandatoryPrefix = num;
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x0006ED64 File Offset: 0x0006CF64
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction)
		{
			uint num = this.mandatoryPrefix;
			encoder.WritePrefixes(in instruction, num != 243U);
			if (num != 0U)
			{
				encoder.WriteByteInternal(num);
			}
			num = (uint)encoder.EncoderFlags;
			num &= 79U;
			if (num != 0U)
			{
				if ((encoder.EncoderFlags & EncoderFlags.HighLegacy8BitRegs) != EncoderFlags.None)
				{
					encoder.ErrorMessage = "Registers AH, CH, DH, BH can't be used if there's a REX prefix. Use AL, CL, DL, BL, SPL, BPL, SIL, DIL, R8L-R15L instead.";
				}
				num |= 64U;
				encoder.WriteByteInternal(num);
			}
			if ((num = this.tableByte1) != 0U)
			{
				encoder.WriteByteInternal(num);
				if ((num = this.tableByte2) != 0U)
				{
					encoder.WriteByteInternal(num);
				}
			}
		}

		// Token: 0x0400338F RID: 13199
		private readonly uint tableByte1;

		// Token: 0x04003390 RID: 13200
		private readonly uint tableByte2;

		// Token: 0x04003391 RID: 13201
		private readonly uint mandatoryPrefix;
	}
}
