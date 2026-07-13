using System;
using System.Text.RegularExpressions;

namespace Zenject
{
	// Token: 0x02000171 RID: 369
	public class ProfileBlock : IDisposable
	{
		// Token: 0x0600077B RID: 1915 RVA: 0x00013FA4 File Offset: 0x000121A4
		private ProfileBlock(string sampleName, bool rootBlock)
		{
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00013FAC File Offset: 0x000121AC
		private ProfileBlock(string sampleName)
			: this(sampleName, false)
		{
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00013FB6 File Offset: 0x000121B6
		// (set) Token: 0x0600077E RID: 1918 RVA: 0x00013FBD File Offset: 0x000121BD
		public static Regex ProfilePattern { get; set; }

		// Token: 0x0600077F RID: 1919 RVA: 0x00013FC5 File Offset: 0x000121C5
		public static ProfileBlock Start()
		{
			return null;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00013FC8 File Offset: 0x000121C8
		public static ProfileBlock Start(string sampleNameFormat, object obj1, object obj2)
		{
			return null;
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00013FCB File Offset: 0x000121CB
		public static ProfileBlock Start(string sampleNameFormat, object obj)
		{
			return null;
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00013FCE File Offset: 0x000121CE
		public static ProfileBlock Start(string sampleName)
		{
			return null;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00013FD1 File Offset: 0x000121D1
		public void Dispose()
		{
		}
	}
}
