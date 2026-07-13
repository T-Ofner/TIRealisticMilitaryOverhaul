using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006E0 RID: 1760
	[RequireComponent(typeof(Image))]
	public class ImageBlinker : MonoBehaviour
	{
		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060028F8 RID: 10488 RVA: 0x000DAB30 File Offset: 0x000D8D30
		private Color EffectiveRestColor
		{
			get
			{
				Color color = Color.Lerp(this.restColor, this.blinkColor, 1f - this.restColor.a);
				color.a = this.restColor.a;
				return color;
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060028F9 RID: 10489 RVA: 0x000DAB73 File Offset: 0x000D8D73
		public Image Image
		{
			get
			{
				return base.GetComponent<Image>();
			}
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x000DAB7C File Offset: 0x000D8D7C
		public void Update()
		{
			this.secondsElapsed += Time.deltaTime;
			if (this.secondsElapsed >= this.blinkingDuration)
			{
				this.Image.color = this.restColor;
				global::UnityEngine.Object.Destroy(this);
				return;
			}
			float num = this.secondsElapsed / this.blinkingDuration * (float)this.blinkCount * 2f;
			float num2 = num - (float)((int)num);
			Color effectiveRestColor = this.EffectiveRestColor;
			Color effectiveRestColor2 = this.blinkColor;
			if ((int)num % 2 == 1)
			{
				effectiveRestColor = this.blinkColor;
				effectiveRestColor2 = this.EffectiveRestColor;
			}
			this.Image.color = Color.Lerp(effectiveRestColor, effectiveRestColor2, num2);
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x000DAC17 File Offset: 0x000D8E17
		public static void Blink(Image image, float blinkingDuration, int blinkCount, Color blinkColor)
		{
			if (image.HasComponent<ImageBlinker>())
			{
				return;
			}
			ImageBlinker imageBlinker = image.gameObject.AddComponent<ImageBlinker>();
			imageBlinker.blinkingDuration = blinkingDuration;
			imageBlinker.blinkCount = blinkCount;
			imageBlinker.restColor = image.color;
			imageBlinker.blinkColor = blinkColor;
		}

		// Token: 0x04001F17 RID: 7959
		private float secondsElapsed;

		// Token: 0x04001F18 RID: 7960
		private float blinkingDuration = 1f;

		// Token: 0x04001F19 RID: 7961
		private int blinkCount = 2;

		// Token: 0x04001F1A RID: 7962
		private Color restColor;

		// Token: 0x04001F1B RID: 7963
		private Color blinkColor;
	}
}
