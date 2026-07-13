using System;

namespace System.Threading.Tasks
{
	// Token: 0x020004D5 RID: 1237
	public class ParallelOptions
	{
		// Token: 0x06003969 RID: 14697 RVA: 0x000CF63E File Offset: 0x000CD83E
		public ParallelOptions()
		{
			this.m_scheduler = TaskScheduler.Default;
			this.m_maxDegreeOfParallelism = -1;
			this.m_cancellationToken = CancellationToken.None;
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x0600396A RID: 14698 RVA: 0x000CF663 File Offset: 0x000CD863
		// (set) Token: 0x0600396B RID: 14699 RVA: 0x000CF66B File Offset: 0x000CD86B
		public TaskScheduler TaskScheduler
		{
			get
			{
				return this.m_scheduler;
			}
			set
			{
				this.m_scheduler = value;
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x0600396C RID: 14700 RVA: 0x000CF674 File Offset: 0x000CD874
		internal TaskScheduler EffectiveTaskScheduler
		{
			get
			{
				if (this.m_scheduler == null)
				{
					return TaskScheduler.Current;
				}
				return this.m_scheduler;
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x0600396D RID: 14701 RVA: 0x000CF68A File Offset: 0x000CD88A
		// (set) Token: 0x0600396E RID: 14702 RVA: 0x000CF692 File Offset: 0x000CD892
		public int MaxDegreeOfParallelism
		{
			get
			{
				return this.m_maxDegreeOfParallelism;
			}
			set
			{
				if (value == 0 || value < -1)
				{
					throw new ArgumentOutOfRangeException("MaxDegreeOfParallelism");
				}
				this.m_maxDegreeOfParallelism = value;
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x0600396F RID: 14703 RVA: 0x000CF6AD File Offset: 0x000CD8AD
		// (set) Token: 0x06003970 RID: 14704 RVA: 0x000CF6B5 File Offset: 0x000CD8B5
		public CancellationToken CancellationToken
		{
			get
			{
				return this.m_cancellationToken;
			}
			set
			{
				this.m_cancellationToken = value;
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06003971 RID: 14705 RVA: 0x000CF6C0 File Offset: 0x000CD8C0
		internal int EffectiveMaxConcurrencyLevel
		{
			get
			{
				int num = this.MaxDegreeOfParallelism;
				int maximumConcurrencyLevel = this.EffectiveTaskScheduler.MaximumConcurrencyLevel;
				if (maximumConcurrencyLevel > 0 && maximumConcurrencyLevel != 2147483647)
				{
					num = ((num == -1) ? maximumConcurrencyLevel : Math.Min(maximumConcurrencyLevel, num));
				}
				return num;
			}
		}

		// Token: 0x04001DFB RID: 7675
		private TaskScheduler m_scheduler;

		// Token: 0x04001DFC RID: 7676
		private int m_maxDegreeOfParallelism;

		// Token: 0x04001DFD RID: 7677
		private CancellationToken m_cancellationToken;
	}
}
