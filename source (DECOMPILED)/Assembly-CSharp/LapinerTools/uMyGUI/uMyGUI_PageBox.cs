using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LapinerTools.uMyGUI
{
	// Token: 0x0200051D RID: 1309
	public class uMyGUI_PageBox : MonoBehaviour
	{
		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06002066 RID: 8294 RVA: 0x000A8243 File Offset: 0x000A6443
		// (set) Token: 0x06002067 RID: 8295 RVA: 0x000A824B File Offset: 0x000A644B
		public int PageCount
		{
			get
			{
				return this.m_pageCount;
			}
			set
			{
				this.SetPageCount(value);
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06002068 RID: 8296 RVA: 0x000A8254 File Offset: 0x000A6454
		// (set) Token: 0x06002069 RID: 8297 RVA: 0x000A825C File Offset: 0x000A645C
		public int MaxPageBtnCount
		{
			get
			{
				return this.m_maxPageBtnCount;
			}
			set
			{
				this.m_maxPageBtnCount = value;
				this.SetPageCount(this.PageCount);
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600206A RID: 8298 RVA: 0x000A8271 File Offset: 0x000A6471
		// (set) Token: 0x0600206B RID: 8299 RVA: 0x000A8279 File Offset: 0x000A6479
		public int SelectedPage
		{
			get
			{
				return this.m_selectedPage;
			}
			set
			{
				this.SelectPage(value);
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x0600206C RID: 8300 RVA: 0x000A8284 File Offset: 0x000A6484
		public RectTransform RTransform
		{
			get
			{
				if (!(this.m_rectTransform != null))
				{
					return this.m_rectTransform = base.GetComponent<RectTransform>();
				}
				return this.m_rectTransform;
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600206D RID: 8301 RVA: 0x000A82B8 File Offset: 0x000A64B8
		// (remove) Token: 0x0600206E RID: 8302 RVA: 0x000A82F0 File Offset: 0x000A64F0
		public event Action<int> OnPageSelected;

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x0600206F RID: 8303 RVA: 0x000A8328 File Offset: 0x000A6528
		private RectTransform PageButtonTransform
		{
			get
			{
				if (!(this.m_pageButtonTransform != null) && !(this.m_pageButton == null))
				{
					return this.m_pageButtonTransform = this.m_pageButton.GetComponent<RectTransform>();
				}
				return this.m_pageButtonTransform;
			}
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x000A836C File Offset: 0x000A656C
		public void SetPageCount(int p_newPageCount)
		{
			this.m_pageCount = Mathf.Max(1, p_newPageCount);
			if (p_newPageCount <= 1)
			{
				base.gameObject.SetActive(false);
				return;
			}
			if (this.m_pageButton != null)
			{
				base.gameObject.SetActive(true);
				this.UpdateUI();
				return;
			}
			Debug.LogError("uMyGUI_PageBox: SetPageCount: m_pageButton must be set in the inspector!");
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x000A83C2 File Offset: 0x000A65C2
		public void SelectPageAndCenterOffset(int p_selectedPage)
		{
			this.m_offset = Mathf.Min(this.m_pageCount - this.m_maxPageBtnCount, Mathf.Max(0, p_selectedPage - 1 - this.m_maxPageBtnCount / 2));
			this.SelectPage(p_selectedPage);
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000A83F8 File Offset: 0x000A65F8
		public void SelectPage(int p_selectedPage)
		{
			int num = Mathf.Clamp(p_selectedPage, 0, this.m_pageCount);
			bool flag = num != this.m_selectedPage;
			this.m_selectedPage = num;
			this.UpdateUI();
			if (flag && this.OnPageSelected != null)
			{
				this.OnPageSelected(p_selectedPage);
			}
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x000A8444 File Offset: 0x000A6644
		public void UpdateUI()
		{
			this.Clear();
			int num = Mathf.Min(this.m_pageCount, this.m_maxPageBtnCount);
			float num2 = this.GetWidth(this.m_previousButton) + this.GetWidth(this.m_nextButton) + this.GetWidth(this.m_pageButton) * (float)num;
			this.RTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num2);
			int num3 = Mathf.Max(0, this.m_selectedPage - this.m_maxPageBtnCount);
			int num4 = Mathf.Max(0, Mathf.Min(this.m_pageCount - this.m_maxPageBtnCount, this.m_selectedPage - 1));
			if (num3 - 1 >= this.m_offset)
			{
				this.m_offset = num3;
			}
			else if (num4 + 1 <= this.m_offset)
			{
				this.m_offset = num4;
			}
			this.SetText(this.m_pageButton, (1 + this.m_offset).ToString());
			this.SetOnClick(this.m_pageButton, 1 + this.m_offset);
			for (int i = 2; i <= num; i++)
			{
				Button button = global::UnityEngine.Object.Instantiate<Button>(this.m_pageButton);
				RectTransform component = button.GetComponent<RectTransform>();
				component.SetParent(this.PageButtonTransform.parent, true);
				component.localScale = this.PageButtonTransform.localScale;
				component.localPosition = this.PageButtonTransform.localPosition + Vector3.right * (float)(i - 1) * this.GetWidth(this.m_pageButton);
				this.SetText(button, (i + this.m_offset).ToString());
				this.SetOnClick(button, i + this.m_offset);
				this.m_pageButtons.Add(button);
			}
			for (int j = 0; j < this.m_pageButtons.Count; j++)
			{
				int num5 = j + 1 + this.m_offset;
				this.m_pageButtons[j].enabled = num5 != this.m_selectedPage;
			}
			if (this.m_nextButton != null)
			{
				this.m_nextButton.GetComponent<RectTransform>().localPosition = this.PageButtonTransform.localPosition + Vector3.right * (float)num * this.GetWidth(this.m_pageButton);
			}
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x000A8678 File Offset: 0x000A6878
		private void Start()
		{
			this.SetPageCount(this.m_pageCount);
			if (this.m_previousButton != null)
			{
				this.m_previousButton.onClick.AddListener(delegate
				{
					this.SelectPageAndCenterOffset(Mathf.Max(1, this.m_selectedPage - 1));
				});
			}
			if (this.m_nextButton != null)
			{
				this.m_nextButton.onClick.AddListener(delegate
				{
					this.SelectPageAndCenterOffset(this.m_selectedPage + 1);
				});
			}
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x000A86E8 File Offset: 0x000A68E8
		private void SetText(Button p_button, string p_text)
		{
			TMP_Text componentInChildren = p_button.GetComponentInChildren<TMP_Text>();
			if (componentInChildren != null)
			{
				componentInChildren.text = p_text;
			}
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x000A870C File Offset: 0x000A690C
		private void SetOnClick(Button p_button, int p_pageNumber)
		{
			p_button.onClick.RemoveAllListeners();
			p_button.onClick.AddListener(delegate
			{
				this.SelectPage(p_pageNumber);
			});
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000A874F File Offset: 0x000A694F
		private float GetWidth(Button p_button)
		{
			if (!(p_button != null))
			{
				return 0f;
			}
			return this.GetWidth(p_button.GetComponent<RectTransform>());
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x000A876C File Offset: 0x000A696C
		private float GetWidth(RectTransform p_rTransform)
		{
			if (!(p_rTransform != null))
			{
				return 0f;
			}
			return p_rTransform.rect.xMax - p_rTransform.rect.xMin;
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x000A87A8 File Offset: 0x000A69A8
		private void Clear()
		{
			for (int i = 0; i < this.m_pageButtons.Count; i++)
			{
				if (this.m_pageButtons[i] != null && this.m_pageButtons[i] != this.m_pageButton)
				{
					global::UnityEngine.Object.Destroy(this.m_pageButtons[i].gameObject);
				}
			}
			this.m_pageButtons.Clear();
			this.m_pageButtons.Add(this.m_pageButton);
		}

		// Token: 0x040018C5 RID: 6341
		[SerializeField]
		private Button m_previousButton;

		// Token: 0x040018C6 RID: 6342
		[SerializeField]
		private Button m_nextButton;

		// Token: 0x040018C7 RID: 6343
		[SerializeField]
		private Button m_pageButton;

		// Token: 0x040018C8 RID: 6344
		[SerializeField]
		private int m_pageCount = 1;

		// Token: 0x040018C9 RID: 6345
		[SerializeField]
		private int m_maxPageBtnCount = 9;

		// Token: 0x040018CA RID: 6346
		[SerializeField]
		private int m_selectedPage;

		// Token: 0x040018CB RID: 6347
		private RectTransform m_rectTransform;

		// Token: 0x040018CD RID: 6349
		private RectTransform m_pageButtonTransform;

		// Token: 0x040018CE RID: 6350
		private int m_offset;

		// Token: 0x040018CF RID: 6351
		private List<Button> m_pageButtons = new List<Button>();
	}
}
