using System;

namespace Iced.Intel.BlockEncoderInternal
{
	// Token: 0x020007AA RID: 1962
	internal sealed class BlockData
	{
		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06002549 RID: 9545 RVA: 0x00080FCD File Offset: 0x0007F1CD
		public ulong Address
		{
			get
			{
				if (!this.IsValid)
				{
					ThrowHelper.ThrowInvalidOperationException();
				}
				if (!this.__dont_use_address_initd)
				{
					ThrowHelper.ThrowInvalidOperationException();
				}
				return this.__dont_use_address;
			}
		}

		// Token: 0x0400388A RID: 14474
		internal ulong __dont_use_address;

		// Token: 0x0400388B RID: 14475
		internal bool __dont_use_address_initd;

		// Token: 0x0400388C RID: 14476
		public bool IsValid;

		// Token: 0x0400388D RID: 14477
		public ulong Data;
	}
}
