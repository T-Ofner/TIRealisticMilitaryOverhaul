using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200005D RID: 93
	public abstract class TMP_Text : MaskableGraphic
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00014C2F File Offset: 0x00012E2F
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x00014C48 File Offset: 0x00012E48
		public virtual string text
		{
			get
			{
				if (this.m_IsTextBackingStringDirty)
				{
					return this.InternalTextBackingArrayToString();
				}
				return this.m_text;
			}
			set
			{
				if (!this.m_IsTextBackingStringDirty && this.m_text != null && value != null && this.m_text.Length == value.Length && this.m_text == value)
				{
					return;
				}
				this.m_IsTextBackingStringDirty = false;
				this.m_text = value;
				this.m_inputSource = TMP_Text.TextInputSources.TextString;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00014CB2 File Offset: 0x00012EB2
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00014CBA File Offset: 0x00012EBA
		public ITextPreprocessor textPreprocessor
		{
			get
			{
				return this.m_TextPreprocessor;
			}
			set
			{
				this.m_TextPreprocessor = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00014CC3 File Offset: 0x00012EC3
		// (set) Token: 0x060003BD RID: 957 RVA: 0x00014CCB File Offset: 0x00012ECB
		public bool isRightToLeftText
		{
			get
			{
				return this.m_isRightToLeft;
			}
			set
			{
				if (this.m_isRightToLeft == value)
				{
					return;
				}
				this.m_isRightToLeft = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00014CF1 File Offset: 0x00012EF1
		// (set) Token: 0x060003BF RID: 959 RVA: 0x00014CF9 File Offset: 0x00012EF9
		public TMP_FontAsset font
		{
			get
			{
				return this.m_fontAsset;
			}
			set
			{
				if (this.m_fontAsset == value)
				{
					return;
				}
				this.m_fontAsset = value;
				this.LoadFontAsset();
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00014D2A File Offset: 0x00012F2A
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x00014D32 File Offset: 0x00012F32
		public virtual Material fontSharedMaterial
		{
			get
			{
				return this.m_sharedMaterial;
			}
			set
			{
				if (this.m_sharedMaterial == value)
				{
					return;
				}
				this.SetSharedMaterial(value);
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00014D5D File Offset: 0x00012F5D
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x00014D65 File Offset: 0x00012F65
		public virtual Material[] fontSharedMaterials
		{
			get
			{
				return this.GetSharedMaterials();
			}
			set
			{
				this.SetSharedMaterials(value);
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00014D81 File Offset: 0x00012F81
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00014D90 File Offset: 0x00012F90
		public Material fontMaterial
		{
			get
			{
				return this.GetMaterial(this.m_sharedMaterial);
			}
			set
			{
				if (this.m_sharedMaterial != null && this.m_sharedMaterial.GetInstanceID() == value.GetInstanceID())
				{
					return;
				}
				this.m_sharedMaterial = value;
				this.m_padding = this.GetPaddingForMaterial();
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00014DE5 File Offset: 0x00012FE5
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00014DF3 File Offset: 0x00012FF3
		public virtual Material[] fontMaterials
		{
			get
			{
				return this.GetMaterials(this.m_fontSharedMaterials);
			}
			set
			{
				this.SetSharedMaterials(value);
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00014E0F File Offset: 0x0001300F
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x00014E17 File Offset: 0x00013017
		public override Color color
		{
			get
			{
				return this.m_fontColor;
			}
			set
			{
				if (this.m_fontColor == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_fontColor = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003CA RID: 970 RVA: 0x00014E3C File Offset: 0x0001303C
		// (set) Token: 0x060003CB RID: 971 RVA: 0x00014E49 File Offset: 0x00013049
		public float alpha
		{
			get
			{
				return this.m_fontColor.a;
			}
			set
			{
				if (this.m_fontColor.a == value)
				{
					return;
				}
				this.m_fontColor.a = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00014E73 File Offset: 0x00013073
		// (set) Token: 0x060003CD RID: 973 RVA: 0x00014E7B File Offset: 0x0001307B
		public bool enableVertexGradient
		{
			get
			{
				return this.m_enableVertexGradient;
			}
			set
			{
				if (this.m_enableVertexGradient == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_enableVertexGradient = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00014E9B File Offset: 0x0001309B
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00014EA3 File Offset: 0x000130A3
		public VertexGradient colorGradient
		{
			get
			{
				return this.m_fontColorGradient;
			}
			set
			{
				this.m_havePropertiesChanged = true;
				this.m_fontColorGradient = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00014EB9 File Offset: 0x000130B9
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x00014EC1 File Offset: 0x000130C1
		public TMP_ColorGradient colorGradientPreset
		{
			get
			{
				return this.m_fontColorGradientPreset;
			}
			set
			{
				this.m_havePropertiesChanged = true;
				this.m_fontColorGradientPreset = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00014ED7 File Offset: 0x000130D7
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00014EDF File Offset: 0x000130DF
		public TMP_SpriteAsset spriteAsset
		{
			get
			{
				return this.m_spriteAsset;
			}
			set
			{
				this.m_spriteAsset = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00014EFB File Offset: 0x000130FB
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00014F03 File Offset: 0x00013103
		public bool tintAllSprites
		{
			get
			{
				return this.m_tintAllSprites;
			}
			set
			{
				if (this.m_tintAllSprites == value)
				{
					return;
				}
				this.m_tintAllSprites = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00014F23 File Offset: 0x00013123
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x00014F2B File Offset: 0x0001312B
		public TMP_StyleSheet styleSheet
		{
			get
			{
				return this.m_StyleSheet;
			}
			set
			{
				this.m_StyleSheet = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x00014F47 File Offset: 0x00013147
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x00014F85 File Offset: 0x00013185
		public TMP_Style textStyle
		{
			get
			{
				this.m_TextStyle = this.GetStyle(this.m_TextStyleHashCode);
				if (this.m_TextStyle == null)
				{
					this.m_TextStyle = TMP_Style.NormalStyle;
					this.m_TextStyleHashCode = this.m_TextStyle.hashCode;
				}
				return this.m_TextStyle;
			}
			set
			{
				this.m_TextStyle = value;
				this.m_TextStyleHashCode = this.m_TextStyle.hashCode;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00014FB2 File Offset: 0x000131B2
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00014FBA File Offset: 0x000131BA
		public bool overrideColorTags
		{
			get
			{
				return this.m_overrideHtmlColors;
			}
			set
			{
				if (this.m_overrideHtmlColors == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_overrideHtmlColors = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00014FDA File Offset: 0x000131DA
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00015012 File Offset: 0x00013212
		public Color32 faceColor
		{
			get
			{
				if (this.m_sharedMaterial == null)
				{
					return this.m_faceColor;
				}
				this.m_faceColor = this.m_sharedMaterial.GetColor(ShaderUtilities.ID_FaceColor);
				return this.m_faceColor;
			}
			set
			{
				if (this.m_faceColor.Compare(value))
				{
					return;
				}
				this.SetFaceColor(value);
				this.m_havePropertiesChanged = true;
				this.m_faceColor = value;
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00015044 File Offset: 0x00013244
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0001507C File Offset: 0x0001327C
		public Color32 outlineColor
		{
			get
			{
				if (this.m_sharedMaterial == null)
				{
					return this.m_outlineColor;
				}
				this.m_outlineColor = this.m_sharedMaterial.GetColor(ShaderUtilities.ID_OutlineColor);
				return this.m_outlineColor;
			}
			set
			{
				if (this.m_outlineColor.Compare(value))
				{
					return;
				}
				this.SetOutlineColor(value);
				this.m_havePropertiesChanged = true;
				this.m_outlineColor = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x000150A8 File Offset: 0x000132A8
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x000150DB File Offset: 0x000132DB
		public float outlineWidth
		{
			get
			{
				if (this.m_sharedMaterial == null)
				{
					return this.m_outlineWidth;
				}
				this.m_outlineWidth = this.m_sharedMaterial.GetFloat(ShaderUtilities.ID_OutlineWidth);
				return this.m_outlineWidth;
			}
			set
			{
				if (this.m_outlineWidth == value)
				{
					return;
				}
				this.SetOutlineThickness(value);
				this.m_havePropertiesChanged = true;
				this.m_outlineWidth = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00015102 File Offset: 0x00013302
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0001510A File Offset: 0x0001330A
		public float fontSize
		{
			get
			{
				return this.m_fontSize;
			}
			set
			{
				if (this.m_fontSize == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_fontSize = value;
				if (!this.m_enableAutoSizing)
				{
					this.m_fontSizeBase = this.m_fontSize;
				}
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00015144 File Offset: 0x00013344
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x0001514C File Offset: 0x0001334C
		public FontWeight fontWeight
		{
			get
			{
				return this.m_fontWeight;
			}
			set
			{
				if (this.m_fontWeight == value)
				{
					return;
				}
				this.m_fontWeight = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00015174 File Offset: 0x00013374
		public float pixelsPerUnit
		{
			get
			{
				Canvas canvas = base.canvas;
				if (!canvas)
				{
					return 1f;
				}
				if (!this.font)
				{
					return canvas.scaleFactor;
				}
				if (this.m_currentFontAsset == null || this.m_currentFontAsset.faceInfo.pointSize <= 0 || this.m_fontSize <= 0f)
				{
					return 1f;
				}
				return this.m_fontSize / (float)this.m_currentFontAsset.faceInfo.pointSize;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x000151FC File Offset: 0x000133FC
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x00015204 File Offset: 0x00013404
		public bool enableAutoSizing
		{
			get
			{
				return this.m_enableAutoSizing;
			}
			set
			{
				if (this.m_enableAutoSizing == value)
				{
					return;
				}
				this.m_enableAutoSizing = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00015223 File Offset: 0x00013423
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x0001522B File Offset: 0x0001342B
		public float fontSizeMin
		{
			get
			{
				return this.m_fontSizeMin;
			}
			set
			{
				if (this.m_fontSizeMin == value)
				{
					return;
				}
				this.m_fontSizeMin = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x0001524A File Offset: 0x0001344A
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x00015252 File Offset: 0x00013452
		public float fontSizeMax
		{
			get
			{
				return this.m_fontSizeMax;
			}
			set
			{
				if (this.m_fontSizeMax == value)
				{
					return;
				}
				this.m_fontSizeMax = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x00015271 File Offset: 0x00013471
		// (set) Token: 0x060003EE RID: 1006 RVA: 0x00015279 File Offset: 0x00013479
		public FontStyles fontStyle
		{
			get
			{
				return this.m_fontStyle;
			}
			set
			{
				if (this.m_fontStyle == value)
				{
					return;
				}
				this.m_fontStyle = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x0001529F File Offset: 0x0001349F
		public bool isUsingBold
		{
			get
			{
				return this.m_isUsingBold;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x000152A7 File Offset: 0x000134A7
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x000152AF File Offset: 0x000134AF
		public HorizontalAlignmentOptions horizontalAlignment
		{
			get
			{
				return this.m_HorizontalAlignment;
			}
			set
			{
				if (this.m_HorizontalAlignment == value)
				{
					return;
				}
				this.m_HorizontalAlignment = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x000152CF File Offset: 0x000134CF
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x000152D7 File Offset: 0x000134D7
		public VerticalAlignmentOptions verticalAlignment
		{
			get
			{
				return this.m_VerticalAlignment;
			}
			set
			{
				if (this.m_VerticalAlignment == value)
				{
					return;
				}
				this.m_VerticalAlignment = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x000152F7 File Offset: 0x000134F7
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x00015308 File Offset: 0x00013508
		public TextAlignmentOptions alignment
		{
			get
			{
				return (TextAlignmentOptions)(this.m_HorizontalAlignment | (HorizontalAlignmentOptions)this.m_VerticalAlignment);
			}
			set
			{
				HorizontalAlignmentOptions horizontalAlignmentOptions = (HorizontalAlignmentOptions)(value & (TextAlignmentOptions)255);
				VerticalAlignmentOptions verticalAlignmentOptions = (VerticalAlignmentOptions)(value & (TextAlignmentOptions)65280);
				if (this.m_HorizontalAlignment == horizontalAlignmentOptions && this.m_VerticalAlignment == verticalAlignmentOptions)
				{
					return;
				}
				this.m_HorizontalAlignment = horizontalAlignmentOptions;
				this.m_VerticalAlignment = verticalAlignmentOptions;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00015353 File Offset: 0x00013553
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x0001535B File Offset: 0x0001355B
		public float characterSpacing
		{
			get
			{
				return this.m_characterSpacing;
			}
			set
			{
				if (this.m_characterSpacing == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_characterSpacing = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00015381 File Offset: 0x00013581
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00015389 File Offset: 0x00013589
		public float wordSpacing
		{
			get
			{
				return this.m_wordSpacing;
			}
			set
			{
				if (this.m_wordSpacing == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_wordSpacing = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x000153AF File Offset: 0x000135AF
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x000153B7 File Offset: 0x000135B7
		public float lineSpacing
		{
			get
			{
				return this.m_lineSpacing;
			}
			set
			{
				if (this.m_lineSpacing == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_lineSpacing = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x000153DD File Offset: 0x000135DD
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x000153E5 File Offset: 0x000135E5
		public float lineSpacingAdjustment
		{
			get
			{
				return this.m_lineSpacingMax;
			}
			set
			{
				if (this.m_lineSpacingMax == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_lineSpacingMax = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0001540B File Offset: 0x0001360B
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00015413 File Offset: 0x00013613
		public float paragraphSpacing
		{
			get
			{
				return this.m_paragraphSpacing;
			}
			set
			{
				if (this.m_paragraphSpacing == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_paragraphSpacing = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00015439 File Offset: 0x00013639
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x00015441 File Offset: 0x00013641
		public float characterWidthAdjustment
		{
			get
			{
				return this.m_charWidthMaxAdj;
			}
			set
			{
				if (this.m_charWidthMaxAdj == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_charWidthMaxAdj = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x00015467 File Offset: 0x00013667
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x0001546F File Offset: 0x0001366F
		public TextWrappingModes textWrappingMode
		{
			get
			{
				return this.m_TextWrappingMode;
			}
			set
			{
				if (this.m_TextWrappingMode == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_TextWrappingMode = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00015495 File Offset: 0x00013695
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x000154AC File Offset: 0x000136AC
		[Obsolete("The enabledWordWrapping property is now obsolete. Please use the textWrappingMode property instead.")]
		public bool enableWordWrapping
		{
			get
			{
				return this.m_TextWrappingMode == TextWrappingModes.Normal || this.textWrappingMode == TextWrappingModes.PreserveWhitespace;
			}
			set
			{
				TextWrappingModes textWrappingModes = (value ? TextWrappingModes.Normal : TextWrappingModes.NoWrap);
				if (this.m_TextWrappingMode == textWrappingModes)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_TextWrappingMode = textWrappingModes;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x000154E5 File Offset: 0x000136E5
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x000154ED File Offset: 0x000136ED
		public float wordWrappingRatios
		{
			get
			{
				return this.m_wordWrappingRatios;
			}
			set
			{
				if (this.m_wordWrappingRatios == value)
				{
					return;
				}
				this.m_wordWrappingRatios = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00015513 File Offset: 0x00013713
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x0001551B File Offset: 0x0001371B
		public TextOverflowModes overflowMode
		{
			get
			{
				return this.m_overflowMode;
			}
			set
			{
				if (this.m_overflowMode == value)
				{
					return;
				}
				this.m_overflowMode = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00015541 File Offset: 0x00013741
		public bool isTextOverflowing
		{
			get
			{
				return this.m_firstOverflowCharacterIndex != -1;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0001554F File Offset: 0x0001374F
		public int firstOverflowCharacterIndex
		{
			get
			{
				return this.m_firstOverflowCharacterIndex;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00015557 File Offset: 0x00013757
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x00015560 File Offset: 0x00013760
		public TMP_Text linkedTextComponent
		{
			get
			{
				return this.m_linkedTextComponent;
			}
			set
			{
				if (value == null)
				{
					this.ReleaseLinkedTextComponent(this.m_linkedTextComponent);
					this.m_linkedTextComponent = value;
				}
				else
				{
					if (this.IsSelfOrLinkedAncestor(value))
					{
						return;
					}
					this.ReleaseLinkedTextComponent(this.m_linkedTextComponent);
					this.m_linkedTextComponent = value;
					this.m_linkedTextComponent.parentLinkedComponent = this;
				}
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x000155C7 File Offset: 0x000137C7
		public bool isTextTruncated
		{
			get
			{
				return this.m_isTextTruncated;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x000155CF File Offset: 0x000137CF
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x000155E4 File Offset: 0x000137E4
		[Obsolete("The \"enableKerning\" property has been deprecated. Use the \"fontFeatures\" property to control what features are enabled on the text component.")]
		public bool enableKerning
		{
			get
			{
				return this.m_ActiveFontFeatures.Contains(OTL_FeatureTag.kern);
			}
			set
			{
				if (this.m_ActiveFontFeatures.Contains(OTL_FeatureTag.kern))
				{
					if (value)
					{
						return;
					}
					this.m_ActiveFontFeatures.Remove(OTL_FeatureTag.kern);
					this.m_enableKerning = false;
				}
				else
				{
					if (!value)
					{
						return;
					}
					this.m_ActiveFontFeatures.Add(OTL_FeatureTag.kern);
					this.m_enableKerning = true;
				}
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0001564F File Offset: 0x0001384F
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00015657 File Offset: 0x00013857
		public List<OTL_FeatureTag> fontFeatures
		{
			get
			{
				return this.m_ActiveFontFeatures;
			}
			set
			{
				if (value == null)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_ActiveFontFeatures = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00015677 File Offset: 0x00013877
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x0001567F File Offset: 0x0001387F
		public bool extraPadding
		{
			get
			{
				return this.m_enableExtraPadding;
			}
			set
			{
				if (this.m_enableExtraPadding == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_enableExtraPadding = value;
				this.UpdateMeshPadding();
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x000156A5 File Offset: 0x000138A5
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x000156AD File Offset: 0x000138AD
		public bool richText
		{
			get
			{
				return this.m_isRichText;
			}
			set
			{
				if (this.m_isRichText == value)
				{
					return;
				}
				this.m_isRichText = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x000156D3 File Offset: 0x000138D3
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x000156DB File Offset: 0x000138DB
		public bool emojiFallbackSupport
		{
			get
			{
				return this.m_EmojiFallbackSupport;
			}
			set
			{
				if (this.m_EmojiFallbackSupport == value)
				{
					return;
				}
				this.m_EmojiFallbackSupport = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00015701 File Offset: 0x00013901
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x00015709 File Offset: 0x00013909
		public bool parseCtrlCharacters
		{
			get
			{
				return this.m_parseCtrlCharacters;
			}
			set
			{
				if (this.m_parseCtrlCharacters == value)
				{
					return;
				}
				this.m_parseCtrlCharacters = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0001572F File Offset: 0x0001392F
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00015737 File Offset: 0x00013937
		public bool isOverlay
		{
			get
			{
				return this.m_isOverlay;
			}
			set
			{
				if (this.m_isOverlay == value)
				{
					return;
				}
				this.m_isOverlay = value;
				this.SetShaderDepth();
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0001575D File Offset: 0x0001395D
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x00015765 File Offset: 0x00013965
		public bool isOrthographic
		{
			get
			{
				return this.m_isOrthographic;
			}
			set
			{
				if (this.m_isOrthographic == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_isOrthographic = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00015785 File Offset: 0x00013985
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x0001578D File Offset: 0x0001398D
		public bool enableCulling
		{
			get
			{
				return this.m_isCullingEnabled;
			}
			set
			{
				if (this.m_isCullingEnabled == value)
				{
					return;
				}
				this.m_isCullingEnabled = value;
				this.SetCulling();
				this.m_havePropertiesChanged = true;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x000157AD File Offset: 0x000139AD
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x000157B5 File Offset: 0x000139B5
		public bool ignoreVisibility
		{
			get
			{
				return this.m_ignoreCulling;
			}
			set
			{
				if (this.m_ignoreCulling == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_ignoreCulling = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x000157CF File Offset: 0x000139CF
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x000157D7 File Offset: 0x000139D7
		public TextureMappingOptions horizontalMapping
		{
			get
			{
				return this.m_horizontalMapping;
			}
			set
			{
				if (this.m_horizontalMapping == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_horizontalMapping = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x000157F7 File Offset: 0x000139F7
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x000157FF File Offset: 0x000139FF
		public TextureMappingOptions verticalMapping
		{
			get
			{
				return this.m_verticalMapping;
			}
			set
			{
				if (this.m_verticalMapping == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_verticalMapping = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x0001581F File Offset: 0x00013A1F
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x00015827 File Offset: 0x00013A27
		public float mappingUvLineOffset
		{
			get
			{
				return this.m_uvLineOffset;
			}
			set
			{
				if (this.m_uvLineOffset == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_uvLineOffset = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00015847 File Offset: 0x00013A47
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x0001584F File Offset: 0x00013A4F
		public TextRenderFlags renderMode
		{
			get
			{
				return this.m_renderMode;
			}
			set
			{
				if (this.m_renderMode == value)
				{
					return;
				}
				this.m_renderMode = value;
				this.m_havePropertiesChanged = true;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00015869 File Offset: 0x00013A69
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x00015871 File Offset: 0x00013A71
		public VertexSortingOrder geometrySortingOrder
		{
			get
			{
				return this.m_geometrySortingOrder;
			}
			set
			{
				this.m_geometrySortingOrder = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00015887 File Offset: 0x00013A87
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x0001588F File Offset: 0x00013A8F
		public bool isTextObjectScaleStatic
		{
			get
			{
				return this.m_IsTextObjectScaleStatic;
			}
			set
			{
				this.m_IsTextObjectScaleStatic = value;
				if (this.m_IsTextObjectScaleStatic)
				{
					TMP_UpdateManager.UnRegisterTextObjectForUpdate(this);
					return;
				}
				TMP_UpdateManager.RegisterTextObjectForUpdate(this);
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x000158AD File Offset: 0x00013AAD
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x000158B5 File Offset: 0x00013AB5
		public bool vertexBufferAutoSizeReduction
		{
			get
			{
				return this.m_VertexBufferAutoSizeReduction;
			}
			set
			{
				this.m_VertexBufferAutoSizeReduction = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x000158CB File Offset: 0x00013ACB
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x000158D3 File Offset: 0x00013AD3
		public int firstVisibleCharacter
		{
			get
			{
				return this.m_firstVisibleCharacter;
			}
			set
			{
				if (this.m_firstVisibleCharacter == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_firstVisibleCharacter = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x000158F3 File Offset: 0x00013AF3
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x000158FB File Offset: 0x00013AFB
		public int maxVisibleCharacters
		{
			get
			{
				return this.m_maxVisibleCharacters;
			}
			set
			{
				if (this.m_maxVisibleCharacters == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_maxVisibleCharacters = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0001591B File Offset: 0x00013B1B
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x00015923 File Offset: 0x00013B23
		public int maxVisibleWords
		{
			get
			{
				return this.m_maxVisibleWords;
			}
			set
			{
				if (this.m_maxVisibleWords == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_maxVisibleWords = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00015943 File Offset: 0x00013B43
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0001594B File Offset: 0x00013B4B
		public int maxVisibleLines
		{
			get
			{
				return this.m_maxVisibleLines;
			}
			set
			{
				if (this.m_maxVisibleLines == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_maxVisibleLines = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0001596B File Offset: 0x00013B6B
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00015973 File Offset: 0x00013B73
		public bool useMaxVisibleDescender
		{
			get
			{
				return this.m_useMaxVisibleDescender;
			}
			set
			{
				if (this.m_useMaxVisibleDescender == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_useMaxVisibleDescender = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00015993 File Offset: 0x00013B93
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x0001599B File Offset: 0x00013B9B
		public int pageToDisplay
		{
			get
			{
				return this.m_pageToDisplay;
			}
			set
			{
				if (this.m_pageToDisplay == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_pageToDisplay = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x000159BB File Offset: 0x00013BBB
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x000159C3 File Offset: 0x00013BC3
		public virtual Vector4 margin
		{
			get
			{
				return this.m_margin;
			}
			set
			{
				if (this.m_margin == value)
				{
					return;
				}
				this.m_margin = value;
				this.ComputeMarginSize();
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x000159EE File Offset: 0x00013BEE
		public TMP_TextInfo textInfo
		{
			get
			{
				if (this.m_textInfo == null)
				{
					this.m_textInfo = new TMP_TextInfo(this);
				}
				return this.m_textInfo;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00015A0A File Offset: 0x00013C0A
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00015A12 File Offset: 0x00013C12
		public bool havePropertiesChanged
		{
			get
			{
				return this.m_havePropertiesChanged;
			}
			set
			{
				if (this.m_havePropertiesChanged == value)
				{
					return;
				}
				this.m_havePropertiesChanged = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00015A2B File Offset: 0x00013C2B
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00015A33 File Offset: 0x00013C33
		public bool isUsingLegacyAnimationComponent
		{
			get
			{
				return this.m_isUsingLegacyAnimationComponent;
			}
			set
			{
				this.m_isUsingLegacyAnimationComponent = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00015A3C File Offset: 0x00013C3C
		public new Transform transform
		{
			get
			{
				if (this.m_transform == null)
				{
					this.m_transform = base.GetComponent<Transform>();
				}
				return this.m_transform;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00015A5E File Offset: 0x00013C5E
		public new RectTransform rectTransform
		{
			get
			{
				if (this.m_rectTransform == null)
				{
					this.m_rectTransform = base.GetComponent<RectTransform>();
				}
				return this.m_rectTransform;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x00015A80 File Offset: 0x00013C80
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x00015A88 File Offset: 0x00013C88
		public virtual bool autoSizeTextContainer { get; set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00015A91 File Offset: 0x00013C91
		public virtual Mesh mesh
		{
			get
			{
				return this.m_mesh;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00015A99 File Offset: 0x00013C99
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00015AA1 File Offset: 0x00013CA1
		public bool isVolumetricText
		{
			get
			{
				return this.m_isVolumetricText;
			}
			set
			{
				if (this.m_isVolumetricText == value)
				{
					return;
				}
				this.m_havePropertiesChanged = value;
				this.m_textInfo.ResetVertexLayout(value);
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00015ACC File Offset: 0x00013CCC
		public Bounds bounds
		{
			get
			{
				if (this.m_mesh == null)
				{
					return default(Bounds);
				}
				return this.GetCompoundBounds();
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00015AF8 File Offset: 0x00013CF8
		public Bounds textBounds
		{
			get
			{
				if (this.m_textInfo == null)
				{
					return default(Bounds);
				}
				return this.GetTextBounds();
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600044D RID: 1101 RVA: 0x00015B20 File Offset: 0x00013D20
		// (remove) Token: 0x0600044E RID: 1102 RVA: 0x00015B54 File Offset: 0x00013D54
		public static event Func<int, string, TMP_FontAsset> OnFontAssetRequest;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600044F RID: 1103 RVA: 0x00015B88 File Offset: 0x00013D88
		// (remove) Token: 0x06000450 RID: 1104 RVA: 0x00015BBC File Offset: 0x00013DBC
		public static event Func<int, string, TMP_SpriteAsset> OnSpriteAssetRequest;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000451 RID: 1105 RVA: 0x00015BF0 File Offset: 0x00013DF0
		// (remove) Token: 0x06000452 RID: 1106 RVA: 0x00015C24 File Offset: 0x00013E24
		public static event TMP_Text.MissingCharacterEventCallback OnMissingCharacter;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000453 RID: 1107 RVA: 0x00015C58 File Offset: 0x00013E58
		// (remove) Token: 0x06000454 RID: 1108 RVA: 0x00015C90 File Offset: 0x00013E90
		public virtual event Action<TMP_TextInfo> OnPreRenderText = delegate
		{
		};

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00015CC8 File Offset: 0x00013EC8
		protected TMP_SpriteAnimator spriteAnimator
		{
			get
			{
				if (this.m_spriteAnimator == null)
				{
					this.m_spriteAnimator = base.GetComponent<TMP_SpriteAnimator>();
					if (this.m_spriteAnimator == null)
					{
						this.m_spriteAnimator = base.gameObject.AddComponent<TMP_SpriteAnimator>();
					}
				}
				return this.m_spriteAnimator;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00015D14 File Offset: 0x00013F14
		public float flexibleHeight
		{
			get
			{
				return this.m_flexibleHeight;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00015D1C File Offset: 0x00013F1C
		public float flexibleWidth
		{
			get
			{
				return this.m_flexibleWidth;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00015D24 File Offset: 0x00013F24
		public float minWidth
		{
			get
			{
				return this.m_minWidth;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00015D2C File Offset: 0x00013F2C
		public float minHeight
		{
			get
			{
				return this.m_minHeight;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00015D34 File Offset: 0x00013F34
		public float maxWidth
		{
			get
			{
				return this.m_maxWidth;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00015D3C File Offset: 0x00013F3C
		public float maxHeight
		{
			get
			{
				return this.m_maxHeight;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00015D44 File Offset: 0x00013F44
		protected LayoutElement layoutElement
		{
			get
			{
				if (this.m_LayoutElement == null)
				{
					this.m_LayoutElement = base.GetComponent<LayoutElement>();
				}
				return this.m_LayoutElement;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00015D66 File Offset: 0x00013F66
		public virtual float preferredWidth
		{
			get
			{
				this.m_preferredWidth = this.GetPreferredWidth();
				return this.m_preferredWidth;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00015D7A File Offset: 0x00013F7A
		public virtual float preferredHeight
		{
			get
			{
				this.m_preferredHeight = this.GetPreferredHeight();
				return this.m_preferredHeight;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00015D8E File Offset: 0x00013F8E
		public virtual float renderedWidth
		{
			get
			{
				return this.GetRenderedWidth();
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00015D96 File Offset: 0x00013F96
		public virtual float renderedHeight
		{
			get
			{
				return this.GetRenderedHeight();
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x00015D9E File Offset: 0x00013F9E
		public int layoutPriority
		{
			get
			{
				return this.m_layoutPriority;
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00015DA6 File Offset: 0x00013FA6
		protected virtual void LoadFontAsset()
		{
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00015DA8 File Offset: 0x00013FA8
		protected virtual void SetSharedMaterial(Material mat)
		{
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00015DAA File Offset: 0x00013FAA
		protected virtual Material GetMaterial(Material mat)
		{
			return null;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00015DAD File Offset: 0x00013FAD
		protected virtual void SetFontBaseMaterial(Material mat)
		{
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00015DAF File Offset: 0x00013FAF
		protected virtual Material[] GetSharedMaterials()
		{
			return null;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00015DB2 File Offset: 0x00013FB2
		protected virtual void SetSharedMaterials(Material[] materials)
		{
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00015DB4 File Offset: 0x00013FB4
		protected virtual Material[] GetMaterials(Material[] mats)
		{
			return null;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00015DB7 File Offset: 0x00013FB7
		protected virtual Material CreateMaterialInstance(Material source)
		{
			Material material = new Material(source);
			material.shaderKeywords = source.shaderKeywords;
			material.name += " (Instance)";
			return material;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00015DE4 File Offset: 0x00013FE4
		protected void SetVertexColorGradient(TMP_ColorGradient gradient)
		{
			if (gradient == null)
			{
				return;
			}
			this.m_fontColorGradient.bottomLeft = gradient.bottomLeft;
			this.m_fontColorGradient.bottomRight = gradient.bottomRight;
			this.m_fontColorGradient.topLeft = gradient.topLeft;
			this.m_fontColorGradient.topRight = gradient.topRight;
			this.SetVerticesDirty();
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00015E45 File Offset: 0x00014045
		protected void SetTextSortingOrder(VertexSortingOrder order)
		{
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00015E47 File Offset: 0x00014047
		protected void SetTextSortingOrder(int[] order)
		{
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00015E49 File Offset: 0x00014049
		protected virtual void SetFaceColor(Color32 color)
		{
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00015E4B File Offset: 0x0001404B
		protected virtual void SetOutlineColor(Color32 color)
		{
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00015E4D File Offset: 0x0001404D
		protected virtual void SetOutlineThickness(float thickness)
		{
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00015E4F File Offset: 0x0001404F
		protected virtual void SetShaderDepth()
		{
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00015E51 File Offset: 0x00014051
		protected virtual void SetCulling()
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00015E53 File Offset: 0x00014053
		internal virtual void UpdateCulling()
		{
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00015E58 File Offset: 0x00014058
		protected virtual float GetPaddingForMaterial()
		{
			ShaderUtilities.GetShaderPropertyIDs();
			if (this.m_sharedMaterial == null)
			{
				return 0f;
			}
			this.m_padding = ShaderUtilities.GetPadding(this.m_sharedMaterial, this.m_enableExtraPadding, this.m_isUsingBold);
			this.m_isMaskingEnabled = ShaderUtilities.IsMaskingEnabled(this.m_sharedMaterial);
			this.m_isSDFShader = this.m_sharedMaterial.HasProperty(ShaderUtilities.ID_WeightNormal);
			return this.m_padding;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00015EC8 File Offset: 0x000140C8
		protected virtual float GetPaddingForMaterial(Material mat)
		{
			if (mat == null)
			{
				return 0f;
			}
			this.m_padding = ShaderUtilities.GetPadding(mat, this.m_enableExtraPadding, this.m_isUsingBold);
			this.m_isMaskingEnabled = ShaderUtilities.IsMaskingEnabled(this.m_sharedMaterial);
			this.m_isSDFShader = mat.HasProperty(ShaderUtilities.ID_WeightNormal);
			return this.m_padding;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00015F24 File Offset: 0x00014124
		protected virtual Vector3[] GetTextContainerLocalCorners()
		{
			return null;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00015F27 File Offset: 0x00014127
		public virtual void ForceMeshUpdate(bool ignoreActiveState = false, bool forceTextReparsing = false)
		{
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00015F29 File Offset: 0x00014129
		public virtual void UpdateGeometry(Mesh mesh, int index)
		{
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00015F2B File Offset: 0x0001412B
		public virtual void UpdateVertexData(TMP_VertexDataUpdateFlags flags)
		{
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00015F2D File Offset: 0x0001412D
		public virtual void UpdateVertexData()
		{
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00015F2F File Offset: 0x0001412F
		public virtual void SetVertices(Vector3[] vertices)
		{
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00015F31 File Offset: 0x00014131
		public virtual void UpdateMeshPadding()
		{
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00015F33 File Offset: 0x00014133
		public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
			base.CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha);
			this.InternalCrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00015F4B File Offset: 0x0001414B
		public override void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
			base.CrossFadeAlpha(alpha, duration, ignoreTimeScale);
			this.InternalCrossFadeAlpha(alpha, duration, ignoreTimeScale);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00015F5F File Offset: 0x0001415F
		protected virtual void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00015F61 File Offset: 0x00014161
		protected virtual void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00015F64 File Offset: 0x00014164
		protected void ParseInputText()
		{
			switch (this.m_inputSource)
			{
			case TMP_Text.TextInputSources.TextInputBox:
			case TMP_Text.TextInputSources.TextString:
				this.PopulateTextBackingArray((this.m_TextPreprocessor == null) ? this.m_text : this.m_TextPreprocessor.PreprocessText(this.m_text));
				this.PopulateTextProcessingArray();
				break;
			}
			this.SetArraySizes(this.m_TextProcessingArray);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00015FCC File Offset: 0x000141CC
		private void PopulateTextBackingArray(string sourceText)
		{
			int num = ((sourceText == null) ? 0 : sourceText.Length);
			this.PopulateTextBackingArray(sourceText, 0, num);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00015FF0 File Offset: 0x000141F0
		private void PopulateTextBackingArray(string sourceText, int start, int length)
		{
			int num = 0;
			int i;
			if (sourceText == null)
			{
				i = 0;
				length = 0;
			}
			else
			{
				i = Mathf.Clamp(start, 0, sourceText.Length);
				length = Mathf.Clamp(length, 0, (start + length < sourceText.Length) ? length : (sourceText.Length - start));
			}
			if (length >= this.m_TextBackingArray.Capacity)
			{
				this.m_TextBackingArray.Resize(length);
			}
			int num2 = i + length;
			while (i < num2)
			{
				this.m_TextBackingArray[num] = (uint)sourceText[i];
				num++;
				i++;
			}
			this.m_TextBackingArray[num] = 0U;
			this.m_TextBackingArray.Count = num;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00016090 File Offset: 0x00014290
		private void PopulateTextBackingArray(StringBuilder sourceText, int start, int length)
		{
			int num = 0;
			int i;
			if (sourceText == null)
			{
				i = 0;
				length = 0;
			}
			else
			{
				i = Mathf.Clamp(start, 0, sourceText.Length);
				length = Mathf.Clamp(length, 0, (start + length < sourceText.Length) ? length : (sourceText.Length - start));
			}
			if (length >= this.m_TextBackingArray.Capacity)
			{
				this.m_TextBackingArray.Resize(length);
			}
			int num2 = i + length;
			while (i < num2)
			{
				this.m_TextBackingArray[num] = (uint)sourceText[i];
				num++;
				i++;
			}
			this.m_TextBackingArray[num] = 0U;
			this.m_TextBackingArray.Count = num;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00016130 File Offset: 0x00014330
		private void PopulateTextBackingArray(char[] sourceText, int start, int length)
		{
			int num = 0;
			int i;
			if (sourceText == null)
			{
				i = 0;
				length = 0;
			}
			else
			{
				i = Mathf.Clamp(start, 0, sourceText.Length);
				length = Mathf.Clamp(length, 0, (start + length < sourceText.Length) ? length : (sourceText.Length - start));
			}
			if (length >= this.m_TextBackingArray.Capacity)
			{
				this.m_TextBackingArray.Resize(length);
			}
			int num2 = i + length;
			while (i < num2)
			{
				this.m_TextBackingArray[num] = (uint)sourceText[i];
				num++;
				i++;
			}
			this.m_TextBackingArray[num] = 0U;
			this.m_TextBackingArray.Count = num;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x000161C4 File Offset: 0x000143C4
		private void PopulateTextProcessingArray()
		{
			int count = this.m_TextBackingArray.Count;
			if (this.m_TextProcessingArray.Length < count)
			{
				this.ResizeInternalArray<TMP_Text.TextProcessingElement>(ref this.m_TextProcessingArray, count);
			}
			TMP_TextProcessingStack<int>.SetDefault(this.m_TextStyleStacks, 0);
			this.m_TextStyleStackDepth = 0;
			int num = 0;
			if (this.textStyle.hashCode != -1183493901)
			{
				this.InsertOpeningStyleTag(this.m_TextStyle, ref this.m_TextProcessingArray, ref num);
			}
			this.tag_NoParsing = false;
			int i = 0;
			while (i < count)
			{
				uint num2 = this.m_TextBackingArray[i];
				if (num2 == 0U)
				{
					break;
				}
				if (num2 != 92U || i >= count - 1)
				{
					goto IL_030C;
				}
				uint num3 = this.m_TextBackingArray[i + 1];
				if (num3 != 85U)
				{
					if (num3 != 92U)
					{
						switch (num3)
						{
						case 110U:
							if (!this.m_parseCtrlCharacters)
							{
								goto IL_030C;
							}
							this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
							{
								elementType = TextProcessingElementType.TextCharacterElement,
								stringIndex = i,
								length = 1,
								unicode = 10U
							};
							i++;
							num++;
							break;
						case 111U:
						case 112U:
						case 113U:
						case 115U:
							goto IL_030C;
						case 114U:
							if (!this.m_parseCtrlCharacters)
							{
								goto IL_030C;
							}
							this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
							{
								elementType = TextProcessingElementType.TextCharacterElement,
								stringIndex = i,
								length = 1,
								unicode = 13U
							};
							i++;
							num++;
							break;
						case 116U:
							if (!this.m_parseCtrlCharacters)
							{
								goto IL_030C;
							}
							this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
							{
								elementType = TextProcessingElementType.TextCharacterElement,
								stringIndex = i,
								length = 1,
								unicode = 9U
							};
							i++;
							num++;
							break;
						case 117U:
							if (count <= i + 5 || !this.IsValidUTF16(this.m_TextBackingArray, i + 2))
							{
								goto IL_030C;
							}
							this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
							{
								elementType = TextProcessingElementType.TextCharacterElement,
								stringIndex = i,
								length = 6,
								unicode = this.GetUTF16(this.m_TextBackingArray, i + 2)
							};
							i += 5;
							num++;
							break;
						case 118U:
							if (!this.m_parseCtrlCharacters)
							{
								goto IL_030C;
							}
							this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
							{
								elementType = TextProcessingElementType.TextCharacterElement,
								stringIndex = i,
								length = 1,
								unicode = 11U
							};
							i++;
							num++;
							break;
						default:
							goto IL_030C;
						}
					}
					else
					{
						if (this.m_parseCtrlCharacters)
						{
							i++;
							goto IL_030C;
						}
						goto IL_030C;
					}
				}
				else
				{
					if (count <= i + 9 || !this.IsValidUTF32(this.m_TextBackingArray, i + 2))
					{
						goto IL_030C;
					}
					this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
					{
						elementType = TextProcessingElementType.TextCharacterElement,
						stringIndex = i,
						length = 10,
						unicode = this.GetUTF32(this.m_TextBackingArray, i + 2)
					};
					i += 9;
					num++;
				}
				IL_088D:
				i++;
				continue;
				IL_030C:
				if (num2 >= 55296U && num2 <= 56319U && count > i + 1 && this.m_TextBackingArray[i + 1] >= 56320U && this.m_TextBackingArray[i + 1] <= 57343U)
				{
					this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
					{
						elementType = TextProcessingElementType.TextCharacterElement,
						stringIndex = i,
						length = 2,
						unicode = TMP_TextParsingUtilities.ConvertToUTF32(num2, this.m_TextBackingArray[i + 1])
					};
					i++;
					num++;
					goto IL_088D;
				}
				if (num2 == 60U && this.m_isRichText)
				{
					MarkupTag markupTagHashCode = (MarkupTag)this.GetMarkupTagHashCode(this.m_TextBackingArray, i + 1);
					if (markupTagHashCode <= MarkupTag.CR)
					{
						if (markupTagHashCode <= MarkupTag.A)
						{
							if (markupTagHashCode != MarkupTag.NO_PARSE)
							{
								if (markupTagHashCode != MarkupTag.SLASH_NO_PARSE)
								{
									if (markupTagHashCode == MarkupTag.A)
									{
										if (this.m_TextBackingArray.Count > i + 4 && this.m_TextBackingArray[i + 3] == 104U && this.m_TextBackingArray[i + 4] == 114U)
										{
											this.InsertOpeningTextStyle(this.GetStyle(65), ref this.m_TextProcessingArray, ref num);
										}
									}
								}
								else
								{
									this.tag_NoParsing = false;
								}
							}
							else
							{
								this.tag_NoParsing = true;
							}
						}
						else if (markupTagHashCode != MarkupTag.SLASH_A)
						{
							if (markupTagHashCode != MarkupTag.BR)
							{
								if (markupTagHashCode == MarkupTag.CR)
								{
									if (!this.tag_NoParsing)
									{
										if (num == this.m_TextProcessingArray.Length)
										{
											this.ResizeInternalArray<TMP_Text.TextProcessingElement>(ref this.m_TextProcessingArray);
										}
										this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
										{
											elementType = TextProcessingElementType.TextCharacterElement,
											stringIndex = i,
											length = 4,
											unicode = 13U
										};
										num++;
										i += 3;
										goto IL_088D;
									}
								}
							}
							else if (!this.tag_NoParsing)
							{
								if (num == this.m_TextProcessingArray.Length)
								{
									this.ResizeInternalArray<TMP_Text.TextProcessingElement>(ref this.m_TextProcessingArray);
								}
								this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
								{
									elementType = TextProcessingElementType.TextCharacterElement,
									stringIndex = i,
									length = 4,
									unicode = 10U
								};
								num++;
								i += 3;
								goto IL_088D;
							}
						}
						else
						{
							this.InsertClosingTextStyle(this.GetStyle(65), ref this.m_TextProcessingArray, ref num);
						}
					}
					else if (markupTagHashCode <= MarkupTag.NBSP)
					{
						if (markupTagHashCode != MarkupTag.SHY)
						{
							if (markupTagHashCode != MarkupTag.ZWJ)
							{
								if (markupTagHashCode == MarkupTag.NBSP)
								{
									if (!this.tag_NoParsing)
									{
										if (num == this.m_TextProcessingArray.Length)
										{
											this.ResizeInternalArray<TMP_Text.TextProcessingElement>(ref this.m_TextProcessingArray);
										}
										this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
										{
											elementType = TextProcessingElementType.TextCharacterElement,
											stringIndex = i,
											length = 6,
											unicode = 160U
										};
										num++;
										i += 5;
										goto IL_088D;
									}
								}
							}
							else if (!this.tag_NoParsing)
							{
								if (num == this.m_TextProcessingArray.Length)
								{
									this.ResizeInternalArray<TMP_Text.TextProcessingElement>(ref this.m_TextProcessingArray);
								}
								this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
								{
									elementType = TextProcessingElementType.TextCharacterElement,
									stringIndex = i,
									length = 5,
									unicode = 8205U
								};
								num++;
								i += 4;
								goto IL_088D;
							}
						}
						else if (!this.tag_NoParsing)
						{
							if (num == this.m_TextProcessingArray.Length)
							{
								this.ResizeInternalArray<TMP_Text.TextProcessingElement>(ref this.m_TextProcessingArray);
							}
							this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
							{
								elementType = TextProcessingElementType.TextCharacterElement,
								stringIndex = i,
								length = 5,
								unicode = 173U
							};
							num++;
							i += 4;
							goto IL_088D;
						}
					}
					else if (markupTagHashCode != MarkupTag.ZWSP)
					{
						if (markupTagHashCode != MarkupTag.STYLE)
						{
							if (markupTagHashCode == MarkupTag.SLASH_STYLE)
							{
								if (!this.tag_NoParsing)
								{
									int j = num;
									this.ReplaceClosingStyleTag(ref this.m_TextProcessingArray, ref num);
									while (j < num)
									{
										this.m_TextProcessingArray[j].stringIndex = i;
										this.m_TextProcessingArray[j].length = 8;
										j++;
									}
									i += 7;
									goto IL_088D;
								}
							}
						}
						else if (!this.tag_NoParsing)
						{
							int k = num;
							int num4;
							if (this.ReplaceOpeningStyleTag(ref this.m_TextBackingArray, i, out num4, ref this.m_TextProcessingArray, ref num))
							{
								while (k < num)
								{
									this.m_TextProcessingArray[k].stringIndex = i;
									this.m_TextProcessingArray[k].length = num4 - i + 1;
									k++;
								}
								i = num4;
								goto IL_088D;
							}
						}
					}
					else if (!this.tag_NoParsing)
					{
						if (num == this.m_TextProcessingArray.Length)
						{
							this.ResizeInternalArray<TMP_Text.TextProcessingElement>(ref this.m_TextProcessingArray);
						}
						this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
						{
							elementType = TextProcessingElementType.TextCharacterElement,
							stringIndex = i,
							length = 6,
							unicode = 8203U
						};
						num++;
						i += 5;
						goto IL_088D;
					}
				}
				if (num == this.m_TextProcessingArray.Length)
				{
					this.ResizeInternalArray<TMP_Text.TextProcessingElement>(ref this.m_TextProcessingArray);
				}
				this.m_TextProcessingArray[num] = new TMP_Text.TextProcessingElement
				{
					elementType = TextProcessingElementType.TextCharacterElement,
					stringIndex = i,
					length = 1,
					unicode = num2
				};
				num++;
				goto IL_088D;
			}
			this.m_TextStyleStackDepth = 0;
			if (this.textStyle.hashCode != -1183493901)
			{
				this.InsertClosingStyleTag(ref this.m_TextProcessingArray, ref num);
			}
			if (num == this.m_TextProcessingArray.Length)
			{
				this.ResizeInternalArray<TMP_Text.TextProcessingElement>(ref this.m_TextProcessingArray);
			}
			this.m_TextProcessingArray[num].unicode = 0U;
			this.m_InternalTextProcessingArraySize = num;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00016AC0 File Offset: 0x00014CC0
		private void SetTextInternal(string sourceText)
		{
			int num = ((sourceText == null) ? 0 : sourceText.Length);
			this.PopulateTextBackingArray(sourceText, 0, num);
			TMP_Text.TextInputSources inputSource = this.m_inputSource;
			this.m_inputSource = TMP_Text.TextInputSources.TextString;
			this.PopulateTextProcessingArray();
			this.m_inputSource = inputSource;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00016B00 File Offset: 0x00014D00
		public void SetText(string sourceText)
		{
			int num = ((sourceText == null) ? 0 : sourceText.Length);
			this.PopulateTextBackingArray(sourceText, 0, num);
			this.m_text = sourceText;
			this.m_inputSource = TMP_Text.TextInputSources.TextString;
			this.PopulateTextProcessingArray();
			this.m_havePropertiesChanged = true;
			this.SetVerticesDirty();
			this.SetLayoutDirty();
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00016B4C File Offset: 0x00014D4C
		[Obsolete("Use the SetText(string) function instead.")]
		public void SetText(string sourceText, bool syncTextInputBox = true)
		{
			int num = ((sourceText == null) ? 0 : sourceText.Length);
			this.PopulateTextBackingArray(sourceText, 0, num);
			this.m_text = sourceText;
			this.m_inputSource = TMP_Text.TextInputSources.TextString;
			this.PopulateTextProcessingArray();
			this.m_havePropertiesChanged = true;
			this.SetVerticesDirty();
			this.SetLayoutDirty();
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00016B98 File Offset: 0x00014D98
		public void SetText(string sourceText, float arg0)
		{
			this.SetText(sourceText, arg0, 0f, 0f, 0f, 0f, 0f, 0f, 0f);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00016BD0 File Offset: 0x00014DD0
		public void SetText(string sourceText, float arg0, float arg1)
		{
			this.SetText(sourceText, arg0, arg1, 0f, 0f, 0f, 0f, 0f, 0f);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00016C04 File Offset: 0x00014E04
		public void SetText(string sourceText, float arg0, float arg1, float arg2)
		{
			this.SetText(sourceText, arg0, arg1, arg2, 0f, 0f, 0f, 0f, 0f);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00016C38 File Offset: 0x00014E38
		public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3)
		{
			this.SetText(sourceText, arg0, arg1, arg2, arg3, 0f, 0f, 0f, 0f);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00016C68 File Offset: 0x00014E68
		public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4)
		{
			this.SetText(sourceText, arg0, arg1, arg2, arg3, arg4, 0f, 0f, 0f);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00016C94 File Offset: 0x00014E94
		public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5)
		{
			this.SetText(sourceText, arg0, arg1, arg2, arg3, arg4, arg5, 0f, 0f);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00016CBC File Offset: 0x00014EBC
		public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6)
		{
			this.SetText(sourceText, arg0, arg1, arg2, arg3, arg4, arg5, arg6, 0f);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00016CE4 File Offset: 0x00014EE4
		public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int i = 0;
			int num5 = 0;
			while (i < sourceText.Length)
			{
				char c = sourceText[i];
				if (c == '{')
				{
					num4 = 1;
				}
				else if (c == '}')
				{
					switch (num)
					{
					case 0:
						this.AddFloatToInternalTextBackingArray(arg0, num2, num3, ref num5);
						break;
					case 1:
						this.AddFloatToInternalTextBackingArray(arg1, num2, num3, ref num5);
						break;
					case 2:
						this.AddFloatToInternalTextBackingArray(arg2, num2, num3, ref num5);
						break;
					case 3:
						this.AddFloatToInternalTextBackingArray(arg3, num2, num3, ref num5);
						break;
					case 4:
						this.AddFloatToInternalTextBackingArray(arg4, num2, num3, ref num5);
						break;
					case 5:
						this.AddFloatToInternalTextBackingArray(arg5, num2, num3, ref num5);
						break;
					case 6:
						this.AddFloatToInternalTextBackingArray(arg6, num2, num3, ref num5);
						break;
					case 7:
						this.AddFloatToInternalTextBackingArray(arg7, num2, num3, ref num5);
						break;
					}
					num = 0;
					num4 = 0;
					num2 = 0;
					num3 = 0;
				}
				else if (num4 == 1 && c >= '0' && c <= '8')
				{
					num = (int)(c - '0');
					num4 = 2;
				}
				else
				{
					if (num4 == 2)
					{
						if (c == ':')
						{
							goto IL_0150;
						}
						if (c == '.')
						{
							num4 = 3;
							goto IL_0150;
						}
						if (c == '#')
						{
							goto IL_0150;
						}
						if (c == '0')
						{
							num2++;
							goto IL_0150;
						}
						if (c == ',')
						{
							goto IL_0150;
						}
						if (c >= '1' && c <= '9')
						{
							num3 = (int)(c - '0');
							goto IL_0150;
						}
					}
					if (num4 == 3 && c == '0')
					{
						num3++;
					}
					else
					{
						this.m_TextBackingArray[num5] = (uint)c;
						num5++;
					}
				}
				IL_0150:
				i++;
			}
			this.m_TextBackingArray[num5] = 0U;
			this.m_TextBackingArray.Count = num5;
			this.m_IsTextBackingStringDirty = true;
			this.m_inputSource = TMP_Text.TextInputSources.SetText;
			this.PopulateTextProcessingArray();
			this.m_havePropertiesChanged = true;
			this.SetVerticesDirty();
			this.SetLayoutDirty();
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00016E98 File Offset: 0x00015098
		public void SetText(StringBuilder sourceText)
		{
			int num = ((sourceText == null) ? 0 : sourceText.Length);
			this.SetText(sourceText, 0, num);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00016EBB File Offset: 0x000150BB
		private void SetText(StringBuilder sourceText, int start, int length)
		{
			this.PopulateTextBackingArray(sourceText, start, length);
			this.m_IsTextBackingStringDirty = true;
			this.m_inputSource = TMP_Text.TextInputSources.SetTextArray;
			this.PopulateTextProcessingArray();
			this.m_havePropertiesChanged = true;
			this.SetVerticesDirty();
			this.SetLayoutDirty();
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00016EF0 File Offset: 0x000150F0
		public void SetText(char[] sourceText)
		{
			int num = ((sourceText == null) ? 0 : sourceText.Length);
			this.SetCharArray(sourceText, 0, num);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00016F10 File Offset: 0x00015110
		public void SetText(char[] sourceText, int start, int length)
		{
			this.SetCharArray(sourceText, start, length);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00016F1C File Offset: 0x0001511C
		public void SetCharArray(char[] sourceText)
		{
			int num = ((sourceText == null) ? 0 : sourceText.Length);
			this.SetCharArray(sourceText, 0, num);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00016F3C File Offset: 0x0001513C
		public void SetCharArray(char[] sourceText, int start, int length)
		{
			this.PopulateTextBackingArray(sourceText, start, length);
			this.m_IsTextBackingStringDirty = true;
			this.m_inputSource = TMP_Text.TextInputSources.SetTextArray;
			this.PopulateTextProcessingArray();
			this.m_havePropertiesChanged = true;
			this.SetVerticesDirty();
			this.SetLayoutDirty();
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00016F70 File Offset: 0x00015170
		private TMP_Style GetStyle(int hashCode)
		{
			TMP_Style tmp_Style = null;
			if (this.m_StyleSheet != null)
			{
				tmp_Style = this.m_StyleSheet.GetStyle(hashCode);
				if (tmp_Style != null)
				{
					return tmp_Style;
				}
			}
			if (TMP_Settings.defaultStyleSheet != null)
			{
				tmp_Style = TMP_Settings.defaultStyleSheet.GetStyle(hashCode);
			}
			return tmp_Style;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00016FBC File Offset: 0x000151BC
		private void InsertOpeningTextStyle(TMP_Style style, ref TMP_Text.TextProcessingElement[] charBuffer, ref int writeIndex)
		{
			this.m_TextStyleStackDepth++;
			this.m_TextStyleStacks[this.m_TextStyleStackDepth].Push(style.hashCode);
			uint[] styleOpeningTagArray = style.styleOpeningTagArray;
			this.InsertTextStyleInTextProcessingArray(ref charBuffer, ref writeIndex, styleOpeningTagArray);
			this.m_TextStyleStackDepth--;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00017014 File Offset: 0x00015214
		private void InsertClosingTextStyle(TMP_Style style, ref TMP_Text.TextProcessingElement[] charBuffer, ref int writeIndex)
		{
			this.m_TextStyleStackDepth++;
			this.m_TextStyleStacks[this.m_TextStyleStackDepth].Push(style.hashCode);
			uint[] styleClosingTagArray = style.styleClosingTagArray;
			this.InsertTextStyleInTextProcessingArray(ref charBuffer, ref writeIndex, styleClosingTagArray);
			this.m_TextStyleStackDepth--;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001706C File Offset: 0x0001526C
		private void InsertTextStyleInTextProcessingArray(ref TMP_Text.TextProcessingElement[] charBuffer, ref int writeIndex, uint[] styleDefinition)
		{
			int num = styleDefinition.Length;
			if (writeIndex + num >= charBuffer.Length)
			{
				this.ResizeInternalArray<TMP_Text.TextProcessingElement>(ref charBuffer, writeIndex + num);
			}
			int i = 0;
			while (i < num)
			{
				uint num2 = styleDefinition[i];
				if (num2 == 92U && i + 1 < num)
				{
					uint num3 = styleDefinition[i + 1];
					if (num3 <= 92U)
					{
						if (num3 != 85U)
						{
							if (num3 == 92U)
							{
								i++;
							}
						}
						else if (i + 9 < num)
						{
							num2 = this.GetUTF32(styleDefinition, i + 2);
							i += 9;
						}
					}
					else if (num3 != 110U)
					{
						switch (num3)
						{
						case 117U:
							if (i + 5 < num)
							{
								num2 = this.GetUTF16(styleDefinition, i + 2);
								i += 5;
							}
							break;
						}
					}
					else
					{
						num2 = 10U;
						i++;
					}
				}
				if (num2 != 60U)
				{
					goto IL_02A4;
				}
				MarkupTag markupTagHashCode = (MarkupTag)this.GetMarkupTagHashCode(styleDefinition, i + 1);
				if (markupTagHashCode <= MarkupTag.SHY)
				{
					if (markupTagHashCode <= MarkupTag.SLASH_NO_PARSE)
					{
						if (markupTagHashCode == MarkupTag.NO_PARSE)
						{
							this.tag_NoParsing = true;
							goto IL_02A4;
						}
						if (markupTagHashCode != MarkupTag.SLASH_NO_PARSE)
						{
							goto IL_02A4;
						}
						this.tag_NoParsing = false;
						goto IL_02A4;
					}
					else if (markupTagHashCode != MarkupTag.BR)
					{
						if (markupTagHashCode != MarkupTag.CR)
						{
							if (markupTagHashCode != MarkupTag.SHY)
							{
								goto IL_02A4;
							}
							if (this.tag_NoParsing)
							{
								goto IL_02A4;
							}
							charBuffer[writeIndex].unicode = 173U;
							writeIndex++;
							i += 4;
						}
						else
						{
							if (this.tag_NoParsing)
							{
								goto IL_02A4;
							}
							charBuffer[writeIndex].unicode = 13U;
							writeIndex++;
							i += 3;
						}
					}
					else
					{
						if (this.tag_NoParsing)
						{
							goto IL_02A4;
						}
						charBuffer[writeIndex].unicode = 10U;
						writeIndex++;
						i += 3;
					}
				}
				else if (markupTagHashCode <= MarkupTag.NBSP)
				{
					if (markupTagHashCode != MarkupTag.ZWJ)
					{
						if (markupTagHashCode != MarkupTag.NBSP)
						{
							goto IL_02A4;
						}
						if (this.tag_NoParsing)
						{
							goto IL_02A4;
						}
						charBuffer[writeIndex].unicode = 160U;
						writeIndex++;
						i += 5;
					}
					else
					{
						if (this.tag_NoParsing)
						{
							goto IL_02A4;
						}
						charBuffer[writeIndex].unicode = 8205U;
						writeIndex++;
						i += 4;
					}
				}
				else if (markupTagHashCode != MarkupTag.ZWSP)
				{
					if (markupTagHashCode != MarkupTag.STYLE)
					{
						if (markupTagHashCode != MarkupTag.SLASH_STYLE)
						{
							goto IL_02A4;
						}
						if (this.tag_NoParsing)
						{
							goto IL_02A4;
						}
						this.ReplaceClosingStyleTag(ref charBuffer, ref writeIndex);
						i += 7;
					}
					else
					{
						int num4;
						if (this.tag_NoParsing || !this.ReplaceOpeningStyleTag(ref styleDefinition, i, out num4, ref charBuffer, ref writeIndex))
						{
							goto IL_02A4;
						}
						i = num4;
					}
				}
				else
				{
					if (this.tag_NoParsing)
					{
						goto IL_02A4;
					}
					charBuffer[writeIndex].unicode = 8203U;
					writeIndex++;
					i += 5;
				}
				IL_02B9:
				i++;
				continue;
				IL_02A4:
				charBuffer[writeIndex].unicode = num2;
				writeIndex++;
				goto IL_02B9;
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00017340 File Offset: 0x00015540
		private bool ReplaceOpeningStyleTag(ref TMP_Text.TextBackingContainer sourceText, int srcIndex, out int srcOffset, ref TMP_Text.TextProcessingElement[] charBuffer, ref int writeIndex)
		{
			int styleHashCode = this.GetStyleHashCode(ref sourceText, srcIndex + 7, out srcOffset);
			TMP_Style style = this.GetStyle(styleHashCode);
			if (style == null || srcOffset == 0)
			{
				return false;
			}
			this.m_TextStyleStackDepth++;
			this.m_TextStyleStacks[this.m_TextStyleStackDepth].Push(style.hashCode);
			uint[] styleOpeningTagArray = style.styleOpeningTagArray;
			this.InsertTextStyleInTextProcessingArray(ref charBuffer, ref writeIndex, styleOpeningTagArray);
			this.m_TextStyleStackDepth--;
			return true;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000173B8 File Offset: 0x000155B8
		private bool ReplaceOpeningStyleTag(ref uint[] sourceText, int srcIndex, out int srcOffset, ref TMP_Text.TextProcessingElement[] charBuffer, ref int writeIndex)
		{
			int styleHashCode = this.GetStyleHashCode(ref sourceText, srcIndex + 7, out srcOffset);
			TMP_Style style = this.GetStyle(styleHashCode);
			if (style == null || srcOffset == 0)
			{
				return false;
			}
			this.m_TextStyleStackDepth++;
			this.m_TextStyleStacks[this.m_TextStyleStackDepth].Push(style.hashCode);
			uint[] styleOpeningTagArray = style.styleOpeningTagArray;
			this.InsertTextStyleInTextProcessingArray(ref charBuffer, ref writeIndex, styleOpeningTagArray);
			this.m_TextStyleStackDepth--;
			return true;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00017430 File Offset: 0x00015630
		private void ReplaceClosingStyleTag(ref TMP_Text.TextProcessingElement[] charBuffer, ref int writeIndex)
		{
			int num = this.m_TextStyleStacks[this.m_TextStyleStackDepth + 1].Pop();
			TMP_Style style = this.GetStyle(num);
			if (style == null)
			{
				return;
			}
			this.m_TextStyleStackDepth++;
			uint[] styleClosingTagArray = style.styleClosingTagArray;
			this.InsertTextStyleInTextProcessingArray(ref charBuffer, ref writeIndex, styleClosingTagArray);
			this.m_TextStyleStackDepth--;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00017490 File Offset: 0x00015690
		private void InsertOpeningStyleTag(TMP_Style style, ref TMP_Text.TextProcessingElement[] charBuffer, ref int writeIndex)
		{
			if (style == null)
			{
				return;
			}
			this.m_TextStyleStacks[0].Push(style.hashCode);
			uint[] styleOpeningTagArray = style.styleOpeningTagArray;
			this.InsertTextStyleInTextProcessingArray(ref charBuffer, ref writeIndex, styleOpeningTagArray);
			this.m_TextStyleStackDepth = 0;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000174D0 File Offset: 0x000156D0
		private void InsertClosingStyleTag(ref TMP_Text.TextProcessingElement[] charBuffer, ref int writeIndex)
		{
			int num = this.m_TextStyleStacks[0].Pop();
			uint[] styleClosingTagArray = this.GetStyle(num).styleClosingTagArray;
			this.InsertTextStyleInTextProcessingArray(ref charBuffer, ref writeIndex, styleClosingTagArray);
			this.m_TextStyleStackDepth = 0;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001750C File Offset: 0x0001570C
		private int GetMarkupTagHashCode(uint[] styleDefinition, int readIndex)
		{
			int num = 0;
			int num2 = readIndex + 16;
			int num3 = styleDefinition.Length;
			while (readIndex < num2 && readIndex < num3)
			{
				uint num4 = styleDefinition[readIndex];
				if (num4 == 62U || num4 == 61U || num4 == 32U)
				{
					return num;
				}
				num = ((num << 5) + num) ^ (int)TMP_TextParsingUtilities.ToUpperASCIIFast(num4);
				readIndex++;
			}
			return num;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00017558 File Offset: 0x00015758
		private int GetMarkupTagHashCode(TMP_Text.TextBackingContainer styleDefinition, int readIndex)
		{
			int num = 0;
			int num2 = readIndex + 16;
			int capacity = styleDefinition.Capacity;
			while (readIndex < num2 && readIndex < capacity)
			{
				uint num3 = styleDefinition[readIndex];
				if (num3 == 62U || num3 == 61U || num3 == 32U)
				{
					return num;
				}
				num = ((num << 5) + num) ^ (int)TMP_TextParsingUtilities.ToUpperASCIIFast(num3);
				readIndex++;
			}
			return num;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000175AC File Offset: 0x000157AC
		private int GetStyleHashCode(ref uint[] text, int index, out int closeIndex)
		{
			int num = 0;
			closeIndex = 0;
			for (int i = index; i < text.Length; i++)
			{
				if (text[i] != 34U)
				{
					if (text[i] == 62U)
					{
						closeIndex = i;
						break;
					}
					num = ((num << 5) + num) ^ (int)TMP_TextParsingUtilities.ToUpperASCIIFast((char)text[i]);
				}
			}
			return num;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000175F4 File Offset: 0x000157F4
		private int GetStyleHashCode(ref TMP_Text.TextBackingContainer text, int index, out int closeIndex)
		{
			int num = 0;
			closeIndex = 0;
			for (int i = index; i < text.Capacity; i++)
			{
				if (text[i] != 34U)
				{
					if (text[i] == 62U)
					{
						closeIndex = i;
						break;
					}
					num = ((num << 5) + num) ^ (int)TMP_TextParsingUtilities.ToUpperASCIIFast((char)text[i]);
				}
			}
			return num;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00017648 File Offset: 0x00015848
		private void ResizeInternalArray<T>(ref T[] array)
		{
			int num = Mathf.NextPowerOfTwo(array.Length + 1);
			Array.Resize<T>(ref array, num);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00017668 File Offset: 0x00015868
		private void ResizeInternalArray<T>(ref T[] array, int size)
		{
			size = Mathf.NextPowerOfTwo(size + 1);
			Array.Resize<T>(ref array, size);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0001767C File Offset: 0x0001587C
		private void AddFloatToInternalTextBackingArray(float value, int padding, int precision, ref int writeIndex)
		{
			if (value < 0f)
			{
				this.m_TextBackingArray[writeIndex] = 45U;
				writeIndex++;
				value = -value;
			}
			decimal num = (decimal)value;
			if (padding == 0 && precision == 0)
			{
				precision = 9;
			}
			else
			{
				num += this.k_Power[Mathf.Min(9, precision)];
			}
			long num2 = (long)num;
			this.AddIntegerToInternalTextBackingArray((double)num2, padding, ref writeIndex);
			if (precision > 0)
			{
				num -= num2;
				if (num != 0m)
				{
					int num3 = writeIndex;
					writeIndex = num3 + 1;
					this.m_TextBackingArray[num3] = 46U;
					for (int i = 0; i < precision; i++)
					{
						num *= 10m;
						long num4 = (long)num;
						num3 = writeIndex;
						writeIndex = num3 + 1;
						this.m_TextBackingArray[num3] = (uint)((ushort)(num4 + 48L));
						num -= num4;
						if (num == 0m)
						{
							i = precision;
						}
					}
				}
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00017784 File Offset: 0x00015984
		private void AddIntegerToInternalTextBackingArray(double number, int padding, ref int writeIndex)
		{
			int num = 0;
			int num2 = writeIndex;
			do
			{
				this.m_TextBackingArray[num2++] = (uint)((ushort)(number % 10.0 + 48.0));
				number /= 10.0;
				num++;
			}
			while (number > 0.999999999999999 || num < padding);
			int num3 = num2;
			while (writeIndex + 1 < num2)
			{
				num2--;
				uint num4 = this.m_TextBackingArray[writeIndex];
				this.m_TextBackingArray[writeIndex] = this.m_TextBackingArray[num2];
				this.m_TextBackingArray[num2] = num4;
				writeIndex++;
			}
			writeIndex = num3;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001782C File Offset: 0x00015A2C
		private string InternalTextBackingArrayToString()
		{
			char[] array = new char[this.m_TextBackingArray.Count];
			for (int i = 0; i < this.m_TextBackingArray.Capacity; i++)
			{
				char c = (char)this.m_TextBackingArray[i];
				if (c == '\0')
				{
					break;
				}
				array[i] = c;
			}
			this.m_IsTextBackingStringDirty = false;
			return new string(array);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00017882 File Offset: 0x00015A82
		internal virtual int SetArraySizes(TMP_Text.TextProcessingElement[] unicodeChars)
		{
			return 0;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00017888 File Offset: 0x00015A88
		public Vector2 GetPreferredValues()
		{
			this.m_isPreferredWidthDirty = true;
			float preferredWidth = this.GetPreferredWidth();
			this.m_isPreferredHeightDirty = true;
			float preferredHeight = this.GetPreferredHeight();
			this.m_isPreferredWidthDirty = true;
			this.m_isPreferredHeightDirty = true;
			return new Vector2(preferredWidth, preferredHeight);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000178C4 File Offset: 0x00015AC4
		public Vector2 GetPreferredValues(float width, float height)
		{
			this.m_isCalculatingPreferredValues = true;
			this.ParseInputText();
			Vector2 vector = new Vector2(width, height);
			float preferredWidth = this.GetPreferredWidth(vector);
			float preferredHeight = this.GetPreferredHeight(vector);
			return new Vector2(preferredWidth, preferredHeight);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000178FC File Offset: 0x00015AFC
		public Vector2 GetPreferredValues(string text)
		{
			this.m_isCalculatingPreferredValues = true;
			this.SetTextInternal(text);
			this.SetArraySizes(this.m_TextProcessingArray);
			Vector2 vector = TMP_Text.k_LargePositiveVector2;
			float preferredWidth = this.GetPreferredWidth(vector);
			float preferredHeight = this.GetPreferredHeight(vector);
			return new Vector2(preferredWidth, preferredHeight);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00017940 File Offset: 0x00015B40
		public Vector2 GetPreferredValues(string text, float width, float height)
		{
			this.m_isCalculatingPreferredValues = true;
			this.SetTextInternal(text);
			this.SetArraySizes(this.m_TextProcessingArray);
			Vector2 vector = new Vector2(width, height);
			float preferredWidth = this.GetPreferredWidth(vector, this.m_TextWrappingMode);
			float preferredHeight = this.GetPreferredHeight(vector);
			return new Vector2(preferredWidth, preferredHeight);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001798C File Offset: 0x00015B8C
		protected float GetPreferredWidth()
		{
			if (TMP_Settings.instance == null)
			{
				return 0f;
			}
			if (!this.m_isPreferredWidthDirty)
			{
				return this.m_preferredWidth;
			}
			float num = (this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize);
			this.m_minFontSize = this.m_fontSizeMin;
			this.m_maxFontSize = this.m_fontSizeMax;
			this.m_charWidthAdjDelta = 0f;
			Vector2 vector = TMP_Text.k_LargePositiveVector2;
			this.m_isCalculatingPreferredValues = true;
			this.ParseInputText();
			this.m_AutoSizeIterationCount = 0;
			TextWrappingModes textWrappingModes = ((this.m_TextWrappingMode == TextWrappingModes.Normal || this.m_TextWrappingMode == TextWrappingModes.NoWrap) ? TextWrappingModes.NoWrap : TextWrappingModes.PreserveWhitespaceNoWrap);
			float x = this.CalculatePreferredValues(ref num, vector, false, textWrappingModes).x;
			this.m_isPreferredWidthDirty = false;
			return x;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00017A3C File Offset: 0x00015C3C
		private float GetPreferredWidth(Vector2 margin)
		{
			float num = (this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize);
			this.m_minFontSize = this.m_fontSizeMin;
			this.m_maxFontSize = this.m_fontSizeMax;
			this.m_charWidthAdjDelta = 0f;
			this.m_AutoSizeIterationCount = 0;
			TextWrappingModes textWrappingModes = ((this.m_TextWrappingMode == TextWrappingModes.Normal || this.m_TextWrappingMode == TextWrappingModes.NoWrap) ? TextWrappingModes.NoWrap : TextWrappingModes.PreserveWhitespaceNoWrap);
			return this.CalculatePreferredValues(ref num, margin, false, textWrappingModes).x;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00017AB0 File Offset: 0x00015CB0
		private float GetPreferredWidth(Vector2 margin, TextWrappingModes wrapMode)
		{
			float num = (this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize);
			this.m_minFontSize = this.m_fontSizeMin;
			this.m_maxFontSize = this.m_fontSizeMax;
			this.m_charWidthAdjDelta = 0f;
			this.m_AutoSizeIterationCount = 0;
			return this.CalculatePreferredValues(ref num, margin, false, wrapMode).x;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00017B10 File Offset: 0x00015D10
		protected float GetPreferredHeight()
		{
			if (TMP_Settings.instance == null)
			{
				return 0f;
			}
			if (!this.m_isPreferredHeightDirty)
			{
				return this.m_preferredHeight;
			}
			float num = (this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize);
			this.m_minFontSize = this.m_fontSizeMin;
			this.m_maxFontSize = this.m_fontSizeMax;
			this.m_charWidthAdjDelta = 0f;
			Vector2 vector = new Vector2((this.m_marginWidth != 0f) ? this.m_marginWidth : TMP_Text.k_LargePositiveFloat, TMP_Text.k_LargePositiveFloat);
			this.m_isCalculatingPreferredValues = true;
			this.ParseInputText();
			this.m_IsAutoSizePointSizeSet = false;
			this.m_AutoSizeIterationCount = 0;
			float num2 = 0f;
			while (!this.m_IsAutoSizePointSizeSet)
			{
				num2 = this.CalculatePreferredValues(ref num, vector, this.m_enableAutoSizing, this.m_TextWrappingMode).y;
				this.m_AutoSizeIterationCount++;
			}
			this.m_isPreferredHeightDirty = false;
			return num2;
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00017BFC File Offset: 0x00015DFC
		private float GetPreferredHeight(Vector2 margin)
		{
			float num = (this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize);
			this.m_minFontSize = this.m_fontSizeMin;
			this.m_maxFontSize = this.m_fontSizeMax;
			this.m_charWidthAdjDelta = 0f;
			this.m_IsAutoSizePointSizeSet = false;
			this.m_AutoSizeIterationCount = 0;
			float num2 = 0f;
			while (!this.m_IsAutoSizePointSizeSet)
			{
				num2 = this.CalculatePreferredValues(ref num, margin, this.m_enableAutoSizing, this.m_TextWrappingMode).y;
				this.m_AutoSizeIterationCount++;
			}
			return num2;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00017C8C File Offset: 0x00015E8C
		public Vector2 GetRenderedValues()
		{
			return this.GetTextBounds().size;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00017CAC File Offset: 0x00015EAC
		public Vector2 GetRenderedValues(bool onlyVisibleCharacters)
		{
			return this.GetTextBounds(onlyVisibleCharacters).size;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00017CCD File Offset: 0x00015ECD
		private float GetRenderedWidth()
		{
			return this.GetRenderedValues().x;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00017CDA File Offset: 0x00015EDA
		protected float GetRenderedWidth(bool onlyVisibleCharacters)
		{
			return this.GetRenderedValues(onlyVisibleCharacters).x;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00017CE8 File Offset: 0x00015EE8
		private float GetRenderedHeight()
		{
			return this.GetRenderedValues().y;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00017CF5 File Offset: 0x00015EF5
		protected float GetRenderedHeight(bool onlyVisibleCharacters)
		{
			return this.GetRenderedValues(onlyVisibleCharacters).y;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00017D04 File Offset: 0x00015F04
		protected virtual Vector2 CalculatePreferredValues(ref float fontSize, Vector2 marginSize, bool isTextAutoSizingEnabled, TextWrappingModes textWrapMode)
		{
			if (this.m_fontAsset == null || this.m_fontAsset.characterLookupTable == null)
			{
				global::UnityEngine.Debug.LogWarning("Can't Generate Mesh! No Font Asset has been assigned to Object ID: " + base.GetInstanceID().ToString());
				this.m_IsAutoSizePointSizeSet = true;
				return Vector2.zero;
			}
			if (this.m_TextProcessingArray == null || this.m_TextProcessingArray.Length == 0 || this.m_TextProcessingArray[0].unicode == 0U)
			{
				this.m_IsAutoSizePointSizeSet = true;
				return Vector2.zero;
			}
			this.m_currentFontAsset = this.m_fontAsset;
			this.m_currentMaterial = this.m_sharedMaterial;
			this.m_currentMaterialIndex = 0;
			TMP_Text.m_materialReferenceStack.SetDefault(new MaterialReference(0, this.m_currentFontAsset, null, this.m_currentMaterial, this.m_padding));
			int totalCharacterCount = this.m_totalCharacterCount;
			if (this.m_internalCharacterInfo == null || totalCharacterCount > this.m_internalCharacterInfo.Length)
			{
				this.m_internalCharacterInfo = new TMP_CharacterInfo[(totalCharacterCount > 1024) ? (totalCharacterCount + 256) : Mathf.NextPowerOfTwo(totalCharacterCount)];
			}
			float num = fontSize / (float)this.m_fontAsset.faceInfo.pointSize * this.m_fontAsset.faceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
			float num2 = num;
			float num3 = fontSize * 0.01f * (this.m_isOrthographic ? 1f : 0.1f);
			this.m_fontScaleMultiplier = 1f;
			this.m_currentFontSize = fontSize;
			this.m_sizeStack.SetDefault(this.m_currentFontSize);
			this.m_FontStyleInternal = this.m_fontStyle;
			this.m_lineJustification = this.m_HorizontalAlignment;
			this.m_lineJustificationStack.SetDefault(this.m_lineJustification);
			this.m_baselineOffset = 0f;
			this.m_baselineOffsetStack.Clear();
			this.m_FXScale = Vector3.one;
			this.m_lineOffset = 0f;
			this.m_lineHeight = -32767f;
			float num4 = this.m_currentFontAsset.faceInfo.lineHeight - (this.m_currentFontAsset.faceInfo.ascentLine - this.m_currentFontAsset.faceInfo.descentLine);
			this.m_cSpacing = 0f;
			this.m_monoSpacing = 0f;
			this.m_xAdvance = 0f;
			this.tag_LineIndent = 0f;
			this.tag_Indent = 0f;
			this.m_indentStack.SetDefault(0f);
			this.tag_NoParsing = false;
			this.m_characterCount = 0;
			this.m_firstCharacterOfLine = 0;
			this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
			this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
			this.m_lineNumber = 0;
			this.m_startOfLineAscender = 0f;
			this.m_IsDrivenLineSpacing = false;
			this.m_LastBaseGlyphIndex = int.MinValue;
			float x = marginSize.x;
			this.m_marginLeft = 0f;
			this.m_marginRight = 0f;
			this.m_width = -1f;
			float num5 = x + 0.0001f - this.m_marginLeft - this.m_marginRight;
			this.m_RenderedWidth = 0f;
			this.m_RenderedHeight = 0f;
			this.m_isCalculatingPreferredValues = true;
			this.m_maxCapHeight = 0f;
			this.m_maxTextAscender = 0f;
			this.m_ElementDescender = 0f;
			bool flag = false;
			bool flag2 = true;
			this.m_isNonBreakingSpace = false;
			bool flag3 = false;
			TMP_Text.CharacterSubstitution characterSubstitution = new TMP_Text.CharacterSubstitution(-1, 0U);
			bool flag4 = false;
			WordWrapState wordWrapState = default(WordWrapState);
			WordWrapState wordWrapState2 = default(WordWrapState);
			WordWrapState wordWrapState3 = default(WordWrapState);
			this.m_AutoSizeIterationCount++;
			int num6 = 0;
			while (num6 < this.m_TextProcessingArray.Length && this.m_TextProcessingArray[num6].unicode != 0U)
			{
				uint num7 = this.m_TextProcessingArray[num6].unicode;
				if (num7 != 26U)
				{
					if (this.m_isRichText && num7 == 60U)
					{
						this.m_isTextLayoutPhase = true;
						this.m_textElementType = TMP_TextElementType.Character;
						int num8;
						if (this.ValidateHtmlTag(this.m_TextProcessingArray, num6 + 1, out num8))
						{
							num6 = num8;
							if (this.m_textElementType == TMP_TextElementType.Character)
							{
								goto IL_1D4D;
							}
						}
					}
					else
					{
						this.m_textElementType = this.m_textInfo.characterInfo[this.m_characterCount].elementType;
						this.m_currentMaterialIndex = this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex;
						this.m_currentFontAsset = this.m_textInfo.characterInfo[this.m_characterCount].fontAsset;
					}
					int currentMaterialIndex = this.m_currentMaterialIndex;
					bool isUsingAlternateTypeface = this.m_textInfo.characterInfo[this.m_characterCount].isUsingAlternateTypeface;
					this.m_isTextLayoutPhase = false;
					bool flag5 = false;
					if (characterSubstitution.index == this.m_characterCount)
					{
						num7 = characterSubstitution.unicode;
						this.m_textElementType = TMP_TextElementType.Character;
						flag5 = true;
						if (num7 != 3U)
						{
							if (num7 != 45U)
							{
								if (num7 == 8230U)
								{
									this.m_internalCharacterInfo[this.m_characterCount].textElement = this.m_Ellipsis.character;
									this.m_internalCharacterInfo[this.m_characterCount].elementType = TMP_TextElementType.Character;
									this.m_internalCharacterInfo[this.m_characterCount].fontAsset = this.m_Ellipsis.fontAsset;
									this.m_internalCharacterInfo[this.m_characterCount].material = this.m_Ellipsis.material;
									this.m_internalCharacterInfo[this.m_characterCount].materialReferenceIndex = this.m_Ellipsis.materialIndex;
									this.m_isTextTruncated = true;
									characterSubstitution.index = this.m_characterCount + 1;
									characterSubstitution.unicode = 3U;
								}
							}
						}
						else
						{
							this.m_internalCharacterInfo[this.m_characterCount].textElement = this.m_currentFontAsset.characterLookupTable[3U];
							this.m_isTextTruncated = true;
						}
					}
					if (this.m_characterCount < this.m_firstVisibleCharacter && num7 != 3U)
					{
						this.m_internalCharacterInfo[this.m_characterCount].isVisible = false;
						this.m_internalCharacterInfo[this.m_characterCount].character = '\u200b';
						this.m_internalCharacterInfo[this.m_characterCount].lineNumber = 0;
						this.m_characterCount++;
					}
					else
					{
						float num9 = 1f;
						if (this.m_textElementType == TMP_TextElementType.Character)
						{
							if ((this.m_FontStyleInternal & FontStyles.UpperCase) == FontStyles.UpperCase)
							{
								if (char.IsLower((char)num7))
								{
									num7 = (uint)char.ToUpper((char)num7);
								}
							}
							else if ((this.m_FontStyleInternal & FontStyles.LowerCase) == FontStyles.LowerCase)
							{
								if (char.IsUpper((char)num7))
								{
									num7 = (uint)char.ToLower((char)num7);
								}
							}
							else if ((this.m_FontStyleInternal & FontStyles.SmallCaps) == FontStyles.SmallCaps && char.IsLower((char)num7))
							{
								num9 = 0.8f;
								num7 = (uint)char.ToUpper((char)num7);
							}
						}
						float num10 = 0f;
						float num11 = 0f;
						float num12 = 0f;
						if (this.m_textElementType == TMP_TextElementType.Sprite)
						{
							this.m_currentSpriteAsset = this.m_textInfo.characterInfo[this.m_characterCount].textElement.textAsset as TMP_SpriteAsset;
							this.m_spriteIndex = (int)this.m_textInfo.characterInfo[this.m_characterCount].textElement.glyphIndex;
							TMP_SpriteCharacter tmp_SpriteCharacter = this.m_currentSpriteAsset.spriteCharacterTable[this.m_spriteIndex];
							if (tmp_SpriteCharacter == null)
							{
								goto IL_1D4D;
							}
							if (num7 == 60U)
							{
								num7 = (uint)(57344 + this.m_spriteIndex);
							}
							if (this.m_currentSpriteAsset.faceInfo.pointSize > 0)
							{
								float num13 = this.m_currentFontSize / (float)this.m_currentSpriteAsset.faceInfo.pointSize * this.m_currentSpriteAsset.faceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
								num2 = tmp_SpriteCharacter.scale * tmp_SpriteCharacter.glyph.scale * num13;
								num11 = this.m_currentSpriteAsset.faceInfo.ascentLine;
								num12 = this.m_currentSpriteAsset.faceInfo.descentLine;
							}
							else
							{
								float num14 = this.m_currentFontSize / (float)this.m_currentFontAsset.faceInfo.pointSize * this.m_currentFontAsset.faceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
								num2 = this.m_currentFontAsset.faceInfo.ascentLine / tmp_SpriteCharacter.glyph.metrics.height * tmp_SpriteCharacter.scale * tmp_SpriteCharacter.glyph.scale * num14;
								float num15 = num14 / num2;
								num11 = this.m_currentFontAsset.faceInfo.ascentLine * num15;
								num12 = this.m_currentFontAsset.faceInfo.descentLine * num15;
							}
							this.m_cached_TextElement = tmp_SpriteCharacter;
							this.m_internalCharacterInfo[this.m_characterCount].elementType = TMP_TextElementType.Sprite;
							this.m_internalCharacterInfo[this.m_characterCount].scale = num2;
							this.m_currentMaterialIndex = currentMaterialIndex;
						}
						else if (this.m_textElementType == TMP_TextElementType.Character)
						{
							this.m_cached_TextElement = this.m_textInfo.characterInfo[this.m_characterCount].textElement;
							if (this.m_cached_TextElement == null)
							{
								goto IL_1D4D;
							}
							this.m_currentMaterialIndex = this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex;
							float num16;
							if (flag5 && this.m_TextProcessingArray[num6].unicode == 10U && this.m_characterCount != this.m_firstCharacterOfLine)
							{
								num16 = this.m_textInfo.characterInfo[this.m_characterCount - 1].pointSize * num9 / (float)this.m_currentFontAsset.m_FaceInfo.pointSize * this.m_currentFontAsset.m_FaceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
							}
							else
							{
								num16 = this.m_currentFontSize * num9 / (float)this.m_currentFontAsset.m_FaceInfo.pointSize * this.m_currentFontAsset.m_FaceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
							}
							if (flag5 && num7 == 8230U)
							{
								num11 = 0f;
								num12 = 0f;
							}
							else
							{
								num11 = this.m_currentFontAsset.m_FaceInfo.ascentLine;
								num12 = this.m_currentFontAsset.m_FaceInfo.descentLine;
							}
							num2 = num16 * this.m_fontScaleMultiplier * this.m_cached_TextElement.scale;
							this.m_internalCharacterInfo[this.m_characterCount].elementType = TMP_TextElementType.Character;
						}
						float num17 = num2;
						if (num7 == 173U || num7 == 3U)
						{
							num2 = 0f;
						}
						this.m_internalCharacterInfo[this.m_characterCount].character = (char)num7;
						Glyph alternativeGlyph = this.m_textInfo.characterInfo[this.m_characterCount].alternativeGlyph;
						GlyphMetrics glyphMetrics = ((alternativeGlyph == null) ? this.m_cached_TextElement.m_Glyph.metrics : alternativeGlyph.metrics);
						bool flag6 = num7 <= 65535U && char.IsWhiteSpace((char)num7);
						GlyphValueRecord glyphValueRecord = default(GlyphValueRecord);
						float num18 = this.m_characterSpacing;
						if (this.m_enableKerning)
						{
							uint glyphIndex = this.m_cached_TextElement.m_GlyphIndex;
							if (this.m_characterCount < totalCharacterCount - 1)
							{
								uint num19 = (this.m_textInfo.characterInfo[this.m_characterCount + 1].textElement.m_GlyphIndex << 16) | glyphIndex;
								GlyphPairAdjustmentRecord glyphPairAdjustmentRecord;
								if (this.m_currentFontAsset.m_FontFeatureTable.m_GlyphPairAdjustmentRecordLookup.TryGetValue(num19, out glyphPairAdjustmentRecord))
								{
									glyphValueRecord = glyphPairAdjustmentRecord.firstAdjustmentRecord.glyphValueRecord;
									num18 = (((glyphPairAdjustmentRecord.featureLookupFlags & FontFeatureLookupFlags.IgnoreSpacingAdjustments) == FontFeatureLookupFlags.IgnoreSpacingAdjustments) ? 0f : num18);
								}
							}
							if (this.m_characterCount >= 1)
							{
								uint glyphIndex2 = this.m_textInfo.characterInfo[this.m_characterCount - 1].textElement.m_GlyphIndex;
								uint num20 = (glyphIndex << 16) | glyphIndex2;
								GlyphPairAdjustmentRecord glyphPairAdjustmentRecord;
								if (this.m_currentFontAsset.m_FontFeatureTable.m_GlyphPairAdjustmentRecordLookup.TryGetValue(num20, out glyphPairAdjustmentRecord))
								{
									glyphValueRecord += glyphPairAdjustmentRecord.secondAdjustmentRecord.glyphValueRecord;
									num18 = (((glyphPairAdjustmentRecord.featureLookupFlags & FontFeatureLookupFlags.IgnoreSpacingAdjustments) == FontFeatureLookupFlags.IgnoreSpacingAdjustments) ? 0f : num18);
								}
							}
							this.m_internalCharacterInfo[this.m_characterCount].adjustedHorizontalAdvance = glyphValueRecord.xAdvance;
						}
						bool flag7 = TMP_TextParsingUtilities.IsBaseGlyph(num7);
						if (flag7)
						{
							this.m_LastBaseGlyphIndex = this.m_characterCount;
						}
						if (this.m_characterCount > 0 && !flag7)
						{
							if (this.m_LastBaseGlyphIndex != -2147483648 && this.m_LastBaseGlyphIndex == this.m_characterCount - 1)
							{
								uint index = this.m_textInfo.characterInfo[this.m_LastBaseGlyphIndex].textElement.glyph.index;
								uint num21 = (this.m_cached_TextElement.glyphIndex << 16) | index;
								MarkToBaseAdjustmentRecord markToBaseAdjustmentRecord;
								if (this.m_currentFontAsset.fontFeatureTable.m_MarkToBaseAdjustmentRecordLookup.TryGetValue(num21, out markToBaseAdjustmentRecord))
								{
									float num22 = (this.m_internalCharacterInfo[this.m_LastBaseGlyphIndex].origin - this.m_xAdvance) / num2;
									glyphValueRecord.xPlacement = num22 + markToBaseAdjustmentRecord.baseGlyphAnchorPoint.xCoordinate - markToBaseAdjustmentRecord.markPositionAdjustment.xPositionAdjustment;
									glyphValueRecord.yPlacement = markToBaseAdjustmentRecord.baseGlyphAnchorPoint.yCoordinate - markToBaseAdjustmentRecord.markPositionAdjustment.yPositionAdjustment;
									num18 = 0f;
								}
							}
							else
							{
								bool flag8 = false;
								int num23 = this.m_characterCount - 1;
								while (num23 >= 0 && num23 != this.m_LastBaseGlyphIndex)
								{
									uint index2 = this.m_textInfo.characterInfo[num23].textElement.glyph.index;
									uint num24 = (this.m_cached_TextElement.glyphIndex << 16) | index2;
									MarkToMarkAdjustmentRecord markToMarkAdjustmentRecord;
									if (this.m_currentFontAsset.fontFeatureTable.m_MarkToMarkAdjustmentRecordLookup.TryGetValue(num24, out markToMarkAdjustmentRecord))
									{
										float num25 = (this.m_textInfo.characterInfo[num23].origin - this.m_xAdvance) / num2;
										float num26 = num10 - this.m_lineOffset + this.m_baselineOffset;
										float num27 = (this.m_internalCharacterInfo[num23].baseLine - num26) / num2;
										glyphValueRecord.xPlacement = num25 + markToMarkAdjustmentRecord.baseMarkGlyphAnchorPoint.xCoordinate - markToMarkAdjustmentRecord.combiningMarkPositionAdjustment.xPositionAdjustment;
										glyphValueRecord.yPlacement = num27 + markToMarkAdjustmentRecord.baseMarkGlyphAnchorPoint.yCoordinate - markToMarkAdjustmentRecord.combiningMarkPositionAdjustment.yPositionAdjustment;
										num18 = 0f;
										flag8 = true;
										break;
									}
									num23--;
								}
								if (this.m_LastBaseGlyphIndex != -2147483648 && !flag8)
								{
									uint index3 = this.m_textInfo.characterInfo[this.m_LastBaseGlyphIndex].textElement.glyph.index;
									uint num28 = (this.m_cached_TextElement.glyphIndex << 16) | index3;
									MarkToBaseAdjustmentRecord markToBaseAdjustmentRecord2;
									if (this.m_currentFontAsset.fontFeatureTable.m_MarkToBaseAdjustmentRecordLookup.TryGetValue(num28, out markToBaseAdjustmentRecord2))
									{
										float num29 = (this.m_internalCharacterInfo[this.m_LastBaseGlyphIndex].origin - this.m_xAdvance) / num2;
										glyphValueRecord.xPlacement = num29 + markToBaseAdjustmentRecord2.baseGlyphAnchorPoint.xCoordinate - markToBaseAdjustmentRecord2.markPositionAdjustment.xPositionAdjustment;
										glyphValueRecord.yPlacement = markToBaseAdjustmentRecord2.baseGlyphAnchorPoint.yCoordinate - markToBaseAdjustmentRecord2.markPositionAdjustment.yPositionAdjustment;
										num18 = 0f;
									}
								}
							}
						}
						num11 += glyphValueRecord.yPlacement;
						num12 += glyphValueRecord.yPlacement;
						float num30 = 0f;
						if (this.m_monoSpacing != 0f)
						{
							num30 = (this.m_monoSpacing / 2f - (this.m_cached_TextElement.glyph.metrics.width / 2f + this.m_cached_TextElement.glyph.metrics.horizontalBearingX) * num2) * (1f - this.m_charWidthAdjDelta);
							this.m_xAdvance += num30;
						}
						float num31 = 0f;
						if (this.m_textElementType == TMP_TextElementType.Character && !isUsingAlternateTypeface && (this.m_FontStyleInternal & FontStyles.Bold) == FontStyles.Bold)
						{
							num31 = this.m_currentFontAsset.boldSpacing;
						}
						this.m_internalCharacterInfo[this.m_characterCount].origin = this.m_xAdvance + glyphValueRecord.xPlacement * num2;
						this.m_internalCharacterInfo[this.m_characterCount].baseLine = num10 - this.m_lineOffset + this.m_baselineOffset + glyphValueRecord.yPlacement * num2;
						float num32 = ((this.m_textElementType == TMP_TextElementType.Character) ? (num11 * num2 / num9 + this.m_baselineOffset) : (num11 * num2 + this.m_baselineOffset));
						float num33 = ((this.m_textElementType == TMP_TextElementType.Character) ? (num12 * num2 / num9 + this.m_baselineOffset) : (num12 * num2 + this.m_baselineOffset));
						float num34 = num32;
						float num35 = num33;
						bool flag9 = this.m_characterCount == this.m_firstCharacterOfLine;
						if (flag9 || !flag6)
						{
							if (this.m_baselineOffset != 0f)
							{
								num34 = Mathf.Max((num32 - this.m_baselineOffset) / this.m_fontScaleMultiplier, num34);
								num35 = Mathf.Min((num33 - this.m_baselineOffset) / this.m_fontScaleMultiplier, num35);
							}
							this.m_maxLineAscender = Mathf.Max(num34, this.m_maxLineAscender);
							this.m_maxLineDescender = Mathf.Min(num35, this.m_maxLineDescender);
						}
						if (flag9 || !flag6)
						{
							this.m_internalCharacterInfo[this.m_characterCount].adjustedAscender = num34;
							this.m_internalCharacterInfo[this.m_characterCount].adjustedDescender = num35;
							this.m_ElementAscender = (this.m_internalCharacterInfo[this.m_characterCount].ascender = num32 - this.m_lineOffset);
							this.m_ElementDescender = (this.m_internalCharacterInfo[this.m_characterCount].descender = num33 - this.m_lineOffset);
						}
						else
						{
							this.m_internalCharacterInfo[this.m_characterCount].adjustedAscender = this.m_maxLineAscender;
							this.m_internalCharacterInfo[this.m_characterCount].adjustedDescender = this.m_maxLineDescender;
							this.m_ElementAscender = (this.m_internalCharacterInfo[this.m_characterCount].ascender = this.m_maxLineAscender - this.m_lineOffset);
							this.m_ElementDescender = (this.m_internalCharacterInfo[this.m_characterCount].descender = this.m_maxLineDescender - this.m_lineOffset);
						}
						if ((this.m_lineNumber == 0 || this.m_isNewPage) && (flag9 || !flag6))
						{
							this.m_maxTextAscender = this.m_maxLineAscender;
							this.m_maxCapHeight = Mathf.Max(this.m_maxCapHeight, this.m_currentFontAsset.m_FaceInfo.capLine * num2 / num9);
						}
						if (this.m_lineOffset == 0f && (!flag6 || this.m_characterCount == this.m_firstCharacterOfLine))
						{
							this.m_PageAscender = ((this.m_PageAscender > num32) ? this.m_PageAscender : num32);
						}
						bool flag10 = (this.m_lineJustification & HorizontalAlignmentOptions.Flush) == HorizontalAlignmentOptions.Flush || (this.m_lineJustification & HorizontalAlignmentOptions.Justified) == HorizontalAlignmentOptions.Justified;
						if (num7 == 9U || ((textWrapMode == TextWrappingModes.PreserveWhitespace || textWrapMode == TextWrappingModes.PreserveWhitespaceNoWrap) && (flag6 || num7 == 8203U)) || (!flag6 && num7 != 8203U && num7 != 173U && num7 != 3U) || (num7 == 173U && !flag4) || this.m_textElementType == TMP_TextElementType.Sprite)
						{
							num5 = ((this.m_width != -1f) ? Mathf.Min(x + 0.0001f - this.m_marginLeft - this.m_marginRight, this.m_width) : (x + 0.0001f - this.m_marginLeft - this.m_marginRight));
							float num36 = Mathf.Abs(this.m_xAdvance) + glyphMetrics.horizontalAdvance * (1f - this.m_charWidthAdjDelta) * ((num7 == 173U) ? num17 : num2);
							int characterCount = this.m_characterCount;
							if (flag7 && num36 > num5 * (flag10 ? 1.05f : 1f) && textWrapMode != TextWrappingModes.NoWrap && textWrapMode != TextWrappingModes.PreserveWhitespaceNoWrap && this.m_characterCount != this.m_firstCharacterOfLine)
							{
								num6 = this.RestoreWordWrappingState(ref wordWrapState);
								if (this.m_internalCharacterInfo[this.m_characterCount - 1].character == '\u00ad' && !flag4 && this.m_overflowMode == TextOverflowModes.Overflow)
								{
									characterSubstitution.index = this.m_characterCount - 1;
									characterSubstitution.unicode = 45U;
									num6--;
									this.m_characterCount--;
									goto IL_1D4D;
								}
								flag4 = false;
								if (this.m_internalCharacterInfo[this.m_characterCount].character == '\u00ad')
								{
									flag4 = true;
									goto IL_1D4D;
								}
								if (isTextAutoSizingEnabled && flag2)
								{
									if (this.m_charWidthAdjDelta < this.m_charWidthMaxAdj / 100f && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
									{
										float num37 = num36;
										if (this.m_charWidthAdjDelta > 0f)
										{
											num37 /= 1f - this.m_charWidthAdjDelta;
										}
										float num38 = num36 - (num5 - 0.0001f) * (flag10 ? 1.05f : 1f);
										this.m_charWidthAdjDelta += num38 / num37;
										this.m_charWidthAdjDelta = Mathf.Min(this.m_charWidthAdjDelta, this.m_charWidthMaxAdj / 100f);
										return Vector2.zero;
									}
									if (fontSize > this.m_fontSizeMin && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
									{
										this.m_maxFontSize = fontSize;
										float num39 = Mathf.Max((fontSize - this.m_minFontSize) / 2f, 0.05f);
										fontSize -= num39;
										fontSize = Mathf.Max((float)((int)(fontSize * 20f + 0.5f)) / 20f, this.m_fontSizeMin);
										return Vector2.zero;
									}
								}
								float num40 = this.m_maxLineAscender - this.m_startOfLineAscender;
								if (this.m_lineOffset > 0f && Math.Abs(num40) > 0.01f && !this.m_IsDrivenLineSpacing && !this.m_isNewPage)
								{
									this.m_ElementDescender -= num40;
									this.m_lineOffset += num40;
								}
								float maxLineAscender = this.m_maxLineAscender;
								float lineOffset = this.m_lineOffset;
								float num41 = this.m_maxLineDescender - this.m_lineOffset;
								this.m_ElementDescender = ((this.m_ElementDescender < num41) ? this.m_ElementDescender : num41);
								if (!flag)
								{
									float elementDescender = this.m_ElementDescender;
								}
								if (this.m_useMaxVisibleDescender && (this.m_characterCount >= this.m_maxVisibleCharacters || this.m_lineNumber >= this.m_maxVisibleLines))
								{
									flag = true;
								}
								this.m_firstCharacterOfLine = this.m_characterCount;
								this.m_lineVisibleCharacterCount = 0;
								this.SaveWordWrappingState(ref wordWrapState2, num6, this.m_characterCount - 1);
								this.m_lineNumber++;
								float adjustedAscender = this.m_internalCharacterInfo[this.m_characterCount].adjustedAscender;
								if (this.m_lineHeight == -32767f)
								{
									this.m_lineOffset += 0f - this.m_maxLineDescender + adjustedAscender + (num4 + this.m_lineSpacingDelta) * num + this.m_lineSpacing * num3;
									this.m_IsDrivenLineSpacing = false;
								}
								else
								{
									this.m_lineOffset += this.m_lineHeight + this.m_lineSpacing * num3;
									this.m_IsDrivenLineSpacing = true;
								}
								this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
								this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
								this.m_startOfLineAscender = adjustedAscender;
								this.m_xAdvance = 0f + this.tag_Indent;
								flag2 = true;
								goto IL_1D4D;
							}
							else
							{
								this.m_RenderedWidth = Mathf.Max(this.m_RenderedWidth, num36 + this.m_marginLeft + this.m_marginRight);
								this.m_RenderedHeight = this.m_maxTextAscender - this.m_ElementDescender;
							}
						}
						if (num7 == 9U)
						{
							float num42 = this.m_currentFontAsset.faceInfo.tabWidth * (float)this.m_currentFontAsset.tabSize * num2;
							float num43 = Mathf.Ceil(this.m_xAdvance / num42) * num42;
							this.m_xAdvance = ((num43 > this.m_xAdvance) ? num43 : (this.m_xAdvance + num42));
						}
						else if (this.m_monoSpacing != 0f)
						{
							this.m_xAdvance += (this.m_monoSpacing - num30 + (this.m_currentFontAsset.normalSpacingOffset + num18) * num3 + this.m_cSpacing) * (1f - this.m_charWidthAdjDelta);
							if (flag6 || num7 == 8203U)
							{
								this.m_xAdvance += this.m_wordSpacing * num3;
							}
						}
						else
						{
							this.m_xAdvance += ((glyphMetrics.horizontalAdvance * this.m_FXScale.x + glyphValueRecord.xAdvance) * num2 + (this.m_currentFontAsset.normalSpacingOffset + num18 + num31) * num3 + this.m_cSpacing) * (1f - this.m_charWidthAdjDelta);
							if (flag6 || num7 == 8203U)
							{
								this.m_xAdvance += this.m_wordSpacing * num3;
							}
						}
						if (num7 == 13U)
						{
							this.m_xAdvance = 0f + this.tag_Indent;
						}
						if (num7 == 10U || num7 == 11U || num7 == 3U || num7 == 8232U || num7 == 8233U || this.m_characterCount == totalCharacterCount - 1)
						{
							float num44 = this.m_maxLineAscender - this.m_startOfLineAscender;
							if (this.m_lineOffset > 0f && Math.Abs(num44) > 0.01f && !this.m_IsDrivenLineSpacing && !this.m_isNewPage)
							{
								this.m_ElementDescender -= num44;
								this.m_lineOffset += num44;
							}
							this.m_isNewPage = false;
							float num45 = this.m_maxLineDescender - this.m_lineOffset;
							this.m_ElementDescender = ((this.m_ElementDescender < num45) ? this.m_ElementDescender : num45);
							if (num7 == 10U || num7 == 11U || (num7 == 45U && flag5) || num7 == 8232U || num7 == 8233U)
							{
								this.SaveWordWrappingState(ref wordWrapState2, num6, this.m_characterCount);
								this.SaveWordWrappingState(ref wordWrapState, num6, this.m_characterCount);
								this.m_lineNumber++;
								this.m_firstCharacterOfLine = this.m_characterCount + 1;
								float adjustedAscender2 = this.m_internalCharacterInfo[this.m_characterCount].adjustedAscender;
								if (this.m_lineHeight == -32767f)
								{
									float num46 = 0f - this.m_maxLineDescender + adjustedAscender2 + (num4 + this.m_lineSpacingDelta) * num + (this.m_lineSpacing + ((num7 == 10U || num7 == 8233U) ? this.m_paragraphSpacing : 0f)) * num3;
									this.m_lineOffset += num46;
									this.m_IsDrivenLineSpacing = false;
								}
								else
								{
									this.m_lineOffset += this.m_lineHeight + (this.m_lineSpacing + ((num7 == 10U || num7 == 8233U) ? this.m_paragraphSpacing : 0f)) * num3;
									this.m_IsDrivenLineSpacing = true;
								}
								this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
								this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
								this.m_startOfLineAscender = adjustedAscender2;
								this.m_xAdvance = 0f + this.tag_LineIndent + this.tag_Indent;
								this.m_characterCount++;
								goto IL_1D4D;
							}
							if (num7 == 3U)
							{
								num6 = this.m_TextProcessingArray.Length;
							}
						}
						if ((textWrapMode != TextWrappingModes.NoWrap && textWrapMode != TextWrappingModes.PreserveWhitespaceNoWrap) || this.m_overflowMode == TextOverflowModes.Truncate || this.m_overflowMode == TextOverflowModes.Ellipsis)
						{
							bool flag11 = false;
							bool flag12 = false;
							if ((flag6 || num7 == 8203U || num7 == 45U || num7 == 173U) && (!this.m_isNonBreakingSpace || flag3) && num7 != 160U && num7 != 8199U && num7 != 8209U && num7 != 8239U && num7 != 8288U)
							{
								if (num7 != 45U || this.m_characterCount <= 0 || !char.IsWhiteSpace(this.m_textInfo.characterInfo[this.m_characterCount - 1].character))
								{
									flag2 = false;
									flag11 = true;
									wordWrapState3.previous_WordBreak = -1;
								}
							}
							else if (!this.m_isNonBreakingSpace && ((TMP_TextParsingUtilities.IsHangul(num7) && !TMP_Settings.useModernHangulLineBreakingRules) || TMP_TextParsingUtilities.IsCJK(num7)))
							{
								bool flag13 = TMP_Settings.linebreakingRules.leadingCharacters.Contains(num7);
								bool flag14 = this.m_characterCount < totalCharacterCount - 1 && TMP_Settings.linebreakingRules.followingCharacters.Contains((uint)this.m_internalCharacterInfo[this.m_characterCount + 1].character);
								if (!flag13)
								{
									if (!flag14)
									{
										flag2 = false;
										flag11 = true;
									}
									if (flag2)
									{
										if (flag6)
										{
											flag12 = true;
										}
										flag11 = true;
									}
								}
								else if (flag2 && flag9)
								{
									if (flag6)
									{
										flag12 = true;
									}
									flag11 = true;
								}
							}
							else if (!this.m_isNonBreakingSpace && this.m_characterCount + 1 < totalCharacterCount && TMP_TextParsingUtilities.IsCJK((uint)this.m_textInfo.characterInfo[this.m_characterCount + 1].character))
							{
								flag11 = true;
							}
							else if (flag2)
							{
								if ((flag6 && num7 != 160U) || (num7 == 173U && !flag4))
								{
									flag12 = true;
								}
								flag11 = true;
							}
							if (flag11)
							{
								this.SaveWordWrappingState(ref wordWrapState, num6, this.m_characterCount);
							}
							if (flag12)
							{
								this.SaveWordWrappingState(ref wordWrapState3, num6, this.m_characterCount);
							}
						}
						this.m_characterCount++;
					}
				}
				IL_1D4D:
				num6++;
			}
			float num47 = this.m_maxFontSize - this.m_minFontSize;
			if (isTextAutoSizingEnabled && num47 > 0.051f && fontSize < this.m_fontSizeMax && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
			{
				if (this.m_charWidthAdjDelta < this.m_charWidthMaxAdj / 100f)
				{
					this.m_charWidthAdjDelta = 0f;
				}
				this.m_minFontSize = fontSize;
				float num48 = Mathf.Max((this.m_maxFontSize - fontSize) / 2f, 0.05f);
				fontSize += num48;
				fontSize = Mathf.Min((float)((int)(fontSize * 20f + 0.5f)) / 20f, this.m_fontSizeMax);
				return Vector2.zero;
			}
			this.m_IsAutoSizePointSizeSet = true;
			this.m_isCalculatingPreferredValues = false;
			this.m_RenderedWidth += ((this.m_margin.x > 0f) ? this.m_margin.x : 0f);
			this.m_RenderedWidth += ((this.m_margin.z > 0f) ? this.m_margin.z : 0f);
			this.m_RenderedHeight += ((this.m_margin.y > 0f) ? this.m_margin.y : 0f);
			this.m_RenderedHeight += ((this.m_margin.w > 0f) ? this.m_margin.w : 0f);
			this.m_RenderedWidth = (float)((int)(this.m_RenderedWidth * 100f + 1f)) / 100f;
			this.m_RenderedHeight = (float)((int)(this.m_RenderedHeight * 100f + 1f)) / 100f;
			return new Vector2(this.m_RenderedWidth, this.m_RenderedHeight);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00019C58 File Offset: 0x00017E58
		protected virtual Bounds GetCompoundBounds()
		{
			return default(Bounds);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00019C6E File Offset: 0x00017E6E
		internal virtual Rect GetCanvasSpaceClippingRect()
		{
			return Rect.zero;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00019C78 File Offset: 0x00017E78
		protected Bounds GetTextBounds()
		{
			if (this.m_textInfo == null || this.m_textInfo.characterCount > this.m_textInfo.characterInfo.Length)
			{
				return default(Bounds);
			}
			Extents extents = new Extents(TMP_Text.k_LargePositiveVector2, TMP_Text.k_LargeNegativeVector2);
			int num = 0;
			while (num < this.m_textInfo.characterCount && num < this.m_textInfo.characterInfo.Length)
			{
				if (this.m_textInfo.characterInfo[num].isVisible)
				{
					extents.min.x = Mathf.Min(extents.min.x, this.m_textInfo.characterInfo[num].origin);
					extents.min.y = Mathf.Min(extents.min.y, this.m_textInfo.characterInfo[num].descender);
					extents.max.x = Mathf.Max(extents.max.x, this.m_textInfo.characterInfo[num].xAdvance);
					extents.max.y = Mathf.Max(extents.max.y, this.m_textInfo.characterInfo[num].ascender);
				}
				num++;
			}
			Vector2 vector;
			vector.x = extents.max.x - extents.min.x;
			vector.y = extents.max.y - extents.min.y;
			return new Bounds((extents.min + extents.max) / 2f, vector);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00019E38 File Offset: 0x00018038
		protected Bounds GetTextBounds(bool onlyVisibleCharacters)
		{
			if (this.m_textInfo == null)
			{
				return default(Bounds);
			}
			Extents extents = new Extents(TMP_Text.k_LargePositiveVector2, TMP_Text.k_LargeNegativeVector2);
			int num = 0;
			while (num < this.m_textInfo.characterCount && ((num <= this.maxVisibleCharacters && this.m_textInfo.characterInfo[num].lineNumber <= this.m_maxVisibleLines) || !onlyVisibleCharacters))
			{
				if (!onlyVisibleCharacters || this.m_textInfo.characterInfo[num].isVisible)
				{
					extents.min.x = Mathf.Min(extents.min.x, this.m_textInfo.characterInfo[num].origin);
					extents.min.y = Mathf.Min(extents.min.y, this.m_textInfo.characterInfo[num].descender);
					extents.max.x = Mathf.Max(extents.max.x, this.m_textInfo.characterInfo[num].xAdvance);
					extents.max.y = Mathf.Max(extents.max.y, this.m_textInfo.characterInfo[num].ascender);
				}
				num++;
			}
			Vector2 vector;
			vector.x = extents.max.x - extents.min.x;
			vector.y = extents.max.y - extents.min.y;
			return new Bounds((extents.min + extents.max) / 2f, vector);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001A004 File Offset: 0x00018204
		protected void AdjustLineOffset(int startIndex, int endIndex, float offset)
		{
			Vector3 vector = new Vector3(0f, offset, 0f);
			for (int i = startIndex; i <= endIndex; i++)
			{
				TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
				int num = i;
				characterInfo[num].bottomLeft = characterInfo[num].bottomLeft - vector;
				TMP_CharacterInfo[] characterInfo2 = this.m_textInfo.characterInfo;
				int num2 = i;
				characterInfo2[num2].topLeft = characterInfo2[num2].topLeft - vector;
				TMP_CharacterInfo[] characterInfo3 = this.m_textInfo.characterInfo;
				int num3 = i;
				characterInfo3[num3].topRight = characterInfo3[num3].topRight - vector;
				TMP_CharacterInfo[] characterInfo4 = this.m_textInfo.characterInfo;
				int num4 = i;
				characterInfo4[num4].bottomRight = characterInfo4[num4].bottomRight - vector;
				TMP_CharacterInfo[] characterInfo5 = this.m_textInfo.characterInfo;
				int num5 = i;
				characterInfo5[num5].ascender = characterInfo5[num5].ascender - vector.y;
				TMP_CharacterInfo[] characterInfo6 = this.m_textInfo.characterInfo;
				int num6 = i;
				characterInfo6[num6].baseLine = characterInfo6[num6].baseLine - vector.y;
				TMP_CharacterInfo[] characterInfo7 = this.m_textInfo.characterInfo;
				int num7 = i;
				characterInfo7[num7].descender = characterInfo7[num7].descender - vector.y;
				if (this.m_textInfo.characterInfo[i].isVisible)
				{
					TMP_CharacterInfo[] characterInfo8 = this.m_textInfo.characterInfo;
					int num8 = i;
					characterInfo8[num8].vertex_BL.position = characterInfo8[num8].vertex_BL.position - vector;
					TMP_CharacterInfo[] characterInfo9 = this.m_textInfo.characterInfo;
					int num9 = i;
					characterInfo9[num9].vertex_TL.position = characterInfo9[num9].vertex_TL.position - vector;
					TMP_CharacterInfo[] characterInfo10 = this.m_textInfo.characterInfo;
					int num10 = i;
					characterInfo10[num10].vertex_TR.position = characterInfo10[num10].vertex_TR.position - vector;
					TMP_CharacterInfo[] characterInfo11 = this.m_textInfo.characterInfo;
					int num11 = i;
					characterInfo11[num11].vertex_BR.position = characterInfo11[num11].vertex_BR.position - vector;
				}
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001A1FC File Offset: 0x000183FC
		protected void ResizeLineExtents(int size)
		{
			size = ((size > 1024) ? (size + 256) : Mathf.NextPowerOfTwo(size + 1));
			TMP_LineInfo[] array = new TMP_LineInfo[size];
			for (int i = 0; i < size; i++)
			{
				if (i < this.m_textInfo.lineInfo.Length)
				{
					array[i] = this.m_textInfo.lineInfo[i];
				}
				else
				{
					array[i].lineExtents.min = TMP_Text.k_LargePositiveVector2;
					array[i].lineExtents.max = TMP_Text.k_LargeNegativeVector2;
					array[i].ascender = TMP_Text.k_LargeNegativeFloat;
					array[i].descender = TMP_Text.k_LargePositiveFloat;
				}
			}
			this.m_textInfo.lineInfo = array;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001A2BB File Offset: 0x000184BB
		public virtual TMP_TextInfo GetTextInfo(string text)
		{
			return null;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001A2BE File Offset: 0x000184BE
		public virtual void ComputeMarginSize()
		{
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0001A2C0 File Offset: 0x000184C0
		internal void InsertNewLine(int i, float baseScale, float currentElementScale, float currentEmScale, float boldSpacingAdjustment, float characterSpacingAdjustment, float width, float lineGap, ref bool isMaxVisibleDescenderSet, ref float maxVisibleDescender)
		{
			float num = this.m_maxLineAscender - this.m_startOfLineAscender;
			if (this.m_lineOffset > 0f && Math.Abs(num) > 0.01f && !this.m_IsDrivenLineSpacing && !this.m_isNewPage)
			{
				this.AdjustLineOffset(this.m_firstCharacterOfLine, this.m_characterCount, num);
				this.m_ElementDescender -= num;
				this.m_lineOffset += num;
			}
			float num2 = this.m_maxLineAscender - this.m_lineOffset;
			float num3 = this.m_maxLineDescender - this.m_lineOffset;
			this.m_ElementDescender = ((this.m_ElementDescender < num3) ? this.m_ElementDescender : num3);
			if (!isMaxVisibleDescenderSet)
			{
				maxVisibleDescender = this.m_ElementDescender;
			}
			if (this.m_useMaxVisibleDescender && (this.m_characterCount >= this.m_maxVisibleCharacters || this.m_lineNumber >= this.m_maxVisibleLines))
			{
				isMaxVisibleDescenderSet = true;
			}
			this.m_textInfo.lineInfo[this.m_lineNumber].firstCharacterIndex = this.m_firstCharacterOfLine;
			this.m_textInfo.lineInfo[this.m_lineNumber].firstVisibleCharacterIndex = (this.m_firstVisibleCharacterOfLine = ((this.m_firstCharacterOfLine > this.m_firstVisibleCharacterOfLine) ? this.m_firstCharacterOfLine : this.m_firstVisibleCharacterOfLine));
			this.m_textInfo.lineInfo[this.m_lineNumber].lastCharacterIndex = (this.m_lastCharacterOfLine = ((this.m_characterCount - 1 > 0) ? (this.m_characterCount - 1) : 0));
			this.m_textInfo.lineInfo[this.m_lineNumber].lastVisibleCharacterIndex = (this.m_lastVisibleCharacterOfLine = ((this.m_lastVisibleCharacterOfLine < this.m_firstVisibleCharacterOfLine) ? this.m_firstVisibleCharacterOfLine : this.m_lastVisibleCharacterOfLine));
			this.m_textInfo.lineInfo[this.m_lineNumber].characterCount = this.m_textInfo.lineInfo[this.m_lineNumber].lastCharacterIndex - this.m_textInfo.lineInfo[this.m_lineNumber].firstCharacterIndex + 1;
			this.m_textInfo.lineInfo[this.m_lineNumber].visibleCharacterCount = this.m_lineVisibleCharacterCount;
			this.m_textInfo.lineInfo[this.m_lineNumber].visibleSpaceCount = this.m_lineVisibleSpaceCount;
			this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.min = new Vector2(this.m_textInfo.characterInfo[this.m_firstVisibleCharacterOfLine].bottomLeft.x, num3);
			this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.max = new Vector2(this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].topRight.x, num2);
			this.m_textInfo.lineInfo[this.m_lineNumber].length = this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.max.x;
			this.m_textInfo.lineInfo[this.m_lineNumber].width = width;
			float num4 = (this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].adjustedHorizontalAdvance * currentElementScale + (this.m_currentFontAsset.normalSpacingOffset + characterSpacingAdjustment + boldSpacingAdjustment) * currentEmScale + this.m_cSpacing) * (1f - this.m_charWidthAdjDelta);
			float num5 = (this.m_textInfo.lineInfo[this.m_lineNumber].maxAdvance = this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].xAdvance + (this.m_isRightToLeft ? num4 : (-num4)));
			this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].xAdvance = num5;
			this.m_textInfo.lineInfo[this.m_lineNumber].baseline = 0f - this.m_lineOffset;
			this.m_textInfo.lineInfo[this.m_lineNumber].ascender = num2;
			this.m_textInfo.lineInfo[this.m_lineNumber].descender = num3;
			this.m_textInfo.lineInfo[this.m_lineNumber].lineHeight = num2 - num3 + lineGap * baseScale;
			this.m_firstCharacterOfLine = this.m_characterCount;
			this.m_lineVisibleCharacterCount = 0;
			this.m_lineVisibleSpaceCount = 0;
			this.SaveWordWrappingState(ref TMP_Text.m_SavedLineState, i, this.m_characterCount - 1);
			this.m_lineNumber++;
			if (this.m_lineNumber >= this.m_textInfo.lineInfo.Length)
			{
				this.ResizeLineExtents(this.m_lineNumber);
			}
			if (this.m_lineHeight == -32767f)
			{
				float adjustedAscender = this.m_textInfo.characterInfo[this.m_characterCount].adjustedAscender;
				float num6 = 0f - this.m_maxLineDescender + adjustedAscender + (lineGap + this.m_lineSpacingDelta) * baseScale + this.m_lineSpacing * currentEmScale;
				this.m_lineOffset += num6;
				this.m_startOfLineAscender = adjustedAscender;
			}
			else
			{
				this.m_lineOffset += this.m_lineHeight + this.m_lineSpacing * currentEmScale;
			}
			this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
			this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
			this.m_xAdvance = 0f + this.tag_Indent;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0001A83C File Offset: 0x00018A3C
		internal void SaveWordWrappingState(ref WordWrapState state, int index, int count)
		{
			state.currentFontAsset = this.m_currentFontAsset;
			state.currentSpriteAsset = this.m_currentSpriteAsset;
			state.currentMaterial = this.m_currentMaterial;
			state.currentMaterialIndex = this.m_currentMaterialIndex;
			state.previous_WordBreak = index;
			state.total_CharacterCount = count;
			state.visible_CharacterCount = this.m_lineVisibleCharacterCount;
			state.visibleSpaceCount = this.m_lineVisibleSpaceCount;
			state.visible_LinkCount = this.m_textInfo.linkCount;
			state.firstCharacterIndex = this.m_firstCharacterOfLine;
			state.firstVisibleCharacterIndex = this.m_firstVisibleCharacterOfLine;
			state.lastVisibleCharIndex = this.m_lastVisibleCharacterOfLine;
			state.fontStyle = this.m_FontStyleInternal;
			state.italicAngle = this.m_ItalicAngle;
			state.fontScaleMultiplier = this.m_fontScaleMultiplier;
			state.currentFontSize = this.m_currentFontSize;
			state.xAdvance = this.m_xAdvance;
			state.maxCapHeight = this.m_maxCapHeight;
			state.maxAscender = this.m_maxTextAscender;
			state.maxDescender = this.m_ElementDescender;
			state.startOfLineAscender = this.m_startOfLineAscender;
			state.maxLineAscender = this.m_maxLineAscender;
			state.maxLineDescender = this.m_maxLineDescender;
			state.pageAscender = this.m_PageAscender;
			state.preferredWidth = this.m_preferredWidth;
			state.preferredHeight = this.m_preferredHeight;
			state.renderedWidth = this.m_RenderedWidth;
			state.renderedHeight = this.m_RenderedHeight;
			state.meshExtents = this.m_meshExtents;
			state.lineNumber = this.m_lineNumber;
			state.lineOffset = this.m_lineOffset;
			state.baselineOffset = this.m_baselineOffset;
			state.isDrivenLineSpacing = this.m_IsDrivenLineSpacing;
			state.lastBaseGlyphIndex = this.m_LastBaseGlyphIndex;
			state.cSpace = this.m_cSpacing;
			state.mSpace = this.m_monoSpacing;
			state.horizontalAlignment = this.m_lineJustification;
			state.marginLeft = this.m_marginLeft;
			state.marginRight = this.m_marginRight;
			state.vertexColor = this.m_htmlColor;
			state.underlineColor = this.m_underlineColor;
			state.strikethroughColor = this.m_strikethroughColor;
			state.highlightState = this.m_HighlightState;
			state.isNonBreakingSpace = this.m_isNonBreakingSpace;
			state.tagNoParsing = this.tag_NoParsing;
			state.fxRotation = this.m_FXRotation;
			state.fxScale = this.m_FXScale;
			state.basicStyleStack = this.m_fontStyleStack;
			state.italicAngleStack = this.m_ItalicAngleStack;
			state.colorStack = this.m_colorStack;
			state.underlineColorStack = this.m_underlineColorStack;
			state.strikethroughColorStack = this.m_strikethroughColorStack;
			state.highlightStateStack = this.m_HighlightStateStack;
			state.colorGradientStack = this.m_colorGradientStack;
			state.sizeStack = this.m_sizeStack;
			state.indentStack = this.m_indentStack;
			state.fontWeightStack = this.m_FontWeightStack;
			state.baselineStack = this.m_baselineOffsetStack;
			state.actionStack = this.m_actionStack;
			state.materialReferenceStack = TMP_Text.m_materialReferenceStack;
			state.lineJustificationStack = this.m_lineJustificationStack;
			state.spriteAnimationID = this.m_spriteAnimationID;
			if (this.m_lineNumber < this.m_textInfo.lineInfo.Length)
			{
				state.lineInfo = this.m_textInfo.lineInfo[this.m_lineNumber];
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0001AB5C File Offset: 0x00018D5C
		internal int RestoreWordWrappingState(ref WordWrapState state)
		{
			int previous_WordBreak = state.previous_WordBreak;
			this.m_currentFontAsset = state.currentFontAsset;
			this.m_currentSpriteAsset = state.currentSpriteAsset;
			this.m_currentMaterial = state.currentMaterial;
			this.m_currentMaterialIndex = state.currentMaterialIndex;
			this.m_characterCount = state.total_CharacterCount + 1;
			this.m_lineVisibleCharacterCount = state.visible_CharacterCount;
			this.m_lineVisibleSpaceCount = state.visibleSpaceCount;
			this.m_textInfo.linkCount = state.visible_LinkCount;
			this.m_firstCharacterOfLine = state.firstCharacterIndex;
			this.m_firstVisibleCharacterOfLine = state.firstVisibleCharacterIndex;
			this.m_lastVisibleCharacterOfLine = state.lastVisibleCharIndex;
			this.m_FontStyleInternal = state.fontStyle;
			this.m_ItalicAngle = state.italicAngle;
			this.m_fontScaleMultiplier = state.fontScaleMultiplier;
			this.m_currentFontSize = state.currentFontSize;
			this.m_xAdvance = state.xAdvance;
			this.m_maxCapHeight = state.maxCapHeight;
			this.m_maxTextAscender = state.maxAscender;
			this.m_ElementDescender = state.maxDescender;
			this.m_startOfLineAscender = state.startOfLineAscender;
			this.m_maxLineAscender = state.maxLineAscender;
			this.m_maxLineDescender = state.maxLineDescender;
			this.m_PageAscender = state.pageAscender;
			this.m_preferredWidth = state.preferredWidth;
			this.m_preferredHeight = state.preferredHeight;
			this.m_RenderedWidth = state.renderedWidth;
			this.m_RenderedHeight = state.renderedHeight;
			this.m_meshExtents = state.meshExtents;
			this.m_lineNumber = state.lineNumber;
			this.m_lineOffset = state.lineOffset;
			this.m_baselineOffset = state.baselineOffset;
			this.m_IsDrivenLineSpacing = state.isDrivenLineSpacing;
			this.m_LastBaseGlyphIndex = state.lastBaseGlyphIndex;
			this.m_cSpacing = state.cSpace;
			this.m_monoSpacing = state.mSpace;
			this.m_lineJustification = state.horizontalAlignment;
			this.m_marginLeft = state.marginLeft;
			this.m_marginRight = state.marginRight;
			this.m_htmlColor = state.vertexColor;
			this.m_underlineColor = state.underlineColor;
			this.m_strikethroughColor = state.strikethroughColor;
			this.m_HighlightState = state.highlightState;
			this.m_isNonBreakingSpace = state.isNonBreakingSpace;
			this.tag_NoParsing = state.tagNoParsing;
			this.m_FXRotation = state.fxRotation;
			this.m_FXScale = state.fxScale;
			this.m_fontStyleStack = state.basicStyleStack;
			this.m_ItalicAngleStack = state.italicAngleStack;
			this.m_colorStack = state.colorStack;
			this.m_underlineColorStack = state.underlineColorStack;
			this.m_strikethroughColorStack = state.strikethroughColorStack;
			this.m_HighlightStateStack = state.highlightStateStack;
			this.m_colorGradientStack = state.colorGradientStack;
			this.m_sizeStack = state.sizeStack;
			this.m_indentStack = state.indentStack;
			this.m_FontWeightStack = state.fontWeightStack;
			this.m_baselineOffsetStack = state.baselineStack;
			this.m_actionStack = state.actionStack;
			TMP_Text.m_materialReferenceStack = state.materialReferenceStack;
			this.m_lineJustificationStack = state.lineJustificationStack;
			this.m_spriteAnimationID = state.spriteAnimationID;
			if (this.m_lineNumber < this.m_textInfo.lineInfo.Length)
			{
				this.m_textInfo.lineInfo[this.m_lineNumber] = state.lineInfo;
			}
			return previous_WordBreak;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001AE84 File Offset: 0x00019084
		protected virtual void SaveGlyphVertexInfo(float padding, float style_padding, Color32 vertexColor)
		{
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.position = this.m_textInfo.characterInfo[this.m_characterCount].topLeft;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.position = this.m_textInfo.characterInfo[this.m_characterCount].topRight;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomRight;
			vertexColor.a = ((this.m_fontColor32.a < vertexColor.a) ? this.m_fontColor32.a : vertexColor.a);
			bool flag = false;
			if (!this.m_enableVertexGradient || flag)
			{
				vertexColor = (flag ? new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, vertexColor.a) : vertexColor);
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = vertexColor;
			}
			else if (!this.m_overrideHtmlColors && this.m_colorStack.index > 1)
			{
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = vertexColor;
			}
			else if (this.m_fontColorGradientPreset != null)
			{
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = this.m_fontColorGradientPreset.bottomLeft * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = this.m_fontColorGradientPreset.topLeft * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = this.m_fontColorGradientPreset.topRight * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = this.m_fontColorGradientPreset.bottomRight * vertexColor;
			}
			else
			{
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = this.m_fontColorGradient.bottomLeft * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = this.m_fontColorGradient.topLeft * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = this.m_fontColorGradient.topRight * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = this.m_fontColorGradient.bottomRight * vertexColor;
			}
			if (this.m_colorGradientPreset != null && !flag)
			{
				if (this.m_colorGradientPresetIsTinted)
				{
					TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
					int characterCount = this.m_characterCount;
					characterInfo[characterCount].vertex_BL.color = characterInfo[characterCount].vertex_BL.color * this.m_colorGradientPreset.bottomLeft;
					TMP_CharacterInfo[] characterInfo2 = this.m_textInfo.characterInfo;
					int characterCount2 = this.m_characterCount;
					characterInfo2[characterCount2].vertex_TL.color = characterInfo2[characterCount2].vertex_TL.color * this.m_colorGradientPreset.topLeft;
					TMP_CharacterInfo[] characterInfo3 = this.m_textInfo.characterInfo;
					int characterCount3 = this.m_characterCount;
					characterInfo3[characterCount3].vertex_TR.color = characterInfo3[characterCount3].vertex_TR.color * this.m_colorGradientPreset.topRight;
					TMP_CharacterInfo[] characterInfo4 = this.m_textInfo.characterInfo;
					int characterCount4 = this.m_characterCount;
					characterInfo4[characterCount4].vertex_BR.color = characterInfo4[characterCount4].vertex_BR.color * this.m_colorGradientPreset.bottomRight;
				}
				else
				{
					this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = this.m_colorGradientPreset.bottomLeft.MinAlpha(vertexColor);
					this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = this.m_colorGradientPreset.topLeft.MinAlpha(vertexColor);
					this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = this.m_colorGradientPreset.topRight.MinAlpha(vertexColor);
					this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = this.m_colorGradientPreset.bottomRight.MinAlpha(vertexColor);
				}
			}
			if (!this.m_isSDFShader)
			{
				style_padding = 0f;
			}
			Glyph alternativeGlyph = this.m_textInfo.characterInfo[this.m_characterCount].alternativeGlyph;
			GlyphRect glyphRect = ((alternativeGlyph == null) ? this.m_cached_TextElement.m_Glyph.glyphRect : alternativeGlyph.glyphRect);
			Vector2 vector;
			vector.x = ((float)glyphRect.x - padding - style_padding) / (float)this.m_currentFontAsset.m_AtlasWidth;
			vector.y = ((float)glyphRect.y - padding - style_padding) / (float)this.m_currentFontAsset.m_AtlasHeight;
			Vector2 vector2;
			vector2.x = vector.x;
			vector2.y = ((float)glyphRect.y + padding + style_padding + (float)glyphRect.height) / (float)this.m_currentFontAsset.m_AtlasHeight;
			Vector2 vector3;
			vector3.x = ((float)glyphRect.x + padding + style_padding + (float)glyphRect.width) / (float)this.m_currentFontAsset.m_AtlasWidth;
			vector3.y = vector2.y;
			Vector2 vector4;
			vector4.x = vector3.x;
			vector4.y = vector.y;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.uv = vector;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.uv = vector2;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.uv = vector3;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.uv = vector4;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001B6CC File Offset: 0x000198CC
		protected virtual void SaveSpriteVertexInfo(Color32 vertexColor)
		{
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.position = this.m_textInfo.characterInfo[this.m_characterCount].topLeft;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.position = this.m_textInfo.characterInfo[this.m_characterCount].topRight;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomRight;
			if (this.m_tintAllSprites)
			{
				this.m_tintSprite = true;
			}
			Color32 color = (this.m_tintSprite ? this.m_spriteColor.Multiply(vertexColor) : this.m_spriteColor);
			color.a = ((color.a < this.m_fontColor32.a) ? ((color.a < vertexColor.a) ? color.a : vertexColor.a) : this.m_fontColor32.a);
			Color32 color2 = color;
			Color32 color3 = color;
			Color32 color4 = color;
			Color32 color5 = color;
			if (this.m_enableVertexGradient)
			{
				if (this.m_fontColorGradientPreset != null)
				{
					color2 = (this.m_tintSprite ? color2.Multiply(this.m_fontColorGradientPreset.bottomLeft) : color2);
					color3 = (this.m_tintSprite ? color3.Multiply(this.m_fontColorGradientPreset.topLeft) : color3);
					color4 = (this.m_tintSprite ? color4.Multiply(this.m_fontColorGradientPreset.topRight) : color4);
					color5 = (this.m_tintSprite ? color5.Multiply(this.m_fontColorGradientPreset.bottomRight) : color5);
				}
				else
				{
					color2 = (this.m_tintSprite ? color2.Multiply(this.m_fontColorGradient.bottomLeft) : color2);
					color3 = (this.m_tintSprite ? color3.Multiply(this.m_fontColorGradient.topLeft) : color3);
					color4 = (this.m_tintSprite ? color4.Multiply(this.m_fontColorGradient.topRight) : color4);
					color5 = (this.m_tintSprite ? color5.Multiply(this.m_fontColorGradient.bottomRight) : color5);
				}
			}
			if (this.m_colorGradientPreset != null)
			{
				color2 = (this.m_tintSprite ? color2.Multiply(this.m_colorGradientPreset.bottomLeft) : color2);
				color3 = (this.m_tintSprite ? color3.Multiply(this.m_colorGradientPreset.topLeft) : color3);
				color4 = (this.m_tintSprite ? color4.Multiply(this.m_colorGradientPreset.topRight) : color4);
				color5 = (this.m_tintSprite ? color5.Multiply(this.m_colorGradientPreset.bottomRight) : color5);
			}
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = color2;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = color3;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = color4;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = color5;
			GlyphRect glyphRect = this.m_cached_TextElement.m_Glyph.glyphRect;
			Vector2 vector = new Vector2((float)glyphRect.x / (float)this.m_currentSpriteAsset.spriteSheet.width, (float)glyphRect.y / (float)this.m_currentSpriteAsset.spriteSheet.height);
			Vector2 vector2 = new Vector2(vector.x, (float)(glyphRect.y + glyphRect.height) / (float)this.m_currentSpriteAsset.spriteSheet.height);
			Vector2 vector3 = new Vector2((float)(glyphRect.x + glyphRect.width) / (float)this.m_currentSpriteAsset.spriteSheet.width, vector2.y);
			Vector2 vector4 = new Vector2(vector3.x, vector.y);
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.uv = vector;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.uv = vector2;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.uv = vector3;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.uv = vector4;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001BBF4 File Offset: 0x00019DF4
		protected virtual void FillCharacterVertexBuffers(int i)
		{
			int materialReferenceIndex = this.m_textInfo.characterInfo[i].materialReferenceIndex;
			int vertexCount = this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount;
			if (vertexCount >= this.m_textInfo.meshInfo[materialReferenceIndex].vertices.Length)
			{
				this.m_textInfo.meshInfo[materialReferenceIndex].ResizeMeshInfo(Mathf.NextPowerOfTwo((vertexCount + 4) / 4));
			}
			TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
			this.m_textInfo.characterInfo[i].vertexIndex = vertexCount;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[vertexCount] = characterInfo[i].vertex_BL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[1 + vertexCount] = characterInfo[i].vertex_TL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[2 + vertexCount] = characterInfo[i].vertex_TR.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[3 + vertexCount] = characterInfo[i].vertex_BR.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[vertexCount] = characterInfo[i].vertex_BL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[1 + vertexCount] = characterInfo[i].vertex_TL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[2 + vertexCount] = characterInfo[i].vertex_TR.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[3 + vertexCount] = characterInfo[i].vertex_BR.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[vertexCount] = characterInfo[i].vertex_BL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[1 + vertexCount] = characterInfo[i].vertex_TL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[2 + vertexCount] = characterInfo[i].vertex_TR.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[3 + vertexCount] = characterInfo[i].vertex_BR.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[vertexCount] = (this.m_ConvertToLinearSpace ? characterInfo[i].vertex_BL.color.GammaToLinear() : characterInfo[i].vertex_BL.color);
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[1 + vertexCount] = (this.m_ConvertToLinearSpace ? characterInfo[i].vertex_TL.color.GammaToLinear() : characterInfo[i].vertex_TL.color);
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[2 + vertexCount] = (this.m_ConvertToLinearSpace ? characterInfo[i].vertex_TR.color.GammaToLinear() : characterInfo[i].vertex_TR.color);
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[3 + vertexCount] = (this.m_ConvertToLinearSpace ? characterInfo[i].vertex_BR.color.GammaToLinear() : characterInfo[i].vertex_BR.color);
			this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount = vertexCount + 4;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0001C010 File Offset: 0x0001A210
		protected virtual void FillCharacterVertexBuffers(int i, bool isVolumetric)
		{
			int materialReferenceIndex = this.m_textInfo.characterInfo[i].materialReferenceIndex;
			int vertexCount = this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount;
			if (vertexCount >= this.m_textInfo.meshInfo[materialReferenceIndex].vertices.Length)
			{
				this.m_textInfo.meshInfo[materialReferenceIndex].ResizeMeshInfo(Mathf.NextPowerOfTwo((vertexCount + (isVolumetric ? 8 : 4)) / 4));
			}
			TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
			this.m_textInfo.characterInfo[i].vertexIndex = vertexCount;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[vertexCount] = characterInfo[i].vertex_BL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[1 + vertexCount] = characterInfo[i].vertex_TL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[2 + vertexCount] = characterInfo[i].vertex_TR.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[3 + vertexCount] = characterInfo[i].vertex_BR.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[vertexCount] = characterInfo[i].vertex_BL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[1 + vertexCount] = characterInfo[i].vertex_TL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[2 + vertexCount] = characterInfo[i].vertex_TR.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[3 + vertexCount] = characterInfo[i].vertex_BR.uv;
			if (isVolumetric)
			{
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[4 + vertexCount] = characterInfo[i].vertex_BL.uv;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[5 + vertexCount] = characterInfo[i].vertex_TL.uv;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[6 + vertexCount] = characterInfo[i].vertex_TR.uv;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[7 + vertexCount] = characterInfo[i].vertex_BR.uv;
			}
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[vertexCount] = characterInfo[i].vertex_BL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[1 + vertexCount] = characterInfo[i].vertex_TL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[2 + vertexCount] = characterInfo[i].vertex_TR.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[3 + vertexCount] = characterInfo[i].vertex_BR.uv2;
			if (isVolumetric)
			{
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[4 + vertexCount] = characterInfo[i].vertex_BL.uv2;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[5 + vertexCount] = characterInfo[i].vertex_TL.uv2;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[6 + vertexCount] = characterInfo[i].vertex_TR.uv2;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[7 + vertexCount] = characterInfo[i].vertex_BR.uv2;
			}
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[vertexCount] = characterInfo[i].vertex_BL.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[1 + vertexCount] = characterInfo[i].vertex_TL.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[2 + vertexCount] = characterInfo[i].vertex_TR.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[3 + vertexCount] = characterInfo[i].vertex_BR.color;
			if (isVolumetric)
			{
				Color32 color = new Color32(byte.MaxValue, byte.MaxValue, 128, byte.MaxValue);
				this.m_textInfo.meshInfo[materialReferenceIndex].colors32[4 + vertexCount] = color;
				this.m_textInfo.meshInfo[materialReferenceIndex].colors32[5 + vertexCount] = color;
				this.m_textInfo.meshInfo[materialReferenceIndex].colors32[6 + vertexCount] = color;
				this.m_textInfo.meshInfo[materialReferenceIndex].colors32[7 + vertexCount] = color;
			}
			this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount = vertexCount + ((!isVolumetric) ? 4 : 8);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001C5D8 File Offset: 0x0001A7D8
		protected virtual void FillSpriteVertexBuffers(int i)
		{
			int materialReferenceIndex = this.m_textInfo.characterInfo[i].materialReferenceIndex;
			int vertexCount = this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount;
			if (vertexCount >= this.m_textInfo.meshInfo[materialReferenceIndex].vertices.Length)
			{
				this.m_textInfo.meshInfo[materialReferenceIndex].ResizeMeshInfo(Mathf.NextPowerOfTwo((vertexCount + 4) / 4));
			}
			TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
			this.m_textInfo.characterInfo[i].vertexIndex = vertexCount;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[vertexCount] = characterInfo[i].vertex_BL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[1 + vertexCount] = characterInfo[i].vertex_TL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[2 + vertexCount] = characterInfo[i].vertex_TR.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[3 + vertexCount] = characterInfo[i].vertex_BR.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[vertexCount] = characterInfo[i].vertex_BL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[1 + vertexCount] = characterInfo[i].vertex_TL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[2 + vertexCount] = characterInfo[i].vertex_TR.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[3 + vertexCount] = characterInfo[i].vertex_BR.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[vertexCount] = characterInfo[i].vertex_BL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[1 + vertexCount] = characterInfo[i].vertex_TL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[2 + vertexCount] = characterInfo[i].vertex_TR.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[3 + vertexCount] = characterInfo[i].vertex_BR.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[vertexCount] = (this.m_ConvertToLinearSpace ? characterInfo[i].vertex_BL.color.GammaToLinear() : characterInfo[i].vertex_BL.color);
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[1 + vertexCount] = (this.m_ConvertToLinearSpace ? characterInfo[i].vertex_TL.color.GammaToLinear() : characterInfo[i].vertex_TL.color);
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[2 + vertexCount] = (this.m_ConvertToLinearSpace ? characterInfo[i].vertex_TR.color.GammaToLinear() : characterInfo[i].vertex_TR.color);
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[3 + vertexCount] = (this.m_ConvertToLinearSpace ? characterInfo[i].vertex_BR.color.GammaToLinear() : characterInfo[i].vertex_BR.color);
			this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount = vertexCount + 4;
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001C9F4 File Offset: 0x0001ABF4
		protected virtual void DrawUnderlineMesh(Vector3 start, Vector3 end, ref int index, float startScale, float endScale, float maxScale, float sdfScale, Color32 underlineColor)
		{
			this.GetUnderlineSpecialCharacter(this.m_fontAsset);
			if (this.m_Underline.character == null)
			{
				if (!TMP_Settings.warningsDisabled)
				{
					global::UnityEngine.Debug.LogWarning("Unable to add underline or strikethrough since the character [0x5F] used by these features is not present in the Font Asset assigned to this text object.", this);
				}
				return;
			}
			int materialIndex = this.m_Underline.materialIndex;
			int num = index + 12;
			if (num > this.m_textInfo.meshInfo[materialIndex].vertices.Length)
			{
				this.m_textInfo.meshInfo[materialIndex].ResizeMeshInfo(num / 4);
			}
			start.y = Mathf.Min(start.y, end.y);
			end.y = Mathf.Min(start.y, end.y);
			GlyphMetrics metrics = this.m_Underline.character.glyph.metrics;
			GlyphRect glyphRect = this.m_Underline.character.glyph.glyphRect;
			float num2 = metrics.width / 2f * maxScale;
			if (end.x - start.x < metrics.width * maxScale)
			{
				num2 = (end.x - start.x) / 2f;
			}
			float num3 = this.m_padding * startScale / maxScale;
			float num4 = this.m_padding * endScale / maxScale;
			float underlineThickness = this.m_Underline.fontAsset.faceInfo.underlineThickness;
			Vector3[] vertices = this.m_textInfo.meshInfo[materialIndex].vertices;
			vertices[index] = start + new Vector3(0f, 0f - (underlineThickness + this.m_padding) * maxScale, 0f);
			vertices[index + 1] = start + new Vector3(0f, this.m_padding * maxScale, 0f);
			vertices[index + 2] = vertices[index + 1] + new Vector3(num2, 0f, 0f);
			vertices[index + 3] = vertices[index] + new Vector3(num2, 0f, 0f);
			vertices[index + 4] = vertices[index + 3];
			vertices[index + 5] = vertices[index + 2];
			vertices[index + 6] = end + new Vector3(-num2, this.m_padding * maxScale, 0f);
			vertices[index + 7] = end + new Vector3(-num2, -(underlineThickness + this.m_padding) * maxScale, 0f);
			vertices[index + 8] = vertices[index + 7];
			vertices[index + 9] = vertices[index + 6];
			vertices[index + 10] = end + new Vector3(0f, this.m_padding * maxScale, 0f);
			vertices[index + 11] = end + new Vector3(0f, -(underlineThickness + this.m_padding) * maxScale, 0f);
			Vector4[] uvs = this.m_textInfo.meshInfo[materialIndex].uvs0;
			int atlasWidth = this.m_Underline.fontAsset.atlasWidth;
			int atlasHeight = this.m_Underline.fontAsset.atlasHeight;
			float num5 = Mathf.Abs(sdfScale);
			Vector4 vector = new Vector4(((float)glyphRect.x - num3) / (float)atlasWidth, ((float)glyphRect.y - this.m_padding) / (float)atlasHeight, 0f, num5);
			Vector4 vector2 = new Vector4(vector.x, ((float)(glyphRect.y + glyphRect.height) + this.m_padding) / (float)atlasHeight, 0f, num5);
			Vector4 vector3 = new Vector4(((float)glyphRect.x - num3 + (float)glyphRect.width / 2f) / (float)atlasWidth, vector2.y, 0f, num5);
			Vector4 vector4 = new Vector4(vector3.x, vector.y, 0f, num5);
			Vector4 vector5 = new Vector4(((float)glyphRect.x + num4 + (float)glyphRect.width / 2f) / (float)atlasWidth, vector2.y, 0f, num5);
			Vector4 vector6 = new Vector4(vector5.x, vector.y, 0f, num5);
			Vector4 vector7 = new Vector4(((float)glyphRect.x + num4 + (float)glyphRect.width) / (float)atlasWidth, vector2.y, 0f, num5);
			Vector4 vector8 = new Vector4(vector7.x, vector.y, 0f, num5);
			uvs[index] = vector;
			uvs[1 + index] = vector2;
			uvs[2 + index] = vector3;
			uvs[3 + index] = vector4;
			uvs[4 + index] = new Vector4(vector3.x - vector3.x * 0.001f, vector.y, 0f, num5);
			uvs[5 + index] = new Vector4(vector3.x - vector3.x * 0.001f, vector2.y, 0f, num5);
			uvs[6 + index] = new Vector4(vector3.x + vector3.x * 0.001f, vector2.y, 0f, num5);
			uvs[7 + index] = new Vector4(vector3.x + vector3.x * 0.001f, vector.y, 0f, num5);
			uvs[8 + index] = vector6;
			uvs[9 + index] = vector5;
			uvs[10 + index] = vector7;
			uvs[11 + index] = vector8;
			float num6 = (vertices[index + 2].x - start.x) / (end.x - start.x);
			Vector2[] uvs2 = this.m_textInfo.meshInfo[materialIndex].uvs2;
			uvs2[index] = new Vector2(0f, 0f);
			uvs2[1 + index] = new Vector2(0f, 1f);
			uvs2[2 + index] = new Vector2(num6, 1f);
			uvs2[3 + index] = new Vector2(num6, 0f);
			float num7 = (vertices[index + 4].x - start.x) / (end.x - start.x);
			num6 = (vertices[index + 6].x - start.x) / (end.x - start.x);
			uvs2[4 + index] = new Vector2(num7, 0f);
			uvs2[5 + index] = new Vector2(num7, 1f);
			uvs2[6 + index] = new Vector2(num6, 1f);
			uvs2[7 + index] = new Vector2(num6, 0f);
			num7 = (vertices[index + 8].x - start.x) / (end.x - start.x);
			uvs2[8 + index] = new Vector2(num7, 0f);
			uvs2[9 + index] = new Vector2(num7, 1f);
			uvs2[10 + index] = new Vector2(1f, 1f);
			uvs2[11 + index] = new Vector2(1f, 0f);
			underlineColor.a = ((this.m_fontColor32.a < underlineColor.a) ? this.m_fontColor32.a : underlineColor.a);
			Color32[] colors = this.m_textInfo.meshInfo[materialIndex].colors32;
			colors[index] = underlineColor;
			colors[1 + index] = underlineColor;
			colors[2 + index] = underlineColor;
			colors[3 + index] = underlineColor;
			colors[4 + index] = underlineColor;
			colors[5 + index] = underlineColor;
			colors[6 + index] = underlineColor;
			colors[7 + index] = underlineColor;
			colors[8 + index] = underlineColor;
			colors[9 + index] = underlineColor;
			colors[10 + index] = underlineColor;
			colors[11 + index] = underlineColor;
			index += 12;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0001D26C File Offset: 0x0001B46C
		protected virtual void DrawTextHighlight(Vector3 start, Vector3 end, ref int index, Color32 highlightColor)
		{
			if (this.m_Underline.character == null)
			{
				this.GetUnderlineSpecialCharacter(this.m_fontAsset);
				if (this.m_Underline.character == null)
				{
					if (!TMP_Settings.warningsDisabled)
					{
						global::UnityEngine.Debug.LogWarning("Unable to add highlight since the primary Font Asset doesn't contain the underline character.", this);
					}
					return;
				}
			}
			int materialIndex = this.m_Underline.materialIndex;
			int num = index + 4;
			if (num > this.m_textInfo.meshInfo[materialIndex].vertices.Length)
			{
				this.m_textInfo.meshInfo[materialIndex].ResizeMeshInfo(num / 4);
			}
			Vector3[] vertices = this.m_textInfo.meshInfo[materialIndex].vertices;
			vertices[index] = start;
			vertices[index + 1] = new Vector3(start.x, end.y, 0f);
			vertices[index + 2] = end;
			vertices[index + 3] = new Vector3(end.x, start.y, 0f);
			Vector4[] uvs = this.m_textInfo.meshInfo[materialIndex].uvs0;
			int atlasWidth = this.m_Underline.fontAsset.atlasWidth;
			int atlasHeight = this.m_Underline.fontAsset.atlasHeight;
			GlyphRect glyphRect = this.m_Underline.character.glyph.glyphRect;
			Vector2 vector = new Vector2(((float)glyphRect.x + (float)glyphRect.width / 2f) / (float)atlasWidth, ((float)glyphRect.y + (float)glyphRect.height / 2f) / (float)atlasHeight);
			Vector2 vector2 = new Vector2(1f / (float)atlasWidth, 1f / (float)atlasHeight);
			uvs[index] = vector - vector2;
			uvs[index + 1] = vector + new Vector2(-vector2.x, vector2.y);
			uvs[index + 2] = vector + vector2;
			uvs[index + 3] = vector + new Vector2(vector2.x, -vector2.y);
			Vector2[] uvs2 = this.m_textInfo.meshInfo[materialIndex].uvs2;
			Vector2 vector3 = new Vector2(0f, 1f);
			uvs2[index] = vector3;
			uvs2[index + 1] = vector3;
			uvs2[index + 2] = vector3;
			uvs2[index + 3] = vector3;
			highlightColor.a = ((this.m_fontColor32.a < highlightColor.a) ? this.m_fontColor32.a : highlightColor.a);
			Color32[] colors = this.m_textInfo.meshInfo[materialIndex].colors32;
			colors[index] = highlightColor;
			colors[index + 1] = highlightColor;
			colors[index + 2] = highlightColor;
			colors[index + 3] = highlightColor;
			index += 4;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0001D550 File Offset: 0x0001B750
		protected void LoadDefaultSettings()
		{
			if (this.m_fontSize == -99f || this.m_isWaitingOnResourceLoad)
			{
				this.m_rectTransform = this.rectTransform;
				if (TMP_Settings.autoSizeTextContainer)
				{
					this.autoSizeTextContainer = true;
				}
				else if (base.GetType() == typeof(TextMeshPro))
				{
					if (this.m_rectTransform.sizeDelta == new Vector2(100f, 100f))
					{
						this.m_rectTransform.sizeDelta = TMP_Settings.defaultTextMeshProTextContainerSize;
					}
				}
				else if (this.m_rectTransform.sizeDelta == new Vector2(100f, 100f))
				{
					this.m_rectTransform.sizeDelta = TMP_Settings.defaultTextMeshProUITextContainerSize;
				}
				this.m_TextWrappingMode = TMP_Settings.textWrappingMode;
				this.m_ActiveFontFeatures = new List<OTL_FeatureTag>(TMP_Settings.fontFeatures);
				this.m_enableExtraPadding = TMP_Settings.enableExtraPadding;
				this.m_tintAllSprites = TMP_Settings.enableTintAllSprites;
				this.m_parseCtrlCharacters = TMP_Settings.enableParseEscapeCharacters;
				this.m_fontSize = (this.m_fontSizeBase = TMP_Settings.defaultFontSize);
				this.m_fontSizeMin = this.m_fontSize * TMP_Settings.defaultTextAutoSizingMinRatio;
				this.m_fontSizeMax = this.m_fontSize * TMP_Settings.defaultTextAutoSizingMaxRatio;
				this.m_isWaitingOnResourceLoad = false;
				this.raycastTarget = TMP_Settings.enableRaycastTarget;
				this.m_IsTextObjectScaleStatic = TMP_Settings.isTextObjectScaleStatic;
			}
			else
			{
				if (this.m_textAlignment < (TextAlignmentOptions)255)
				{
					this.m_textAlignment = TMP_Compatibility.ConvertTextAlignmentEnumValues(this.m_textAlignment);
				}
				if (this.m_ActiveFontFeatures.Count == 1 && this.m_ActiveFontFeatures[0] == (OTL_FeatureTag)0U)
				{
					this.m_ActiveFontFeatures.Clear();
					if (this.m_enableKerning)
					{
						this.m_ActiveFontFeatures.Add(OTL_FeatureTag.kern);
					}
				}
			}
			if (this.m_textAlignment != TextAlignmentOptions.Converted)
			{
				this.m_HorizontalAlignment = (HorizontalAlignmentOptions)(this.m_textAlignment & (TextAlignmentOptions)255);
				this.m_VerticalAlignment = (VerticalAlignmentOptions)(this.m_textAlignment & (TextAlignmentOptions)65280);
				this.m_textAlignment = TextAlignmentOptions.Converted;
			}
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001D738 File Offset: 0x0001B938
		protected void GetSpecialCharacters(TMP_FontAsset fontAsset)
		{
			this.GetEllipsisSpecialCharacter(fontAsset);
			this.GetUnderlineSpecialCharacter(fontAsset);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0001D748 File Offset: 0x0001B948
		protected void GetEllipsisSpecialCharacter(TMP_FontAsset fontAsset)
		{
			bool flag;
			TMP_Character tmp_Character = TMP_FontAssetUtilities.GetCharacterFromFontAsset(8230U, fontAsset, false, this.m_FontStyleInternal, this.m_FontWeightInternal, out flag);
			if (tmp_Character == null && fontAsset.m_FallbackFontAssetTable != null && fontAsset.m_FallbackFontAssetTable.Count > 0)
			{
				tmp_Character = TMP_FontAssetUtilities.GetCharacterFromFontAssets(8230U, fontAsset, fontAsset.m_FallbackFontAssetTable, true, this.m_FontStyleInternal, this.m_FontWeightInternal, out flag);
			}
			if (tmp_Character == null && TMP_Settings.fallbackFontAssets != null && TMP_Settings.fallbackFontAssets.Count > 0)
			{
				tmp_Character = TMP_FontAssetUtilities.GetCharacterFromFontAssets(8230U, fontAsset, TMP_Settings.fallbackFontAssets, true, this.m_FontStyleInternal, this.m_FontWeightInternal, out flag);
			}
			if (tmp_Character == null && TMP_Settings.defaultFontAsset != null)
			{
				tmp_Character = TMP_FontAssetUtilities.GetCharacterFromFontAsset(8230U, TMP_Settings.defaultFontAsset, true, this.m_FontStyleInternal, this.m_FontWeightInternal, out flag);
			}
			if (tmp_Character != null)
			{
				this.m_Ellipsis = new TMP_Text.SpecialCharacter(tmp_Character, 0);
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001D820 File Offset: 0x0001BA20
		protected void GetUnderlineSpecialCharacter(TMP_FontAsset fontAsset)
		{
			bool flag;
			TMP_Character characterFromFontAsset = TMP_FontAssetUtilities.GetCharacterFromFontAsset(95U, fontAsset, false, FontStyles.Normal, FontWeight.Regular, out flag);
			if (characterFromFontAsset != null)
			{
				this.m_Underline = new TMP_Text.SpecialCharacter(characterFromFontAsset, 0);
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001D850 File Offset: 0x0001BA50
		protected void ReplaceTagWithCharacter(int[] chars, int insertionIndex, int tagLength, char c)
		{
			chars[insertionIndex] = (int)c;
			for (int i = insertionIndex + tagLength; i < chars.Length; i++)
			{
				chars[i - 3] = chars[i];
			}
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001D87C File Offset: 0x0001BA7C
		protected TMP_FontAsset GetFontAssetForWeight(int fontWeight)
		{
			bool flag = (this.m_FontStyleInternal & FontStyles.Italic) == FontStyles.Italic || (this.m_fontStyle & FontStyles.Italic) == FontStyles.Italic;
			int num = fontWeight / 100;
			TMP_FontAsset tmp_FontAsset;
			if (flag)
			{
				tmp_FontAsset = this.m_currentFontAsset.fontWeightTable[num].italicTypeface;
			}
			else
			{
				tmp_FontAsset = this.m_currentFontAsset.fontWeightTable[num].regularTypeface;
			}
			return tmp_FontAsset;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0001D8DC File Offset: 0x0001BADC
		internal TMP_TextElement GetTextElement(uint unicode, TMP_FontAsset fontAsset, FontStyles fontStyle, FontWeight fontWeight, out bool isUsingAlternativeTypeface)
		{
			if (this.m_EmojiFallbackSupport && TMP_TextParsingUtilities.IsEmoji(unicode) && TMP_Settings.emojiFallbackTextAssets != null && TMP_Settings.emojiFallbackTextAssets.Count > 0)
			{
				TMP_TextElement textElementFromTextAssets = TMP_FontAssetUtilities.GetTextElementFromTextAssets(unicode, fontAsset, TMP_Settings.emojiFallbackTextAssets, true, fontStyle, fontWeight, out isUsingAlternativeTypeface);
				if (textElementFromTextAssets != null)
				{
					return textElementFromTextAssets;
				}
			}
			TMP_Character tmp_Character = TMP_FontAssetUtilities.GetCharacterFromFontAsset(unicode, fontAsset, false, fontStyle, fontWeight, out isUsingAlternativeTypeface);
			if (tmp_Character != null)
			{
				return tmp_Character;
			}
			if (fontAsset.m_FallbackFontAssetTable != null && fontAsset.m_FallbackFontAssetTable.Count > 0)
			{
				tmp_Character = TMP_FontAssetUtilities.GetCharacterFromFontAssets(unicode, fontAsset, fontAsset.m_FallbackFontAssetTable, true, fontStyle, fontWeight, out isUsingAlternativeTypeface);
			}
			if (tmp_Character != null)
			{
				fontAsset.AddCharacterToLookupCache(unicode, tmp_Character);
				return tmp_Character;
			}
			if (fontAsset.instanceID != this.m_fontAsset.instanceID)
			{
				tmp_Character = TMP_FontAssetUtilities.GetCharacterFromFontAsset(unicode, this.m_fontAsset, false, fontStyle, fontWeight, out isUsingAlternativeTypeface);
				if (tmp_Character != null)
				{
					this.m_currentMaterialIndex = 0;
					this.m_currentMaterial = TMP_Text.m_materialReferences[0].material;
					fontAsset.AddCharacterToLookupCache(unicode, tmp_Character);
					return tmp_Character;
				}
				if (this.m_fontAsset.m_FallbackFontAssetTable != null && this.m_fontAsset.m_FallbackFontAssetTable.Count > 0)
				{
					tmp_Character = TMP_FontAssetUtilities.GetCharacterFromFontAssets(unicode, fontAsset, this.m_fontAsset.m_FallbackFontAssetTable, true, fontStyle, fontWeight, out isUsingAlternativeTypeface);
				}
				if (tmp_Character != null)
				{
					fontAsset.AddCharacterToLookupCache(unicode, tmp_Character);
					return tmp_Character;
				}
			}
			if (this.m_spriteAsset != null)
			{
				TMP_SpriteCharacter spriteCharacterFromSpriteAsset = TMP_FontAssetUtilities.GetSpriteCharacterFromSpriteAsset(unicode, this.m_spriteAsset, true);
				if (spriteCharacterFromSpriteAsset != null)
				{
					return spriteCharacterFromSpriteAsset;
				}
			}
			if (TMP_Settings.fallbackFontAssets != null && TMP_Settings.fallbackFontAssets.Count > 0)
			{
				tmp_Character = TMP_FontAssetUtilities.GetCharacterFromFontAssets(unicode, fontAsset, TMP_Settings.fallbackFontAssets, true, fontStyle, fontWeight, out isUsingAlternativeTypeface);
			}
			if (tmp_Character != null)
			{
				fontAsset.AddCharacterToLookupCache(unicode, tmp_Character);
				return tmp_Character;
			}
			if (TMP_Settings.defaultFontAsset != null)
			{
				tmp_Character = TMP_FontAssetUtilities.GetCharacterFromFontAsset(unicode, TMP_Settings.defaultFontAsset, true, fontStyle, fontWeight, out isUsingAlternativeTypeface);
			}
			if (tmp_Character != null)
			{
				fontAsset.AddCharacterToLookupCache(unicode, tmp_Character);
				return tmp_Character;
			}
			if (TMP_Settings.defaultSpriteAsset != null)
			{
				TMP_SpriteCharacter spriteCharacterFromSpriteAsset2 = TMP_FontAssetUtilities.GetSpriteCharacterFromSpriteAsset(unicode, TMP_Settings.defaultSpriteAsset, true);
				if (spriteCharacterFromSpriteAsset2 != null)
				{
					return spriteCharacterFromSpriteAsset2;
				}
			}
			return null;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001DAA9 File Offset: 0x0001BCA9
		protected virtual void SetActiveSubMeshes(bool state)
		{
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001DAAB File Offset: 0x0001BCAB
		protected virtual void DestroySubMeshObjects()
		{
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0001DAAD File Offset: 0x0001BCAD
		public virtual void ClearMesh()
		{
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0001DAAF File Offset: 0x0001BCAF
		public virtual void ClearMesh(bool uploadGeometry)
		{
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0001DAB4 File Offset: 0x0001BCB4
		public virtual string GetParsedText()
		{
			if (this.m_textInfo == null)
			{
				return string.Empty;
			}
			int characterCount = this.m_textInfo.characterCount;
			char[] array = new char[characterCount];
			int num = 0;
			while (num < characterCount && num < this.m_textInfo.characterInfo.Length)
			{
				array[num] = this.m_textInfo.characterInfo[num].character;
				num++;
			}
			return new string(array);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0001DB1D File Offset: 0x0001BD1D
		internal bool IsSelfOrLinkedAncestor(TMP_Text targetTextComponent)
		{
			return targetTextComponent == null || (this.parentLinkedComponent != null && this.parentLinkedComponent.IsSelfOrLinkedAncestor(targetTextComponent)) || base.GetInstanceID() == targetTextComponent.GetInstanceID();
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0001DB5C File Offset: 0x0001BD5C
		internal void ReleaseLinkedTextComponent(TMP_Text targetTextComponent)
		{
			if (targetTextComponent == null)
			{
				return;
			}
			TMP_Text linkedTextComponent = targetTextComponent.linkedTextComponent;
			if (linkedTextComponent != null)
			{
				this.ReleaseLinkedTextComponent(linkedTextComponent);
			}
			targetTextComponent.text = string.Empty;
			targetTextComponent.firstVisibleCharacter = 0;
			targetTextComponent.linkedTextComponent = null;
			targetTextComponent.parentLinkedComponent = null;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0001DBAA File Offset: 0x0001BDAA
		protected void DoMissingGlyphCallback(int unicode, int stringIndex, TMP_FontAsset fontAsset)
		{
			TMP_Text.MissingCharacterEventCallback onMissingCharacter = TMP_Text.OnMissingCharacter;
			if (onMissingCharacter == null)
			{
				return;
			}
			onMissingCharacter(unicode, stringIndex, this.m_text, fontAsset, this);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0001DBC8 File Offset: 0x0001BDC8
		protected Vector2 PackUV(float x, float y, float scale)
		{
			Vector2 vector;
			vector.x = (float)((int)(x * 511f));
			vector.y = (float)((int)(y * 511f));
			vector.x = vector.x * 4096f + vector.y;
			vector.y = scale;
			return vector;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0001DC18 File Offset: 0x0001BE18
		protected float PackUV(float x, float y)
		{
			float num = (float)((double)((int)(x * 511f)));
			double num2 = (double)((int)(y * 511f));
			return (float)((double)num * 4096.0 + num2);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0001DC45 File Offset: 0x0001BE45
		internal virtual void InternalUpdate()
		{
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0001DC48 File Offset: 0x0001BE48
		protected uint HexToInt(char hex)
		{
			switch (hex)
			{
			case '0':
				return 0U;
			case '1':
				return 1U;
			case '2':
				return 2U;
			case '3':
				return 3U;
			case '4':
				return 4U;
			case '5':
				return 5U;
			case '6':
				return 6U;
			case '7':
				return 7U;
			case '8':
				return 8U;
			case '9':
				return 9U;
			case ':':
			case ';':
			case '<':
			case '=':
			case '>':
			case '?':
			case '@':
				break;
			case 'A':
				return 10U;
			case 'B':
				return 11U;
			case 'C':
				return 12U;
			case 'D':
				return 13U;
			case 'E':
				return 14U;
			case 'F':
				return 15U;
			default:
				switch (hex)
				{
				case 'a':
					return 10U;
				case 'b':
					return 11U;
				case 'c':
					return 12U;
				case 'd':
					return 13U;
				case 'e':
					return 14U;
				case 'f':
					return 15U;
				}
				break;
			}
			return 15U;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0001DD18 File Offset: 0x0001BF18
		private bool IsValidUTF16(TMP_Text.TextBackingContainer text, int index)
		{
			for (int i = 0; i < 4; i++)
			{
				uint num = text[index + i];
				if ((num < 48U || num > 57U) && (num < 97U || num > 102U) && (num < 65U || num > 70U))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001DD5D File Offset: 0x0001BF5D
		private uint GetUTF16(uint[] text, int i)
		{
			return 0U + (this.HexToInt((char)text[i]) << 12) + (this.HexToInt((char)text[i + 1]) << 8) + (this.HexToInt((char)text[i + 2]) << 4) + this.HexToInt((char)text[i + 3]);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001DD9C File Offset: 0x0001BF9C
		private uint GetUTF16(TMP_Text.TextBackingContainer text, int i)
		{
			return 0U + (this.HexToInt((char)text[i]) << 12) + (this.HexToInt((char)text[i + 1]) << 8) + (this.HexToInt((char)text[i + 2]) << 4) + this.HexToInt((char)text[i + 3]);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001DDF8 File Offset: 0x0001BFF8
		private bool IsValidUTF32(TMP_Text.TextBackingContainer text, int index)
		{
			for (int i = 0; i < 8; i++)
			{
				uint num = text[index + i];
				if ((num < 48U || num > 57U) && (num < 97U || num > 102U) && (num < 65U || num > 70U))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001DE40 File Offset: 0x0001C040
		private uint GetUTF32(uint[] text, int i)
		{
			return 0U + (this.HexToInt((char)text[i]) << 28) + (this.HexToInt((char)text[i + 1]) << 24) + (this.HexToInt((char)text[i + 2]) << 20) + (this.HexToInt((char)text[i + 3]) << 16) + (this.HexToInt((char)text[i + 4]) << 12) + (this.HexToInt((char)text[i + 5]) << 8) + (this.HexToInt((char)text[i + 6]) << 4) + this.HexToInt((char)text[i + 7]);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001DEC8 File Offset: 0x0001C0C8
		private uint GetUTF32(TMP_Text.TextBackingContainer text, int i)
		{
			return 0U + (this.HexToInt((char)text[i]) << 28) + (this.HexToInt((char)text[i + 1]) << 24) + (this.HexToInt((char)text[i + 2]) << 20) + (this.HexToInt((char)text[i + 3]) << 16) + (this.HexToInt((char)text[i + 4]) << 12) + (this.HexToInt((char)text[i + 5]) << 8) + (this.HexToInt((char)text[i + 6]) << 4) + this.HexToInt((char)text[i + 7]);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001DF78 File Offset: 0x0001C178
		protected Color32 HexCharsToColor(char[] hexChars, int tagCount)
		{
			if (tagCount == 4)
			{
				byte b = (byte)(this.HexToInt(hexChars[1]) * 16U + this.HexToInt(hexChars[1]));
				byte b2 = (byte)(this.HexToInt(hexChars[2]) * 16U + this.HexToInt(hexChars[2]));
				byte b3 = (byte)(this.HexToInt(hexChars[3]) * 16U + this.HexToInt(hexChars[3]));
				return new Color32(b, b2, b3, byte.MaxValue);
			}
			if (tagCount == 5)
			{
				byte b4 = (byte)(this.HexToInt(hexChars[1]) * 16U + this.HexToInt(hexChars[1]));
				byte b5 = (byte)(this.HexToInt(hexChars[2]) * 16U + this.HexToInt(hexChars[2]));
				byte b6 = (byte)(this.HexToInt(hexChars[3]) * 16U + this.HexToInt(hexChars[3]));
				byte b7 = (byte)(this.HexToInt(hexChars[4]) * 16U + this.HexToInt(hexChars[4]));
				return new Color32(b4, b5, b6, b7);
			}
			if (tagCount == 7)
			{
				byte b8 = (byte)(this.HexToInt(hexChars[1]) * 16U + this.HexToInt(hexChars[2]));
				byte b9 = (byte)(this.HexToInt(hexChars[3]) * 16U + this.HexToInt(hexChars[4]));
				byte b10 = (byte)(this.HexToInt(hexChars[5]) * 16U + this.HexToInt(hexChars[6]));
				return new Color32(b8, b9, b10, byte.MaxValue);
			}
			if (tagCount == 9)
			{
				byte b11 = (byte)(this.HexToInt(hexChars[1]) * 16U + this.HexToInt(hexChars[2]));
				byte b12 = (byte)(this.HexToInt(hexChars[3]) * 16U + this.HexToInt(hexChars[4]));
				byte b13 = (byte)(this.HexToInt(hexChars[5]) * 16U + this.HexToInt(hexChars[6]));
				byte b14 = (byte)(this.HexToInt(hexChars[7]) * 16U + this.HexToInt(hexChars[8]));
				return new Color32(b11, b12, b13, b14);
			}
			if (tagCount == 10)
			{
				byte b15 = (byte)(this.HexToInt(hexChars[7]) * 16U + this.HexToInt(hexChars[7]));
				byte b16 = (byte)(this.HexToInt(hexChars[8]) * 16U + this.HexToInt(hexChars[8]));
				byte b17 = (byte)(this.HexToInt(hexChars[9]) * 16U + this.HexToInt(hexChars[9]));
				return new Color32(b15, b16, b17, byte.MaxValue);
			}
			if (tagCount == 11)
			{
				byte b18 = (byte)(this.HexToInt(hexChars[7]) * 16U + this.HexToInt(hexChars[7]));
				byte b19 = (byte)(this.HexToInt(hexChars[8]) * 16U + this.HexToInt(hexChars[8]));
				byte b20 = (byte)(this.HexToInt(hexChars[9]) * 16U + this.HexToInt(hexChars[9]));
				byte b21 = (byte)(this.HexToInt(hexChars[10]) * 16U + this.HexToInt(hexChars[10]));
				return new Color32(b18, b19, b20, b21);
			}
			if (tagCount == 13)
			{
				byte b22 = (byte)(this.HexToInt(hexChars[7]) * 16U + this.HexToInt(hexChars[8]));
				byte b23 = (byte)(this.HexToInt(hexChars[9]) * 16U + this.HexToInt(hexChars[10]));
				byte b24 = (byte)(this.HexToInt(hexChars[11]) * 16U + this.HexToInt(hexChars[12]));
				return new Color32(b22, b23, b24, byte.MaxValue);
			}
			if (tagCount == 15)
			{
				byte b25 = (byte)(this.HexToInt(hexChars[7]) * 16U + this.HexToInt(hexChars[8]));
				byte b26 = (byte)(this.HexToInt(hexChars[9]) * 16U + this.HexToInt(hexChars[10]));
				byte b27 = (byte)(this.HexToInt(hexChars[11]) * 16U + this.HexToInt(hexChars[12]));
				byte b28 = (byte)(this.HexToInt(hexChars[13]) * 16U + this.HexToInt(hexChars[14]));
				return new Color32(b25, b26, b27, b28);
			}
			return new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001E2E4 File Offset: 0x0001C4E4
		protected Color32 HexCharsToColor(char[] hexChars, int startIndex, int length)
		{
			if (length == 7)
			{
				byte b = (byte)(this.HexToInt(hexChars[startIndex + 1]) * 16U + this.HexToInt(hexChars[startIndex + 2]));
				byte b2 = (byte)(this.HexToInt(hexChars[startIndex + 3]) * 16U + this.HexToInt(hexChars[startIndex + 4]));
				byte b3 = (byte)(this.HexToInt(hexChars[startIndex + 5]) * 16U + this.HexToInt(hexChars[startIndex + 6]));
				return new Color32(b, b2, b3, byte.MaxValue);
			}
			if (length == 9)
			{
				byte b4 = (byte)(this.HexToInt(hexChars[startIndex + 1]) * 16U + this.HexToInt(hexChars[startIndex + 2]));
				byte b5 = (byte)(this.HexToInt(hexChars[startIndex + 3]) * 16U + this.HexToInt(hexChars[startIndex + 4]));
				byte b6 = (byte)(this.HexToInt(hexChars[startIndex + 5]) * 16U + this.HexToInt(hexChars[startIndex + 6]));
				byte b7 = (byte)(this.HexToInt(hexChars[startIndex + 7]) * 16U + this.HexToInt(hexChars[startIndex + 8]));
				return new Color32(b4, b5, b6, b7);
			}
			return TMP_Text.s_colorWhite;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001E3DC File Offset: 0x0001C5DC
		private int GetAttributeParameters(char[] chars, int startIndex, int length, ref float[] parameters)
		{
			int i = startIndex;
			int num = 0;
			while (i < startIndex + length)
			{
				parameters[num] = this.ConvertToFloat(chars, startIndex, length, out i);
				length -= i - startIndex + 1;
				startIndex = i + 1;
				num++;
			}
			return num;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001E418 File Offset: 0x0001C618
		protected float ConvertToFloat(char[] chars, int startIndex, int length)
		{
			int num;
			return this.ConvertToFloat(chars, startIndex, length, out num);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001E430 File Offset: 0x0001C630
		protected float ConvertToFloat(char[] chars, int startIndex, int length, out int lastIndex)
		{
			if (startIndex == 0)
			{
				lastIndex = 0;
				return -32768f;
			}
			int num = startIndex + length;
			bool flag = true;
			float num2 = 0f;
			int num3 = 1;
			if (chars[startIndex] == '+')
			{
				num3 = 1;
				startIndex++;
			}
			else if (chars[startIndex] == '-')
			{
				num3 = -1;
				startIndex++;
			}
			float num4 = 0f;
			for (int i = startIndex; i < num; i++)
			{
				uint num5 = (uint)chars[i];
				if ((num5 >= 48U && num5 <= 57U) || num5 == 46U)
				{
					if (num5 == 46U)
					{
						flag = false;
						num2 = 0.1f;
					}
					else if (flag)
					{
						num4 = num4 * 10f + (float)((ulong)(num5 - 48U) * (ulong)((long)num3));
					}
					else
					{
						num4 += (num5 - 48U) * num2 * (float)num3;
						num2 *= 0.1f;
					}
				}
				else if (num5 == 44U)
				{
					if (i + 1 < num && chars[i + 1] == ' ')
					{
						lastIndex = i + 1;
					}
					else
					{
						lastIndex = i;
					}
					if (num4 > 32767f)
					{
						return -32768f;
					}
					return num4;
				}
			}
			lastIndex = num;
			if (num4 > 32767f)
			{
				return -32768f;
			}
			return num4;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001E53C File Offset: 0x0001C73C
		private void ClearMarkupTagAttributes()
		{
			int num = TMP_Text.m_xmlAttribute.Length;
			for (int i = 0; i < num; i++)
			{
				TMP_Text.m_xmlAttribute[i] = default(RichTextTagAttribute);
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001E570 File Offset: 0x0001C770
		internal bool ValidateHtmlTag(TMP_Text.TextProcessingElement[] chars, int startIndex, out int endIndex)
		{
			int num = 0;
			byte b = 0;
			int num2 = 0;
			this.ClearMarkupTagAttributes();
			TagValueType tagValueType = TagValueType.None;
			TagUnitType tagUnitType = TagUnitType.Pixels;
			endIndex = startIndex;
			bool flag = false;
			bool flag2 = false;
			int num3 = startIndex;
			while (num3 < chars.Length && chars[num3].unicode != 0U && num < TMP_Text.m_htmlTag.Length && chars[num3].unicode != 60U)
			{
				uint unicode = chars[num3].unicode;
				if (unicode == 62U)
				{
					flag2 = true;
					endIndex = num3;
					TMP_Text.m_htmlTag[num] = '\0';
					break;
				}
				TMP_Text.m_htmlTag[num] = (char)unicode;
				num++;
				if (b == 1)
				{
					if (tagValueType == TagValueType.None)
					{
						if (unicode == 43U || unicode == 45U || unicode == 46U || (unicode >= 48U && unicode <= 57U))
						{
							tagUnitType = TagUnitType.Pixels;
							tagValueType = (TMP_Text.m_xmlAttribute[num2].valueType = TagValueType.NumericalValue);
							TMP_Text.m_xmlAttribute[num2].valueStartIndex = num - 1;
							RichTextTagAttribute[] xmlAttribute = TMP_Text.m_xmlAttribute;
							int num4 = num2;
							xmlAttribute[num4].valueLength = xmlAttribute[num4].valueLength + 1;
						}
						else if (unicode == 35U)
						{
							tagUnitType = TagUnitType.Pixels;
							tagValueType = (TMP_Text.m_xmlAttribute[num2].valueType = TagValueType.ColorValue);
							TMP_Text.m_xmlAttribute[num2].valueStartIndex = num - 1;
							RichTextTagAttribute[] xmlAttribute2 = TMP_Text.m_xmlAttribute;
							int num5 = num2;
							xmlAttribute2[num5].valueLength = xmlAttribute2[num5].valueLength + 1;
						}
						else if (unicode == 34U)
						{
							tagUnitType = TagUnitType.Pixels;
							tagValueType = (TMP_Text.m_xmlAttribute[num2].valueType = TagValueType.StringValue);
							TMP_Text.m_xmlAttribute[num2].valueStartIndex = num;
						}
						else
						{
							tagUnitType = TagUnitType.Pixels;
							tagValueType = (TMP_Text.m_xmlAttribute[num2].valueType = TagValueType.StringValue);
							TMP_Text.m_xmlAttribute[num2].valueStartIndex = num - 1;
							TMP_Text.m_xmlAttribute[num2].valueHashCode = ((TMP_Text.m_xmlAttribute[num2].valueHashCode << 5) + TMP_Text.m_xmlAttribute[num2].valueHashCode) ^ (int)TMP_TextUtilities.ToUpperFast((char)unicode);
							RichTextTagAttribute[] xmlAttribute3 = TMP_Text.m_xmlAttribute;
							int num6 = num2;
							xmlAttribute3[num6].valueLength = xmlAttribute3[num6].valueLength + 1;
						}
					}
					else if (tagValueType == TagValueType.NumericalValue)
					{
						if (unicode == 112U || unicode == 101U || unicode == 37U || unicode == 32U)
						{
							b = 2;
							tagValueType = TagValueType.None;
							if (unicode != 37U)
							{
								if (unicode == 101U)
								{
									tagUnitType = (TMP_Text.m_xmlAttribute[num2].unitType = TagUnitType.FontUnits);
								}
								else
								{
									tagUnitType = (TMP_Text.m_xmlAttribute[num2].unitType = TagUnitType.Pixels);
								}
							}
							else
							{
								tagUnitType = (TMP_Text.m_xmlAttribute[num2].unitType = TagUnitType.Percentage);
							}
							num2++;
							TMP_Text.m_xmlAttribute[num2].nameHashCode = 0;
							TMP_Text.m_xmlAttribute[num2].valueHashCode = 0;
							TMP_Text.m_xmlAttribute[num2].valueType = TagValueType.None;
							TMP_Text.m_xmlAttribute[num2].unitType = TagUnitType.Pixels;
							TMP_Text.m_xmlAttribute[num2].valueStartIndex = 0;
							TMP_Text.m_xmlAttribute[num2].valueLength = 0;
						}
						else
						{
							RichTextTagAttribute[] xmlAttribute4 = TMP_Text.m_xmlAttribute;
							int num7 = num2;
							xmlAttribute4[num7].valueLength = xmlAttribute4[num7].valueLength + 1;
						}
					}
					else if (tagValueType == TagValueType.ColorValue)
					{
						if (unicode != 32U)
						{
							RichTextTagAttribute[] xmlAttribute5 = TMP_Text.m_xmlAttribute;
							int num8 = num2;
							xmlAttribute5[num8].valueLength = xmlAttribute5[num8].valueLength + 1;
						}
						else
						{
							b = 2;
							tagValueType = TagValueType.None;
							tagUnitType = TagUnitType.Pixels;
							num2++;
							TMP_Text.m_xmlAttribute[num2].nameHashCode = 0;
							TMP_Text.m_xmlAttribute[num2].valueType = TagValueType.None;
							TMP_Text.m_xmlAttribute[num2].unitType = TagUnitType.Pixels;
							TMP_Text.m_xmlAttribute[num2].valueHashCode = 0;
							TMP_Text.m_xmlAttribute[num2].valueStartIndex = 0;
							TMP_Text.m_xmlAttribute[num2].valueLength = 0;
						}
					}
					else if (tagValueType == TagValueType.StringValue)
					{
						if (unicode != 34U)
						{
							TMP_Text.m_xmlAttribute[num2].valueHashCode = ((TMP_Text.m_xmlAttribute[num2].valueHashCode << 5) + TMP_Text.m_xmlAttribute[num2].valueHashCode) ^ (int)TMP_TextUtilities.ToUpperFast((char)unicode);
							RichTextTagAttribute[] xmlAttribute6 = TMP_Text.m_xmlAttribute;
							int num9 = num2;
							xmlAttribute6[num9].valueLength = xmlAttribute6[num9].valueLength + 1;
						}
						else
						{
							b = 2;
							tagValueType = TagValueType.None;
							tagUnitType = TagUnitType.Pixels;
							num2++;
							TMP_Text.m_xmlAttribute[num2].nameHashCode = 0;
							TMP_Text.m_xmlAttribute[num2].valueType = TagValueType.None;
							TMP_Text.m_xmlAttribute[num2].unitType = TagUnitType.Pixels;
							TMP_Text.m_xmlAttribute[num2].valueHashCode = 0;
							TMP_Text.m_xmlAttribute[num2].valueStartIndex = 0;
							TMP_Text.m_xmlAttribute[num2].valueLength = 0;
						}
					}
				}
				if (unicode == 61U)
				{
					b = 1;
				}
				if (b == 0 && unicode == 32U)
				{
					if (flag)
					{
						return false;
					}
					flag = true;
					b = 2;
					tagValueType = TagValueType.None;
					tagUnitType = TagUnitType.Pixels;
					num2++;
					TMP_Text.m_xmlAttribute[num2].nameHashCode = 0;
					TMP_Text.m_xmlAttribute[num2].valueType = TagValueType.None;
					TMP_Text.m_xmlAttribute[num2].unitType = TagUnitType.Pixels;
					TMP_Text.m_xmlAttribute[num2].valueHashCode = 0;
					TMP_Text.m_xmlAttribute[num2].valueStartIndex = 0;
					TMP_Text.m_xmlAttribute[num2].valueLength = 0;
				}
				if (b == 0)
				{
					TMP_Text.m_xmlAttribute[num2].nameHashCode = ((TMP_Text.m_xmlAttribute[num2].nameHashCode << 5) + TMP_Text.m_xmlAttribute[num2].nameHashCode) ^ (int)TMP_TextUtilities.ToUpperFast((char)unicode);
				}
				if (b == 2 && unicode == 32U)
				{
					b = 0;
				}
				num3++;
			}
			if (!flag2)
			{
				return false;
			}
			if (this.tag_NoParsing && TMP_Text.m_xmlAttribute[0].nameHashCode != -294095813)
			{
				return false;
			}
			if (TMP_Text.m_xmlAttribute[0].nameHashCode == -294095813)
			{
				this.tag_NoParsing = false;
				return true;
			}
			if (TMP_Text.m_htmlTag[0] == '#' && num == 4)
			{
				this.m_htmlColor = this.HexCharsToColor(TMP_Text.m_htmlTag, num);
				this.m_colorStack.Add(this.m_htmlColor);
				return true;
			}
			if (TMP_Text.m_htmlTag[0] == '#' && num == 5)
			{
				this.m_htmlColor = this.HexCharsToColor(TMP_Text.m_htmlTag, num);
				this.m_colorStack.Add(this.m_htmlColor);
				return true;
			}
			if (TMP_Text.m_htmlTag[0] == '#' && num == 7)
			{
				this.m_htmlColor = this.HexCharsToColor(TMP_Text.m_htmlTag, num);
				this.m_colorStack.Add(this.m_htmlColor);
				return true;
			}
			if (TMP_Text.m_htmlTag[0] == '#' && num == 9)
			{
				this.m_htmlColor = this.HexCharsToColor(TMP_Text.m_htmlTag, num);
				this.m_colorStack.Add(this.m_htmlColor);
				return true;
			}
			MarkupTag nameHashCode = (MarkupTag)TMP_Text.m_xmlAttribute[0].nameHashCode;
			if (nameHashCode <= MarkupTag.SLASH_STRIKETHROUGH)
			{
				if (nameHashCode <= MarkupTag.LINE_INDENT)
				{
					if (nameHashCode <= MarkupTag.SLASH_INDENT)
					{
						if (nameHashCode <= MarkupTag.SLASH_MARGIN)
						{
							if (nameHashCode <= MarkupTag.FONT_WEIGHT)
							{
								if (nameHashCode == MarkupTag.GRADIENT)
								{
									int valueHashCode = TMP_Text.m_xmlAttribute[0].valueHashCode;
									TMP_ColorGradient tmp_ColorGradient;
									if (MaterialReferenceManager.TryGetColorGradientPreset(valueHashCode, out tmp_ColorGradient))
									{
										this.m_colorGradientPreset = tmp_ColorGradient;
									}
									else
									{
										if (tmp_ColorGradient == null)
										{
											tmp_ColorGradient = Resources.Load<TMP_ColorGradient>(TMP_Settings.defaultColorGradientPresetsPath + new string(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength));
										}
										if (tmp_ColorGradient == null)
										{
											return false;
										}
										MaterialReferenceManager.AddColorGradientPreset(valueHashCode, tmp_ColorGradient);
										this.m_colorGradientPreset = tmp_ColorGradient;
									}
									this.m_colorGradientPresetIsTinted = false;
									int num10 = 1;
									while (num10 < TMP_Text.m_xmlAttribute.Length && TMP_Text.m_xmlAttribute[num10].nameHashCode != 0)
									{
										if (TMP_Text.m_xmlAttribute[num10].nameHashCode == 2960519)
										{
											this.m_colorGradientPresetIsTinted = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[num10].valueStartIndex, TMP_Text.m_xmlAttribute[num10].valueLength) != 0f;
										}
										num10++;
									}
									this.m_colorGradientStack.Add(this.m_colorGradientPreset);
									return true;
								}
								if (nameHashCode != MarkupTag.FONT_WEIGHT)
								{
									return false;
								}
								float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
								if (num11 == -32768f)
								{
									return false;
								}
								int num12 = (int)num11;
								if (num12 <= 400)
								{
									if (num12 <= 200)
									{
										if (num12 != 100)
										{
											if (num12 == 200)
											{
												this.m_FontWeightInternal = FontWeight.ExtraLight;
											}
										}
										else
										{
											this.m_FontWeightInternal = FontWeight.Thin;
										}
									}
									else if (num12 != 300)
									{
										if (num12 == 400)
										{
											this.m_FontWeightInternal = FontWeight.Regular;
										}
									}
									else
									{
										this.m_FontWeightInternal = FontWeight.Light;
									}
								}
								else if (num12 <= 600)
								{
									if (num12 != 500)
									{
										if (num12 == 600)
										{
											this.m_FontWeightInternal = FontWeight.SemiBold;
										}
									}
									else
									{
										this.m_FontWeightInternal = FontWeight.Medium;
									}
								}
								else if (num12 != 700)
								{
									if (num12 != 800)
									{
										if (num12 == 900)
										{
											this.m_FontWeightInternal = FontWeight.Black;
										}
									}
									else
									{
										this.m_FontWeightInternal = FontWeight.Heavy;
									}
								}
								else
								{
									this.m_FontWeightInternal = FontWeight.Bold;
								}
								this.m_FontWeightStack.Add(this.m_FontWeightInternal);
								return true;
							}
							else
							{
								if (nameHashCode == MarkupTag.SLASH_GRADIENT)
								{
									this.m_colorGradientPreset = this.m_colorGradientStack.Remove();
									return true;
								}
								if (nameHashCode == MarkupTag.ACTION)
								{
									int valueHashCode2 = TMP_Text.m_xmlAttribute[0].valueHashCode;
									if (this.m_isTextLayoutPhase)
									{
										this.m_actionStack.Add(valueHashCode2);
										global::UnityEngine.Debug.Log("Action ID: [" + valueHashCode2.ToString() + "] First character index: " + this.m_characterCount.ToString());
									}
									return true;
								}
								if (nameHashCode != MarkupTag.SLASH_MARGIN)
								{
									return false;
								}
								this.m_marginLeft = 0f;
								this.m_marginRight = 0f;
								return true;
							}
						}
						else if (nameHashCode <= MarkupTag.CHARACTER_SPACE)
						{
							if (nameHashCode == MarkupTag.SLASH_MONOSPACE)
							{
								this.m_monoSpacing = 0f;
								this.m_duoSpace = false;
								return true;
							}
							if (nameHashCode != MarkupTag.CHARACTER_SPACE)
							{
								return false;
							}
							float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
							if (num11 == -32768f)
							{
								return false;
							}
							switch (tagUnitType)
							{
							case TagUnitType.Pixels:
								this.m_cSpacing = num11 * (this.m_isOrthographic ? 1f : 0.1f);
								break;
							case TagUnitType.FontUnits:
								this.m_cSpacing = num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
								break;
							case TagUnitType.Percentage:
								return false;
							}
							return true;
						}
						else if (nameHashCode != MarkupTag.INDENT)
						{
							if (nameHashCode == MarkupTag.LOWERCASE)
							{
								this.m_FontStyleInternal |= FontStyles.LowerCase;
								this.m_fontStyleStack.Add(FontStyles.LowerCase);
								return true;
							}
							if (nameHashCode != MarkupTag.SLASH_INDENT)
							{
								return false;
							}
							this.tag_Indent = this.m_indentStack.Remove();
							return true;
						}
						else
						{
							float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
							if (num11 == -32768f)
							{
								return false;
							}
							switch (tagUnitType)
							{
							case TagUnitType.Pixels:
								this.tag_Indent = num11 * (this.m_isOrthographic ? 1f : 0.1f);
								break;
							case TagUnitType.FontUnits:
								this.tag_Indent = num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
								break;
							case TagUnitType.Percentage:
								this.tag_Indent = this.m_marginWidth * num11 / 100f;
								break;
							}
							this.m_indentStack.Add(this.tag_Indent);
							this.m_xAdvance = this.tag_Indent;
							return true;
						}
					}
					else if (nameHashCode <= MarkupTag.SLASH_ACTION)
					{
						if (nameHashCode <= MarkupTag.SLASH_CHARACTER_SPACE)
						{
							if (nameHashCode == MarkupTag.SLASH_LOWERCASE)
							{
								if ((this.m_fontStyle & FontStyles.LowerCase) != FontStyles.LowerCase && this.m_fontStyleStack.Remove(FontStyles.LowerCase) == 0)
								{
									this.m_FontStyleInternal &= ~FontStyles.LowerCase;
								}
								return true;
							}
							if (nameHashCode != MarkupTag.SLASH_CHARACTER_SPACE)
							{
								return false;
							}
							if (!this.m_isTextLayoutPhase)
							{
								return true;
							}
							if (this.m_characterCount > 0)
							{
								this.m_xAdvance -= this.m_cSpacing;
								this.m_textInfo.characterInfo[this.m_characterCount - 1].xAdvance = this.m_xAdvance;
							}
							this.m_cSpacing = 0f;
							return true;
						}
						else if (nameHashCode != MarkupTag.MARGIN)
						{
							if (nameHashCode != MarkupTag.MONOSPACE)
							{
								if (nameHashCode != MarkupTag.SLASH_ACTION)
								{
									return false;
								}
								if (this.m_isTextLayoutPhase)
								{
									global::UnityEngine.Debug.Log("Action ID: [" + this.m_actionStack.CurrentItem().ToString() + "] Last character index: " + (this.m_characterCount - 1).ToString());
								}
								this.m_actionStack.Remove();
								return true;
							}
							else
							{
								float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
								if (num11 == -32768f)
								{
									return false;
								}
								switch (TMP_Text.m_xmlAttribute[0].unitType)
								{
								case TagUnitType.Pixels:
									this.m_monoSpacing = num11 * (this.m_isOrthographic ? 1f : 0.1f);
									break;
								case TagUnitType.FontUnits:
									this.m_monoSpacing = num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
									break;
								case TagUnitType.Percentage:
									return false;
								}
								if (TMP_Text.m_xmlAttribute[1].nameHashCode == 582810522)
								{
									this.m_duoSpace = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[1].valueStartIndex, TMP_Text.m_xmlAttribute[1].valueLength) != 0f;
								}
								return true;
							}
						}
						else
						{
							TagValueType valueType = TMP_Text.m_xmlAttribute[0].valueType;
							float num11;
							if (valueType == TagValueType.None)
							{
								int num13 = 1;
								while (num13 < TMP_Text.m_xmlAttribute.Length && TMP_Text.m_xmlAttribute[num13].nameHashCode != 0)
								{
									MarkupTag markupTag = (MarkupTag)TMP_Text.m_xmlAttribute[num13].nameHashCode;
									if (markupTag != MarkupTag.LEFT)
									{
										if (markupTag == MarkupTag.RIGHT)
										{
											num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[num13].valueStartIndex, TMP_Text.m_xmlAttribute[num13].valueLength);
											if (num11 == -32768f)
											{
												return false;
											}
											switch (TMP_Text.m_xmlAttribute[num13].unitType)
											{
											case TagUnitType.Pixels:
												this.m_marginRight = num11 * (this.m_isOrthographic ? 1f : 0.1f);
												break;
											case TagUnitType.FontUnits:
												this.m_marginRight = num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
												break;
											case TagUnitType.Percentage:
												this.m_marginRight = (this.m_marginWidth - ((this.m_width != -1f) ? this.m_width : 0f)) * num11 / 100f;
												break;
											}
											this.m_marginRight = ((this.m_marginRight >= 0f) ? this.m_marginRight : 0f);
										}
									}
									else
									{
										num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[num13].valueStartIndex, TMP_Text.m_xmlAttribute[num13].valueLength);
										if (num11 == -32768f)
										{
											return false;
										}
										switch (TMP_Text.m_xmlAttribute[num13].unitType)
										{
										case TagUnitType.Pixels:
											this.m_marginLeft = num11 * (this.m_isOrthographic ? 1f : 0.1f);
											break;
										case TagUnitType.FontUnits:
											this.m_marginLeft = num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
											break;
										case TagUnitType.Percentage:
											this.m_marginLeft = (this.m_marginWidth - ((this.m_width != -1f) ? this.m_width : 0f)) * num11 / 100f;
											break;
										}
										this.m_marginLeft = ((this.m_marginLeft >= 0f) ? this.m_marginLeft : 0f);
									}
									num13++;
								}
								return true;
							}
							if (valueType != TagValueType.NumericalValue)
							{
								return false;
							}
							num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
							if (num11 == -32768f)
							{
								return false;
							}
							switch (tagUnitType)
							{
							case TagUnitType.Pixels:
								this.m_marginLeft = num11 * (this.m_isOrthographic ? 1f : 0.1f);
								break;
							case TagUnitType.FontUnits:
								this.m_marginLeft = num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
								break;
							case TagUnitType.Percentage:
								this.m_marginLeft = (this.m_marginWidth - ((this.m_width != -1f) ? this.m_width : 0f)) * num11 / 100f;
								break;
							}
							this.m_marginLeft = ((this.m_marginLeft >= 0f) ? this.m_marginLeft : 0f);
							this.m_marginRight = this.m_marginLeft;
							return true;
						}
					}
					else if (nameHashCode <= MarkupTag.ROTATE)
					{
						if (nameHashCode == MarkupTag.SLASH_MATERIAL)
						{
							MaterialReference materialReference = TMP_Text.m_materialReferenceStack.Remove();
							this.m_currentMaterial = materialReference.material;
							this.m_currentMaterialIndex = materialReference.index;
							return true;
						}
						if (nameHashCode != MarkupTag.ROTATE)
						{
							return false;
						}
						float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
						if (num11 == -32768f)
						{
							return false;
						}
						this.m_FXRotation = Quaternion.Euler(0f, 0f, num11);
						return true;
					}
					else if (nameHashCode != MarkupTag.SPRITE)
					{
						if (nameHashCode == MarkupTag.SLASH_TABLE)
						{
							return false;
						}
						if (nameHashCode != MarkupTag.LINE_INDENT)
						{
							return false;
						}
						float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
						if (num11 == -32768f)
						{
							return false;
						}
						switch (tagUnitType)
						{
						case TagUnitType.Pixels:
							this.tag_LineIndent = num11 * (this.m_isOrthographic ? 1f : 0.1f);
							break;
						case TagUnitType.FontUnits:
							this.tag_LineIndent = num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
							break;
						case TagUnitType.Percentage:
							this.tag_LineIndent = this.m_marginWidth * num11 / 100f;
							break;
						}
						this.m_xAdvance += this.tag_LineIndent;
						return true;
					}
					else
					{
						int valueHashCode3 = TMP_Text.m_xmlAttribute[0].valueHashCode;
						this.m_spriteIndex = -1;
						TMP_SpriteAsset tmp_SpriteAsset;
						if (TMP_Text.m_xmlAttribute[0].valueType == TagValueType.None || TMP_Text.m_xmlAttribute[0].valueType == TagValueType.NumericalValue)
						{
							if (this.m_spriteAsset != null)
							{
								this.m_currentSpriteAsset = this.m_spriteAsset;
							}
							else if (this.m_defaultSpriteAsset != null)
							{
								this.m_currentSpriteAsset = this.m_defaultSpriteAsset;
							}
							else if (this.m_defaultSpriteAsset == null)
							{
								if (TMP_Settings.defaultSpriteAsset != null)
								{
									this.m_defaultSpriteAsset = TMP_Settings.defaultSpriteAsset;
								}
								else
								{
									this.m_defaultSpriteAsset = Resources.Load<TMP_SpriteAsset>("Sprite Assets/Default Sprite Asset");
								}
								this.m_currentSpriteAsset = this.m_defaultSpriteAsset;
							}
							if (this.m_currentSpriteAsset == null)
							{
								return false;
							}
						}
						else if (MaterialReferenceManager.TryGetSpriteAsset(valueHashCode3, out tmp_SpriteAsset))
						{
							this.m_currentSpriteAsset = tmp_SpriteAsset;
						}
						else
						{
							if (tmp_SpriteAsset == null)
							{
								Func<int, string, TMP_SpriteAsset> onSpriteAssetRequest = TMP_Text.OnSpriteAssetRequest;
								tmp_SpriteAsset = ((onSpriteAssetRequest != null) ? onSpriteAssetRequest(valueHashCode3, new string(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength)) : null);
								if (tmp_SpriteAsset == null)
								{
									tmp_SpriteAsset = Resources.Load<TMP_SpriteAsset>(TMP_Settings.defaultSpriteAssetPath + new string(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength));
								}
							}
							if (tmp_SpriteAsset == null)
							{
								return false;
							}
							MaterialReferenceManager.AddSpriteAsset(valueHashCode3, tmp_SpriteAsset);
							this.m_currentSpriteAsset = tmp_SpriteAsset;
						}
						if (TMP_Text.m_xmlAttribute[0].valueType == TagValueType.NumericalValue)
						{
							int num14 = (int)this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
							if (num14 == -32768)
							{
								return false;
							}
							if (num14 > this.m_currentSpriteAsset.spriteCharacterTable.Count - 1)
							{
								return false;
							}
							this.m_spriteIndex = num14;
						}
						this.m_spriteColor = TMP_Text.s_colorWhite;
						this.m_tintSprite = false;
						int num15 = 0;
						while (num15 < TMP_Text.m_xmlAttribute.Length && TMP_Text.m_xmlAttribute[num15].nameHashCode != 0)
						{
							int nameHashCode2 = TMP_Text.m_xmlAttribute[num15].nameHashCode;
							int num16 = 0;
							MarkupTag markupTag = (MarkupTag)nameHashCode2;
							if (markupTag <= MarkupTag.NAME)
							{
								if (markupTag != MarkupTag.ANIM)
								{
									if (markupTag != MarkupTag.NAME)
									{
										goto IL_2E7E;
									}
									this.m_currentSpriteAsset = TMP_SpriteAsset.SearchForSpriteByHashCode(this.m_currentSpriteAsset, TMP_Text.m_xmlAttribute[num15].valueHashCode, true, out num16);
									if (num16 == -1)
									{
										return false;
									}
									this.m_spriteIndex = num16;
								}
								else
								{
									if (this.GetAttributeParameters(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[num15].valueStartIndex, TMP_Text.m_xmlAttribute[num15].valueLength, ref TMP_Text.m_attributeParameterValues) != 3)
									{
										return false;
									}
									this.m_spriteIndex = (int)TMP_Text.m_attributeParameterValues[0];
									if (this.m_isTextLayoutPhase)
									{
										this.spriteAnimator.DoSpriteAnimation(this.m_characterCount, this.m_currentSpriteAsset, this.m_spriteIndex, (int)TMP_Text.m_attributeParameterValues[1], (int)TMP_Text.m_attributeParameterValues[2]);
									}
								}
							}
							else if (markupTag != MarkupTag.TINT)
							{
								if (markupTag != MarkupTag.COLOR)
								{
									if (markupTag != MarkupTag.INDEX)
									{
										goto IL_2E7E;
									}
									num16 = (int)this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[1].valueStartIndex, TMP_Text.m_xmlAttribute[1].valueLength);
									if (num16 == -32768)
									{
										return false;
									}
									if (num16 > this.m_currentSpriteAsset.spriteCharacterTable.Count - 1)
									{
										return false;
									}
									this.m_spriteIndex = num16;
								}
								else
								{
									this.m_spriteColor = this.HexCharsToColor(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[num15].valueStartIndex, TMP_Text.m_xmlAttribute[num15].valueLength);
								}
							}
							else
							{
								this.m_tintSprite = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[num15].valueStartIndex, TMP_Text.m_xmlAttribute[num15].valueLength) != 0f;
							}
							IL_2E89:
							num15++;
							continue;
							IL_2E7E:
							if (nameHashCode2 != -991527447)
							{
								return false;
							}
							goto IL_2E89;
						}
						if (this.m_spriteIndex == -1)
						{
							return false;
						}
						this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentSpriteAsset.material, this.m_currentSpriteAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
						this.m_textElementType = TMP_TextElementType.Sprite;
						return true;
					}
				}
				else
				{
					if (nameHashCode <= MarkupTag.MARGIN_LEFT)
					{
						if (nameHashCode <= MarkupTag.SLASH_FONT_WEIGHT)
						{
							if (nameHashCode <= MarkupTag.SLASH_ALLCAPS)
							{
								if (nameHashCode != MarkupTag.LINE_HEIGHT)
								{
									if (nameHashCode != MarkupTag.SLASH_ALLCAPS)
									{
										return false;
									}
								}
								else
								{
									float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
									if (num11 == -32768f)
									{
										return false;
									}
									switch (tagUnitType)
									{
									case TagUnitType.Pixels:
										this.m_lineHeight = num11 * (this.m_isOrthographic ? 1f : 0.1f);
										break;
									case TagUnitType.FontUnits:
										this.m_lineHeight = num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
										break;
									case TagUnitType.Percentage:
									{
										float num17 = this.m_currentFontSize / (float)this.m_currentFontAsset.faceInfo.pointSize * this.m_currentFontAsset.faceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
										this.m_lineHeight = this.m_fontAsset.faceInfo.lineHeight * num11 / 100f * num17;
										break;
									}
									}
									return true;
								}
							}
							else
							{
								if (nameHashCode == MarkupTag.SMALLCAPS)
								{
									this.m_FontStyleInternal |= FontStyles.SmallCaps;
									this.m_fontStyleStack.Add(FontStyles.SmallCaps);
									return true;
								}
								if (nameHashCode == MarkupTag.SLASH_ROTATE)
								{
									this.m_FXRotation = Quaternion.identity;
									return true;
								}
								if (nameHashCode != MarkupTag.SLASH_FONT_WEIGHT)
								{
									return false;
								}
								this.m_FontWeightStack.Remove();
								if (this.m_FontStyleInternal == FontStyles.Bold)
								{
									this.m_FontWeightInternal = FontWeight.Bold;
								}
								else
								{
									this.m_FontWeightInternal = this.m_FontWeightStack.Peek();
								}
								return true;
							}
						}
						else if (nameHashCode <= MarkupTag.MARGIN_RIGHT)
						{
							if (nameHashCode != MarkupTag.SLASH_UPPERCASE)
							{
								if (nameHashCode != MarkupTag.MARGIN_RIGHT)
								{
									return false;
								}
								float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
								if (num11 == -32768f)
								{
									return false;
								}
								switch (tagUnitType)
								{
								case TagUnitType.Pixels:
									this.m_marginRight = num11 * (this.m_isOrthographic ? 1f : 0.1f);
									break;
								case TagUnitType.FontUnits:
									this.m_marginRight = num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
									break;
								case TagUnitType.Percentage:
									this.m_marginRight = (this.m_marginWidth - ((this.m_width != -1f) ? this.m_width : 0f)) * num11 / 100f;
									break;
								}
								this.m_marginRight = ((this.m_marginRight >= 0f) ? this.m_marginRight : 0f);
								return true;
							}
						}
						else
						{
							if (nameHashCode == MarkupTag.NO_PARSE)
							{
								this.tag_NoParsing = true;
								return true;
							}
							if (nameHashCode == MarkupTag.UPPERCASE)
							{
								goto IL_2F31;
							}
							if (nameHashCode != MarkupTag.MARGIN_LEFT)
							{
								return false;
							}
							float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
							if (num11 == -32768f)
							{
								return false;
							}
							switch (tagUnitType)
							{
							case TagUnitType.Pixels:
								this.m_marginLeft = num11 * (this.m_isOrthographic ? 1f : 0.1f);
								break;
							case TagUnitType.FontUnits:
								this.m_marginLeft = num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
								break;
							case TagUnitType.Percentage:
								this.m_marginLeft = (this.m_marginWidth - ((this.m_width != -1f) ? this.m_width : 0f)) * num11 / 100f;
								break;
							}
							this.m_marginLeft = ((this.m_marginLeft >= 0f) ? this.m_marginLeft : 0f);
							return true;
						}
						if ((this.m_fontStyle & FontStyles.UpperCase) != FontStyles.UpperCase && this.m_fontStyleStack.Remove(FontStyles.UpperCase) == 0)
						{
							this.m_FontStyleInternal &= ~FontStyles.UpperCase;
						}
						return true;
					}
					if (nameHashCode <= MarkupTag.STRIKETHROUGH)
					{
						if (nameHashCode <= MarkupTag.A)
						{
							if (nameHashCode == MarkupTag.SLASH_VERTICAL_OFFSET)
							{
								this.m_baselineOffset = 0f;
								return true;
							}
							if (nameHashCode != MarkupTag.A)
							{
								return false;
							}
							if (this.m_isTextLayoutPhase && !this.m_isCalculatingPreferredValues && TMP_Text.m_xmlAttribute[1].nameHashCode == 2535353)
							{
								int linkCount = this.m_textInfo.linkCount;
								if (linkCount + 1 > this.m_textInfo.linkInfo.Length)
								{
									TMP_TextInfo.Resize<TMP_LinkInfo>(ref this.m_textInfo.linkInfo, linkCount + 1);
								}
								this.m_textInfo.linkInfo[linkCount].textComponent = this;
								this.m_textInfo.linkInfo[linkCount].hashCode = 2535353;
								this.m_textInfo.linkInfo[linkCount].linkTextfirstCharacterIndex = this.m_characterCount;
								this.m_textInfo.linkInfo[linkCount].SetLinkID(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[1].valueStartIndex, TMP_Text.m_xmlAttribute[1].valueLength);
							}
							return true;
						}
						else
						{
							if (nameHashCode == MarkupTag.BOLD)
							{
								this.m_FontStyleInternal |= FontStyles.Bold;
								this.m_fontStyleStack.Add(FontStyles.Bold);
								this.m_FontWeightInternal = FontWeight.Bold;
								return true;
							}
							if (nameHashCode == MarkupTag.ITALIC)
							{
								this.m_FontStyleInternal |= FontStyles.Italic;
								this.m_fontStyleStack.Add(FontStyles.Italic);
								if (TMP_Text.m_xmlAttribute[1].nameHashCode == 75347905)
								{
									this.m_ItalicAngle = (int)this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[1].valueStartIndex, TMP_Text.m_xmlAttribute[1].valueLength);
									if (this.m_ItalicAngle < -180 || this.m_ItalicAngle > 180)
									{
										return false;
									}
								}
								else
								{
									this.m_ItalicAngle = (int)this.m_currentFontAsset.italicStyle;
								}
								this.m_ItalicAngleStack.Add(this.m_ItalicAngle);
								return true;
							}
							if (nameHashCode != MarkupTag.STRIKETHROUGH)
							{
								return false;
							}
							this.m_FontStyleInternal |= FontStyles.Strikethrough;
							this.m_fontStyleStack.Add(FontStyles.Strikethrough);
							if (TMP_Text.m_xmlAttribute[1].nameHashCode == 81999901)
							{
								this.m_strikethroughColor = this.HexCharsToColor(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[1].valueStartIndex, TMP_Text.m_xmlAttribute[1].valueLength);
								this.m_strikethroughColor.a = ((this.m_htmlColor.a < this.m_strikethroughColor.a) ? this.m_htmlColor.a : this.m_strikethroughColor.a);
							}
							else
							{
								this.m_strikethroughColor = this.m_htmlColor;
							}
							this.m_strikethroughColorStack.Add(this.m_strikethroughColor);
							return true;
						}
					}
					else if (nameHashCode <= MarkupTag.SLASH_BOLD)
					{
						if (nameHashCode == MarkupTag.UNDERLINE)
						{
							this.m_FontStyleInternal |= FontStyles.Underline;
							this.m_fontStyleStack.Add(FontStyles.Underline);
							if (TMP_Text.m_xmlAttribute[1].nameHashCode == 81999901)
							{
								this.m_underlineColor = this.HexCharsToColor(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[1].valueStartIndex, TMP_Text.m_xmlAttribute[1].valueLength);
								this.m_underlineColor.a = ((this.m_htmlColor.a < this.m_underlineColor.a) ? this.m_htmlColor.a : this.m_underlineColor.a);
							}
							else
							{
								this.m_underlineColor = this.m_htmlColor;
							}
							this.m_underlineColorStack.Add(this.m_underlineColor);
							return true;
						}
						if (nameHashCode == MarkupTag.SLASH_ITALIC)
						{
							if ((this.m_fontStyle & FontStyles.Italic) != FontStyles.Italic)
							{
								this.m_ItalicAngle = this.m_ItalicAngleStack.Remove();
								if (this.m_fontStyleStack.Remove(FontStyles.Italic) == 0)
								{
									this.m_FontStyleInternal &= ~FontStyles.Italic;
								}
							}
							return true;
						}
						if (nameHashCode != MarkupTag.SLASH_BOLD)
						{
							return false;
						}
						if ((this.m_fontStyle & FontStyles.Bold) != FontStyles.Bold && this.m_fontStyleStack.Remove(FontStyles.Bold) == 0)
						{
							this.m_FontStyleInternal &= ~FontStyles.Bold;
							this.m_FontWeightInternal = this.m_FontWeightStack.Peek();
						}
						return true;
					}
					else
					{
						if (nameHashCode == MarkupTag.SLASH_A)
						{
							if (this.m_isTextLayoutPhase && !this.m_isCalculatingPreferredValues)
							{
								int linkCount2 = this.m_textInfo.linkCount;
								this.m_textInfo.linkInfo[linkCount2].linkTextLength = this.m_characterCount - this.m_textInfo.linkInfo[linkCount2].linkTextfirstCharacterIndex;
								this.m_textInfo.linkCount++;
							}
							return true;
						}
						if (nameHashCode == MarkupTag.SLASH_UNDERLINE)
						{
							if ((this.m_fontStyle & FontStyles.Underline) != FontStyles.Underline && this.m_fontStyleStack.Remove(FontStyles.Underline) == 0)
							{
								this.m_FontStyleInternal &= ~FontStyles.Underline;
							}
							this.m_underlineColor = this.m_underlineColorStack.Remove();
							return true;
						}
						if (nameHashCode != MarkupTag.SLASH_STRIKETHROUGH)
						{
							return false;
						}
						if ((this.m_fontStyle & FontStyles.Strikethrough) != FontStyles.Strikethrough && this.m_fontStyleStack.Remove(FontStyles.Strikethrough) == 0)
						{
							this.m_FontStyleInternal &= ~FontStyles.Strikethrough;
						}
						this.m_strikethroughColor = this.m_strikethroughColorStack.Remove();
						return true;
					}
				}
			}
			else if (nameHashCode <= MarkupTag.SLASH_SIZE)
			{
				if (nameHashCode <= MarkupTag.PAGE)
				{
					if (nameHashCode <= MarkupTag.SLASH_SUPERSCRIPT)
					{
						if (nameHashCode <= MarkupTag.SUBSCRIPT)
						{
							if (nameHashCode != MarkupTag.POSITION)
							{
								if (nameHashCode != MarkupTag.SUBSCRIPT)
								{
									return false;
								}
								this.m_fontScaleMultiplier *= ((this.m_currentFontAsset.faceInfo.subscriptSize > 0f) ? this.m_currentFontAsset.faceInfo.subscriptSize : 1f);
								this.m_baselineOffsetStack.Push(this.m_baselineOffset);
								float num17 = this.m_currentFontSize / (float)this.m_currentFontAsset.faceInfo.pointSize * this.m_currentFontAsset.faceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
								this.m_baselineOffset += this.m_currentFontAsset.faceInfo.subscriptOffset * num17 * this.m_fontScaleMultiplier;
								this.m_fontStyleStack.Add(FontStyles.Subscript);
								this.m_FontStyleInternal |= FontStyles.Subscript;
								return true;
							}
							else
							{
								float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
								if (num11 == -32768f)
								{
									return false;
								}
								switch (tagUnitType)
								{
								case TagUnitType.Pixels:
									this.m_xAdvance = num11 * (this.m_isOrthographic ? 1f : 0.1f);
									return true;
								case TagUnitType.FontUnits:
									this.m_xAdvance = num11 * this.m_currentFontSize * (this.m_isOrthographic ? 1f : 0.1f);
									return true;
								case TagUnitType.Percentage:
									this.m_xAdvance = this.m_marginWidth * num11 / 100f;
									return true;
								default:
									return false;
								}
							}
						}
						else
						{
							if (nameHashCode == MarkupTag.SUPERSCRIPT)
							{
								this.m_fontScaleMultiplier *= ((this.m_currentFontAsset.faceInfo.superscriptSize > 0f) ? this.m_currentFontAsset.faceInfo.superscriptSize : 1f);
								this.m_baselineOffsetStack.Push(this.m_baselineOffset);
								float num17 = this.m_currentFontSize / (float)this.m_currentFontAsset.faceInfo.pointSize * this.m_currentFontAsset.faceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
								this.m_baselineOffset += this.m_currentFontAsset.faceInfo.superscriptOffset * num17 * this.m_fontScaleMultiplier;
								this.m_fontStyleStack.Add(FontStyles.Superscript);
								this.m_FontStyleInternal |= FontStyles.Superscript;
								return true;
							}
							if (nameHashCode == MarkupTag.SLASH_SUBSCRIPT)
							{
								if ((this.m_FontStyleInternal & FontStyles.Subscript) == FontStyles.Subscript)
								{
									if (this.m_fontScaleMultiplier < 1f)
									{
										this.m_baselineOffset = this.m_baselineOffsetStack.Pop();
										this.m_fontScaleMultiplier /= ((this.m_currentFontAsset.faceInfo.subscriptSize > 0f) ? this.m_currentFontAsset.faceInfo.subscriptSize : 1f);
									}
									if (this.m_fontStyleStack.Remove(FontStyles.Subscript) == 0)
									{
										this.m_FontStyleInternal &= ~FontStyles.Subscript;
									}
								}
								return true;
							}
							if (nameHashCode != MarkupTag.SLASH_SUPERSCRIPT)
							{
								return false;
							}
							if ((this.m_FontStyleInternal & FontStyles.Superscript) == FontStyles.Superscript)
							{
								if (this.m_fontScaleMultiplier < 1f)
								{
									this.m_baselineOffset = this.m_baselineOffsetStack.Pop();
									this.m_fontScaleMultiplier /= ((this.m_currentFontAsset.faceInfo.superscriptSize > 0f) ? this.m_currentFontAsset.faceInfo.superscriptSize : 1f);
								}
								if (this.m_fontStyleStack.Remove(FontStyles.Superscript) == 0)
								{
									this.m_FontStyleInternal &= ~FontStyles.Superscript;
								}
							}
							return true;
						}
					}
					else if (nameHashCode <= MarkupTag.FONT)
					{
						if (nameHashCode == MarkupTag.SLASH_POSITION)
						{
							this.m_isIgnoringAlignment = false;
							return true;
						}
						if (nameHashCode != MarkupTag.FONT)
						{
							return false;
						}
						int valueHashCode4 = TMP_Text.m_xmlAttribute[0].valueHashCode;
						int nameHashCode3 = TMP_Text.m_xmlAttribute[1].nameHashCode;
						int num18 = TMP_Text.m_xmlAttribute[1].valueHashCode;
						if (valueHashCode4 == -620974005)
						{
							this.m_currentFontAsset = TMP_Text.m_materialReferences[0].fontAsset;
							this.m_currentMaterial = TMP_Text.m_materialReferences[0].material;
							this.m_currentMaterialIndex = 0;
							TMP_Text.m_materialReferenceStack.Add(TMP_Text.m_materialReferences[0]);
							return true;
						}
						TMP_FontAsset tmp_FontAsset;
						MaterialReferenceManager.TryGetFontAsset(valueHashCode4, out tmp_FontAsset);
						if (tmp_FontAsset == null)
						{
							Func<int, string, TMP_FontAsset> onFontAssetRequest = TMP_Text.OnFontAssetRequest;
							tmp_FontAsset = ((onFontAssetRequest != null) ? onFontAssetRequest(valueHashCode4, new string(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength)) : null);
							if (tmp_FontAsset == null)
							{
								tmp_FontAsset = Resources.Load<TMP_FontAsset>(TMP_Settings.defaultFontAssetPath + new string(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength));
							}
							if (tmp_FontAsset == null)
							{
								return false;
							}
							MaterialReferenceManager.AddFontAsset(tmp_FontAsset);
						}
						if (nameHashCode3 == 0 && num18 == 0)
						{
							this.m_currentMaterial = tmp_FontAsset.material;
							this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, tmp_FontAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
							TMP_Text.m_materialReferenceStack.Add(TMP_Text.m_materialReferences[this.m_currentMaterialIndex]);
						}
						else
						{
							if (nameHashCode3 != 825491659)
							{
								return false;
							}
							Material material;
							if (MaterialReferenceManager.TryGetMaterial(num18, out material))
							{
								this.m_currentMaterial = material;
								this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, tmp_FontAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
								TMP_Text.m_materialReferenceStack.Add(TMP_Text.m_materialReferences[this.m_currentMaterialIndex]);
							}
							else
							{
								material = Resources.Load<Material>(TMP_Settings.defaultFontAssetPath + new string(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[1].valueStartIndex, TMP_Text.m_xmlAttribute[1].valueLength));
								if (material == null)
								{
									return false;
								}
								MaterialReferenceManager.AddFontMaterial(num18, material);
								this.m_currentMaterial = material;
								this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, tmp_FontAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
								TMP_Text.m_materialReferenceStack.Add(TMP_Text.m_materialReferences[this.m_currentMaterialIndex]);
							}
						}
						this.m_currentFontAsset = tmp_FontAsset;
						return true;
					}
					else
					{
						if (nameHashCode == MarkupTag.LINK)
						{
							if (this.m_isTextLayoutPhase && !this.m_isCalculatingPreferredValues)
							{
								int linkCount3 = this.m_textInfo.linkCount;
								if (linkCount3 + 1 > this.m_textInfo.linkInfo.Length)
								{
									TMP_TextInfo.Resize<TMP_LinkInfo>(ref this.m_textInfo.linkInfo, linkCount3 + 1);
								}
								this.m_textInfo.linkInfo[linkCount3].textComponent = this;
								this.m_textInfo.linkInfo[linkCount3].hashCode = TMP_Text.m_xmlAttribute[0].valueHashCode;
								this.m_textInfo.linkInfo[linkCount3].linkTextfirstCharacterIndex = this.m_characterCount;
								this.m_textInfo.linkInfo[linkCount3].linkIdFirstCharacterIndex = startIndex + TMP_Text.m_xmlAttribute[0].valueStartIndex;
								this.m_textInfo.linkInfo[linkCount3].linkIdLength = TMP_Text.m_xmlAttribute[0].valueLength;
								this.m_textInfo.linkInfo[linkCount3].SetLinkID(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
							}
							return true;
						}
						if (nameHashCode == MarkupTag.MARK)
						{
							this.m_FontStyleInternal |= FontStyles.Highlight;
							this.m_fontStyleStack.Add(FontStyles.Highlight);
							Color32 color = new Color32(byte.MaxValue, byte.MaxValue, 0, 64);
							TMP_Offset tmp_Offset = TMP_Offset.zero;
							int num19 = 0;
							while (num19 < TMP_Text.m_xmlAttribute.Length && TMP_Text.m_xmlAttribute[num19].nameHashCode != 0)
							{
								MarkupTag markupTag = (MarkupTag)TMP_Text.m_xmlAttribute[num19].nameHashCode;
								if (markupTag != MarkupTag.PADDING)
								{
									if (markupTag != MarkupTag.MARK)
									{
										if (markupTag == MarkupTag.COLOR)
										{
											color = this.HexCharsToColor(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[num19].valueStartIndex, TMP_Text.m_xmlAttribute[num19].valueLength);
										}
									}
									else if (TMP_Text.m_xmlAttribute[num19].valueType == TagValueType.ColorValue)
									{
										color = this.HexCharsToColor(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
									}
								}
								else
								{
									if (this.GetAttributeParameters(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[num19].valueStartIndex, TMP_Text.m_xmlAttribute[num19].valueLength, ref TMP_Text.m_attributeParameterValues) != 4)
									{
										return false;
									}
									tmp_Offset = new TMP_Offset(TMP_Text.m_attributeParameterValues[0], TMP_Text.m_attributeParameterValues[1], TMP_Text.m_attributeParameterValues[2], TMP_Text.m_attributeParameterValues[3]);
									tmp_Offset *= this.m_fontSize * 0.01f * (this.m_isOrthographic ? 1f : 0.1f);
								}
								num19++;
							}
							color.a = ((this.m_htmlColor.a < color.a) ? this.m_htmlColor.a : color.a);
							this.m_HighlightState = new HighlightState(color, tmp_Offset);
							this.m_HighlightStateStack.Push(this.m_HighlightState);
							return true;
						}
						if (nameHashCode != MarkupTag.PAGE)
						{
							return false;
						}
						if (this.m_overflowMode == TextOverflowModes.Page)
						{
							this.m_xAdvance = 0f + this.tag_LineIndent + this.tag_Indent;
							this.m_lineOffset = 0f;
							this.m_pageNumber++;
							this.m_isNewPage = true;
						}
						return true;
					}
				}
				else if (nameHashCode <= MarkupTag.TH)
				{
					if (nameHashCode <= MarkupTag.SIZE)
					{
						if (nameHashCode == MarkupTag.NO_BREAK)
						{
							this.m_isNonBreakingSpace = true;
							return true;
						}
						if (nameHashCode != MarkupTag.SIZE)
						{
							return false;
						}
						float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
						if (num11 == -32768f)
						{
							return false;
						}
						switch (tagUnitType)
						{
						case TagUnitType.Pixels:
							if (TMP_Text.m_htmlTag[5] == '+')
							{
								this.m_currentFontSize = this.m_fontSize + num11;
								this.m_sizeStack.Add(this.m_currentFontSize);
								return true;
							}
							if (TMP_Text.m_htmlTag[5] == '-')
							{
								this.m_currentFontSize = this.m_fontSize + num11;
								this.m_sizeStack.Add(this.m_currentFontSize);
								return true;
							}
							this.m_currentFontSize = num11;
							this.m_sizeStack.Add(this.m_currentFontSize);
							return true;
						case TagUnitType.FontUnits:
							this.m_currentFontSize = this.m_fontSize * num11;
							this.m_sizeStack.Add(this.m_currentFontSize);
							return true;
						case TagUnitType.Percentage:
							this.m_currentFontSize = this.m_fontSize * num11 / 100f;
							this.m_sizeStack.Add(this.m_currentFontSize);
							return true;
						default:
							return false;
						}
					}
					else
					{
						if (nameHashCode == MarkupTag.TR)
						{
							return false;
						}
						if (nameHashCode == MarkupTag.TD)
						{
							return false;
						}
						if (nameHashCode != MarkupTag.TH)
						{
							return false;
						}
						return false;
					}
				}
				else if (nameHashCode <= MarkupTag.SLASH_MARK)
				{
					if (nameHashCode == MarkupTag.SLASH_NO_BREAK)
					{
						this.m_isNonBreakingSpace = false;
						return true;
					}
					if (nameHashCode != MarkupTag.SLASH_MARK)
					{
						return false;
					}
					if ((this.m_fontStyle & FontStyles.Highlight) != FontStyles.Highlight)
					{
						this.m_HighlightStateStack.Remove();
						this.m_HighlightState = this.m_HighlightStateStack.current;
						if (this.m_fontStyleStack.Remove(FontStyles.Highlight) == 0)
						{
							this.m_FontStyleInternal &= ~FontStyles.Highlight;
						}
					}
					return true;
				}
				else
				{
					if (nameHashCode == MarkupTag.SLASH_LINK)
					{
						if (this.m_isTextLayoutPhase && !this.m_isCalculatingPreferredValues && this.m_textInfo.linkCount < this.m_textInfo.linkInfo.Length)
						{
							this.m_textInfo.linkInfo[this.m_textInfo.linkCount].linkTextLength = this.m_characterCount - this.m_textInfo.linkInfo[this.m_textInfo.linkCount].linkTextfirstCharacterIndex;
							this.m_textInfo.linkCount++;
						}
						return true;
					}
					if (nameHashCode == MarkupTag.SLASH_FONT)
					{
						MaterialReference materialReference2 = TMP_Text.m_materialReferenceStack.Remove();
						this.m_currentFontAsset = materialReference2.fontAsset;
						this.m_currentMaterial = materialReference2.material;
						this.m_currentMaterialIndex = materialReference2.index;
						return true;
					}
					if (nameHashCode != MarkupTag.SLASH_SIZE)
					{
						return false;
					}
					this.m_currentFontSize = this.m_sizeStack.Remove();
					return true;
				}
			}
			else if (nameHashCode <= MarkupTag.SLASH_TH)
			{
				if (nameHashCode <= MarkupTag.SLASH_LINE_INDENT)
				{
					if (nameHashCode <= MarkupTag.ALPHA)
					{
						if (nameHashCode == MarkupTag.ALIGN)
						{
							MarkupTag markupTag = (MarkupTag)TMP_Text.m_xmlAttribute[0].valueHashCode;
							if (markupTag <= MarkupTag.LEFT)
							{
								if (markupTag == MarkupTag.CENTER)
								{
									this.m_lineJustification = HorizontalAlignmentOptions.Center;
									this.m_lineJustificationStack.Add(this.m_lineJustification);
									return true;
								}
								if (markupTag == MarkupTag.LEFT)
								{
									this.m_lineJustification = HorizontalAlignmentOptions.Left;
									this.m_lineJustificationStack.Add(this.m_lineJustification);
									return true;
								}
							}
							else
							{
								if (markupTag == MarkupTag.FLUSH)
								{
									this.m_lineJustification = HorizontalAlignmentOptions.Flush;
									this.m_lineJustificationStack.Add(this.m_lineJustification);
									return true;
								}
								if (markupTag == MarkupTag.RIGHT)
								{
									this.m_lineJustification = HorizontalAlignmentOptions.Right;
									this.m_lineJustificationStack.Add(this.m_lineJustification);
									return true;
								}
								if (markupTag == MarkupTag.JUSTIFIED)
								{
									this.m_lineJustification = HorizontalAlignmentOptions.Justified;
									this.m_lineJustificationStack.Add(this.m_lineJustification);
									return true;
								}
							}
							return false;
						}
						if (nameHashCode != MarkupTag.ALPHA)
						{
							return false;
						}
						if (TMP_Text.m_xmlAttribute[0].valueLength != 3)
						{
							return false;
						}
						this.m_htmlColor.a = (byte)(this.HexToInt(TMP_Text.m_htmlTag[7]) * 16U + this.HexToInt(TMP_Text.m_htmlTag[8]));
						return true;
					}
					else if (nameHashCode != MarkupTag.COLOR)
					{
						if (nameHashCode == MarkupTag.CLASS)
						{
							return false;
						}
						if (nameHashCode != MarkupTag.SLASH_LINE_INDENT)
						{
							return false;
						}
						this.tag_LineIndent = 0f;
						return true;
					}
					else
					{
						if (TMP_Text.m_htmlTag[6] == '#' && num == 10)
						{
							this.m_htmlColor = this.HexCharsToColor(TMP_Text.m_htmlTag, num);
							this.m_colorStack.Add(this.m_htmlColor);
							return true;
						}
						if (TMP_Text.m_htmlTag[6] == '#' && num == 11)
						{
							this.m_htmlColor = this.HexCharsToColor(TMP_Text.m_htmlTag, num);
							this.m_colorStack.Add(this.m_htmlColor);
							return true;
						}
						if (TMP_Text.m_htmlTag[6] == '#' && num == 13)
						{
							this.m_htmlColor = this.HexCharsToColor(TMP_Text.m_htmlTag, num);
							this.m_colorStack.Add(this.m_htmlColor);
							return true;
						}
						if (TMP_Text.m_htmlTag[6] == '#' && num == 15)
						{
							this.m_htmlColor = this.HexCharsToColor(TMP_Text.m_htmlTag, num);
							this.m_colorStack.Add(this.m_htmlColor);
							return true;
						}
						int num12 = TMP_Text.m_xmlAttribute[0].valueHashCode;
						if (num12 <= 91635)
						{
							if (num12 <= -1108587920)
							{
								if (num12 == -1250222130)
								{
									this.m_htmlColor = new Color32(160, 32, 240, byte.MaxValue);
									this.m_colorStack.Add(this.m_htmlColor);
									return true;
								}
								if (num12 == -1108587920)
								{
									this.m_htmlColor = new Color32(byte.MaxValue, 128, 0, byte.MaxValue);
									this.m_colorStack.Add(this.m_htmlColor);
									return true;
								}
							}
							else
							{
								if (num12 == -992792864)
								{
									this.m_htmlColor = new Color32(173, 216, 230, byte.MaxValue);
									this.m_colorStack.Add(this.m_htmlColor);
									return true;
								}
								if (num12 == -882444668)
								{
									this.m_htmlColor = Color.yellow;
									this.m_colorStack.Add(this.m_htmlColor);
									return true;
								}
								if (num12 == 91635)
								{
									this.m_htmlColor = Color.red;
									this.m_colorStack.Add(this.m_htmlColor);
									return true;
								}
							}
						}
						else if (num12 <= 3680713)
						{
							if (num12 == 2457214)
							{
								this.m_htmlColor = Color.blue;
								this.m_colorStack.Add(this.m_htmlColor);
								return true;
							}
							if (num12 == 3680713)
							{
								this.m_htmlColor = new Color32(128, 128, 128, byte.MaxValue);
								this.m_colorStack.Add(this.m_htmlColor);
								return true;
							}
						}
						else
						{
							if (num12 == 81074727)
							{
								this.m_htmlColor = Color.black;
								this.m_colorStack.Add(this.m_htmlColor);
								return true;
							}
							if (num12 == 87065851)
							{
								this.m_htmlColor = Color.green;
								this.m_colorStack.Add(this.m_htmlColor);
								return true;
							}
							if (num12 == 105680263)
							{
								this.m_htmlColor = Color.white;
								this.m_colorStack.Add(this.m_htmlColor);
								return true;
							}
						}
						return false;
					}
				}
				else if (nameHashCode <= MarkupTag.SCALE)
				{
					if (nameHashCode != MarkupTag.SPACE)
					{
						if (nameHashCode != MarkupTag.SCALE)
						{
							return false;
						}
						float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
						if (num11 == -32768f)
						{
							return false;
						}
						this.m_FXScale = new Vector3(num11, 1f, 1f);
						return true;
					}
					else
					{
						float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
						if (num11 == -32768f)
						{
							return false;
						}
						switch (tagUnitType)
						{
						case TagUnitType.Pixels:
							this.m_xAdvance += num11 * (this.m_isOrthographic ? 1f : 0.1f);
							return true;
						case TagUnitType.FontUnits:
							this.m_xAdvance += num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
							return true;
						case TagUnitType.Percentage:
							return false;
						default:
							return false;
						}
					}
				}
				else if (nameHashCode != MarkupTag.WIDTH)
				{
					if (nameHashCode == MarkupTag.SLASH_TR)
					{
						return false;
					}
					if (nameHashCode != MarkupTag.SLASH_TH)
					{
						return false;
					}
					return false;
				}
				else
				{
					float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
					if (num11 == -32768f)
					{
						return false;
					}
					switch (tagUnitType)
					{
					case TagUnitType.Pixels:
						this.m_width = num11 * (this.m_isOrthographic ? 1f : 0.1f);
						break;
					case TagUnitType.FontUnits:
						return false;
					case TagUnitType.Percentage:
						this.m_width = this.m_marginWidth * num11 / 100f;
						break;
					}
					return true;
				}
			}
			else if (nameHashCode <= MarkupTag.TABLE)
			{
				if (nameHashCode <= MarkupTag.SLASH_SMALLCAPS)
				{
					if (nameHashCode == MarkupTag.SLASH_TD)
					{
						return false;
					}
					if (nameHashCode != MarkupTag.SLASH_SMALLCAPS)
					{
						return false;
					}
					if ((this.m_fontStyle & FontStyles.SmallCaps) != FontStyles.SmallCaps && this.m_fontStyleStack.Remove(FontStyles.SmallCaps) == 0)
					{
						this.m_FontStyleInternal &= ~FontStyles.SmallCaps;
					}
					return true;
				}
				else
				{
					if (nameHashCode == MarkupTag.SLASH_LINE_HEIGHT)
					{
						this.m_lineHeight = -32767f;
						return true;
					}
					if (nameHashCode != MarkupTag.ALLCAPS)
					{
						if (nameHashCode != MarkupTag.TABLE)
						{
							return false;
						}
						return false;
					}
				}
			}
			else if (nameHashCode <= MarkupTag.SLASH_ALIGN)
			{
				if (nameHashCode != MarkupTag.MATERIAL)
				{
					if (nameHashCode == MarkupTag.SLASH_COLOR)
					{
						this.m_htmlColor = this.m_colorStack.Remove();
						return true;
					}
					if (nameHashCode != MarkupTag.SLASH_ALIGN)
					{
						return false;
					}
					this.m_lineJustification = this.m_lineJustificationStack.Remove();
					return true;
				}
				else
				{
					int num18 = TMP_Text.m_xmlAttribute[0].valueHashCode;
					if (num18 == -620974005)
					{
						this.m_currentMaterial = TMP_Text.m_materialReferences[0].material;
						this.m_currentMaterialIndex = 0;
						TMP_Text.m_materialReferenceStack.Add(TMP_Text.m_materialReferences[0]);
						return true;
					}
					Material material;
					if (MaterialReferenceManager.TryGetMaterial(num18, out material))
					{
						this.m_currentMaterial = material;
						this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, this.m_currentFontAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
						TMP_Text.m_materialReferenceStack.Add(TMP_Text.m_materialReferences[this.m_currentMaterialIndex]);
					}
					else
					{
						material = Resources.Load<Material>(TMP_Settings.defaultFontAssetPath + new string(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength));
						if (material == null)
						{
							return false;
						}
						MaterialReferenceManager.AddFontMaterial(num18, material);
						this.m_currentMaterial = material;
						this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, this.m_currentFontAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
						TMP_Text.m_materialReferenceStack.Add(TMP_Text.m_materialReferences[this.m_currentMaterialIndex]);
					}
					return true;
				}
			}
			else
			{
				if (nameHashCode == MarkupTag.SLASH_WIDTH)
				{
					this.m_width = -1f;
					return true;
				}
				if (nameHashCode == MarkupTag.SLASH_SCALE)
				{
					this.m_FXScale = Vector3.one;
					return true;
				}
				if (nameHashCode != MarkupTag.VERTICAL_OFFSET)
				{
					return false;
				}
				float num11 = this.ConvertToFloat(TMP_Text.m_htmlTag, TMP_Text.m_xmlAttribute[0].valueStartIndex, TMP_Text.m_xmlAttribute[0].valueLength);
				if (num11 == -32768f)
				{
					return false;
				}
				switch (tagUnitType)
				{
				case TagUnitType.Pixels:
					this.m_baselineOffset = num11 * (this.m_isOrthographic ? 1f : 0.1f);
					return true;
				case TagUnitType.FontUnits:
					this.m_baselineOffset = num11 * (this.m_isOrthographic ? 1f : 0.1f) * this.m_currentFontSize;
					return true;
				case TagUnitType.Percentage:
					return false;
				default:
					return false;
				}
			}
			IL_2F31:
			this.m_FontStyleInternal |= FontStyles.UpperCase;
			this.m_fontStyleStack.Add(FontStyles.UpperCase);
			return true;
		}

		// Token: 0x04000399 RID: 921
		[SerializeField]
		[TextArea(5, 10)]
		protected string m_text;

		// Token: 0x0400039A RID: 922
		private bool m_IsTextBackingStringDirty;

		// Token: 0x0400039B RID: 923
		[SerializeField]
		protected ITextPreprocessor m_TextPreprocessor;

		// Token: 0x0400039C RID: 924
		[SerializeField]
		protected bool m_isRightToLeft;

		// Token: 0x0400039D RID: 925
		[SerializeField]
		protected TMP_FontAsset m_fontAsset;

		// Token: 0x0400039E RID: 926
		protected TMP_FontAsset m_currentFontAsset;

		// Token: 0x0400039F RID: 927
		protected bool m_isSDFShader;

		// Token: 0x040003A0 RID: 928
		[SerializeField]
		protected Material m_sharedMaterial;

		// Token: 0x040003A1 RID: 929
		protected Material m_currentMaterial;

		// Token: 0x040003A2 RID: 930
		protected static MaterialReference[] m_materialReferences = new MaterialReference[4];

		// Token: 0x040003A3 RID: 931
		protected static Dictionary<int, int> m_materialReferenceIndexLookup = new Dictionary<int, int>();

		// Token: 0x040003A4 RID: 932
		protected static TMP_TextProcessingStack<MaterialReference> m_materialReferenceStack = new TMP_TextProcessingStack<MaterialReference>(new MaterialReference[16]);

		// Token: 0x040003A5 RID: 933
		protected int m_currentMaterialIndex;

		// Token: 0x040003A6 RID: 934
		[SerializeField]
		protected Material[] m_fontSharedMaterials;

		// Token: 0x040003A7 RID: 935
		[SerializeField]
		protected Material m_fontMaterial;

		// Token: 0x040003A8 RID: 936
		[SerializeField]
		protected Material[] m_fontMaterials;

		// Token: 0x040003A9 RID: 937
		protected bool m_isMaterialDirty;

		// Token: 0x040003AA RID: 938
		[SerializeField]
		protected Color32 m_fontColor32 = Color.white;

		// Token: 0x040003AB RID: 939
		[SerializeField]
		protected Color m_fontColor = Color.white;

		// Token: 0x040003AC RID: 940
		protected static Color32 s_colorWhite = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x040003AD RID: 941
		protected Color32 m_underlineColor = TMP_Text.s_colorWhite;

		// Token: 0x040003AE RID: 942
		protected Color32 m_strikethroughColor = TMP_Text.s_colorWhite;

		// Token: 0x040003AF RID: 943
		internal HighlightState m_HighlightState = new HighlightState(TMP_Text.s_colorWhite, TMP_Offset.zero);

		// Token: 0x040003B0 RID: 944
		internal bool m_ConvertToLinearSpace;

		// Token: 0x040003B1 RID: 945
		[SerializeField]
		protected bool m_enableVertexGradient;

		// Token: 0x040003B2 RID: 946
		[SerializeField]
		protected ColorMode m_colorMode = ColorMode.FourCornersGradient;

		// Token: 0x040003B3 RID: 947
		[SerializeField]
		protected VertexGradient m_fontColorGradient = new VertexGradient(Color.white);

		// Token: 0x040003B4 RID: 948
		[SerializeField]
		protected TMP_ColorGradient m_fontColorGradientPreset;

		// Token: 0x040003B5 RID: 949
		[SerializeField]
		protected TMP_SpriteAsset m_spriteAsset;

		// Token: 0x040003B6 RID: 950
		[SerializeField]
		protected bool m_tintAllSprites;

		// Token: 0x040003B7 RID: 951
		protected bool m_tintSprite;

		// Token: 0x040003B8 RID: 952
		protected Color32 m_spriteColor;

		// Token: 0x040003B9 RID: 953
		[SerializeField]
		protected TMP_StyleSheet m_StyleSheet;

		// Token: 0x040003BA RID: 954
		internal TMP_Style m_TextStyle;

		// Token: 0x040003BB RID: 955
		[SerializeField]
		protected int m_TextStyleHashCode;

		// Token: 0x040003BC RID: 956
		[SerializeField]
		protected bool m_overrideHtmlColors;

		// Token: 0x040003BD RID: 957
		[SerializeField]
		protected Color32 m_faceColor = Color.white;

		// Token: 0x040003BE RID: 958
		protected Color32 m_outlineColor = Color.black;

		// Token: 0x040003BF RID: 959
		protected float m_outlineWidth;

		// Token: 0x040003C0 RID: 960
		[SerializeField]
		protected float m_fontSize = -99f;

		// Token: 0x040003C1 RID: 961
		protected float m_currentFontSize;

		// Token: 0x040003C2 RID: 962
		[SerializeField]
		protected float m_fontSizeBase = 36f;

		// Token: 0x040003C3 RID: 963
		protected TMP_TextProcessingStack<float> m_sizeStack = new TMP_TextProcessingStack<float>(16);

		// Token: 0x040003C4 RID: 964
		[SerializeField]
		protected FontWeight m_fontWeight = FontWeight.Regular;

		// Token: 0x040003C5 RID: 965
		protected FontWeight m_FontWeightInternal = FontWeight.Regular;

		// Token: 0x040003C6 RID: 966
		protected TMP_TextProcessingStack<FontWeight> m_FontWeightStack = new TMP_TextProcessingStack<FontWeight>(8);

		// Token: 0x040003C7 RID: 967
		[SerializeField]
		protected bool m_enableAutoSizing;

		// Token: 0x040003C8 RID: 968
		protected float m_maxFontSize;

		// Token: 0x040003C9 RID: 969
		protected float m_minFontSize;

		// Token: 0x040003CA RID: 970
		protected int m_AutoSizeIterationCount;

		// Token: 0x040003CB RID: 971
		protected int m_AutoSizeMaxIterationCount = 100;

		// Token: 0x040003CC RID: 972
		protected bool m_IsAutoSizePointSizeSet;

		// Token: 0x040003CD RID: 973
		[SerializeField]
		protected float m_fontSizeMin;

		// Token: 0x040003CE RID: 974
		[SerializeField]
		protected float m_fontSizeMax;

		// Token: 0x040003CF RID: 975
		[SerializeField]
		protected FontStyles m_fontStyle;

		// Token: 0x040003D0 RID: 976
		protected FontStyles m_FontStyleInternal;

		// Token: 0x040003D1 RID: 977
		protected TMP_FontStyleStack m_fontStyleStack;

		// Token: 0x040003D2 RID: 978
		protected bool m_isUsingBold;

		// Token: 0x040003D3 RID: 979
		[SerializeField]
		protected HorizontalAlignmentOptions m_HorizontalAlignment = HorizontalAlignmentOptions.Left;

		// Token: 0x040003D4 RID: 980
		[SerializeField]
		protected VerticalAlignmentOptions m_VerticalAlignment = VerticalAlignmentOptions.Top;

		// Token: 0x040003D5 RID: 981
		[SerializeField]
		[FormerlySerializedAs("m_lineJustification")]
		protected TextAlignmentOptions m_textAlignment = TextAlignmentOptions.Converted;

		// Token: 0x040003D6 RID: 982
		protected HorizontalAlignmentOptions m_lineJustification;

		// Token: 0x040003D7 RID: 983
		protected TMP_TextProcessingStack<HorizontalAlignmentOptions> m_lineJustificationStack = new TMP_TextProcessingStack<HorizontalAlignmentOptions>(new HorizontalAlignmentOptions[16]);

		// Token: 0x040003D8 RID: 984
		protected Vector3[] m_textContainerLocalCorners = new Vector3[4];

		// Token: 0x040003D9 RID: 985
		[SerializeField]
		protected float m_characterSpacing;

		// Token: 0x040003DA RID: 986
		protected float m_cSpacing;

		// Token: 0x040003DB RID: 987
		protected float m_monoSpacing;

		// Token: 0x040003DC RID: 988
		protected bool m_duoSpace;

		// Token: 0x040003DD RID: 989
		[SerializeField]
		protected float m_wordSpacing;

		// Token: 0x040003DE RID: 990
		[SerializeField]
		protected float m_lineSpacing;

		// Token: 0x040003DF RID: 991
		protected float m_lineSpacingDelta;

		// Token: 0x040003E0 RID: 992
		protected float m_lineHeight = -32767f;

		// Token: 0x040003E1 RID: 993
		protected bool m_IsDrivenLineSpacing;

		// Token: 0x040003E2 RID: 994
		[SerializeField]
		protected float m_lineSpacingMax;

		// Token: 0x040003E3 RID: 995
		[SerializeField]
		protected float m_paragraphSpacing;

		// Token: 0x040003E4 RID: 996
		[SerializeField]
		protected float m_charWidthMaxAdj;

		// Token: 0x040003E5 RID: 997
		protected float m_charWidthAdjDelta;

		// Token: 0x040003E6 RID: 998
		[SerializeField]
		[FormerlySerializedAs("m_enableWordWrapping")]
		protected TextWrappingModes m_TextWrappingMode;

		// Token: 0x040003E7 RID: 999
		protected bool m_isCharacterWrappingEnabled;

		// Token: 0x040003E8 RID: 1000
		protected bool m_isNonBreakingSpace;

		// Token: 0x040003E9 RID: 1001
		protected bool m_isIgnoringAlignment;

		// Token: 0x040003EA RID: 1002
		[SerializeField]
		protected float m_wordWrappingRatios = 0.4f;

		// Token: 0x040003EB RID: 1003
		[SerializeField]
		protected TextOverflowModes m_overflowMode;

		// Token: 0x040003EC RID: 1004
		protected int m_firstOverflowCharacterIndex = -1;

		// Token: 0x040003ED RID: 1005
		[SerializeField]
		protected TMP_Text m_linkedTextComponent;

		// Token: 0x040003EE RID: 1006
		[SerializeField]
		internal TMP_Text parentLinkedComponent;

		// Token: 0x040003EF RID: 1007
		protected bool m_isTextTruncated;

		// Token: 0x040003F0 RID: 1008
		[SerializeField]
		protected bool m_enableKerning;

		// Token: 0x040003F1 RID: 1009
		protected int m_LastBaseGlyphIndex;

		// Token: 0x040003F2 RID: 1010
		[SerializeField]
		protected List<OTL_FeatureTag> m_ActiveFontFeatures = new List<OTL_FeatureTag> { (OTL_FeatureTag)0U };

		// Token: 0x040003F3 RID: 1011
		[SerializeField]
		protected bool m_enableExtraPadding;

		// Token: 0x040003F4 RID: 1012
		[SerializeField]
		protected bool checkPaddingRequired;

		// Token: 0x040003F5 RID: 1013
		[SerializeField]
		protected bool m_isRichText = true;

		// Token: 0x040003F6 RID: 1014
		[SerializeField]
		private bool m_EmojiFallbackSupport = true;

		// Token: 0x040003F7 RID: 1015
		[SerializeField]
		protected bool m_parseCtrlCharacters = true;

		// Token: 0x040003F8 RID: 1016
		protected bool m_isOverlay;

		// Token: 0x040003F9 RID: 1017
		[SerializeField]
		protected bool m_isOrthographic;

		// Token: 0x040003FA RID: 1018
		[SerializeField]
		protected bool m_isCullingEnabled;

		// Token: 0x040003FB RID: 1019
		protected bool m_isMaskingEnabled;

		// Token: 0x040003FC RID: 1020
		protected bool isMaskUpdateRequired;

		// Token: 0x040003FD RID: 1021
		protected bool m_ignoreCulling = true;

		// Token: 0x040003FE RID: 1022
		[SerializeField]
		protected TextureMappingOptions m_horizontalMapping;

		// Token: 0x040003FF RID: 1023
		[SerializeField]
		protected TextureMappingOptions m_verticalMapping;

		// Token: 0x04000400 RID: 1024
		[SerializeField]
		protected float m_uvLineOffset;

		// Token: 0x04000401 RID: 1025
		protected TextRenderFlags m_renderMode = TextRenderFlags.Render;

		// Token: 0x04000402 RID: 1026
		[SerializeField]
		protected VertexSortingOrder m_geometrySortingOrder;

		// Token: 0x04000403 RID: 1027
		[SerializeField]
		protected bool m_IsTextObjectScaleStatic;

		// Token: 0x04000404 RID: 1028
		[SerializeField]
		protected bool m_VertexBufferAutoSizeReduction;

		// Token: 0x04000405 RID: 1029
		protected int m_firstVisibleCharacter;

		// Token: 0x04000406 RID: 1030
		protected int m_maxVisibleCharacters = 99999;

		// Token: 0x04000407 RID: 1031
		protected int m_maxVisibleWords = 99999;

		// Token: 0x04000408 RID: 1032
		protected int m_maxVisibleLines = 99999;

		// Token: 0x04000409 RID: 1033
		[SerializeField]
		protected bool m_useMaxVisibleDescender = true;

		// Token: 0x0400040A RID: 1034
		[SerializeField]
		protected int m_pageToDisplay = 1;

		// Token: 0x0400040B RID: 1035
		protected bool m_isNewPage;

		// Token: 0x0400040C RID: 1036
		[SerializeField]
		protected Vector4 m_margin = new Vector4(0f, 0f, 0f, 0f);

		// Token: 0x0400040D RID: 1037
		protected float m_marginLeft;

		// Token: 0x0400040E RID: 1038
		protected float m_marginRight;

		// Token: 0x0400040F RID: 1039
		protected float m_marginWidth;

		// Token: 0x04000410 RID: 1040
		protected float m_marginHeight;

		// Token: 0x04000411 RID: 1041
		protected float m_width = -1f;

		// Token: 0x04000412 RID: 1042
		protected TMP_TextInfo m_textInfo;

		// Token: 0x04000413 RID: 1043
		protected bool m_havePropertiesChanged;

		// Token: 0x04000414 RID: 1044
		[SerializeField]
		protected bool m_isUsingLegacyAnimationComponent;

		// Token: 0x04000415 RID: 1045
		protected Transform m_transform;

		// Token: 0x04000416 RID: 1046
		protected RectTransform m_rectTransform;

		// Token: 0x04000417 RID: 1047
		protected Vector2 m_PreviousRectTransformSize;

		// Token: 0x04000418 RID: 1048
		protected Vector2 m_PreviousPivotPosition;

		// Token: 0x0400041A RID: 1050
		protected bool m_autoSizeTextContainer;

		// Token: 0x0400041B RID: 1051
		protected Mesh m_mesh;

		// Token: 0x0400041C RID: 1052
		[SerializeField]
		protected bool m_isVolumetricText;

		// Token: 0x04000421 RID: 1057
		protected TMP_SpriteAnimator m_spriteAnimator;

		// Token: 0x04000422 RID: 1058
		protected float m_flexibleHeight = -1f;

		// Token: 0x04000423 RID: 1059
		protected float m_flexibleWidth = -1f;

		// Token: 0x04000424 RID: 1060
		protected float m_minWidth;

		// Token: 0x04000425 RID: 1061
		protected float m_minHeight;

		// Token: 0x04000426 RID: 1062
		protected float m_maxWidth;

		// Token: 0x04000427 RID: 1063
		protected float m_maxHeight;

		// Token: 0x04000428 RID: 1064
		protected LayoutElement m_LayoutElement;

		// Token: 0x04000429 RID: 1065
		protected float m_preferredWidth;

		// Token: 0x0400042A RID: 1066
		protected float m_RenderedWidth;

		// Token: 0x0400042B RID: 1067
		protected bool m_isPreferredWidthDirty;

		// Token: 0x0400042C RID: 1068
		protected float m_preferredHeight;

		// Token: 0x0400042D RID: 1069
		protected float m_RenderedHeight;

		// Token: 0x0400042E RID: 1070
		protected bool m_isPreferredHeightDirty;

		// Token: 0x0400042F RID: 1071
		protected bool m_isCalculatingPreferredValues;

		// Token: 0x04000430 RID: 1072
		protected int m_layoutPriority;

		// Token: 0x04000431 RID: 1073
		protected bool m_isLayoutDirty;

		// Token: 0x04000432 RID: 1074
		protected bool m_isAwake;

		// Token: 0x04000433 RID: 1075
		internal bool m_isWaitingOnResourceLoad;

		// Token: 0x04000434 RID: 1076
		internal TMP_Text.TextInputSources m_inputSource;

		// Token: 0x04000435 RID: 1077
		protected float m_fontScaleMultiplier;

		// Token: 0x04000436 RID: 1078
		private static char[] m_htmlTag = new char[128];

		// Token: 0x04000437 RID: 1079
		private static RichTextTagAttribute[] m_xmlAttribute = new RichTextTagAttribute[8];

		// Token: 0x04000438 RID: 1080
		private static float[] m_attributeParameterValues = new float[16];

		// Token: 0x04000439 RID: 1081
		protected float tag_LineIndent;

		// Token: 0x0400043A RID: 1082
		protected float tag_Indent;

		// Token: 0x0400043B RID: 1083
		protected TMP_TextProcessingStack<float> m_indentStack = new TMP_TextProcessingStack<float>(new float[16]);

		// Token: 0x0400043C RID: 1084
		protected bool tag_NoParsing;

		// Token: 0x0400043D RID: 1085
		protected bool m_isTextLayoutPhase;

		// Token: 0x0400043E RID: 1086
		protected Quaternion m_FXRotation;

		// Token: 0x0400043F RID: 1087
		protected Vector3 m_FXScale;

		// Token: 0x04000440 RID: 1088
		internal TMP_Text.TextProcessingElement[] m_TextProcessingArray = new TMP_Text.TextProcessingElement[8];

		// Token: 0x04000441 RID: 1089
		internal int m_InternalTextProcessingArraySize;

		// Token: 0x04000442 RID: 1090
		private TMP_CharacterInfo[] m_internalCharacterInfo;

		// Token: 0x04000443 RID: 1091
		protected int m_totalCharacterCount;

		// Token: 0x04000444 RID: 1092
		internal static WordWrapState m_SavedWordWrapState = default(WordWrapState);

		// Token: 0x04000445 RID: 1093
		internal static WordWrapState m_SavedLineState = default(WordWrapState);

		// Token: 0x04000446 RID: 1094
		internal static WordWrapState m_SavedEllipsisState = default(WordWrapState);

		// Token: 0x04000447 RID: 1095
		internal static WordWrapState m_SavedLastValidState = default(WordWrapState);

		// Token: 0x04000448 RID: 1096
		internal static WordWrapState m_SavedSoftLineBreakState = default(WordWrapState);

		// Token: 0x04000449 RID: 1097
		internal static TMP_TextProcessingStack<WordWrapState> m_EllipsisInsertionCandidateStack = new TMP_TextProcessingStack<WordWrapState>(8, 8);

		// Token: 0x0400044A RID: 1098
		protected int m_characterCount;

		// Token: 0x0400044B RID: 1099
		protected int m_firstCharacterOfLine;

		// Token: 0x0400044C RID: 1100
		protected int m_firstVisibleCharacterOfLine;

		// Token: 0x0400044D RID: 1101
		protected int m_lastCharacterOfLine;

		// Token: 0x0400044E RID: 1102
		protected int m_lastVisibleCharacterOfLine;

		// Token: 0x0400044F RID: 1103
		protected int m_lineNumber;

		// Token: 0x04000450 RID: 1104
		protected int m_lineVisibleCharacterCount;

		// Token: 0x04000451 RID: 1105
		protected int m_lineVisibleSpaceCount;

		// Token: 0x04000452 RID: 1106
		protected int m_pageNumber;

		// Token: 0x04000453 RID: 1107
		protected float m_PageAscender;

		// Token: 0x04000454 RID: 1108
		protected float m_maxTextAscender;

		// Token: 0x04000455 RID: 1109
		protected float m_maxCapHeight;

		// Token: 0x04000456 RID: 1110
		protected float m_ElementAscender;

		// Token: 0x04000457 RID: 1111
		protected float m_ElementDescender;

		// Token: 0x04000458 RID: 1112
		protected float m_maxLineAscender;

		// Token: 0x04000459 RID: 1113
		protected float m_maxLineDescender;

		// Token: 0x0400045A RID: 1114
		protected float m_startOfLineAscender;

		// Token: 0x0400045B RID: 1115
		protected float m_startOfLineDescender;

		// Token: 0x0400045C RID: 1116
		protected float m_lineOffset;

		// Token: 0x0400045D RID: 1117
		protected Extents m_meshExtents;

		// Token: 0x0400045E RID: 1118
		protected Color32 m_htmlColor = new Color(255f, 255f, 255f, 128f);

		// Token: 0x0400045F RID: 1119
		protected TMP_TextProcessingStack<Color32> m_colorStack = new TMP_TextProcessingStack<Color32>(new Color32[16]);

		// Token: 0x04000460 RID: 1120
		protected TMP_TextProcessingStack<Color32> m_underlineColorStack = new TMP_TextProcessingStack<Color32>(new Color32[16]);

		// Token: 0x04000461 RID: 1121
		protected TMP_TextProcessingStack<Color32> m_strikethroughColorStack = new TMP_TextProcessingStack<Color32>(new Color32[16]);

		// Token: 0x04000462 RID: 1122
		protected TMP_TextProcessingStack<HighlightState> m_HighlightStateStack = new TMP_TextProcessingStack<HighlightState>(new HighlightState[16]);

		// Token: 0x04000463 RID: 1123
		protected TMP_ColorGradient m_colorGradientPreset;

		// Token: 0x04000464 RID: 1124
		protected TMP_TextProcessingStack<TMP_ColorGradient> m_colorGradientStack = new TMP_TextProcessingStack<TMP_ColorGradient>(new TMP_ColorGradient[16]);

		// Token: 0x04000465 RID: 1125
		protected bool m_colorGradientPresetIsTinted;

		// Token: 0x04000466 RID: 1126
		protected float m_tabSpacing;

		// Token: 0x04000467 RID: 1127
		protected float m_spacing;

		// Token: 0x04000468 RID: 1128
		protected TMP_TextProcessingStack<int>[] m_TextStyleStacks = new TMP_TextProcessingStack<int>[8];

		// Token: 0x04000469 RID: 1129
		protected int m_TextStyleStackDepth;

		// Token: 0x0400046A RID: 1130
		protected TMP_TextProcessingStack<int> m_ItalicAngleStack = new TMP_TextProcessingStack<int>(new int[16]);

		// Token: 0x0400046B RID: 1131
		protected int m_ItalicAngle;

		// Token: 0x0400046C RID: 1132
		protected TMP_TextProcessingStack<int> m_actionStack = new TMP_TextProcessingStack<int>(new int[16]);

		// Token: 0x0400046D RID: 1133
		protected float m_padding;

		// Token: 0x0400046E RID: 1134
		protected float m_baselineOffset;

		// Token: 0x0400046F RID: 1135
		protected TMP_TextProcessingStack<float> m_baselineOffsetStack = new TMP_TextProcessingStack<float>(new float[16]);

		// Token: 0x04000470 RID: 1136
		protected float m_xAdvance;

		// Token: 0x04000471 RID: 1137
		protected TMP_TextElementType m_textElementType;

		// Token: 0x04000472 RID: 1138
		protected TMP_TextElement m_cached_TextElement;

		// Token: 0x04000473 RID: 1139
		protected TMP_Text.SpecialCharacter m_Ellipsis;

		// Token: 0x04000474 RID: 1140
		protected TMP_Text.SpecialCharacter m_Underline;

		// Token: 0x04000475 RID: 1141
		protected TMP_SpriteAsset m_defaultSpriteAsset;

		// Token: 0x04000476 RID: 1142
		protected TMP_SpriteAsset m_currentSpriteAsset;

		// Token: 0x04000477 RID: 1143
		protected int m_spriteCount;

		// Token: 0x04000478 RID: 1144
		protected int m_spriteIndex;

		// Token: 0x04000479 RID: 1145
		protected int m_spriteAnimationID;

		// Token: 0x0400047A RID: 1146
		private static ProfilerMarker k_ParseTextMarker = new ProfilerMarker("TMP Parse Text");

		// Token: 0x0400047B RID: 1147
		private static ProfilerMarker k_InsertNewLineMarker = new ProfilerMarker("TMP.InsertNewLine");

		// Token: 0x0400047C RID: 1148
		protected bool m_ignoreActiveState;

		// Token: 0x0400047D RID: 1149
		private TMP_Text.TextBackingContainer m_TextBackingArray = new TMP_Text.TextBackingContainer(4);

		// Token: 0x0400047E RID: 1150
		private readonly decimal[] k_Power = new decimal[] { 0.5m, 0.05m, 0.005m, 0.0005m, 0.00005m, 0.000005m, 0.0000005m, 0.00000005m, 0.000000005m, 0.0000000005m };

		// Token: 0x0400047F RID: 1151
		protected static Vector2 k_LargePositiveVector2 = new Vector2(2.1474836E+09f, 2.1474836E+09f);

		// Token: 0x04000480 RID: 1152
		protected static Vector2 k_LargeNegativeVector2 = new Vector2(-2.1474836E+09f, -2.1474836E+09f);

		// Token: 0x04000481 RID: 1153
		protected static float k_LargePositiveFloat = 32767f;

		// Token: 0x04000482 RID: 1154
		protected static float k_LargeNegativeFloat = -32767f;

		// Token: 0x04000483 RID: 1155
		protected static int k_LargePositiveInt = int.MaxValue;

		// Token: 0x04000484 RID: 1156
		protected static int k_LargeNegativeInt = -2147483647;

		// Token: 0x020000B2 RID: 178
		// (Invoke) Token: 0x060006ED RID: 1773
		public delegate void MissingCharacterEventCallback(int unicode, int stringIndex, string text, TMP_FontAsset fontAsset, TMP_Text textComponent);

		// Token: 0x020000B3 RID: 179
		protected struct CharacterSubstitution
		{
			// Token: 0x060006F0 RID: 1776 RVA: 0x0003C4D0 File Offset: 0x0003A6D0
			public CharacterSubstitution(int index, uint unicode)
			{
				this.index = index;
				this.unicode = unicode;
			}

			// Token: 0x04000679 RID: 1657
			public int index;

			// Token: 0x0400067A RID: 1658
			public uint unicode;
		}

		// Token: 0x020000B4 RID: 180
		internal enum TextInputSources
		{
			// Token: 0x0400067C RID: 1660
			TextInputBox,
			// Token: 0x0400067D RID: 1661
			SetText,
			// Token: 0x0400067E RID: 1662
			SetTextArray,
			// Token: 0x0400067F RID: 1663
			TextString
		}

		// Token: 0x020000B5 RID: 181
		[DebuggerDisplay("Unicode ({unicode})  '{(char)unicode}'")]
		internal struct TextProcessingElement
		{
			// Token: 0x04000680 RID: 1664
			public TextProcessingElementType elementType;

			// Token: 0x04000681 RID: 1665
			public uint unicode;

			// Token: 0x04000682 RID: 1666
			public int stringIndex;

			// Token: 0x04000683 RID: 1667
			public int length;
		}

		// Token: 0x020000B6 RID: 182
		protected struct SpecialCharacter
		{
			// Token: 0x060006F1 RID: 1777 RVA: 0x0003C4E0 File Offset: 0x0003A6E0
			public SpecialCharacter(TMP_Character character, int materialIndex)
			{
				this.character = character;
				this.fontAsset = character.textAsset as TMP_FontAsset;
				this.material = ((this.fontAsset != null) ? this.fontAsset.material : null);
				this.materialIndex = materialIndex;
			}

			// Token: 0x04000684 RID: 1668
			public TMP_Character character;

			// Token: 0x04000685 RID: 1669
			public TMP_FontAsset fontAsset;

			// Token: 0x04000686 RID: 1670
			public Material material;

			// Token: 0x04000687 RID: 1671
			public int materialIndex;
		}

		// Token: 0x020000B7 RID: 183
		private struct TextBackingContainer
		{
			// Token: 0x1700019F RID: 415
			// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0003C52E File Offset: 0x0003A72E
			public uint[] Text
			{
				get
				{
					return this.m_Array;
				}
			}

			// Token: 0x170001A0 RID: 416
			// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0003C536 File Offset: 0x0003A736
			public int Capacity
			{
				get
				{
					return this.m_Array.Length;
				}
			}

			// Token: 0x170001A1 RID: 417
			// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0003C540 File Offset: 0x0003A740
			// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0003C548 File Offset: 0x0003A748
			public int Count
			{
				get
				{
					return this.m_Index;
				}
				set
				{
					this.m_Index = value;
				}
			}

			// Token: 0x170001A2 RID: 418
			public uint this[int index]
			{
				get
				{
					return this.m_Array[index];
				}
				set
				{
					if (index >= this.m_Array.Length)
					{
						this.Resize(index);
					}
					this.m_Array[index] = value;
				}
			}

			// Token: 0x060006F8 RID: 1784 RVA: 0x0003C578 File Offset: 0x0003A778
			public TextBackingContainer(int size)
			{
				this.m_Array = new uint[size];
				this.m_Index = 0;
			}

			// Token: 0x060006F9 RID: 1785 RVA: 0x0003C58D File Offset: 0x0003A78D
			public void Resize(int size)
			{
				size = Mathf.NextPowerOfTwo(size + 1);
				Array.Resize<uint>(ref this.m_Array, size);
			}

			// Token: 0x04000688 RID: 1672
			private uint[] m_Array;

			// Token: 0x04000689 RID: 1673
			private int m_Index;
		}
	}
}
