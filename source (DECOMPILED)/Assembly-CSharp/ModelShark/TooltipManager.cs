using System;
using System.Collections;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModelShark
{
	// Token: 0x020004AF RID: 1199
	public class TooltipManager : MonoBehaviour
	{
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x00092223 File Offset: 0x00090423
		public float tooltipDelayPrimary
		{
			get
			{
				return TIPlayerProfileManager.tooltipDelayPrimary;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06001ADF RID: 6879 RVA: 0x0009222A File Offset: 0x0009042A
		public float tooltipDelaySupplemental
		{
			get
			{
				return TIPlayerProfileManager.tooltipDelaySupplemental;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06001AE0 RID: 6880 RVA: 0x00092231 File Offset: 0x00090431
		// (set) Token: 0x06001AE1 RID: 6881 RVA: 0x00092239 File Offset: 0x00090439
		public Canvas GuiCanvas { get; private set; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x00092242 File Offset: 0x00090442
		public string TextFieldDelimiter
		{
			get
			{
				return "%";
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x0009224C File Offset: 0x0009044C
		public static TooltipManager Instance
		{
			get
			{
				if (TooltipManager.instance == null)
				{
					TooltipManager.instance = global::UnityEngine.Object.FindObjectOfType<TooltipManager>();
				}
				if (TooltipManager.instance == null)
				{
					return null;
				}
				if (!TooltipManager.instance.isInitialized)
				{
					TooltipManager.instance.Initialize();
				}
				return TooltipManager.instance;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x0009229A File Offset: 0x0009049A
		// (set) Token: 0x06001AE5 RID: 6885 RVA: 0x000922A2 File Offset: 0x000904A2
		private Canvas RootCanvas { get; set; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x000922AB File Offset: 0x000904AB
		// (set) Token: 0x06001AE7 RID: 6887 RVA: 0x000922B3 File Offset: 0x000904B3
		public GameObject TooltipContainer { get; private set; }

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x000922BC File Offset: 0x000904BC
		// (set) Token: 0x06001AE9 RID: 6889 RVA: 0x000922C4 File Offset: 0x000904C4
		private GameObject TooltipContainerNoAngle { get; set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x000922CD File Offset: 0x000904CD
		// (set) Token: 0x06001AEB RID: 6891 RVA: 0x000922D5 File Offset: 0x000904D5
		public Dictionary<TooltipStyle, Tooltip> Tooltips { get; private set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x000922DE File Offset: 0x000904DE
		// (set) Token: 0x06001AED RID: 6893 RVA: 0x000922E6 File Offset: 0x000904E6
		public Tooltip BlockingTooltip { get; set; }

		// Token: 0x06001AEE RID: 6894 RVA: 0x000922EF File Offset: 0x000904EF
		private void Awake()
		{
			TooltipManager.instance = this;
			if (!this.isInitialized)
			{
				this.Initialize();
			}
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x00092305 File Offset: 0x00090505
		private void Update()
		{
			if (!this.tooltipsEnabled && this.VisibleTooltips().Count > 0)
			{
				this.HideAll();
			}
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x00092324 File Offset: 0x00090524
		private void Initialize()
		{
			if (this.isInitialized)
			{
				return;
			}
			this.RootCanvas = CanvasHelper.GetRootCanvas();
			if (this.GuiCanvas == null)
			{
				this.GuiCanvas = this.RootCanvas;
			}
			if (this.guiCamera == null)
			{
				this.guiCamera = Camera.main;
			}
			this.Tooltips = new Dictionary<TooltipStyle, Tooltip>();
			Loc.OnLanguageChangedEvent += this.OnLanguageChangedEvent;
			this.TooltipContainer = this.CreateTooltipContainer("Tooltip Container");
			this.TooltipContainer.AddComponent<LayoutElement>();
			LayoutElement component = this.TooltipContainer.GetComponent<LayoutElement>();
			component.ignoreLayout = true;
			component.enabled = false;
			this.TooltipContainerNoAngle = this.CreateTooltipContainer("Tooltip Container (No Angle)");
			this.ResetTooltipRotation();
			this.isInitialized = true;
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x000923E8 File Offset: 0x000905E8
		private GameObject CreateTooltipContainer(string containerName)
		{
			GameObject gameObject = GameObject.Find(containerName);
			if (gameObject == null)
			{
				gameObject = new GameObject(containerName);
				gameObject.transform.SetParent(this.GuiCanvas.transform, false);
				RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
				rectTransform.anchorMin = (rectTransform.offsetMin = (rectTransform.offsetMax = (rectTransform.anchoredPosition = Vector2.zero)));
				rectTransform.anchorMax = (rectTransform.localScale = Vector3.one);
				gameObject.transform.SetAsLastSibling();
			}
			return gameObject;
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x00092478 File Offset: 0x00090678
		public void ResetTooltipRotation()
		{
			this.TooltipContainer.transform.rotation = ((this.matchRotationTo != null) ? this.matchRotationTo.transform.rotation : this.GuiCanvas.transform.rotation);
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x000924C8 File Offset: 0x000906C8
		public void SetTextAndSize(TooltipTrigger trigger)
		{
			Tooltip tooltip = trigger.Tooltip;
			if (tooltip == null || trigger.parameterizedTextFields == null)
			{
				return;
			}
			if (tooltip.TextFields == null || tooltip.TextFields.Count == 0)
			{
				return;
			}
			LayoutElement mainTextContainer = tooltip.TooltipStyle.mainTextContainer;
			if (mainTextContainer == null)
			{
				if (tooltip.GameObject != null)
				{
					Debug.LogWarning(string.Format("No main text container defined on tooltip style \"{0}\". Note: This LayoutElement is needed in order to resize text appropriately.", tooltip.GameObject.name));
					return;
				}
			}
			else
			{
				mainTextContainer.preferredWidth = (float)trigger.minTextWidth;
			}
			for (int i = 0; i < tooltip.TextFields.Count; i++)
			{
				TMP_Text text = tooltip.TextFields[i].Text;
				if (text.text.Length >= 3)
				{
					for (int j = 0; j < trigger.parameterizedTextFields.Count; j++)
					{
						ParameterizedTextField parameterizedTextField = trigger.parameterizedTextFields[j];
						if (parameterizedTextField.name == text.name)
						{
							if (parameterizedTextField.valueOnDemand)
							{
								TMP_Text tmp_Text = text;
								ParameterizedTextField.BuildStringOnTooltipHover del = parameterizedTextField.del;
								tmp_Text.SetText((del != null) ? del() : null);
							}
							else if (!string.IsNullOrEmpty(parameterizedTextField.value))
							{
								text.SetText(parameterizedTextField.value);
							}
						}
						this.lastTooltip = text.text;
					}
					if (mainTextContainer != null)
					{
						if (text.preferredWidth > (float)trigger.maxTextWidth)
						{
							mainTextContainer.preferredWidth = (float)trigger.maxTextWidth;
						}
						else if (text.preferredWidth > (float)trigger.minTextWidth && text.preferredWidth > mainTextContainer.preferredWidth)
						{
							mainTextContainer.preferredWidth = text.preferredWidth;
						}
					}
				}
			}
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x00092663 File Offset: 0x00090863
		public IEnumerator Show(TooltipTrigger trigger)
		{
			this.attemptingToShowTooltip = true;
			if (trigger.tooltipStyle == null)
			{
				Debug.LogWarning("TooltipTrigger \"" + trigger.name + "\" has no associated TooltipStyle. Cannot show tooltip.");
				yield break;
			}
			Tooltip tooltip = trigger.Tooltip;
			Image tooltipBkgImg = tooltip.BackgroundImage;
			foreach (KeyValuePair<TooltipStyle, Tooltip> keyValuePair in this.Tooltips)
			{
				if (keyValuePair.Value.GameObject == null)
				{
					yield break;
				}
				if (keyValuePair.Value.GameObject.activeInHierarchy && keyValuePair.Value != tooltip)
				{
					TooltipTrigger tooltipTrigger = keyValuePair.Value.TooltipTrigger;
					if (tooltipTrigger != null)
					{
						tooltipTrigger.ForceHideTooltip();
					}
				}
			}
			if (tooltip.NeverRotate)
			{
				tooltip.GameObject.transform.SetParent(this.TooltipContainerNoAngle.transform, false);
			}
			if (trigger.dynamicImageFields != null)
			{
				for (int i = 0; i < trigger.dynamicImageFields.Count; i++)
				{
					for (int j = 0; j < tooltip.ImageFields.Count; j++)
					{
						if (tooltip.ImageFields[j].Name == trigger.dynamicImageFields[i].name)
						{
							if (trigger.dynamicImageFields[i].replacementSprite == null)
							{
								tooltip.ImageFields[j].Image.sprite = tooltip.ImageFields[j].Original;
							}
							else
							{
								tooltip.ImageFields[j].Image.sprite = trigger.dynamicImageFields[i].replacementSprite;
							}
						}
					}
				}
			}
			if (trigger.dynamicSectionFields != null)
			{
				for (int k = 0; k < trigger.dynamicSectionFields.Count; k++)
				{
					for (int l = 0; l < tooltip.SectionFields.Count; l++)
					{
						if (tooltip.SectionFields[l].Name == trigger.dynamicSectionFields[k].name)
						{
							tooltip.SectionFields[l].GameObject.SetActive(trigger.dynamicSectionFields[k].isOn);
						}
					}
				}
			}
			if (tooltip.TextFields != null && tooltip.TextFields.Count > 0)
			{
				float num = 14f;
				if (trigger.worldSpace)
				{
					num *= TIUtilities.UIScaleFactor();
				}
				tooltip.TextFields[0].Text.fontSize = num;
			}
			if (trigger.tipPosition != TipPosition.CanvasBottomMiddle && trigger.tipPosition != TipPosition.CanvasTopMiddle)
			{
				yield return WaitFor.Frames(2);
			}
			if (!this.attemptingToShowTooltip)
			{
				yield break;
			}
			float y = tooltip.RectTransform.sizeDelta.y;
			if (tooltip.TextFields != null && tooltip.TextFields.Count > 0)
			{
				if (y > 1200f / TIUtilities.UIScaleFactor())
				{
					tooltip.TextFields[0].Text.fontSize = 11f;
					yield return WaitFor.Frames(2);
				}
				else if (y > 1120f / TIUtilities.UIScaleFactor())
				{
					tooltip.TextFields[0].Text.fontSize = 11.5f;
					yield return WaitFor.Frames(2);
				}
				else if (y > 1040f / TIUtilities.UIScaleFactor())
				{
					tooltip.TextFields[0].Text.fontSize = 12f;
					yield return WaitFor.Frames(2);
				}
			}
			this.GuiCanvas = trigger.GetComponentInParent<Canvas>();
			if (this.GuiCanvas == null)
			{
				this.GuiCanvas = CanvasHelper.GetRootCanvas();
			}
			this.TooltipContainer.transform.SetParent(this.GuiCanvas.transform, false);
			tooltip.SetPosition(trigger, this.GuiCanvas, this.guiCamera);
			tooltip.RectTransform.localRotation = Quaternion.identity;
			tooltipBkgImg.color = trigger.backgroundTint;
			if (tooltip.IsBlocking)
			{
				this.BlockingTooltip = tooltip;
			}
			tooltip.TooltipTrigger = trigger;
			tooltip.Display(this.fadeDuration);
			tooltip.layoutGroup.enabled = true;
			this.lastTooltipTrigger = trigger;
			this.attemptingToShowTooltip = false;
			yield break;
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x0009267C File Offset: 0x0009087C
		public void HideAll()
		{
			TooltipTrigger[] array = global::UnityEngine.Object.FindObjectsOfType<TooltipTrigger>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ForceHideTooltip();
			}
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x000926A8 File Offset: 0x000908A8
		private void OnLanguageChangedEvent()
		{
			foreach (KeyValuePair<TooltipStyle, Tooltip> keyValuePair in this.Tooltips)
			{
				if (keyValuePair.Value.GameObject != null)
				{
					Loc.SwapFonts(keyValuePair.Value.GameObject);
				}
			}
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x0009271C File Offset: 0x0009091C
		private void OnDestroy()
		{
			Loc.OnLanguageChangedEvent -= this.OnLanguageChangedEvent;
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x00092730 File Offset: 0x00090930
		public void MoveContainerToDummyCanvas(bool nextFrame = false)
		{
			if (this.GuiCanvas == null)
			{
				this.GuiCanvas = CanvasHelper.GetRootCanvas();
			}
			if (!nextFrame)
			{
				this.TooltipContainer.transform.SetParent(this.RootCanvas.transform, false);
				return;
			}
			base.StartCoroutine(this.MoveContainerToDummyNF());
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x00092783 File Offset: 0x00090983
		private IEnumerator MoveContainerToDummyNF()
		{
			yield return null;
			this.TooltipContainer.transform.SetParent(this.RootCanvas.transform, false);
			yield break;
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x00092794 File Offset: 0x00090994
		public List<TooltipStyle> VisibleTooltips()
		{
			List<TooltipStyle> list = new List<TooltipStyle>();
			TooltipStyle[] componentsInChildren = this.TooltipContainer.GetComponentsInChildren<TooltipStyle>(false);
			TooltipStyle[] componentsInChildren2 = this.TooltipContainerNoAngle.GetComponentsInChildren<TooltipStyle>(false);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				list.Add(componentsInChildren[i]);
			}
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				list.Add(componentsInChildren2[j]);
			}
			return list;
		}

		// Token: 0x040016AB RID: 5803
		[Tooltip("If you have multiple cameras in your scene, this is the one that will be used by ProTips.")]
		public Camera guiCamera;

		// Token: 0x040016AC RID: 5804
		[Tooltip("The RectTransform to match if you have an angled UI and you want tooltips to match the RectTransform's angle.")]
		public RectTransform matchRotationTo;

		// Token: 0x040016AD RID: 5805
		[Tooltip("Globally enable or disable tooltips.")]
		public bool tooltipsEnabled = true;

		// Token: 0x040016AE RID: 5806
		[Tooltip("When enabled, tooltips will be triggered by pressing-and-holding, not hovering over. They will be dismissed by releasing the hold, instead of hover off.")]
		public bool touchSupport;

		// Token: 0x040016AF RID: 5807
		[Tooltip("How long the tooltip fade-in transition will last. Set to 0 for increased performance.")]
		public float fadeDuration = 0.2f;

		// Token: 0x040016B0 RID: 5808
		[Tooltip("Determines whether tooltips are repositioned when they would flow off the canvas. Disable for increased performance.")]
		public bool overflowProtection = true;

		// Token: 0x040016B1 RID: 5809
		[Tooltip("For 3D objects, determines whether tooltips are positioned based on the object's collider bounds or mesh renderer bounds.")]
		public PositionBounds positionBounds;

		// Token: 0x040016B3 RID: 5811
		public string lastTooltip;

		// Token: 0x040016B4 RID: 5812
		public TooltipTrigger lastTooltipTrigger;

		// Token: 0x040016B5 RID: 5813
		private static TooltipManager instance;

		// Token: 0x040016B6 RID: 5814
		private bool isInitialized;

		// Token: 0x040016BC RID: 5820
		public bool attemptingToShowTooltip;
	}
}
