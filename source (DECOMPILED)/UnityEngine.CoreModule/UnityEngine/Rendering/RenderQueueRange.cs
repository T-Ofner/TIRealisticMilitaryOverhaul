using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003CC RID: 972
	public struct RenderQueueRange : IEquatable<RenderQueueRange>
	{
		// Token: 0x060020C7 RID: 8391 RVA: 0x00037314 File Offset: 0x00035514
		public RenderQueueRange(int lowerBound, int upperBound)
		{
			bool flag = lowerBound < 0 || lowerBound > 5000;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("lowerBound", lowerBound, string.Format("The lower bound must be at least {0} and at most {1}.", 0, 5000));
			}
			bool flag2 = upperBound < 0 || upperBound > 5000;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("upperBound", upperBound, string.Format("The upper bound must be at least {0} and at most {1}.", 0, 5000));
			}
			this.m_LowerBound = lowerBound;
			this.m_UpperBound = upperBound;
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x000373AC File Offset: 0x000355AC
		public static RenderQueueRange all
		{
			get
			{
				return new RenderQueueRange
				{
					m_LowerBound = 0,
					m_UpperBound = 5000
				};
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x060020C9 RID: 8393 RVA: 0x000373D8 File Offset: 0x000355D8
		public static RenderQueueRange opaque
		{
			get
			{
				return new RenderQueueRange
				{
					m_LowerBound = 0,
					m_UpperBound = 2500
				};
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x00037404 File Offset: 0x00035604
		public static RenderQueueRange transparent
		{
			get
			{
				return new RenderQueueRange
				{
					m_LowerBound = 2501,
					m_UpperBound = 5000
				};
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x060020CB RID: 8395 RVA: 0x00037434 File Offset: 0x00035634
		// (set) Token: 0x060020CC RID: 8396 RVA: 0x0003744C File Offset: 0x0003564C
		public int lowerBound
		{
			get
			{
				return this.m_LowerBound;
			}
			set
			{
				bool flag = value < 0 || value > 5000;
				if (flag)
				{
					throw new ArgumentOutOfRangeException(string.Format("The lower bound must be at least {0} and at most {1}.", 0, 5000));
				}
				this.m_LowerBound = value;
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x060020CD RID: 8397 RVA: 0x00037494 File Offset: 0x00035694
		// (set) Token: 0x060020CE RID: 8398 RVA: 0x000374AC File Offset: 0x000356AC
		public int upperBound
		{
			get
			{
				return this.m_UpperBound;
			}
			set
			{
				bool flag = value < 0 || value > 5000;
				if (flag)
				{
					throw new ArgumentOutOfRangeException(string.Format("The upper bound must be at least {0} and at most {1}.", 0, 5000));
				}
				this.m_UpperBound = value;
			}
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x000374F4 File Offset: 0x000356F4
		public bool Equals(RenderQueueRange other)
		{
			return this.m_LowerBound == other.m_LowerBound && this.m_UpperBound == other.m_UpperBound;
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x00037528 File Offset: 0x00035728
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is RenderQueueRange && this.Equals((RenderQueueRange)obj);
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x00037560 File Offset: 0x00035760
		public override int GetHashCode()
		{
			return (this.m_LowerBound * 397) ^ this.m_UpperBound;
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x00037588 File Offset: 0x00035788
		public static bool operator ==(RenderQueueRange left, RenderQueueRange right)
		{
			return left.Equals(right);
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x000375A4 File Offset: 0x000357A4
		public static bool operator !=(RenderQueueRange left, RenderQueueRange right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000C26 RID: 3110
		private int m_LowerBound;

		// Token: 0x04000C27 RID: 3111
		private int m_UpperBound;

		// Token: 0x04000C28 RID: 3112
		private const int k_MinimumBound = 0;

		// Token: 0x04000C29 RID: 3113
		public static readonly int minimumBound = 0;

		// Token: 0x04000C2A RID: 3114
		private const int k_MaximumBound = 5000;

		// Token: 0x04000C2B RID: 3115
		public static readonly int maximumBound = 5000;
	}
}
