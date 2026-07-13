using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008CC RID: 2252
	public class MoonsListItemController : MonoBehaviour
	{
		// Token: 0x06005622 RID: 22050 RVA: 0x002752B0 File Offset: 0x002734B0
		public void SetListItem(TISpaceBodyState bodyState)
		{
			this.moon = bodyState;
			this.moonName.SetText(bodyState.displayName);
			this.moonImage.sprite = this.moon.icon;
			if (bodyState.habSites.Length != 0)
			{
				this.moonDescription.SetText(bodyState.habSites[0].miningProfile.displayName);
				this.sitesText.SetText(Loc.T("UI.Space.Sites"), (float)bodyState.surfaceBases.Count, (float)bodyState.habSites.Length);
			}
			else
			{
				this.moonDescription.SetText(Loc.T("UI.Space.NoHabs"));
				this.sitesText.enabled = false;
			}
			this.tip.SetDelegate("BodyText", () => this.moon.SummaryTooltip(GameControl.control.activePlayer));
		}

		// Token: 0x06005623 RID: 22051 RVA: 0x0027537A File Offset: 0x0027357A
		public void OnMoonButtonPressed()
		{
			SoundEffectController.PlaySelectSound(this.moon);
			TIUtilities.GotoGameState(this.moon, true, true, true, true, false, -1f);
		}

		// Token: 0x04003D28 RID: 15656
		private TISpaceBodyState moon;

		// Token: 0x04003D29 RID: 15657
		public TMP_Text moonName;

		// Token: 0x04003D2A RID: 15658
		public Image moonImage;

		// Token: 0x04003D2B RID: 15659
		public TMP_Text moonDescription;

		// Token: 0x04003D2C RID: 15660
		public TMP_Text sitesText;

		// Token: 0x04003D2D RID: 15661
		public TooltipTrigger tip;
	}
}
