using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200082B RID: 2091
	public class CouncilorGridItemController : MonoBehaviour
	{
		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06004B9A RID: 19354 RVA: 0x001FB265 File Offset: 0x001F9465
		// (set) Token: 0x06004B9B RID: 19355 RVA: 0x001FB26D File Offset: 0x001F946D
		public TICouncilorState councilor { get; private set; }

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06004B9C RID: 19356 RVA: 0x001FB276 File Offset: 0x001F9476
		// (set) Token: 0x06004B9D RID: 19357 RVA: 0x001FB27E File Offset: 0x001F947E
		public int index { get; private set; }

		// Token: 0x06004B9E RID: 19358 RVA: 0x001FB288 File Offset: 0x001F9488
		public void Awake()
		{
			this.backgroundImageInitialPosition = this.backgroundImage.rectTransform.localPosition;
			this.persuasionTitle.SetText(Loc.T("UI.Global.PersuasionShort"));
			this.investigationTitle.SetText(Loc.T("UI.Global.InvestigationShort"));
			this.espionageTitle.SetText(Loc.T("UI.Global.EspionageShort"));
			this.commandTitle.SetText(Loc.T("UI.Global.CommandShort"));
			this.administrationTitle.SetText(Loc.T("UI.Global.AdministrationShort"));
			this.scienceTitle.SetText(Loc.T("UI.Global.ScienceShort"));
			this.securityTitle.SetText(Loc.T("UI.Global.SecurityShort"));
			this.apparentLoyaltyTitle.SetText(Loc.T("UI.Global.LoyaltyShort"));
		}

		// Token: 0x06004B9F RID: 19359 RVA: 0x001FB354 File Offset: 0x001F9554
		public void Init(CouncilGridController controller, int index)
		{
			this.controller = controller;
			this.index = index;
			this.XPText.SetText(Loc.T("UI.Councilor.XPText"));
			this.trackingMeTip.SetDelegate("BodyText", () => Loc.T("UI.Councilor.TrackingMeTip", new object[] { TIFactionState.goToGroundMission.displayName }));
		}

		// Token: 0x06004BA0 RID: 19360 RVA: 0x001FB3B3 File Offset: 0x001F95B3
		public void ItemSelected()
		{
			this.controller.OnClickCouncilGridItem(this.councilor);
		}

		// Token: 0x06004BA1 RID: 19361 RVA: 0x001FB3C8 File Offset: 0x001F95C8
		public void OnClickGotoButton()
		{
			this.controller.CloseInfoScreen(false);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_MyCouncilorSelect", false, false);
			TIUtilities.GotoGameState(this.councilor, true, true, true);
			GameControl.eventManager.TriggerEvent(new CouncilorSelectedOffMap(this.councilor), null, new object[] { this.councilor.ref_region });
		}

		// Token: 0x06004BA2 RID: 19362 RVA: 0x001FB428 File Offset: 0x001F9628
		public void UpdateListItem(TICouncilorState councilor, bool forceRefresh = false)
		{
			bool flag = forceRefresh;
			if (this.councilor != councilor)
			{
				flag = true;
				this.councilor = councilor;
			}
			if (councilor == null)
			{
				Error.Log("Bad councilor state passed to council grid item controller", Array.Empty<object>());
				return;
			}
			if (TIPlayerProfileManager.useCouncilorVideo)
			{
				if (this.councilorVideo.clip == null || flag)
				{
					this.councilorVideo.gameObject.SetActive(true);
					string text = string.Join(" ", new string[]
					{
						"charactervideos/Video Render Texture - Grid Spot",
						(this.index + 1).ToString()
					});
					this.councilorVideoTexture.texture = GameControl.assetLoader.LoadAsset<Texture>(text);
					VideoClip videoClip = GameControl.assetLoader.LoadAsset<VideoClip>(councilor.videoResource);
					if (this.councilorVideo.clip != videoClip)
					{
						this.councilorVideo.clip = videoClip;
						int num = (int)Math.Min(this.councilorVideo.frameCount, 2147483647UL);
						int num2 = TIUtilities.RandomRange(0, num);
						this.councilorVideo.frame = (long)num2;
					}
					this.councilorVideo.playOnAwake = false;
					this.councilorVideo.waitForFirstFrame = false;
					this.councilorVideo.targetTexture = (RenderTexture)this.councilorVideoTexture.texture;
					this.councilorStillImage.sprite = null;
					this.councilorStillImage.enabled = false;
				}
			}
			else if (this.councilorStillImage.sprite == null || flag)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(councilor.portraitResource, this.councilorStillImage);
				this.councilorStillImage.enabled = true;
				this.councilorVideo.Stop();
				this.councilorVideo.clip = null;
				this.councilorVideo.gameObject.SetActive(false);
			}
			CouncilorView viewofCouncilor = this.controller.activePlayer.GetViewofCouncilor(councilor);
			this.councilorName.text = councilor.displayName;
			this.councilorProfession.text = councilor.jobDisplayName;
			this.councilorMission.text = viewofCouncilor.GetCurrentMissionString(false, false, false);
			CouncilorIllustrationData illustrationData = councilor.GetIllustrationData();
			GameControl.assetLoader.LoadAssetForImageAssignment(illustrationData.illustrationPath, this.backgroundImage);
			(this.backgroundImage.transform as RectTransform).anchoredPosition = new Vector2(illustrationData.GetIllustrationLocalPosition(this.backgroundImage, this.backgroundImageInitialPosition).x, 0f);
			this.backgroundMask.enabled = true;
			this.councilorLocation.text = TIUtilities.GetLocationString(councilor.location, true, false);
			this.councilorHomeNationFlag.sprite = councilor.homeNation.flag;
			this.persuasion.text = councilor.GetAttribute(CouncilorAttribute.Persuasion, true, true, true, false, false, false).ToString();
			this.investigation.text = councilor.GetAttribute(CouncilorAttribute.Investigation, true, true, true, false, false, false).ToString();
			this.espionage.text = councilor.GetAttribute(CouncilorAttribute.Espionage, true, true, true, false, false, false).ToString();
			this.command.text = councilor.GetAttribute(CouncilorAttribute.Command, true, true, true, false, false, false).ToString();
			this.administration.text = councilor.GetAttribute(CouncilorAttribute.Administration, true, true, true, false, false, false).ToString();
			this.science.text = councilor.GetAttribute(CouncilorAttribute.Science, true, true, true, false, false, false).ToString();
			this.security.text = councilor.GetAttribute(CouncilorAttribute.Security, true, true, true, false, false, false).ToString();
			this.apparentLoyalty.text = viewofCouncilor.GetAttributeString(CouncilorAttribute.Loyalty);
			this.loyaltyTip.SetDelegate("BodyText", () => CouncilorMissionCanvasController.LoyaltyTip(this.controller.activePlayer, councilor));
			this.moneyIncome.SetText(TIUtilities.FormatSmallNumber(councilor.GetMonthlyIncome(FactionResource.Money), 1, 0, true, false));
			this.influenceIncome.SetText(TIUtilities.FormatSmallNumber(councilor.GetMonthlyIncome(FactionResource.Influence), 1, 0, true, false));
			this.opsIncome.SetText(TIUtilities.FormatSmallNumber(councilor.GetMonthlyIncome(FactionResource.Operations), 1, 0, true, false));
			this.researchIncome.SetText(TIUtilities.FormatSmallNumber(councilor.GetMonthlyIncome(FactionResource.Research), 1, 0, true, false));
			this.boostIncome.SetText(TIUtilities.FormatSmallNumber(councilor.GetMonthlyIncome(FactionResource.Boost), 1, 0, true, false));
			this.mCIncome.text = councilor.GetMonthlyIncome(FactionResource.MissionControl).ToString("N0");
			this.projects.text = councilor.projectContributionString;
			if (councilor.faction == GameControl.control.activePlayer)
			{
				if (councilor.CanAffordAnyCandidateAugmentations(true))
				{
					if ((float)councilor.XP >= (float)TemplateManager.global.XPToLevelUp * (1f + councilor.XPModifier))
					{
						this.XPValue.SetText(Loc.T("UI.Councilor.XP", new object[] { TIUtilities.GreenLine(councilor.XP.ToString("N0")) }));
					}
					else
					{
						this.XPValue.SetText(Loc.T("UI.Councilor.XP", new object[] { TIUtilities.YellowLine(councilor.XP.ToString("N0")) }));
					}
				}
				else
				{
					this.XPValue.SetText(Loc.T("UI.Councilor.XP", new object[] { TIUtilities.RedLine(councilor.XP.ToString("N0")) }));
				}
			}
			else
			{
				this.XPValue.SetText(Loc.T("UI.Councilor.XP", new object[] { TIUtilities.HeaderCyanLine(councilor.XP.ToString("N0")) }));
			}
			if (councilor.knowsIveBeenSeenBy.Count > 0)
			{
				this.trackingMeList.SetListSize<FactionIconGridItemController>(councilor.knowsIveBeenSeenBy.Count, false, false);
				int num3 = 0;
				using (IEnumerator<object> enumerator = this.trackingMeList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (CouncilorGridItemController.<>o__67.<>p__0 == null)
						{
							CouncilorGridItemController.<>o__67.<>p__0 = CallSite<Func<CallSite, object, FactionIconGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FactionIconGridItemController), typeof(CouncilorGridItemController)));
						}
						CouncilorGridItemController.<>o__67.<>p__0.Target(CouncilorGridItemController.<>o__67.<>p__0, enumerator.Current).SetListItem(councilor.knowsIveBeenSeenBy[num3++]);
					}
				}
				this.trackingMePanel.SetActive(true);
			}
			else
			{
				this.trackingMePanel.SetActive(false);
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (councilor.detained || viewofCouncilor.turned)
			{
				if (councilor.detained)
				{
					if (councilor.detainingFaction == councilor.faction)
					{
						stringBuilder.Append(Loc.T("UI.Councilor.SelfDetainedTooltip", new object[] { councilor.detainedReleaseDate.ToCustomDateString() })).AppendLine().AppendLine()
							.AppendLine(Loc.T("UI.Councilor.AddressSelfDetained"))
							.ToString();
					}
					else
					{
						stringBuilder.Append(Loc.T("UI.Councilor.DetainedTooltip", new object[]
						{
							councilor.detainingFaction.displayNameWithColor,
							councilor.detainedReleaseDate.ToCustomDateString()
						}));
						if (councilor.detainingFaction != this.controller.activePlayer)
						{
							stringBuilder.AppendLine().AppendLine().AppendLine(Loc.T("UI.Councilor.AddressDetained"))
								.ToString();
						}
					}
					if (!viewofCouncilor.turned)
					{
						GameControl.assetLoader.LoadAssetForImageAssignment("councilor_missions/ICO_detain_off", this.statusIcon);
						this.statusText.SetText(Loc.T("UI.Councilor.Detained"));
					}
				}
				if (viewofCouncilor.turned)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment("councilor_missions/ICO_turn_off", this.statusIcon);
					if (councilor.agentForFaction != this.controller.activePlayer)
					{
						this.statusText.SetText(Loc.T("UI.Councilor.Traitor"));
						this.turnedEnemyCouncilorFailurePanel.SetActive(false);
						this.factionLoyaltyIcon.sprite = councilor.agentForFaction.factionIcon128UI;
					}
					else
					{
						this.statusText.SetText(Loc.T("UI.Councilor.Turned"));
						this.turnedEnemyCouncilorFailurePanel.SetActive(true);
						this.factionLoyaltyIcon.sprite = councilor.faction.factionIcon128UI;
						this.turnedEnemyCouncilorSlider.value = councilor.autofailMissionsValue * 100f;
						this.SetAutoFailText();
						stringBuilder.AppendLine();
					}
					stringBuilder.AppendLine().Append(Loc.T("UI.Councilor.TurnedTooltip", new object[]
					{
						councilor.faction.displayName,
						viewofCouncilor.agentForFaction.displayNameWithColor
					})).Append(" ")
						.AppendLine(Loc.T("UI.Councilor.AddressTraitor"));
				}
				else
				{
					this.turnedEnemyCouncilorFailurePanel.SetActive(false);
					this.factionLoyaltyIcon.sprite = councilor.faction.factionIcon128UI;
				}
				this.statusTooltip1.SetText("BodyText", stringBuilder.ToString());
				this.statusTooltip2.SetText("BodyText", stringBuilder.ToString());
				this.statusText.gameObject.SetActive(true);
				this.statusTextContainer.SetActive(true);
				this.statusIcon.gameObject.SetActive(true);
			}
			else
			{
				this.factionLoyaltyIcon.sprite = councilor.faction.factionIcon128UI;
				this.statusText.gameObject.SetActive(false);
				this.statusTextContainer.SetActive(false);
				this.statusIcon.gameObject.SetActive(false);
				this.turnedEnemyCouncilorFailurePanel.SetActive(false);
			}
			if (councilor.detained)
			{
				this.councilorAdviceButton.interactable = false;
				return;
			}
			if (GameControl.control.activePlayer.turnedCouncilors.Contains(councilor))
			{
				this.councilorAdviceButton.gameObject.SetActive(false);
				return;
			}
			this.councilorAdviceButton.interactable = true;
			this.councilorAdviceButton.gameObject.SetActive(true);
		}

		// Token: 0x06004BA3 RID: 19363 RVA: 0x001FBF14 File Offset: 0x001FA114
		private IEnumerator StartVideo()
		{
			WaitForSeconds waitForSeconds = new WaitForSeconds(5f);
			if (!this.councilorVideo.isPrepared)
			{
				yield return waitForSeconds;
			}
			TIUtilities.TryPlayVideo(this.councilorVideo);
			yield break;
		}

		// Token: 0x06004BA4 RID: 19364 RVA: 0x001FBF23 File Offset: 0x001FA123
		public void OnAdviceButtonClicked()
		{
			if (!this.councilorAdvicePanel.activeInHierarchy)
			{
				this.controller.GenerateAdviceForAllPanels();
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenFinder", false, false);
				return;
			}
			this.controller.CloseAllAdvicePanels();
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseFinder", false, false);
		}

		// Token: 0x06004BA5 RID: 19365 RVA: 0x001FBF64 File Offset: 0x001FA164
		public void OnAdvanceAdviceButtonClicked()
		{
			int count = this.controller.generatedAdvice[this.councilor].Count;
			this.adviceIdx++;
			if (this.adviceIdx >= count)
			{
				this.adviceIdx = 0;
			}
			this.adviceText.SetText(this.controller.generatedAdvice[this.councilor][this.adviceIdx].adviceText);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}

		// Token: 0x06004BA6 RID: 19366 RVA: 0x001FBFE8 File Offset: 0x001FA1E8
		public void SetAutoFailText()
		{
			this.turnedEnemyCouncilorFailureText.SetText(Loc.T("UI.Councilor.TurnedSlider", new object[] { this.councilor.autofailMissionsValue.ToPercent("P0") }));
		}

		// Token: 0x06004BA7 RID: 19367 RVA: 0x001FC01D File Offset: 0x001FA21D
		public void OnTurnedSliderChangedValue()
		{
			this.controller.activePlayer.playerControl.StartAction(new SetAutofailValueForTurnedCouncilorAction(this.councilor, this.turnedEnemyCouncilorSlider.value / 100f));
			this.SetAutoFailText();
		}

		// Token: 0x04002CF8 RID: 11512
		public CouncilGridController controller;

		// Token: 0x04002CF9 RID: 11513
		public GameObject primaryPanel;

		// Token: 0x04002CFA RID: 11514
		public TMP_Text councilorName;

		// Token: 0x04002CFB RID: 11515
		public TMP_Text councilorProfession;

		// Token: 0x04002CFC RID: 11516
		public TMP_Text councilorLocation;

		// Token: 0x04002CFD RID: 11517
		public TMP_Text councilorMission;

		// Token: 0x04002CFE RID: 11518
		public Image councilorHomeNationFlag;

		// Token: 0x04002CFF RID: 11519
		public Image backgroundImage;

		// Token: 0x04002D00 RID: 11520
		public Image councilorStillImage;

		// Token: 0x04002D01 RID: 11521
		private Vector3 backgroundImageInitialPosition;

		// Token: 0x04002D02 RID: 11522
		public RawImage councilorVideoTexture;

		// Token: 0x04002D03 RID: 11523
		public VideoPlayer councilorVideo;

		// Token: 0x04002D04 RID: 11524
		public RectMask2D backgroundMask;

		// Token: 0x04002D05 RID: 11525
		public TMP_Text persuasion;

		// Token: 0x04002D06 RID: 11526
		public TMP_Text investigation;

		// Token: 0x04002D07 RID: 11527
		public TMP_Text espionage;

		// Token: 0x04002D08 RID: 11528
		public TMP_Text command;

		// Token: 0x04002D09 RID: 11529
		public TMP_Text administration;

		// Token: 0x04002D0A RID: 11530
		public TMP_Text science;

		// Token: 0x04002D0B RID: 11531
		public TMP_Text security;

		// Token: 0x04002D0C RID: 11532
		public TMP_Text apparentLoyalty;

		// Token: 0x04002D0D RID: 11533
		public TMP_Text persuasionTitle;

		// Token: 0x04002D0E RID: 11534
		public TMP_Text investigationTitle;

		// Token: 0x04002D0F RID: 11535
		public TMP_Text espionageTitle;

		// Token: 0x04002D10 RID: 11536
		public TMP_Text commandTitle;

		// Token: 0x04002D11 RID: 11537
		public TMP_Text administrationTitle;

		// Token: 0x04002D12 RID: 11538
		public TMP_Text scienceTitle;

		// Token: 0x04002D13 RID: 11539
		public TMP_Text securityTitle;

		// Token: 0x04002D14 RID: 11540
		public TMP_Text apparentLoyaltyTitle;

		// Token: 0x04002D15 RID: 11541
		public TooltipTrigger loyaltyTip;

		// Token: 0x04002D16 RID: 11542
		public TMP_Text moneyIncome;

		// Token: 0x04002D17 RID: 11543
		public TMP_Text influenceIncome;

		// Token: 0x04002D18 RID: 11544
		public TMP_Text opsIncome;

		// Token: 0x04002D19 RID: 11545
		public TMP_Text researchIncome;

		// Token: 0x04002D1A RID: 11546
		public TMP_Text boostIncome;

		// Token: 0x04002D1B RID: 11547
		public TMP_Text mCIncome;

		// Token: 0x04002D1C RID: 11548
		public TMP_Text projects;

		// Token: 0x04002D1D RID: 11549
		public TMP_Text XPText;

		// Token: 0x04002D1E RID: 11550
		public TMP_Text XPValue;

		// Token: 0x04002D1F RID: 11551
		public Image statusIcon;

		// Token: 0x04002D20 RID: 11552
		public TMP_Text statusText;

		// Token: 0x04002D21 RID: 11553
		public GameObject statusTextContainer;

		// Token: 0x04002D22 RID: 11554
		public TooltipTrigger statusTooltip1;

		// Token: 0x04002D23 RID: 11555
		public TooltipTrigger statusTooltip2;

		// Token: 0x04002D24 RID: 11556
		public GameObject turnedEnemyCouncilorFailurePanel;

		// Token: 0x04002D25 RID: 11557
		public TMP_Text turnedEnemyCouncilorFailureText;

		// Token: 0x04002D26 RID: 11558
		public Slider turnedEnemyCouncilorSlider;

		// Token: 0x04002D27 RID: 11559
		public Image factionLoyaltyIcon;

		// Token: 0x04002D28 RID: 11560
		public GameObject trackingMePanel;

		// Token: 0x04002D29 RID: 11561
		public ListManagerBase trackingMeList;

		// Token: 0x04002D2A RID: 11562
		public TooltipTrigger trackingMeTip;

		// Token: 0x04002D2B RID: 11563
		public Button councilorAdviceButton;

		// Token: 0x04002D2C RID: 11564
		public GameObject councilorAdvicePanel;

		// Token: 0x04002D2D RID: 11565
		public Button advanceAdviceButton;

		// Token: 0x04002D2E RID: 11566
		public TMP_Text adviceText;

		// Token: 0x04002D31 RID: 11569
		public int adviceIdx;
	}
}
