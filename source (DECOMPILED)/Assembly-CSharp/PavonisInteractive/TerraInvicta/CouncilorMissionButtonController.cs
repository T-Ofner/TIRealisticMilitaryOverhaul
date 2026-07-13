using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000839 RID: 2105
	public class CouncilorMissionButtonController : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x06004BFA RID: 19450 RVA: 0x00200271 File Offset: 0x001FE471
		public void Init(CouncilorMissionCanvasController controller)
		{
			this.controller = controller;
		}

		// Token: 0x06004BFB RID: 19451 RVA: 0x0020027C File Offset: 0x001FE47C
		public void SetMissionData(TIMissionTemplate mission, TICouncilorState councilor)
		{
			this.missionType = mission;
			GameControl.assetLoader.LoadAssetForImageAssignment(mission.missionIconImagePath_Off, this.foregroundImage);
			this.interactable = mission.CanAfford(councilor.faction, councilor) && mission.target.GetValidTargets(mission, councilor).Count > 0;
			if (this.controller.forceAllowMissions)
			{
				this.interactable = true;
			}
			base.GetComponentInChildren<Button>().interactable = this.interactable;
			if (this.highlightImage != null)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(mission.missionIconImagePath_On, this.highlightImage);
				SpriteState spriteState = base.GetComponentInChildren<Button>().spriteState;
				spriteState.highlightedSprite = this.highlightImage.sprite;
				spriteState.pressedSprite = this.highlightImage.sprite;
				this.foregroundImage.color = (base.GetComponentInChildren<Button>().interactable ? new Color(1f, 1f, 1f, 1f) : new Color(1f, 1f, 1f, 0.2f));
				spriteState.disabledSprite = this.foregroundImage.sprite;
				base.GetComponentInChildren<Button>().spriteState = spriteState;
			}
			if (this.interactable)
			{
				this.missionTT.enabled = false;
				return;
			}
			this.missionTT.enabled = true;
			this.missionTT.SetImage("Icon", this.foregroundImage.sprite);
			this.missionTT.SetDelegate("BodyText", () => this.NoMissionFeedback(councilor, mission, true));
		}

		// Token: 0x06004BFC RID: 19452 RVA: 0x0020045C File Offset: 0x001FE65C
		private string NoMissionFeedback(TICouncilorState councilor, TIMissionTemplate mission, bool specific = true)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (specific)
			{
				List<string> list = new List<string>();
				bool flag = false;
				if (!mission.CanAfford(councilor.faction, null))
				{
					list.Add(Loc.T("UI.MissionPhase.CantAfford"));
					flag = true;
				}
				foreach (TIGameState tigameState in mission.target.GetAllPotentialTargets(councilor.faction))
				{
					List<string> list2 = mission.target.ValidateSingleTarget(mission, councilor, tigameState);
					list.AddRangeUnique<string>(list2);
				}
				list.Remove("_Pass");
				list.Remove("_Fail");
				if (list.Count == 0)
				{
					specific = false;
				}
				else
				{
					if (!flag)
					{
						stringBuilder.AppendLine(Loc.T("UI.MissionPhase.NoTargetsHelp"));
					}
					foreach (string text in list)
					{
						stringBuilder.Append("-").AppendLine(Loc.T(text));
					}
				}
			}
			if (!specific)
			{
				foreach (TIMissionCondition timissionCondition in mission.conditions)
				{
					foreach (string text2 in timissionCondition.feedback)
					{
						stringBuilder.Append("-").AppendLine(Loc.T(text2));
					}
				}
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine(Loc.T("UI.MissionPhase.NoTargets"));
				}
				else
				{
					StringBuilder stringBuilder2 = new StringBuilder(Loc.T("UI.MissionPhase.NoTargetsHelp"));
					stringBuilder2.AppendLine().Append(stringBuilder);
					stringBuilder = stringBuilder2;
				}
				if (councilor.traits.Any<TITraitTemplate>((TITraitTemplate x) => x.restrictedLocations > RestrictedLocations.None))
				{
					stringBuilder.AppendLine().AppendLine(Loc.T("UI.MissionPhase.NoTargetLocation"));
					foreach (TITraitTemplate titraitTemplate in councilor.traits)
					{
						if (titraitTemplate.restrictedLocations != RestrictedLocations.None)
						{
							stringBuilder.Append("-").AppendLine(Loc.T("UI.MissionPhase.BadTrait", new object[]
							{
								titraitTemplate.displayName,
								TITraitTemplate.RestrictedLocationString(titraitTemplate)
							}));
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004BFD RID: 19453 RVA: 0x00200718 File Offset: 0x001FE918
		public void OnButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OptionSelect", false, false);
			this.controller.OnMissionSelected(this, null);
			GameControl.control.activePlayer.CompleteMilestone(CampaignMilestone.TutorialSelectMission);
		}

		// Token: 0x06004BFE RID: 19454 RVA: 0x00200744 File Offset: 0x001FE944
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.interactable)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverActionIcon", false, false);
			}
			if (this.controller != null)
			{
				this.controller.OnMissionPointerEnter(this);
			}
		}

		// Token: 0x06004BFF RID: 19455 RVA: 0x00200774 File Offset: 0x001FE974
		public void OnPointerExit(PointerEventData eventData)
		{
			if (this.controller != null)
			{
				this.controller.OnMissionPointerExit(this);
			}
		}

		// Token: 0x04002DD9 RID: 11737
		public TooltipTrigger missionTT;

		// Token: 0x04002DDA RID: 11738
		public Image foregroundImage;

		// Token: 0x04002DDB RID: 11739
		public Image highlightImage;

		// Token: 0x04002DDC RID: 11740
		public bool interactable;

		// Token: 0x04002DDD RID: 11741
		private CouncilorMissionCanvasController controller;

		// Token: 0x04002DDE RID: 11742
		public TIMissionTemplate missionType;
	}
}
