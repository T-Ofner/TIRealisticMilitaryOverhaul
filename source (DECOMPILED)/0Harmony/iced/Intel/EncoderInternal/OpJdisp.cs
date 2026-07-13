using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000669 RID: 1641
	internal sealed class OpJdisp : Op
	{
		// Token: 0x0600229B RID: 8859 RVA: 0x0006FFAA File Offset: 0x0006E1AA
		public OpJdisp(int displSize)
		{
			this.displSize = displSize;
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x0006FFB9 File Offset: 0x0006E1B9
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.AddBranchDisp(this.displSize, in instruction, operand);
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x0006FFC9 File Offset: 0x0006E1C9
		public override OpKind GetNearBranchOpKind()
		{
			if (this.displSize != 2)
			{
				return OpKind.NearBranch32;
			}
			return OpKind.NearBranch16;
		}

		// Token: 0x04003458 RID: 13400
		private readonly int displSize;
	}
}
