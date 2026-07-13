using System;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000882 RID: 2178
	public class AlliesGridItemController : MonoBehaviour
	{
		// Token: 0x06005159 RID: 20825 RVA: 0x0023AD95 File Offset: 0x00238F95
		public void ItemSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_RegionSelect", false, false);
			TIUtilities.GotoGameState(this.nation, true, true, true, true, false, -1f);
		}

		// Token: 0x0600515A RID: 20826 RVA: 0x0023ADB8 File Offset: 0x00238FB8
		public void UpdateGridItem(TINationState viewedNation, TINationState allyNationState)
		{
			this.nation = allyNationState;
			this.allyFlag.sprite = allyNationState.flag;
			if (allyNationState.inFederation)
			{
				this.federationFlag.enabled = true;
				this.federationFlagBorder.enabled = true;
				GameControl.assetLoader.LoadAssetForImageAssignment(allyNationState.federation.flagResource, this.federationFlag);
			}
			else
			{
				this.federationFlag.enabled = false;
				this.federationFlagBorder.enabled = false;
			}
			this.nukesImage.enabled = allyNationState.numNuclearWeapons > 0;
			this.armyImage.enabled = allyNationState.numStandardArmies > 0;
			this.allyTrigger.SetDelegate("BodyText", () => this.AllyTooltip(viewedNation, allyNationState));
		}

		// Token: 0x0600515B RID: 20827 RVA: 0x0023AEB0 File Offset: 0x002390B0
		public string AllyTooltip(TINationState nation, TINationState ally)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(ally.displayName);
			if (!nation.allies.Contains(ally))
			{
				stringBuilder.AppendLine(nation.CanAllyFeedback(ally));
			}
			else
			{
				stringBuilder.AppendLine(nation.CanEndAllianceFeedback(ally));
			}
			if (nation.federation == null && ally.federation == null)
			{
				stringBuilder.AppendLine(nation.CanFormFederationFeedback(ally));
			}
			if (nation.federation != null && ally.federation == null)
			{
				stringBuilder.AppendLine(ally.CanJoinFederationFeedback(nation.federation, ally));
			}
			if (nation.federation == null && ally.federation != null)
			{
				stringBuilder.AppendLine(nation.CanJoinFederationFeedback(ally.federation, nation));
			}
			if (ally.federation != null)
			{
				stringBuilder.AppendLine(ally.CanLeaveFederationFeedback());
			}
			stringBuilder.AppendLine(nation.CanUnifyFeedback(ally));
			return stringBuilder.ToString();
		}

		// Token: 0x040035E6 RID: 13798
		public Image allyFlag;

		// Token: 0x040035E7 RID: 13799
		public Image federationFlag;

		// Token: 0x040035E8 RID: 13800
		public Image federationFlagBorder;

		// Token: 0x040035E9 RID: 13801
		public TooltipTrigger allyTrigger;

		// Token: 0x040035EA RID: 13802
		public TINationState nation;

		// Token: 0x040035EB RID: 13803
		public Image armyImage;

		// Token: 0x040035EC RID: 13804
		public Image nukesImage;
	}
}
