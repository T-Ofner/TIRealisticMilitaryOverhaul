using System;
using LapinerTools.Steam.Data;
using LapinerTools.uMyGUI;
using UnityEngine;

namespace LapinerTools.Steam.UI
{
	// Token: 0x0200052D RID: 1325
	public class SteamWorkshopPopupUpload : uMyGUI_Popup
	{
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x000AF426 File Offset: 0x000AD626
		public SteamWorkshopUIUpload UploadUI
		{
			get
			{
				return this.m_uploadUI;
			}
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x000AF42E File Offset: 0x000AD62E
		public SteamWorkshopPopupUpload()
		{
			this.DestroyOnHide = true;
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x000AF43D File Offset: 0x000AD63D
		protected override void Start()
		{
			base.Start();
			if (this.m_uploadUI != null)
			{
				this.m_uploadUI.OnFinishedUpload += delegate(WorkshopItemUpdateEventArgs p_args)
				{
					this.Hide();
				};
			}
		}

		// Token: 0x04001959 RID: 6489
		[SerializeField]
		protected SteamWorkshopUIUpload m_uploadUI;
	}
}
