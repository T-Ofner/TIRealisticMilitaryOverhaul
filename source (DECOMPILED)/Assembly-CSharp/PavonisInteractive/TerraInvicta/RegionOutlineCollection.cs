using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200055A RID: 1370
	[Serializable]
	public class RegionOutlineCollection : ScriptableObject
	{
		// Token: 0x0600245A RID: 9306 RVA: 0x000C2BCE File Offset: 0x000C0DCE
		public RegionOutlineCollection()
		{
			this.regionOutlines = new List<TIRegionOutline>();
		}

		// Token: 0x04001B13 RID: 6931
		public string collectionName;

		// Token: 0x04001B14 RID: 6932
		public float width;

		// Token: 0x04001B15 RID: 6933
		public float height;

		// Token: 0x04001B16 RID: 6934
		public bool overrideQuality;

		// Token: 0x04001B17 RID: 6935
		public float quality;

		// Token: 0x04001B18 RID: 6936
		public List<TIRegionOutline> regionOutlines;
	}
}
