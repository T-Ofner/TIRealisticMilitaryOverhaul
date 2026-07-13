using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000859 RID: 2137
	public class PipListItemController : MonoBehaviour
	{
		// Token: 0x06004F27 RID: 20263 RVA: 0x00222088 File Offset: 0x00220288
		public void SetPipStatus(bool filled, bool secondaryColor = false)
		{
			Color color = (secondaryColor ? this.filledSecondaryColor : this.filledColor);
			this.pipImage.color = (filled ? color : this.unfilledColor);
		}

		// Token: 0x04003277 RID: 12919
		public Image pipImage;

		// Token: 0x04003278 RID: 12920
		public Color unfilledColor = new Color(0.2627451f, 0.35686275f, 0.43137255f);

		// Token: 0x04003279 RID: 12921
		public Color filledColor = new Color(0.8f, 0.69803923f, 0.43137255f);

		// Token: 0x0400327A RID: 12922
		public Color filledSecondaryColor = new Color(0.8f, 0.69803923f, 0.43137255f);
	}
}
