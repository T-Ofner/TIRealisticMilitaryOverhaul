using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200071A RID: 1818
	public struct CouncilorIllustrationData
	{
		// Token: 0x06002D06 RID: 11526 RVA: 0x000F8170 File Offset: 0x000F6370
		public Vector3 GetIllustrationLocalPosition(Image image, Vector3 originalPositon)
		{
			float num = -image.rectTransform.sizeDelta.x * this.offset;
			Vector3 vector = new Vector3(num, 0f, 0f);
			return originalPositon + vector;
		}

		// Token: 0x0400213C RID: 8508
		public string illustrationPath;

		// Token: 0x0400213D RID: 8509
		public float offset;
	}
}
