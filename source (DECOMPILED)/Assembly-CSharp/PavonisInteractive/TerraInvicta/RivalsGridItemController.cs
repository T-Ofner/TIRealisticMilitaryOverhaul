using System;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200088F RID: 2191
	public class RivalsGridItemController : MonoBehaviour
	{
		// Token: 0x0600528F RID: 21135 RVA: 0x00249350 File Offset: 0x00247550
		public void ItemSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_RegionSelect", false, false);
			TIUtilities.GotoGameState(this.nation, true, true, true, true, false, -1f);
		}

		// Token: 0x06005290 RID: 21136 RVA: 0x00249374 File Offset: 0x00247574
		public void UpdateGridItem(TINationState viewedNation, TINationState rivalNationState)
		{
			this.nation = rivalNationState;
			this.rivalFlag.sprite = rivalNationState.flag;
			if (rivalNationState.federation != null)
			{
				this.federationFlag.enabled = true;
				this.federationFlagBorder.enabled = true;
				GameControl.assetLoader.LoadAssetForImageAssignment(rivalNationState.federation.flagResource, this.federationFlag);
			}
			else if (rivalNationState.breakawayParent == viewedNation || viewedNation.breakawayParent == rivalNationState)
			{
				this.federationFlag.enabled = true;
				this.federationFlagBorder.enabled = true;
				GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathUnrestIcon, this.federationFlag);
			}
			else
			{
				this.federationFlag.enabled = false;
				this.federationFlagBorder.enabled = false;
			}
			this.nukesImage.enabled = rivalNationState.numNuclearWeapons > 0;
			this.armyImage.enabled = rivalNationState.numStandardArmies > 0;
			this.rivalTTTrigger.SetDelegate("BodyText", () => this.RivalTooltip(viewedNation, rivalNationState));
		}

		// Token: 0x06005291 RID: 21137 RVA: 0x002494D5 File Offset: 0x002476D5
		public string RivalTooltip(TINationState nation, TINationState rival)
		{
			StringBuilder stringBuilder = new StringBuilder(rival.displayName).AppendLine();
			stringBuilder.AppendLine(nation.CanAttackFeedback(rival)).AppendLine(rival.CanAttackFeedback(nation)).AppendLine(nation.CanEndRivalryFeedback(rival));
			return stringBuilder.ToString();
		}

		// Token: 0x04003781 RID: 14209
		public Image rivalFlag;

		// Token: 0x04003782 RID: 14210
		public Image federationFlag;

		// Token: 0x04003783 RID: 14211
		public Image federationFlagBorder;

		// Token: 0x04003784 RID: 14212
		public TooltipTrigger rivalTTTrigger;

		// Token: 0x04003785 RID: 14213
		public TINationState nation;

		// Token: 0x04003786 RID: 14214
		public Image armyImage;

		// Token: 0x04003787 RID: 14215
		public Image nukesImage;
	}
}
