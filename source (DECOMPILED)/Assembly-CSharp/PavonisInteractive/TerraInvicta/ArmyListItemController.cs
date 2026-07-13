using System;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000883 RID: 2179
	public class ArmyListItemController : MonoBehaviour
	{
		// Token: 0x0600515D RID: 20829 RVA: 0x0023AFBD File Offset: 0x002391BD
		public void ItemSelected()
		{
			if (this.army != null && this.army.exists)
			{
				SoundEffectController.PlaySelectSound(this.army);
				TIUtilities.GotoGameState(this.army, true, true, true, true, false, -1f);
			}
		}

		// Token: 0x0600515E RID: 20830 RVA: 0x0023AFFC File Offset: 0x002391FC
		public string GetArmyTooltip(TIArmyState army, string strengthStr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (army.faction != null)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ArmiesTab.Faction", new object[] { army.faction.displayNameWithColor }));
			}
			else
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ArmiesTab.NoFactionTooltip"));
			}
			if (army.deploymentType == DeploymentType.Naval)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ArmiesTab.NavyPresent"));
			}
			else
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ArmiesTab.NoNavy"));
			}
			stringBuilder.AppendLine(Loc.T("UI.Nation.ArmiesTab.Strength", new object[] { strengthStr }));
			if (army.huntingXenofauna)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Army.HuntingXenos"));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600515F RID: 20831 RVA: 0x0023B0C1 File Offset: 0x002392C1
		public void Initialize(TIArmyState army, NationInfoController controller)
		{
			this.RemoveListener();
			this.controller = controller;
			this.army = army;
			this.UpdateListItem();
		}

		// Token: 0x06005160 RID: 20832 RVA: 0x0023B0E0 File Offset: 0x002392E0
		private void OnEnable()
		{
			this.RemoveListener();
			if (this.army != null)
			{
				this.eventName = this.army.armyStatusUpdateEventName;
				GameControl.eventManager.AddListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnArmyStatusUpdate), this.eventName, this.army, true, false);
			}
		}

		// Token: 0x06005161 RID: 20833 RVA: 0x0023B138 File Offset: 0x00239338
		public void UpdateListItem()
		{
			if (!TIGameState.Valid(this.army) || this.army.currentRegion == null || this.army.homeRegion == null || this.army.destroyed || this.army.archived || this == null)
			{
				return;
			}
			this.armyName.SetText(this.army.displayName);
			string strengthStr = this.army.strength.ToPercent("P0");
			if (this.army.CanHeal())
			{
				this.armyStrength.SetText(TIUtilities.GreenLine(strengthStr));
			}
			else if (this.army.InBattleWithArmiesOrRegionDefenses())
			{
				this.armyStrength.SetText(TIUtilities.RedLine(strengthStr));
			}
			else
			{
				this.armyStrength.SetText(strengthStr);
			}
			TMP_Text tmp_Text = this.armyHomeRegion;
			TIRegionState homeRegion = this.army.homeRegion;
			tmp_Text.SetText(((homeRegion != null) ? homeRegion.displayName : null) ?? "ERROR");
			TIRegionState currentRegion = this.army.currentRegion;
			string text = ((currentRegion != null) ? currentRegion.displayName : null) ?? "ERROR";
			if (this.army.homeRegion != null)
			{
				if (this.army.currentRegion == this.army.homeRegion)
				{
					text = TIUtilities.GreenLine(text);
				}
				else if (this.army.currentNation == this.army.homeNation)
				{
					text = TIUtilities.BlueLine(text);
				}
				else if (this.army.currentNation.allies.Contains(this.army.homeNation))
				{
					text = TIUtilities.YellowLine(text);
				}
				else if (this.army.currentNation.wars.Contains(this.army.homeNation))
				{
					text = TIUtilities.RedLine(text);
				}
			}
			this.armyCurrentRegion.SetText(text);
			this.armyControllingFaction.sprite = this.army.GetForegroundIcon();
			this.armyControllingFactionBackground.sprite = this.army.GetIconBackgroundSprite;
			this.armyControllingFactionBackground.color = this.army.GetIconBackgroundResourceColor;
			this.armyTooltip.SetDelegate("BodyText", () => this.GetArmyTooltip(this.army, strengthStr));
			this.armyTechLevel.SetText(this.army.techLevel.ToString("N1"));
			this.armyDeploymentTypeImage.enabled = this.army.deploymentType == DeploymentType.Naval;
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
			this.armyTooltip.enabled = true;
			this.armyTechLevel.enabled = true;
			this.armyStrength.enabled = true;
			this.armyControllingFaction.enabled = true;
			this.armyControllingFactionBackground.enabled = true;
			this.armyStandingOrdersIcon.gameObject.SetActive(this.army.huntingXenofauna);
		}

		// Token: 0x06005162 RID: 20834 RVA: 0x0023B4A0 File Offset: 0x002396A0
		private void OnArmyStatusUpdate(ArmyStatusUpdate e)
		{
			if (this.controller.Visible())
			{
				this.UpdateListItem();
			}
		}

		// Token: 0x06005163 RID: 20835 RVA: 0x0023B4B5 File Offset: 0x002396B5
		public void RemoveListener()
		{
			if (this.eventName != string.Empty)
			{
				GameControl.eventManager.RemoveListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnArmyStatusUpdate), this.eventName);
			}
		}

		// Token: 0x06005164 RID: 20836 RVA: 0x0023B4E5 File Offset: 0x002396E5
		private void OnDisable()
		{
			this.RemoveListener();
		}

		// Token: 0x06005165 RID: 20837 RVA: 0x0023B4ED File Offset: 0x002396ED
		private void OnDestroy()
		{
			this.RemoveListener();
		}

		// Token: 0x040035ED RID: 13805
		private NationInfoController controller;

		// Token: 0x040035EE RID: 13806
		private TIArmyState army;

		// Token: 0x040035EF RID: 13807
		public Image armyControllingFaction;

		// Token: 0x040035F0 RID: 13808
		public Image armyControllingFactionBackground;

		// Token: 0x040035F1 RID: 13809
		public Image armyControllingFactionIcon;

		// Token: 0x040035F2 RID: 13810
		public TooltipTrigger armyTooltip;

		// Token: 0x040035F3 RID: 13811
		public TMP_Text armyName;

		// Token: 0x040035F4 RID: 13812
		public Image armyDeploymentTypeImage;

		// Token: 0x040035F5 RID: 13813
		public TMP_Text armyStrength;

		// Token: 0x040035F6 RID: 13814
		public TMP_Text armyHomeRegion;

		// Token: 0x040035F7 RID: 13815
		public TMP_Text armyCurrentRegion;

		// Token: 0x040035F8 RID: 13816
		public TMP_Text armyTechLevel;

		// Token: 0x040035F9 RID: 13817
		public Image armyStandingOrdersIcon;

		// Token: 0x040035FA RID: 13818
		private string eventName = string.Empty;
	}
}
