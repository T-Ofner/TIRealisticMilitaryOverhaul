using System;
using System.Security;

namespace System.Threading.Tasks
{
	// Token: 0x02000506 RID: 1286
	internal class StackGuard
	{
		// Token: 0x06003B12 RID: 15122 RVA: 0x000D64BC File Offset: 0x000D46BC
		[SecuritySafeCritical]
		internal bool TryBeginInliningScope()
		{
			if (this.m_inliningDepth < 20 || this.CheckForSufficientStack())
			{
				this.m_inliningDepth++;
				return true;
			}
			return false;
		}

		// Token: 0x06003B13 RID: 15123 RVA: 0x000D64E1 File Offset: 0x000D46E1
		internal void EndInliningScope()
		{
			this.m_inliningDepth--;
			if (this.m_inliningDepth < 0)
			{
				this.m_inliningDepth = 0;
			}
		}

		// Token: 0x06003B14 RID: 15124 RVA: 0x00003B29 File Offset: 0x00001D29
		[SecurityCritical]
		private bool CheckForSufficientStack()
		{
			return true;
		}

		// Token: 0x04001EE0 RID: 7904
		private int m_inliningDepth;

		// Token: 0x04001EE1 RID: 7905
		private const int MAX_UNCHECKED_INLINING_DEPTH = 20;
	}
}
