using System;

namespace FullSerializer
{
	// Token: 0x02000452 RID: 1106
	public interface fsIAotConverter
	{
		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06001754 RID: 5972
		Type ModelType { get; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06001755 RID: 5973
		fsAotVersionInfo VersionInfo { get; }
	}
}
