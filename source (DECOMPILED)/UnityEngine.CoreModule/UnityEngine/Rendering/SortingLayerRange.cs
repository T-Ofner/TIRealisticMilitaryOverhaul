using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003D8 RID: 984
	public struct SortingLayerRange : IEquatable<SortingLayerRange>
	{
		// Token: 0x0600217D RID: 8573 RVA: 0x00038922 File Offset: 0x00036B22
		public SortingLayerRange(short lowerBound, short upperBound)
		{
			this.m_LowerBound = lowerBound;
			this.m_UpperBound = upperBound;
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x0600217E RID: 8574 RVA: 0x00038934 File Offset: 0x00036B34
		// (set) Token: 0x0600217F RID: 8575 RVA: 0x0003894C File Offset: 0x00036B4C
		public short lowerBound
		{
			get
			{
				return this.m_LowerBound;
			}
			set
			{
				this.m_LowerBound = value;
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x00038958 File Offset: 0x00036B58
		// (set) Token: 0x06002181 RID: 8577 RVA: 0x00038970 File Offset: 0x00036B70
		public short upperBound
		{
			get
			{
				return this.m_UpperBound;
			}
			set
			{
				this.m_UpperBound = value;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06002182 RID: 8578 RVA: 0x0003897C File Offset: 0x00036B7C
		public static SortingLayerRange all
		{
			get
			{
				return new SortingLayerRange
				{
					m_LowerBound = short.MinValue,
					m_UpperBound = short.MaxValue
				};
			}
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x000389AC File Offset: 0x00036BAC
		public bool Equals(SortingLayerRange other)
		{
			return this.m_LowerBound == other.m_LowerBound && this.m_UpperBound == other.m_UpperBound;
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x000389E0 File Offset: 0x00036BE0
		public override bool Equals(object obj)
		{
			bool flag = !(obj is SortingLayerRange);
			return !flag && this.Equals((SortingLayerRange)obj);
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x00038A14 File Offset: 0x00036C14
		public static bool operator !=(SortingLayerRange lhs, SortingLayerRange rhs)
		{
			return !lhs.Equals(rhs);
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x00038A34 File Offset: 0x00036C34
		public static bool operator ==(SortingLayerRange lhs, SortingLayerRange rhs)
		{
			return lhs.Equals(rhs);
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x00038A50 File Offset: 0x00036C50
		public override int GetHashCode()
		{
			return ((int)this.m_UpperBound << 16) | ((int)this.m_LowerBound & 65535);
		}

		// Token: 0x04000C5E RID: 3166
		private short m_LowerBound;

		// Token: 0x04000C5F RID: 3167
		private short m_UpperBound;
	}
}
