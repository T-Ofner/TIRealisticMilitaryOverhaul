using System;
using UnityEngine;

namespace AssetBundles
{
	// Token: 0x020004E6 RID: 1254
	public class Utility
	{
		// Token: 0x06001E00 RID: 7680 RVA: 0x0009D596 File Offset: 0x0009B796
		public static string GetPlatformName()
		{
			return Utility.GetPlatformForAssetBundles(Application.platform);
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x0009D5A2 File Offset: 0x0009B7A2
		private static string GetPlatformForAssetBundles(RuntimePlatform platform)
		{
			if (platform == RuntimePlatform.OSXPlayer)
			{
				return "StandaloneOSX";
			}
			if (platform == RuntimePlatform.WindowsPlayer)
			{
				return "StandaloneWindows64";
			}
			if (platform != RuntimePlatform.LinuxPlayer)
			{
				throw new Exception(string.Format("Unsupported RuntimePlatform {0}", platform));
			}
			return "StandaloneLinux64";
		}

		// Token: 0x0400177C RID: 6012
		public const string AssetBundlesOutputPath = "AssetBundles";
	}
}
