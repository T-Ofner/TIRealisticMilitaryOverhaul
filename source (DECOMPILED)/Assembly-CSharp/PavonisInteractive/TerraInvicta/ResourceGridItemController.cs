using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000867 RID: 2151
	public class ResourceGridItemController : MonoBehaviour
	{
		// Token: 0x0600507E RID: 20606 RVA: 0x00232474 File Offset: 0x00230674
		public void UpdateListItem(string imagePath, string text)
		{
			if (imagePath != string.Empty)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(imagePath, this.resourceIcon);
				this.resourceIcon.enabled = true;
			}
			else
			{
				this.resourceIcon.enabled = false;
			}
			if (text != string.Empty)
			{
				this.resourceValue.gameObject.SetActive(true);
				this.resourceValue.SetText(text);
				return;
			}
			this.resourceValue.gameObject.SetActive(false);
		}

		// Token: 0x04003443 RID: 13379
		public Image resourceIcon;

		// Token: 0x04003444 RID: 13380
		public TMP_Text resourceValue;
	}
}
