using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008E7 RID: 2279
	public class TabbedPaneController : MonoBehaviour
	{
		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x0600575C RID: 22364 RVA: 0x00280360 File Offset: 0x0027E560
		// (set) Token: 0x0600575D RID: 22365 RVA: 0x00280368 File Offset: 0x0027E568
		public TabbedPaneManager paneManager { get; private set; }

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x0600575E RID: 22366 RVA: 0x00280371 File Offset: 0x0027E571
		public bool IsSelected
		{
			get
			{
				return this.paneManager.activeTab == this;
			}
		}

		// Token: 0x0600575F RID: 22367 RVA: 0x00280384 File Offset: 0x0027E584
		public void Awake()
		{
			RectTransform component = base.GetComponent<RectTransform>();
			Vector2 vector = new Vector2(0f, 0f);
			component.offsetMin = vector;
			component.offsetMax = vector;
			this.paneCanvasGroup = base.GetComponent<CanvasGroup>();
			this.paneCanvas = base.GetComponent<Canvas>();
			this.paneRaycaster = base.GetComponent<GraphicRaycaster>();
			this.paneManager = base.GetComponentInParent<TabbedPaneManager>();
			if (this != this.paneManager.activeTab && this.paneRaycaster != null)
			{
				this.paneRaycaster.enabled = false;
			}
			if (this.tab == null)
			{
				int siblingIndex = base.transform.GetSiblingIndex();
				this.tab = base.transform.parent.parent.GetChild(0).GetChild(siblingIndex).gameObject;
				if (this.tab == null)
				{
					throw new TIException("Cannot find tab for " + base.name);
				}
			}
			this.tabButton = this.tab.GetComponent<Button>();
			this.tabButtonRT = this.tab.GetComponent<RectTransform>();
			this.tabImage = this.tab.GetComponent<Image>();
			this.originalSprite = this.tabImage.sprite;
			this.originalButtonHeight = this.tabButtonRT.sizeDelta.y;
		}

		// Token: 0x06005760 RID: 22368 RVA: 0x002804D1 File Offset: 0x0027E6D1
		public void Start()
		{
			if (this.paneManager.activeTab == this)
			{
				this.Show(true);
			}
			else
			{
				this.Hide();
			}
			this.tabButton.onClick.AddListener(delegate
			{
				this.paneManager.Toggle(this);
			});
		}

		// Token: 0x06005761 RID: 22369 RVA: 0x00280514 File Offset: 0x0027E714
		public void Show(bool update = true)
		{
			if (this.paneCanvas != null)
			{
				this.paneCanvas.enabled = true;
				if (this.paneRaycaster != null)
				{
					this.paneRaycaster.enabled = true;
				}
			}
			else
			{
				base.gameObject.SetActive(true);
				this.paneCanvasGroup.blocksRaycasts = (this.paneCanvasGroup.interactable = true);
			}
			this.tabImage.sprite = TIUtilities.assetLoader.LoadAsset<Sprite>(this.activeTabSpriteAssetPath);
			this.tabButtonRT.sizeDelta = new Vector2(this.tabButtonRT.sizeDelta.x, this.originalButtonHeight + this.activeTabHeightOffset);
			if (!this.skipResize)
			{
				this.UpdateSize();
			}
			if (this.updateWhenShowingPane != null && update)
			{
				this.updateWhenShowingPane.Invoke();
			}
		}

		// Token: 0x06005762 RID: 22370 RVA: 0x002805EB File Offset: 0x0027E7EB
		public void SetSize(float menuDepth, float headerDepth, float itemDepth, int numItems)
		{
			this.menuDepth = menuDepth;
			this.headerDepth = headerDepth;
			this.itemDepth = itemDepth;
			this.numItems = numItems;
		}

		// Token: 0x06005763 RID: 22371 RVA: 0x0028060A File Offset: 0x0027E80A
		public void UpdateSize()
		{
			if (this.numItems > 0)
			{
				this.paneManager.Resize(this.menuDepth, this.headerDepth, this.itemDepth, this.numItems);
				return;
			}
			this.paneManager.Resize();
		}

		// Token: 0x06005764 RID: 22372 RVA: 0x00280644 File Offset: 0x0027E844
		public void Hide()
		{
			if (this.paneCanvas != null)
			{
				this.paneCanvas.enabled = false;
				if (this.paneRaycaster != null)
				{
					this.paneRaycaster.enabled = false;
				}
			}
			else
			{
				base.gameObject.SetActive(false);
				this.paneCanvasGroup.blocksRaycasts = (this.paneCanvasGroup.interactable = false);
			}
			this.tabImage.sprite = this.originalSprite;
			this.tabButtonRT.sizeDelta = new Vector2(this.tabButtonRT.sizeDelta.x, this.originalButtonHeight);
			if (this.updateWhenHidingPane != null)
			{
				this.updateWhenHidingPane.Invoke();
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06005765 RID: 22373 RVA: 0x002806F7 File Offset: 0x0027E8F7
		public Button TabButton
		{
			get
			{
				return this.tabButton;
			}
		}

		// Token: 0x04003EC8 RID: 16072
		[SerializeField]
		private GameObject tab;

		// Token: 0x04003EC9 RID: 16073
		public UnityEvent updateWhenShowingPane;

		// Token: 0x04003ECA RID: 16074
		public UnityEvent updateWhenHidingPane;

		// Token: 0x04003ECB RID: 16075
		public bool skipResize;

		// Token: 0x04003ECD RID: 16077
		private CanvasGroup paneCanvasGroup;

		// Token: 0x04003ECE RID: 16078
		public Canvas paneCanvas;

		// Token: 0x04003ECF RID: 16079
		public GraphicRaycaster paneRaycaster;

		// Token: 0x04003ED0 RID: 16080
		private Button tabButton;

		// Token: 0x04003ED1 RID: 16081
		private RectTransform tabButtonRT;

		// Token: 0x04003ED2 RID: 16082
		private Image tabImage;

		// Token: 0x04003ED3 RID: 16083
		private Sprite originalSprite;

		// Token: 0x04003ED4 RID: 16084
		public float activeTabHeightOffset;

		// Token: 0x04003ED5 RID: 16085
		private float menuDepth;

		// Token: 0x04003ED6 RID: 16086
		private float headerDepth;

		// Token: 0x04003ED7 RID: 16087
		private float itemDepth;

		// Token: 0x04003ED8 RID: 16088
		private float originalButtonHeight;

		// Token: 0x04003ED9 RID: 16089
		private int numItems;

		// Token: 0x04003EDA RID: 16090
		public string activeTabSpriteAssetPath = "ui/UI_ActiveTab";
	}
}
