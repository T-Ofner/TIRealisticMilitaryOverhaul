using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000890 RID: 2192
	public class WarGridItemController : MonoBehaviour
	{
		// Token: 0x06005293 RID: 21139 RVA: 0x0024951A File Offset: 0x0024771A
		public void ItemSelected()
		{
			if (this.nation.extant)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_RegionSelect", false, false);
				TIUtilities.GotoGameState(this.nation, true, true, true, true, false, -1f);
			}
		}

		// Token: 0x06005294 RID: 21140 RVA: 0x0024954C File Offset: 0x0024774C
		public void UpdateGridItem(TINationState viewNation, TINationState warNationState)
		{
			this.nation = warNationState;
			this.warFlag.sprite = warNationState.flag;
			this.warGridTrigger.SetDelegate("BodyText", () => this.WarTooltip(viewNation, warNationState));
			this.nukesImage.enabled = warNationState.numNuclearWeapons > 0;
			this.armyImage.enabled = warNationState.numStandardArmies > 0;
		}

		// Token: 0x06005295 RID: 21141 RVA: 0x002495E4 File Offset: 0x002477E4
		private string WarTooltip(TINationState viewNation, TINationState warEnemy)
		{
			return warEnemy.displayName;
		}

		// Token: 0x04003788 RID: 14216
		public Image warFlag;

		// Token: 0x04003789 RID: 14217
		public TooltipTrigger warGridTrigger;

		// Token: 0x0400378A RID: 14218
		public TINationState nation;

		// Token: 0x0400378B RID: 14219
		public Image armyImage;

		// Token: 0x0400378C RID: 14220
		public Image nukesImage;
	}
}
