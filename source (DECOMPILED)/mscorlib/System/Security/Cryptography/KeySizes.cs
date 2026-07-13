using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200064D RID: 1613
	[ComVisible(true)]
	public sealed class KeySizes
	{
		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x060045D3 RID: 17875 RVA: 0x000F54E0 File Offset: 0x000F36E0
		public int MinSize
		{
			get
			{
				return this.m_minSize;
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x060045D4 RID: 17876 RVA: 0x000F54E8 File Offset: 0x000F36E8
		public int MaxSize
		{
			get
			{
				return this.m_maxSize;
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x060045D5 RID: 17877 RVA: 0x000F54F0 File Offset: 0x000F36F0
		public int SkipSize
		{
			get
			{
				return this.m_skipSize;
			}
		}

		// Token: 0x060045D6 RID: 17878 RVA: 0x000F54F8 File Offset: 0x000F36F8
		public KeySizes(int minSize, int maxSize, int skipSize)
		{
			this.m_minSize = minSize;
			this.m_maxSize = maxSize;
			this.m_skipSize = skipSize;
		}

		// Token: 0x060045D7 RID: 17879 RVA: 0x000F5518 File Offset: 0x000F3718
		internal bool IsLegal(int keySize)
		{
			int num = keySize - this.MinSize;
			bool flag = num >= 0 && keySize <= this.MaxSize;
			if (this.SkipSize != 0)
			{
				return flag && num % this.SkipSize == 0;
			}
			return flag;
		}

		// Token: 0x060045D8 RID: 17880 RVA: 0x000F555C File Offset: 0x000F375C
		internal static bool IsLegalKeySize(KeySizes[] legalKeys, int size)
		{
			for (int i = 0; i < legalKeys.Length; i++)
			{
				if (legalKeys[i].IsLegal(size))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040023E5 RID: 9189
		private int m_minSize;

		// Token: 0x040023E6 RID: 9190
		private int m_maxSize;

		// Token: 0x040023E7 RID: 9191
		private int m_skipSize;
	}
}
