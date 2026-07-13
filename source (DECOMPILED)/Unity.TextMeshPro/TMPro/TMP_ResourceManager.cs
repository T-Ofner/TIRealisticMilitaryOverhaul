using System;
using System.Collections.Generic;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200003E RID: 62
	public class TMP_ResourceManager
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x00011719 File Offset: 0x0000F919
		internal static TMP_Settings GetTextSettings()
		{
			if (TMP_ResourceManager.s_TextSettings == null)
			{
				TMP_ResourceManager.s_TextSettings = Resources.Load<TMP_Settings>("TextSettings");
			}
			return TMP_ResourceManager.s_TextSettings;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0001173C File Offset: 0x0000F93C
		public static void AddFontAsset(TMP_FontAsset fontAsset)
		{
			int instanceID = fontAsset.instanceID;
			if (!TMP_ResourceManager.s_FontAssetReferences.ContainsKey(instanceID))
			{
				TMP_ResourceManager.FontAssetRef fontAssetRef = new TMP_ResourceManager.FontAssetRef(fontAsset.hashCode, fontAsset.familyNameHashCode, fontAsset.styleNameHashCode, fontAsset);
				TMP_ResourceManager.s_FontAssetReferences.Add(instanceID, fontAssetRef);
				if (!TMP_ResourceManager.s_FontAssetNameReferenceLookup.ContainsKey(fontAssetRef.nameHashCode))
				{
					TMP_ResourceManager.s_FontAssetNameReferenceLookup.Add(fontAssetRef.nameHashCode, fontAsset);
				}
				if (!TMP_ResourceManager.s_FontAssetFamilyNameAndStyleReferenceLookup.ContainsKey(fontAssetRef.familyNameAndStyleHashCode))
				{
					TMP_ResourceManager.s_FontAssetFamilyNameAndStyleReferenceLookup.Add(fontAssetRef.familyNameAndStyleHashCode, fontAsset);
					return;
				}
			}
			else
			{
				TMP_ResourceManager.FontAssetRef fontAssetRef2 = TMP_ResourceManager.s_FontAssetReferences[instanceID];
				if (fontAssetRef2.nameHashCode == fontAsset.hashCode && fontAssetRef2.familyNameHashCode == fontAsset.familyNameHashCode && fontAssetRef2.styleNameHashCode == fontAsset.styleNameHashCode)
				{
					return;
				}
				if (fontAssetRef2.nameHashCode != fontAsset.hashCode)
				{
					TMP_ResourceManager.s_FontAssetNameReferenceLookup.Remove(fontAssetRef2.nameHashCode);
					fontAssetRef2.nameHashCode = fontAsset.hashCode;
					if (!TMP_ResourceManager.s_FontAssetNameReferenceLookup.ContainsKey(fontAssetRef2.nameHashCode))
					{
						TMP_ResourceManager.s_FontAssetNameReferenceLookup.Add(fontAssetRef2.nameHashCode, fontAsset);
					}
				}
				if (fontAssetRef2.familyNameHashCode != fontAsset.familyNameHashCode || fontAssetRef2.styleNameHashCode != fontAsset.styleNameHashCode)
				{
					TMP_ResourceManager.s_FontAssetFamilyNameAndStyleReferenceLookup.Remove(fontAssetRef2.familyNameAndStyleHashCode);
					fontAssetRef2.familyNameHashCode = fontAsset.familyNameHashCode;
					fontAssetRef2.styleNameHashCode = fontAsset.styleNameHashCode;
					fontAssetRef2.familyNameAndStyleHashCode = ((long)fontAsset.styleNameHashCode << 32) | (long)((ulong)fontAsset.familyNameHashCode);
					if (!TMP_ResourceManager.s_FontAssetFamilyNameAndStyleReferenceLookup.ContainsKey(fontAssetRef2.familyNameAndStyleHashCode))
					{
						TMP_ResourceManager.s_FontAssetFamilyNameAndStyleReferenceLookup.Add(fontAssetRef2.familyNameAndStyleHashCode, fontAsset);
					}
				}
				TMP_ResourceManager.s_FontAssetReferences[instanceID] = fontAssetRef2;
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000118E4 File Offset: 0x0000FAE4
		public static void RemoveFontAsset(TMP_FontAsset fontAsset)
		{
			int instanceID = fontAsset.instanceID;
			TMP_ResourceManager.FontAssetRef fontAssetRef;
			if (TMP_ResourceManager.s_FontAssetReferences.TryGetValue(instanceID, out fontAssetRef))
			{
				TMP_ResourceManager.s_FontAssetNameReferenceLookup.Remove(fontAssetRef.nameHashCode);
				TMP_ResourceManager.s_FontAssetFamilyNameAndStyleReferenceLookup.Remove(fontAssetRef.familyNameAndStyleHashCode);
				TMP_ResourceManager.s_FontAssetReferences.Remove(instanceID);
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00011935 File Offset: 0x0000FB35
		internal static bool TryGetFontAssetByName(int nameHashcode, out TMP_FontAsset fontAsset)
		{
			fontAsset = null;
			return TMP_ResourceManager.s_FontAssetNameReferenceLookup.TryGetValue(nameHashcode, out fontAsset);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00011948 File Offset: 0x0000FB48
		internal static bool TryGetFontAssetByFamilyName(int familyNameHashCode, int styleNameHashCode, out TMP_FontAsset fontAsset)
		{
			fontAsset = null;
			if (styleNameHashCode == 0)
			{
				styleNameHashCode = TMP_ResourceManager.k_RegularStyleHashCode;
			}
			long num = ((long)styleNameHashCode << 32) | (long)((ulong)familyNameHashCode);
			return TMP_ResourceManager.s_FontAssetFamilyNameAndStyleReferenceLookup.TryGetValue(num, out fontAsset);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00011977 File Offset: 0x0000FB77
		public static void ClearFontAssetGlyphCache()
		{
			TMP_ResourceManager.RebuildFontAssetCache();
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00011980 File Offset: 0x0000FB80
		internal static void RebuildFontAssetCache()
		{
			foreach (KeyValuePair<int, TMP_ResourceManager.FontAssetRef> keyValuePair in TMP_ResourceManager.s_FontAssetReferences)
			{
				TMP_ResourceManager.FontAssetRef value = keyValuePair.Value;
				TMP_FontAsset fontAsset = value.fontAsset;
				if (fontAsset == null)
				{
					TMP_ResourceManager.s_FontAssetNameReferenceLookup.Remove(value.nameHashCode);
					TMP_ResourceManager.s_FontAssetFamilyNameAndStyleReferenceLookup.Remove(value.familyNameAndStyleHashCode);
					TMP_ResourceManager.s_FontAssetRemovalList.Add(keyValuePair.Key);
				}
				else
				{
					fontAsset.InitializeCharacterLookupDictionary();
					fontAsset.AddSynthesizedCharactersAndFaceMetrics();
				}
			}
			for (int i = 0; i < TMP_ResourceManager.s_FontAssetRemovalList.Count; i++)
			{
				TMP_ResourceManager.s_FontAssetReferences.Remove(TMP_ResourceManager.s_FontAssetRemovalList[i]);
			}
			TMP_ResourceManager.s_FontAssetRemovalList.Clear();
			TMPro_EventManager.ON_FONT_PROPERTY_CHANGED(true, null);
		}

		// Token: 0x040001D7 RID: 471
		private static TMP_Settings s_TextSettings;

		// Token: 0x040001D8 RID: 472
		private static readonly Dictionary<int, TMP_ResourceManager.FontAssetRef> s_FontAssetReferences = new Dictionary<int, TMP_ResourceManager.FontAssetRef>();

		// Token: 0x040001D9 RID: 473
		private static readonly Dictionary<int, TMP_FontAsset> s_FontAssetNameReferenceLookup = new Dictionary<int, TMP_FontAsset>();

		// Token: 0x040001DA RID: 474
		private static readonly Dictionary<long, TMP_FontAsset> s_FontAssetFamilyNameAndStyleReferenceLookup = new Dictionary<long, TMP_FontAsset>();

		// Token: 0x040001DB RID: 475
		private static readonly List<int> s_FontAssetRemovalList = new List<int>(16);

		// Token: 0x040001DC RID: 476
		private static readonly int k_RegularStyleHashCode = TMP_TextUtilities.GetHashCode("Regular");

		// Token: 0x020000AE RID: 174
		private struct FontAssetRef
		{
			// Token: 0x060006E0 RID: 1760 RVA: 0x0003BED3 File Offset: 0x0003A0D3
			public FontAssetRef(int nameHashCode, int familyNameHashCode, int styleNameHashCode, TMP_FontAsset fontAsset)
			{
				this.nameHashCode = ((nameHashCode != 0) ? nameHashCode : familyNameHashCode);
				this.familyNameHashCode = familyNameHashCode;
				this.styleNameHashCode = styleNameHashCode;
				this.familyNameAndStyleHashCode = ((long)styleNameHashCode << 32) | (long)((ulong)familyNameHashCode);
				this.fontAsset = fontAsset;
			}

			// Token: 0x0400065F RID: 1631
			public int nameHashCode;

			// Token: 0x04000660 RID: 1632
			public int familyNameHashCode;

			// Token: 0x04000661 RID: 1633
			public int styleNameHashCode;

			// Token: 0x04000662 RID: 1634
			public long familyNameAndStyleHashCode;

			// Token: 0x04000663 RID: 1635
			public readonly TMP_FontAsset fontAsset;
		}
	}
}
