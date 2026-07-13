using System;
using System.Security;

namespace System.IO
{
	// Token: 0x02000399 RID: 921
	internal class StringResultHandler : SearchResultHandler<string>
	{
		// Token: 0x06002AE3 RID: 10979 RVA: 0x0009959D File Offset: 0x0009779D
		internal StringResultHandler(bool includeFiles, bool includeDirs)
		{
			this._includeFiles = includeFiles;
			this._includeDirs = includeDirs;
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x000995B4 File Offset: 0x000977B4
		[SecurityCritical]
		internal override bool IsResultIncluded(SearchResult result)
		{
			bool flag = this._includeFiles && FileSystemEnumerableHelpers.IsFile(result.FindData);
			bool flag2 = this._includeDirs && FileSystemEnumerableHelpers.IsDir(result.FindData);
			return flag || flag2;
		}

		// Token: 0x06002AE5 RID: 10981 RVA: 0x000995F0 File Offset: 0x000977F0
		[SecurityCritical]
		internal override string CreateObject(SearchResult result)
		{
			return result.UserPath;
		}

		// Token: 0x0400169C RID: 5788
		private bool _includeFiles;

		// Token: 0x0400169D RID: 5789
		private bool _includeDirs;
	}
}
