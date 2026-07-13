using System;
using FullSerializer;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000896 RID: 2198
	public class DiplomacyBankListItem : MonoBehaviour
	{
		// Token: 0x060052C7 RID: 21191 RVA: 0x0024C7B4 File Offset: 0x0024A9B4
		public void OnLeftClick()
		{
			if (this.dealTableLink != null)
			{
				DiplomacyTableListItem component = this.dealTableLink.GetComponent<DiplomacyTableListItem>();
				component.Show();
				if (component.itemType == TradeItemType.Treaty)
				{
					((this.diplomacyController.playerTableTreatyItem == component) ? this.diplomacyController.aiTableTreatyItem : this.diplomacyController.playerTableTreatyItem).Show();
					if (component.treaty == TradeOffer.TreatyType.Intel)
					{
						this.diplomacyController.playerBankExchangeIntelItem.button.interactable = false;
						this.diplomacyController.aiBankExchangeIntelItem.button.interactable = false;
					}
				}
				if (component.itemType == TradeItemType.ExchangeIntel)
				{
					((this.diplomacyController.playerTableExchangeIntelItem == component) ? this.diplomacyController.aiTableExchangeIntelItem : this.diplomacyController.playerTableExchangeIntelItem).Show();
					if (this.diplomacyController.playerTableTreatyItem.itemType == TradeItemType.Treaty && this.diplomacyController.playerTableTreatyItem.treaty == TradeOffer.TreatyType.Intel)
					{
						this.diplomacyController.playerBankTreatyItem.button.interactable = false;
						this.diplomacyController.aiBankTreatyItem.button.interactable = false;
					}
				}
				if (component.itemType == TradeItemType.Resource && component.originalValue <= 0)
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Decline", false, false);
					return;
				}
				this.diplomacyController.touchedAIOffer = true;
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				this.diplomacyController.EvaluateTrade();
			}
		}

		// Token: 0x060052C8 RID: 21192 RVA: 0x0024C924 File Offset: 0x0024AB24
		public void ShowOrgData(TIOrgState org)
		{
			this.orgTierText.text = org.tierStarsInline;
			this.orgTierText.gameObject.SetActive(true);
			if (org.hasCouncilor)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(org.assignedCouncilor.iconResource, this.orgCouncilorIcon);
				this.orgCouncilorIcon.gameObject.SetActive(true);
				return;
			}
			this.orgCouncilorIcon.gameObject.SetActive(false);
		}

		// Token: 0x060052C9 RID: 21193 RVA: 0x0024C999 File Offset: 0x0024AB99
		public void HideOrgData()
		{
			this.orgTierText.gameObject.SetActive(false);
			this.orgCouncilorIcon.gameObject.SetActive(false);
		}

		// Token: 0x060052CA RID: 21194 RVA: 0x0024C9BD File Offset: 0x0024ABBD
		private void AddNoAudio()
		{
			if (this.dealTableLink != null)
			{
				this.dealTableLink.GetComponent<DiplomacyTableListItem>().Show();
				this.diplomacyController.touchedAIOffer = true;
				this.diplomacyController.EvaluateTrade();
			}
		}

		// Token: 0x060052CB RID: 21195 RVA: 0x0024C9F4 File Offset: 0x0024ABF4
		public void AddToTable(float value, bool playAudio = true)
		{
			this.AddNoAudio();
			this.dealTableLink.GetComponent<DiplomacyTableListItem>().quantitySendInput.text = Mathf.FloorToInt(value).ToString();
		}

		// Token: 0x0400382D RID: 14381
		public TMP_Text quantityText;

		// Token: 0x0400382E RID: 14382
		public TMP_Text tabText;

		// Token: 0x0400382F RID: 14383
		public Image itemIcon;

		// Token: 0x04003830 RID: 14384
		public GameObject dealTableLink;

		// Token: 0x04003831 RID: 14385
		public TradeItemType itemType;

		// Token: 0x04003832 RID: 14386
		public TooltipTrigger tooltipTrigger;

		// Token: 0x04003833 RID: 14387
		public Button button;

		// Token: 0x04003834 RID: 14388
		[fsIgnore]
		public DiplomacyController diplomacyController;

		// Token: 0x04003835 RID: 14389
		[HideInInspector]
		public bool isValid = true;

		// Token: 0x04003836 RID: 14390
		[Header("Org UI")]
		public TMP_Text orgTierText;

		// Token: 0x04003837 RID: 14391
		public Image orgCouncilorIcon;
	}
}
