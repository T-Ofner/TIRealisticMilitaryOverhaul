using System;
using PavonisInteractive.TerraInvicta;
using TMPro;
using UnityEngine;

namespace LapinerTools.uMyGUI
{
	// Token: 0x02000520 RID: 1312
	public class uMyGUI_PopupDropdown : uMyGUI_PopupText
	{
		// Token: 0x06002093 RID: 8339 RVA: 0x000A8DD8 File Offset: 0x000A6FD8
		private new void Start()
		{
			this.dropDownHeader.SetText(Loc.T("UI.StartScreen.Mods.UpdateMod"));
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x000A8DEF File Offset: 0x000A6FEF
		public override void Show()
		{
			base.Show();
			if (this.m_dropdown != null)
			{
				this.m_dropdown.Select(-1);
			}
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x000A8E11 File Offset: 0x000A7011
		public override void Hide()
		{
			base.Hide();
			if (this.m_dropdown != null && this.m_onSelected != null)
			{
				this.m_dropdown.OnSelected -= this.m_onSelected;
				this.m_onSelected = null;
			}
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x000A8E47 File Offset: 0x000A7047
		public virtual uMyGUI_PopupDropdown SetEntries(string[] p_entries)
		{
			if (this.m_dropdown != null)
			{
				this.m_dropdown.Entries = p_entries;
			}
			return this;
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x000A8E64 File Offset: 0x000A7064
		public virtual uMyGUI_PopupDropdown SetOnSelected(Action<int> p_onSelected)
		{
			if (this.m_dropdown != null)
			{
				this.m_onSelected = p_onSelected;
				this.m_dropdown.OnSelected += p_onSelected;
			}
			return this;
		}

		// Token: 0x040018DF RID: 6367
		[SerializeField]
		protected uMyGUI_Dropdown m_dropdown;

		// Token: 0x040018E0 RID: 6368
		protected Action<int> m_onSelected;

		// Token: 0x040018E1 RID: 6369
		public TMP_Text dropDownHeader;
	}
}
