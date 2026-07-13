using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008E8 RID: 2280
	public class TabbedPaneManager : MonoBehaviour
	{
		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x06005768 RID: 22376 RVA: 0x00280720 File Offset: 0x0027E920
		// (set) Token: 0x06005769 RID: 22377 RVA: 0x00280728 File Offset: 0x0027E928
		public TabbedPaneController activeTab { get; private set; }

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x0600576A RID: 22378 RVA: 0x00280731 File Offset: 0x0027E931
		public IEnumerable<TabbedPaneController> tabs
		{
			get
			{
				return base.GetComponentsInChildren<TabbedPaneController>(true);
			}
		}

		// Token: 0x0600576B RID: 22379 RVA: 0x0028073C File Offset: 0x0027E93C
		private void Awake()
		{
			if (this.initialActiveTab != null)
			{
				this.activeTab = this.initialActiveTab.GetComponent<TabbedPaneController>();
			}
			this.rt = base.transform.GetComponent<RectTransform>();
			this.originalDepth = this.rt.sizeDelta.y;
			foreach (TabbedPaneController tabbedPaneController in this.tabs)
			{
				tabbedPaneController.activeTabHeightOffset = this.tabVerticalSpacing;
			}
		}

		// Token: 0x0600576C RID: 22380 RVA: 0x002807D4 File Offset: 0x0027E9D4
		private void Start()
		{
			if (this.activeTab != null)
			{
				this.activeTab.Show(true);
			}
		}

		// Token: 0x0600576D RID: 22381 RVA: 0x002807F0 File Offset: 0x0027E9F0
		public void Toggle(TabbedPaneController tabbedPane)
		{
			if (tabbedPane == this.activeTab)
			{
				if (this.reclickToHide)
				{
					this.activeTab.Hide();
					this.activeTab = null;
					if (GameControl.loadcycle100)
					{
						AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_SwitchTabInTabbedPane", false, true);
						return;
					}
				}
			}
			else
			{
				if (this.activeTab != null)
				{
					this.activeTab.Hide();
				}
				if (GameControl.loadcycle100)
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_SwitchTabInTabbedPane", false, true);
				}
				tabbedPane.Show(true);
				this.activeTab = tabbedPane;
			}
		}

		// Token: 0x0600576E RID: 22382 RVA: 0x00280873 File Offset: 0x0027EA73
		public void ClearActiveTab()
		{
			this.activeTab = null;
		}

		// Token: 0x0600576F RID: 22383 RVA: 0x0028087C File Offset: 0x0027EA7C
		public void Resize(float menuDepth, float headerDepth, float itemDepth, int items)
		{
			float num = Mathf.Clamp(menuDepth + headerDepth + itemDepth * (float)items, 0f, this.originalDepth);
			this.rt.sizeDelta = new Vector2(this.rt.sizeDelta.x, num);
		}

		// Token: 0x06005770 RID: 22384 RVA: 0x002808C4 File Offset: 0x0027EAC4
		public void Resize()
		{
			this.rt.sizeDelta = new Vector2(this.rt.sizeDelta.x, this.originalDepth);
		}

		// Token: 0x04003EDB RID: 16091
		public GameObject initialActiveTab;

		// Token: 0x04003EDC RID: 16092
		[Tooltip("Vertical offset from tab to data window, active tabs increase in size by this value to connect to the window")]
		public float tabVerticalSpacing = 5f;

		// Token: 0x04003EDE RID: 16094
		public bool reclickToHide = true;

		// Token: 0x04003EDF RID: 16095
		private float originalDepth;

		// Token: 0x04003EE0 RID: 16096
		private RectTransform rt;
	}
}
