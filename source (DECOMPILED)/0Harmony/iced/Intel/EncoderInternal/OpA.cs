using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200066A RID: 1642
	internal sealed class OpA : Op
	{
		// Token: 0x0600229E RID: 8862 RVA: 0x0006FFD7 File Offset: 0x0006E1D7
		public OpA(int size)
		{
			this.size = size;
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x0006FFE6 File Offset: 0x0006E1E6
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.AddFarBranch(in instruction, operand, this.size);
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x0006FFF6 File Offset: 0x0006E1F6
		public override OpKind GetFarBranchOpKind()
		{
			if (this.size != 2)
			{
				return OpKind.FarBranch32;
			}
			return OpKind.FarBranch16;
		}

		// Token: 0x04003459 RID: 13401
		private readonly int size;
	}
}
