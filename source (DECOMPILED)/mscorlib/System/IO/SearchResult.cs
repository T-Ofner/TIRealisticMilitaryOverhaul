using System;
using System.Security;
using Microsoft.Win32;

namespace System.IO
{
	// Token: 0x0200039D RID: 925
	internal sealed class SearchResult
	{
		// Token: 0x06002AEF RID: 10991 RVA: 0x000996DF File Offset: 0x000978DF
		[SecurityCritical]
		internal SearchResult(string fullPath, string userPath, Win32Native.WIN32_FIND_DATA findData)
		{
			this.fullPath = fullPath;
			this.userPath = userPath;
			this.findData = findData;
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06002AF0 RID: 10992 RVA: 0x000996FC File Offset: 0x000978FC
		internal string FullPath
		{
			get
			{
				return this.fullPath;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06002AF1 RID: 10993 RVA: 0x00099704 File Offset: 0x00097904
		internal string UserPath
		{
			get
			{
				return this.userPath;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06002AF2 RID: 10994 RVA: 0x0009970C File Offset: 0x0009790C
		internal Win32Native.WIN32_FIND_DATA FindData
		{
			[SecurityCritical]
			get
			{
				return this.findData;
			}
		}

		// Token: 0x0400169E RID: 5790
		private string fullPath;

		// Token: 0x0400169F RID: 5791
		private string userPath;

		// Token: 0x040016A0 RID: 5792
		[SecurityCritical]
		private Win32Native.WIN32_FIND_DATA findData;
	}
}
