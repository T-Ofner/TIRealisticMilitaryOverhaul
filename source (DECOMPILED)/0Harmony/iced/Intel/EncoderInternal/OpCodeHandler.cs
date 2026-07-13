using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200063C RID: 1596
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class OpCodeHandler
	{
		// Token: 0x06002248 RID: 8776 RVA: 0x0006EA04 File Offset: 0x0006CC04
		protected OpCodeHandler(EncFlags2 encFlags2, EncFlags3 encFlags3, bool isSpecialInstr, [Nullable(2)] TryConvertToDisp8N tryConvertToDisp8N, Op[] operands)
		{
			this.EncFlags3 = encFlags3;
			this.OpCode = OpCodeHandler.GetOpCode(encFlags2);
			this.Is2ByteOpCode = (encFlags2 & EncFlags2.OpCodeIs2Bytes) > EncFlags2.None;
			this.GroupIndex = (int)(((encFlags2 & (EncFlags2)2147483648U) == EncFlags2.None) ? ((EncFlags2)4294967295U) : ((encFlags2 >> 27) & EncFlags2.TableMask));
			this.RmGroupIndex = (int)(((encFlags3 & EncFlags3.HasRmGroupIndex) == EncFlags3.None) ? ((EncFlags2)4294967295U) : ((encFlags2 >> 27) & EncFlags2.TableMask));
			this.IsSpecialInstr = isSpecialInstr;
			this.OpSize = (CodeSize)((encFlags3 >> 3) & EncFlags3.OperandSizeShift);
			this.AddrSize = (CodeSize)((encFlags3 >> 5) & EncFlags3.OperandSizeShift);
			this.TryConvertToDisp8N = tryConvertToDisp8N;
			this.Operands = operands;
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x0006EA97 File Offset: 0x0006CC97
		protected static uint GetOpCode(EncFlags2 encFlags2)
		{
			return (uint)((ushort)encFlags2);
		}

		// Token: 0x0600224A RID: 8778
		public abstract void Encode(Encoder encoder, in Instruction instruction);

		// Token: 0x04003382 RID: 13186
		internal readonly uint OpCode;

		// Token: 0x04003383 RID: 13187
		internal readonly bool Is2ByteOpCode;

		// Token: 0x04003384 RID: 13188
		internal readonly int GroupIndex;

		// Token: 0x04003385 RID: 13189
		internal readonly int RmGroupIndex;

		// Token: 0x04003386 RID: 13190
		internal readonly bool IsSpecialInstr;

		// Token: 0x04003387 RID: 13191
		internal readonly EncFlags3 EncFlags3;

		// Token: 0x04003388 RID: 13192
		internal readonly CodeSize OpSize;

		// Token: 0x04003389 RID: 13193
		internal readonly CodeSize AddrSize;

		// Token: 0x0400338A RID: 13194
		[Nullable(2)]
		internal readonly TryConvertToDisp8N TryConvertToDisp8N;

		// Token: 0x0400338B RID: 13195
		internal readonly Op[] Operands;
	}
}
