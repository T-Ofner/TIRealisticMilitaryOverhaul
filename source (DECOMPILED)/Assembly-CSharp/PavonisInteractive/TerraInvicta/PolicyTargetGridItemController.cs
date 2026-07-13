using System;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008A1 RID: 2209
	public class PolicyTargetGridItemController : MonoBehaviour
	{
		// Token: 0x06005399 RID: 21401 RVA: 0x0025C0BD File Offset: 0x0025A2BD
		public void Init(NotificationScreenController controller)
		{
			this.controller = controller;
		}

		// Token: 0x0600539A RID: 21402 RVA: 0x0025C0C8 File Offset: 0x0025A2C8
		public void UpdateListItem(TIGameState target, TIPolicyOption policyOption, TIFactionState policyFaction, TINationState proposingNation)
		{
			this.heldTarget = target;
			TIPolicyOptionWithConfirm tipolicyOptionWithConfirm = policyOption as TIPolicyOptionWithConfirm;
			TINationState tinationState = target as TINationState;
			TIWarState tiwarState = target as TIWarState;
			StringBuilder stringBuilder;
			if (tiwarState != null)
			{
				tinationState = tiwarState.EnemyWarLeader(proposingNation, true);
				this.targetNationFlag.sprite = tinationState.flag;
				stringBuilder = new StringBuilder(Loc.T("WarOption.joinWarListItem", new object[] { tinationState.displayName, tiwarState.displayName }));
				this.secondaryIcon.gameObject.SetActive(false);
			}
			else
			{
				TIFederationState tifederationState = target as TIFederationState;
				if (tifederationState != null)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(tifederationState.flagResource, this.targetNationFlag);
					stringBuilder = new StringBuilder(tifederationState.displayName);
					this.secondaryIcon.gameObject.SetActive(false);
				}
				else
				{
					this.targetNationFlag.sprite = target.ref_nation.flag;
					stringBuilder = new StringBuilder(TIUtilities.GetStateDisplayName(target, policyFaction, false, false, false, false, true));
					if (target.isArmyState && target.ref_army.deploymentType == DeploymentType.Naval)
					{
						GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathNavalArmyIcon, this.secondaryIcon);
						this.secondaryIcon.gameObject.SetActive(true);
					}
					else if (target.isRegionState && proposingNation.hostileClaims.Contains(target.ref_region))
					{
						GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathUnrestIcon, this.secondaryIcon);
						this.secondaryIcon.gameObject.SetActive(true);
					}
					else if (policyOption.GetPolicyType() == PolicyType.UnificationOption && proposingNation.hostileClaims.Intersect<TIRegionState>(tinationState.regions).Any<TIRegionState>())
					{
						GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathUnrestIcon, this.secondaryIcon);
						this.secondaryIcon.gameObject.SetActive(true);
					}
					else if (policyOption.GetPolicyType() == PolicyType.WarOption && tinationState != null && tinationState.NumNuclearWeaponsDefendingMe() > 0)
					{
						GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathNukesIcon, this.secondaryIcon);
						this.secondaryIcon.gameObject.SetActive(true);
					}
					else
					{
						this.secondaryIcon.gameObject.SetActive(false);
					}
				}
			}
			if (tipolicyOptionWithConfirm != null)
			{
				float num = tipolicyOptionWithConfirm.AIAgreeChance(proposingNation, target);
				string text = num.ToPercent("P0");
				if ((double)num < 0.2)
				{
					text = TIUtilities.RedLine(text);
				}
				else if ((double)num > 0.8)
				{
					text = TIUtilities.GreenLine(text);
				}
				else
				{
					text = TIUtilities.CyanLine(text);
				}
				stringBuilder.Append(Loc.T("UI.Notifications.PolicySuccessChance", new object[] { text }));
			}
			this.targetName.SetText(stringBuilder);
			if (tinationState != null && tinationState.executiveFaction != null)
			{
				this.executiveFactionIcon.sprite = tinationState.executiveFaction.factionIcon64;
				this.executiveFactionIcon.enabled = true;
				return;
			}
			this.executiveFactionIcon.enabled = false;
		}

		// Token: 0x0600539B RID: 21403 RVA: 0x0025C3C0 File Offset: 0x0025A5C0
		public void OnClicked()
		{
			this.controller.PolicyTargetSelected(this.heldTarget);
		}

		// Token: 0x040039C6 RID: 14790
		private NotificationScreenController controller;

		// Token: 0x040039C7 RID: 14791
		public TMP_Text targetName;

		// Token: 0x040039C8 RID: 14792
		public Image targetNationFlag;

		// Token: 0x040039C9 RID: 14793
		private TIGameState heldTarget;

		// Token: 0x040039CA RID: 14794
		public Image executiveFactionIcon;

		// Token: 0x040039CB RID: 14795
		public Image secondaryIcon;
	}
}
