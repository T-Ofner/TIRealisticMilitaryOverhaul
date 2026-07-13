using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModelShark
{
	// Token: 0x020004B4 RID: 1204
	public class Tooltip
	{
		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x0009282E File Offset: 0x00090A2E
		// (set) Token: 0x06001B00 RID: 6912 RVA: 0x00092836 File Offset: 0x00090A36
		public RectTransform RectTransform { get; set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x0009283F File Offset: 0x00090A3F
		// (set) Token: 0x06001B02 RID: 6914 RVA: 0x00092847 File Offset: 0x00090A47
		public TooltipStyle TooltipStyle { get; set; }

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x00092850 File Offset: 0x00090A50
		// (set) Token: 0x06001B04 RID: 6916 RVA: 0x00092858 File Offset: 0x00090A58
		public GameObject GameObject { get; set; }

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x00092861 File Offset: 0x00090A61
		// (set) Token: 0x06001B06 RID: 6918 RVA: 0x00092869 File Offset: 0x00090A69
		public List<TextField> TextFields { get; set; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001B07 RID: 6919 RVA: 0x00092872 File Offset: 0x00090A72
		// (set) Token: 0x06001B08 RID: 6920 RVA: 0x0009287A File Offset: 0x00090A7A
		public List<ImageField> ImageFields { get; set; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001B09 RID: 6921 RVA: 0x00092883 File Offset: 0x00090A83
		// (set) Token: 0x06001B0A RID: 6922 RVA: 0x0009288B File Offset: 0x00090A8B
		public List<SectionField> SectionFields { get; set; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06001B0B RID: 6923 RVA: 0x00092894 File Offset: 0x00090A94
		// (set) Token: 0x06001B0C RID: 6924 RVA: 0x0009289C File Offset: 0x00090A9C
		public Image BackgroundImage { get; set; }

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x000928A5 File Offset: 0x00090AA5
		// (set) Token: 0x06001B0E RID: 6926 RVA: 0x000928AD File Offset: 0x00090AAD
		public CanvasRenderer[] CanvasRenderers { get; set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x000928B6 File Offset: 0x00090AB6
		// (set) Token: 0x06001B10 RID: 6928 RVA: 0x000928BE File Offset: 0x00090ABE
		public Graphic[] Graphics { get; set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001B11 RID: 6929 RVA: 0x000928C7 File Offset: 0x00090AC7
		// (set) Token: 0x06001B12 RID: 6930 RVA: 0x000928CF File Offset: 0x00090ACF
		public LayoutGroup[] LayoutGroups { get; set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001B13 RID: 6931 RVA: 0x000928D8 File Offset: 0x00090AD8
		// (set) Token: 0x06001B14 RID: 6932 RVA: 0x000928E0 File Offset: 0x00090AE0
		public bool StaysOpen { get; set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001B15 RID: 6933 RVA: 0x000928E9 File Offset: 0x00090AE9
		// (set) Token: 0x06001B16 RID: 6934 RVA: 0x000928F1 File Offset: 0x00090AF1
		public bool NeverRotate { get; set; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x000928FA File Offset: 0x00090AFA
		// (set) Token: 0x06001B18 RID: 6936 RVA: 0x00092902 File Offset: 0x00090B02
		public bool IsBlocking { get; set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x0009290B File Offset: 0x00090B0B
		// (set) Token: 0x06001B1A RID: 6938 RVA: 0x00092912 File Offset: 0x00090B12
		public static string Delimiter { get; set; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x0009291A File Offset: 0x00090B1A
		// (set) Token: 0x06001B1C RID: 6940 RVA: 0x00092922 File Offset: 0x00090B22
		public TooltipTrigger TooltipTrigger { get; set; }

		// Token: 0x06001B1D RID: 6941 RVA: 0x0009292C File Offset: 0x00090B2C
		public void Initialize()
		{
			if (string.IsNullOrEmpty(Tooltip.Delimiter))
			{
				Tooltip.Delimiter = TooltipManager.Instance.TextFieldDelimiter;
			}
			this.RectTransform = this.GameObject.GetComponent<RectTransform>();
			this.TooltipStyle = this.GameObject.GetComponent<TooltipStyle>();
			this.BackgroundImage = this.GameObject.GetComponent<Image>();
			this.CanvasRenderers = this.GameObject.GetComponentsInChildren<CanvasRenderer>(true);
			this.Graphics = this.GameObject.GetComponentsInChildren<Graphic>(true);
			this.LayoutGroups = this.GameObject.GetComponentsInChildren<LayoutGroup>(true);
			TMP_Text[] componentsInChildren = this.GameObject.GetComponentsInChildren<TMP_Text>(true);
			this.TextFields = new List<TextField>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].text.Contains(Tooltip.Delimiter))
				{
					this.TextFields.Add(new TextField
					{
						Text = componentsInChildren[i],
						Original = componentsInChildren[i].text
					});
				}
				if (componentsInChildren[i].rectTransform != null && componentsInChildren[i].rectTransform.sizeDelta == Vector2.zero)
				{
					componentsInChildren[i].rectTransform.sizeDelta = new Vector2(150f, 24f);
				}
			}
			List<DynamicImage> list = this.GameObject.GetComponentsInChildren<DynamicImage>(true).ToList<DynamicImage>();
			this.ImageFields = new List<ImageField>();
			for (int j = 0; j < list.Count; j++)
			{
				Image component = list[j].GetComponent<Image>();
				this.ImageFields.Add(new ImageField
				{
					Image = component,
					Name = list[j].placeholderName.Trim(Tooltip.Delimiter.ToCharArray()),
					Original = component.sprite
				});
			}
			List<DynamicSection> list2 = this.GameObject.GetComponentsInChildren<DynamicSection>(true).ToList<DynamicSection>();
			this.SectionFields = new List<SectionField>();
			for (int k = 0; k < list2.Count; k++)
			{
				GameObject gameObject = list2[k].gameObject;
				this.SectionFields.Add(new SectionField
				{
					GameObject = gameObject,
					Name = list2[k].placeholderName.Trim(Tooltip.Delimiter.ToCharArray()),
					Original = gameObject.activeSelf
				});
			}
			this.layoutGroup = this.GameObject.GetComponent<HorizontalOrVerticalLayoutGroup>();
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x00092B8C File Offset: 0x00090D8C
		public void WarmUp()
		{
			if (this.GameObject != null)
			{
				this.GameObject.SetActive(true);
				for (int i = 0; i < this.CanvasRenderers.Length; i++)
				{
					this.CanvasRenderers[i].SetAlpha(0f);
				}
			}
			for (int j = 0; j < this.LayoutGroups.Length; j++)
			{
				this.LayoutGroups[j].enabled = true;
			}
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x00092BFC File Offset: 0x00090DFC
		public void Deactivate(bool delayReparentOneFrame = false)
		{
			if (TooltipManager.Instance == null)
			{
				return;
			}
			if (this.GameObject == null)
			{
				return;
			}
			if (this.RectTransform == null)
			{
				return;
			}
			this.ResetParameterizedFields();
			if (TooltipManager.Instance.BlockingTooltip == this)
			{
				TooltipManager.Instance.BlockingTooltip = null;
			}
			this.GameObject.SetActive(false);
			this.RectTransform.SetParent(TooltipManager.Instance.TooltipContainer.transform, false);
			TooltipManager.Instance.MoveContainerToDummyCanvas(delayReparentOneFrame);
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x00092C88 File Offset: 0x00090E88
		public void ResetParameterizedFields()
		{
			if (TooltipManager.Instance == null)
			{
				return;
			}
			if (this.GameObject == null)
			{
				return;
			}
			if (this.RectTransform == null)
			{
				return;
			}
			for (int i = 0; i < this.TextFields.Count; i++)
			{
				this.TextFields[i].Text.text = this.TextFields[i].Original;
			}
			for (int j = 0; j < this.ImageFields.Count; j++)
			{
				this.ImageFields[j].Image.sprite = this.ImageFields[j].Original;
			}
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x00092D3C File Offset: 0x00090F3C
		public void Display(float fadeDuration)
		{
			if (fadeDuration > 0f)
			{
				for (int i = 0; i < this.Graphics.Length; i++)
				{
					this.Graphics[i].CrossFadeAlpha(1f, fadeDuration, true);
				}
				return;
			}
			for (int j = 0; j < this.CanvasRenderers.Length; j++)
			{
				this.CanvasRenderers[j].SetAlpha(1f);
			}
		}

		// Token: 0x040016D9 RID: 5849
		public HorizontalOrVerticalLayoutGroup layoutGroup;
	}
}
