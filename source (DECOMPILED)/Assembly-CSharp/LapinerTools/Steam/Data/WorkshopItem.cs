using System;
using Steamworks;

namespace LapinerTools.Steam.Data
{
	// Token: 0x02000533 RID: 1331
	public class WorkshopItem
	{
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060021D3 RID: 8659 RVA: 0x000B11BE File Offset: 0x000AF3BE
		// (set) Token: 0x060021D4 RID: 8660 RVA: 0x000B11C6 File Offset: 0x000AF3C6
		public string Name { get; set; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060021D5 RID: 8661 RVA: 0x000B11CF File Offset: 0x000AF3CF
		// (set) Token: 0x060021D6 RID: 8662 RVA: 0x000B11D7 File Offset: 0x000AF3D7
		public string SanitizedName { get; set; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060021D7 RID: 8663 RVA: 0x000B11E0 File Offset: 0x000AF3E0
		// (set) Token: 0x060021D8 RID: 8664 RVA: 0x000B11E8 File Offset: 0x000AF3E8
		public string Description { get; set; }

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060021D9 RID: 8665 RVA: 0x000B11F1 File Offset: 0x000AF3F1
		// (set) Token: 0x060021DA RID: 8666 RVA: 0x000B11F9 File Offset: 0x000AF3F9
		public string OwnerName { get; set; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060021DB RID: 8667 RVA: 0x000B1202 File Offset: 0x000AF402
		// (set) Token: 0x060021DC RID: 8668 RVA: 0x000B120A File Offset: 0x000AF40A
		public string PreviewImageURL { get; set; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060021DD RID: 8669 RVA: 0x000B1213 File Offset: 0x000AF413
		// (set) Token: 0x060021DE RID: 8670 RVA: 0x000B121B File Offset: 0x000AF41B
		public uint VotesUp { get; set; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060021DF RID: 8671 RVA: 0x000B1224 File Offset: 0x000AF424
		// (set) Token: 0x060021E0 RID: 8672 RVA: 0x000B122C File Offset: 0x000AF42C
		public uint VotesDown { get; set; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060021E1 RID: 8673 RVA: 0x000B1235 File Offset: 0x000AF435
		// (set) Token: 0x060021E2 RID: 8674 RVA: 0x000B123D File Offset: 0x000AF43D
		public ulong Subscriptions { get; set; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x000B1246 File Offset: 0x000AF446
		// (set) Token: 0x060021E4 RID: 8676 RVA: 0x000B124E File Offset: 0x000AF44E
		public ulong Favorites { get; set; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060021E5 RID: 8677 RVA: 0x000B1257 File Offset: 0x000AF457
		// (set) Token: 0x060021E6 RID: 8678 RVA: 0x000B125F File Offset: 0x000AF45F
		public bool IsSubscribed { get; set; }

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060021E7 RID: 8679 RVA: 0x000B1268 File Offset: 0x000AF468
		// (set) Token: 0x060021E8 RID: 8680 RVA: 0x000B1270 File Offset: 0x000AF470
		public bool IsFavorited { get; set; }

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060021E9 RID: 8681 RVA: 0x000B1279 File Offset: 0x000AF479
		// (set) Token: 0x060021EA RID: 8682 RVA: 0x000B1281 File Offset: 0x000AF481
		public bool IsVotedUp { get; set; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060021EB RID: 8683 RVA: 0x000B128A File Offset: 0x000AF48A
		// (set) Token: 0x060021EC RID: 8684 RVA: 0x000B1292 File Offset: 0x000AF492
		public bool IsVotedDown { get; set; }

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060021ED RID: 8685 RVA: 0x000B129B File Offset: 0x000AF49B
		// (set) Token: 0x060021EE RID: 8686 RVA: 0x000B12A3 File Offset: 0x000AF4A3
		public bool IsVoteSkipped { get; set; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060021EF RID: 8687 RVA: 0x000B12AC File Offset: 0x000AF4AC
		// (set) Token: 0x060021F0 RID: 8688 RVA: 0x000B12B4 File Offset: 0x000AF4B4
		public bool IsOwned { get; set; }

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060021F1 RID: 8689 RVA: 0x000B12BD File Offset: 0x000AF4BD
		// (set) Token: 0x060021F2 RID: 8690 RVA: 0x000B12C5 File Offset: 0x000AF4C5
		public bool IsInstalled { get; set; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060021F3 RID: 8691 RVA: 0x000B12CE File Offset: 0x000AF4CE
		// (set) Token: 0x060021F4 RID: 8692 RVA: 0x000B12D6 File Offset: 0x000AF4D6
		public bool IsDownloading { get; set; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060021F5 RID: 8693 RVA: 0x000B12DF File Offset: 0x000AF4DF
		// (set) Token: 0x060021F6 RID: 8694 RVA: 0x000B12E7 File Offset: 0x000AF4E7
		public bool IsUpdateNeeded { get; set; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060021F7 RID: 8695 RVA: 0x000B12F0 File Offset: 0x000AF4F0
		// (set) Token: 0x060021F8 RID: 8696 RVA: 0x000B12F8 File Offset: 0x000AF4F8
		public string InstalledLocalFolder { get; set; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060021F9 RID: 8697 RVA: 0x000B1301 File Offset: 0x000AF501
		// (set) Token: 0x060021FA RID: 8698 RVA: 0x000B1309 File Offset: 0x000AF509
		public ulong InstalledSizeOnDisk { get; set; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060021FB RID: 8699 RVA: 0x000B1312 File Offset: 0x000AF512
		// (set) Token: 0x060021FC RID: 8700 RVA: 0x000B131A File Offset: 0x000AF51A
		public DateTime InstalledTimestamp { get; set; }

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060021FD RID: 8701 RVA: 0x000B1323 File Offset: 0x000AF523
		// (set) Token: 0x060021FE RID: 8702 RVA: 0x000B132B File Offset: 0x000AF52B
		public WorkshopItem.SteamNativeData SteamNative { get; set; }

		// Token: 0x060021FF RID: 8703 RVA: 0x000B1334 File Offset: 0x000AF534
		public WorkshopItem()
		{
			this.SteamNative = new WorkshopItem.SteamNativeData();
		}

		// Token: 0x02000CA4 RID: 3236
		public class SteamNativeData
		{
			// Token: 0x17001179 RID: 4473
			// (get) Token: 0x06006D0C RID: 27916 RVA: 0x0030009F File Offset: 0x002FE29F
			// (set) Token: 0x06006D0D RID: 27917 RVA: 0x003000A7 File Offset: 0x002FE2A7
			public PublishedFileId_t m_nPublishedFileId { get; set; }

			// Token: 0x1700117A RID: 4474
			// (get) Token: 0x06006D0E RID: 27918 RVA: 0x003000B0 File Offset: 0x002FE2B0
			// (set) Token: 0x06006D0F RID: 27919 RVA: 0x003000B8 File Offset: 0x002FE2B8
			public SteamUGCDetails_t m_details { get; set; }

			// Token: 0x1700117B RID: 4475
			// (get) Token: 0x06006D10 RID: 27920 RVA: 0x003000C1 File Offset: 0x002FE2C1
			// (set) Token: 0x06006D11 RID: 27921 RVA: 0x003000C9 File Offset: 0x002FE2C9
			public EItemState m_itemState { get; set; }

			// Token: 0x06006D12 RID: 27922 RVA: 0x003000D2 File Offset: 0x002FE2D2
			public SteamNativeData()
			{
			}

			// Token: 0x06006D13 RID: 27923 RVA: 0x003000DA File Offset: 0x002FE2DA
			public SteamNativeData(PublishedFileId_t p_nPublishedFileId)
			{
				this.m_nPublishedFileId = p_nPublishedFileId;
			}
		}
	}
}
