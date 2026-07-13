using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LapinerTools.uMyGUI
{
	// Token: 0x02000522 RID: 1314
	public class uMyGUI_PopupText : uMyGUI_PopupButtons
	{
		// Token: 0x060020AD RID: 8365 RVA: 0x000A93F8 File Offset: 0x000A75F8
		public virtual uMyGUI_PopupText SetText(string p_headerText, string p_bodyText)
		{
			if (this.m_header != null)
			{
				this.m_header.text = p_headerText;
			}
			if (this.m_body != null)
			{
				this.m_body.text = p_bodyText;
			}
			return this;
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x000A942F File Offset: 0x000A762F
		public override void Show()
		{
			base.Show();
			this.m_isFirstFrameShown = true;
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x000A9440 File Offset: 0x000A7640
		public virtual void LateUpdate()
		{
			if (this.m_isFirstFrameShown)
			{
				this.m_isFirstFrameShown = false;
				if (this.m_useExplicitNavigation)
				{
					List<Button> list = new List<Button>();
					for (int i = 0; i < this.m_buttons.Length; i++)
					{
						if (this.m_buttons[i] != null && this.m_buttons[i].gameObject.activeSelf && this.m_buttons[i].GetComponentInChildren<Button>() != null)
						{
							list.Add(this.m_buttons[i].GetComponentInChildren<Button>());
						}
					}
					for (int j = 0; j < list.Count; j++)
					{
						Button button = list[j];
						Navigation navigation = button.navigation;
						navigation.mode = Navigation.Mode.Explicit;
						if (j > 0)
						{
							navigation.selectOnLeft = list[j - 1];
						}
						if (j < list.Count - 1)
						{
							navigation.selectOnRight = list[j + 1];
						}
						button.navigation = navigation;
					}
				}
			}
		}

		// Token: 0x040018EC RID: 6380
		[SerializeField]
		protected TMP_Text m_header;

		// Token: 0x040018ED RID: 6381
		[SerializeField]
		protected TMP_Text m_body;

		// Token: 0x040018EE RID: 6382
		[SerializeField]
		protected bool m_useExplicitNavigation;

		// Token: 0x040018EF RID: 6383
		protected bool m_isFirstFrameShown;
	}
}
