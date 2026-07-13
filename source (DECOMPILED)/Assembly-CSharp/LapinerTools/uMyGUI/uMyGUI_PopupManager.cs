using System;
using System.Collections.Generic;
using UnityEngine;

namespace LapinerTools.uMyGUI
{
	// Token: 0x02000521 RID: 1313
	public class uMyGUI_PopupManager : MonoBehaviour
	{
		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x000A8E90 File Offset: 0x000A7090
		public static uMyGUI_PopupManager Instance
		{
			get
			{
				if (uMyGUI_PopupManager.s_instance == null)
				{
					uMyGUI_PopupManager.s_instance = global::UnityEngine.Object.FindObjectOfType<uMyGUI_PopupManager>();
				}
				if (uMyGUI_PopupManager.s_instance == null)
				{
					uMyGUI_PopupManager.s_instance = new GameObject(typeof(uMyGUI_PopupManager).Name).AddComponent<uMyGUI_PopupManager>();
				}
				return uMyGUI_PopupManager.s_instance;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x000A8EE4 File Offset: 0x000A70E4
		public static bool IsInstanceSet
		{
			get
			{
				return uMyGUI_PopupManager.s_instance != null;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x000A8EF1 File Offset: 0x000A70F1
		// (set) Token: 0x0600209C RID: 8348 RVA: 0x000A8EF9 File Offset: 0x000A70F9
		public uMyGUI_Popup[] Popups
		{
			get
			{
				return this.m_popups;
			}
			set
			{
				this.m_popups = value;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x000A8F02 File Offset: 0x000A7102
		// (set) Token: 0x0600209E RID: 8350 RVA: 0x000A8F0A File Offset: 0x000A710A
		public string[] PopupNames
		{
			get
			{
				return this.m_popupNames;
			}
			set
			{
				this.m_popupNames = value;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x0600209F RID: 8351 RVA: 0x000A8F13 File Offset: 0x000A7113
		// (set) Token: 0x060020A0 RID: 8352 RVA: 0x000A8F1B File Offset: 0x000A711B
		public CanvasGroup[] DeactivatedElementsWhenPopupIsShown
		{
			get
			{
				return this.m_deactivatedElementsWhenPopupIsShown;
			}
			set
			{
				this.m_deactivatedElementsWhenPopupIsShown = value;
			}
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x000A8F24 File Offset: 0x000A7124
		public uMyGUI_Popup ShowPopup(string p_name)
		{
			int num = 0;
			while (num < this.m_popupNames.Length && num < this.m_popups.Length)
			{
				if (this.m_popupNames[num] == p_name)
				{
					return this.ShowPopup(num);
				}
				num++;
			}
			if (this.LoadPopupFromResources(p_name) != null)
			{
				return this.ShowPopup(p_name);
			}
			return null;
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x000A8F80 File Offset: 0x000A7180
		public uMyGUI_Popup HidePopup(string p_name)
		{
			int num = 0;
			while (num < this.m_popupNames.Length && num < this.m_popups.Length)
			{
				if (this.m_popupNames[num] == p_name)
				{
					return this.HidePopup(num);
				}
				num++;
			}
			return null;
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x000A8FC4 File Offset: 0x000A71C4
		public uMyGUI_Popup ShowPopup(int p_index)
		{
			if (p_index >= 0 && p_index < this.m_popups.Length)
			{
				this.m_popups[p_index].Show();
				return this.m_popups[p_index];
			}
			Debug.LogError(string.Concat(new string[]
			{
				"uMyGUI_PopupManager: ShowPopup: popup index '",
				p_index.ToString(),
				"' is out of bounds [0,",
				this.m_popups.Length.ToString(),
				"]!"
			}));
			return null;
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x000A903C File Offset: 0x000A723C
		public uMyGUI_Popup HidePopup(int p_index)
		{
			if (p_index >= 0 && p_index < this.m_popups.Length)
			{
				this.m_popups[p_index].Hide();
				return this.m_popups[p_index];
			}
			Debug.LogError(string.Concat(new string[]
			{
				"uMyGUI_PopupManager: HidePopup: popup index '",
				p_index.ToString(),
				"' is out of bounds [0,",
				this.m_popups.Length.ToString(),
				"]!"
			}));
			return null;
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060020A5 RID: 8357 RVA: 0x000A90B4 File Offset: 0x000A72B4
		public bool IsPopupShown
		{
			get
			{
				for (int i = 0; i < this.m_popups.Length; i++)
				{
					if (this.m_popups[i] != null && this.m_popups[i].IsShown)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x000A90F8 File Offset: 0x000A72F8
		public bool HasPopup(string p_name)
		{
			for (int i = 0; i < this.m_popupNames.Length; i++)
			{
				if (this.m_popupNames[i] == p_name)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x000A912C File Offset: 0x000A732C
		public bool AddPopup(uMyGUI_Popup p_popup, string p_name)
		{
			Canvas canvas = null;
			if (this.m_popups.Length != 0 && this.m_popups[0] != null && this.m_popups[0].transform.parent != null)
			{
				canvas = this.m_popups[0].transform.parent.GetComponentInParent<Canvas>();
			}
			if (canvas == null)
			{
				canvas = base.GetComponentInParent<Canvas>();
			}
			if (canvas == null)
			{
				canvas = global::UnityEngine.Object.FindObjectOfType<Canvas>();
			}
			if (canvas == null)
			{
				Debug.LogError("uMyGUI_PopupManager: AddPopup: there is no Canvas in this level!");
				return false;
			}
			uMyGUI_Popup[] popups = this.m_popups;
			string[] popupNames = this.m_popupNames;
			this.m_popups = new uMyGUI_Popup[this.m_popups.Length + 1];
			this.m_popupNames = new string[this.m_popupNames.Length + 1];
			Array.Copy(popups, this.m_popups, popups.Length);
			Array.Copy(popupNames, this.m_popupNames, popupNames.Length);
			this.m_popups[this.m_popups.Length - 1] = p_popup;
			this.m_popupNames[this.m_popups.Length - 1] = p_name;
			p_popup.transform.SetParent(canvas.transform, false);
			this.HidePopup(this.m_popups.Length - 1);
			return true;
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x000A9258 File Offset: 0x000A7458
		public bool RemovePopup(uMyGUI_Popup p_popup)
		{
			for (int i = 0; i < this.m_popups.Length; i++)
			{
				if (this.m_popups[i] == p_popup)
				{
					List<uMyGUI_Popup> list = new List<uMyGUI_Popup>(this.m_popups);
					list.RemoveAt(i);
					this.m_popups = list.ToArray();
					List<string> list2 = new List<string>(this.m_popupNames);
					list2.RemoveAt(i);
					this.m_popupNames = list2.ToArray();
					return true;
				}
			}
			return false;
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x000A92CC File Offset: 0x000A74CC
		private uMyGUI_Popup LoadPopupFromResources(string p_name)
		{
			uMyGUI_Popup uMyGUI_Popup = global::UnityEngine.Object.Instantiate<uMyGUI_Popup>(Resources.Load<uMyGUI_Popup>("popup_" + p_name + "_root"));
			if (uMyGUI_Popup != null && this.AddPopup(uMyGUI_Popup, p_name))
			{
				return uMyGUI_Popup;
			}
			return null;
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x000A930C File Offset: 0x000A750C
		private void Awake()
		{
			if (this.m_popups.Length != this.m_popupNames.Length)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"uMyGUI_PopupManager: m_popups and m_popupNames must have the same length (",
					this.m_popups.Length.ToString(),
					"!=",
					this.m_popupNames.Length.ToString(),
					")!"
				}));
			}
			for (int i = 0; i < this.m_popups.Length; i++)
			{
				this.HidePopup(i);
			}
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x000A9394 File Offset: 0x000A7594
		private void Update()
		{
			bool flag = !this.IsPopupShown;
			for (int i = 0; i < this.m_deactivatedElementsWhenPopupIsShown.Length; i++)
			{
				this.m_deactivatedElementsWhenPopupIsShown[i].interactable = flag;
			}
		}

		// Token: 0x040018E2 RID: 6370
		public const string POPUP_LOADING = "loading";

		// Token: 0x040018E3 RID: 6371
		public const string POPUP_TEXT = "text";

		// Token: 0x040018E4 RID: 6372
		public const string POPUP_DROPDOWN = "dropdown";

		// Token: 0x040018E5 RID: 6373
		public const string BTN_OK = "ok";

		// Token: 0x040018E6 RID: 6374
		public const string BTN_YES = "yes";

		// Token: 0x040018E7 RID: 6375
		public const string BTN_NO = "no";

		// Token: 0x040018E8 RID: 6376
		private static uMyGUI_PopupManager s_instance;

		// Token: 0x040018E9 RID: 6377
		[SerializeField]
		private uMyGUI_Popup[] m_popups = new uMyGUI_Popup[0];

		// Token: 0x040018EA RID: 6378
		[SerializeField]
		private string[] m_popupNames = new string[0];

		// Token: 0x040018EB RID: 6379
		[SerializeField]
		private CanvasGroup[] m_deactivatedElementsWhenPopupIsShown = new CanvasGroup[0];
	}
}
