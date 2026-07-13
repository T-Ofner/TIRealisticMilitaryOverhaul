using System;
using LapinerTools.uMyGUI;
using UnityEngine;

namespace LapinerTools.Steam.UI
{
	// Token: 0x0200052C RID: 1324
	public class SteamWorkshopPopupBrowse : uMyGUI_Popup
	{
		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x0600216F RID: 8559 RVA: 0x000AF40F File Offset: 0x000AD60F
		public SteamWorkshopUIBrowse BrowseUI
		{
			get
			{
				return this.m_browseUI;
			}
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x000AF417 File Offset: 0x000AD617
		public SteamWorkshopPopupBrowse()
		{
			this.DestroyOnHide = true;
		}

		// Token: 0x04001958 RID: 6488
		[SerializeField]
		protected SteamWorkshopUIBrowse m_browseUI;
	}
}
