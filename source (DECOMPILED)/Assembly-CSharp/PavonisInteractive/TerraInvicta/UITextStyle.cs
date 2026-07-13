using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008EF RID: 2287
	public class UITextStyle : MonoBehaviour
	{
		// Token: 0x0600577D RID: 22397 RVA: 0x00280B48 File Offset: 0x0027ED48
		private void OnValidate()
		{
		}

		// Token: 0x04003EE6 RID: 16102
		[Tooltip("Very Light Heading: Main UI panel headers\r\n\r\nStandard Heading: Less prominent headers and active buttons\r\n\r\nBody Text: Standard body text\r\n\r\nDimmed Text: ")]
		public UITextStyle.TextStyle textStyle = UITextStyle.TextStyle.BodyText;

		// Token: 0x04003EE7 RID: 16103
		public static readonly Color32[] UITextColors = new Color32[]
		{
			new Color32(207, 231, 232, byte.MaxValue),
			new Color32(175, 209, 224, byte.MaxValue),
			new Color32(155, 185, 199, byte.MaxValue),
			new Color32(108, 129, 139, byte.MaxValue)
		};

		// Token: 0x020011CB RID: 4555
		public enum TextStyle
		{
			// Token: 0x0400677C RID: 26492
			VeryLightHeading,
			// Token: 0x0400677D RID: 26493
			StandardHeading,
			// Token: 0x0400677E RID: 26494
			BodyText,
			// Token: 0x0400677F RID: 26495
			DimmedText
		}
	}
}
