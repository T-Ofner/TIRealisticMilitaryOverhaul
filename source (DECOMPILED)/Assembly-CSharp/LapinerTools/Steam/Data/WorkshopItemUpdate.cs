using System;
using System.Collections.Generic;
using System.IO;
using Steamworks;

namespace LapinerTools.Steam.Data
{
	// Token: 0x02000537 RID: 1335
	public class WorkshopItemUpdate
	{
		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x000B1491 File Offset: 0x000AF691
		// (set) Token: 0x0600221D RID: 8733 RVA: 0x000B1499 File Offset: 0x000AF699
		public string Name { get; set; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x0600221E RID: 8734 RVA: 0x000B14A2 File Offset: 0x000AF6A2
		// (set) Token: 0x0600221F RID: 8735 RVA: 0x000B14AA File Offset: 0x000AF6AA
		public string Description { get; set; }

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06002220 RID: 8736 RVA: 0x000B14B3 File Offset: 0x000AF6B3
		// (set) Token: 0x06002221 RID: 8737 RVA: 0x000B14BB File Offset: 0x000AF6BB
		public string IconPath { get; set; }

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06002222 RID: 8738 RVA: 0x000B14C4 File Offset: 0x000AF6C4
		// (set) Token: 0x06002223 RID: 8739 RVA: 0x000B14CC File Offset: 0x000AF6CC
		public string ContentPath { get; set; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06002224 RID: 8740 RVA: 0x000B14D5 File Offset: 0x000AF6D5
		// (set) Token: 0x06002225 RID: 8741 RVA: 0x000B14DD File Offset: 0x000AF6DD
		public string ChangeNote { get; set; }

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06002226 RID: 8742 RVA: 0x000B14E6 File Offset: 0x000AF6E6
		// (set) Token: 0x06002227 RID: 8743 RVA: 0x000B14EE File Offset: 0x000AF6EE
		public List<string> Tags { get; set; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06002228 RID: 8744 RVA: 0x000B14F7 File Offset: 0x000AF6F7
		// (set) Token: 0x06002229 RID: 8745 RVA: 0x000B14FF File Offset: 0x000AF6FF
		public WorkshopItemUpdate.SteamNativeData SteamNative { get; set; }

		// Token: 0x0600222A RID: 8746 RVA: 0x000B1508 File Offset: 0x000AF708
		public WorkshopItemUpdate()
		{
			this.SteamNative = new WorkshopItemUpdate.SteamNativeData();
			this.ChangeNote = "Initial version";
			this.Tags = new List<string>();
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x000B1534 File Offset: 0x000AF734
		public WorkshopItemUpdate(WorkshopItem p_existingItem)
		{
			if (p_existingItem.SteamNative != null)
			{
				this.Name = p_existingItem.Name;
				this.Description = p_existingItem.Description;
				this.ContentPath = p_existingItem.InstalledLocalFolder;
				this.SteamNative = new WorkshopItemUpdate.SteamNativeData(p_existingItem.SteamNative.m_nPublishedFileId);
				this.ChangeNote = "";
				this.Tags = new List<string>();
				if (!string.IsNullOrEmpty(this.ContentPath))
				{
					string text = Path.Combine(this.ContentPath, this.Name + ".png");
					if (File.Exists(text))
					{
						this.IconPath = text;
						return;
					}
				}
			}
			else
			{
				this.SteamNative = new WorkshopItemUpdate.SteamNativeData();
				this.ChangeNote = "Initial version";
				this.Tags = new List<string>();
			}
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x000B15FC File Offset: 0x000AF7FC
		public WorkshopItemUpdate(PublishedFileId_t p_existingPublishedFileId)
		{
			this.SteamNative = new WorkshopItemUpdate.SteamNativeData(p_existingPublishedFileId);
			this.ChangeNote = "";
			this.Tags = new List<string>();
		}

		// Token: 0x02000CA5 RID: 3237
		public class SteamNativeData
		{
			// Token: 0x1700117C RID: 4476
			// (get) Token: 0x06006D14 RID: 27924 RVA: 0x003000E9 File Offset: 0x002FE2E9
			// (set) Token: 0x06006D15 RID: 27925 RVA: 0x003000F1 File Offset: 0x002FE2F1
			public PublishedFileId_t m_nPublishedFileId { get; set; }

			// Token: 0x1700117D RID: 4477
			// (get) Token: 0x06006D16 RID: 27926 RVA: 0x003000FA File Offset: 0x002FE2FA
			// (set) Token: 0x06006D17 RID: 27927 RVA: 0x00300102 File Offset: 0x002FE302
			public UGCUpdateHandle_t m_uploadHandle { get; set; }

			// Token: 0x1700117E RID: 4478
			// (get) Token: 0x06006D18 RID: 27928 RVA: 0x0030010B File Offset: 0x002FE30B
			// (set) Token: 0x06006D19 RID: 27929 RVA: 0x00300113 File Offset: 0x002FE313
			public EItemUpdateStatus m_lastValidUpdateStatus { get; set; }

			// Token: 0x06006D1A RID: 27930 RVA: 0x0030011C File Offset: 0x002FE31C
			public SteamNativeData()
			{
				this.m_nPublishedFileId = PublishedFileId_t.Invalid;
				this.m_uploadHandle = UGCUpdateHandle_t.Invalid;
				this.m_lastValidUpdateStatus = EItemUpdateStatus.k_EItemUpdateStatusInvalid;
			}

			// Token: 0x06006D1B RID: 27931 RVA: 0x00300141 File Offset: 0x002FE341
			public SteamNativeData(PublishedFileId_t p_nPublishedFileId)
			{
				this.m_nPublishedFileId = p_nPublishedFileId;
				this.m_uploadHandle = UGCUpdateHandle_t.Invalid;
				this.m_lastValidUpdateStatus = EItemUpdateStatus.k_EItemUpdateStatusInvalid;
			}
		}
	}
}
