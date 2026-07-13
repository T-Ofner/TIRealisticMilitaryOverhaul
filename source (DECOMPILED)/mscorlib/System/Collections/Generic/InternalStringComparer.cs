using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A4C RID: 2636
	[Serializable]
	internal sealed class InternalStringComparer : EqualityComparer<string>
	{
		// Token: 0x060060D6 RID: 24790 RVA: 0x0013E0D7 File Offset: 0x0013C2D7
		public override int GetHashCode(string obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.GetHashCode();
		}

		// Token: 0x060060D7 RID: 24791 RVA: 0x0013EC50 File Offset: 0x0013CE50
		public override bool Equals(string x, string y)
		{
			if (x == null)
			{
				return y == null;
			}
			return x == y || x.Equals(y);
		}

		// Token: 0x060060D8 RID: 24792 RVA: 0x0013EC68 File Offset: 0x0013CE68
		internal override int IndexOf(string[] array, string value, int startIndex, int count)
		{
			int num = startIndex + count;
			for (int i = startIndex; i < num; i++)
			{
				if (Array.UnsafeLoad<string>(array, i) == value)
				{
					return i;
				}
			}
			return -1;
		}
	}
}
