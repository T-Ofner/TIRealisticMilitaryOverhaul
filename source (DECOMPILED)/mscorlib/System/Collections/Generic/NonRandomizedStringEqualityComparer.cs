using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A37 RID: 2615
	[Serializable]
	internal sealed class NonRandomizedStringEqualityComparer : EqualityComparer<string>
	{
		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x06006077 RID: 24695 RVA: 0x0013E0A8 File Offset: 0x0013C2A8
		internal new static IEqualityComparer<string> Default
		{
			get
			{
				IEqualityComparer<string> equalityComparer;
				if ((equalityComparer = NonRandomizedStringEqualityComparer.s_nonRandomizedComparer) == null)
				{
					equalityComparer = (NonRandomizedStringEqualityComparer.s_nonRandomizedComparer = new NonRandomizedStringEqualityComparer());
				}
				return equalityComparer;
			}
		}

		// Token: 0x06006078 RID: 24696 RVA: 0x00077F0F File Offset: 0x0007610F
		public sealed override bool Equals(string x, string y)
		{
			return string.Equals(x, y);
		}

		// Token: 0x06006079 RID: 24697 RVA: 0x0013E0C2 File Offset: 0x0013C2C2
		public sealed override int GetHashCode(string obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.GetLegacyNonRandomizedHashCode();
		}

		// Token: 0x04003088 RID: 12424
		private static volatile IEqualityComparer<string> s_nonRandomizedComparer;
	}
}
