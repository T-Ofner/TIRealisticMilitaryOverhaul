using System;
using System.Collections.Generic;

namespace TMPro
{
	// Token: 0x0200002E RID: 46
	public class TMP_FontAssetUtilities
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00008F8C File Offset: 0x0000718C
		public static TMP_FontAssetUtilities instance
		{
			get
			{
				return TMP_FontAssetUtilities.s_Instance;
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00008F93 File Offset: 0x00007193
		public static TMP_Character GetCharacterFromFontAsset(uint unicode, TMP_FontAsset sourceFontAsset, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface)
		{
			if (includeFallbacks)
			{
				if (TMP_FontAssetUtilities.k_SearchedAssets == null)
				{
					TMP_FontAssetUtilities.k_SearchedAssets = new HashSet<int>();
				}
				else
				{
					TMP_FontAssetUtilities.k_SearchedAssets.Clear();
				}
			}
			return TMP_FontAssetUtilities.GetCharacterFromFontAsset_Internal(unicode, sourceFontAsset, includeFallbacks, fontStyle, fontWeight, out isAlternativeTypeface);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00008FC4 File Offset: 0x000071C4
		private static TMP_Character GetCharacterFromFontAsset_Internal(uint unicode, TMP_FontAsset sourceFontAsset, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface)
		{
			isAlternativeTypeface = false;
			TMP_Character tmp_Character = null;
			bool flag = (fontStyle & FontStyles.Italic) == FontStyles.Italic;
			if (flag || fontWeight != FontWeight.Regular)
			{
				TMP_FontWeightPair[] fontWeightTable = sourceFontAsset.fontWeightTable;
				int num = 4;
				if (fontWeight <= FontWeight.Regular)
				{
					if (fontWeight <= FontWeight.ExtraLight)
					{
						if (fontWeight != FontWeight.Thin)
						{
							if (fontWeight == FontWeight.ExtraLight)
							{
								num = 2;
							}
						}
						else
						{
							num = 1;
						}
					}
					else if (fontWeight != FontWeight.Light)
					{
						if (fontWeight == FontWeight.Regular)
						{
							num = 4;
						}
					}
					else
					{
						num = 3;
					}
				}
				else if (fontWeight <= FontWeight.SemiBold)
				{
					if (fontWeight != FontWeight.Medium)
					{
						if (fontWeight == FontWeight.SemiBold)
						{
							num = 6;
						}
					}
					else
					{
						num = 5;
					}
				}
				else if (fontWeight != FontWeight.Bold)
				{
					if (fontWeight != FontWeight.Heavy)
					{
						if (fontWeight == FontWeight.Black)
						{
							num = 9;
						}
					}
					else
					{
						num = 8;
					}
				}
				else
				{
					num = 7;
				}
				TMP_FontAsset tmp_FontAsset = (flag ? fontWeightTable[num].italicTypeface : fontWeightTable[num].regularTypeface);
				if (tmp_FontAsset != null)
				{
					if (tmp_FontAsset.characterLookupTable.TryGetValue(unicode, out tmp_Character))
					{
						if (tmp_Character.textAsset != null)
						{
							isAlternativeTypeface = true;
							return tmp_Character;
						}
						tmp_FontAsset.characterLookupTable.Remove(unicode);
					}
					if ((tmp_FontAsset.atlasPopulationMode == AtlasPopulationMode.Dynamic || tmp_FontAsset.atlasPopulationMode == AtlasPopulationMode.DynamicOS) && tmp_FontAsset.TryAddCharacterInternal(unicode, out tmp_Character))
					{
						isAlternativeTypeface = true;
						return tmp_Character;
					}
				}
			}
			if (sourceFontAsset.characterLookupTable.TryGetValue(unicode, out tmp_Character))
			{
				if (tmp_Character.textAsset != null)
				{
					return tmp_Character;
				}
				sourceFontAsset.characterLookupTable.Remove(unicode);
			}
			if ((sourceFontAsset.atlasPopulationMode == AtlasPopulationMode.Dynamic || sourceFontAsset.atlasPopulationMode == AtlasPopulationMode.DynamicOS) && sourceFontAsset.TryAddCharacterInternal(unicode, out tmp_Character))
			{
				return tmp_Character;
			}
			if (tmp_Character == null && includeFallbacks && sourceFontAsset.fallbackFontAssetTable != null)
			{
				List<TMP_FontAsset> fallbackFontAssetTable = sourceFontAsset.fallbackFontAssetTable;
				int count = fallbackFontAssetTable.Count;
				if (count == 0)
				{
					return null;
				}
				for (int i = 0; i < count; i++)
				{
					TMP_FontAsset tmp_FontAsset2 = fallbackFontAssetTable[i];
					if (!(tmp_FontAsset2 == null))
					{
						int instanceID = tmp_FontAsset2.instanceID;
						if (TMP_FontAssetUtilities.k_SearchedAssets.Add(instanceID))
						{
							tmp_Character = TMP_FontAssetUtilities.GetCharacterFromFontAsset_Internal(unicode, tmp_FontAsset2, true, fontStyle, fontWeight, out isAlternativeTypeface);
							if (tmp_Character != null)
							{
								return tmp_Character;
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000091D4 File Offset: 0x000073D4
		public static TMP_Character GetCharacterFromFontAssets(uint unicode, TMP_FontAsset sourceFontAsset, List<TMP_FontAsset> fontAssets, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface)
		{
			isAlternativeTypeface = false;
			if (fontAssets == null || fontAssets.Count == 0)
			{
				return null;
			}
			if (includeFallbacks)
			{
				if (TMP_FontAssetUtilities.k_SearchedAssets == null)
				{
					TMP_FontAssetUtilities.k_SearchedAssets = new HashSet<int>();
				}
				else
				{
					TMP_FontAssetUtilities.k_SearchedAssets.Clear();
				}
			}
			int count = fontAssets.Count;
			for (int i = 0; i < count; i++)
			{
				TMP_FontAsset tmp_FontAsset = fontAssets[i];
				if (!(tmp_FontAsset == null))
				{
					TMP_Character characterFromFontAsset_Internal = TMP_FontAssetUtilities.GetCharacterFromFontAsset_Internal(unicode, tmp_FontAsset, includeFallbacks, fontStyle, fontWeight, out isAlternativeTypeface);
					if (characterFromFontAsset_Internal != null)
					{
						return characterFromFontAsset_Internal;
					}
				}
			}
			return null;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000924C File Offset: 0x0000744C
		internal static TMP_TextElement GetTextElementFromTextAssets(uint unicode, TMP_FontAsset sourceFontAsset, List<TMP_Asset> textAssets, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface)
		{
			isAlternativeTypeface = false;
			if (textAssets == null || textAssets.Count == 0)
			{
				return null;
			}
			if (includeFallbacks)
			{
				if (TMP_FontAssetUtilities.k_SearchedAssets == null)
				{
					TMP_FontAssetUtilities.k_SearchedAssets = new HashSet<int>();
				}
				else
				{
					TMP_FontAssetUtilities.k_SearchedAssets.Clear();
				}
			}
			int count = textAssets.Count;
			for (int i = 0; i < count; i++)
			{
				TMP_Asset tmp_Asset = textAssets[i];
				if (!(tmp_Asset == null))
				{
					if (tmp_Asset.GetType() == typeof(TMP_FontAsset))
					{
						TMP_FontAsset tmp_FontAsset = tmp_Asset as TMP_FontAsset;
						TMP_Character characterFromFontAsset_Internal = TMP_FontAssetUtilities.GetCharacterFromFontAsset_Internal(unicode, tmp_FontAsset, includeFallbacks, fontStyle, fontWeight, out isAlternativeTypeface);
						if (characterFromFontAsset_Internal != null)
						{
							return characterFromFontAsset_Internal;
						}
					}
					else
					{
						TMP_SpriteAsset tmp_SpriteAsset = tmp_Asset as TMP_SpriteAsset;
						TMP_SpriteCharacter spriteCharacterFromSpriteAsset_Internal = TMP_FontAssetUtilities.GetSpriteCharacterFromSpriteAsset_Internal(unicode, tmp_SpriteAsset, true);
						if (spriteCharacterFromSpriteAsset_Internal != null)
						{
							return spriteCharacterFromSpriteAsset_Internal;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00009300 File Offset: 0x00007500
		public static TMP_SpriteCharacter GetSpriteCharacterFromSpriteAsset(uint unicode, TMP_SpriteAsset spriteAsset, bool includeFallbacks)
		{
			if (spriteAsset == null)
			{
				return null;
			}
			TMP_SpriteCharacter spriteCharacterFromSpriteAsset_Internal;
			if (spriteAsset.spriteCharacterLookupTable.TryGetValue(unicode, out spriteCharacterFromSpriteAsset_Internal))
			{
				return spriteCharacterFromSpriteAsset_Internal;
			}
			if (includeFallbacks)
			{
				if (TMP_FontAssetUtilities.k_SearchedAssets == null)
				{
					TMP_FontAssetUtilities.k_SearchedAssets = new HashSet<int>();
				}
				else
				{
					TMP_FontAssetUtilities.k_SearchedAssets.Clear();
				}
				TMP_FontAssetUtilities.k_SearchedAssets.Add(spriteAsset.instanceID);
				List<TMP_SpriteAsset> fallbackSpriteAssets = spriteAsset.fallbackSpriteAssets;
				if (fallbackSpriteAssets != null && fallbackSpriteAssets.Count > 0)
				{
					int count = fallbackSpriteAssets.Count;
					for (int i = 0; i < count; i++)
					{
						TMP_SpriteAsset tmp_SpriteAsset = fallbackSpriteAssets[i];
						if (!(tmp_SpriteAsset == null))
						{
							int instanceID = tmp_SpriteAsset.instanceID;
							if (TMP_FontAssetUtilities.k_SearchedAssets.Add(instanceID))
							{
								spriteCharacterFromSpriteAsset_Internal = TMP_FontAssetUtilities.GetSpriteCharacterFromSpriteAsset_Internal(unicode, tmp_SpriteAsset, true);
								if (spriteCharacterFromSpriteAsset_Internal != null)
								{
									return spriteCharacterFromSpriteAsset_Internal;
								}
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000093C0 File Offset: 0x000075C0
		private static TMP_SpriteCharacter GetSpriteCharacterFromSpriteAsset_Internal(uint unicode, TMP_SpriteAsset spriteAsset, bool includeFallbacks)
		{
			TMP_SpriteCharacter spriteCharacterFromSpriteAsset_Internal;
			if (spriteAsset.spriteCharacterLookupTable.TryGetValue(unicode, out spriteCharacterFromSpriteAsset_Internal))
			{
				return spriteCharacterFromSpriteAsset_Internal;
			}
			if (includeFallbacks)
			{
				List<TMP_SpriteAsset> fallbackSpriteAssets = spriteAsset.fallbackSpriteAssets;
				if (fallbackSpriteAssets != null && fallbackSpriteAssets.Count > 0)
				{
					int count = fallbackSpriteAssets.Count;
					for (int i = 0; i < count; i++)
					{
						TMP_SpriteAsset tmp_SpriteAsset = fallbackSpriteAssets[i];
						if (!(tmp_SpriteAsset == null))
						{
							int instanceID = tmp_SpriteAsset.instanceID;
							if (TMP_FontAssetUtilities.k_SearchedAssets.Add(instanceID))
							{
								spriteCharacterFromSpriteAsset_Internal = TMP_FontAssetUtilities.GetSpriteCharacterFromSpriteAsset_Internal(unicode, tmp_SpriteAsset, true);
								if (spriteCharacterFromSpriteAsset_Internal != null)
								{
									return spriteCharacterFromSpriteAsset_Internal;
								}
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x04000124 RID: 292
		private static readonly TMP_FontAssetUtilities s_Instance = new TMP_FontAssetUtilities();

		// Token: 0x04000125 RID: 293
		private static HashSet<int> k_SearchedAssets;

		// Token: 0x04000126 RID: 294
		private static bool k_IsFontEngineInitialized;
	}
}
