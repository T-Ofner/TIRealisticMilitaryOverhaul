using System;
using System.Security;
using Microsoft.Win32;

namespace System.IO
{
	// Token: 0x0200039E RID: 926
	internal static class FileSystemEnumerableHelpers
	{
		// Token: 0x06002AF3 RID: 10995 RVA: 0x00099714 File Offset: 0x00097914
		[SecurityCritical]
		internal static bool IsDir(Win32Native.WIN32_FIND_DATA data)
		{
			return (data.dwFileAttributes & 16) != 0 && !data.cFileName.Equals(".") && !data.cFileName.Equals("..");
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x00099748 File Offset: 0x00097948
		[SecurityCritical]
		internal static bool IsFile(Win32Native.WIN32_FIND_DATA data)
		{
			return (data.dwFileAttributes & 16) == 0;
		}
	}
}
