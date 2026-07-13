using System;
using System.Collections;
using System.Collections.Generic;
using ModelShark;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000440 RID: 1088
public class TutorialTip : MonoBehaviour
{
	// Token: 0x1700032E RID: 814
	// (get) Token: 0x060016B2 RID: 5810 RVA: 0x00074A4C File Offset: 0x00072C4C
	public static TutorialTip Instance
	{
		get
		{
			if (TutorialTip._instance == null)
			{
				GameObject gameObject = GameControl.assetLoader.InstantiatePrefab("ui/TutorialTipCanvas");
				gameObject.name = "Tutorial Tip (Single)";
				gameObject.transform.SetAsFirstSibling();
				TutorialTip._instance = gameObject.GetComponentInChildren<TutorialTip>();
				TutorialTip._instance.SetCanvasScaling();
			}
			return TutorialTip._instance;
		}
	}

	// Token: 0x1700032F RID: 815
	// (get) Token: 0x060016B3 RID: 5811 RVA: 0x00074AA4 File Offset: 0x00072CA4
	public static bool InstanceNull
	{
		get
		{
			return TutorialTip._instance == null;
		}
	}

	// Token: 0x17000330 RID: 816
	// (get) Token: 0x060016B4 RID: 5812 RVA: 0x00074AB1 File Offset: 0x00072CB1
	public static bool TipVisible
	{
		get
		{
			return TutorialTip._instance != null && TutorialTip._instance.gameObject.activeSelf;
		}
	}

	// Token: 0x060016B5 RID: 5813 RVA: 0x00074AD4 File Offset: 0x00072CD4
	private void Awake()
	{
		this.tipCanvas = base.gameObject.GetComponentInParent<Canvas>();
		this.tipCanvas.worldCamera = Camera.main;
		this.tipCanvasRT = this.tipCanvas.transform as RectTransform;
		this.tipCanvasRT.pivot = new Vector2(0f, 1f);
		this.UpdateUIScaling();
		GameControl.eventManager.AddListener<UIScaleSettingChange>(new EventManager.EventDelegate<UIScaleSettingChange>(this.OnUIScaleChanged), null, null, true, false);
	}

	// Token: 0x060016B6 RID: 5814 RVA: 0x00074B54 File Offset: 0x00072D54
	private void Update()
	{
		if (this.parentController != null && this.parentController.is3D && this.Target3D != null)
		{
			base.transform.position = this.mainCamera.WorldToScreenPoint(this.Target3D.transform.position);
			base.transform.localPosition += new Vector3(0f, this.rectTransform.sizeDelta.y + 50f, 0f);
			if (this.arrowRect3D.gameObject.activeSelf)
			{
				this.arrowRect3D.gameObject.SetActive(false);
			}
			if (!this.haloRect3D.gameObject.activeSelf)
			{
				this.haloRect3D.gameObject.SetActive(true);
			}
			this.haloRect3D.transform.position = this.mainCamera.WorldToScreenPoint(this.Target3D.transform.position);
			this.tutorialPointer2DContainer.anchoredPosition = (base.transform.localPosition + this.tutorialPointerContainer.localPosition + Vector3.down * 80f) * -1f;
			return;
		}
		if (this.haloRect3D.gameObject.activeSelf)
		{
			this.haloRect3D.gameObject.SetActive(false);
		}
		this.tutorialPointer2DContainer.anchoredPosition = Vector2.zero;
	}

	// Token: 0x060016B7 RID: 5815 RVA: 0x00074CE4 File Offset: 0x00072EE4
	public void SetupTip(string locName, string locDesc, GameObject targetObject, UITutorialActionType tutorialAction, bool disableHighlightBlocker, bool nextFrame = false, TutorialTip.ArrowDirection arrowDirOverride = TutorialTip.ArrowDirection.None, GameObject fallbackTargetObject = null, Sprite tutorialImage = null, List<int> controlIDs = null, GameObject targetObject3D = null)
	{
		base.StartCoroutine(this.SetupTipWithDelay(locName, locDesc, targetObject, tutorialAction, disableHighlightBlocker, nextFrame, arrowDirOverride, fallbackTargetObject, tutorialImage, controlIDs, targetObject3D));
	}

	// Token: 0x060016B8 RID: 5816 RVA: 0x00074D14 File Offset: 0x00072F14
	private IEnumerator SetupTipWithDelay(string locName, string locDesc, GameObject targetObject, UITutorialActionType tutorialAction, bool disableHighlightBlocker, bool nextFrame = false, TutorialTip.ArrowDirection arrowDirOverride = TutorialTip.ArrowDirection.None, GameObject fallbackTargetObject = null, Sprite tutorialImage = null, List<int> controlIDs = null, GameObject targetObject3D = null)
	{
		if (nextFrame)
		{
			yield return null;
		}
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(true);
		}
		this.mainCamera = GameControl.control.mainCamera;
		this.rectTransform = base.GetComponent<RectTransform>();
		this.rootRT = this.rectTransform.root.GetComponent<RectTransform>();
		this.SetCanvasScaling();
		this.SetTipTextAndImage(locName, locDesc, tutorialImage, controlIDs);
		this.Target3D = targetObject3D;
		this.tutorialPointer2DContainer.gameObject.SetActive(true);
		if (this.currentTipIndex == this.uiTutorialTipList.Count - 1)
		{
			this.hasSeenWholeTutorial = true;
			this.closeTipButton.gameObject.SetActive(true);
			this.nextTipButton.gameObject.SetActive(false);
		}
		else
		{
			this.nextTipButton.gameObject.SetActive(true);
			this.closeTipButton.gameObject.SetActive(false);
		}
		this.previousTipButton.interactable = this.currentTipIndex != 0;
		this.centerHighlightBlocker.SetActive(!disableHighlightBlocker);
		TooltipManager.Instance.HideAll();
		if (GameControl.control.viewMgr.currentView == ViewType.PoliticalMap && GameControl.control.viewMgr != null && GameControl.control.viewMgr.earthObject != null)
		{
			GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.DeactivateRegionTooltips();
		}
		if (!targetObject.activeInHierarchy && fallbackTargetObject != null)
		{
			this.SetTipPosition(fallbackTargetObject, arrowDirOverride, false);
		}
		else
		{
			this.SetTipPosition(targetObject, arrowDirOverride, false);
		}
		UITutorialAction.Execute(tutorialAction);
		AudioManager.StopTutorialVO();
		AudioManager.PlayTutorialVO(locName);
		yield break;
	}

	// Token: 0x060016B9 RID: 5817 RVA: 0x00074D84 File Offset: 0x00072F84
	private void SetTipTextAndImage(string locName, string locDesc, Sprite image = null, List<int> controlIDs = null)
	{
		this.tutorialTitleText.SetText(Loc.T(locName));
		string text = Loc.T(locDesc);
		if (controlIDs != null && controlIDs.Count > 0)
		{
			List<string> list = new List<string>();
			foreach (int num in controlIDs)
			{
				list.Add(TIInputManager.GetKeybindWithModifiers(num));
			}
			object[] array = list.ToArray();
			text = Loc.T(locDesc, array);
		}
		this.tutorialDescriptionText.SetText(text);
		if (image == null)
		{
			this.tutorialImage.gameObject.SetActive(false);
			return;
		}
		this.tutorialImage.sprite = image;
		this.tutorialImage.gameObject.SetActive(true);
	}

	// Token: 0x060016BA RID: 5818 RVA: 0x00074E5C File Offset: 0x0007305C
	public void FinishedTutorial(bool dontShowAgain = false)
	{
		AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
		AudioManager.StopTutorialVO();
		base.gameObject.SetActive(false);
		if (this.parentController != null)
		{
			this.parentController.dontShowAgain = dontShowAgain;
			this.parentController.CompleteTutorial(dontShowAgain);
			UITutorialAction.Execute(this.parentController.closeTutorialAction);
		}
		if (GameControl.control.viewMgr.currentView == ViewType.PoliticalMap && GameControl.control.viewMgr != null && GameControl.control.viewMgr.earthObject != null && !GameControl.control._canvasStack.IsShowingInfoScreen())
		{
			GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ActivateRegionTooltips();
		}
	}

	// Token: 0x060016BB RID: 5819 RVA: 0x00074F28 File Offset: 0x00073128
	private void SetTipPosition(GameObject targetObject, TutorialTip.ArrowDirection arrowDirOverride = TutorialTip.ArrowDirection.None, bool oneFrameDelay = false)
	{
		if (!GameControl.loadcycle100 || !base.gameObject.scene.isLoaded)
		{
			return;
		}
		RectTransform rectTransform = targetObject.transform as RectTransform;
		if (rectTransform != null)
		{
			this.ResetTipPosition();
			TutorialTip.ArrowDirection arrowDirection = TutorialTip.ArrowDirection.Right;
			if (arrowDirOverride != TutorialTip.ArrowDirection.None)
			{
				arrowDirection = arrowDirOverride;
			}
			bool flag = arrowDirection == TutorialTip.ArrowDirection.Left || arrowDirection == TutorialTip.ArrowDirection.Right;
			base.transform.SetParent(targetObject.transform, false);
			base.transform.localPosition = Vector3.zero;
			base.transform.SetParent(this.tipCanvasRT, true);
			base.transform.localRotation = Quaternion.identity;
			base.transform.localScale = Vector3.one;
			this.rectTransform.ForceUpdateRectTransforms();
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.rectTransform);
			float width = this.rootRT.rect.width;
			float num = this.rootRT.rect.height * -1f;
			float num2 = width / 2f;
			float num3 = num / 2f;
			float width2 = this.rectTransform.rect.width;
			float height = this.rectTransform.rect.height;
			float num4 = rectTransform.rect.width / 2f + (flag ? this.tipSpacing.x : this.tipSpacing.y);
			if (this.rectTransform.anchoredPosition.x > num2)
			{
				this.rectTransform.anchoredPosition -= new Vector2(num4 + width2, 0f);
				if (arrowDirOverride == TutorialTip.ArrowDirection.None)
				{
					arrowDirection = TutorialTip.ArrowDirection.Left;
				}
			}
			else
			{
				this.rectTransform.anchoredPosition += new Vector2(num4, 0f);
			}
			if (this.rectTransform.anchoredPosition.x + width2 >= width - this.tipEdgeBuffer || this.rectTransform.anchoredPosition.x <= this.tipEdgeBuffer)
			{
				this.rectTransform.anchoredPosition = new Vector2(num2 - width2 / 2f, this.rectTransform.anchoredPosition.y);
			}
			float num5 = rectTransform.rect.height / 2f + (flag ? this.tipSpacing.y : this.tipSpacing.x);
			if (this.rectTransform.anchoredPosition.y >= num3)
			{
				this.rectTransform.anchoredPosition -= new Vector2(0f, num5);
			}
			else
			{
				this.rectTransform.anchoredPosition += new Vector2(0f, num5 + height);
			}
			if (this.rectTransform.anchoredPosition.y - height <= num + this.tipEdgeBuffer || this.rectTransform.anchoredPosition.y >= -this.tipEdgeBuffer)
			{
				this.rectTransform.anchoredPosition = new Vector2(this.rectTransform.anchoredPosition.x, num3 + height / 2f);
			}
			this.Position2DPointer(targetObject, rectTransform, arrowDirection, oneFrameDelay);
		}
	}

	// Token: 0x060016BC RID: 5820 RVA: 0x0007524C File Offset: 0x0007344C
	private void Position2DPointer(GameObject targetObject, RectTransform targetRT, TutorialTip.ArrowDirection arrowDirection = TutorialTip.ArrowDirection.Right, bool oneFrameDelay = false)
	{
		try
		{
			if (GameControl.loadcycle100 && base.gameObject.scene.isLoaded)
			{
				if (!(base.gameObject == null) && base.gameObject.activeInHierarchy)
				{
					base.StartCoroutine(this.Position2DPointerWithDelay(targetObject, targetRT, arrowDirection, oneFrameDelay));
				}
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x060016BD RID: 5821 RVA: 0x000752BC File Offset: 0x000734BC
	private IEnumerator Position2DPointerWithDelay(GameObject targetObject, RectTransform targetRT, TutorialTip.ArrowDirection arrowDirection, bool oneFrameDelay = false)
	{
		if (this.currentRTChangeListener != null)
		{
			this.currentRTChangeListener.OnDimensionsChanged.RemoveAllListeners();
		}
		if (oneFrameDelay)
		{
			yield return null;
		}
		this.tutorialPointerContainer.sizeDelta = new Vector2(targetRT.rect.width, targetRT.rect.height);
		this.tutorialPointerContainer.position = targetObject.transform.position;
		this.SetArrowOrientation(this.tutorialPointerContainer.sizeDelta, arrowDirection);
		RectTransformChangeListener rtcl;
		if (targetObject.TryGetComponent<RectTransformChangeListener>(out rtcl))
		{
			this.currentRTChangeListener = rtcl;
			rtcl.OnDimensionsChanged.RemoveAllListeners();
			rtcl.OnDimensionsChanged.AddListener(delegate
			{
				this.SetTipPosition(rtcl.gameObject, arrowDirection, true);
			});
		}
		else
		{
			rtcl = null;
		}
		yield break;
	}

	// Token: 0x060016BE RID: 5822 RVA: 0x000752E8 File Offset: 0x000734E8
	private void ResetTipPosition()
	{
		this.tutorialPointerContainer.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		this.tutorialPointerContainer.transform.localPosition = new Vector3(0f, 0f, 0f);
	}

	// Token: 0x060016BF RID: 5823 RVA: 0x00075340 File Offset: 0x00073540
	private void SetArrowOrientation(Vector2 parentSize, TutorialTip.ArrowDirection arrowDirection = TutorialTip.ArrowDirection.Right)
	{
		switch (arrowDirection)
		{
		case TutorialTip.ArrowDirection.Left:
			this.animatedPointerContainer.localRotation = Quaternion.Euler(0f, 0f, 0f);
			this.animatedPointerRect.localPosition = new Vector2(-(parentSize.x / 2f), this.animatedPointerRect.localPosition.y);
			return;
		case TutorialTip.ArrowDirection.Top:
			this.animatedPointerContainer.localRotation = Quaternion.Euler(0f, 0f, 270f);
			this.animatedPointerRect.localPosition = new Vector2(-(parentSize.y / 2f), this.animatedPointerRect.localPosition.y);
			return;
		case TutorialTip.ArrowDirection.Bottom:
			this.animatedPointerContainer.localRotation = Quaternion.Euler(0f, 0f, 90f);
			this.animatedPointerRect.localPosition = new Vector2(-(parentSize.y / 2f), this.animatedPointerRect.localPosition.y);
			return;
		}
		this.animatedPointerContainer.localRotation = Quaternion.Euler(0f, 0f, 180f);
		this.animatedPointerRect.localPosition = new Vector2(-(parentSize.x / 2f), this.animatedPointerRect.localPosition.y);
	}

	// Token: 0x060016C0 RID: 5824 RVA: 0x000754B0 File Offset: 0x000736B0
	public void ClickedConfirm()
	{
		this.currentTipIndex++;
		this.previousTipButton.interactable = true;
		AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		if (this.parentController == null || !this.parentController.is3D)
		{
			this.SetupTip(this.uiTutorialTipList[this.currentTipIndex].tipLOCName, this.uiTutorialTipList[this.currentTipIndex].tipLOCDesc, this.uiTutorialTipList[this.currentTipIndex].targetElement, this.uiTutorialTipList[this.currentTipIndex].tipAction, this.uiTutorialTipList[this.currentTipIndex].disableHighlightBlocker, false, this.uiTutorialTipList[this.currentTipIndex].arrowDirectionOverride, this.uiTutorialTipList[this.currentTipIndex].FallbackTargetElement, this.uiTutorialTipList[this.currentTipIndex].tutorialImage, this.uiTutorialTipList[this.currentTipIndex].controlIDs, null);
			return;
		}
		this.parentController.FindAndDisplay3DTipTarget();
	}

	// Token: 0x060016C1 RID: 5825 RVA: 0x000755DC File Offset: 0x000737DC
	public void ClickedBack()
	{
		if (this.currentTipIndex > 0)
		{
			this.currentTipIndex--;
		}
		AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
		if (this.parentController == null || !this.parentController.is3D)
		{
			this.SetupTip(this.uiTutorialTipList[this.currentTipIndex].tipLOCName, this.uiTutorialTipList[this.currentTipIndex].tipLOCDesc, this.uiTutorialTipList[this.currentTipIndex].targetElement, this.uiTutorialTipList[this.currentTipIndex].tipAction, this.uiTutorialTipList[this.currentTipIndex].disableHighlightBlocker, false, this.uiTutorialTipList[this.currentTipIndex].arrowDirectionOverride, this.uiTutorialTipList[this.currentTipIndex].FallbackTargetElement, this.uiTutorialTipList[this.currentTipIndex].tutorialImage, this.uiTutorialTipList[this.currentTipIndex].controlIDs, null);
			return;
		}
		this.parentController.FindAndDisplay3DTipTarget();
	}

	// Token: 0x060016C2 RID: 5826 RVA: 0x00075704 File Offset: 0x00073904
	public void ClickedSkipTutorial()
	{
		this.FinishedTutorial(false);
		if (this.hasSeenWholeTutorial && this.parentController != null && this.parentController.transitionToTutorial != null)
		{
			this.parentController.transitionToTutorial.ShowTutorialTips(this.parentController.transitionToMilestone, false, true);
		}
		if (this.currentRTChangeListener != null)
		{
			this.currentRTChangeListener.OnDimensionsChanged.RemoveAllListeners();
		}
	}

	// Token: 0x060016C3 RID: 5827 RVA: 0x0007577C File Offset: 0x0007397C
	public void ClickedDontShowAgain()
	{
		this.FinishedTutorial(true);
		if (this.parentController != null && this.parentController.transitionToTutorial != null)
		{
			this.parentController.transitionToTutorial.ShowTutorialTips(this.parentController.transitionToMilestone, false, true);
		}
		if (this.currentRTChangeListener != null)
		{
			this.currentRTChangeListener.OnDimensionsChanged.RemoveAllListeners();
		}
	}

	// Token: 0x060016C4 RID: 5828 RVA: 0x000757EC File Offset: 0x000739EC
	public void SetCanvasScaling()
	{
		if (this.rootCanvasScaler == null)
		{
			this.rootCanvasScaler = base.GetComponentInParent<CanvasScaler>();
		}
		GeneralControlsController generalControlsController = World.Active.GetExistingManager<CanvasManager>().StrategyHud as GeneralControlsController;
		if (generalControlsController != null)
		{
			this.rootCanvasScaler.matchWidthOrHeight = generalControlsController.GetComponent<CanvasScaler>().matchWidthOrHeight;
		}
	}

	// Token: 0x060016C5 RID: 5829 RVA: 0x00075847 File Offset: 0x00073A47
	private void OnUIScaleChanged(UIScaleSettingChange e)
	{
		this.UpdateUIScaling();
	}

	// Token: 0x060016C6 RID: 5830 RVA: 0x00075850 File Offset: 0x00073A50
	private void UpdateUIScaling()
	{
		if (this.rootCanvasScaler == null)
		{
			this.rootCanvasScaler = base.GetComponentInParent<CanvasScaler>();
		}
		this.rootCanvasScaler.referenceResolution = new Vector2(1920f, (float)TemplateManager.global.uiScaleValues[TIPlayerProfileManager.uiScaleSetting]);
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x0007589D File Offset: 0x00073A9D
	private void OnDestroy()
	{
		GameControl.eventManager.RemoveListener<UIScaleSettingChange>(new EventManager.EventDelegate<UIScaleSettingChange>(this.OnUIScaleChanged), null);
	}

	// Token: 0x040014E6 RID: 5350
	public TMP_Text tutorialTitleText;

	// Token: 0x040014E7 RID: 5351
	public TMP_Text tutorialDescriptionText;

	// Token: 0x040014E8 RID: 5352
	public Image tutorialImage;

	// Token: 0x040014E9 RID: 5353
	public RectTransform tutorialPointerContainer;

	// Token: 0x040014EA RID: 5354
	public RectTransform tutorialPointer2DContainer;

	// Token: 0x040014EB RID: 5355
	public RectTransform haloRect;

	// Token: 0x040014EC RID: 5356
	public RectTransform animatedPointerContainer;

	// Token: 0x040014ED RID: 5357
	public RectTransform animatedPointerRect;

	// Token: 0x040014EE RID: 5358
	public RectTransform arrowRect3D;

	// Token: 0x040014EF RID: 5359
	public RectTransform haloRect3D;

	// Token: 0x040014F0 RID: 5360
	public GameObject centerHighlightBlocker;

	// Token: 0x040014F1 RID: 5361
	public Button previousTipButton;

	// Token: 0x040014F2 RID: 5362
	public Button nextTipButton;

	// Token: 0x040014F3 RID: 5363
	public Button closeTipButton;

	// Token: 0x040014F4 RID: 5364
	public Button hideTipButton;

	// Token: 0x040014F5 RID: 5365
	public GameObject dontShowThisAgainButtonObject;

	// Token: 0x040014F6 RID: 5366
	public List<UITutorial> uiTutorialTipList;

	// Token: 0x040014F7 RID: 5367
	[HideInInspector]
	public UITutorialController parentController;

	// Token: 0x040014F8 RID: 5368
	public int currentTipIndex;

	// Token: 0x040014F9 RID: 5369
	public GameObject Target3D;

	// Token: 0x040014FA RID: 5370
	public Vector2 tipSpacing = new Vector2(75f, 25f);

	// Token: 0x040014FB RID: 5371
	public float tipEdgeBuffer = 48f;

	// Token: 0x040014FC RID: 5372
	private Camera mainCamera;

	// Token: 0x040014FD RID: 5373
	private RectTransform rectTransform;

	// Token: 0x040014FE RID: 5374
	private Canvas tipCanvas;

	// Token: 0x040014FF RID: 5375
	private RectTransform tipCanvasRT;

	// Token: 0x04001500 RID: 5376
	private RectTransform rootRT;

	// Token: 0x04001501 RID: 5377
	private CanvasScaler rootCanvasScaler;

	// Token: 0x04001502 RID: 5378
	private RectTransformChangeListener currentRTChangeListener;

	// Token: 0x04001503 RID: 5379
	private bool hasSeenWholeTutorial;

	// Token: 0x04001504 RID: 5380
	private static TutorialTip _instance;

	// Token: 0x02000C32 RID: 3122
	public enum ArrowDirection
	{
		// Token: 0x04004D1F RID: 19743
		None,
		// Token: 0x04004D20 RID: 19744
		Left,
		// Token: 0x04004D21 RID: 19745
		Right,
		// Token: 0x04004D22 RID: 19746
		Top,
		// Token: 0x04004D23 RID: 19747
		Bottom
	}
}
