using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008B1 RID: 2225
	public class CodexTopicListItemController : MonoBehaviour
	{
		// Token: 0x060054DD RID: 21725 RVA: 0x002688EA File Offset: 0x00266AEA
		public void Init(CodexController controller, TICodexEntryTemplate codexTemplate)
		{
			this.controller = controller;
			this.template = codexTemplate;
		}

		// Token: 0x060054DE RID: 21726 RVA: 0x002688FA File Offset: 0x00266AFA
		public void OnClickCodexTopic()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.controller.SelectTopic(this.template.dataName);
		}

		// Token: 0x060054DF RID: 21727 RVA: 0x00268920 File Offset: 0x00266B20
		public void UpdateListItem(bool isLastEntry = false, bool nextTopicIsMainTopic = false)
		{
			bool flag = !string.IsNullOrEmpty(this.template.imgPath);
			this.topicTitle.SetText(((this.template.mainTopic || flag) ? "" : "  ") + this.template.titleText);
			this.backgroundImage.enabled = this.template.mainTopic;
			this.dividerLine.enabled = !this.template.mainTopic && !nextTopicIsMainTopic && !isLastEntry;
			this.topicIcon.gameObject.SetActive(flag);
			if (flag)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(this.template.imgPath, this.topicIcon);
			}
			this.buttonLayout.enabled = true;
			this.buttonLayout.padding.left = ((this.template.mainTopic || !flag) ? 16 : 26);
			if (this.template.unlockTech != null && this.template.unlockTech != "")
			{
				base.gameObject.SetActive(GameStateManager.GlobalResearch().finishedTechsNames.Contains(this.template.unlockTech) || GameControl.control.activePlayer.finishedProjectNames.Contains(this.template.unlockTech));
				return;
			}
			if (!base.gameObject.activeSelf)
			{
				base.gameObject.SetActive(true);
			}
		}

		// Token: 0x04003AFF RID: 15103
		public CodexController controller;

		// Token: 0x04003B00 RID: 15104
		public TICodexEntryTemplate template;

		// Token: 0x04003B01 RID: 15105
		public Image backgroundImage;

		// Token: 0x04003B02 RID: 15106
		public TMP_Text topicTitle;

		// Token: 0x04003B03 RID: 15107
		public Image topicIcon;

		// Token: 0x04003B04 RID: 15108
		public Image dividerLine;

		// Token: 0x04003B05 RID: 15109
		public HorizontalLayoutGroup buttonLayout;
	}
}
