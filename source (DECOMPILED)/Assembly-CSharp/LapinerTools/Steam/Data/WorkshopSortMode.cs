using System;
using Steamworks;
using UnityEngine;

namespace LapinerTools.Steam.Data
{
	// Token: 0x02000539 RID: 1337
	[Serializable]
	public class WorkshopSortMode
	{
		// Token: 0x06002231 RID: 8753 RVA: 0x000B1648 File Offset: 0x000AF848
		public WorkshopSortMode()
		{
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x000B1650 File Offset: 0x000AF850
		public WorkshopSortMode(EUGCQuery p_mode)
		{
			this.MODE = p_mode;
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x000B165F File Offset: 0x000AF85F
		public WorkshopSortMode(EWorkshopSource p_source)
		{
			this.SOURCE = p_source;
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x000B166E File Offset: 0x000AF86E
		public WorkshopSortMode(EUGCQuery p_mode, EWorkshopSource p_source)
		{
			this.MODE = p_mode;
			this.SOURCE = p_source;
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x000B1684 File Offset: 0x000AF884
		public override bool Equals(object p_other)
		{
			return p_other != null && p_other is WorkshopSortMode && p_other.GetHashCode() == this.GetHashCode();
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x000B16A4 File Offset: 0x000AF8A4
		public override int GetHashCode()
		{
			return ((int)(this.MODE + (int)((EWorkshopSource)100 * this.SOURCE))).GetHashCode();
		}

		// Token: 0x040019B5 RID: 6581
		[SerializeField]
		public EUGCQuery MODE;

		// Token: 0x040019B6 RID: 6582
		[SerializeField]
		public EWorkshopSource SOURCE;
	}
}
