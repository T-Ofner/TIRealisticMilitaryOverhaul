using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000655 RID: 1621
	internal sealed class OpModRM_rm_mem_only : Op
	{
		// Token: 0x06002269 RID: 8809 RVA: 0x0006F771 File Offset: 0x0006D971
		public OpModRM_rm_mem_only(bool mustUseSib)
		{
			this.mustUseSib = mustUseSib;
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x0006F780 File Offset: 0x0006D980
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			if (this.mustUseSib)
			{
				encoder.EncoderFlags |= EncoderFlags.MustUseSib;
			}
			encoder.AddRegOrMem(in instruction, operand, Register.None, Register.None, true, false);
		}

		// Token: 0x04003445 RID: 13381
		private readonly bool mustUseSib;
	}
}
