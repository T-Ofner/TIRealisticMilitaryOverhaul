using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A3B RID: 2619
	[Serializable]
	internal class NullableComparer<T> : Comparer<T?> where T : struct, IComparable<T>
	{
		// Token: 0x06006089 RID: 24713 RVA: 0x0013E284 File Offset: 0x0013C484
		public override int Compare(T? x, T? y)
		{
			if (x != null)
			{
				if (y != null)
				{
					return x.value.CompareTo(y.value);
				}
				return 1;
			}
			else
			{
				if (y != null)
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x0600608A RID: 24714 RVA: 0x0013E2BF File Offset: 0x0013C4BF
		public override bool Equals(object obj)
		{
			return obj is NullableComparer<T>;
		}

		// Token: 0x0600608B RID: 24715 RVA: 0x0013E26A File Offset: 0x0013C46A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
