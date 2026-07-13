using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007FD RID: 2045
	public class MetadataScreenController : MonoBehaviour
	{
		// Token: 0x060049F1 RID: 18929 RVA: 0x001EEEAC File Offset: 0x001ED0AC
		public void RefreshUIWithMetaData(TIMetadataState metaData, string saveName)
		{
			if (metaData == null)
			{
				this.ClearUI();
				this.saveNameText.SetText(saveName);
				return;
			}
			this.cachedMetaData = metaData;
			this.cachedSaveName = saveName;
			this.metaDataLayoutObject.SetActive(true);
			this.saveNameText.SetText(saveName);
			this.factionIcon.enabled = true;
			this.objectiveImage.enabled = true;
			this.factionGradient.enabled = true;
			if (string.IsNullOrEmpty(metaData.lastCompletedObjectiveArtPath))
			{
				metaData.lastCompletedObjectiveArtPath = metaData.playerFactionGradientPath;
			}
			TIUtilities.assetLoader.LoadAssetForImageAssignment(metaData.lastCompletedObjectiveArtPath, this.objectiveImage);
			TIUtilities.assetLoader.LoadAssetForImageAssignment(metaData.playerFactionIconPath, this.factionIcon);
			TIUtilities.assetLoader.LoadAssetForImageAssignment(metaData.playerFactionGradientPath, this.factionGradient);
			this.modsActiveObject.SetActive(metaData.playedWithMods);
			this.playerFactionNameText.SetText(metaData.playerFactionName);
			this.saveDateText.SetText(metaData.gameTimeString);
			this.lastObjectiveNameText.SetText(metaData.lastCompletedObjectiveName);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Loc.T("UI.Options.DifficultyLabel")).Append(" ").Append(metaData.difficulty);
			if (metaData.customDifficulty)
			{
				stringBuilder.Append(Loc.T("UI.Options.DifficultyCustom"));
			}
			string text = stringBuilder.ToString();
			this.difficultyText.SetText(text);
			this.researchSpeedText.SetText(metaData.researchSpeedMultiplier);
			this.miningProductivityText.SetText(metaData.miningProductivityMultiplier);
			this.alienProgressionText.SetText(metaData.alienProgressionSpeed);
			this.nationalIPMultiplierText.SetText(metaData.nationalIPMultiplier);
			this.mcBonusText.SetText(metaData.missionControlBonus);
			this.mcBonusAIText.SetText(metaData.missionControlBonusAI);
			this.cpBonusText.SetText(metaData.controlPointMaintenanceFreebieBonus);
			this.cpBonusAIText.SetText(metaData.controlPointMaintenanceFreebieBonusAI);
			this.monthlyEventText.SetText(metaData.averageMonthlyEvents);
		}

		// Token: 0x060049F2 RID: 18930 RVA: 0x001EF0B0 File Offset: 0x001ED2B0
		public void ClearUI()
		{
			this.metaDataLayoutObject.SetActive(false);
			this.researchSpeedText.SetText("");
			this.miningProductivityText.SetText("");
			this.alienProgressionText.SetText("");
			this.nationalIPMultiplierText.SetText("");
			this.mcBonusText.SetText("");
			this.mcBonusAIText.SetText("");
			this.cpBonusText.SetText("");
			this.cpBonusAIText.SetText("");
			this.monthlyEventText.SetText("");
			this.modsActiveObject.SetActive(false);
			this.saveNameText.SetText("");
			this.playerFactionNameText.SetText("");
			this.saveDateText.SetText("");
			this.lastObjectiveNameText.SetText("");
			this.factionIcon.enabled = false;
			this.objectiveImage.enabled = false;
			this.factionGradient.enabled = false;
		}

		// Token: 0x060049F3 RID: 18931 RVA: 0x001EF1C9 File Offset: 0x001ED3C9
		private void Start()
		{
			Loc.OnLanguageChangedEvent += this.OnLanguageChangedEvent;
			this.LoadLocalizedText();
			this.ClearUI();
		}

		// Token: 0x060049F4 RID: 18932 RVA: 0x001EF1E8 File Offset: 0x001ED3E8
		private void LoadLocalizedText()
		{
			this.ModsActiveText.SetText(Loc.T("UI.StartScreen.Mods.ModsInSave"));
			this.researchSpeedTitleText.SetText(Loc.T("UI.StartScreen.CustomizeCampaign.ResearchSpeed"));
			this.miningProductivityTitleText.SetText(Loc.T("UI.StartScreen.CustomizeCampaign.MiningProductivity"));
			this.alienProgressionTitleText.SetText(Loc.T("UI.StartScreen.CustomizeCampaign.AlienProgressionRate"));
			this.nationalIPMultiplierTitleText.SetText(Loc.T("UI.StartScreen.CustomizeCampaign.NationalIPModifier"));
			this.mcBonusTitleText.SetText(Loc.T("UI.StartScreen.CustomizeCampaign.MCFreebies"));
			this.mcBonusAITitleText.SetText(Loc.T("UI.StartScreen.CustomizeCampaign.MCFreebiesAI"));
			this.cpBonusTitleText.SetText(Loc.T("UI.StartScreen.CustomizeCampaign.CPFreebies"));
			this.cpBonusAITitleText.SetText(Loc.T("UI.StartScreen.CustomizeCampaign.CPFreebiesAI"));
			this.monthlyEventTitleText.SetText(Loc.T("UI.StartScreen.CustomizeCampaign.AverageMonthlyEvents"));
			this.campaignSettingsText.SetText(Loc.T("UI.StartScreen.CustomizeCampaign.Options"));
		}

		// Token: 0x060049F5 RID: 18933 RVA: 0x001EF2DC File Offset: 0x001ED4DC
		private void OnLanguageChangedEvent()
		{
			this.LoadLocalizedText();
			Loc.SwapFonts(base.gameObject);
			this.RefreshUIWithMetaData(this.cachedMetaData, this.cachedSaveName);
		}

		// Token: 0x060049F6 RID: 18934 RVA: 0x001EF301 File Offset: 0x001ED501
		private void OnDestroy()
		{
			Loc.OnLanguageChangedEvent -= this.OnLanguageChangedEvent;
		}

		// Token: 0x04002AC3 RID: 10947
		public GameObject metaDataLayoutObject;

		// Token: 0x04002AC4 RID: 10948
		public Image objectiveImage;

		// Token: 0x04002AC5 RID: 10949
		public Image factionIcon;

		// Token: 0x04002AC6 RID: 10950
		public Image factionGradient;

		// Token: 0x04002AC7 RID: 10951
		public GameObject modsActiveObject;

		// Token: 0x04002AC8 RID: 10952
		public TMP_Text ModsActiveText;

		// Token: 0x04002AC9 RID: 10953
		public TMP_Text campaignSettingsText;

		// Token: 0x04002ACA RID: 10954
		public TMP_Text saveNameText;

		// Token: 0x04002ACB RID: 10955
		public TMP_Text saveDateText;

		// Token: 0x04002ACC RID: 10956
		public TMP_Text playerFactionNameText;

		// Token: 0x04002ACD RID: 10957
		public TMP_Text lastObjectiveNameText;

		// Token: 0x04002ACE RID: 10958
		public TMP_Text difficultyText;

		// Token: 0x04002ACF RID: 10959
		public TMP_Text researchSpeedTitleText;

		// Token: 0x04002AD0 RID: 10960
		public TMP_Text miningProductivityTitleText;

		// Token: 0x04002AD1 RID: 10961
		public TMP_Text alienProgressionTitleText;

		// Token: 0x04002AD2 RID: 10962
		public TMP_Text nationalIPMultiplierTitleText;

		// Token: 0x04002AD3 RID: 10963
		public TMP_Text mcBonusTitleText;

		// Token: 0x04002AD4 RID: 10964
		public TMP_Text mcBonusAITitleText;

		// Token: 0x04002AD5 RID: 10965
		public TMP_Text cpBonusTitleText;

		// Token: 0x04002AD6 RID: 10966
		public TMP_Text cpBonusAITitleText;

		// Token: 0x04002AD7 RID: 10967
		public TMP_Text monthlyEventTitleText;

		// Token: 0x04002AD8 RID: 10968
		public TMP_Text researchSpeedText;

		// Token: 0x04002AD9 RID: 10969
		public TMP_Text miningProductivityText;

		// Token: 0x04002ADA RID: 10970
		public TMP_Text alienProgressionText;

		// Token: 0x04002ADB RID: 10971
		public TMP_Text nationalIPMultiplierText;

		// Token: 0x04002ADC RID: 10972
		public TMP_Text mcBonusText;

		// Token: 0x04002ADD RID: 10973
		public TMP_Text mcBonusAIText;

		// Token: 0x04002ADE RID: 10974
		public TMP_Text cpBonusText;

		// Token: 0x04002ADF RID: 10975
		public TMP_Text cpBonusAIText;

		// Token: 0x04002AE0 RID: 10976
		public TMP_Text monthlyEventText;

		// Token: 0x04002AE1 RID: 10977
		private TIMetadataState cachedMetaData;

		// Token: 0x04002AE2 RID: 10978
		private string cachedSaveName;
	}
}
