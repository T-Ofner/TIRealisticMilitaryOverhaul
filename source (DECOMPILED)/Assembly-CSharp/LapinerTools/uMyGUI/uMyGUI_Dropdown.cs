using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LapinerTools.uMyGUI
{
	// Token: 0x0200051C RID: 1308
	public class uMyGUI_Dropdown : MonoBehaviour
	{
		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06002052 RID: 8274 RVA: 0x000A7BDA File Offset: 0x000A5DDA
		// (set) Token: 0x06002053 RID: 8275 RVA: 0x000A7BE2 File Offset: 0x000A5DE2
		public string[] Entries
		{
			get
			{
				return this.m_entries;
			}
			set
			{
				this.m_entries = value;
				this.HideEntries();
				this.ShowEntries(true);
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06002054 RID: 8276 RVA: 0x000A7BF8 File Offset: 0x000A5DF8
		// (set) Token: 0x06002055 RID: 8277 RVA: 0x000A7C00 File Offset: 0x000A5E00
		public int SelectedIndex
		{
			get
			{
				return this.m_selectedIndex;
			}
			set
			{
				this.m_selectedIndex = Mathf.Clamp(value, -1, this.m_entries.Length - 1);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06002056 RID: 8278 RVA: 0x000A7C1C File Offset: 0x000A5E1C
		// (remove) Token: 0x06002057 RID: 8279 RVA: 0x000A7C54 File Offset: 0x000A5E54
		public event Action<int> OnSelected;

		// Token: 0x06002058 RID: 8280 RVA: 0x000A7C8C File Offset: 0x000A5E8C
		public void Select(int p_selectedIndex)
		{
			int num = Mathf.Clamp(p_selectedIndex, -1, this.m_entries.Length - 1);
			bool flag = num != this.m_selectedIndex;
			this.m_selectedIndex = num;
			this.UpdateText();
			if (flag && this.OnSelected != null)
			{
				this.OnSelected(this.m_selectedIndex);
			}
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x000A7CE0 File Offset: 0x000A5EE0
		private void Start()
		{
			if (this.m_text != null)
			{
				this.UpdateText();
			}
			if (this.m_button != null)
			{
				this.m_button.onClick.AddListener(new UnityAction(this.OnClick));
			}
			else
			{
				Debug.LogError("uMyGUI_Dropdown: m_button must be set in the inspector!");
			}
			if (this.m_entriesRoot != null && this.m_entriesBG != null)
			{
				this.HideEntries();
				return;
			}
			Debug.LogError("uMyGUI_Dropdown: m_entriesRoot and m_entriesBG must be set in the inspector!");
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x000A7D64 File Offset: 0x000A5F64
		private void LateUpdate()
		{
			if (this.m_improveNavigationFocus)
			{
				EventSystem current = EventSystem.current;
				if (current != null && (current.currentSelectedGameObject == null || !current.currentSelectedGameObject.activeInHierarchy))
				{
					if (current.lastSelectedGameObject != null && current.lastSelectedGameObject.activeInHierarchy)
					{
						current.SetSelectedGameObject(current.lastSelectedGameObject);
						return;
					}
					if (this.m_entriesRoot != null)
					{
						if (this.m_entriesRoot.gameObject.activeSelf && this.m_entriesRoot.childCount > 0 && this.m_entriesRoot.GetChild(0).GetComponentInChildren<Button>() != null)
						{
							this.m_entriesRoot.GetChild(0).GetComponentInChildren<Button>().Select();
							return;
						}
						if (this.m_button != null)
						{
							this.m_button.Select();
						}
					}
				}
			}
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x000A7E4B File Offset: 0x000A604B
		private void OnClick()
		{
			if (this.m_entriesRoot != null)
			{
				if (this.m_entriesRoot.gameObject.activeSelf)
				{
					this.HideEntries();
					return;
				}
				this.ShowEntries(true);
			}
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000A7E7C File Offset: 0x000A607C
		private void ShowEntries(bool updatescroll = true)
		{
			if (this.m_entriesRoot != null && this.m_entriesBG != null && this.m_entryButton != null)
			{
				if (this.m_entries.Length == 0)
				{
					return;
				}
				this.m_entriesRoot.gameObject.SetActive(true);
				this.ClearEntries();
				float num = (this.GetHeight(this.m_entryButton) + (float)this.m_entrySpacing) * (float)this.m_entries.Length + (float)this.m_entrySpacing;
				this.m_entriesBG.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
				RectTransform component = this.m_entryButton.GetComponent<RectTransform>();
				this.SetText(this.m_entryButton, this.m_entries[0]);
				this.SetOnClick(this.m_entryButton, 0);
				this.m_entryButton.interactable = this.m_selectedIndex != 0;
				for (int i = 1; i < this.m_entries.Length; i++)
				{
					Button button = global::UnityEngine.Object.Instantiate<Button>(this.m_entryButton);
					button.interactable = i != this.m_selectedIndex;
					RectTransform component2 = button.GetComponent<RectTransform>();
					component2.SetParent(component.parent, true);
					component2.localScale = component.localScale;
					component2.offsetMin = component.offsetMin;
					component2.offsetMax = component.offsetMax;
					component2.localPosition = component.localPosition + Vector3.down * (float)i * (this.GetHeight(this.m_entryButton) + (float)this.m_entrySpacing);
					this.SetText(button, this.m_entries[i]);
					this.SetOnClick(button, i);
				}
				if (this.m_entriesScrollbar != null && updatescroll)
				{
					base.StartCoroutine(this.UpdateScrollBarVisibility());
				}
			}
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x000A802E File Offset: 0x000A622E
		private void HideEntries()
		{
			if (this.m_entriesRoot != null)
			{
				this.ClearEntries();
				this.m_entriesRoot.gameObject.SetActive(false);
			}
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x000A8058 File Offset: 0x000A6258
		private void ClearEntries()
		{
			if (this.m_entriesBG != null && this.m_entryButton != null)
			{
				for (int i = 0; i < this.m_entriesBG.childCount; i++)
				{
					if (this.m_entriesBG.GetChild(i) != this.m_entryButton.transform)
					{
						global::UnityEngine.Object.Destroy(this.m_entriesBG.GetChild(i).gameObject);
					}
				}
			}
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x000A80CC File Offset: 0x000A62CC
		private void UpdateText()
		{
			if (this.m_text != null)
			{
				bool flag = this.m_selectedIndex >= 0 && this.m_selectedIndex < this.m_entries.Length;
				this.m_text.text = this.m_staticText + (flag ? this.m_entries[this.m_selectedIndex] : this.m_nothingSelectedText);
			}
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x000A8134 File Offset: 0x000A6334
		private void SetOnClick(Button p_button, int p_selectedIndex)
		{
			p_button.onClick.RemoveAllListeners();
			p_button.onClick.AddListener(delegate
			{
				this.Select(p_selectedIndex);
			});
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x000A8178 File Offset: 0x000A6378
		private void SetText(Button p_button, string p_text)
		{
			TMP_Text componentInChildren = p_button.GetComponentInChildren<TMP_Text>();
			if (componentInChildren != null)
			{
				componentInChildren.text = p_text;
			}
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x000A819C File Offset: 0x000A639C
		private float GetHeight(Button p_button)
		{
			if (!(p_button != null))
			{
				return 0f;
			}
			return this.GetHeight(p_button.GetComponent<RectTransform>());
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x000A81BC File Offset: 0x000A63BC
		private float GetHeight(RectTransform p_rTransform)
		{
			if (!(p_rTransform != null))
			{
				return 0f;
			}
			return p_rTransform.rect.yMax - p_rTransform.rect.yMin;
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000A81F5 File Offset: 0x000A63F5
		private IEnumerator UpdateScrollBarVisibility()
		{
			yield return new WaitForEndOfFrame();
			if (this.m_entriesScrollbar != null)
			{
				this.m_entriesScrollbar.gameObject.SetActive(this.m_entriesScrollbar.size < 0.985f);
			}
			yield break;
		}

		// Token: 0x040018B8 RID: 6328
		[SerializeField]
		private Button m_button;

		// Token: 0x040018B9 RID: 6329
		[SerializeField]
		private TMP_Text m_text;

		// Token: 0x040018BA RID: 6330
		[SerializeField]
		private RectTransform m_entriesRoot;

		// Token: 0x040018BB RID: 6331
		[SerializeField]
		private RectTransform m_entriesBG;

		// Token: 0x040018BC RID: 6332
		[SerializeField]
		private Scrollbar m_entriesScrollbar;

		// Token: 0x040018BD RID: 6333
		[SerializeField]
		private Button m_entryButton;

		// Token: 0x040018BE RID: 6334
		[SerializeField]
		private int m_entrySpacing = 5;

		// Token: 0x040018BF RID: 6335
		[SerializeField]
		private string m_staticText = "";

		// Token: 0x040018C0 RID: 6336
		[SerializeField]
		private string m_nothingSelectedText = "";

		// Token: 0x040018C1 RID: 6337
		[SerializeField]
		protected bool m_improveNavigationFocus = true;

		// Token: 0x040018C2 RID: 6338
		[SerializeField]
		private string[] m_entries = new string[0];

		// Token: 0x040018C3 RID: 6339
		[SerializeField]
		private int m_selectedIndex = -1;
	}
}
