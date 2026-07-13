using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LapinerTools.uMyGUI
{
	// Token: 0x0200051F RID: 1311
	public class uMyGUI_PopupButtons : uMyGUI_Popup
	{
		// Token: 0x0600208A RID: 8330 RVA: 0x000A8A66 File Offset: 0x000A6C66
		public override void Show()
		{
			if (this.m_isClosing)
			{
				this.Hide();
				this.m_isCloseCanceled = true;
			}
			this.LoadLocalizedText();
			base.Show();
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x000A8A8C File Offset: 0x000A6C8C
		public override void Hide()
		{
			base.Hide();
			for (int i = 0; i < this.m_buttons.Length; i++)
			{
				if (this.m_buttons[i] != null)
				{
					this.m_buttons[i].gameObject.SetActive(false);
				}
			}
			this.m_onBtnClickCallbacks.Clear();
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x000A8AE0 File Offset: 0x000A6CE0
		public virtual uMyGUI_PopupButtons ShowButton(string p_buttonName)
		{
			return this.ShowButton(p_buttonName, null);
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x000A8AEC File Offset: 0x000A6CEC
		public virtual uMyGUI_PopupButtons ShowButton(string p_buttonName, Action p_callback)
		{
			for (int i = 0; i < this.m_buttons.Length; i++)
			{
				if (this.m_buttons[i] != null && this.m_buttonNames[i] == p_buttonName)
				{
					this.m_buttons[i].gameObject.SetActive(true);
					if (this.m_improveNavigationFocus)
					{
						Selectable componentInChildren = this.m_buttons[i].GetComponentInChildren<Selectable>();
						if (componentInChildren != null)
						{
							componentInChildren.Select();
						}
					}
					if (p_callback != null)
					{
						this.m_onBtnClickCallbacks.Add(p_buttonName, p_callback);
					}
					return this;
				}
			}
			Debug.LogError("uMyGUI_PopupButtons: ShowButton: could not find button with name '" + p_buttonName + "'!");
			return this;
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x000A8B8C File Offset: 0x000A6D8C
		public virtual void OnButtonClick(RectTransform p_btn)
		{
			this.m_isClosing = true;
			this.m_isCloseCanceled = false;
			int i = 0;
			while (i < this.m_buttons.Length)
			{
				if (this.m_buttons[i] == p_btn)
				{
					Action action;
					if (this.m_onBtnClickCallbacks.TryGetValue(this.m_buttonNames[i], out action))
					{
						action();
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			this.m_isClosing = false;
			if (!this.m_isCloseCanceled)
			{
				this.Hide();
			}
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x000A8C00 File Offset: 0x000A6E00
		protected override void Start()
		{
			base.Start();
			if (this.m_buttons.Length != this.m_buttonNames.Length)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"uMyGUI_PopupButtons: m_buttons and m_buttonNames must have the same length (",
					this.m_buttons.Length.ToString(),
					"!=",
					this.m_buttonNames.Length.ToString(),
					")!"
				}));
			}
			this.m_audioSources = base.GetComponentsInChildren<AudioSource>();
			for (int i = 0; i < this.m_audioSources.Length; i++)
			{
				this.m_audioSources[i].transform.parent = base.transform.parent;
				this.m_audioSources[i].name = base.name + "_" + this.m_audioSources[i].name;
			}
			this.LoadLocalizedText();
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x000A8CE0 File Offset: 0x000A6EE0
		protected void OnDestroy()
		{
			for (int i = 0; i < this.m_audioSources.Length; i++)
			{
				if (this.m_audioSources[i] != null)
				{
					global::UnityEngine.Object.Destroy(this.m_audioSources[i].gameObject);
				}
			}
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x000A8D24 File Offset: 0x000A6F24
		private void LoadLocalizedText()
		{
			if (this.noText != null)
			{
				this.noText.SetText(Loc.T("UI.StartScreen.Mods.No"));
			}
			if (this.yesText != null)
			{
				this.yesText.SetText(Loc.T("UI.StartScreen.Mods.Yes"));
			}
			if (this.okText != null)
			{
				this.okText.SetText(Loc.T("UI.StartScreen.Mods.Ok"));
			}
		}

		// Token: 0x040018D5 RID: 6357
		[SerializeField]
		protected RectTransform[] m_buttons = new RectTransform[0];

		// Token: 0x040018D6 RID: 6358
		[SerializeField]
		protected string[] m_buttonNames = new string[0];

		// Token: 0x040018D7 RID: 6359
		[SerializeField]
		protected bool m_improveNavigationFocus = true;

		// Token: 0x040018D8 RID: 6360
		protected Dictionary<string, Action> m_onBtnClickCallbacks = new Dictionary<string, Action>();

		// Token: 0x040018D9 RID: 6361
		protected AudioSource[] m_audioSources = new AudioSource[0];

		// Token: 0x040018DA RID: 6362
		protected bool m_isClosing;

		// Token: 0x040018DB RID: 6363
		protected bool m_isCloseCanceled;

		// Token: 0x040018DC RID: 6364
		public TMP_Text noText;

		// Token: 0x040018DD RID: 6365
		public TMP_Text yesText;

		// Token: 0x040018DE RID: 6366
		public TMP_Text okText;
	}
}
