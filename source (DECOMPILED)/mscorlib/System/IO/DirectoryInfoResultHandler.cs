using System;
using System.Security;

namespace System.IO
{
	// Token: 0x0200039B RID: 923
	internal class DirectoryInfoResultHandler : SearchResultHandler<DirectoryInfo>
	{
		// Token: 0x06002AE9 RID: 10985 RVA: 0x00099627 File Offset: 0x00097827
		[SecurityCritical]
		internal override bool IsResultIncluded(SearchResult result)
		{
			return FileSystemEnumerableHelpers.IsDir(result.FindData);
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x00099634 File Offset: 0x00097834
		[SecurityCritical]
		internal override DirectoryInfo CreateObject(SearchResult result)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(result.FullPath, false);
			directoryInfo.InitializeFrom(result.FindData);
			return directoryInfo;
		}
	}
}
