using System;
using FullSerializer;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000898 RID: 2200
	public class DiplomacyTableListItem : MonoBehaviour
	{
		// Token: 0x060052F5 RID: 21237 RVA: 0x00251134 File Offset: 0x0024F334
		public void Init(DiplomacyController controller, TIFactionState faction, TIFactionState otherFaction, FactionResource resource)
		{
			this.diplomacyController = controller;
			this.itemFaction = faction;
			float num;
			if (resource != FactionResource.None)
			{
				this.factionResource = resource;
				num = this.itemFaction.GetCurrentResourceAmount(resource);
				if (this.itemFaction.player.isAI)
				{
					num = Mathf.Min(num, TradeAI.GetMaximumTradeQuantity(faction, resource));
				}
			}
			else
			{
				num = 1f;
			}
			this.originalValue = Mathf.FloorToInt(num);
			this.quantityOwnedText.text = Mathf.FloorToInt((float)this.originalValue).ToString();
		}

		// Token: 0x060052F6 RID: 21238 RVA: 0x002511C0 File Offset: 0x0024F3C0
		public void UpdateResourceLimit()
		{
			if (this.factionResource != FactionResource.None)
			{
				float currentResourceAmount = this.itemFaction.GetCurrentResourceAmount(this.factionResource);
				this.originalValue = Mathf.FloorToInt(currentResourceAmount);
				this.originalValue = Mathf.Clamp(this.originalValue, 0, this.originalValue);
				this.quantityOwnedText.text = Mathf.FloorToInt((float)this.originalValue).ToString();
			}
		}

		// Token: 0x060052F7 RID: 21239 RVA: 0x0025122C File Offset: 0x0024F42C
		public void OnRightClick(bool audio = true)
		{
			this.quantitySendInput.text = "0";
			this.DisableGameobject();
			if (this.itemType == TradeItemType.Treaty)
			{
				((this.diplomacyController.playerTableTreatyItem == this) ? this.diplomacyController.aiTableTreatyItem : this.diplomacyController.playerTableTreatyItem).DisableGameobject();
				if (this.treaty == TradeOffer.TreatyType.Intel)
				{
					this.diplomacyController.playerBankExchangeIntelItem.button.interactable = true;
					this.diplomacyController.aiBankExchangeIntelItem.button.interactable = true;
				}
			}
			if (this.itemType == TradeItemType.ExchangeIntel)
			{
				((this.diplomacyController.playerTableExchangeIntelItem == this) ? this.diplomacyController.aiTableExchangeIntelItem : this.diplomacyController.playerTableExchangeIntelItem).DisableGameobject();
				if (this.diplomacyController.playerTableTreatyItem.itemType == TradeItemType.Treaty && this.diplomacyController.playerTableTreatyItem.treaty == TradeOffer.TreatyType.Intel)
				{
					this.diplomacyController.playerBankTreatyItem.button.interactable = true;
					this.diplomacyController.aiBankTreatyItem.button.interactable = true;
				}
			}
			if (audio)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			}
			this.diplomacyController.touchedAIOffer = true;
			this.diplomacyController.EvaluateTrade();
			this.AllowBothResourcesOnTable();
		}

		// Token: 0x060052F8 RID: 21240 RVA: 0x00251378 File Offset: 0x0024F578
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

		// Token: 0x060052F9 RID: 21241 RVA: 0x002513ED File Offset: 0x0024F5ED
		public void HideOrgData()
		{
			this.orgTierText.gameObject.SetActive(false);
			this.orgCouncilorIcon.gameObject.SetActive(false);
		}

		// Token: 0x060052FA RID: 21242 RVA: 0x00251414 File Offset: 0x0024F614
		public void Show()
		{
			if (this.itemType == TradeItemType.Resource && this.originalValue <= 0)
			{
				this.DisableGameobject();
				this.quantityOwnedText.gameObject.SetActive(false);
				this.quantitySendInput.gameObject.SetActive(false);
				this.itemDescription.gameObject.SetActive(false);
				return;
			}
			this.EnableGameobject();
			if (this.itemType == TradeItemType.Resource)
			{
				this.quantityOwnedText.gameObject.SetActive(true);
				this.quantitySendInput.gameObject.SetActive(true);
				this.itemDescription.gameObject.SetActive(false);
				this.quantitySendInput.text = "0";
				this.PreventDuplicateResourcesOnTable();
				return;
			}
			this.quantitySendInput.text = "1";
			this.quantityOwnedText.gameObject.SetActive(false);
			this.quantitySendInput.gameObject.SetActive(false);
			this.itemDescription.gameObject.SetActive(true);
		}

		// Token: 0x060052FB RID: 21243 RVA: 0x00251508 File Offset: 0x0024F708
		public void OnValueChanged()
		{
			float num;
			if (float.TryParse(this.quantitySendInput.text, out num))
			{
				if (num <= 0f)
				{
					this.quantitySendInput.text = "0";
				}
				if (num > (float)this.originalValue && this.originalValue > 0)
				{
					num = (float)this.originalValue;
					this.quantitySendInput.text = num.ToString("F0");
				}
				this.quantityOwnedText.text = ((float)this.originalValue - num).ToString("F0");
				this.diplomacyController.touchedAIOffer = true;
				this.diplomacyController.EvaluateTrade();
				return;
			}
			if (this.quantitySendInput.text != "")
			{
				this.quantitySendInput.text = "0";
			}
		}

		// Token: 0x060052FC RID: 21244 RVA: 0x002515D6 File Offset: 0x0024F7D6
		public void OnDeSelect()
		{
			if (this.quantitySendInput.text == "")
			{
				this.quantitySendInput.text = "0";
			}
		}

		// Token: 0x060052FD RID: 21245 RVA: 0x002515FF File Offset: 0x0024F7FF
		public void EnableGameobject()
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x060052FE RID: 21246 RVA: 0x0025160D File Offset: 0x0024F80D
		public void DisableGameobject()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x060052FF RID: 21247 RVA: 0x0025161C File Offset: 0x0024F81C
		private void PreventDuplicateResourcesOnTable()
		{
			if (this == this.diplomacyController.playerTableCashItem)
			{
				this.diplomacyController.aiBankCashItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.playerTableInfluenceItem)
			{
				this.diplomacyController.aiBankInfluenceItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.playerTableOpsItem)
			{
				this.diplomacyController.aiBankOpsItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.playerTableBoostItem)
			{
				this.diplomacyController.aiBankBoostItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.playerTableWaterItem)
			{
				this.diplomacyController.aiBankWaterItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.playerTableVolatilesItem)
			{
				this.diplomacyController.aiBankVolatilesItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.playerTableBaseMetalsItem)
			{
				this.diplomacyController.aiBankBaseMetalsItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.playerTableNobleMetalsItem)
			{
				this.diplomacyController.aiBankNobleMetalsItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.playerTableFissilesItem)
			{
				this.diplomacyController.aiBankFissilesItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.playerTableAntimatterItem)
			{
				this.diplomacyController.aiBankAntimatterItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.playerTableExoticsItem)
			{
				this.diplomacyController.aiBankExoticsItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.aiTableCashItem)
			{
				this.diplomacyController.playerBankCashItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.aiTableInfluenceItem)
			{
				this.diplomacyController.playerBankInfluenceItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.aiTableOpsItem)
			{
				this.diplomacyController.playerBankOpsItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.aiTableBoostItem)
			{
				this.diplomacyController.playerBankBoostItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.aiTableWaterItem)
			{
				this.diplomacyController.playerBankWaterItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.aiTableVolatilesItem)
			{
				this.diplomacyController.playerBankVolatilesItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.aiTableBaseMetalsItem)
			{
				this.diplomacyController.playerBankBaseMetalsItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.aiTableNobleMetalsItem)
			{
				this.diplomacyController.playerBankNobleMetalsItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.aiTableFissilesItem)
			{
				this.diplomacyController.playerBankFissilesItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.aiTableAntimatterItem)
			{
				this.diplomacyController.playerBankAntimatterItem.GetComponent<Button>().interactable = false;
			}
			if (this == this.diplomacyController.aiTableExoticsItem)
			{
				this.diplomacyController.playerBankExoticsItem.GetComponent<Button>().interactable = false;
			}
		}

		// Token: 0x06005300 RID: 21248 RVA: 0x002519B0 File Offset: 0x0024FBB0
		private void AllowBothResourcesOnTable()
		{
			if (this == this.diplomacyController.playerTableCashItem)
			{
				this.diplomacyController.aiBankCashItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.playerTableInfluenceItem)
			{
				this.diplomacyController.aiBankInfluenceItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.playerTableOpsItem)
			{
				this.diplomacyController.aiBankOpsItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.playerTableBoostItem)
			{
				this.diplomacyController.aiBankBoostItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.playerTableWaterItem)
			{
				this.diplomacyController.aiBankWaterItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.playerTableVolatilesItem)
			{
				this.diplomacyController.aiBankVolatilesItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.playerTableBaseMetalsItem)
			{
				this.diplomacyController.aiBankBaseMetalsItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.playerTableNobleMetalsItem)
			{
				this.diplomacyController.aiBankNobleMetalsItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.playerTableFissilesItem)
			{
				this.diplomacyController.aiBankFissilesItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.playerTableAntimatterItem)
			{
				this.diplomacyController.aiBankAntimatterItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.playerTableExoticsItem)
			{
				this.diplomacyController.aiBankExoticsItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.aiTableCashItem)
			{
				this.diplomacyController.playerBankCashItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.aiTableInfluenceItem)
			{
				this.diplomacyController.playerBankInfluenceItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.aiTableOpsItem)
			{
				this.diplomacyController.playerBankOpsItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.aiTableBoostItem)
			{
				this.diplomacyController.playerBankBoostItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.aiTableWaterItem)
			{
				this.diplomacyController.playerBankWaterItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.aiTableVolatilesItem)
			{
				this.diplomacyController.playerBankVolatilesItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.aiTableBaseMetalsItem)
			{
				this.diplomacyController.playerBankBaseMetalsItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.aiTableNobleMetalsItem)
			{
				this.diplomacyController.playerBankNobleMetalsItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.aiTableFissilesItem)
			{
				this.diplomacyController.playerBankFissilesItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.aiTableAntimatterItem)
			{
				this.diplomacyController.playerBankAntimatterItem.GetComponent<Button>().interactable = true;
			}
			if (this == this.diplomacyController.aiTableExoticsItem)
			{
				this.diplomacyController.playerBankExoticsItem.GetComponent<Button>().interactable = true;
			}
		}

		// Token: 0x040038A1 RID: 14497
		public TMP_Text quantityOwnedText;

		// Token: 0x040038A2 RID: 14498
		public TMP_Text itemDescription;

		// Token: 0x040038A3 RID: 14499
		public Image itemIcon;

		// Token: 0x040038A4 RID: 14500
		public TMP_InputField quantitySendInput;

		// Token: 0x040038A5 RID: 14501
		public TradeItemType itemType;

		// Token: 0x040038A6 RID: 14502
		public FactionResource factionResource;

		// Token: 0x040038A7 RID: 14503
		public TooltipTrigger tooltipTrigger;

		// Token: 0x040038A8 RID: 14504
		public TIFactionState itemFaction;

		// Token: 0x040038A9 RID: 14505
		[fsIgnore]
		public DiplomacyController diplomacyController;

		// Token: 0x040038AA RID: 14506
		[fsIgnore]
		public TIOrgState orgReference;

		// Token: 0x040038AB RID: 14507
		[fsIgnore]
		public TIHabState habReference;

		// Token: 0x040038AC RID: 14508
		[fsIgnore]
		public TIProjectTemplate projectReference;

		// Token: 0x040038AD RID: 14509
		[fsIgnore]
		public TradeOffer.TreatyType treaty;

		// Token: 0x040038AE RID: 14510
		[Header("Org UI")]
		public TMP_Text orgTierText;

		// Token: 0x040038AF RID: 14511
		public Image orgCouncilorIcon;

		// Token: 0x040038B0 RID: 14512
		public int originalValue;
	}
}
