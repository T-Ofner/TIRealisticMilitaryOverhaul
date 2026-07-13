using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000654 RID: 1620
	internal abstract class Op
	{
		// Token: 0x06002264 RID: 8804
		[NullableContext(1)]
		public abstract void Encode(Encoder encoder, in Instruction instruction, int operand);

		// Token: 0x06002265 RID: 8805 RVA: 0x0006F76E File Offset: 0x0006D96E
		public virtual OpKind GetImmediateOpKind()
		{
			return (OpKind)(-1);
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x0006F76E File Offset: 0x0006D96E
		public virtual OpKind GetNearBranchOpKind()
		{
			return (OpKind)(-1);
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x0006F76E File Offset: 0x0006D96E
		public virtual OpKind GetFarBranchOpKind()
		{
			return (OpKind)(-1);
		}
	}
}
