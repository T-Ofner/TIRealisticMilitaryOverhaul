using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006E1 RID: 1761
	public static class BlinkerExtensions
	{
		// Token: 0x060028FD RID: 10493 RVA: 0x000DAC67 File Offset: 0x000D8E67
		public static void Blink(this Image image, float blinkingDuration, int blinkCount, Color blinkColor)
		{
			ImageBlinker.Blink(image, blinkingDuration, blinkCount, blinkColor);
		}
	}
}
