using System;
using System.Security;

namespace System.IO
{
	// Token: 0x0200039A RID: 922
	internal class FileInfoResultHandler : SearchResultHandler<FileInfo>
	{
		// Token: 0x06002AE6 RID: 10982 RVA: 0x000995F8 File Offset: 0x000977F8
		[SecurityCritical]
		internal override bool IsResultIncluded(SearchResult result)
		{
			return FileSystemEnumerableHelpers.IsFile(result.FindData);
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x00099605 File Offset: 0x00097805
		[SecurityCritical]
		internal override FileInfo CreateObject(SearchResult result)
		{
			FileInfo fileInfo = new FileInfo(result.FullPath, false);
			fileInfo.InitializeFrom(result.FindData);
			return fileInfo;
		}
	}
}
