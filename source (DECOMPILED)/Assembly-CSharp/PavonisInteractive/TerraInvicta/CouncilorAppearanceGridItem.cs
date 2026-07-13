using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000829 RID: 2089
	public class CouncilorAppearanceGridItem : MonoBehaviour
	{
		// Token: 0x06004B92 RID: 19346 RVA: 0x001FB110 File Offset: 0x001F9310
		public void SetListItem(CouncilGridController controller, TICouncilorAppearanceTemplate template, bool old)
		{
			this.controller = controller;
			this.template = template;
			this.old = old;
			string text = (old ? template.portraitOld : template.portraitYoung);
			if (text == string.Empty)
			{
				Log.Info(template.dataName, Array.Empty<object>());
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(text, this.councilorImage);
		}

		// Token: 0x06004B93 RID: 19347 RVA: 0x001FB172 File Offset: 0x001F9372
		public void OnCouncilorImageSelected()
		{
			this.controller.OnNewAppearanceSelected(this.template);
		}

		// Token: 0x04002CE9 RID: 11497
		private CouncilGridController controller;

		// Token: 0x04002CEA RID: 11498
		[HideInInspector]
		public TICouncilorAppearanceTemplate template;

		// Token: 0x04002CEB RID: 11499
		[HideInInspector]
		public bool old;

		// Token: 0x04002CEC RID: 11500
		public Image councilorImage;
	}
}
