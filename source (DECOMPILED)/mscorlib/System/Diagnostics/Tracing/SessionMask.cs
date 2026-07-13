using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B10 RID: 2832
	internal struct SessionMask
	{
		// Token: 0x060065C4 RID: 26052 RVA: 0x0014E3C4 File Offset: 0x0014C5C4
		public SessionMask(SessionMask m)
		{
			this.m_mask = m.m_mask;
		}

		// Token: 0x060065C5 RID: 26053 RVA: 0x0014E3D2 File Offset: 0x0014C5D2
		public SessionMask(uint mask = 0U)
		{
			this.m_mask = mask & 15U;
		}

		// Token: 0x060065C6 RID: 26054 RVA: 0x0014E3DE File Offset: 0x0014C5DE
		public bool IsEqualOrSupersetOf(SessionMask m)
		{
			return (this.m_mask | m.m_mask) == this.m_mask;
		}

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x060065C7 RID: 26055 RVA: 0x0014E3F5 File Offset: 0x0014C5F5
		public static SessionMask All
		{
			get
			{
				return new SessionMask(15U);
			}
		}

		// Token: 0x060065C8 RID: 26056 RVA: 0x0014E3FE File Offset: 0x0014C5FE
		public static SessionMask FromId(int perEventSourceSessionId)
		{
			return new SessionMask(1U << perEventSourceSessionId);
		}

		// Token: 0x060065C9 RID: 26057 RVA: 0x0014E40B File Offset: 0x0014C60B
		public ulong ToEventKeywords()
		{
			return (ulong)this.m_mask << 44;
		}

		// Token: 0x060065CA RID: 26058 RVA: 0x0014E417 File Offset: 0x0014C617
		public static SessionMask FromEventKeywords(ulong m)
		{
			return new SessionMask((uint)(m >> 44));
		}

		// Token: 0x17001226 RID: 4646
		public bool this[int perEventSourceSessionId]
		{
			get
			{
				return ((ulong)this.m_mask & (ulong)(1L << (perEventSourceSessionId & 31))) > 0UL;
			}
			set
			{
				if (value)
				{
					this.m_mask |= 1U << perEventSourceSessionId;
					return;
				}
				this.m_mask &= ~(1U << perEventSourceSessionId);
			}
		}

		// Token: 0x060065CD RID: 26061 RVA: 0x0014E465 File Offset: 0x0014C665
		public static SessionMask operator |(SessionMask m1, SessionMask m2)
		{
			return new SessionMask(m1.m_mask | m2.m_mask);
		}

		// Token: 0x060065CE RID: 26062 RVA: 0x0014E479 File Offset: 0x0014C679
		public static SessionMask operator &(SessionMask m1, SessionMask m2)
		{
			return new SessionMask(m1.m_mask & m2.m_mask);
		}

		// Token: 0x060065CF RID: 26063 RVA: 0x0014E48D File Offset: 0x0014C68D
		public static SessionMask operator ^(SessionMask m1, SessionMask m2)
		{
			return new SessionMask(m1.m_mask ^ m2.m_mask);
		}

		// Token: 0x060065D0 RID: 26064 RVA: 0x0014E4A1 File Offset: 0x0014C6A1
		public static SessionMask operator ~(SessionMask m)
		{
			return new SessionMask(15U & ~m.m_mask);
		}

		// Token: 0x060065D1 RID: 26065 RVA: 0x0014E4B2 File Offset: 0x0014C6B2
		public static explicit operator ulong(SessionMask m)
		{
			return (ulong)m.m_mask;
		}

		// Token: 0x060065D2 RID: 26066 RVA: 0x0014E4BB File Offset: 0x0014C6BB
		public static explicit operator uint(SessionMask m)
		{
			return m.m_mask;
		}

		// Token: 0x040032B0 RID: 12976
		private uint m_mask;

		// Token: 0x040032B1 RID: 12977
		internal const int SHIFT_SESSION_TO_KEYWORD = 44;

		// Token: 0x040032B2 RID: 12978
		internal const uint MASK = 15U;

		// Token: 0x040032B3 RID: 12979
		internal const uint MAX = 4U;
	}
}
