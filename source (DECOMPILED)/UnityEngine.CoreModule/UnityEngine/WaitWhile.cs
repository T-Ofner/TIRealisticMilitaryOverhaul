using System;

namespace UnityEngine
{
	// Token: 0x0200020D RID: 525
	public sealed class WaitWhile : CustomYieldInstruction
	{
		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001650 RID: 5712 RVA: 0x00024434 File Offset: 0x00022634
		public override bool keepWaiting
		{
			get
			{
				return this.m_Predicate();
			}
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00024451 File Offset: 0x00022651
		public WaitWhile(Func<bool> predicate)
		{
			this.m_Predicate = predicate;
		}

		// Token: 0x04000798 RID: 1944
		private Func<bool> m_Predicate;
	}
}
