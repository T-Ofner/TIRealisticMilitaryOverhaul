using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A3C RID: 2620
	[Serializable]
	internal class ObjectComparer<T> : Comparer<T>
	{
		// Token: 0x0600608D RID: 24717 RVA: 0x0013E2D2 File Offset: 0x0013C4D2
		public override int Compare(T x, T y)
		{
			return Comparer.Default.Compare(x, y);
		}

		// Token: 0x0600608E RID: 24718 RVA: 0x0013E2EA File Offset: 0x0013C4EA
		public override bool Equals(object obj)
		{
			return obj is ObjectComparer<T>;
		}

		// Token: 0x0600608F RID: 24719 RVA: 0x0013E26A File Offset: 0x0013C46A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
