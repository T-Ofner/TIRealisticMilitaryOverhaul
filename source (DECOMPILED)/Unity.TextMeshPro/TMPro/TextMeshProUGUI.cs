using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x02000080 RID: 128
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(CanvasRenderer))]
	[AddComponentMenu("UI/TextMeshPro - Text (UI)", 11)]
	[ExecuteAlways]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.2")]
	public class TextMeshProUGUI : TMP_Text, ILayoutElement
	{
		// Token: 0x0600060E RID: 1550 RVA: 0x00030950 File Offset: 0x0002EB50
		protected override void Awake()
		{
			this.m_canvas = base.canvas;
			this.m_isOrthographic = true;
			this.m_rectTransform = base.gameObject.GetComponent<RectTransform>();
			if (this.m_rectTransform == null)
			{
				this.m_rectTransform = base.gameObject.AddComponent<RectTransform>();
			}
			this.m_canvasRenderer = base.GetComponent<CanvasRenderer>();
			if (this.m_canvasRenderer == null)
			{
				this.m_canvasRenderer = base.gameObject.AddComponent<CanvasRenderer>();
			}
			if (this.m_mesh == null)
			{
				this.m_mesh = new Mesh();
				this.m_mesh.hideFlags = HideFlags.HideAndDontSave;
				this.m_textInfo = new TMP_TextInfo(this);
			}
			base.LoadDefaultSettings();
			this.LoadFontAsset();
			if (this.m_TextProcessingArray == null)
			{
				this.m_TextProcessingArray = new TMP_Text.TextProcessingElement[this.m_max_characters];
			}
			this.m_cached_TextElement = new TMP_Character();
			this.m_isFirstAllocation = true;
			this.m_havePropertiesChanged = true;
			this.m_isAwake = true;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00030A44 File Offset: 0x0002EC44
		protected override void OnEnable()
		{
			if (!this.m_isAwake)
			{
				return;
			}
			if (!this.m_isRegisteredForEvents)
			{
				this.m_isRegisteredForEvents = true;
			}
			this.m_canvas = this.GetCanvas();
			this.SetActiveSubMeshes(true);
			GraphicRegistry.RegisterGraphicForCanvas(this.m_canvas, this);
			if (!this.m_IsTextObjectScaleStatic)
			{
				TMP_UpdateManager.RegisterTextObjectForUpdate(this);
			}
			this.ComputeMarginSize();
			this.SetAllDirty();
			this.RecalculateClipping();
			this.RecalculateMasking();
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00030AB0 File Offset: 0x0002ECB0
		protected override void OnDisable()
		{
			if (!this.m_isAwake)
			{
				return;
			}
			GraphicRegistry.UnregisterGraphicForCanvas(this.m_canvas, this);
			CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
			TMP_UpdateManager.UnRegisterTextObjectForUpdate(this);
			if (this.m_canvasRenderer != null)
			{
				this.m_canvasRenderer.Clear();
			}
			this.SetActiveSubMeshes(false);
			LayoutRebuilder.MarkLayoutForRebuild(this.m_rectTransform);
			this.RecalculateClipping();
			this.RecalculateMasking();
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00030B18 File Offset: 0x0002ED18
		protected override void OnDestroy()
		{
			GraphicRegistry.UnregisterGraphicForCanvas(this.m_canvas, this);
			TMP_UpdateManager.UnRegisterTextObjectForUpdate(this);
			if (this.m_mesh != null)
			{
				global::UnityEngine.Object.DestroyImmediate(this.m_mesh);
			}
			if (this.m_MaskMaterial != null)
			{
				TMP_MaterialManager.ReleaseStencilMaterial(this.m_MaskMaterial);
				this.m_MaskMaterial = null;
			}
			this.m_isRegisteredForEvents = false;
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00030B78 File Offset: 0x0002ED78
		protected override void LoadFontAsset()
		{
			ShaderUtilities.GetShaderPropertyIDs();
			if (this.m_fontAsset == null)
			{
				if (TMP_Settings.defaultFontAsset != null)
				{
					this.m_fontAsset = TMP_Settings.defaultFontAsset;
				}
				if (this.m_fontAsset == null)
				{
					Debug.LogWarning("The LiberationSans SDF Font Asset was not found. There is no Font Asset assigned to " + base.gameObject.name + ".", this);
					return;
				}
				if (this.m_fontAsset.characterLookupTable == null)
				{
					Debug.Log("Dictionary is Null!");
				}
				this.m_sharedMaterial = this.m_fontAsset.material;
			}
			else
			{
				if (this.m_fontAsset.characterLookupTable == null)
				{
					this.m_fontAsset.ReadFontAssetDefinition();
				}
				if (this.m_sharedMaterial == null && this.m_baseMaterial != null)
				{
					this.m_sharedMaterial = this.m_baseMaterial;
					this.m_baseMaterial = null;
				}
				if (this.m_sharedMaterial == null || this.m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex) == null || this.m_fontAsset.atlasTexture.GetInstanceID() != this.m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
				{
					if (this.m_fontAsset.material == null)
					{
						Debug.LogWarning(string.Concat(new string[]
						{
							"The Font Atlas Texture of the Font Asset ",
							this.m_fontAsset.name,
							" assigned to ",
							base.gameObject.name,
							" is missing."
						}), this);
					}
					else
					{
						this.m_sharedMaterial = this.m_fontAsset.material;
					}
				}
			}
			base.GetSpecialCharacters(this.m_fontAsset);
			this.m_padding = this.GetPaddingForMaterial();
			this.SetMaterialDirty();
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00030D2C File Offset: 0x0002EF2C
		private Canvas GetCanvas()
		{
			Canvas canvas = null;
			List<Canvas> list = TMP_ListPool<Canvas>.Get();
			base.gameObject.GetComponentsInParent<Canvas>(false, list);
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].isActiveAndEnabled)
					{
						canvas = list[i];
						break;
					}
				}
			}
			TMP_ListPool<Canvas>.Release(list);
			return canvas;
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00030D88 File Offset: 0x0002EF88
		private void UpdateEnvMapMatrix()
		{
			if (!this.m_sharedMaterial.HasProperty(ShaderUtilities.ID_EnvMap) || this.m_sharedMaterial.GetTexture(ShaderUtilities.ID_EnvMap) == null)
			{
				return;
			}
			Vector3 vector = this.m_sharedMaterial.GetVector(ShaderUtilities.ID_EnvMatrixRotation);
			this.m_EnvMapMatrix = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(vector), Vector3.one);
			this.m_sharedMaterial.SetMatrix(ShaderUtilities.ID_EnvMatrix, this.m_EnvMapMatrix);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00030E08 File Offset: 0x0002F008
		private void EnableMasking()
		{
			if (this.m_fontMaterial == null)
			{
				this.m_fontMaterial = this.CreateMaterialInstance(this.m_sharedMaterial);
				this.m_canvasRenderer.SetMaterial(this.m_fontMaterial, this.m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex));
			}
			this.m_sharedMaterial = this.m_fontMaterial;
			if (this.m_sharedMaterial.HasProperty(ShaderUtilities.ID_ClipRect))
			{
				this.m_sharedMaterial.EnableKeyword(ShaderUtilities.Keyword_MASK_SOFT);
				this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_HARD);
				this.m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_TEX);
				this.UpdateMask();
			}
			this.m_isMaskingEnabled = true;
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00030EB1 File Offset: 0x0002F0B1
		private void DisableMasking()
		{
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00030EB4 File Offset: 0x0002F0B4
		private void UpdateMask()
		{
			if (this.m_rectTransform != null)
			{
				if (!ShaderUtilities.isInitialized)
				{
					ShaderUtilities.GetShaderPropertyIDs();
				}
				this.m_isScrollRegionSet = true;
				float num = Mathf.Min(Mathf.Min(this.m_margin.x, this.m_margin.z), this.m_sharedMaterial.GetFloat(ShaderUtilities.ID_MaskSoftnessX));
				float num2 = Mathf.Min(Mathf.Min(this.m_margin.y, this.m_margin.w), this.m_sharedMaterial.GetFloat(ShaderUtilities.ID_MaskSoftnessY));
				num = ((num > 0f) ? num : 0f);
				num2 = ((num2 > 0f) ? num2 : 0f);
				float num3 = (this.m_rectTransform.rect.width - Mathf.Max(this.m_margin.x, 0f) - Mathf.Max(this.m_margin.z, 0f)) / 2f + num;
				float num4 = (this.m_rectTransform.rect.height - Mathf.Max(this.m_margin.y, 0f) - Mathf.Max(this.m_margin.w, 0f)) / 2f + num2;
				Vector2 vector = this.m_rectTransform.localPosition + new Vector3((0.5f - this.m_rectTransform.pivot.x) * this.m_rectTransform.rect.width + (Mathf.Max(this.m_margin.x, 0f) - Mathf.Max(this.m_margin.z, 0f)) / 2f, (0.5f - this.m_rectTransform.pivot.y) * this.m_rectTransform.rect.height + (-Mathf.Max(this.m_margin.y, 0f) + Mathf.Max(this.m_margin.w, 0f)) / 2f);
				Vector4 vector2 = new Vector4(vector.x, vector.y, num3, num4);
				this.m_sharedMaterial.SetVector(ShaderUtilities.ID_ClipRect, vector2);
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x000310FC File Offset: 0x0002F2FC
		protected override Material GetMaterial(Material mat)
		{
			ShaderUtilities.GetShaderPropertyIDs();
			if (this.m_fontMaterial == null || this.m_fontMaterial.GetInstanceID() != mat.GetInstanceID())
			{
				this.m_fontMaterial = this.CreateMaterialInstance(mat);
			}
			this.m_sharedMaterial = this.m_fontMaterial;
			this.m_padding = this.GetPaddingForMaterial();
			this.m_ShouldRecalculateStencil = true;
			this.SetVerticesDirty();
			this.SetMaterialDirty();
			return this.m_sharedMaterial;
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00031170 File Offset: 0x0002F370
		protected override Material[] GetMaterials(Material[] mats)
		{
			int materialCount = this.m_textInfo.materialCount;
			if (this.m_fontMaterials == null)
			{
				this.m_fontMaterials = new Material[materialCount];
			}
			else if (this.m_fontMaterials.Length != materialCount)
			{
				TMP_TextInfo.Resize<Material>(ref this.m_fontMaterials, materialCount, false);
			}
			for (int i = 0; i < materialCount; i++)
			{
				if (i == 0)
				{
					this.m_fontMaterials[i] = base.fontMaterial;
				}
				else
				{
					this.m_fontMaterials[i] = this.m_subTextObjects[i].material;
				}
			}
			this.m_fontSharedMaterials = this.m_fontMaterials;
			return this.m_fontMaterials;
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x000311FD File Offset: 0x0002F3FD
		protected override void SetSharedMaterial(Material mat)
		{
			this.m_sharedMaterial = mat;
			this.m_padding = this.GetPaddingForMaterial();
			this.SetMaterialDirty();
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00031218 File Offset: 0x0002F418
		protected override Material[] GetSharedMaterials()
		{
			int materialCount = this.m_textInfo.materialCount;
			if (this.m_fontSharedMaterials == null)
			{
				this.m_fontSharedMaterials = new Material[materialCount];
			}
			else if (this.m_fontSharedMaterials.Length != materialCount)
			{
				TMP_TextInfo.Resize<Material>(ref this.m_fontSharedMaterials, materialCount, false);
			}
			for (int i = 0; i < materialCount; i++)
			{
				if (i == 0)
				{
					this.m_fontSharedMaterials[i] = this.m_sharedMaterial;
				}
				else
				{
					this.m_fontSharedMaterials[i] = this.m_subTextObjects[i].sharedMaterial;
				}
			}
			return this.m_fontSharedMaterials;
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0003129C File Offset: 0x0002F49C
		protected override void SetSharedMaterials(Material[] materials)
		{
			int materialCount = this.m_textInfo.materialCount;
			if (this.m_fontSharedMaterials == null)
			{
				this.m_fontSharedMaterials = new Material[materialCount];
			}
			else if (this.m_fontSharedMaterials.Length != materialCount)
			{
				TMP_TextInfo.Resize<Material>(ref this.m_fontSharedMaterials, materialCount, false);
			}
			for (int i = 0; i < materialCount; i++)
			{
				if (i == 0)
				{
					if (!(materials[i].GetTexture(ShaderUtilities.ID_MainTex) == null) && materials[i].GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID() == this.m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
					{
						this.m_sharedMaterial = (this.m_fontSharedMaterials[i] = materials[i]);
						this.m_padding = this.GetPaddingForMaterial(this.m_sharedMaterial);
					}
				}
				else if (!(materials[i].GetTexture(ShaderUtilities.ID_MainTex) == null) && materials[i].GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID() == this.m_subTextObjects[i].sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID() && this.m_subTextObjects[i].isDefaultMaterial)
				{
					this.m_subTextObjects[i].sharedMaterial = (this.m_fontSharedMaterials[i] = materials[i]);
				}
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x000313D4 File Offset: 0x0002F5D4
		protected override void SetOutlineThickness(float thickness)
		{
			if (this.m_fontMaterial != null && this.m_sharedMaterial.GetInstanceID() != this.m_fontMaterial.GetInstanceID())
			{
				this.m_sharedMaterial = this.m_fontMaterial;
				this.m_canvasRenderer.SetMaterial(this.m_sharedMaterial, this.m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex));
			}
			else if (this.m_fontMaterial == null)
			{
				this.m_fontMaterial = this.CreateMaterialInstance(this.m_sharedMaterial);
				this.m_sharedMaterial = this.m_fontMaterial;
				this.m_canvasRenderer.SetMaterial(this.m_sharedMaterial, this.m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex));
			}
			thickness = Mathf.Clamp01(thickness);
			this.m_sharedMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, thickness);
			this.m_padding = this.GetPaddingForMaterial();
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x000314A8 File Offset: 0x0002F6A8
		protected override void SetFaceColor(Color32 color)
		{
			if (this.m_fontMaterial == null)
			{
				this.m_fontMaterial = this.CreateMaterialInstance(this.m_sharedMaterial);
			}
			this.m_sharedMaterial = this.m_fontMaterial;
			this.m_padding = this.GetPaddingForMaterial();
			this.m_sharedMaterial.SetColor(ShaderUtilities.ID_FaceColor, color);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00031504 File Offset: 0x0002F704
		protected override void SetOutlineColor(Color32 color)
		{
			if (this.m_fontMaterial == null)
			{
				this.m_fontMaterial = this.CreateMaterialInstance(this.m_sharedMaterial);
			}
			this.m_sharedMaterial = this.m_fontMaterial;
			this.m_padding = this.GetPaddingForMaterial();
			this.m_sharedMaterial.SetColor(ShaderUtilities.ID_OutlineColor, color);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0003155F File Offset: 0x0002F75F
		protected override void SetShaderDepth()
		{
			if (this.m_canvas == null || this.m_sharedMaterial == null)
			{
				return;
			}
			if (this.m_canvas.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				bool isOverlay = this.m_isOverlay;
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00031594 File Offset: 0x0002F794
		protected override void SetCulling()
		{
			if (this.m_isCullingEnabled)
			{
				Material material = this.materialForRendering;
				if (material != null)
				{
					material.SetFloat("_CullMode", 2f);
				}
				for (int i = 1; i < this.m_subTextObjects.Length; i++)
				{
					if (!(this.m_subTextObjects[i] != null))
					{
						return;
					}
					material = this.m_subTextObjects[i].materialForRendering;
					if (material != null)
					{
						material.SetFloat(ShaderUtilities.ShaderTag_CullMode, 2f);
					}
				}
			}
			else
			{
				Material material2 = this.materialForRendering;
				if (material2 != null)
				{
					material2.SetFloat("_CullMode", 0f);
				}
				int num = 1;
				while (num < this.m_subTextObjects.Length && this.m_subTextObjects[num] != null)
				{
					material2 = this.m_subTextObjects[num].materialForRendering;
					if (material2 != null)
					{
						material2.SetFloat(ShaderUtilities.ShaderTag_CullMode, 0f);
					}
					num++;
				}
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0003167E File Offset: 0x0002F87E
		private void SetPerspectiveCorrection()
		{
			if (this.m_isOrthographic)
			{
				this.m_sharedMaterial.SetFloat(ShaderUtilities.ID_PerspectiveFilter, 0f);
				return;
			}
			this.m_sharedMaterial.SetFloat(ShaderUtilities.ID_PerspectiveFilter, 0.875f);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000316B3 File Offset: 0x0002F8B3
		private void SetMeshArrays(int size)
		{
			this.m_textInfo.meshInfo[0].ResizeMeshInfo(size);
			this.m_canvasRenderer.SetMesh(this.m_textInfo.meshInfo[0].mesh);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x000316F0 File Offset: 0x0002F8F0
		internal override int SetArraySizes(TMP_Text.TextProcessingElement[] textProcessingArray)
		{
			int num = 0;
			this.m_totalCharacterCount = 0;
			this.m_isUsingBold = false;
			this.m_isTextLayoutPhase = false;
			this.tag_NoParsing = false;
			this.m_FontStyleInternal = this.m_fontStyle;
			this.m_fontStyleStack.Clear();
			this.m_FontWeightInternal = (((this.m_FontStyleInternal & FontStyles.Bold) == FontStyles.Bold) ? FontWeight.Bold : this.m_fontWeight);
			this.m_FontWeightStack.SetDefault(this.m_FontWeightInternal);
			this.m_currentFontAsset = this.m_fontAsset;
			this.m_currentMaterial = this.m_sharedMaterial;
			this.m_currentMaterialIndex = 0;
			TMP_Text.m_materialReferenceStack.SetDefault(new MaterialReference(this.m_currentMaterialIndex, this.m_currentFontAsset, null, this.m_currentMaterial, this.m_padding));
			TMP_Text.m_materialReferenceIndexLookup.Clear();
			MaterialReference.AddMaterialReference(this.m_currentMaterial, this.m_currentFontAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
			if (this.m_textInfo == null)
			{
				this.m_textInfo = new TMP_TextInfo(this.m_InternalTextProcessingArraySize);
			}
			else if (this.m_textInfo.characterInfo.Length < this.m_InternalTextProcessingArraySize)
			{
				TMP_TextInfo.Resize<TMP_CharacterInfo>(ref this.m_textInfo.characterInfo, this.m_InternalTextProcessingArraySize, false);
			}
			this.m_textElementType = TMP_TextElementType.Character;
			if (this.m_overflowMode == TextOverflowModes.Ellipsis)
			{
				base.GetEllipsisSpecialCharacter(this.m_currentFontAsset);
				if (this.m_Ellipsis.character != null)
				{
					if (this.m_Ellipsis.fontAsset.GetInstanceID() != this.m_currentFontAsset.GetInstanceID())
					{
						if (TMP_Settings.matchMaterialPreset && this.m_currentMaterial.GetInstanceID() != this.m_Ellipsis.fontAsset.material.GetInstanceID())
						{
							this.m_Ellipsis.material = TMP_MaterialManager.GetFallbackMaterial(this.m_currentMaterial, this.m_Ellipsis.fontAsset.material);
						}
						else
						{
							this.m_Ellipsis.material = this.m_Ellipsis.fontAsset.material;
						}
						this.m_Ellipsis.materialIndex = MaterialReference.AddMaterialReference(this.m_Ellipsis.material, this.m_Ellipsis.fontAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
						TMP_Text.m_materialReferences[this.m_Ellipsis.materialIndex].referenceCount = 0;
					}
				}
				else
				{
					this.m_overflowMode = TextOverflowModes.Truncate;
					if (!TMP_Settings.warningsDisabled)
					{
						Debug.LogWarning("The character used for Ellipsis is not available in font asset [" + this.m_currentFontAsset.name + "] or any potential fallbacks. Switching Text Overflow mode to Truncate.", this);
					}
				}
			}
			bool flag = this.m_ActiveFontFeatures.Contains(OTL_FeatureTag.liga);
			if (this.m_overflowMode == TextOverflowModes.Linked && this.m_linkedTextComponent != null && !this.m_isCalculatingPreferredValues)
			{
				TMP_Text tmp_Text = this.m_linkedTextComponent;
				while (tmp_Text != null)
				{
					tmp_Text.text = string.Empty;
					tmp_Text.ClearMesh();
					tmp_Text.textInfo.Clear();
					tmp_Text = tmp_Text.linkedTextComponent;
				}
			}
			int num2 = 0;
			while (num2 < textProcessingArray.Length && textProcessingArray[num2].unicode != 0U)
			{
				if (this.m_textInfo.characterInfo == null || this.m_totalCharacterCount >= this.m_textInfo.characterInfo.Length)
				{
					TMP_TextInfo.Resize<TMP_CharacterInfo>(ref this.m_textInfo.characterInfo, this.m_totalCharacterCount + 1, true);
				}
				uint num3 = textProcessingArray[num2].unicode;
				if (!this.m_isRichText || num3 != 60U)
				{
					goto IL_04AA;
				}
				int currentMaterialIndex = this.m_currentMaterialIndex;
				int num4;
				if (!base.ValidateHtmlTag(textProcessingArray, num2 + 1, out num4))
				{
					goto IL_04AA;
				}
				int stringIndex = textProcessingArray[num2].stringIndex;
				num2 = num4;
				if ((this.m_FontStyleInternal & FontStyles.Bold) == FontStyles.Bold)
				{
					this.m_isUsingBold = true;
				}
				if (this.m_textElementType == TMP_TextElementType.Sprite)
				{
					MaterialReference[] materialReferences = TMP_Text.m_materialReferences;
					int currentMaterialIndex2 = this.m_currentMaterialIndex;
					materialReferences[currentMaterialIndex2].referenceCount = materialReferences[currentMaterialIndex2].referenceCount + 1;
					this.m_textInfo.characterInfo[this.m_totalCharacterCount].character = (char)(57344 + this.m_spriteIndex);
					this.m_textInfo.characterInfo[this.m_totalCharacterCount].fontAsset = this.m_currentFontAsset;
					this.m_textInfo.characterInfo[this.m_totalCharacterCount].materialReferenceIndex = this.m_currentMaterialIndex;
					this.m_textInfo.characterInfo[this.m_totalCharacterCount].textElement = this.m_currentSpriteAsset.spriteCharacterTable[this.m_spriteIndex];
					this.m_textInfo.characterInfo[this.m_totalCharacterCount].elementType = this.m_textElementType;
					this.m_textInfo.characterInfo[this.m_totalCharacterCount].index = stringIndex;
					this.m_textInfo.characterInfo[this.m_totalCharacterCount].stringLength = textProcessingArray[num2].stringIndex - stringIndex + 1;
					this.m_textElementType = TMP_TextElementType.Character;
					this.m_currentMaterialIndex = currentMaterialIndex;
					num++;
					this.m_totalCharacterCount++;
				}
				IL_0CC2:
				num2++;
				continue;
				IL_04AA:
				bool flag2 = false;
				TMP_FontAsset currentFontAsset = this.m_currentFontAsset;
				Material currentMaterial = this.m_currentMaterial;
				int currentMaterialIndex3 = this.m_currentMaterialIndex;
				if (this.m_textElementType == TMP_TextElementType.Character)
				{
					if ((this.m_FontStyleInternal & FontStyles.UpperCase) == FontStyles.UpperCase)
					{
						if (char.IsLower((char)num3))
						{
							num3 = (uint)char.ToUpper((char)num3);
						}
					}
					else if ((this.m_FontStyleInternal & FontStyles.LowerCase) == FontStyles.LowerCase)
					{
						if (char.IsUpper((char)num3))
						{
							num3 = (uint)char.ToLower((char)num3);
						}
					}
					else if ((this.m_FontStyleInternal & FontStyles.SmallCaps) == FontStyles.SmallCaps && char.IsLower((char)num3))
					{
						num3 = (uint)char.ToUpper((char)num3);
					}
				}
				bool flag3;
				TMP_TextElement tmp_TextElement = base.GetTextElement(num3, this.m_currentFontAsset, this.m_FontStyleInternal, this.m_FontWeightInternal, out flag3);
				if (tmp_TextElement == null)
				{
					base.DoMissingGlyphCallback((int)num3, textProcessingArray[num2].stringIndex, this.m_currentFontAsset);
					uint num5 = num3;
					num3 = (textProcessingArray[num2].unicode = (uint)((TMP_Settings.missingGlyphCharacter == 0) ? 9633 : TMP_Settings.missingGlyphCharacter));
					tmp_TextElement = TMP_FontAssetUtilities.GetCharacterFromFontAsset(num3, this.m_currentFontAsset, true, this.m_FontStyleInternal, this.m_FontWeightInternal, out flag3);
					if (tmp_TextElement == null && TMP_Settings.fallbackFontAssets != null && TMP_Settings.fallbackFontAssets.Count > 0)
					{
						tmp_TextElement = TMP_FontAssetUtilities.GetCharacterFromFontAssets(num3, this.m_currentFontAsset, TMP_Settings.fallbackFontAssets, true, this.m_FontStyleInternal, this.m_FontWeightInternal, out flag3);
					}
					if (tmp_TextElement == null && TMP_Settings.defaultFontAsset != null)
					{
						tmp_TextElement = TMP_FontAssetUtilities.GetCharacterFromFontAsset(num3, TMP_Settings.defaultFontAsset, true, this.m_FontStyleInternal, this.m_FontWeightInternal, out flag3);
					}
					if (tmp_TextElement == null)
					{
						num3 = (textProcessingArray[num2].unicode = 32U);
						tmp_TextElement = TMP_FontAssetUtilities.GetCharacterFromFontAsset(num3, this.m_currentFontAsset, true, this.m_FontStyleInternal, this.m_FontWeightInternal, out flag3);
					}
					if (tmp_TextElement == null)
					{
						num3 = (textProcessingArray[num2].unicode = 3U);
						tmp_TextElement = TMP_FontAssetUtilities.GetCharacterFromFontAsset(num3, this.m_currentFontAsset, true, this.m_FontStyleInternal, this.m_FontWeightInternal, out flag3);
					}
					if (!TMP_Settings.warningsDisabled)
					{
						Debug.LogWarning((num5 > 65535U) ? string.Format("The character with Unicode value \\U{0:X8} was not found in the [{1}] font asset or any potential fallbacks. It was replaced by Unicode character \\u{2:X4} in text object [{3}].", new object[]
						{
							num5,
							this.m_fontAsset.name,
							tmp_TextElement.unicode,
							base.name
						}) : string.Format("The character with Unicode value \\u{0:X4} was not found in the [{1}] font asset or any potential fallbacks. It was replaced by Unicode character \\u{2:X4} in text object [{3}].", new object[]
						{
							num5,
							this.m_fontAsset.name,
							tmp_TextElement.unicode,
							base.name
						}), this);
					}
				}
				this.m_textInfo.characterInfo[this.m_totalCharacterCount].alternativeGlyph = null;
				if (tmp_TextElement.elementType == TextElementType.Character)
				{
					if (tmp_TextElement.textAsset.instanceID != this.m_currentFontAsset.instanceID)
					{
						flag2 = true;
						this.m_currentFontAsset = tmp_TextElement.textAsset as TMP_FontAsset;
					}
					uint num6 = ((num2 + 1 < textProcessingArray.Length) ? textProcessingArray[num2 + 1].unicode : 0U);
					if (num6 >= 65024U && num6 <= 65039U)
					{
						uint glyphVariantIndex = this.m_currentFontAsset.GetGlyphVariantIndex(num3, num6);
						Glyph glyph;
						if (glyphVariantIndex != 0U && this.m_currentFontAsset.TryAddGlyphInternal(glyphVariantIndex, out glyph))
						{
							this.m_textInfo.characterInfo[this.m_totalCharacterCount].alternativeGlyph = glyph;
						}
						textProcessingArray[num2 + 1].unicode = 26U;
						num2++;
					}
					List<LigatureSubstitutionRecord> list;
					if (flag && this.m_currentFontAsset.fontFeatureTable.m_LigatureSubstitutionRecordLookup.TryGetValue(tmp_TextElement.glyphIndex, out list))
					{
						if (list == null)
						{
							break;
						}
						for (int i = 0; i < list.Count; i++)
						{
							LigatureSubstitutionRecord ligatureSubstitutionRecord = list[i];
							int num7 = ligatureSubstitutionRecord.componentGlyphIDs.Length;
							uint num8 = ligatureSubstitutionRecord.ligatureGlyphID;
							for (int j = 1; j < num7; j++)
							{
								uint unicode = textProcessingArray[num2 + j].unicode;
								if (this.m_currentFontAsset.GetGlyphIndex(unicode) != ligatureSubstitutionRecord.componentGlyphIDs[j])
								{
									num8 = 0U;
									break;
								}
							}
							Glyph glyph2;
							if (num8 != 0U && this.m_currentFontAsset.TryAddGlyphInternal(num8, out glyph2))
							{
								this.m_textInfo.characterInfo[this.m_totalCharacterCount].alternativeGlyph = glyph2;
								for (int k = 0; k < num7; k++)
								{
									if (k == 0)
									{
										textProcessingArray[num2 + k].length = num7;
									}
									else
									{
										textProcessingArray[num2 + k].unicode = 26U;
									}
								}
								num2 += num7 - 1;
								break;
							}
						}
					}
				}
				this.m_textInfo.characterInfo[this.m_totalCharacterCount].elementType = TMP_TextElementType.Character;
				this.m_textInfo.characterInfo[this.m_totalCharacterCount].textElement = tmp_TextElement;
				this.m_textInfo.characterInfo[this.m_totalCharacterCount].isUsingAlternateTypeface = flag3;
				this.m_textInfo.characterInfo[this.m_totalCharacterCount].character = (char)num3;
				this.m_textInfo.characterInfo[this.m_totalCharacterCount].index = textProcessingArray[num2].stringIndex;
				this.m_textInfo.characterInfo[this.m_totalCharacterCount].stringLength = textProcessingArray[num2].length;
				this.m_textInfo.characterInfo[this.m_totalCharacterCount].fontAsset = this.m_currentFontAsset;
				if (tmp_TextElement.elementType == TextElementType.Sprite)
				{
					TMP_SpriteAsset tmp_SpriteAsset = tmp_TextElement.textAsset as TMP_SpriteAsset;
					this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(tmp_SpriteAsset.material, tmp_SpriteAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
					MaterialReference[] materialReferences2 = TMP_Text.m_materialReferences;
					int currentMaterialIndex4 = this.m_currentMaterialIndex;
					materialReferences2[currentMaterialIndex4].referenceCount = materialReferences2[currentMaterialIndex4].referenceCount + 1;
					this.m_textInfo.characterInfo[this.m_totalCharacterCount].elementType = TMP_TextElementType.Sprite;
					this.m_textInfo.characterInfo[this.m_totalCharacterCount].materialReferenceIndex = this.m_currentMaterialIndex;
					this.m_textElementType = TMP_TextElementType.Character;
					this.m_currentMaterialIndex = currentMaterialIndex3;
					num++;
					this.m_totalCharacterCount++;
					goto IL_0CC2;
				}
				if (flag2 && this.m_currentFontAsset.instanceID != this.m_fontAsset.instanceID)
				{
					if (TMP_Settings.matchMaterialPreset)
					{
						this.m_currentMaterial = TMP_MaterialManager.GetFallbackMaterial(this.m_currentMaterial, this.m_currentFontAsset.material);
					}
					else
					{
						this.m_currentMaterial = this.m_currentFontAsset.material;
					}
					this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, this.m_currentFontAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
				}
				if (tmp_TextElement != null && tmp_TextElement.glyph.atlasIndex > 0)
				{
					this.m_currentMaterial = TMP_MaterialManager.GetFallbackMaterial(this.m_currentFontAsset, this.m_currentMaterial, tmp_TextElement.glyph.atlasIndex);
					this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, this.m_currentFontAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
					flag2 = true;
				}
				if (!char.IsWhiteSpace((char)num3) && num3 != 8203U)
				{
					if (TMP_Text.m_materialReferences[this.m_currentMaterialIndex].referenceCount < 16383)
					{
						MaterialReference[] materialReferences3 = TMP_Text.m_materialReferences;
						int currentMaterialIndex5 = this.m_currentMaterialIndex;
						materialReferences3[currentMaterialIndex5].referenceCount = materialReferences3[currentMaterialIndex5].referenceCount + 1;
					}
					else
					{
						this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(new Material(this.m_currentMaterial), this.m_currentFontAsset, ref TMP_Text.m_materialReferences, TMP_Text.m_materialReferenceIndexLookup);
						MaterialReference[] materialReferences4 = TMP_Text.m_materialReferences;
						int currentMaterialIndex6 = this.m_currentMaterialIndex;
						materialReferences4[currentMaterialIndex6].referenceCount = materialReferences4[currentMaterialIndex6].referenceCount + 1;
					}
				}
				this.m_textInfo.characterInfo[this.m_totalCharacterCount].material = this.m_currentMaterial;
				this.m_textInfo.characterInfo[this.m_totalCharacterCount].materialReferenceIndex = this.m_currentMaterialIndex;
				TMP_Text.m_materialReferences[this.m_currentMaterialIndex].isFallbackMaterial = flag2;
				if (flag2)
				{
					TMP_Text.m_materialReferences[this.m_currentMaterialIndex].fallbackMaterial = currentMaterial;
					this.m_currentFontAsset = currentFontAsset;
					this.m_currentMaterial = currentMaterial;
					this.m_currentMaterialIndex = currentMaterialIndex3;
				}
				this.m_totalCharacterCount++;
				goto IL_0CC2;
			}
			if (this.m_isCalculatingPreferredValues)
			{
				this.m_isCalculatingPreferredValues = false;
				return this.m_totalCharacterCount;
			}
			this.m_textInfo.spriteCount = num;
			int num9 = (this.m_textInfo.materialCount = TMP_Text.m_materialReferenceIndexLookup.Count);
			if (num9 > this.m_textInfo.meshInfo.Length)
			{
				TMP_TextInfo.Resize<TMP_MeshInfo>(ref this.m_textInfo.meshInfo, num9, false);
			}
			if (num9 > this.m_subTextObjects.Length)
			{
				TMP_TextInfo.Resize<TMP_SubMeshUI>(ref this.m_subTextObjects, Mathf.NextPowerOfTwo(num9 + 1));
			}
			if (this.m_VertexBufferAutoSizeReduction && this.m_textInfo.characterInfo.Length - this.m_totalCharacterCount > 256)
			{
				TMP_TextInfo.Resize<TMP_CharacterInfo>(ref this.m_textInfo.characterInfo, Mathf.Max(this.m_totalCharacterCount + 1, 256), true);
			}
			for (int l = 0; l < num9; l++)
			{
				if (l > 0)
				{
					if (this.m_subTextObjects[l] == null)
					{
						this.m_subTextObjects[l] = TMP_SubMeshUI.AddSubTextObject(this, TMP_Text.m_materialReferences[l]);
						this.m_textInfo.meshInfo[l].vertices = null;
					}
					if (this.m_rectTransform.pivot != this.m_subTextObjects[l].rectTransform.pivot)
					{
						this.m_subTextObjects[l].rectTransform.pivot = this.m_rectTransform.pivot;
					}
					if (this.m_subTextObjects[l].sharedMaterial == null || this.m_subTextObjects[l].sharedMaterial.GetInstanceID() != TMP_Text.m_materialReferences[l].material.GetInstanceID())
					{
						this.m_subTextObjects[l].sharedMaterial = TMP_Text.m_materialReferences[l].material;
						this.m_subTextObjects[l].fontAsset = TMP_Text.m_materialReferences[l].fontAsset;
						this.m_subTextObjects[l].spriteAsset = TMP_Text.m_materialReferences[l].spriteAsset;
					}
					if (TMP_Text.m_materialReferences[l].isFallbackMaterial)
					{
						this.m_subTextObjects[l].fallbackMaterial = TMP_Text.m_materialReferences[l].material;
						this.m_subTextObjects[l].fallbackSourceMaterial = TMP_Text.m_materialReferences[l].fallbackMaterial;
					}
				}
				int referenceCount = TMP_Text.m_materialReferences[l].referenceCount;
				if (this.m_textInfo.meshInfo[l].vertices == null || this.m_textInfo.meshInfo[l].vertices.Length < referenceCount * 4)
				{
					if (this.m_textInfo.meshInfo[l].vertices == null)
					{
						if (l == 0)
						{
							this.m_textInfo.meshInfo[l] = new TMP_MeshInfo(this.m_mesh, referenceCount + 1);
						}
						else
						{
							this.m_textInfo.meshInfo[l] = new TMP_MeshInfo(this.m_subTextObjects[l].mesh, referenceCount + 1);
						}
					}
					else
					{
						this.m_textInfo.meshInfo[l].ResizeMeshInfo((referenceCount > 1024) ? (referenceCount + 256) : Mathf.NextPowerOfTwo(referenceCount + 1));
					}
				}
				else if (this.m_VertexBufferAutoSizeReduction && referenceCount > 0 && this.m_textInfo.meshInfo[l].vertices.Length / 4 - referenceCount > 256)
				{
					this.m_textInfo.meshInfo[l].ResizeMeshInfo((referenceCount > 1024) ? (referenceCount + 256) : Mathf.NextPowerOfTwo(referenceCount + 1));
				}
				this.m_textInfo.meshInfo[l].material = TMP_Text.m_materialReferences[l].material;
			}
			int num10 = num9;
			while (num10 < this.m_subTextObjects.Length && this.m_subTextObjects[num10] != null)
			{
				if (num10 < this.m_textInfo.meshInfo.Length)
				{
					this.m_subTextObjects[num10].canvasRenderer.SetMesh(null);
				}
				num10++;
			}
			return this.m_totalCharacterCount;
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0003280C File Offset: 0x00030A0C
		public override void ComputeMarginSize()
		{
			if (base.rectTransform != null)
			{
				Rect rect = this.m_rectTransform.rect;
				this.m_marginWidth = rect.width - this.m_margin.x - this.m_margin.z;
				this.m_marginHeight = rect.height - this.m_margin.y - this.m_margin.w;
				this.m_PreviousRectTransformSize = rect.size;
				this.m_PreviousPivotPosition = this.m_rectTransform.pivot;
				this.m_RectTransformCorners = this.GetTextContainerLocalCorners();
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x000328AA File Offset: 0x00030AAA
		protected override void OnDidApplyAnimationProperties()
		{
			this.m_havePropertiesChanged = true;
			this.SetVerticesDirty();
			this.SetLayoutDirty();
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x000328C0 File Offset: 0x00030AC0
		protected override void OnCanvasHierarchyChanged()
		{
			base.OnCanvasHierarchyChanged();
			this.m_canvas = base.canvas;
			if (!this.m_isAwake || !base.isActiveAndEnabled)
			{
				return;
			}
			if (this.m_canvas == null || !this.m_canvas.enabled)
			{
				TMP_UpdateManager.UnRegisterTextObjectForUpdate(this);
			}
			else if (!this.m_IsTextObjectScaleStatic)
			{
				TMP_UpdateManager.RegisterTextObjectForUpdate(this);
			}
			this.m_havePropertiesChanged = true;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00032928 File Offset: 0x00030B28
		protected override void OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
			this.m_canvas = base.canvas;
			this.ComputeMarginSize();
			this.m_havePropertiesChanged = true;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0003294C File Offset: 0x00030B4C
		protected override void OnRectTransformDimensionsChange()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			bool flag = false;
			if (this.m_canvas != null && this.m_CanvasScaleFactor != this.m_canvas.scaleFactor)
			{
				this.m_CanvasScaleFactor = this.m_canvas.scaleFactor;
				flag = true;
			}
			if (!flag && base.rectTransform != null && Mathf.Abs(this.m_rectTransform.rect.width - this.m_PreviousRectTransformSize.x) < 0.0001f && Mathf.Abs(this.m_rectTransform.rect.height - this.m_PreviousRectTransformSize.y) < 0.0001f && Mathf.Abs(this.m_rectTransform.pivot.x - this.m_PreviousPivotPosition.x) < 0.0001f && Mathf.Abs(this.m_rectTransform.pivot.y - this.m_PreviousPivotPosition.y) < 0.0001f)
			{
				return;
			}
			this.ComputeMarginSize();
			this.UpdateSubObjectPivot();
			this.SetVerticesDirty();
			this.SetLayoutDirty();
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00032A74 File Offset: 0x00030C74
		internal override void InternalUpdate()
		{
			if (!this.m_havePropertiesChanged)
			{
				float y = this.m_rectTransform.lossyScale.y;
				if (y != this.m_previousLossyScaleY && this.m_TextProcessingArray[0].unicode != 0U)
				{
					float num = y / this.m_previousLossyScaleY;
					if (num < 0.8f || num > 1.25f)
					{
						this.UpdateSDFScale(num);
						this.m_previousLossyScaleY = y;
					}
				}
			}
			if (this.m_isUsingLegacyAnimationComponent)
			{
				this.m_havePropertiesChanged = true;
				this.OnPreRenderCanvas();
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00032AF4 File Offset: 0x00030CF4
		private void OnPreRenderCanvas()
		{
			if (!this.m_isAwake || (!this.IsActive() && !this.m_ignoreActiveState))
			{
				return;
			}
			if (this.m_canvas == null)
			{
				this.m_canvas = base.canvas;
				if (this.m_canvas == null)
				{
					return;
				}
			}
			if (this.m_havePropertiesChanged || this.m_isLayoutDirty)
			{
				if (this.m_fontAsset == null)
				{
					Debug.LogWarning("Please assign a Font Asset to this " + base.transform.name + " gameobject.", this);
					return;
				}
				if (this.checkPaddingRequired)
				{
					this.UpdateMeshPadding();
				}
				base.ParseInputText();
				TMP_FontAsset.UpdateFontAssetsInUpdateQueue();
				if (this.m_enableAutoSizing)
				{
					this.m_fontSize = Mathf.Clamp(this.m_fontSizeBase, this.m_fontSizeMin, this.m_fontSizeMax);
				}
				this.m_maxFontSize = this.m_fontSizeMax;
				this.m_minFontSize = this.m_fontSizeMin;
				this.m_lineSpacingDelta = 0f;
				this.m_charWidthAdjDelta = 0f;
				this.m_isTextTruncated = false;
				this.m_havePropertiesChanged = false;
				this.m_isLayoutDirty = false;
				this.m_ignoreActiveState = false;
				this.m_IsAutoSizePointSizeSet = false;
				this.m_AutoSizeIterationCount = 0;
				while (!this.m_IsAutoSizePointSizeSet)
				{
					this.GenerateTextMesh();
					this.m_AutoSizeIterationCount++;
				}
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00032C3C File Offset: 0x00030E3C
		protected virtual void GenerateTextMesh()
		{
			if (this.m_fontAsset == null || this.m_fontAsset.characterLookupTable == null)
			{
				Debug.LogWarning("Can't Generate Mesh! No Font Asset has been assigned to Object ID: " + base.GetInstanceID().ToString());
				this.m_IsAutoSizePointSizeSet = true;
				return;
			}
			if (this.m_textInfo != null)
			{
				this.m_textInfo.Clear();
			}
			if (this.m_TextProcessingArray == null || this.m_TextProcessingArray.Length == 0 || this.m_TextProcessingArray[0].unicode == 0U)
			{
				this.ClearMesh();
				this.m_preferredWidth = 0f;
				this.m_preferredHeight = 0f;
				TMPro_EventManager.ON_TEXT_CHANGED(this);
				this.m_IsAutoSizePointSizeSet = true;
				return;
			}
			this.m_currentFontAsset = this.m_fontAsset;
			this.m_currentMaterial = this.m_sharedMaterial;
			this.m_currentMaterialIndex = 0;
			TMP_Text.m_materialReferenceStack.SetDefault(new MaterialReference(this.m_currentMaterialIndex, this.m_currentFontAsset, null, this.m_currentMaterial, this.m_padding));
			this.m_currentSpriteAsset = this.m_spriteAsset;
			if (this.m_spriteAnimator != null)
			{
				this.m_spriteAnimator.StopAllAnimations();
			}
			int totalCharacterCount = this.m_totalCharacterCount;
			float num = this.m_fontSize / (float)this.m_fontAsset.m_FaceInfo.pointSize * this.m_fontAsset.m_FaceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
			float num2 = num;
			float num3 = this.m_fontSize * 0.01f * (this.m_isOrthographic ? 1f : 0.1f);
			this.m_fontScaleMultiplier = 1f;
			this.m_currentFontSize = this.m_fontSize;
			this.m_sizeStack.SetDefault(this.m_currentFontSize);
			uint num4 = 0U;
			this.m_FontStyleInternal = this.m_fontStyle;
			this.m_FontWeightInternal = (((this.m_FontStyleInternal & FontStyles.Bold) == FontStyles.Bold) ? FontWeight.Bold : this.m_fontWeight);
			this.m_FontWeightStack.SetDefault(this.m_FontWeightInternal);
			this.m_fontStyleStack.Clear();
			this.m_lineJustification = this.m_HorizontalAlignment;
			this.m_lineJustificationStack.SetDefault(this.m_lineJustification);
			float num5 = 0f;
			this.m_baselineOffset = 0f;
			this.m_baselineOffsetStack.Clear();
			bool flag = false;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			bool flag2 = false;
			Vector3 zero3 = Vector3.zero;
			Vector3 zero4 = Vector3.zero;
			bool flag3 = false;
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			this.m_fontColor32 = this.m_fontColor;
			this.m_htmlColor = this.m_fontColor32;
			this.m_underlineColor = this.m_htmlColor;
			this.m_strikethroughColor = this.m_htmlColor;
			this.m_colorStack.SetDefault(this.m_htmlColor);
			this.m_underlineColorStack.SetDefault(this.m_htmlColor);
			this.m_strikethroughColorStack.SetDefault(this.m_htmlColor);
			this.m_HighlightStateStack.SetDefault(new HighlightState(this.m_htmlColor, TMP_Offset.zero));
			this.m_colorGradientPreset = null;
			this.m_colorGradientStack.SetDefault(null);
			this.m_ItalicAngle = (int)this.m_currentFontAsset.italicStyle;
			this.m_ItalicAngleStack.SetDefault(this.m_ItalicAngle);
			this.m_actionStack.Clear();
			this.m_FXScale = Vector3.one;
			this.m_FXRotation = Quaternion.identity;
			this.m_lineOffset = 0f;
			this.m_lineHeight = -32767f;
			float num6 = this.m_currentFontAsset.m_FaceInfo.lineHeight - (this.m_currentFontAsset.m_FaceInfo.ascentLine - this.m_currentFontAsset.m_FaceInfo.descentLine);
			this.m_cSpacing = 0f;
			this.m_monoSpacing = 0f;
			this.m_xAdvance = 0f;
			this.tag_LineIndent = 0f;
			this.tag_Indent = 0f;
			this.m_indentStack.SetDefault(0f);
			this.tag_NoParsing = false;
			this.m_characterCount = 0;
			this.m_firstCharacterOfLine = this.m_firstVisibleCharacter;
			this.m_lastCharacterOfLine = 0;
			this.m_firstVisibleCharacterOfLine = 0;
			this.m_lastVisibleCharacterOfLine = 0;
			this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
			this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
			this.m_lineNumber = 0;
			this.m_startOfLineAscender = 0f;
			this.m_startOfLineDescender = 0f;
			this.m_lineVisibleCharacterCount = 0;
			this.m_lineVisibleSpaceCount = 0;
			bool flag4 = true;
			this.m_IsDrivenLineSpacing = false;
			this.m_firstOverflowCharacterIndex = -1;
			this.m_LastBaseGlyphIndex = int.MinValue;
			bool flag5 = this.m_ActiveFontFeatures.Contains(OTL_FeatureTag.kern);
			bool flag6 = this.m_ActiveFontFeatures.Contains(OTL_FeatureTag.mark);
			bool flag7 = this.m_ActiveFontFeatures.Contains(OTL_FeatureTag.mkmk);
			this.m_pageNumber = 0;
			int num7 = Mathf.Clamp(this.m_pageToDisplay - 1, 0, this.m_textInfo.pageInfo.Length - 1);
			this.m_textInfo.ClearPageInfo();
			Vector4 margin = this.m_margin;
			float num8 = ((this.m_marginWidth > 0f) ? this.m_marginWidth : 0f);
			float num9 = ((this.m_marginHeight > 0f) ? this.m_marginHeight : 0f);
			this.m_marginLeft = 0f;
			this.m_marginRight = 0f;
			this.m_width = -1f;
			float num10 = num8 + 0.0001f - this.m_marginLeft - this.m_marginRight;
			this.m_meshExtents.min = TMP_Text.k_LargePositiveVector2;
			this.m_meshExtents.max = TMP_Text.k_LargeNegativeVector2;
			this.m_textInfo.ClearLineInfo();
			this.m_maxCapHeight = 0f;
			this.m_maxTextAscender = 0f;
			this.m_ElementDescender = 0f;
			this.m_PageAscender = 0f;
			float num11 = 0f;
			bool flag8 = false;
			this.m_isNewPage = false;
			bool flag9 = true;
			this.m_isNonBreakingSpace = false;
			bool flag10 = false;
			int num12 = 0;
			TMP_Text.CharacterSubstitution characterSubstitution = new TMP_Text.CharacterSubstitution(-1, 0U);
			bool flag11 = false;
			base.SaveWordWrappingState(ref TMP_Text.m_SavedWordWrapState, -1, -1);
			base.SaveWordWrappingState(ref TMP_Text.m_SavedLineState, -1, -1);
			base.SaveWordWrappingState(ref TMP_Text.m_SavedEllipsisState, -1, -1);
			base.SaveWordWrappingState(ref TMP_Text.m_SavedLastValidState, -1, -1);
			base.SaveWordWrappingState(ref TMP_Text.m_SavedSoftLineBreakState, -1, -1);
			TMP_Text.m_EllipsisInsertionCandidateStack.Clear();
			int num13 = 0;
			int num14 = 0;
			while (num14 < this.m_TextProcessingArray.Length && this.m_TextProcessingArray[num14].unicode != 0U)
			{
				num4 = this.m_TextProcessingArray[num14].unicode;
				if (num13 > 5)
				{
					Debug.LogError("Line breaking recursion max threshold hit... Character [" + num4.ToString() + "] index: " + num14.ToString());
					characterSubstitution.index = this.m_characterCount;
					characterSubstitution.unicode = 3U;
				}
				if (num4 != 26U)
				{
					if (this.m_isRichText && num4 == 60U)
					{
						this.m_isTextLayoutPhase = true;
						this.m_textElementType = TMP_TextElementType.Character;
						int num15;
						if (base.ValidateHtmlTag(this.m_TextProcessingArray, num14 + 1, out num15))
						{
							num14 = num15;
							if (this.m_textElementType == TMP_TextElementType.Character)
							{
								goto IL_4092;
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
					bool flag12 = false;
					if (characterSubstitution.index == this.m_characterCount)
					{
						num4 = characterSubstitution.unicode;
						this.m_textElementType = TMP_TextElementType.Character;
						flag12 = true;
						if (num4 != 3U)
						{
							if (num4 != 45U)
							{
								if (num4 == 8230U)
								{
									this.m_textInfo.characterInfo[this.m_characterCount].textElement = this.m_Ellipsis.character;
									this.m_textInfo.characterInfo[this.m_characterCount].elementType = TMP_TextElementType.Character;
									this.m_textInfo.characterInfo[this.m_characterCount].fontAsset = this.m_Ellipsis.fontAsset;
									this.m_textInfo.characterInfo[this.m_characterCount].material = this.m_Ellipsis.material;
									this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex = this.m_Ellipsis.materialIndex;
									MaterialReference[] materialReferences = TMP_Text.m_materialReferences;
									int materialIndex = this.m_Underline.materialIndex;
									materialReferences[materialIndex].referenceCount = materialReferences[materialIndex].referenceCount + 1;
									this.m_isTextTruncated = true;
									characterSubstitution.index = this.m_characterCount + 1;
									characterSubstitution.unicode = 3U;
								}
							}
						}
						else
						{
							this.m_textInfo.characterInfo[this.m_characterCount].textElement = this.m_currentFontAsset.characterLookupTable[3U];
							this.m_isTextTruncated = true;
						}
					}
					if (this.m_characterCount < this.m_firstVisibleCharacter && num4 != 3U)
					{
						this.m_textInfo.characterInfo[this.m_characterCount].isVisible = false;
						this.m_textInfo.characterInfo[this.m_characterCount].character = '\u200b';
						this.m_textInfo.characterInfo[this.m_characterCount].lineNumber = 0;
						this.m_characterCount++;
					}
					else
					{
						float num16 = 1f;
						if (this.m_textElementType == TMP_TextElementType.Character)
						{
							if ((this.m_FontStyleInternal & FontStyles.UpperCase) == FontStyles.UpperCase)
							{
								if (char.IsLower((char)num4))
								{
									num4 = (uint)char.ToUpper((char)num4);
								}
							}
							else if ((this.m_FontStyleInternal & FontStyles.LowerCase) == FontStyles.LowerCase)
							{
								if (char.IsUpper((char)num4))
								{
									num4 = (uint)char.ToLower((char)num4);
								}
							}
							else if ((this.m_FontStyleInternal & FontStyles.SmallCaps) == FontStyles.SmallCaps && char.IsLower((char)num4))
							{
								num16 = 0.8f;
								num4 = (uint)char.ToUpper((char)num4);
							}
						}
						float num17 = 0f;
						float num18 = 0f;
						float num19 = 0f;
						if (this.m_textElementType == TMP_TextElementType.Sprite)
						{
							this.m_currentSpriteAsset = this.m_textInfo.characterInfo[this.m_characterCount].textElement.textAsset as TMP_SpriteAsset;
							this.m_spriteIndex = (int)this.m_textInfo.characterInfo[this.m_characterCount].textElement.glyphIndex;
							TMP_SpriteCharacter tmp_SpriteCharacter = this.m_currentSpriteAsset.spriteCharacterTable[this.m_spriteIndex];
							if (tmp_SpriteCharacter == null)
							{
								goto IL_4092;
							}
							if (num4 == 60U)
							{
								num4 = (uint)(57344 + this.m_spriteIndex);
							}
							else
							{
								this.m_spriteColor = TMP_Text.s_colorWhite;
							}
							float num20 = this.m_currentFontSize / (float)this.m_currentFontAsset.faceInfo.pointSize * this.m_currentFontAsset.faceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
							if (this.m_currentSpriteAsset.m_FaceInfo.pointSize > 0)
							{
								float num21 = this.m_currentFontSize / (float)this.m_currentSpriteAsset.m_FaceInfo.pointSize * this.m_currentSpriteAsset.m_FaceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
								num2 = tmp_SpriteCharacter.m_Scale * tmp_SpriteCharacter.m_Glyph.scale * num21;
								num18 = this.m_currentSpriteAsset.m_FaceInfo.ascentLine;
								num17 = this.m_currentSpriteAsset.m_FaceInfo.baseline * num20 * this.m_fontScaleMultiplier * this.m_currentSpriteAsset.m_FaceInfo.scale;
								num19 = this.m_currentSpriteAsset.m_FaceInfo.descentLine;
							}
							else
							{
								float num22 = this.m_currentFontSize / (float)this.m_currentFontAsset.m_FaceInfo.pointSize * this.m_currentFontAsset.m_FaceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
								num2 = this.m_currentFontAsset.m_FaceInfo.ascentLine / tmp_SpriteCharacter.m_Glyph.metrics.height * tmp_SpriteCharacter.m_Scale * tmp_SpriteCharacter.m_Glyph.scale * num22;
								float num23 = num22 / num2;
								num18 = this.m_currentFontAsset.m_FaceInfo.ascentLine * num23;
								num17 = this.m_currentFontAsset.m_FaceInfo.baseline * num20 * this.m_fontScaleMultiplier * this.m_currentFontAsset.m_FaceInfo.scale;
								num19 = this.m_currentFontAsset.m_FaceInfo.descentLine * num23;
							}
							this.m_cached_TextElement = tmp_SpriteCharacter;
							this.m_textInfo.characterInfo[this.m_characterCount].elementType = TMP_TextElementType.Sprite;
							this.m_textInfo.characterInfo[this.m_characterCount].scale = num2;
							this.m_textInfo.characterInfo[this.m_characterCount].fontAsset = this.m_currentFontAsset;
							this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex = this.m_currentMaterialIndex;
							this.m_currentMaterialIndex = currentMaterialIndex;
							num5 = 0f;
						}
						else if (this.m_textElementType == TMP_TextElementType.Character)
						{
							this.m_cached_TextElement = this.m_textInfo.characterInfo[this.m_characterCount].textElement;
							if (this.m_cached_TextElement == null)
							{
								goto IL_4092;
							}
							this.m_currentFontAsset = this.m_textInfo.characterInfo[this.m_characterCount].fontAsset;
							this.m_currentMaterial = this.m_textInfo.characterInfo[this.m_characterCount].material;
							this.m_currentMaterialIndex = this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex;
							float num24;
							if (flag12 && this.m_TextProcessingArray[num14].unicode == 10U && this.m_characterCount != this.m_firstCharacterOfLine)
							{
								num24 = this.m_textInfo.characterInfo[this.m_characterCount - 1].pointSize * num16 / (float)this.m_currentFontAsset.m_FaceInfo.pointSize * this.m_currentFontAsset.m_FaceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
							}
							else
							{
								num24 = this.m_currentFontSize * num16 / (float)this.m_currentFontAsset.m_FaceInfo.pointSize * this.m_currentFontAsset.m_FaceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f);
							}
							if (flag12 && num4 == 8230U)
							{
								num18 = 0f;
								num19 = 0f;
							}
							else
							{
								num18 = this.m_currentFontAsset.m_FaceInfo.ascentLine;
								num19 = this.m_currentFontAsset.m_FaceInfo.descentLine;
							}
							num2 = num24 * this.m_fontScaleMultiplier * this.m_cached_TextElement.m_Scale * this.m_cached_TextElement.m_Glyph.scale;
							num17 = this.m_currentFontAsset.m_FaceInfo.baseline * num24 * this.m_fontScaleMultiplier * this.m_currentFontAsset.m_FaceInfo.scale;
							this.m_textInfo.characterInfo[this.m_characterCount].elementType = TMP_TextElementType.Character;
							this.m_textInfo.characterInfo[this.m_characterCount].scale = num2;
							num5 = ((this.m_currentMaterialIndex == 0) ? this.m_padding : this.m_subTextObjects[this.m_currentMaterialIndex].padding);
						}
						float num25 = num2;
						if (num4 == 173U || num4 == 3U)
						{
							num2 = 0f;
						}
						this.m_textInfo.characterInfo[this.m_characterCount].character = (char)num4;
						this.m_textInfo.characterInfo[this.m_characterCount].pointSize = this.m_currentFontSize;
						this.m_textInfo.characterInfo[this.m_characterCount].color = this.m_htmlColor;
						this.m_textInfo.characterInfo[this.m_characterCount].underlineColor = this.m_underlineColor;
						this.m_textInfo.characterInfo[this.m_characterCount].strikethroughColor = this.m_strikethroughColor;
						this.m_textInfo.characterInfo[this.m_characterCount].highlightState = this.m_HighlightState;
						this.m_textInfo.characterInfo[this.m_characterCount].style = this.m_FontStyleInternal;
						Glyph alternativeGlyph = this.m_textInfo.characterInfo[this.m_characterCount].alternativeGlyph;
						GlyphMetrics glyphMetrics = ((alternativeGlyph == null) ? this.m_cached_TextElement.m_Glyph.metrics : alternativeGlyph.metrics);
						bool flag13 = num4 <= 65535U && char.IsWhiteSpace((char)num4);
						GlyphValueRecord glyphValueRecord = default(GlyphValueRecord);
						float num26 = this.m_characterSpacing;
						if (flag5)
						{
							uint glyphIndex = this.m_cached_TextElement.m_GlyphIndex;
							if (this.m_characterCount < totalCharacterCount - 1)
							{
								uint num27 = (this.m_textInfo.characterInfo[this.m_characterCount + 1].textElement.m_GlyphIndex << 16) | glyphIndex;
								GlyphPairAdjustmentRecord glyphPairAdjustmentRecord;
								if (this.m_currentFontAsset.m_FontFeatureTable.m_GlyphPairAdjustmentRecordLookup.TryGetValue(num27, out glyphPairAdjustmentRecord))
								{
									glyphValueRecord = glyphPairAdjustmentRecord.firstAdjustmentRecord.glyphValueRecord;
									num26 = (((glyphPairAdjustmentRecord.featureLookupFlags & FontFeatureLookupFlags.IgnoreSpacingAdjustments) == FontFeatureLookupFlags.IgnoreSpacingAdjustments) ? 0f : num26);
								}
							}
							if (this.m_characterCount >= 1)
							{
								uint glyphIndex2 = this.m_textInfo.characterInfo[this.m_characterCount - 1].textElement.m_GlyphIndex;
								uint num28 = (glyphIndex << 16) | glyphIndex2;
								GlyphPairAdjustmentRecord glyphPairAdjustmentRecord;
								if (this.m_currentFontAsset.m_FontFeatureTable.m_GlyphPairAdjustmentRecordLookup.TryGetValue(num28, out glyphPairAdjustmentRecord))
								{
									glyphValueRecord += glyphPairAdjustmentRecord.secondAdjustmentRecord.glyphValueRecord;
									num26 = (((glyphPairAdjustmentRecord.featureLookupFlags & FontFeatureLookupFlags.IgnoreSpacingAdjustments) == FontFeatureLookupFlags.IgnoreSpacingAdjustments) ? 0f : num26);
								}
							}
						}
						this.m_textInfo.characterInfo[this.m_characterCount].adjustedHorizontalAdvance = glyphValueRecord.xAdvance;
						bool flag14 = TMP_TextParsingUtilities.IsBaseGlyph(num4);
						if (flag14)
						{
							this.m_LastBaseGlyphIndex = this.m_characterCount;
						}
						if (this.m_characterCount > 0 && !flag14)
						{
							if (flag6 && this.m_LastBaseGlyphIndex != -2147483648 && this.m_LastBaseGlyphIndex == this.m_characterCount - 1)
							{
								uint index = this.m_textInfo.characterInfo[this.m_LastBaseGlyphIndex].textElement.glyph.index;
								uint num29 = (this.m_cached_TextElement.glyphIndex << 16) | index;
								MarkToBaseAdjustmentRecord markToBaseAdjustmentRecord;
								if (this.m_currentFontAsset.fontFeatureTable.m_MarkToBaseAdjustmentRecordLookup.TryGetValue(num29, out markToBaseAdjustmentRecord))
								{
									float num30 = (this.m_textInfo.characterInfo[this.m_LastBaseGlyphIndex].origin - this.m_xAdvance) / num2;
									glyphValueRecord.xPlacement = num30 + markToBaseAdjustmentRecord.baseGlyphAnchorPoint.xCoordinate - markToBaseAdjustmentRecord.markPositionAdjustment.xPositionAdjustment;
									glyphValueRecord.yPlacement = markToBaseAdjustmentRecord.baseGlyphAnchorPoint.yCoordinate - markToBaseAdjustmentRecord.markPositionAdjustment.yPositionAdjustment;
									num26 = 0f;
								}
							}
							else
							{
								bool flag15 = false;
								if (flag7)
								{
									int num31 = this.m_characterCount - 1;
									while (num31 >= 0 && num31 != this.m_LastBaseGlyphIndex)
									{
										uint index2 = this.m_textInfo.characterInfo[num31].textElement.glyph.index;
										uint num32 = (this.m_cached_TextElement.glyphIndex << 16) | index2;
										MarkToMarkAdjustmentRecord markToMarkAdjustmentRecord;
										if (this.m_currentFontAsset.fontFeatureTable.m_MarkToMarkAdjustmentRecordLookup.TryGetValue(num32, out markToMarkAdjustmentRecord))
										{
											float num33 = (this.m_textInfo.characterInfo[num31].origin - this.m_xAdvance) / num2;
											float num34 = num17 - this.m_lineOffset + this.m_baselineOffset;
											float num35 = (this.m_textInfo.characterInfo[num31].baseLine - num34) / num2;
											glyphValueRecord.xPlacement = num33 + markToMarkAdjustmentRecord.baseMarkGlyphAnchorPoint.xCoordinate - markToMarkAdjustmentRecord.combiningMarkPositionAdjustment.xPositionAdjustment;
											glyphValueRecord.yPlacement = num35 + markToMarkAdjustmentRecord.baseMarkGlyphAnchorPoint.yCoordinate - markToMarkAdjustmentRecord.combiningMarkPositionAdjustment.yPositionAdjustment;
											num26 = 0f;
											flag15 = true;
											break;
										}
										num31--;
									}
								}
								if (flag6 && this.m_LastBaseGlyphIndex != -2147483648 && !flag15)
								{
									uint index3 = this.m_textInfo.characterInfo[this.m_LastBaseGlyphIndex].textElement.glyph.index;
									uint num36 = (this.m_cached_TextElement.glyphIndex << 16) | index3;
									MarkToBaseAdjustmentRecord markToBaseAdjustmentRecord2;
									if (this.m_currentFontAsset.fontFeatureTable.m_MarkToBaseAdjustmentRecordLookup.TryGetValue(num36, out markToBaseAdjustmentRecord2))
									{
										float num37 = (this.m_textInfo.characterInfo[this.m_LastBaseGlyphIndex].origin - this.m_xAdvance) / num2;
										glyphValueRecord.xPlacement = num37 + markToBaseAdjustmentRecord2.baseGlyphAnchorPoint.xCoordinate - markToBaseAdjustmentRecord2.markPositionAdjustment.xPositionAdjustment;
										glyphValueRecord.yPlacement = markToBaseAdjustmentRecord2.baseGlyphAnchorPoint.yCoordinate - markToBaseAdjustmentRecord2.markPositionAdjustment.yPositionAdjustment;
										num26 = 0f;
									}
								}
							}
						}
						num18 += glyphValueRecord.yPlacement;
						num19 += glyphValueRecord.yPlacement;
						if (this.m_isRightToLeft)
						{
							this.m_xAdvance -= glyphMetrics.horizontalAdvance * (1f - this.m_charWidthAdjDelta) * num2;
							if (flag13 || num4 == 8203U)
							{
								this.m_xAdvance -= this.m_wordSpacing * num3;
							}
						}
						float num38 = 0f;
						if (this.m_monoSpacing != 0f)
						{
							if (this.m_duoSpace && (num4 == 46U || num4 == 58U || num4 == 44U))
							{
								num38 = (this.m_monoSpacing / 4f - (glyphMetrics.width / 2f + glyphMetrics.horizontalBearingX) * num2) * (1f - this.m_charWidthAdjDelta);
							}
							else
							{
								num38 = (this.m_monoSpacing / 2f - (glyphMetrics.width / 2f + glyphMetrics.horizontalBearingX) * num2) * (1f - this.m_charWidthAdjDelta);
							}
							this.m_xAdvance += num38;
						}
						float num39;
						float num40;
						if (this.m_textElementType == TMP_TextElementType.Character && !isUsingAlternateTypeface && (this.m_FontStyleInternal & FontStyles.Bold) == FontStyles.Bold)
						{
							if (this.m_currentMaterial != null && this.m_currentMaterial.HasProperty(ShaderUtilities.ID_GradientScale))
							{
								float @float = this.m_currentMaterial.GetFloat(ShaderUtilities.ID_GradientScale);
								num39 = this.m_currentFontAsset.boldStyle / 4f * @float * this.m_currentMaterial.GetFloat(ShaderUtilities.ID_ScaleRatio_A);
								if (num39 + num5 > @float)
								{
									num5 = @float - num39;
								}
							}
							else
							{
								num39 = 0f;
							}
							num40 = this.m_currentFontAsset.boldSpacing;
						}
						else
						{
							if (this.m_currentMaterial != null && this.m_currentMaterial.HasProperty(ShaderUtilities.ID_GradientScale) && this.m_currentMaterial.HasProperty(ShaderUtilities.ID_ScaleRatio_A))
							{
								float float2 = this.m_currentMaterial.GetFloat(ShaderUtilities.ID_GradientScale);
								num39 = this.m_currentFontAsset.normalStyle / 4f * float2 * this.m_currentMaterial.GetFloat(ShaderUtilities.ID_ScaleRatio_A);
								if (num39 + num5 > float2)
								{
									num5 = float2 - num39;
								}
							}
							else
							{
								num39 = 0f;
							}
							num40 = 0f;
						}
						Vector3 vector3;
						vector3.x = this.m_xAdvance + (glyphMetrics.horizontalBearingX * this.m_FXScale.x - num5 - num39 + glyphValueRecord.xPlacement) * num2 * (1f - this.m_charWidthAdjDelta);
						vector3.y = num17 + (glyphMetrics.horizontalBearingY + num5 + glyphValueRecord.yPlacement) * num2 - this.m_lineOffset + this.m_baselineOffset;
						vector3.z = 0f;
						Vector3 vector4;
						vector4.x = vector3.x;
						vector4.y = vector3.y - (glyphMetrics.height + num5 * 2f) * num2;
						vector4.z = 0f;
						Vector3 vector5;
						vector5.x = vector4.x + (glyphMetrics.width * this.m_FXScale.x + num5 * 2f + num39 * 2f) * num2 * (1f - this.m_charWidthAdjDelta);
						vector5.y = vector3.y;
						vector5.z = 0f;
						Vector3 vector6;
						vector6.x = vector5.x;
						vector6.y = vector4.y;
						vector6.z = 0f;
						if (this.m_textElementType == TMP_TextElementType.Character && !isUsingAlternateTypeface && (this.m_FontStyleInternal & FontStyles.Italic) == FontStyles.Italic)
						{
							float num41 = (float)this.m_ItalicAngle * 0.01f;
							float num42 = (this.m_currentFontAsset.m_FaceInfo.capLine - (this.m_currentFontAsset.m_FaceInfo.baseline + this.m_baselineOffset)) / 2f * this.m_fontScaleMultiplier * this.m_currentFontAsset.m_FaceInfo.scale;
							Vector3 vector7 = new Vector3(num41 * ((glyphMetrics.horizontalBearingY + num5 + num39 - num42) * num2), 0f, 0f);
							Vector3 vector8 = new Vector3(num41 * ((glyphMetrics.horizontalBearingY - glyphMetrics.height - num5 - num39 - num42) * num2), 0f, 0f);
							vector3 += vector7;
							vector4 += vector8;
							vector5 += vector7;
							vector6 += vector8;
						}
						if (this.m_FXRotation != Quaternion.identity)
						{
							Matrix4x4 matrix4x = Matrix4x4.Rotate(this.m_FXRotation);
							Vector3 vector9 = (vector5 + vector4) / 2f;
							vector3 = matrix4x.MultiplyPoint3x4(vector3 - vector9) + vector9;
							vector4 = matrix4x.MultiplyPoint3x4(vector4 - vector9) + vector9;
							vector5 = matrix4x.MultiplyPoint3x4(vector5 - vector9) + vector9;
							vector6 = matrix4x.MultiplyPoint3x4(vector6 - vector9) + vector9;
						}
						this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft = vector4;
						this.m_textInfo.characterInfo[this.m_characterCount].topLeft = vector3;
						this.m_textInfo.characterInfo[this.m_characterCount].topRight = vector5;
						this.m_textInfo.characterInfo[this.m_characterCount].bottomRight = vector6;
						this.m_textInfo.characterInfo[this.m_characterCount].origin = this.m_xAdvance + glyphValueRecord.xPlacement * num2;
						this.m_textInfo.characterInfo[this.m_characterCount].baseLine = num17 - this.m_lineOffset + this.m_baselineOffset + glyphValueRecord.yPlacement * num2;
						this.m_textInfo.characterInfo[this.m_characterCount].aspectRatio = (vector5.x - vector4.x) / (vector3.y - vector4.y);
						float num43 = ((this.m_textElementType == TMP_TextElementType.Character) ? (num18 * num2 / num16 + this.m_baselineOffset) : (num18 * num2 + this.m_baselineOffset));
						float num44 = ((this.m_textElementType == TMP_TextElementType.Character) ? (num19 * num2 / num16 + this.m_baselineOffset) : (num19 * num2 + this.m_baselineOffset));
						float num45 = num43;
						float num46 = num44;
						bool flag16 = this.m_characterCount == this.m_firstCharacterOfLine;
						if (flag16 || !flag13)
						{
							if (this.m_baselineOffset != 0f)
							{
								num45 = Mathf.Max((num43 - this.m_baselineOffset) / this.m_fontScaleMultiplier, num45);
								num46 = Mathf.Min((num44 - this.m_baselineOffset) / this.m_fontScaleMultiplier, num46);
							}
							this.m_maxLineAscender = Mathf.Max(num45, this.m_maxLineAscender);
							this.m_maxLineDescender = Mathf.Min(num46, this.m_maxLineDescender);
						}
						if (flag16 || !flag13)
						{
							this.m_textInfo.characterInfo[this.m_characterCount].adjustedAscender = num45;
							this.m_textInfo.characterInfo[this.m_characterCount].adjustedDescender = num46;
							this.m_ElementAscender = (this.m_textInfo.characterInfo[this.m_characterCount].ascender = num43 - this.m_lineOffset);
							this.m_ElementDescender = (this.m_textInfo.characterInfo[this.m_characterCount].descender = num44 - this.m_lineOffset);
						}
						else
						{
							this.m_textInfo.characterInfo[this.m_characterCount].adjustedAscender = this.m_maxLineAscender;
							this.m_textInfo.characterInfo[this.m_characterCount].adjustedDescender = this.m_maxLineDescender;
							this.m_ElementAscender = (this.m_textInfo.characterInfo[this.m_characterCount].ascender = this.m_maxLineAscender - this.m_lineOffset);
							this.m_ElementDescender = (this.m_textInfo.characterInfo[this.m_characterCount].descender = this.m_maxLineDescender - this.m_lineOffset);
						}
						if ((this.m_lineNumber == 0 || this.m_isNewPage) && (flag16 || !flag13))
						{
							this.m_maxTextAscender = this.m_maxLineAscender;
							this.m_maxCapHeight = Mathf.Max(this.m_maxCapHeight, this.m_currentFontAsset.m_FaceInfo.capLine * num2 / num16);
						}
						if (this.m_lineOffset == 0f && (flag16 || !flag13))
						{
							this.m_PageAscender = ((this.m_PageAscender > num43) ? this.m_PageAscender : num43);
						}
						this.m_textInfo.characterInfo[this.m_characterCount].isVisible = false;
						bool flag17 = (this.m_lineJustification & HorizontalAlignmentOptions.Flush) == HorizontalAlignmentOptions.Flush || (this.m_lineJustification & HorizontalAlignmentOptions.Justified) == HorizontalAlignmentOptions.Justified;
						if (num4 == 9U || ((this.m_TextWrappingMode == TextWrappingModes.PreserveWhitespace || this.m_TextWrappingMode == TextWrappingModes.PreserveWhitespaceNoWrap) && (flag13 || num4 == 8203U)) || (!flag13 && num4 != 8203U && num4 != 173U && num4 != 3U) || (num4 == 173U && !flag11) || this.m_textElementType == TMP_TextElementType.Sprite)
						{
							this.m_textInfo.characterInfo[this.m_characterCount].isVisible = true;
							float num47 = this.m_marginLeft;
							float num48 = this.m_marginRight;
							if (flag12)
							{
								num47 = this.m_textInfo.lineInfo[this.m_lineNumber].marginLeft;
								num48 = this.m_textInfo.lineInfo[this.m_lineNumber].marginRight;
							}
							num10 = ((this.m_width != -1f) ? Mathf.Min(num8 + 0.0001f - num47 - num48, this.m_width) : (num8 + 0.0001f - num47 - num48));
							float num49 = Mathf.Abs(this.m_xAdvance) + ((!this.m_isRightToLeft) ? glyphMetrics.horizontalAdvance : 0f) * (1f - this.m_charWidthAdjDelta) * ((num4 == 173U) ? num25 : num2);
							float num50 = this.m_maxTextAscender - (this.m_maxLineDescender - this.m_lineOffset) + ((this.m_lineOffset > 0f && !this.m_IsDrivenLineSpacing) ? (this.m_maxLineAscender - this.m_startOfLineAscender) : 0f);
							int characterCount = this.m_characterCount;
							if (num50 > num9 + 0.0001f)
							{
								if (this.m_firstOverflowCharacterIndex == -1)
								{
									this.m_firstOverflowCharacterIndex = this.m_characterCount;
								}
								if (this.m_enableAutoSizing)
								{
									if (this.m_lineSpacingDelta > this.m_lineSpacingMax && this.m_lineOffset > 0f && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
									{
										float num51 = (num9 - num50) / (float)this.m_lineNumber;
										this.m_lineSpacingDelta = Mathf.Max(this.m_lineSpacingDelta + num51 / num, this.m_lineSpacingMax);
										return;
									}
									if (this.m_fontSize > this.m_fontSizeMin && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
									{
										this.m_maxFontSize = this.m_fontSize;
										float num52 = Mathf.Max((this.m_fontSize - this.m_minFontSize) / 2f, 0.05f);
										this.m_fontSize -= num52;
										this.m_fontSize = Mathf.Max((float)((int)(this.m_fontSize * 20f + 0.5f)) / 20f, this.m_fontSizeMin);
										return;
									}
								}
								switch (this.m_overflowMode)
								{
								case TextOverflowModes.Ellipsis:
								{
									if (TMP_Text.m_EllipsisInsertionCandidateStack.Count == 0)
									{
										num14 = -1;
										this.m_characterCount = 0;
										characterSubstitution.index = 0;
										characterSubstitution.unicode = 3U;
										this.m_firstCharacterOfLine = 0;
										goto IL_4092;
									}
									WordWrapState wordWrapState = TMP_Text.m_EllipsisInsertionCandidateStack.Pop();
									num14 = base.RestoreWordWrappingState(ref wordWrapState);
									num14--;
									this.m_characterCount--;
									characterSubstitution.index = this.m_characterCount;
									characterSubstitution.unicode = 8230U;
									num13++;
									goto IL_4092;
								}
								case TextOverflowModes.Truncate:
									num14 = base.RestoreWordWrappingState(ref TMP_Text.m_SavedLastValidState);
									characterSubstitution.index = characterCount;
									characterSubstitution.unicode = 3U;
									goto IL_4092;
								case TextOverflowModes.Page:
									if (num14 < 0 || characterCount == 0)
									{
										num14 = -1;
										this.m_characterCount = 0;
										characterSubstitution.index = 0;
										characterSubstitution.unicode = 3U;
										goto IL_4092;
									}
									if (this.m_maxLineAscender - this.m_maxLineDescender > num9 + 0.0001f)
									{
										num14 = base.RestoreWordWrappingState(ref TMP_Text.m_SavedLineState);
										characterSubstitution.index = characterCount;
										characterSubstitution.unicode = 3U;
										goto IL_4092;
									}
									num14 = base.RestoreWordWrappingState(ref TMP_Text.m_SavedLineState);
									this.m_isNewPage = true;
									this.m_firstCharacterOfLine = this.m_characterCount;
									this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
									this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
									this.m_startOfLineAscender = 0f;
									this.m_xAdvance = 0f + this.tag_Indent;
									this.m_lineOffset = 0f;
									this.m_maxTextAscender = 0f;
									this.m_PageAscender = 0f;
									this.m_lineNumber++;
									this.m_pageNumber++;
									goto IL_4092;
								case TextOverflowModes.Linked:
									num14 = base.RestoreWordWrappingState(ref TMP_Text.m_SavedLastValidState);
									if (this.m_linkedTextComponent != null)
									{
										this.m_linkedTextComponent.text = this.text;
										this.m_linkedTextComponent.m_inputSource = this.m_inputSource;
										this.m_linkedTextComponent.firstVisibleCharacter = this.m_characterCount;
										this.m_linkedTextComponent.ForceMeshUpdate(false, false);
										this.m_isTextTruncated = true;
									}
									characterSubstitution.index = characterCount;
									characterSubstitution.unicode = 3U;
									goto IL_4092;
								}
							}
							if (flag14 && num49 > num10 * (flag17 ? 1.05f : 1f))
							{
								if (this.m_TextWrappingMode != TextWrappingModes.NoWrap && this.m_TextWrappingMode != TextWrappingModes.PreserveWhitespaceNoWrap && this.m_characterCount != this.m_firstCharacterOfLine)
								{
									num14 = base.RestoreWordWrappingState(ref TMP_Text.m_SavedWordWrapState);
									float num53;
									if (this.m_lineHeight == -32767f)
									{
										float adjustedAscender = this.m_textInfo.characterInfo[this.m_characterCount].adjustedAscender;
										num53 = ((this.m_lineOffset > 0f && !this.m_IsDrivenLineSpacing) ? (this.m_maxLineAscender - this.m_startOfLineAscender) : 0f) - this.m_maxLineDescender + adjustedAscender + (num6 + this.m_lineSpacingDelta) * num + this.m_lineSpacing * num3;
									}
									else
									{
										num53 = this.m_lineHeight + this.m_lineSpacing * num3;
										this.m_IsDrivenLineSpacing = true;
									}
									float num54 = this.m_maxTextAscender + num53 + this.m_lineOffset - this.m_textInfo.characterInfo[this.m_characterCount].adjustedDescender;
									if (this.m_textInfo.characterInfo[this.m_characterCount - 1].character == '\u00ad' && !flag11 && (this.m_overflowMode == TextOverflowModes.Overflow || num54 < num9 + 0.0001f))
									{
										characterSubstitution.index = this.m_characterCount - 1;
										characterSubstitution.unicode = 45U;
										num14--;
										this.m_characterCount--;
										goto IL_4092;
									}
									flag11 = false;
									if (this.m_textInfo.characterInfo[this.m_characterCount].character == '\u00ad')
									{
										flag11 = true;
										goto IL_4092;
									}
									if (this.m_enableAutoSizing && flag9)
									{
										if (this.m_charWidthAdjDelta < this.m_charWidthMaxAdj / 100f && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
										{
											float num55 = num49;
											if (this.m_charWidthAdjDelta > 0f)
											{
												num55 /= 1f - this.m_charWidthAdjDelta;
											}
											float num56 = num49 - (num10 - 0.0001f) * (flag17 ? 1.05f : 1f);
											this.m_charWidthAdjDelta += num56 / num55;
											this.m_charWidthAdjDelta = Mathf.Min(this.m_charWidthAdjDelta, this.m_charWidthMaxAdj / 100f);
											return;
										}
										if (this.m_fontSize > this.m_fontSizeMin && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
										{
											this.m_maxFontSize = this.m_fontSize;
											float num57 = Mathf.Max((this.m_fontSize - this.m_minFontSize) / 2f, 0.05f);
											this.m_fontSize -= num57;
											this.m_fontSize = Mathf.Max((float)((int)(this.m_fontSize * 20f + 0.5f)) / 20f, this.m_fontSizeMin);
											return;
										}
									}
									int previous_WordBreak = TMP_Text.m_SavedSoftLineBreakState.previous_WordBreak;
									if (flag9 && previous_WordBreak != -1 && previous_WordBreak != num12)
									{
										num14 = base.RestoreWordWrappingState(ref TMP_Text.m_SavedSoftLineBreakState);
										num12 = previous_WordBreak;
										if (this.m_textInfo.characterInfo[this.m_characterCount - 1].character == '\u00ad')
										{
											characterSubstitution.index = this.m_characterCount - 1;
											characterSubstitution.unicode = 45U;
											num14--;
											this.m_characterCount--;
											goto IL_4092;
										}
									}
									if (num54 <= num9 + 0.0001f)
									{
										base.InsertNewLine(num14, num, num2, num3, num40, num26, num10, num6, ref flag8, ref num11);
										flag4 = true;
										flag9 = true;
										goto IL_4092;
									}
									if (this.m_firstOverflowCharacterIndex == -1)
									{
										this.m_firstOverflowCharacterIndex = this.m_characterCount;
									}
									if (this.m_enableAutoSizing)
									{
										if (this.m_lineSpacingDelta > this.m_lineSpacingMax && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
										{
											float num58 = (num9 - num54) / (float)(this.m_lineNumber + 1);
											this.m_lineSpacingDelta = Mathf.Max(this.m_lineSpacingDelta + num58 / num, this.m_lineSpacingMax);
											return;
										}
										if (this.m_charWidthAdjDelta < this.m_charWidthMaxAdj / 100f && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
										{
											float num59 = num49;
											if (this.m_charWidthAdjDelta > 0f)
											{
												num59 /= 1f - this.m_charWidthAdjDelta;
											}
											float num60 = num49 - (num10 - 0.0001f) * (flag17 ? 1.05f : 1f);
											this.m_charWidthAdjDelta += num60 / num59;
											this.m_charWidthAdjDelta = Mathf.Min(this.m_charWidthAdjDelta, this.m_charWidthMaxAdj / 100f);
											return;
										}
										if (this.m_fontSize > this.m_fontSizeMin && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
										{
											this.m_maxFontSize = this.m_fontSize;
											float num61 = Mathf.Max((this.m_fontSize - this.m_minFontSize) / 2f, 0.05f);
											this.m_fontSize -= num61;
											this.m_fontSize = Mathf.Max((float)((int)(this.m_fontSize * 20f + 0.5f)) / 20f, this.m_fontSizeMin);
											return;
										}
									}
									switch (this.m_overflowMode)
									{
									case TextOverflowModes.Overflow:
									case TextOverflowModes.Masking:
									case TextOverflowModes.ScrollRect:
										base.InsertNewLine(num14, num, num2, num3, num40, num26, num10, num6, ref flag8, ref num11);
										flag4 = true;
										flag9 = true;
										goto IL_4092;
									case TextOverflowModes.Ellipsis:
									{
										if (TMP_Text.m_EllipsisInsertionCandidateStack.Count == 0)
										{
											num14 = -1;
											this.m_characterCount = 0;
											characterSubstitution.index = 0;
											characterSubstitution.unicode = 3U;
											this.m_firstCharacterOfLine = 0;
											goto IL_4092;
										}
										WordWrapState wordWrapState2 = TMP_Text.m_EllipsisInsertionCandidateStack.Pop();
										num14 = base.RestoreWordWrappingState(ref wordWrapState2);
										num14--;
										this.m_characterCount--;
										characterSubstitution.index = this.m_characterCount;
										characterSubstitution.unicode = 8230U;
										num13++;
										goto IL_4092;
									}
									case TextOverflowModes.Truncate:
										num14 = base.RestoreWordWrappingState(ref TMP_Text.m_SavedLastValidState);
										characterSubstitution.index = characterCount;
										characterSubstitution.unicode = 3U;
										goto IL_4092;
									case TextOverflowModes.Page:
										this.m_isNewPage = true;
										base.InsertNewLine(num14, num, num2, num3, num40, num26, num10, num6, ref flag8, ref num11);
										this.m_startOfLineAscender = 0f;
										this.m_lineOffset = 0f;
										this.m_maxTextAscender = 0f;
										this.m_PageAscender = 0f;
										this.m_pageNumber++;
										flag4 = true;
										flag9 = true;
										goto IL_4092;
									case TextOverflowModes.Linked:
										if (this.m_linkedTextComponent != null)
										{
											this.m_linkedTextComponent.text = this.text;
											this.m_linkedTextComponent.m_inputSource = this.m_inputSource;
											this.m_linkedTextComponent.firstVisibleCharacter = this.m_characterCount;
											this.m_linkedTextComponent.ForceMeshUpdate(false, false);
											this.m_isTextTruncated = true;
										}
										characterSubstitution.index = this.m_characterCount;
										characterSubstitution.unicode = 3U;
										goto IL_4092;
									}
								}
								else
								{
									if (this.m_enableAutoSizing && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
									{
										if (this.m_charWidthAdjDelta < this.m_charWidthMaxAdj / 100f)
										{
											float num62 = num49;
											if (this.m_charWidthAdjDelta > 0f)
											{
												num62 /= 1f - this.m_charWidthAdjDelta;
											}
											float num63 = num49 - (num10 - 0.0001f) * (flag17 ? 1.05f : 1f);
											this.m_charWidthAdjDelta += num63 / num62;
											this.m_charWidthAdjDelta = Mathf.Min(this.m_charWidthAdjDelta, this.m_charWidthMaxAdj / 100f);
											return;
										}
										if (this.m_fontSize > this.m_fontSizeMin)
										{
											this.m_maxFontSize = this.m_fontSize;
											float num64 = Mathf.Max((this.m_fontSize - this.m_minFontSize) / 2f, 0.05f);
											this.m_fontSize -= num64;
											this.m_fontSize = Mathf.Max((float)((int)(this.m_fontSize * 20f + 0.5f)) / 20f, this.m_fontSizeMin);
											return;
										}
									}
									switch (this.m_overflowMode)
									{
									case TextOverflowModes.Ellipsis:
									{
										if (TMP_Text.m_EllipsisInsertionCandidateStack.Count == 0)
										{
											num14 = -1;
											this.m_characterCount = 0;
											characterSubstitution.index = 0;
											characterSubstitution.unicode = 3U;
											this.m_firstCharacterOfLine = 0;
											goto IL_4092;
										}
										WordWrapState wordWrapState3 = TMP_Text.m_EllipsisInsertionCandidateStack.Pop();
										num14 = base.RestoreWordWrappingState(ref wordWrapState3);
										num14--;
										this.m_characterCount--;
										characterSubstitution.index = this.m_characterCount;
										characterSubstitution.unicode = 8230U;
										num13++;
										goto IL_4092;
									}
									case TextOverflowModes.Truncate:
										num14 = base.RestoreWordWrappingState(ref TMP_Text.m_SavedWordWrapState);
										characterSubstitution.index = characterCount;
										characterSubstitution.unicode = 3U;
										goto IL_4092;
									case TextOverflowModes.Linked:
										num14 = base.RestoreWordWrappingState(ref TMP_Text.m_SavedWordWrapState);
										if (this.m_linkedTextComponent != null)
										{
											this.m_linkedTextComponent.text = this.text;
											this.m_linkedTextComponent.m_inputSource = this.m_inputSource;
											this.m_linkedTextComponent.firstVisibleCharacter = this.m_characterCount;
											this.m_linkedTextComponent.ForceMeshUpdate(false, false);
											this.m_isTextTruncated = true;
										}
										characterSubstitution.index = this.m_characterCount;
										characterSubstitution.unicode = 3U;
										goto IL_4092;
									}
								}
							}
							if (flag13)
							{
								this.m_textInfo.characterInfo[this.m_characterCount].isVisible = false;
								this.m_lastVisibleCharacterOfLine = this.m_characterCount;
								TMP_LineInfo[] lineInfo = this.m_textInfo.lineInfo;
								int lineNumber = this.m_lineNumber;
								this.m_lineVisibleSpaceCount = (lineInfo[lineNumber].spaceCount = lineInfo[lineNumber].spaceCount + 1);
								this.m_textInfo.lineInfo[this.m_lineNumber].marginLeft = num47;
								this.m_textInfo.lineInfo[this.m_lineNumber].marginRight = num48;
								this.m_textInfo.spaceCount++;
								if (num4 == 160U)
								{
									TMP_LineInfo[] lineInfo2 = this.m_textInfo.lineInfo;
									int lineNumber2 = this.m_lineNumber;
									lineInfo2[lineNumber2].controlCharacterCount = lineInfo2[lineNumber2].controlCharacterCount + 1;
								}
							}
							else if (num4 == 173U)
							{
								this.m_textInfo.characterInfo[this.m_characterCount].isVisible = false;
							}
							else
							{
								Color32 color;
								if (this.m_overrideHtmlColors)
								{
									color = this.m_fontColor32;
								}
								else
								{
									color = this.m_htmlColor;
								}
								if (this.m_textElementType == TMP_TextElementType.Character)
								{
									this.SaveGlyphVertexInfo(num5, num39, color);
								}
								else if (this.m_textElementType == TMP_TextElementType.Sprite)
								{
									this.SaveSpriteVertexInfo(color);
								}
								if (flag4)
								{
									flag4 = false;
									this.m_firstVisibleCharacterOfLine = this.m_characterCount;
								}
								this.m_lineVisibleCharacterCount++;
								this.m_lastVisibleCharacterOfLine = this.m_characterCount;
								this.m_textInfo.lineInfo[this.m_lineNumber].marginLeft = num47;
								this.m_textInfo.lineInfo[this.m_lineNumber].marginRight = num48;
							}
						}
						else
						{
							if (this.m_overflowMode == TextOverflowModes.Linked && (num4 == 10U || num4 == 11U))
							{
								float num65 = this.m_maxTextAscender - (this.m_maxLineDescender - this.m_lineOffset) + ((this.m_lineOffset > 0f && !this.m_IsDrivenLineSpacing) ? (this.m_maxLineAscender - this.m_startOfLineAscender) : 0f);
								int characterCount2 = this.m_characterCount;
								if (num65 > num9 + 0.0001f)
								{
									if (this.m_firstOverflowCharacterIndex == -1)
									{
										this.m_firstOverflowCharacterIndex = this.m_characterCount;
									}
									num14 = base.RestoreWordWrappingState(ref TMP_Text.m_SavedLastValidState);
									if (this.m_linkedTextComponent != null)
									{
										this.m_linkedTextComponent.text = this.text;
										this.m_linkedTextComponent.m_inputSource = this.m_inputSource;
										this.m_linkedTextComponent.firstVisibleCharacter = this.m_characterCount;
										this.m_linkedTextComponent.ForceMeshUpdate(false, false);
										this.m_isTextTruncated = true;
									}
									characterSubstitution.index = characterCount2;
									characterSubstitution.unicode = 3U;
									goto IL_4092;
								}
							}
							if ((num4 == 10U || num4 == 11U || num4 == 160U || num4 == 8199U || num4 == 8232U || num4 == 8233U || char.IsSeparator((char)num4)) && num4 != 173U && num4 != 8203U && num4 != 8288U)
							{
								TMP_LineInfo[] lineInfo3 = this.m_textInfo.lineInfo;
								int lineNumber3 = this.m_lineNumber;
								lineInfo3[lineNumber3].spaceCount = lineInfo3[lineNumber3].spaceCount + 1;
								this.m_textInfo.spaceCount++;
							}
							if (num4 == 160U)
							{
								TMP_LineInfo[] lineInfo4 = this.m_textInfo.lineInfo;
								int lineNumber4 = this.m_lineNumber;
								lineInfo4[lineNumber4].controlCharacterCount = lineInfo4[lineNumber4].controlCharacterCount + 1;
							}
						}
						if (this.m_overflowMode == TextOverflowModes.Ellipsis && (!flag12 || num4 == 45U))
						{
							float num66 = this.m_currentFontSize / (float)this.m_Ellipsis.fontAsset.m_FaceInfo.pointSize * this.m_Ellipsis.fontAsset.m_FaceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f) * this.m_fontScaleMultiplier * this.m_Ellipsis.character.m_Scale * this.m_Ellipsis.character.m_Glyph.scale;
							float num67 = this.m_marginLeft;
							float num68 = this.m_marginRight;
							if (num4 == 10U && this.m_characterCount != this.m_firstCharacterOfLine)
							{
								num66 = this.m_textInfo.characterInfo[this.m_characterCount - 1].pointSize / (float)this.m_Ellipsis.fontAsset.m_FaceInfo.pointSize * this.m_Ellipsis.fontAsset.m_FaceInfo.scale * (this.m_isOrthographic ? 1f : 0.1f) * this.m_fontScaleMultiplier * this.m_Ellipsis.character.m_Scale * this.m_Ellipsis.character.m_Glyph.scale;
								num67 = this.m_textInfo.lineInfo[this.m_lineNumber].marginLeft;
								num68 = this.m_textInfo.lineInfo[this.m_lineNumber].marginRight;
							}
							float num69 = this.m_maxTextAscender - (this.m_maxLineDescender - this.m_lineOffset) + ((this.m_lineOffset > 0f && !this.m_IsDrivenLineSpacing) ? (this.m_maxLineAscender - this.m_startOfLineAscender) : 0f);
							float num70 = Mathf.Abs(this.m_xAdvance) + ((!this.m_isRightToLeft) ? this.m_Ellipsis.character.m_Glyph.metrics.horizontalAdvance : 0f) * (1f - this.m_charWidthAdjDelta) * num66;
							float num71 = ((this.m_width != -1f) ? Mathf.Min(num8 + 0.0001f - num67 - num68, this.m_width) : (num8 + 0.0001f - num67 - num68));
							if (num70 < num71 * (flag17 ? 1.05f : 1f) && num69 < num9 + 0.0001f)
							{
								base.SaveWordWrappingState(ref TMP_Text.m_SavedEllipsisState, num14, this.m_characterCount);
								TMP_Text.m_EllipsisInsertionCandidateStack.Push(TMP_Text.m_SavedEllipsisState);
							}
						}
						this.m_textInfo.characterInfo[this.m_characterCount].lineNumber = this.m_lineNumber;
						this.m_textInfo.characterInfo[this.m_characterCount].pageNumber = this.m_pageNumber;
						if ((num4 != 10U && num4 != 11U && num4 != 13U && !flag12) || this.m_textInfo.lineInfo[this.m_lineNumber].characterCount == 1)
						{
							this.m_textInfo.lineInfo[this.m_lineNumber].alignment = this.m_lineJustification;
						}
						if (num4 == 9U)
						{
							float num72 = this.m_currentFontAsset.m_FaceInfo.tabWidth * (float)this.m_currentFontAsset.tabSize * num2;
							float num73 = Mathf.Ceil(this.m_xAdvance / num72) * num72;
							this.m_xAdvance = ((num73 > this.m_xAdvance) ? num73 : (this.m_xAdvance + num72));
						}
						else if (this.m_monoSpacing != 0f)
						{
							float num74;
							if (this.m_duoSpace && (num4 == 46U || num4 == 58U || num4 == 44U))
							{
								num74 = this.m_monoSpacing / 2f - num38;
							}
							else
							{
								num74 = this.m_monoSpacing - num38;
							}
							this.m_xAdvance += (num74 + (this.m_currentFontAsset.normalSpacingOffset + num26) * num3 + this.m_cSpacing) * (1f - this.m_charWidthAdjDelta);
							if (flag13 || num4 == 8203U)
							{
								this.m_xAdvance += this.m_wordSpacing * num3;
							}
						}
						else if (this.m_isRightToLeft)
						{
							this.m_xAdvance -= (glyphValueRecord.xAdvance * num2 + (this.m_currentFontAsset.normalSpacingOffset + num26 + num40) * num3 + this.m_cSpacing) * (1f - this.m_charWidthAdjDelta);
							if (flag13 || num4 == 8203U)
							{
								this.m_xAdvance -= this.m_wordSpacing * num3;
							}
						}
						else
						{
							this.m_xAdvance += ((glyphMetrics.horizontalAdvance * this.m_FXScale.x + glyphValueRecord.xAdvance) * num2 + (this.m_currentFontAsset.normalSpacingOffset + num26 + num40) * num3 + this.m_cSpacing) * (1f - this.m_charWidthAdjDelta);
							if (flag13 || num4 == 8203U)
							{
								this.m_xAdvance += this.m_wordSpacing * num3;
							}
						}
						this.m_textInfo.characterInfo[this.m_characterCount].xAdvance = this.m_xAdvance;
						if (num4 == 13U)
						{
							this.m_xAdvance = 0f + this.tag_Indent;
						}
						if (this.m_overflowMode == TextOverflowModes.Page && num4 != 10U && num4 != 11U && num4 != 13U && num4 != 8232U && num4 != 8233U)
						{
							if (this.m_pageNumber + 1 > this.m_textInfo.pageInfo.Length)
							{
								TMP_TextInfo.Resize<TMP_PageInfo>(ref this.m_textInfo.pageInfo, this.m_pageNumber + 1, true);
							}
							this.m_textInfo.pageInfo[this.m_pageNumber].ascender = this.m_PageAscender;
							this.m_textInfo.pageInfo[this.m_pageNumber].descender = ((this.m_ElementDescender < this.m_textInfo.pageInfo[this.m_pageNumber].descender) ? this.m_ElementDescender : this.m_textInfo.pageInfo[this.m_pageNumber].descender);
							if (this.m_isNewPage)
							{
								this.m_isNewPage = false;
								this.m_textInfo.pageInfo[this.m_pageNumber].firstCharacterIndex = this.m_characterCount;
							}
							this.m_textInfo.pageInfo[this.m_pageNumber].lastCharacterIndex = this.m_characterCount;
						}
						if (num4 == 10U || num4 == 11U || num4 == 3U || num4 == 8232U || num4 == 8233U || (num4 == 45U && flag12) || this.m_characterCount == totalCharacterCount - 1)
						{
							float num75 = this.m_maxLineAscender - this.m_startOfLineAscender;
							if (this.m_lineOffset > 0f && Math.Abs(num75) > 0.01f && !this.m_IsDrivenLineSpacing && !this.m_isNewPage)
							{
								base.AdjustLineOffset(this.m_firstCharacterOfLine, this.m_characterCount, num75);
								this.m_ElementDescender -= num75;
								this.m_lineOffset += num75;
								if (TMP_Text.m_SavedEllipsisState.lineNumber == this.m_lineNumber)
								{
									TMP_Text.m_SavedEllipsisState = TMP_Text.m_EllipsisInsertionCandidateStack.Pop();
									TMP_Text.m_SavedEllipsisState.startOfLineAscender = TMP_Text.m_SavedEllipsisState.startOfLineAscender + num75;
									TMP_Text.m_SavedEllipsisState.lineOffset = TMP_Text.m_SavedEllipsisState.lineOffset + num75;
									TMP_Text.m_EllipsisInsertionCandidateStack.Push(TMP_Text.m_SavedEllipsisState);
								}
							}
							this.m_isNewPage = false;
							float num76 = this.m_maxLineAscender - this.m_lineOffset;
							float num77 = this.m_maxLineDescender - this.m_lineOffset;
							this.m_ElementDescender = ((this.m_ElementDescender < num77) ? this.m_ElementDescender : num77);
							if (!flag8)
							{
								num11 = this.m_ElementDescender;
							}
							if (this.m_useMaxVisibleDescender && (this.m_characterCount >= this.m_maxVisibleCharacters || this.m_lineNumber >= this.m_maxVisibleLines))
							{
								flag8 = true;
							}
							this.m_textInfo.lineInfo[this.m_lineNumber].firstCharacterIndex = this.m_firstCharacterOfLine;
							this.m_textInfo.lineInfo[this.m_lineNumber].firstVisibleCharacterIndex = (this.m_firstVisibleCharacterOfLine = ((this.m_firstCharacterOfLine > this.m_firstVisibleCharacterOfLine) ? this.m_firstCharacterOfLine : this.m_firstVisibleCharacterOfLine));
							this.m_textInfo.lineInfo[this.m_lineNumber].lastCharacterIndex = (this.m_lastCharacterOfLine = this.m_characterCount);
							this.m_textInfo.lineInfo[this.m_lineNumber].lastVisibleCharacterIndex = (this.m_lastVisibleCharacterOfLine = ((this.m_lastVisibleCharacterOfLine < this.m_firstVisibleCharacterOfLine) ? this.m_firstVisibleCharacterOfLine : this.m_lastVisibleCharacterOfLine));
							this.m_textInfo.lineInfo[this.m_lineNumber].characterCount = this.m_textInfo.lineInfo[this.m_lineNumber].lastCharacterIndex - this.m_textInfo.lineInfo[this.m_lineNumber].firstCharacterIndex + 1;
							this.m_textInfo.lineInfo[this.m_lineNumber].visibleCharacterCount = this.m_lineVisibleCharacterCount;
							this.m_textInfo.lineInfo[this.m_lineNumber].visibleSpaceCount = this.m_textInfo.lineInfo[this.m_lineNumber].lastVisibleCharacterIndex + 1 - this.m_lineVisibleCharacterCount;
							this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.min = new Vector2(this.m_textInfo.characterInfo[this.m_firstVisibleCharacterOfLine].bottomLeft.x, num77);
							this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.max = new Vector2(this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].topRight.x, num76);
							this.m_textInfo.lineInfo[this.m_lineNumber].length = this.m_textInfo.lineInfo[this.m_lineNumber].lineExtents.max.x - num5 * num2;
							this.m_textInfo.lineInfo[this.m_lineNumber].width = num10;
							if (this.m_textInfo.lineInfo[this.m_lineNumber].characterCount == 1)
							{
								this.m_textInfo.lineInfo[this.m_lineNumber].alignment = this.m_lineJustification;
							}
							float num78 = ((this.m_currentFontAsset.normalSpacingOffset + num26 + num40) * num3 + this.m_cSpacing) * (1f - this.m_charWidthAdjDelta);
							if (this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].isVisible)
							{
								this.m_textInfo.lineInfo[this.m_lineNumber].maxAdvance = this.m_textInfo.characterInfo[this.m_lastVisibleCharacterOfLine].xAdvance + (this.m_isRightToLeft ? num78 : (-num78));
							}
							else
							{
								this.m_textInfo.lineInfo[this.m_lineNumber].maxAdvance = this.m_textInfo.characterInfo[this.m_lastCharacterOfLine].xAdvance + (this.m_isRightToLeft ? num78 : (-num78));
							}
							this.m_textInfo.lineInfo[this.m_lineNumber].baseline = 0f - this.m_lineOffset;
							this.m_textInfo.lineInfo[this.m_lineNumber].ascender = num76;
							this.m_textInfo.lineInfo[this.m_lineNumber].descender = num77;
							this.m_textInfo.lineInfo[this.m_lineNumber].lineHeight = num76 - num77 + num6 * num;
							if (num4 == 10U || num4 == 11U || (num4 == 45U && flag12) || num4 == 8232U || num4 == 8233U)
							{
								base.SaveWordWrappingState(ref TMP_Text.m_SavedLineState, num14, this.m_characterCount);
								this.m_lineNumber++;
								flag4 = true;
								flag10 = false;
								flag9 = true;
								this.m_firstCharacterOfLine = this.m_characterCount + 1;
								this.m_lineVisibleCharacterCount = 0;
								this.m_lineVisibleSpaceCount = 0;
								if (this.m_lineNumber >= this.m_textInfo.lineInfo.Length)
								{
									base.ResizeLineExtents(this.m_lineNumber);
								}
								float adjustedAscender2 = this.m_textInfo.characterInfo[this.m_characterCount].adjustedAscender;
								if (this.m_lineHeight == -32767f)
								{
									float num79 = 0f - this.m_maxLineDescender + adjustedAscender2 + (num6 + this.m_lineSpacingDelta) * num + (this.m_lineSpacing + ((num4 == 10U || num4 == 8233U) ? this.m_paragraphSpacing : 0f)) * num3;
									this.m_lineOffset += num79;
									this.m_IsDrivenLineSpacing = false;
								}
								else
								{
									this.m_lineOffset += this.m_lineHeight + (this.m_lineSpacing + ((num4 == 10U || num4 == 8233U) ? this.m_paragraphSpacing : 0f)) * num3;
									this.m_IsDrivenLineSpacing = true;
								}
								this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
								this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
								this.m_startOfLineAscender = adjustedAscender2;
								this.m_xAdvance = 0f + this.tag_LineIndent + this.tag_Indent;
								base.SaveWordWrappingState(ref TMP_Text.m_SavedWordWrapState, num14, this.m_characterCount);
								base.SaveWordWrappingState(ref TMP_Text.m_SavedLastValidState, num14, this.m_characterCount);
								this.m_characterCount++;
								goto IL_4092;
							}
							if (num4 == 3U)
							{
								num14 = this.m_TextProcessingArray.Length;
							}
						}
						if (this.m_textInfo.characterInfo[this.m_characterCount].isVisible)
						{
							this.m_meshExtents.min.x = Mathf.Min(this.m_meshExtents.min.x, this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft.x);
							this.m_meshExtents.min.y = Mathf.Min(this.m_meshExtents.min.y, this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft.y);
							this.m_meshExtents.max.x = Mathf.Max(this.m_meshExtents.max.x, this.m_textInfo.characterInfo[this.m_characterCount].topRight.x);
							this.m_meshExtents.max.y = Mathf.Max(this.m_meshExtents.max.y, this.m_textInfo.characterInfo[this.m_characterCount].topRight.y);
						}
						if ((this.m_TextWrappingMode != TextWrappingModes.NoWrap && this.m_TextWrappingMode != TextWrappingModes.PreserveWhitespaceNoWrap) || this.m_overflowMode == TextOverflowModes.Truncate || this.m_overflowMode == TextOverflowModes.Ellipsis || this.m_overflowMode == TextOverflowModes.Linked)
						{
							bool flag18 = false;
							bool flag19 = false;
							if ((flag13 || num4 == 8203U || num4 == 45U || num4 == 173U) && (!this.m_isNonBreakingSpace || flag10) && num4 != 160U && num4 != 8199U && num4 != 8209U && num4 != 8239U && num4 != 8288U)
							{
								if (num4 != 45U || this.m_characterCount <= 0 || !char.IsWhiteSpace(this.m_textInfo.characterInfo[this.m_characterCount - 1].character))
								{
									flag9 = false;
									flag18 = true;
									TMP_Text.m_SavedSoftLineBreakState.previous_WordBreak = -1;
								}
							}
							else if (!this.m_isNonBreakingSpace && ((TMP_TextParsingUtilities.IsHangul(num4) && !TMP_Settings.useModernHangulLineBreakingRules) || TMP_TextParsingUtilities.IsCJK(num4)))
							{
								bool flag20 = TMP_Settings.linebreakingRules.leadingCharacters.Contains(num4);
								bool flag21 = this.m_characterCount < totalCharacterCount - 1 && TMP_Settings.linebreakingRules.followingCharacters.Contains((uint)this.m_textInfo.characterInfo[this.m_characterCount + 1].character);
								if (!flag20)
								{
									if (!flag21)
									{
										flag9 = false;
										flag18 = true;
									}
									if (flag9)
									{
										if (flag13)
										{
											flag19 = true;
										}
										flag18 = true;
									}
								}
								else if (flag9 && flag16)
								{
									if (flag13)
									{
										flag19 = true;
									}
									flag18 = true;
								}
							}
							else if (!this.m_isNonBreakingSpace && this.m_characterCount + 1 < totalCharacterCount && TMP_TextParsingUtilities.IsCJK((uint)this.m_textInfo.characterInfo[this.m_characterCount + 1].character))
							{
								flag18 = true;
							}
							else if (flag9)
							{
								if ((flag13 && num4 != 160U) || (num4 == 173U && !flag11))
								{
									flag19 = true;
								}
								flag18 = true;
							}
							if (flag18)
							{
								base.SaveWordWrappingState(ref TMP_Text.m_SavedWordWrapState, num14, this.m_characterCount);
							}
							if (flag19)
							{
								base.SaveWordWrappingState(ref TMP_Text.m_SavedSoftLineBreakState, num14, this.m_characterCount);
							}
						}
						base.SaveWordWrappingState(ref TMP_Text.m_SavedLastValidState, num14, this.m_characterCount);
						this.m_characterCount++;
					}
				}
				IL_4092:
				num14++;
			}
			float num80 = this.m_maxFontSize - this.m_minFontSize;
			if (this.m_enableAutoSizing && num80 > 0.051f && this.m_fontSize < this.m_fontSizeMax && this.m_AutoSizeIterationCount < this.m_AutoSizeMaxIterationCount)
			{
				if (this.m_charWidthAdjDelta < this.m_charWidthMaxAdj / 100f)
				{
					this.m_charWidthAdjDelta = 0f;
				}
				this.m_minFontSize = this.m_fontSize;
				float num81 = Mathf.Max((this.m_maxFontSize - this.m_fontSize) / 2f, 0.05f);
				this.m_fontSize += num81;
				this.m_fontSize = Mathf.Min((float)((int)(this.m_fontSize * 20f + 0.5f)) / 20f, this.m_fontSizeMax);
				return;
			}
			this.m_IsAutoSizePointSizeSet = true;
			if (this.m_AutoSizeIterationCount >= this.m_AutoSizeMaxIterationCount)
			{
				Debug.Log("Auto Size Iteration Count: " + this.m_AutoSizeIterationCount.ToString() + ". Final Point Size: " + this.m_fontSize.ToString());
			}
			if (this.m_characterCount == 0 || (this.m_characterCount == 1 && num4 == 3U))
			{
				this.ClearMesh();
				TMPro_EventManager.ON_TEXT_CHANGED(this);
				return;
			}
			int num82 = TMP_Text.m_materialReferences[this.m_Underline.materialIndex].referenceCount * 4;
			this.m_textInfo.meshInfo[0].Clear(false);
			Vector3 vector10 = Vector3.zero;
			Vector3[] rectTransformCorners = this.m_RectTransformCorners;
			VerticalAlignmentOptions verticalAlignment = this.m_VerticalAlignment;
			if (verticalAlignment <= VerticalAlignmentOptions.Bottom)
			{
				if (verticalAlignment != VerticalAlignmentOptions.Top)
				{
					if (verticalAlignment != VerticalAlignmentOptions.Middle)
					{
						if (verticalAlignment == VerticalAlignmentOptions.Bottom)
						{
							if (this.m_overflowMode != TextOverflowModes.Page)
							{
								vector10 = rectTransformCorners[0] + new Vector3(0f + margin.x, 0f - num11 + margin.w, 0f);
							}
							else
							{
								vector10 = rectTransformCorners[0] + new Vector3(0f + margin.x, 0f - this.m_textInfo.pageInfo[num7].descender + margin.w, 0f);
							}
						}
					}
					else if (this.m_overflowMode != TextOverflowModes.Page)
					{
						vector10 = (rectTransformCorners[0] + rectTransformCorners[1]) / 2f + new Vector3(0f + margin.x, 0f - (this.m_maxTextAscender + margin.y + num11 - margin.w) / 2f, 0f);
					}
					else
					{
						vector10 = (rectTransformCorners[0] + rectTransformCorners[1]) / 2f + new Vector3(0f + margin.x, 0f - (this.m_textInfo.pageInfo[num7].ascender + margin.y + this.m_textInfo.pageInfo[num7].descender - margin.w) / 2f, 0f);
					}
				}
				else if (this.m_overflowMode != TextOverflowModes.Page)
				{
					vector10 = rectTransformCorners[1] + new Vector3(0f + margin.x, 0f - this.m_maxTextAscender - margin.y, 0f);
				}
				else
				{
					vector10 = rectTransformCorners[1] + new Vector3(0f + margin.x, 0f - this.m_textInfo.pageInfo[num7].ascender - margin.y, 0f);
				}
			}
			else if (verticalAlignment != VerticalAlignmentOptions.Baseline)
			{
				if (verticalAlignment != VerticalAlignmentOptions.Geometry)
				{
					if (verticalAlignment == VerticalAlignmentOptions.Capline)
					{
						vector10 = (rectTransformCorners[0] + rectTransformCorners[1]) / 2f + new Vector3(0f + margin.x, 0f - (this.m_maxCapHeight - margin.y - margin.w) / 2f, 0f);
					}
				}
				else
				{
					vector10 = (rectTransformCorners[0] + rectTransformCorners[1]) / 2f + new Vector3(0f + margin.x, 0f - (this.m_meshExtents.max.y + margin.y + this.m_meshExtents.min.y - margin.w) / 2f, 0f);
				}
			}
			else
			{
				vector10 = (rectTransformCorners[0] + rectTransformCorners[1]) / 2f + new Vector3(0f + margin.x, 0f, 0f);
			}
			Vector3 vector11 = Vector3.zero;
			Vector3 vector12 = Vector3.zero;
			int num83 = 0;
			int num84 = 0;
			int num85 = 0;
			bool flag22 = false;
			bool flag23 = false;
			int num86 = 0;
			bool flag24 = !(this.m_canvas.worldCamera == null);
			float num87 = (this.m_previousLossyScaleY = base.transform.lossyScale.y);
			RenderMode renderMode = this.m_canvas.renderMode;
			float scaleFactor = this.m_canvas.scaleFactor;
			Color32 color2 = Color.white;
			Color32 color3 = Color.white;
			HighlightState highlightState = new HighlightState(new Color32(byte.MaxValue, byte.MaxValue, 0, 64), TMP_Offset.zero);
			float num88 = 0f;
			float num89 = 0f;
			float num90 = 0f;
			float num91 = 0f;
			float num92 = TMP_Text.k_LargePositiveFloat;
			int num93 = 0;
			float num94 = 0f;
			float num95 = 0f;
			float num96 = 0f;
			TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
			int i = 0;
			while (i < this.m_characterCount)
			{
				TMP_FontAsset fontAsset = characterInfo[i].fontAsset;
				char character = characterInfo[i].character;
				bool flag25 = char.IsWhiteSpace(character);
				int lineNumber5 = characterInfo[i].lineNumber;
				TMP_LineInfo tmp_LineInfo = this.m_textInfo.lineInfo[lineNumber5];
				num84 = lineNumber5 + 1;
				HorizontalAlignmentOptions alignment = tmp_LineInfo.alignment;
				if (alignment <= HorizontalAlignmentOptions.Justified)
				{
					switch (alignment)
					{
					case HorizontalAlignmentOptions.Left:
						if (!this.m_isRightToLeft)
						{
							vector11 = new Vector3(0f + tmp_LineInfo.marginLeft, 0f, 0f);
						}
						else
						{
							vector11 = new Vector3(0f - tmp_LineInfo.maxAdvance, 0f, 0f);
						}
						break;
					case HorizontalAlignmentOptions.Center:
						vector11 = new Vector3(tmp_LineInfo.marginLeft + tmp_LineInfo.width / 2f - tmp_LineInfo.maxAdvance / 2f, 0f, 0f);
						break;
					case (HorizontalAlignmentOptions)3:
						break;
					case HorizontalAlignmentOptions.Right:
						if (!this.m_isRightToLeft)
						{
							vector11 = new Vector3(tmp_LineInfo.marginLeft + tmp_LineInfo.width - tmp_LineInfo.maxAdvance, 0f, 0f);
						}
						else
						{
							vector11 = new Vector3(tmp_LineInfo.marginLeft + tmp_LineInfo.width, 0f, 0f);
						}
						break;
					default:
						if (alignment == HorizontalAlignmentOptions.Justified)
						{
							goto IL_48AD;
						}
						break;
					}
				}
				else
				{
					if (alignment == HorizontalAlignmentOptions.Flush)
					{
						goto IL_48AD;
					}
					if (alignment == HorizontalAlignmentOptions.Geometry)
					{
						vector11 = new Vector3(tmp_LineInfo.marginLeft + tmp_LineInfo.width / 2f - (tmp_LineInfo.lineExtents.min.x + tmp_LineInfo.lineExtents.max.x) / 2f, 0f, 0f);
					}
				}
				IL_4B2B:
				vector12 = vector10 + vector11;
				bool isVisible = characterInfo[i].isVisible;
				if (isVisible)
				{
					TMP_TextElementType elementType = characterInfo[i].elementType;
					if (elementType != TMP_TextElementType.Character)
					{
						if (elementType != TMP_TextElementType.Sprite)
						{
						}
					}
					else
					{
						Extents lineExtents = tmp_LineInfo.lineExtents;
						float num97 = this.m_uvLineOffset * (float)lineNumber5 % 1f;
						switch (this.m_horizontalMapping)
						{
						case TextureMappingOptions.Character:
							characterInfo[i].vertex_BL.uv2.x = 0f;
							characterInfo[i].vertex_TL.uv2.x = 0f;
							characterInfo[i].vertex_TR.uv2.x = 1f;
							characterInfo[i].vertex_BR.uv2.x = 1f;
							break;
						case TextureMappingOptions.Line:
							if (this.m_textAlignment != TextAlignmentOptions.Justified)
							{
								characterInfo[i].vertex_BL.uv2.x = (characterInfo[i].vertex_BL.position.x - lineExtents.min.x) / (lineExtents.max.x - lineExtents.min.x) + num97;
								characterInfo[i].vertex_TL.uv2.x = (characterInfo[i].vertex_TL.position.x - lineExtents.min.x) / (lineExtents.max.x - lineExtents.min.x) + num97;
								characterInfo[i].vertex_TR.uv2.x = (characterInfo[i].vertex_TR.position.x - lineExtents.min.x) / (lineExtents.max.x - lineExtents.min.x) + num97;
								characterInfo[i].vertex_BR.uv2.x = (characterInfo[i].vertex_BR.position.x - lineExtents.min.x) / (lineExtents.max.x - lineExtents.min.x) + num97;
							}
							else
							{
								characterInfo[i].vertex_BL.uv2.x = (characterInfo[i].vertex_BL.position.x + vector11.x - this.m_meshExtents.min.x) / (this.m_meshExtents.max.x - this.m_meshExtents.min.x) + num97;
								characterInfo[i].vertex_TL.uv2.x = (characterInfo[i].vertex_TL.position.x + vector11.x - this.m_meshExtents.min.x) / (this.m_meshExtents.max.x - this.m_meshExtents.min.x) + num97;
								characterInfo[i].vertex_TR.uv2.x = (characterInfo[i].vertex_TR.position.x + vector11.x - this.m_meshExtents.min.x) / (this.m_meshExtents.max.x - this.m_meshExtents.min.x) + num97;
								characterInfo[i].vertex_BR.uv2.x = (characterInfo[i].vertex_BR.position.x + vector11.x - this.m_meshExtents.min.x) / (this.m_meshExtents.max.x - this.m_meshExtents.min.x) + num97;
							}
							break;
						case TextureMappingOptions.Paragraph:
							characterInfo[i].vertex_BL.uv2.x = (characterInfo[i].vertex_BL.position.x + vector11.x - this.m_meshExtents.min.x) / (this.m_meshExtents.max.x - this.m_meshExtents.min.x) + num97;
							characterInfo[i].vertex_TL.uv2.x = (characterInfo[i].vertex_TL.position.x + vector11.x - this.m_meshExtents.min.x) / (this.m_meshExtents.max.x - this.m_meshExtents.min.x) + num97;
							characterInfo[i].vertex_TR.uv2.x = (characterInfo[i].vertex_TR.position.x + vector11.x - this.m_meshExtents.min.x) / (this.m_meshExtents.max.x - this.m_meshExtents.min.x) + num97;
							characterInfo[i].vertex_BR.uv2.x = (characterInfo[i].vertex_BR.position.x + vector11.x - this.m_meshExtents.min.x) / (this.m_meshExtents.max.x - this.m_meshExtents.min.x) + num97;
							break;
						case TextureMappingOptions.MatchAspect:
						{
							switch (this.m_verticalMapping)
							{
							case TextureMappingOptions.Character:
								characterInfo[i].vertex_BL.uv2.y = 0f;
								characterInfo[i].vertex_TL.uv2.y = 1f;
								characterInfo[i].vertex_TR.uv2.y = 0f;
								characterInfo[i].vertex_BR.uv2.y = 1f;
								break;
							case TextureMappingOptions.Line:
								characterInfo[i].vertex_BL.uv2.y = (characterInfo[i].vertex_BL.position.y - lineExtents.min.y) / (lineExtents.max.y - lineExtents.min.y) + num97;
								characterInfo[i].vertex_TL.uv2.y = (characterInfo[i].vertex_TL.position.y - lineExtents.min.y) / (lineExtents.max.y - lineExtents.min.y) + num97;
								characterInfo[i].vertex_TR.uv2.y = characterInfo[i].vertex_BL.uv2.y;
								characterInfo[i].vertex_BR.uv2.y = characterInfo[i].vertex_TL.uv2.y;
								break;
							case TextureMappingOptions.Paragraph:
								characterInfo[i].vertex_BL.uv2.y = (characterInfo[i].vertex_BL.position.y - this.m_meshExtents.min.y) / (this.m_meshExtents.max.y - this.m_meshExtents.min.y) + num97;
								characterInfo[i].vertex_TL.uv2.y = (characterInfo[i].vertex_TL.position.y - this.m_meshExtents.min.y) / (this.m_meshExtents.max.y - this.m_meshExtents.min.y) + num97;
								characterInfo[i].vertex_TR.uv2.y = characterInfo[i].vertex_BL.uv2.y;
								characterInfo[i].vertex_BR.uv2.y = characterInfo[i].vertex_TL.uv2.y;
								break;
							case TextureMappingOptions.MatchAspect:
								Debug.Log("ERROR: Cannot Match both Vertical & Horizontal.");
								break;
							}
							float num98 = (1f - (characterInfo[i].vertex_BL.uv2.y + characterInfo[i].vertex_TL.uv2.y) * characterInfo[i].aspectRatio) / 2f;
							characterInfo[i].vertex_BL.uv2.x = characterInfo[i].vertex_BL.uv2.y * characterInfo[i].aspectRatio + num98 + num97;
							characterInfo[i].vertex_TL.uv2.x = characterInfo[i].vertex_BL.uv2.x;
							characterInfo[i].vertex_TR.uv2.x = characterInfo[i].vertex_TL.uv2.y * characterInfo[i].aspectRatio + num98 + num97;
							characterInfo[i].vertex_BR.uv2.x = characterInfo[i].vertex_TR.uv2.x;
							break;
						}
						}
						switch (this.m_verticalMapping)
						{
						case TextureMappingOptions.Character:
							characterInfo[i].vertex_BL.uv2.y = 0f;
							characterInfo[i].vertex_TL.uv2.y = 1f;
							characterInfo[i].vertex_TR.uv2.y = 1f;
							characterInfo[i].vertex_BR.uv2.y = 0f;
							break;
						case TextureMappingOptions.Line:
							characterInfo[i].vertex_BL.uv2.y = (characterInfo[i].vertex_BL.position.y - tmp_LineInfo.descender) / (tmp_LineInfo.ascender - tmp_LineInfo.descender);
							characterInfo[i].vertex_TL.uv2.y = (characterInfo[i].vertex_TL.position.y - tmp_LineInfo.descender) / (tmp_LineInfo.ascender - tmp_LineInfo.descender);
							characterInfo[i].vertex_TR.uv2.y = characterInfo[i].vertex_TL.uv2.y;
							characterInfo[i].vertex_BR.uv2.y = characterInfo[i].vertex_BL.uv2.y;
							break;
						case TextureMappingOptions.Paragraph:
							characterInfo[i].vertex_BL.uv2.y = (characterInfo[i].vertex_BL.position.y - this.m_meshExtents.min.y) / (this.m_meshExtents.max.y - this.m_meshExtents.min.y);
							characterInfo[i].vertex_TL.uv2.y = (characterInfo[i].vertex_TL.position.y - this.m_meshExtents.min.y) / (this.m_meshExtents.max.y - this.m_meshExtents.min.y);
							characterInfo[i].vertex_TR.uv2.y = characterInfo[i].vertex_TL.uv2.y;
							characterInfo[i].vertex_BR.uv2.y = characterInfo[i].vertex_BL.uv2.y;
							break;
						case TextureMappingOptions.MatchAspect:
						{
							float num99 = (1f - (characterInfo[i].vertex_BL.uv2.x + characterInfo[i].vertex_TR.uv2.x) / characterInfo[i].aspectRatio) / 2f;
							characterInfo[i].vertex_BL.uv2.y = num99 + characterInfo[i].vertex_BL.uv2.x / characterInfo[i].aspectRatio;
							characterInfo[i].vertex_TL.uv2.y = num99 + characterInfo[i].vertex_TR.uv2.x / characterInfo[i].aspectRatio;
							characterInfo[i].vertex_BR.uv2.y = characterInfo[i].vertex_BL.uv2.y;
							characterInfo[i].vertex_TR.uv2.y = characterInfo[i].vertex_TL.uv2.y;
							break;
						}
						}
						num88 = characterInfo[i].scale * (1f - this.m_charWidthAdjDelta);
						if (!characterInfo[i].isUsingAlternateTypeface && (characterInfo[i].style & FontStyles.Bold) == FontStyles.Bold)
						{
							num88 *= -1f;
						}
						switch (renderMode)
						{
						case RenderMode.ScreenSpaceOverlay:
							num88 *= Mathf.Abs(num87) / scaleFactor;
							break;
						case RenderMode.ScreenSpaceCamera:
							num88 *= (flag24 ? Mathf.Abs(num87) : 1f);
							break;
						case RenderMode.WorldSpace:
							num88 *= Mathf.Abs(num87);
							break;
						}
						characterInfo[i].vertex_BL.uv.w = num88;
						characterInfo[i].vertex_TL.uv.w = num88;
						characterInfo[i].vertex_TR.uv.w = num88;
						characterInfo[i].vertex_BR.uv.w = num88;
					}
					if (i < this.m_maxVisibleCharacters && num83 < this.m_maxVisibleWords && lineNumber5 < this.m_maxVisibleLines && this.m_overflowMode != TextOverflowModes.Page)
					{
						TMP_CharacterInfo[] array = characterInfo;
						int num100 = i;
						array[num100].vertex_BL.position = array[num100].vertex_BL.position + vector12;
						TMP_CharacterInfo[] array2 = characterInfo;
						int num101 = i;
						array2[num101].vertex_TL.position = array2[num101].vertex_TL.position + vector12;
						TMP_CharacterInfo[] array3 = characterInfo;
						int num102 = i;
						array3[num102].vertex_TR.position = array3[num102].vertex_TR.position + vector12;
						TMP_CharacterInfo[] array4 = characterInfo;
						int num103 = i;
						array4[num103].vertex_BR.position = array4[num103].vertex_BR.position + vector12;
					}
					else if (i < this.m_maxVisibleCharacters && num83 < this.m_maxVisibleWords && lineNumber5 < this.m_maxVisibleLines && this.m_overflowMode == TextOverflowModes.Page && characterInfo[i].pageNumber == num7)
					{
						TMP_CharacterInfo[] array5 = characterInfo;
						int num104 = i;
						array5[num104].vertex_BL.position = array5[num104].vertex_BL.position + vector12;
						TMP_CharacterInfo[] array6 = characterInfo;
						int num105 = i;
						array6[num105].vertex_TL.position = array6[num105].vertex_TL.position + vector12;
						TMP_CharacterInfo[] array7 = characterInfo;
						int num106 = i;
						array7[num106].vertex_TR.position = array7[num106].vertex_TR.position + vector12;
						TMP_CharacterInfo[] array8 = characterInfo;
						int num107 = i;
						array8[num107].vertex_BR.position = array8[num107].vertex_BR.position + vector12;
					}
					else
					{
						characterInfo[i].vertex_BL.position = Vector3.zero;
						characterInfo[i].vertex_TL.position = Vector3.zero;
						characterInfo[i].vertex_TR.position = Vector3.zero;
						characterInfo[i].vertex_BR.position = Vector3.zero;
						characterInfo[i].isVisible = false;
					}
					if (elementType == TMP_TextElementType.Character)
					{
						this.FillCharacterVertexBuffers(i);
					}
					else if (elementType == TMP_TextElementType.Sprite)
					{
						this.FillSpriteVertexBuffers(i);
					}
				}
				TMP_CharacterInfo[] characterInfo2 = this.m_textInfo.characterInfo;
				int num108 = i;
				characterInfo2[num108].bottomLeft = characterInfo2[num108].bottomLeft + vector12;
				TMP_CharacterInfo[] characterInfo3 = this.m_textInfo.characterInfo;
				int num109 = i;
				characterInfo3[num109].topLeft = characterInfo3[num109].topLeft + vector12;
				TMP_CharacterInfo[] characterInfo4 = this.m_textInfo.characterInfo;
				int num110 = i;
				characterInfo4[num110].topRight = characterInfo4[num110].topRight + vector12;
				TMP_CharacterInfo[] characterInfo5 = this.m_textInfo.characterInfo;
				int num111 = i;
				characterInfo5[num111].bottomRight = characterInfo5[num111].bottomRight + vector12;
				TMP_CharacterInfo[] characterInfo6 = this.m_textInfo.characterInfo;
				int num112 = i;
				characterInfo6[num112].origin = characterInfo6[num112].origin + vector12.x;
				TMP_CharacterInfo[] characterInfo7 = this.m_textInfo.characterInfo;
				int num113 = i;
				characterInfo7[num113].xAdvance = characterInfo7[num113].xAdvance + vector12.x;
				TMP_CharacterInfo[] characterInfo8 = this.m_textInfo.characterInfo;
				int num114 = i;
				characterInfo8[num114].ascender = characterInfo8[num114].ascender + vector12.y;
				TMP_CharacterInfo[] characterInfo9 = this.m_textInfo.characterInfo;
				int num115 = i;
				characterInfo9[num115].descender = characterInfo9[num115].descender + vector12.y;
				TMP_CharacterInfo[] characterInfo10 = this.m_textInfo.characterInfo;
				int num116 = i;
				characterInfo10[num116].baseLine = characterInfo10[num116].baseLine + vector12.y;
				if (lineNumber5 != num85 || i == this.m_characterCount - 1)
				{
					if (lineNumber5 != num85)
					{
						TMP_LineInfo[] lineInfo5 = this.m_textInfo.lineInfo;
						int num117 = num85;
						lineInfo5[num117].baseline = lineInfo5[num117].baseline + vector12.y;
						TMP_LineInfo[] lineInfo6 = this.m_textInfo.lineInfo;
						int num118 = num85;
						lineInfo6[num118].ascender = lineInfo6[num118].ascender + vector12.y;
						TMP_LineInfo[] lineInfo7 = this.m_textInfo.lineInfo;
						int num119 = num85;
						lineInfo7[num119].descender = lineInfo7[num119].descender + vector12.y;
						TMP_LineInfo[] lineInfo8 = this.m_textInfo.lineInfo;
						int num120 = num85;
						lineInfo8[num120].maxAdvance = lineInfo8[num120].maxAdvance + vector12.x;
						this.m_textInfo.lineInfo[num85].lineExtents.min = new Vector2(this.m_textInfo.characterInfo[this.m_textInfo.lineInfo[num85].firstCharacterIndex].bottomLeft.x, this.m_textInfo.lineInfo[num85].descender);
						this.m_textInfo.lineInfo[num85].lineExtents.max = new Vector2(this.m_textInfo.characterInfo[this.m_textInfo.lineInfo[num85].lastVisibleCharacterIndex].topRight.x, this.m_textInfo.lineInfo[num85].ascender);
					}
					if (i == this.m_characterCount - 1)
					{
						TMP_LineInfo[] lineInfo9 = this.m_textInfo.lineInfo;
						int num121 = lineNumber5;
						lineInfo9[num121].baseline = lineInfo9[num121].baseline + vector12.y;
						TMP_LineInfo[] lineInfo10 = this.m_textInfo.lineInfo;
						int num122 = lineNumber5;
						lineInfo10[num122].ascender = lineInfo10[num122].ascender + vector12.y;
						TMP_LineInfo[] lineInfo11 = this.m_textInfo.lineInfo;
						int num123 = lineNumber5;
						lineInfo11[num123].descender = lineInfo11[num123].descender + vector12.y;
						TMP_LineInfo[] lineInfo12 = this.m_textInfo.lineInfo;
						int num124 = lineNumber5;
						lineInfo12[num124].maxAdvance = lineInfo12[num124].maxAdvance + vector12.x;
						this.m_textInfo.lineInfo[lineNumber5].lineExtents.min = new Vector2(this.m_textInfo.characterInfo[this.m_textInfo.lineInfo[lineNumber5].firstCharacterIndex].bottomLeft.x, this.m_textInfo.lineInfo[lineNumber5].descender);
						this.m_textInfo.lineInfo[lineNumber5].lineExtents.max = new Vector2(this.m_textInfo.characterInfo[this.m_textInfo.lineInfo[lineNumber5].lastVisibleCharacterIndex].topRight.x, this.m_textInfo.lineInfo[lineNumber5].ascender);
					}
				}
				if (char.IsLetterOrDigit(character) || character == '-' || character == '\u00ad' || character == '‐' || character == '‑')
				{
					if (!flag23)
					{
						flag23 = true;
						num86 = i;
					}
					if (flag23 && i == this.m_characterCount - 1)
					{
						int num125 = this.m_textInfo.wordInfo.Length;
						int wordCount = this.m_textInfo.wordCount;
						if (this.m_textInfo.wordCount + 1 > num125)
						{
							TMP_TextInfo.Resize<TMP_WordInfo>(ref this.m_textInfo.wordInfo, num125 + 1);
						}
						int num126 = i;
						this.m_textInfo.wordInfo[wordCount].firstCharacterIndex = num86;
						this.m_textInfo.wordInfo[wordCount].lastCharacterIndex = num126;
						this.m_textInfo.wordInfo[wordCount].characterCount = num126 - num86 + 1;
						this.m_textInfo.wordInfo[wordCount].textComponent = this;
						num83++;
						this.m_textInfo.wordCount++;
						TMP_LineInfo[] lineInfo13 = this.m_textInfo.lineInfo;
						int num127 = lineNumber5;
						lineInfo13[num127].wordCount = lineInfo13[num127].wordCount + 1;
					}
				}
				else if ((flag23 || (i == 0 && (!char.IsPunctuation(character) || flag25 || character == '\u200b' || i == this.m_characterCount - 1))) && (i <= 0 || i >= characterInfo.Length - 1 || i >= this.m_characterCount || (character != '\'' && character != '’') || !char.IsLetterOrDigit(characterInfo[i - 1].character) || !char.IsLetterOrDigit(characterInfo[i + 1].character)))
				{
					int num126 = ((i == this.m_characterCount - 1 && char.IsLetterOrDigit(character)) ? i : (i - 1));
					flag23 = false;
					int num128 = this.m_textInfo.wordInfo.Length;
					int wordCount2 = this.m_textInfo.wordCount;
					if (this.m_textInfo.wordCount + 1 > num128)
					{
						TMP_TextInfo.Resize<TMP_WordInfo>(ref this.m_textInfo.wordInfo, num128 + 1);
					}
					this.m_textInfo.wordInfo[wordCount2].firstCharacterIndex = num86;
					this.m_textInfo.wordInfo[wordCount2].lastCharacterIndex = num126;
					this.m_textInfo.wordInfo[wordCount2].characterCount = num126 - num86 + 1;
					this.m_textInfo.wordInfo[wordCount2].textComponent = this;
					num83++;
					this.m_textInfo.wordCount++;
					TMP_LineInfo[] lineInfo14 = this.m_textInfo.lineInfo;
					int num129 = lineNumber5;
					lineInfo14[num129].wordCount = lineInfo14[num129].wordCount + 1;
				}
				if ((this.m_textInfo.characterInfo[i].style & FontStyles.Underline) == FontStyles.Underline)
				{
					bool flag26 = true;
					int pageNumber = this.m_textInfo.characterInfo[i].pageNumber;
					this.m_textInfo.characterInfo[i].underlineVertexIndex = num82;
					if (i > this.m_maxVisibleCharacters || lineNumber5 > this.m_maxVisibleLines || (this.m_overflowMode == TextOverflowModes.Page && pageNumber + 1 != this.m_pageToDisplay))
					{
						flag26 = false;
					}
					if (!flag25 && character != '\u200b')
					{
						num91 = Mathf.Max(num91, this.m_textInfo.characterInfo[i].scale);
						num89 = Mathf.Max(num89, Mathf.Abs(num88));
						num92 = Mathf.Min((pageNumber == num93) ? num92 : TMP_Text.k_LargePositiveFloat, this.m_textInfo.characterInfo[i].baseLine + base.font.m_FaceInfo.underlineOffset * num91);
						num93 = pageNumber;
					}
					if (!flag && flag26 && i <= tmp_LineInfo.lastVisibleCharacterIndex && character != '\n' && character != '\v' && character != '\r' && (i != tmp_LineInfo.lastVisibleCharacterIndex || !char.IsSeparator(character)))
					{
						flag = true;
						num90 = this.m_textInfo.characterInfo[i].scale;
						if (num91 == 0f)
						{
							num91 = num90;
							num89 = num88;
						}
						zero = new Vector3(this.m_textInfo.characterInfo[i].bottomLeft.x, num92, 0f);
						color2 = this.m_textInfo.characterInfo[i].underlineColor;
					}
					if (flag && this.m_characterCount == 1)
					{
						flag = false;
						zero2 = new Vector3(this.m_textInfo.characterInfo[i].topRight.x, num92, 0f);
						float num130 = this.m_textInfo.characterInfo[i].scale;
						this.DrawUnderlineMesh(zero, zero2, ref num82, num90, num130, num91, num89, color2);
						num91 = 0f;
						num89 = 0f;
						num92 = TMP_Text.k_LargePositiveFloat;
					}
					else if (flag && (i == tmp_LineInfo.lastCharacterIndex || i >= tmp_LineInfo.lastVisibleCharacterIndex))
					{
						float num130;
						if (flag25 || character == '\u200b')
						{
							int lastVisibleCharacterIndex = tmp_LineInfo.lastVisibleCharacterIndex;
							zero2 = new Vector3(this.m_textInfo.characterInfo[lastVisibleCharacterIndex].topRight.x, num92, 0f);
							num130 = this.m_textInfo.characterInfo[lastVisibleCharacterIndex].scale;
						}
						else
						{
							zero2 = new Vector3(this.m_textInfo.characterInfo[i].topRight.x, num92, 0f);
							num130 = this.m_textInfo.characterInfo[i].scale;
						}
						flag = false;
						this.DrawUnderlineMesh(zero, zero2, ref num82, num90, num130, num91, num89, color2);
						num91 = 0f;
						num89 = 0f;
						num92 = TMP_Text.k_LargePositiveFloat;
					}
					else if (flag && !flag26)
					{
						flag = false;
						zero2 = new Vector3(this.m_textInfo.characterInfo[i - 1].topRight.x, num92, 0f);
						float num130 = this.m_textInfo.characterInfo[i - 1].scale;
						this.DrawUnderlineMesh(zero, zero2, ref num82, num90, num130, num91, num89, color2);
						num91 = 0f;
						num89 = 0f;
						num92 = TMP_Text.k_LargePositiveFloat;
					}
					else if (flag && i < this.m_characterCount - 1 && !color2.Compare(this.m_textInfo.characterInfo[i + 1].underlineColor))
					{
						flag = false;
						zero2 = new Vector3(this.m_textInfo.characterInfo[i].topRight.x, num92, 0f);
						float num130 = this.m_textInfo.characterInfo[i].scale;
						this.DrawUnderlineMesh(zero, zero2, ref num82, num90, num130, num91, num89, color2);
						num91 = 0f;
						num89 = 0f;
						num92 = TMP_Text.k_LargePositiveFloat;
					}
				}
				else if (flag)
				{
					flag = false;
					zero2 = new Vector3(this.m_textInfo.characterInfo[i - 1].topRight.x, num92, 0f);
					float num130 = this.m_textInfo.characterInfo[i - 1].scale;
					this.DrawUnderlineMesh(zero, zero2, ref num82, num90, num130, num91, num89, color2);
					num91 = 0f;
					num89 = 0f;
					num92 = TMP_Text.k_LargePositiveFloat;
				}
				bool flag27 = (this.m_textInfo.characterInfo[i].style & FontStyles.Strikethrough) == FontStyles.Strikethrough;
				float strikethroughOffset = fontAsset.m_FaceInfo.strikethroughOffset;
				if (flag27)
				{
					bool flag28 = true;
					this.m_textInfo.characterInfo[i].strikethroughVertexIndex = num82;
					if (i > this.m_maxVisibleCharacters || lineNumber5 > this.m_maxVisibleLines || (this.m_overflowMode == TextOverflowModes.Page && this.m_textInfo.characterInfo[i].pageNumber + 1 != this.m_pageToDisplay))
					{
						flag28 = false;
					}
					if (!flag2 && flag28 && i <= tmp_LineInfo.lastVisibleCharacterIndex && character != '\n' && character != '\v' && character != '\r' && (i != tmp_LineInfo.lastVisibleCharacterIndex || !char.IsSeparator(character)))
					{
						flag2 = true;
						num94 = this.m_textInfo.characterInfo[i].pointSize;
						num95 = this.m_textInfo.characterInfo[i].scale;
						zero3 = new Vector3(this.m_textInfo.characterInfo[i].bottomLeft.x, this.m_textInfo.characterInfo[i].baseLine + strikethroughOffset * num95, 0f);
						color3 = this.m_textInfo.characterInfo[i].strikethroughColor;
						num96 = this.m_textInfo.characterInfo[i].baseLine;
					}
					if (flag2 && this.m_characterCount == 1)
					{
						flag2 = false;
						zero4 = new Vector3(this.m_textInfo.characterInfo[i].topRight.x, this.m_textInfo.characterInfo[i].baseLine + strikethroughOffset * num95, 0f);
						this.DrawUnderlineMesh(zero3, zero4, ref num82, num95, num95, num95, num88, color3);
					}
					else if (flag2 && i == tmp_LineInfo.lastCharacterIndex)
					{
						if (flag25 || character == '\u200b')
						{
							int lastVisibleCharacterIndex2 = tmp_LineInfo.lastVisibleCharacterIndex;
							zero4 = new Vector3(this.m_textInfo.characterInfo[lastVisibleCharacterIndex2].topRight.x, this.m_textInfo.characterInfo[lastVisibleCharacterIndex2].baseLine + strikethroughOffset * num95, 0f);
						}
						else
						{
							zero4 = new Vector3(this.m_textInfo.characterInfo[i].topRight.x, this.m_textInfo.characterInfo[i].baseLine + strikethroughOffset * num95, 0f);
						}
						flag2 = false;
						this.DrawUnderlineMesh(zero3, zero4, ref num82, num95, num95, num95, num88, color3);
					}
					else if (flag2 && i < this.m_characterCount && (this.m_textInfo.characterInfo[i + 1].pointSize != num94 || !TMP_Math.Approximately(this.m_textInfo.characterInfo[i + 1].baseLine + vector12.y, num96)))
					{
						flag2 = false;
						int lastVisibleCharacterIndex3 = tmp_LineInfo.lastVisibleCharacterIndex;
						if (i > lastVisibleCharacterIndex3)
						{
							zero4 = new Vector3(this.m_textInfo.characterInfo[lastVisibleCharacterIndex3].topRight.x, this.m_textInfo.characterInfo[lastVisibleCharacterIndex3].baseLine + strikethroughOffset * num95, 0f);
						}
						else
						{
							zero4 = new Vector3(this.m_textInfo.characterInfo[i].topRight.x, this.m_textInfo.characterInfo[i].baseLine + strikethroughOffset * num95, 0f);
						}
						this.DrawUnderlineMesh(zero3, zero4, ref num82, num95, num95, num95, num88, color3);
					}
					else if (flag2 && i < this.m_characterCount && fontAsset.GetInstanceID() != characterInfo[i + 1].fontAsset.GetInstanceID())
					{
						flag2 = false;
						zero4 = new Vector3(this.m_textInfo.characterInfo[i].topRight.x, this.m_textInfo.characterInfo[i].baseLine + strikethroughOffset * num95, 0f);
						this.DrawUnderlineMesh(zero3, zero4, ref num82, num95, num95, num95, num88, color3);
					}
					else if (flag2 && !flag28)
					{
						flag2 = false;
						zero4 = new Vector3(this.m_textInfo.characterInfo[i - 1].topRight.x, this.m_textInfo.characterInfo[i - 1].baseLine + strikethroughOffset * num95, 0f);
						this.DrawUnderlineMesh(zero3, zero4, ref num82, num95, num95, num95, num88, color3);
					}
				}
				else if (flag2)
				{
					flag2 = false;
					zero4 = new Vector3(this.m_textInfo.characterInfo[i - 1].topRight.x, this.m_textInfo.characterInfo[i - 1].baseLine + strikethroughOffset * num95, 0f);
					this.DrawUnderlineMesh(zero3, zero4, ref num82, num95, num95, num95, num88, color3);
				}
				if ((this.m_textInfo.characterInfo[i].style & FontStyles.Highlight) == FontStyles.Highlight)
				{
					bool flag29 = true;
					int pageNumber2 = this.m_textInfo.characterInfo[i].pageNumber;
					if (i > this.m_maxVisibleCharacters || lineNumber5 > this.m_maxVisibleLines || (this.m_overflowMode == TextOverflowModes.Page && pageNumber2 + 1 != this.m_pageToDisplay))
					{
						flag29 = false;
					}
					if (!flag3 && flag29 && i <= tmp_LineInfo.lastVisibleCharacterIndex && character != '\n' && character != '\v' && character != '\r' && (i != tmp_LineInfo.lastVisibleCharacterIndex || !char.IsSeparator(character)))
					{
						flag3 = true;
						vector = TMP_Text.k_LargePositiveVector2;
						vector2 = TMP_Text.k_LargeNegativeVector2;
						highlightState = this.m_textInfo.characterInfo[i].highlightState;
					}
					if (flag3)
					{
						TMP_CharacterInfo tmp_CharacterInfo = this.m_textInfo.characterInfo[i];
						HighlightState highlightState2 = tmp_CharacterInfo.highlightState;
						bool flag30 = false;
						if (highlightState != highlightState2)
						{
							if (flag25)
							{
								vector2.x = (vector2.x - highlightState.padding.right + tmp_CharacterInfo.origin) / 2f;
							}
							else
							{
								vector2.x = (vector2.x - highlightState.padding.right + tmp_CharacterInfo.bottomLeft.x) / 2f;
							}
							vector.y = Mathf.Min(vector.y, tmp_CharacterInfo.descender);
							vector2.y = Mathf.Max(vector2.y, tmp_CharacterInfo.ascender);
							this.DrawTextHighlight(vector, vector2, ref num82, highlightState.color);
							flag3 = true;
							vector = new Vector2(vector2.x, tmp_CharacterInfo.descender - highlightState2.padding.bottom);
							if (flag25)
							{
								vector2 = new Vector2(tmp_CharacterInfo.xAdvance + highlightState2.padding.right, tmp_CharacterInfo.ascender + highlightState2.padding.top);
							}
							else
							{
								vector2 = new Vector2(tmp_CharacterInfo.topRight.x + highlightState2.padding.right, tmp_CharacterInfo.ascender + highlightState2.padding.top);
							}
							highlightState = highlightState2;
							flag30 = true;
						}
						if (!flag30)
						{
							if (flag25)
							{
								vector.x = Mathf.Min(vector.x, tmp_CharacterInfo.origin - highlightState.padding.left);
								vector2.x = Mathf.Max(vector2.x, tmp_CharacterInfo.xAdvance + highlightState.padding.right);
							}
							else
							{
								vector.x = Mathf.Min(vector.x, tmp_CharacterInfo.bottomLeft.x - highlightState.padding.left);
								vector2.x = Mathf.Max(vector2.x, tmp_CharacterInfo.topRight.x + highlightState.padding.right);
							}
							vector.y = Mathf.Min(vector.y, tmp_CharacterInfo.descender - highlightState.padding.bottom);
							vector2.y = Mathf.Max(vector2.y, tmp_CharacterInfo.ascender + highlightState.padding.top);
						}
					}
					if (flag3 && this.m_characterCount == 1)
					{
						flag3 = false;
						this.DrawTextHighlight(vector, vector2, ref num82, highlightState.color);
					}
					else if (flag3 && (i == tmp_LineInfo.lastCharacterIndex || i >= tmp_LineInfo.lastVisibleCharacterIndex))
					{
						flag3 = false;
						this.DrawTextHighlight(vector, vector2, ref num82, highlightState.color);
					}
					else if (flag3 && !flag29)
					{
						flag3 = false;
						this.DrawTextHighlight(vector, vector2, ref num82, highlightState.color);
					}
				}
				else if (flag3)
				{
					flag3 = false;
					this.DrawTextHighlight(vector, vector2, ref num82, highlightState.color);
				}
				num85 = lineNumber5;
				i++;
				continue;
				IL_48AD:
				if (i > tmp_LineInfo.lastVisibleCharacterIndex || character == '\n' || character == '\u00ad' || character == '\u200b' || character == '\u2060' || character == '\u0003')
				{
					goto IL_4B2B;
				}
				char character2 = characterInfo[tmp_LineInfo.lastCharacterIndex].character;
				bool flag31 = (alignment & HorizontalAlignmentOptions.Flush) == HorizontalAlignmentOptions.Flush;
				if ((!char.IsControl(character2) && lineNumber5 < this.m_lineNumber) || flag31 || tmp_LineInfo.maxAdvance > tmp_LineInfo.width)
				{
					if (lineNumber5 != num85 || i == 0 || i == this.m_firstVisibleCharacter)
					{
						if (!this.m_isRightToLeft)
						{
							vector11 = new Vector3(tmp_LineInfo.marginLeft, 0f, 0f);
						}
						else
						{
							vector11 = new Vector3(tmp_LineInfo.marginLeft + tmp_LineInfo.width, 0f, 0f);
						}
						flag22 = char.IsSeparator(character);
						goto IL_4B2B;
					}
					float num131 = ((!this.m_isRightToLeft) ? (tmp_LineInfo.width - tmp_LineInfo.maxAdvance) : (tmp_LineInfo.width + tmp_LineInfo.maxAdvance));
					int num132 = tmp_LineInfo.visibleCharacterCount - 1 + tmp_LineInfo.controlCharacterCount;
					int num133 = tmp_LineInfo.visibleSpaceCount - tmp_LineInfo.controlCharacterCount;
					if (flag22)
					{
						num133--;
						num132++;
					}
					float num134 = ((num133 > 0) ? this.m_wordWrappingRatios : 1f);
					if (num133 < 1)
					{
						num133 = 1;
					}
					if (character != '\u00a0' && (character == '\t' || char.IsSeparator(character)))
					{
						if (!this.m_isRightToLeft)
						{
							vector11 += new Vector3(num131 * (1f - num134) / (float)num133, 0f, 0f);
							goto IL_4B2B;
						}
						vector11 -= new Vector3(num131 * (1f - num134) / (float)num133, 0f, 0f);
						goto IL_4B2B;
					}
					else
					{
						if (!this.m_isRightToLeft)
						{
							vector11 += new Vector3(num131 * num134 / (float)num132, 0f, 0f);
							goto IL_4B2B;
						}
						vector11 -= new Vector3(num131 * num134 / (float)num132, 0f, 0f);
						goto IL_4B2B;
					}
				}
				else
				{
					if (!this.m_isRightToLeft)
					{
						vector11 = new Vector3(tmp_LineInfo.marginLeft, 0f, 0f);
						goto IL_4B2B;
					}
					vector11 = new Vector3(tmp_LineInfo.marginLeft + tmp_LineInfo.width, 0f, 0f);
					goto IL_4B2B;
				}
			}
			this.m_textInfo.characterCount = this.m_characterCount;
			this.m_textInfo.spriteCount = this.m_spriteCount;
			this.m_textInfo.lineCount = num84;
			this.m_textInfo.wordCount = ((num83 != 0 && this.m_characterCount > 0) ? num83 : 1);
			this.m_textInfo.pageCount = this.m_pageNumber + 1;
			if (this.m_renderMode == TextRenderFlags.Render && this.IsActive())
			{
				Action<TMP_TextInfo> onPreRenderText = this.OnPreRenderText;
				if (onPreRenderText != null)
				{
					onPreRenderText(this.m_textInfo);
				}
				if (this.m_canvas.additionalShaderChannels != (AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent))
				{
					this.m_canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
				}
				if (this.m_geometrySortingOrder != VertexSortingOrder.Normal)
				{
					this.m_textInfo.meshInfo[0].SortGeometry(VertexSortingOrder.Reverse);
				}
				this.m_mesh.MarkDynamic();
				this.m_mesh.vertices = this.m_textInfo.meshInfo[0].vertices;
				this.m_mesh.SetUVs(0, this.m_textInfo.meshInfo[0].uvs0);
				this.m_mesh.uv2 = this.m_textInfo.meshInfo[0].uvs2;
				this.m_mesh.colors32 = this.m_textInfo.meshInfo[0].colors32;
				this.m_mesh.RecalculateBounds();
				this.m_canvasRenderer.SetMesh(this.m_mesh);
				Color color4 = this.m_canvasRenderer.GetColor();
				bool cullTransparentMesh = this.m_canvasRenderer.cullTransparentMesh;
				for (int j = 1; j < this.m_textInfo.materialCount; j++)
				{
					this.m_textInfo.meshInfo[j].ClearUnusedVertices();
					if (!(this.m_subTextObjects[j] == null))
					{
						if (this.m_geometrySortingOrder != VertexSortingOrder.Normal)
						{
							this.m_textInfo.meshInfo[j].SortGeometry(VertexSortingOrder.Reverse);
						}
						this.m_subTextObjects[j].mesh.vertices = this.m_textInfo.meshInfo[j].vertices;
						this.m_subTextObjects[j].mesh.SetUVs(0, this.m_textInfo.meshInfo[j].uvs0);
						this.m_subTextObjects[j].mesh.uv2 = this.m_textInfo.meshInfo[j].uvs2;
						this.m_subTextObjects[j].mesh.colors32 = this.m_textInfo.meshInfo[j].colors32;
						this.m_subTextObjects[j].mesh.RecalculateBounds();
						this.m_subTextObjects[j].canvasRenderer.SetMesh(this.m_subTextObjects[j].mesh);
						this.m_subTextObjects[j].canvasRenderer.SetColor(color4);
						this.m_subTextObjects[j].canvasRenderer.cullTransparentMesh = cullTransparentMesh;
						this.m_subTextObjects[j].raycastTarget = this.raycastTarget;
					}
				}
			}
			if (this.m_ShouldUpdateCulling)
			{
				this.UpdateCulling();
			}
			TMPro_EventManager.ON_TEXT_CHANGED(this);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0003A101 File Offset: 0x00038301
		protected override Vector3[] GetTextContainerLocalCorners()
		{
			if (this.m_rectTransform == null)
			{
				this.m_rectTransform = base.rectTransform;
			}
			this.m_rectTransform.GetLocalCorners(this.m_RectTransformCorners);
			return this.m_RectTransformCorners;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0003A134 File Offset: 0x00038334
		protected override void SetActiveSubMeshes(bool state)
		{
			int num = 1;
			while (num < this.m_subTextObjects.Length && this.m_subTextObjects[num] != null)
			{
				if (this.m_subTextObjects[num].enabled != state)
				{
					this.m_subTextObjects[num].enabled = state;
				}
				num++;
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0003A184 File Offset: 0x00038384
		protected override void DestroySubMeshObjects()
		{
			int num = 1;
			while (num < this.m_subTextObjects.Length && this.m_subTextObjects[num] != null)
			{
				global::UnityEngine.Object.DestroyImmediate(this.m_subTextObjects[num]);
				num++;
			}
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0003A1C4 File Offset: 0x000383C4
		protected override Bounds GetCompoundBounds()
		{
			Bounds bounds = this.m_mesh.bounds;
			Vector3 min = bounds.min;
			Vector3 max = bounds.max;
			int num = 1;
			while (num < this.m_subTextObjects.Length && this.m_subTextObjects[num] != null)
			{
				Bounds bounds2 = this.m_subTextObjects[num].mesh.bounds;
				min.x = ((min.x < bounds2.min.x) ? min.x : bounds2.min.x);
				min.y = ((min.y < bounds2.min.y) ? min.y : bounds2.min.y);
				max.x = ((max.x > bounds2.max.x) ? max.x : bounds2.max.x);
				max.y = ((max.y > bounds2.max.y) ? max.y : bounds2.max.y);
				num++;
			}
			Vector3 vector = (min + max) / 2f;
			Vector2 vector2 = max - min;
			return new Bounds(vector, vector2);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0003A318 File Offset: 0x00038518
		internal override Rect GetCanvasSpaceClippingRect()
		{
			if (this.m_canvas == null || this.m_canvas.rootCanvas == null || this.m_mesh == null)
			{
				return Rect.zero;
			}
			Transform transform = this.m_canvas.rootCanvas.transform;
			Bounds compoundBounds = this.GetCompoundBounds();
			Vector2 vector = transform.InverseTransformPoint(this.m_rectTransform.position);
			Vector2 vector2 = transform.lossyScale;
			Vector2 vector3 = this.m_rectTransform.lossyScale / vector2;
			return new Rect(vector + compoundBounds.min * vector3, compoundBounds.size * vector3);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0003A3DC File Offset: 0x000385DC
		private void UpdateSDFScale(float scaleDelta)
		{
			if (scaleDelta == 0f || scaleDelta == float.PositiveInfinity || scaleDelta == float.NegativeInfinity)
			{
				this.m_havePropertiesChanged = true;
				this.OnPreRenderCanvas();
				return;
			}
			for (int i = 0; i < this.m_textInfo.materialCount; i++)
			{
				TMP_MeshInfo tmp_MeshInfo = this.m_textInfo.meshInfo[i];
				for (int j = 0; j < tmp_MeshInfo.uvs0.Length; j++)
				{
					Vector4[] uvs = tmp_MeshInfo.uvs0;
					int num = j;
					uvs[num].w = uvs[num].w * Mathf.Abs(scaleDelta);
				}
			}
			for (int k = 0; k < this.m_textInfo.materialCount; k++)
			{
				if (k == 0)
				{
					this.m_mesh.SetUVs(0, this.m_textInfo.meshInfo[0].uvs0);
					this.m_canvasRenderer.SetMesh(this.m_mesh);
				}
				else
				{
					this.m_subTextObjects[k].mesh.SetUVs(0, this.m_textInfo.meshInfo[k].uvs0);
					this.m_subTextObjects[k].canvasRenderer.SetMesh(this.m_subTextObjects[k].mesh);
				}
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0003A501 File Offset: 0x00038701
		public override Material materialForRendering
		{
			get
			{
				return TMP_MaterialManager.GetMaterialForRendering(this, this.m_sharedMaterial);
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0003A50F File Offset: 0x0003870F
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x0003A517 File Offset: 0x00038717
		public override bool autoSizeTextContainer
		{
			get
			{
				return this.m_autoSizeTextContainer;
			}
			set
			{
				if (this.m_autoSizeTextContainer == value)
				{
					return;
				}
				this.m_autoSizeTextContainer = value;
				if (this.m_autoSizeTextContainer)
				{
					CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
					this.SetLayoutDirty();
				}
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0003A53E File Offset: 0x0003873E
		public override Mesh mesh
		{
			get
			{
				return this.m_mesh;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0003A546 File Offset: 0x00038746
		public new CanvasRenderer canvasRenderer
		{
			get
			{
				if (this.m_canvasRenderer == null)
				{
					this.m_canvasRenderer = base.GetComponent<CanvasRenderer>();
				}
				return this.m_canvasRenderer;
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0003A568 File Offset: 0x00038768
		public void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0003A56A File Offset: 0x0003876A
		public void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0003A56C File Offset: 0x0003876C
		public override void SetVerticesDirty()
		{
			if (this == null || !this.IsActive())
			{
				return;
			}
			if (CanvasUpdateRegistry.IsRebuildingGraphics())
			{
				return;
			}
			CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
			if (this.m_OnDirtyVertsCallback != null)
			{
				this.m_OnDirtyVertsCallback();
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0003A5A4 File Offset: 0x000387A4
		public override void SetLayoutDirty()
		{
			this.m_isPreferredWidthDirty = true;
			this.m_isPreferredHeightDirty = true;
			if (this == null || !this.IsActive())
			{
				return;
			}
			LayoutRebuilder.MarkLayoutForRebuild(base.rectTransform);
			this.m_isLayoutDirty = true;
			if (this.m_OnDirtyLayoutCallback != null)
			{
				this.m_OnDirtyLayoutCallback();
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0003A5F6 File Offset: 0x000387F6
		public override void SetMaterialDirty()
		{
			if (this == null || !this.IsActive())
			{
				return;
			}
			if (CanvasUpdateRegistry.IsRebuildingGraphics())
			{
				return;
			}
			this.m_isMaterialDirty = true;
			CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
			if (this.m_OnDirtyMaterialCallback != null)
			{
				this.m_OnDirtyMaterialCallback();
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0003A632 File Offset: 0x00038832
		public override void SetAllDirty()
		{
			this.SetLayoutDirty();
			this.SetVerticesDirty();
			this.SetMaterialDirty();
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0003A646 File Offset: 0x00038846
		private IEnumerator DelayedGraphicRebuild()
		{
			yield return null;
			CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
			if (this.m_OnDirtyVertsCallback != null)
			{
				this.m_OnDirtyVertsCallback();
			}
			this.m_DelayedGraphicRebuild = null;
			yield break;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0003A655 File Offset: 0x00038855
		private IEnumerator DelayedMaterialRebuild()
		{
			yield return null;
			this.m_isMaterialDirty = true;
			CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
			if (this.m_OnDirtyMaterialCallback != null)
			{
				this.m_OnDirtyMaterialCallback();
			}
			this.m_DelayedMaterialRebuild = null;
			yield break;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0003A664 File Offset: 0x00038864
		public override void Rebuild(CanvasUpdate update)
		{
			if (this == null)
			{
				return;
			}
			if (update == CanvasUpdate.Prelayout)
			{
				if (this.m_autoSizeTextContainer)
				{
					this.m_rectTransform.sizeDelta = base.GetPreferredValues(float.PositiveInfinity, float.PositiveInfinity);
					return;
				}
			}
			else if (update == CanvasUpdate.PreRender)
			{
				this.OnPreRenderCanvas();
				if (!this.m_isMaterialDirty)
				{
					return;
				}
				this.UpdateMaterial();
				this.m_isMaterialDirty = false;
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0003A6C4 File Offset: 0x000388C4
		private void UpdateSubObjectPivot()
		{
			if (this.m_textInfo == null)
			{
				return;
			}
			int num = 1;
			while (num < this.m_subTextObjects.Length && this.m_subTextObjects[num] != null)
			{
				this.m_subTextObjects[num].SetPivotDirty();
				num++;
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0003A70C File Offset: 0x0003890C
		public override Material GetModifiedMaterial(Material baseMaterial)
		{
			Material material = baseMaterial;
			if (this.m_ShouldRecalculateStencil)
			{
				Transform transform = MaskUtilities.FindRootSortOverrideCanvas(base.transform);
				this.m_StencilValue = (base.maskable ? MaskUtilities.GetStencilDepth(base.transform, transform) : 0);
				this.m_ShouldRecalculateStencil = false;
			}
			if (this.m_StencilValue > 0)
			{
				Material material2 = StencilMaterial.Add(material, (1 << this.m_StencilValue) - 1, StencilOp.Keep, CompareFunction.Equal, ColorWriteMask.All, (1 << this.m_StencilValue) - 1, 0);
				StencilMaterial.Remove(this.m_MaskMaterial);
				this.m_MaskMaterial = material2;
				material = this.m_MaskMaterial;
			}
			return material;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0003A79C File Offset: 0x0003899C
		protected override void UpdateMaterial()
		{
			if (this.m_sharedMaterial == null || this.canvasRenderer == null)
			{
				return;
			}
			this.m_canvasRenderer.materialCount = 1;
			this.m_canvasRenderer.SetMaterial(this.materialForRendering, 0);
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0003A7D9 File Offset: 0x000389D9
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x0003A7E1 File Offset: 0x000389E1
		public Vector4 maskOffset
		{
			get
			{
				return this.m_maskOffset;
			}
			set
			{
				this.m_maskOffset = value;
				this.UpdateMask();
				this.m_havePropertiesChanged = true;
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0003A7F7 File Offset: 0x000389F7
		public override void RecalculateClipping()
		{
			base.RecalculateClipping();
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0003A800 File Offset: 0x00038A00
		public override void Cull(Rect clipRect, bool validRect)
		{
			this.m_ShouldUpdateCulling = false;
			if (this.m_isLayoutDirty)
			{
				this.m_ShouldUpdateCulling = true;
				this.m_ClipRect = clipRect;
				this.m_ValidRect = validRect;
				return;
			}
			Rect canvasSpaceClippingRect = this.GetCanvasSpaceClippingRect();
			bool flag = !validRect || !clipRect.Overlaps(canvasSpaceClippingRect, true);
			if (this.m_canvasRenderer.cull != flag)
			{
				this.m_canvasRenderer.cull = flag;
				base.onCullStateChanged.Invoke(flag);
				this.OnCullingChanged();
				int num = 1;
				while (num < this.m_subTextObjects.Length && this.m_subTextObjects[num] != null)
				{
					this.m_subTextObjects[num].canvasRenderer.cull = flag;
					num++;
				}
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0003A8B0 File Offset: 0x00038AB0
		internal override void UpdateCulling()
		{
			Rect canvasSpaceClippingRect = this.GetCanvasSpaceClippingRect();
			bool flag = !this.m_ValidRect || !this.m_ClipRect.Overlaps(canvasSpaceClippingRect, true);
			if (this.m_canvasRenderer.cull != flag)
			{
				this.m_canvasRenderer.cull = flag;
				base.onCullStateChanged.Invoke(flag);
				this.OnCullingChanged();
				int num = 1;
				while (num < this.m_subTextObjects.Length && this.m_subTextObjects[num] != null)
				{
					this.m_subTextObjects[num].canvasRenderer.cull = flag;
					num++;
				}
			}
			this.m_ShouldUpdateCulling = false;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0003A94C File Offset: 0x00038B4C
		public override void UpdateMeshPadding()
		{
			this.m_padding = ShaderUtilities.GetPadding(this.m_sharedMaterial, this.m_enableExtraPadding, this.m_isUsingBold);
			this.m_isMaskingEnabled = ShaderUtilities.IsMaskingEnabled(this.m_sharedMaterial);
			this.m_havePropertiesChanged = true;
			this.checkPaddingRequired = false;
			if (this.m_textInfo == null)
			{
				return;
			}
			for (int i = 1; i < this.m_textInfo.materialCount; i++)
			{
				this.m_subTextObjects[i].UpdateMeshPadding(this.m_enableExtraPadding, this.m_isUsingBold);
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0003A9D0 File Offset: 0x00038BD0
		protected override void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
			if (this.m_textInfo == null)
			{
				return;
			}
			int materialCount = this.m_textInfo.materialCount;
			for (int i = 1; i < materialCount; i++)
			{
				this.m_subTextObjects[i].CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha);
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0003AA10 File Offset: 0x00038C10
		protected override void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
			if (this.m_textInfo == null)
			{
				return;
			}
			int materialCount = this.m_textInfo.materialCount;
			for (int i = 1; i < materialCount; i++)
			{
				this.m_subTextObjects[i].CrossFadeAlpha(alpha, duration, ignoreTimeScale);
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0003AA4E File Offset: 0x00038C4E
		public override void ForceMeshUpdate(bool ignoreActiveState = false, bool forceTextReparsing = false)
		{
			this.m_havePropertiesChanged = true;
			this.m_ignoreActiveState = ignoreActiveState;
			if (this.m_canvas == null)
			{
				this.m_canvas = base.GetComponentInParent<Canvas>();
			}
			this.OnPreRenderCanvas();
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0003AA80 File Offset: 0x00038C80
		public override TMP_TextInfo GetTextInfo(string text)
		{
			base.SetText(text);
			this.SetArraySizes(this.m_TextProcessingArray);
			this.m_renderMode = TextRenderFlags.DontRender;
			this.ComputeMarginSize();
			if (this.m_canvas == null)
			{
				this.m_canvas = base.canvas;
			}
			this.GenerateTextMesh();
			this.m_renderMode = TextRenderFlags.Render;
			return base.textInfo;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0003AAE0 File Offset: 0x00038CE0
		public override void ClearMesh()
		{
			this.m_canvasRenderer.SetMesh(null);
			int num = 1;
			while (num < this.m_subTextObjects.Length && this.m_subTextObjects[num] != null)
			{
				this.m_subTextObjects[num].canvasRenderer.SetMesh(null);
				num++;
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600064F RID: 1615 RVA: 0x0003AB30 File Offset: 0x00038D30
		// (remove) Token: 0x06000650 RID: 1616 RVA: 0x0003AB68 File Offset: 0x00038D68
		public override event Action<TMP_TextInfo> OnPreRenderText;

		// Token: 0x06000651 RID: 1617 RVA: 0x0003AB9D File Offset: 0x00038D9D
		public override void UpdateGeometry(Mesh mesh, int index)
		{
			mesh.RecalculateBounds();
			if (index == 0)
			{
				this.m_canvasRenderer.SetMesh(mesh);
				return;
			}
			this.m_subTextObjects[index].canvasRenderer.SetMesh(mesh);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0003ABC8 File Offset: 0x00038DC8
		public override void UpdateVertexData(TMP_VertexDataUpdateFlags flags)
		{
			int materialCount = this.m_textInfo.materialCount;
			for (int i = 0; i < materialCount; i++)
			{
				Mesh mesh;
				if (i == 0)
				{
					mesh = this.m_mesh;
				}
				else
				{
					mesh = this.m_subTextObjects[i].mesh;
				}
				if ((flags & TMP_VertexDataUpdateFlags.Vertices) == TMP_VertexDataUpdateFlags.Vertices)
				{
					mesh.vertices = this.m_textInfo.meshInfo[i].vertices;
				}
				if ((flags & TMP_VertexDataUpdateFlags.Uv0) == TMP_VertexDataUpdateFlags.Uv0)
				{
					mesh.SetUVs(0, this.m_textInfo.meshInfo[i].uvs0);
				}
				if ((flags & TMP_VertexDataUpdateFlags.Uv2) == TMP_VertexDataUpdateFlags.Uv2)
				{
					mesh.uv2 = this.m_textInfo.meshInfo[i].uvs2;
				}
				if ((flags & TMP_VertexDataUpdateFlags.Colors32) == TMP_VertexDataUpdateFlags.Colors32)
				{
					mesh.colors32 = this.m_textInfo.meshInfo[i].colors32;
				}
				mesh.RecalculateBounds();
				if (i == 0)
				{
					this.m_canvasRenderer.SetMesh(mesh);
				}
				else
				{
					this.m_subTextObjects[i].canvasRenderer.SetMesh(mesh);
				}
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0003ACC4 File Offset: 0x00038EC4
		public override void UpdateVertexData()
		{
			int materialCount = this.m_textInfo.materialCount;
			for (int i = 0; i < materialCount; i++)
			{
				Mesh mesh;
				if (i == 0)
				{
					mesh = this.m_mesh;
				}
				else
				{
					this.m_textInfo.meshInfo[i].ClearUnusedVertices();
					mesh = this.m_subTextObjects[i].mesh;
				}
				mesh.vertices = this.m_textInfo.meshInfo[i].vertices;
				mesh.SetUVs(0, this.m_textInfo.meshInfo[i].uvs0);
				mesh.uv2 = this.m_textInfo.meshInfo[i].uvs2;
				mesh.colors32 = this.m_textInfo.meshInfo[i].colors32;
				mesh.RecalculateBounds();
				if (i == 0)
				{
					this.m_canvasRenderer.SetMesh(mesh);
				}
				else
				{
					this.m_subTextObjects[i].canvasRenderer.SetMesh(mesh);
				}
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0003ADBA File Offset: 0x00038FBA
		public void UpdateFontAsset()
		{
			this.LoadFontAsset();
		}

		// Token: 0x0400059F RID: 1439
		[SerializeField]
		private bool m_hasFontAssetChanged;

		// Token: 0x040005A0 RID: 1440
		protected TMP_SubMeshUI[] m_subTextObjects = new TMP_SubMeshUI[8];

		// Token: 0x040005A1 RID: 1441
		private float m_previousLossyScaleY = -1f;

		// Token: 0x040005A2 RID: 1442
		private Vector3[] m_RectTransformCorners = new Vector3[4];

		// Token: 0x040005A3 RID: 1443
		private CanvasRenderer m_canvasRenderer;

		// Token: 0x040005A4 RID: 1444
		private Canvas m_canvas;

		// Token: 0x040005A5 RID: 1445
		private float m_CanvasScaleFactor;

		// Token: 0x040005A6 RID: 1446
		private bool m_isFirstAllocation;

		// Token: 0x040005A7 RID: 1447
		private int m_max_characters = 8;

		// Token: 0x040005A8 RID: 1448
		[SerializeField]
		private Material m_baseMaterial;

		// Token: 0x040005A9 RID: 1449
		private bool m_isScrollRegionSet;

		// Token: 0x040005AA RID: 1450
		[SerializeField]
		private Vector4 m_maskOffset;

		// Token: 0x040005AB RID: 1451
		private Matrix4x4 m_EnvMapMatrix;

		// Token: 0x040005AC RID: 1452
		[NonSerialized]
		private bool m_isRegisteredForEvents;

		// Token: 0x040005AD RID: 1453
		private static ProfilerMarker k_GenerateTextMarker = new ProfilerMarker("TMP.GenerateText");

		// Token: 0x040005AE RID: 1454
		private static ProfilerMarker k_SetArraySizesMarker = new ProfilerMarker("TMP.SetArraySizes");

		// Token: 0x040005AF RID: 1455
		private static ProfilerMarker k_GenerateTextPhaseIMarker = new ProfilerMarker("TMP GenerateText - Phase I");

		// Token: 0x040005B0 RID: 1456
		private static ProfilerMarker k_ParseMarkupTextMarker = new ProfilerMarker("TMP Parse Markup Text");

		// Token: 0x040005B1 RID: 1457
		private static ProfilerMarker k_CharacterLookupMarker = new ProfilerMarker("TMP Lookup Character & Glyph Data");

		// Token: 0x040005B2 RID: 1458
		private static ProfilerMarker k_HandleGPOSFeaturesMarker = new ProfilerMarker("TMP Handle GPOS Features");

		// Token: 0x040005B3 RID: 1459
		private static ProfilerMarker k_CalculateVerticesPositionMarker = new ProfilerMarker("TMP Calculate Vertices Position");

		// Token: 0x040005B4 RID: 1460
		private static ProfilerMarker k_ComputeTextMetricsMarker = new ProfilerMarker("TMP Compute Text Metrics");

		// Token: 0x040005B5 RID: 1461
		private static ProfilerMarker k_HandleVisibleCharacterMarker = new ProfilerMarker("TMP Handle Visible Character");

		// Token: 0x040005B6 RID: 1462
		private static ProfilerMarker k_HandleWhiteSpacesMarker = new ProfilerMarker("TMP Handle White Space & Control Character");

		// Token: 0x040005B7 RID: 1463
		private static ProfilerMarker k_HandleHorizontalLineBreakingMarker = new ProfilerMarker("TMP Handle Horizontal Line Breaking");

		// Token: 0x040005B8 RID: 1464
		private static ProfilerMarker k_HandleVerticalLineBreakingMarker = new ProfilerMarker("TMP Handle Vertical Line Breaking");

		// Token: 0x040005B9 RID: 1465
		private static ProfilerMarker k_SaveGlyphVertexDataMarker = new ProfilerMarker("TMP Save Glyph Vertex Data");

		// Token: 0x040005BA RID: 1466
		private static ProfilerMarker k_ComputeCharacterAdvanceMarker = new ProfilerMarker("TMP Compute Character Advance");

		// Token: 0x040005BB RID: 1467
		private static ProfilerMarker k_HandleCarriageReturnMarker = new ProfilerMarker("TMP Handle Carriage Return");

		// Token: 0x040005BC RID: 1468
		private static ProfilerMarker k_HandleLineTerminationMarker = new ProfilerMarker("TMP Handle Line Termination");

		// Token: 0x040005BD RID: 1469
		private static ProfilerMarker k_SavePageInfoMarker = new ProfilerMarker("TMP Save Page Info");

		// Token: 0x040005BE RID: 1470
		private static ProfilerMarker k_SaveTextExtentMarker = new ProfilerMarker("TMP Save Text Extent");

		// Token: 0x040005BF RID: 1471
		private static ProfilerMarker k_SaveProcessingStatesMarker = new ProfilerMarker("TMP Save Processing States");

		// Token: 0x040005C0 RID: 1472
		private static ProfilerMarker k_GenerateTextPhaseIIMarker = new ProfilerMarker("TMP GenerateText - Phase II");

		// Token: 0x040005C1 RID: 1473
		private static ProfilerMarker k_GenerateTextPhaseIIIMarker = new ProfilerMarker("TMP GenerateText - Phase III");

		// Token: 0x040005C2 RID: 1474
		private bool m_isRebuildingLayout;

		// Token: 0x040005C3 RID: 1475
		private Coroutine m_DelayedGraphicRebuild;

		// Token: 0x040005C4 RID: 1476
		private Coroutine m_DelayedMaterialRebuild;

		// Token: 0x040005C5 RID: 1477
		private bool m_ShouldUpdateCulling;

		// Token: 0x040005C6 RID: 1478
		private Rect m_ClipRect;

		// Token: 0x040005C7 RID: 1479
		private bool m_ValidRect;
	}
}
