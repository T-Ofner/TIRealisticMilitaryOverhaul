using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A38 RID: 2616
	internal sealed class ObjectEqualityComparer : IEqualityComparer
	{
		// Token: 0x0600607B RID: 24699 RVA: 0x00002111 File Offset: 0x00000311
		private ObjectEqualityComparer()
		{
		}

		// Token: 0x0600607C RID: 24700 RVA: 0x0013E0D7 File Offset: 0x0013C2D7
		int IEqualityComparer.GetHashCode(object obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.GetHashCode();
		}

		// Token: 0x0600607D RID: 24701 RVA: 0x0013E0E4 File Offset: 0x0013C2E4
		bool IEqualityComparer.Equals(object x, object y)
		{
			if (x == null)
			{
				return y == null;
			}
			return y != null && x.Equals(y);
		}

		// Token: 0x04003089 RID: 12425
		internal static readonly ObjectEqualityComparer Default = new ObjectEqualityComparer();
	}
}
