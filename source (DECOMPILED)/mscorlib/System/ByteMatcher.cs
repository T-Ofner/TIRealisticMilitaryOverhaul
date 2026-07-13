using System;
using System.Collections;

namespace System
{
	// Token: 0x02000236 RID: 566
	internal class ByteMatcher
	{
		// Token: 0x06001B08 RID: 6920 RVA: 0x00066942 File Offset: 0x00064B42
		public void AddMapping(TermInfoStrings key, byte[] val)
		{
			if (val.Length == 0)
			{
				return;
			}
			this.map[val] = key;
			this.starts[(int)val[0]] = true;
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x00002194 File Offset: 0x00000394
		public void Sort()
		{
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x00066974 File Offset: 0x00064B74
		public bool StartsWith(int c)
		{
			return this.starts[c] != null;
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x0006698C File Offset: 0x00064B8C
		public TermInfoStrings Match(char[] buffer, int offset, int length, out int used)
		{
			foreach (object obj in this.map.Keys)
			{
				byte[] array = (byte[])obj;
				int num = 0;
				while (num < array.Length && num < length && (char)array[num] == buffer[offset + num])
				{
					if (array.Length - 1 == num)
					{
						used = array.Length;
						return (TermInfoStrings)this.map[array];
					}
					num++;
				}
			}
			used = 0;
			return (TermInfoStrings)(-1);
		}

		// Token: 0x04000D84 RID: 3460
		private Hashtable map = new Hashtable();

		// Token: 0x04000D85 RID: 3461
		private Hashtable starts = new Hashtable();
	}
}
