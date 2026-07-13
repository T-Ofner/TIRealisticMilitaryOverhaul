using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000642 RID: 1602
	internal sealed class XopHandler : OpCodeHandler
	{
		// Token: 0x06002257 RID: 8791 RVA: 0x0006F074 File Offset: 0x0006D274
		private static Op[] CreateOps(EncFlags1 encFlags1)
		{
			int num = (int)(encFlags1 & EncFlags1.XOP_OpMask);
			int num2 = (int)((encFlags1 >> 5) & EncFlags1.XOP_OpMask);
			int num3 = (int)((encFlags1 >> 10) & EncFlags1.XOP_OpMask);
			int num4 = (int)((encFlags1 >> 15) & EncFlags1.XOP_OpMask);
			if (num4 != 0)
			{
				return new Op[]
				{
					OpHandlerData.XopOps[num - 1],
					OpHandlerData.XopOps[num2 - 1],
					OpHandlerData.XopOps[num3 - 1],
					OpHandlerData.XopOps[num4 - 1]
				};
			}
			if (num3 != 0)
			{
				return new Op[]
				{
					OpHandlerData.XopOps[num - 1],
					OpHandlerData.XopOps[num2 - 1],
					OpHandlerData.XopOps[num3 - 1]
				};
			}
			if (num2 != 0)
			{
				return new Op[]
				{
					OpHandlerData.XopOps[num - 1],
					OpHandlerData.XopOps[num2 - 1]
				};
			}
			if (num != 0)
			{
				return new Op[] { OpHandlerData.XopOps[num - 1] };
			}
			return Array2.Empty<Op>();
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x0006F144 File Offset: 0x0006D344
		public XopHandler(EncFlags1 encFlags1, EncFlags2 encFlags2, EncFlags3 encFlags3)
			: base(encFlags2, encFlags3, false, null, XopHandler.CreateOps(encFlags1))
		{
			this.table = (uint)(8U + ((encFlags2 >> 17) & EncFlags2.TableMask));
			LBit lbit = (LBit)((encFlags2 >> 24) & EncFlags2.TableMask);
			if (lbit == LBit.L1 || lbit == LBit.L256)
			{
				this.lastByte = 4U;
			}
			if (((encFlags2 >> 22) & EncFlags2.MandatoryPrefixMask) == (EncFlags2)1U)
			{
				this.lastByte |= 128U;
			}
			this.lastByte |= (uint)((encFlags2 >> 20) & EncFlags2.MandatoryPrefixMask);
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x0006F1B4 File Offset: 0x0006D3B4
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction)
		{
			encoder.WritePrefixes(in instruction, true);
			encoder.WriteByteInternal(143U);
			uint encoderFlags = (uint)encoder.EncoderFlags;
			uint num = this.table;
			num |= (~encoderFlags & 7U) << 5;
			encoder.WriteByteInternal(num);
			num = this.lastByte;
			num |= (~encoderFlags >> 24) & 120U;
			encoder.WriteByteInternal(num);
		}

		// Token: 0x04003397 RID: 13207
		private readonly uint table;

		// Token: 0x04003398 RID: 13208
		private readonly uint lastByte;
	}
}
