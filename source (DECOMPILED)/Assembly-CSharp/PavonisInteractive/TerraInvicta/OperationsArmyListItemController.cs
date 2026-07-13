using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008AA RID: 2218
	public class OperationsArmyListItemController : MonoBehaviour
	{
		// Token: 0x06005475 RID: 21621 RVA: 0x00265077 File Offset: 0x00263277
		public void ItemSelected()
		{
			if (this.army != null && this.army.exists)
			{
				SoundEffectController.PlaySelectSound(this.army);
				TIUtilities.GotoGameState(this.army, true, true, true, true, false, -1f);
			}
		}

		// Token: 0x06005476 RID: 21622 RVA: 0x002650B4 File Offset: 0x002632B4
		public void Initialize(TIArmyState army)
		{
			this.cachedArmyToggle = true;
			this.selectArmyToggle.interactable = true;
			this.army = army;
			this.UpdateListItem(null);
		}

		// Token: 0x06005477 RID: 21623 RVA: 0x002650D8 File Offset: 0x002632D8
		public void UpdateListItem(TIRegionState destination = null)
		{
			if (!TIGameState.Valid(this.army) || this.army.currentRegion == null || this.army.homeRegion == null || this.army.destroyed || this.army.archived || this == null)
			{
				return;
			}
			this.armyName.SetText(this.army.displayName);
			string text = this.army.strength.ToPercent("P0");
			if (this.army.CanHeal())
			{
				this.armyStrength.SetText(TIUtilities.GreenLine(text));
			}
			else if (this.army.InBattleWithArmiesOrRegionDefenses())
			{
				this.armyStrength.SetText(TIUtilities.RedLine(text));
			}
			else
			{
				this.armyStrength.SetText(text);
			}
			TMP_Text tmp_Text = this.armyHomeRegion;
			TIRegionState homeRegion = this.army.homeRegion;
			tmp_Text.SetText(((homeRegion != null) ? homeRegion.displayName : null) ?? "ERROR");
			TIRegionState currentRegion = this.army.currentRegion;
			string text2 = ((currentRegion != null) ? currentRegion.displayName : null) ?? "ERROR";
			if (this.army.homeRegion != null)
			{
				if (this.army.currentRegion == this.army.homeRegion)
				{
					text2 = TIUtilities.GreenLine(text2);
				}
				else if (this.army.currentNation == this.army.homeNation)
				{
					text2 = TIUtilities.BlueLine(text2);
				}
				else if (this.army.currentNation.allies.Contains(this.army.homeNation))
				{
					text2 = TIUtilities.YellowLine(text2);
				}
				else if (this.army.currentNation.wars.Contains(this.army.homeNation))
				{
					text2 = TIUtilities.RedLine(text2);
				}
			}
			this.armyCurrentRegion.SetText(text2);
			this.armyControllingFaction.sprite = this.army.GetForegroundIcon();
			this.armyControllingFactionBackground.sprite = this.army.GetIconBackgroundSprite;
			this.armyControllingFactionBackground.color = this.army.GetIconBackgroundResourceColor;
			this.armyTechLevel.SetText(this.army.techLevel.ToString("N1"));
			this.armyDeploymentTypeImage.enabled = this.army.deploymentType == DeploymentType.Naval;
			if (destination != null)
			{
				float num;
				this.army.GetJourney(this.army.currentRegion, destination, out num);
				if (num == float.PositiveInfinity)
				{
					this.cachedArmyToggle = this.selectArmyToggle.isOn;
					this.selectArmyToggle.SetIsOnWithoutNotify(false);
					this.selectArmyToggle.interactable = false;
				}
				else
				{
					this.selectArmyToggle.interactable = true;
					this.selectArmyToggle.isOn = this.cachedArmyToggle;
					this.armyTravelTime.SetText(num.ToString(TIUtilities.DecimalPlaces((double)num, 1, 0)));
				}
			}
			if (this.army.faction != null)
			{
				this.armyControllingFactionIcon.sprite = this.army.faction.factionIcon64UI;
				this.armyControllingFactionIcon.enabled = true;
			}
			else
			{
				this.armyControllingFactionIcon.enabled = false;
			}
			this.armyName.enabled = true;
			this.armyHomeRegion.enabled = true;
			this.armyCurrentRegion.enabled = true;
			this.armyTechLevel.enabled = true;
			this.armyStrength.enabled = true;
			this.armyControllingFaction.enabled = true;
			this.armyControllingFactionBackground.enabled = true;
			this.armyStandingOrdersIcon.gameObject.SetActive(this.army.huntingXenofauna);
		}

		// Token: 0x06005478 RID: 21624 RVA: 0x00265488 File Offset: 0x00263688
		public void OnUpdateArmyToggle()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.cachedArmyToggle = this.selectArmyToggle.isOn;
		}

		// Token: 0x04003A86 RID: 14982
		public TIArmyState army;

		// Token: 0x04003A87 RID: 14983
		public Image armyControllingFaction;

		// Token: 0x04003A88 RID: 14984
		public Image armyControllingFactionBackground;

		// Token: 0x04003A89 RID: 14985
		public Image armyControllingFactionIcon;

		// Token: 0x04003A8A RID: 14986
		public TMP_Text armyName;

		// Token: 0x04003A8B RID: 14987
		public Image armyDeploymentTypeImage;

		// Token: 0x04003A8C RID: 14988
		public TMP_Text armyStrength;

		// Token: 0x04003A8D RID: 14989
		public TMP_Text armyHomeRegion;

		// Token: 0x04003A8E RID: 14990
		public TMP_Text armyCurrentRegion;

		// Token: 0x04003A8F RID: 14991
		public TMP_Text armyTechLevel;

		// Token: 0x04003A90 RID: 14992
		public TMP_Text armyTravelTime;

		// Token: 0x04003A91 RID: 14993
		public Image armyStandingOrdersIcon;

		// Token: 0x04003A92 RID: 14994
		public Toggle selectArmyToggle;

		// Token: 0x04003A93 RID: 14995
		public Image validDestinationImageColor;

		// Token: 0x04003A94 RID: 14996
		private bool cachedArmyToggle = true;
	}
}
