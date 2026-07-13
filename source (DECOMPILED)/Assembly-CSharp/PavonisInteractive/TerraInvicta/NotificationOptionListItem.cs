using System;
using System.Text;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008F7 RID: 2295
	public class NotificationOptionListItem : MonoBehaviour
	{
		// Token: 0x060057BC RID: 22460 RVA: 0x002825A0 File Offset: 0x002807A0
		public void UpdateListItem(NotificationOptionListItem_Data data)
		{
			this.headerCategoryKey = data.categoryHeader;
			this.headerObject.SetActive(data.isCollapsibleHeader);
			this.headerText.SetText(Loc.T(new StringBuilder("UI.NotificationOption.Category.").Append(this.headerCategoryKey).ToString()));
			this.controller = data.controller;
			bool flag = false;
			if (data.isCollapsibleHeader)
			{
				TIUtilities.UpdateButtonSpritesPlusMinus(this.toggleHeaderButton, !this.controller.categoriesOpened[this.headerCategoryKey], false);
			}
			else
			{
				flag = GameControl.control.activePlayer.notificationOverrides.ContainsKey(data.notificationTemplate.dataName);
			}
			this.UpdateListItem(data.notificationTemplate, flag ? GameControl.control.activePlayer.notificationOverrides[data.notificationTemplate.dataName] : null);
		}

		// Token: 0x060057BD RID: 22461 RVA: 0x00282684 File Offset: 0x00280884
		public void UpdateListItem(TINotificationTemplate notificationTemplate, TINotificationTemplateOverride notificationOverride = null)
		{
			if (notificationTemplate == null)
			{
				return;
			}
			this.template = notificationTemplate;
			this.notificationName.SetText(notificationTemplate.displayName);
			this.alertBehaviorToggle.interactable = this.template.allowAlertChanges;
			this.summaryFeedBehaviorToggle.interactable = this.template.summaryAudience.category > SummaryCategory.None;
			if (notificationOverride == null)
			{
				this.alertBehaviorToggle.SetIsOnWithoutNotify(this.template.alertAudience == NotificationAudience.RelevantFactions || this.template.alertAudience == NotificationAudience.PrimaryFactions);
				this.newsFeedBehaviorToggle.SetIsOnWithoutNotify(this.template.newsFeedAudience == NotificationAudience.RelevantFactions || this.template.newsFeedAudience == NotificationAudience.PrimaryFactions);
				this.timerFeedBehaviorToggle.SetIsOnWithoutNotify(this.template.timerAudience == NotificationAudience.RelevantFactions || this.template.timerAudience == NotificationAudience.PrimaryFactions);
				this.summaryFeedBehaviorToggle.SetIsOnWithoutNotify(this.template.summaryAudience.audience == NotificationAudience.RelevantFactions || this.template.summaryAudience.audience == NotificationAudience.PrimaryFactions);
				return;
			}
			this.alertBehaviorToggle.SetIsOnWithoutNotify(this.ShowCheckmark(notificationOverride, 0));
			this.timerFeedBehaviorToggle.SetIsOnWithoutNotify(this.ShowCheckmark(notificationOverride, 1));
			this.newsFeedBehaviorToggle.SetIsOnWithoutNotify(this.ShowCheckmark(notificationOverride, 2));
			this.summaryFeedBehaviorToggle.SetIsOnWithoutNotify(this.ShowCheckmark(notificationOverride, 3));
		}

		// Token: 0x060057BE RID: 22462 RVA: 0x002827E8 File Offset: 0x002809E8
		private bool ShowCheckmark(TINotificationTemplateOverride templateOverride, int notificationType)
		{
			switch (notificationType)
			{
			case 0:
				return templateOverride.alert == NotificationOverrideBehavior.Add || (templateOverride.alert == NotificationOverrideBehavior.DefaultBehavior && (this.template.alertAudience == NotificationAudience.RelevantFactions || this.template.alertAudience == NotificationAudience.PrimaryFactions));
			case 1:
				return templateOverride.timerFeed == NotificationOverrideBehavior.Add || (templateOverride.timerFeed == NotificationOverrideBehavior.DefaultBehavior && (this.template.timerAudience == NotificationAudience.RelevantFactions || this.template.timerAudience == NotificationAudience.PrimaryFactions));
			case 2:
				return templateOverride.newsFeed == NotificationOverrideBehavior.Add || (templateOverride.newsFeed == NotificationOverrideBehavior.DefaultBehavior && (this.template.newsFeedAudience == NotificationAudience.RelevantFactions || this.template.newsFeedAudience == NotificationAudience.PrimaryFactions));
			case 3:
				return templateOverride.summaryFeed == NotificationOverrideBehavior.Add || (templateOverride.summaryFeed == NotificationOverrideBehavior.DefaultBehavior && (this.template.summaryAudience.audience == NotificationAudience.RelevantFactions || this.template.summaryAudience.audience == NotificationAudience.PrimaryFactions));
			default:
				Debug.LogError("Bad notification type passed");
				return false;
			}
		}

		// Token: 0x060057BF RID: 22463 RVA: 0x002828E9 File Offset: 0x00280AE9
		public void UpdateToggle(int notificationType)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.ModifyOverride(notificationType);
		}

		// Token: 0x060057C0 RID: 22464 RVA: 0x002828FE File Offset: 0x00280AFE
		public void OnToggleHeaderStatus()
		{
			TIUtilities.UpdateButtonSpritesPlusMinus(this.toggleHeaderButton, !this.controller.categoriesOpened[this.headerCategoryKey], false);
			this.controller.ToggleCategoryVisibility(this.headerCategoryKey);
		}

		// Token: 0x060057C1 RID: 22465 RVA: 0x00282938 File Offset: 0x00280B38
		private void ModifyOverride(int notificationType)
		{
			switch (notificationType)
			{
			case 0:
				GameControl.control.activePlayer.playerControl.StartAction(new SetNotificationOptions(GameControl.control.activePlayer, this.template.dataName, 0, this.alertBehaviorToggle.isOn ? NotificationOverrideBehavior.Add : NotificationOverrideBehavior.Remove));
				return;
			case 1:
				GameControl.control.activePlayer.playerControl.StartAction(new SetNotificationOptions(GameControl.control.activePlayer, this.template.dataName, 1, this.timerFeedBehaviorToggle.isOn ? NotificationOverrideBehavior.Add : NotificationOverrideBehavior.Remove));
				return;
			case 2:
				GameControl.control.activePlayer.playerControl.StartAction(new SetNotificationOptions(GameControl.control.activePlayer, this.template.dataName, 2, this.newsFeedBehaviorToggle.isOn ? NotificationOverrideBehavior.Add : NotificationOverrideBehavior.Remove));
				return;
			case 3:
				GameControl.control.activePlayer.playerControl.StartAction(new SetNotificationOptions(GameControl.control.activePlayer, this.template.dataName, 3, this.summaryFeedBehaviorToggle.isOn ? NotificationOverrideBehavior.Add : NotificationOverrideBehavior.Remove));
				return;
			default:
				return;
			}
		}

		// Token: 0x04003F35 RID: 16181
		public TINotificationTemplate template;

		// Token: 0x04003F36 RID: 16182
		public TMP_Text notificationName;

		// Token: 0x04003F37 RID: 16183
		public Toggle alertBehaviorToggle;

		// Token: 0x04003F38 RID: 16184
		public Toggle newsFeedBehaviorToggle;

		// Token: 0x04003F39 RID: 16185
		public Toggle timerFeedBehaviorToggle;

		// Token: 0x04003F3A RID: 16186
		public Toggle summaryFeedBehaviorToggle;

		// Token: 0x04003F3B RID: 16187
		public Button toggleHeaderButton;

		// Token: 0x04003F3C RID: 16188
		public GameObject headerObject;

		// Token: 0x04003F3D RID: 16189
		public TMP_Text headerText;

		// Token: 0x04003F3E RID: 16190
		public string headerCategoryKey;

		// Token: 0x04003F3F RID: 16191
		public NotificationsOptionsController controller;
	}
}
