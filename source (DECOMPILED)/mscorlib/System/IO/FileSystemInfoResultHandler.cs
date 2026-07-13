using System;
using System.Security;

namespace System.IO
{
	// Token: 0x0200039C RID: 924
	internal class FileSystemInfoResultHandler : SearchResultHandler<FileSystemInfo>
	{
		// Token: 0x06002AEC RID: 10988 RVA: 0x00099658 File Offset: 0x00097858
		[SecurityCritical]
		internal override bool IsResultIncluded(SearchResult result)
		{
			bool flag = FileSystemEnumerableHelpers.IsFile(result.FindData);
			return FileSystemEnumerableHelpers.IsDir(result.FindData) || flag;
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x00099680 File Offset: 0x00097880
		[SecurityCritical]
		internal override FileSystemInfo CreateObject(SearchResult result)
		{
			FileSystemEnumerableHelpers.IsFile(result.FindData);
			if (FileSystemEnumerableHelpers.IsDir(result.FindData))
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(result.FullPath, false);
				directoryInfo.InitializeFrom(result.FindData);
				return directoryInfo;
			}
			FileInfo fileInfo = new FileInfo(result.FullPath, false);
			fileInfo.InitializeFrom(result.FindData);
			return fileInfo;
		}
	}
}
