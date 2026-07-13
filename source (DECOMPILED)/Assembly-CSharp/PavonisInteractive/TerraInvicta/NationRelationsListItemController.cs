using System;
using System.Collections.Generic;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000889 RID: 2185
	internal class NationRelationsListItemController : MonoBehaviour
	{
		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x0600525D RID: 21085 RVA: 0x00246C9D File Offset: 0x00244E9D
		private NationInfoController controller
		{
			get
			{
				return this.nationRelationsPaneController.controller;
			}
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x0600525E RID: 21086 RVA: 0x00246CAA File Offset: 0x00244EAA
		private Dictionary<TINationState, RelationChange> proposedRelationsChanges
		{
			get
			{
				return this.nationRelationsPaneController.controller.proposedRelationsChanges;
			}
		}

		// Token: 0x0600525F RID: 21087 RVA: 0x00246CBC File Offset: 0x00244EBC
		public void SetListItem(TINationState myNation, TINationState otherNation, NationRelationsPaneController nationRelationsPaneController)
		{
			this.myNation = myNation;
			this.otherNation = otherNation;
			this.nationRelationsPaneController = nationRelationsPaneController;
			this.nationFlag.sprite = otherNation.flag;
			this.nationName.SetText(otherNation.displayName);
			if (otherNation.numStandardArmies > 0)
			{
				this.numArmies.SetText(otherNation.numStandardArmies.ToString("N0"));
			}
			else
			{
				this.numArmies.SetText("-");
			}
			if (otherNation.numNavies > 0)
			{
				this.numNavies.SetText(otherNation.numNavies.ToString("N0"));
			}
			else
			{
				this.numNavies.SetText("-");
			}
			this.allyTip.SetDelegate("BodyText", () => this.AllyButtonTip(myNation, otherNation));
			this.normalizeTip.SetDelegate("BodyText", () => this.NormalizeButtonTip(myNation, otherNation));
			this.rivalTip.SetDelegate("BodyText", () => this.RivalryButtonTip(myNation, otherNation));
			this.UpdateListItem();
		}

		// Token: 0x06005260 RID: 21088 RVA: 0x00246E10 File Offset: 0x00245010
		public void UpdateListItem()
		{
			this.listenToggle = false;
			this.allyToggle.SetIsOnWithoutNotify(this.myNation.IsAlliedWith(this.otherNation, false));
			this.AllyToggleChange();
			this.allyCheckmark.color = Color.white;
			this.rivalToggle.SetIsOnWithoutNotify(this.myNation.IsEnemy(this.otherNation));
			this.RivalToggleChange();
			this.rivalCheckmark.color = Color.white;
			this.normalToggle.SetIsOnWithoutNotify(!this.allyToggle.isOn && !this.rivalToggle.isOn);
			this.NormalToggleChange();
			this.normalCheckmark.color = Color.white;
			this.warFlagImage.enabled = this.otherNation.wars.Count > 0;
			if (this.otherNation.wars.Contains(this.myNation))
			{
				this.warImage.sprite = this.myNation.flag;
				this.warImage.enabled = true;
			}
			else
			{
				this.warImage.enabled = false;
			}
			this.allyToggle.interactable = this.myNation.CanAlly(this.otherNation, false);
			if (this.allyToggle.interactable)
			{
				this.allyChance.SetText(StratPolicyResponseSelector.ChanceFormAlliance(this.myNation, this.otherNation).ToPercent("P0"));
			}
			else
			{
				this.allyChance.SetText(string.Empty);
			}
			this.normalToggle.interactable = this.myNation.CanNormalize(this.otherNation);
			if (this.normalToggle.interactable && this.myNation.rivals.Contains(this.otherNation))
			{
				this.endRivalryChance.SetText(StratPolicyResponseSelector.ChanceEndRivalry(this.myNation, this.otherNation).ToPercent("P0"));
			}
			else
			{
				this.endRivalryChance.SetText(string.Empty);
			}
			this.rivalToggle.interactable = this.myNation.CanRival(this.otherNation);
			if (this.proposedRelationsChanges.ContainsKey(this.otherNation))
			{
				switch (this.proposedRelationsChanges[this.otherNation])
				{
				case RelationChange.NormalToAlly:
					this.proposeAllianceArrow.enabled = true;
					this.allyToggle.SetIsOnWithoutNotify(true);
					this.AllyToggleChange();
					this.allyCheckmark.color = Color.green;
					this.endAllianceArrow.enabled = false;
					this.proposeEndRivalryArrow.enabled = false;
					this.initiateRivalryArrow.enabled = false;
					break;
				case RelationChange.AllyToNormal:
					this.endAllianceArrow.enabled = true;
					this.normalToggle.SetIsOnWithoutNotify(true);
					this.NormalToggleChange();
					this.normalCheckmark.color = Color.red;
					this.proposeAllianceArrow.enabled = false;
					this.proposeEndRivalryArrow.enabled = false;
					this.initiateRivalryArrow.enabled = false;
					break;
				case RelationChange.RivalToNormal:
					this.proposeEndRivalryArrow.enabled = true;
					this.normalToggle.SetIsOnWithoutNotify(true);
					this.NormalToggleChange();
					this.normalCheckmark.color = Color.green;
					this.proposeAllianceArrow.enabled = false;
					this.endAllianceArrow.enabled = false;
					this.initiateRivalryArrow.enabled = false;
					break;
				case RelationChange.NormalToRival:
					this.initiateRivalryArrow.enabled = true;
					this.rivalToggle.SetIsOnWithoutNotify(true);
					this.RivalToggleChange();
					this.rivalCheckmark.color = Color.red;
					this.proposeAllianceArrow.enabled = false;
					this.endAllianceArrow.enabled = false;
					this.proposeEndRivalryArrow.enabled = false;
					break;
				}
			}
			else
			{
				this.proposeAllianceArrow.enabled = false;
				this.endAllianceArrow.enabled = false;
				this.proposeEndRivalryArrow.enabled = false;
				this.initiateRivalryArrow.enabled = false;
			}
			this.controller.UpdateRelationsPanel();
			this.listenToggle = true;
			if (this.myNation.improveRelationsCooldowns.ContainsKey(this.otherNation) && this.myNation.improveRelationsCooldowns[this.otherNation] > TITimeState.Now())
			{
				this.notesText.SetText(this.myNation.improveRelationsCooldowns[this.otherNation].ToCustomDateString());
				return;
			}
			this.notesText.SetText(string.Empty);
		}

		// Token: 0x06005261 RID: 21089 RVA: 0x00247276 File Offset: 0x00245476
		public void OnAllyToggle()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.AllyToggleChange();
		}

		// Token: 0x06005262 RID: 21090 RVA: 0x0024728C File Offset: 0x0024548C
		public void AllyToggleChange()
		{
			if (this.listenToggle)
			{
				if (this.proposedRelationsChanges.ContainsKey(this.otherNation))
				{
					int num = (int)this.proposedRelationsChanges[this.otherNation];
					this.controller.RemoveProposedRelationshipChange(this.otherNation);
					if (num != 1)
					{
						this.controller.AddProposedRelationshipChange(this.otherNation, RelationChange.NormalToAlly);
					}
				}
				else
				{
					this.controller.AddProposedRelationshipChange(this.otherNation, RelationChange.NormalToAlly);
				}
				this.UpdateListItem();
			}
		}

		// Token: 0x06005263 RID: 21091 RVA: 0x00247305 File Offset: 0x00245505
		public void OnNormalToggle()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.NormalToggleChange();
		}

		// Token: 0x06005264 RID: 21092 RVA: 0x0024731C File Offset: 0x0024551C
		public void NormalToggleChange()
		{
			if (this.listenToggle)
			{
				if (this.proposedRelationsChanges.ContainsKey(this.otherNation))
				{
					this.controller.RemoveProposedRelationshipChange(this.otherNation);
				}
				else if (this.myNation.rivals.Contains(this.otherNation))
				{
					this.controller.AddProposedRelationshipChange(this.otherNation, RelationChange.RivalToNormal);
				}
				else
				{
					this.controller.AddProposedRelationshipChange(this.otherNation, RelationChange.AllyToNormal);
				}
				this.UpdateListItem();
			}
		}

		// Token: 0x06005265 RID: 21093 RVA: 0x0024739B File Offset: 0x0024559B
		public void OnRivalToggle()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.RivalToggleChange();
		}

		// Token: 0x06005266 RID: 21094 RVA: 0x002473B0 File Offset: 0x002455B0
		public void RivalToggleChange()
		{
			if (this.listenToggle)
			{
				if (this.proposedRelationsChanges.ContainsKey(this.otherNation))
				{
					int num = (int)this.proposedRelationsChanges[this.otherNation];
					this.controller.RemoveProposedRelationshipChange(this.otherNation);
					if (num != 4)
					{
						this.controller.AddProposedRelationshipChange(this.otherNation, RelationChange.NormalToRival);
					}
				}
				else
				{
					this.controller.AddProposedRelationshipChange(this.otherNation, RelationChange.NormalToRival);
				}
				this.UpdateListItem();
			}
		}

		// Token: 0x06005267 RID: 21095 RVA: 0x0024742C File Offset: 0x0024562C
		public string AllyButtonTip(TINationState nation, TINationState otherNation)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!nation.allies.Contains(otherNation))
			{
				stringBuilder.AppendLine(Loc.T("ProposeAllianceOption.description")).AppendLine();
				stringBuilder.AppendLine(nation.CanAllyFeedback(otherNation));
			}
			else
			{
				stringBuilder.AppendLine(nation.CanEndAllianceFeedback(otherNation));
			}
			if (nation.federation == null && otherNation.federation == null)
			{
				stringBuilder.AppendLine(nation.CanFormFederationFeedback(otherNation));
			}
			if (nation.federation != null && otherNation.federation == null)
			{
				stringBuilder.AppendLine(otherNation.CanJoinFederationFeedback(nation.federation, otherNation));
			}
			if (nation.federation == null && otherNation.federation != null)
			{
				stringBuilder.AppendLine(nation.CanJoinFederationFeedback(otherNation.federation, nation));
			}
			if (otherNation.federation != null && otherNation.federation == nation.federation)
			{
				stringBuilder.AppendLine(otherNation.CanLeaveFederationFeedback());
			}
			stringBuilder.AppendLine(nation.CanUnifyFeedback(otherNation));
			return stringBuilder.ToString();
		}

		// Token: 0x06005268 RID: 21096 RVA: 0x00247550 File Offset: 0x00245750
		public string NormalizeButtonTip(TINationState nation, TINationState otherNation)
		{
			if (nation.allies.Contains(otherNation))
			{
				return new StringBuilder(Loc.T("EndAllianceOption.description")).AppendLine().AppendLine(nation.CanEndAllianceFeedback(otherNation)).ToString();
			}
			if (nation.enemies.Contains(otherNation))
			{
				return new StringBuilder(Loc.T("EndRivalryOption.description")).AppendLine().AppendLine(nation.CanEndRivalryFeedback(otherNation)).ToString();
			}
			return new StringBuilder().AppendLine(nation.CanAllyFeedback(otherNation)).AppendLine().AppendLine(nation.CanRivalFeedback(otherNation))
				.ToString();
		}

		// Token: 0x06005269 RID: 21097 RVA: 0x002475EC File Offset: 0x002457EC
		public string RivalryButtonTip(TINationState nation, TINationState otherNation)
		{
			if (!nation.enemies.Contains(otherNation))
			{
				return new StringBuilder(Loc.T("InitiateRivalryOption.description")).AppendLine().AppendLine(nation.CanRivalFeedback(otherNation)).ToString();
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(nation.CanEndRivalryFeedback(otherNation));
			stringBuilder.AppendLine(nation.CanAttackFeedback(otherNation));
			stringBuilder.AppendLine(otherNation.CanAttackFeedback(nation));
			return stringBuilder.ToString();
		}

		// Token: 0x04003737 RID: 14135
		public Image nationFlag;

		// Token: 0x04003738 RID: 14136
		public TMP_Text nationName;

		// Token: 0x04003739 RID: 14137
		public Toggle allyToggle;

		// Token: 0x0400373A RID: 14138
		public Toggle normalToggle;

		// Token: 0x0400373B RID: 14139
		public Toggle rivalToggle;

		// Token: 0x0400373C RID: 14140
		public TooltipTrigger allyTip;

		// Token: 0x0400373D RID: 14141
		public TooltipTrigger normalizeTip;

		// Token: 0x0400373E RID: 14142
		public TooltipTrigger rivalTip;

		// Token: 0x0400373F RID: 14143
		public Image allyCheckmark;

		// Token: 0x04003740 RID: 14144
		public Image normalCheckmark;

		// Token: 0x04003741 RID: 14145
		public Image rivalCheckmark;

		// Token: 0x04003742 RID: 14146
		public Image warImage;

		// Token: 0x04003743 RID: 14147
		public Image warFlagImage;

		// Token: 0x04003744 RID: 14148
		public TMP_Text numArmies;

		// Token: 0x04003745 RID: 14149
		public TMP_Text numNavies;

		// Token: 0x04003746 RID: 14150
		public TMP_Text notesText;

		// Token: 0x04003747 RID: 14151
		private bool listenToggle;

		// Token: 0x04003748 RID: 14152
		public TINationState myNation;

		// Token: 0x04003749 RID: 14153
		public TINationState otherNation;

		// Token: 0x0400374A RID: 14154
		public TMP_Text allyChance;

		// Token: 0x0400374B RID: 14155
		public TMP_Text endRivalryChance;

		// Token: 0x0400374C RID: 14156
		public Image proposeAllianceArrow;

		// Token: 0x0400374D RID: 14157
		public Image endAllianceArrow;

		// Token: 0x0400374E RID: 14158
		public Image proposeEndRivalryArrow;

		// Token: 0x0400374F RID: 14159
		public Image initiateRivalryArrow;

		// Token: 0x04003750 RID: 14160
		private NationRelationsPaneController nationRelationsPaneController;
	}
}
