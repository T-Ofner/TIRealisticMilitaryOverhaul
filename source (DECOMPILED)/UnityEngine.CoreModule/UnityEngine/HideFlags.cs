using System;

namespace UnityEngine
{
	// Token: 0x02000202 RID: 514
	[Flags]
	public enum HideFlags
	{
		// Token: 0x04000779 RID: 1913
		None = 0,
		// Token: 0x0400077A RID: 1914
		HideInHierarchy = 1,
		// Token: 0x0400077B RID: 1915
		HideInInspector = 2,
		// Token: 0x0400077C RID: 1916
		DontSaveInEditor = 4,
		// Token: 0x0400077D RID: 1917
		NotEditable = 8,
		// Token: 0x0400077E RID: 1918
		DontSaveInBuild = 16,
		// Token: 0x0400077F RID: 1919
		DontUnloadUnusedAsset = 32,
		// Token: 0x04000780 RID: 1920
		DontSave = 52,
		// Token: 0x04000781 RID: 1921
		HideAndDontSave = 61
	}
}
