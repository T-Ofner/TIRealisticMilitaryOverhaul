using System;
using UnityEngine;
using UnityEngine.UI;

namespace ModelShark
{
	// Token: 0x020004A4 RID: 1188
	public class DynamicImage : MonoBehaviour
	{
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06001AAC RID: 6828 RVA: 0x000907C8 File Offset: 0x0008E9C8
		// (set) Token: 0x06001AAD RID: 6829 RVA: 0x000907D0 File Offset: 0x0008E9D0
		public string Name { get; set; }

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x000907D9 File Offset: 0x0008E9D9
		public Image PlaceholderImage
		{
			get
			{
				return base.GetComponent<Image>();
			}
		}

		// Token: 0x0400166E RID: 5742
		public string placeholderName;

		// Token: 0x0400166F RID: 5743
		[HideInInspector]
		public Image image;
	}
}
