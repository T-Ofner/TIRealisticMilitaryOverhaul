using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x0200095E RID: 2398
	public struct EventRegistrationToken
	{
		// Token: 0x06005938 RID: 22840 RVA: 0x0012AEF2 File Offset: 0x001290F2
		internal EventRegistrationToken(ulong value)
		{
			this.m_value = value;
		}

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06005939 RID: 22841 RVA: 0x0012AEFB File Offset: 0x001290FB
		internal ulong Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x0600593A RID: 22842 RVA: 0x0012AF03 File Offset: 0x00129103
		public static bool operator ==(EventRegistrationToken left, EventRegistrationToken right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600593B RID: 22843 RVA: 0x0012AF18 File Offset: 0x00129118
		public static bool operator !=(EventRegistrationToken left, EventRegistrationToken right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0600593C RID: 22844 RVA: 0x0012AF30 File Offset: 0x00129130
		public override bool Equals(object obj)
		{
			return obj is EventRegistrationToken && ((EventRegistrationToken)obj).Value == this.Value;
		}

		// Token: 0x0600593D RID: 22845 RVA: 0x0012AF5D File Offset: 0x0012915D
		public override int GetHashCode()
		{
			return this.m_value.GetHashCode();
		}

		// Token: 0x04002E0D RID: 11789
		internal ulong m_value;
	}
}
