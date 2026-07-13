using System;

namespace System.Runtime
{
	// Token: 0x020006B4 RID: 1716
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	public sealed class TargetedPatchingOptOutAttribute : Attribute
	{
		// Token: 0x06004964 RID: 18788 RVA: 0x00107CD3 File Offset: 0x00105ED3
		public TargetedPatchingOptOutAttribute(string reason)
		{
			this.m_reason = reason;
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06004965 RID: 18789 RVA: 0x00107CE2 File Offset: 0x00105EE2
		public string Reason
		{
			get
			{
				return this.m_reason;
			}
		}

		// Token: 0x06004966 RID: 18790 RVA: 0x00002180 File Offset: 0x00000380
		private TargetedPatchingOptOutAttribute()
		{
		}

		// Token: 0x04002674 RID: 9844
		private string m_reason;
	}
}
