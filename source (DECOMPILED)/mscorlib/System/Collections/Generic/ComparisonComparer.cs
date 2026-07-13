using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A3D RID: 2621
	[Serializable]
	internal class ComparisonComparer<T> : Comparer<T>
	{
		// Token: 0x06006091 RID: 24721 RVA: 0x0013E2F5 File Offset: 0x0013C4F5
		public ComparisonComparer(Comparison<T> comparison)
		{
			this._comparison = comparison;
		}

		// Token: 0x06006092 RID: 24722 RVA: 0x0013E304 File Offset: 0x0013C504
		public override int Compare(T x, T y)
		{
			return this._comparison(x, y);
		}

		// Token: 0x0400308B RID: 12427
		private readonly Comparison<T> _comparison;
	}
}
