using System;
using System.Collections.Generic;

namespace System.IO
{
	// Token: 0x02000395 RID: 917
	internal static class FileSystemEnumerableFactory
	{
		// Token: 0x06002AC5 RID: 10949 RVA: 0x00098D24 File Offset: 0x00096F24
		internal static IEnumerable<string> CreateFileNameIterator(string path, string originalUserPath, string searchPattern, bool includeFiles, bool includeDirs, SearchOption searchOption, bool checkHost)
		{
			SearchResultHandler<string> searchResultHandler = new StringResultHandler(includeFiles, includeDirs);
			return new FileSystemEnumerableIterator<string>(path, originalUserPath, searchPattern, searchOption, searchResultHandler, checkHost);
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x00098D48 File Offset: 0x00096F48
		internal static IEnumerable<FileInfo> CreateFileInfoIterator(string path, string originalUserPath, string searchPattern, SearchOption searchOption)
		{
			SearchResultHandler<FileInfo> searchResultHandler = new FileInfoResultHandler();
			return new FileSystemEnumerableIterator<FileInfo>(path, originalUserPath, searchPattern, searchOption, searchResultHandler, true);
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x00098D68 File Offset: 0x00096F68
		internal static IEnumerable<DirectoryInfo> CreateDirectoryInfoIterator(string path, string originalUserPath, string searchPattern, SearchOption searchOption)
		{
			SearchResultHandler<DirectoryInfo> searchResultHandler = new DirectoryInfoResultHandler();
			return new FileSystemEnumerableIterator<DirectoryInfo>(path, originalUserPath, searchPattern, searchOption, searchResultHandler, true);
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x00098D88 File Offset: 0x00096F88
		internal static IEnumerable<FileSystemInfo> CreateFileSystemInfoIterator(string path, string originalUserPath, string searchPattern, SearchOption searchOption)
		{
			SearchResultHandler<FileSystemInfo> searchResultHandler = new FileSystemInfoResultHandler();
			return new FileSystemEnumerableIterator<FileSystemInfo>(path, originalUserPath, searchPattern, searchOption, searchResultHandler, true);
		}
	}
}
