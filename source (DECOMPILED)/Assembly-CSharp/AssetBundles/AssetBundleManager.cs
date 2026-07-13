using System;
using System.Collections.Generic;
using System.IO;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Modding;
using UnityEngine;

namespace AssetBundles
{
	// Token: 0x020004E5 RID: 1253
	public class AssetBundleManager
	{
		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x0009D2A2 File Offset: 0x0009B4A2
		public static bool SimulateAssetBundleInEditor
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001DFB RID: 7675 RVA: 0x0009D2A8 File Offset: 0x0009B4A8
		public static void Initialize()
		{
			if (AssetBundleManager.SimulateAssetBundleInEditor)
			{
				return;
			}
			if (AssetBundleManager.loadedBundles != null)
			{
				return;
			}
			AssetBundleManager.bundlePath = Path.Combine(Application.streamingAssetsPath, "AssetBundles");
			AssetBundleManager.manifest = AssetBundle.LoadFromFile(Path.Combine(AssetBundleManager.bundlePath, "AssetBundles")).LoadAsset<AssetBundleManifest>("AssetBundleManifest");
			string[] allAssetBundles = AssetBundleManager.manifest.GetAllAssetBundles();
			if (AssetBundleManager.loadedBundles == null)
			{
				AssetBundleManager.loadedBundles = new Dictionary<string, AssetBundle>(allAssetBundles.Length);
			}
			for (int i = 0; i < allAssetBundles.Length; i++)
			{
				AssetBundle assetBundle = AssetBundle.LoadFromFile(Path.Combine(AssetBundleManager.bundlePath, allAssetBundles[i]));
				AssetBundleManager.loadedBundles.Add(allAssetBundles[i], assetBundle);
			}
			if (ModManager.dlcDirectories.Count > 0 && ModManager.dlcAssetbundleManifestFiles.Count > 0)
			{
				List<AssetBundle> list = new List<AssetBundle>();
				for (int j = 0; j < ModManager.dlcAssetbundleManifestFiles.Count; j++)
				{
					list.Add(AssetBundle.LoadFromFile(ModManager.dlcAssetbundles[j]));
				}
				for (int k = 0; k < list.Count; k++)
				{
					if (AssetBundleManager.loadedBundles.ContainsKey(list[k].name))
					{
						AssetBundleManager.loadedBundles.Remove(list[k].name);
					}
					AssetBundleManager.loadedBundles.Add(list[k].name, list[k]);
				}
			}
			if (TIPlayerProfileManager.useMods && ModManager.ModDirectories.Count > 0 && ModManager.ModAssetBundleManifestFiles.Count > 0)
			{
				new List<AssetBundleManifest>();
				List<AssetBundle> list2 = new List<AssetBundle>();
				for (int l = 0; l < ModManager.ModAssetBundleManifestFiles.Count; l++)
				{
					list2.Add(AssetBundle.LoadFromFile(ModManager.ModAssetBundles[l]));
				}
				for (int m = 0; m < list2.Count; m++)
				{
					AssetBundleManager.loadedBundles.Add(list2[m].name, list2[m]);
				}
			}
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x0009D4A4 File Offset: 0x0009B6A4
		public static T LoadAsset<T>(string assetPath) where T : global::UnityEngine.Object
		{
			if (!assetPath.Contains("/"))
			{
				Log.Error("Invalid asset path \"" + assetPath + "\" expected BUNDLE/ASSET format", Array.Empty<object>());
				return default(T);
			}
			string[] array = assetPath.Split(new char[] { '/' });
			string text = array[0].ToLowerInvariant();
			string text2 = array[1];
			if (AssetBundleManager.loadedBundles.ContainsKey(text))
			{
				T t = AssetBundleManager.loadedBundles[text].LoadAsset<T>(text2);
				if (t == null)
				{
					Debug.LogWarning("No asset found for " + assetPath);
				}
				return t;
			}
			Debug.LogError("Bundle not found! bundle name: " + text);
			return default(T);
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x0009D555 File Offset: 0x0009B755
		public static void UnloadAssetBundle(string assetBundleName)
		{
			if (AssetBundleManager.SimulateAssetBundleInEditor)
			{
				return;
			}
			AssetBundleManager.loadedBundles[assetBundleName].Unload(false);
			AssetBundleManager.loadedBundles.Remove(assetBundleName);
		}

		// Token: 0x04001777 RID: 6007
		private static string bundlePath = "";

		// Token: 0x04001778 RID: 6008
		private static AssetBundleManifest manifest;

		// Token: 0x04001779 RID: 6009
		private static Dictionary<string, AssetBundle> loadedBundles;

		// Token: 0x0400177A RID: 6010
		private static int simulateAssetBundleInEditor = -1;

		// Token: 0x0400177B RID: 6011
		private const string simulateAssetBundles = "SimulateAssetBundles";
	}
}
