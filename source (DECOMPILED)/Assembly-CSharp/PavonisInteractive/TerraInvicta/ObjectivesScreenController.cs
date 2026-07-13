using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008A3 RID: 2211
	public class ObjectivesScreenController : CanvasControllerBase, IInfoScreen, ICanvas
	{
		// Token: 0x060053A2 RID: 21410 RVA: 0x0025C559 File Offset: 0x0025A759
		public override void Initialize()
		{
			base.Initialize();
			this.UpdateActivePlayerUIElements(true);
		}

		// Token: 0x060053A3 RID: 21411 RVA: 0x0025C568 File Offset: 0x0025A768
		public override void UpdateActivePlayerUIElements(bool startup)
		{
			this.factionIcon.sprite = base.activePlayer.factionIcon256;
			GameControl.assetLoader.LoadAssetForImageAssignment(base.activePlayer.template.gradientPath, this.factionGradient);
		}

		// Token: 0x060053A4 RID: 21412 RVA: 0x0025C5A0 File Offset: 0x0025A7A0
		public override void Show()
		{
			base.Show();
			this.objectivesPanelHeader.SetText(Loc.T("UI.Objectives.Header", new object[] { base.activePlayer.adjective }));
			this.listContainerHeader.SetText(Loc.T("UI.Objectives.ListContainerHeader", new object[] { base.activePlayer.adjective }));
			this.detailContainerHeader.SetText(Loc.T("UI.Objectives.DetailContainerHeader", new object[] { base.activePlayer.adjective }));
			this.primaryCanvas.enabled = true;
			this.detailHeader.SetText(string.Empty);
			this.detailCategory.SetText(string.Empty);
			this.detailCategory.gameObject.SetActive(false);
			this.detailBodyText.SetText(string.Empty);
			this.detailImageContainer.SetActive(false);
			GameControl.eventManager.AddListener<ObjectiveComplete>(new EventManager.EventDelegate<ObjectiveComplete>(this.OnObjectiveComplete), null, base.activePlayer, true, false);
			this.UpdateObjectivesList(base.activePlayer);
			this.objectivesTutorialController.HoldTutorial(CampaignMilestone.UITutorial_Objectives, false, true);
		}

		// Token: 0x060053A5 RID: 21413 RVA: 0x0025C6C4 File Offset: 0x0025A8C4
		public override void Hide()
		{
			this.primaryCanvas.enabled = false;
			GameControl.eventManager.RemoveListener<ObjectiveComplete>(new EventManager.EventDelegate<ObjectiveComplete>(this.OnObjectiveComplete), null);
			this.objectivesTutorialController.HideTutorial();
			base.Hide();
		}

		// Token: 0x060053A6 RID: 21414 RVA: 0x0025C6FA File Offset: 0x0025A8FA
		public override void Refresh()
		{
		}

		// Token: 0x060053A7 RID: 21415 RVA: 0x0025C6FC File Offset: 0x0025A8FC
		public override bool Visible()
		{
			return base.Visible() && base.canvasManager.IsShowingInfoScreen<ObjectivesScreenController>();
		}

		// Token: 0x060053A8 RID: 21416 RVA: 0x0025C713 File Offset: 0x0025A913
		public void CloseInfoScreen(bool toggle = false)
		{
			if (this.primaryCanvas != null)
			{
				base.canvasManager.HideInfoScreen<ObjectivesScreenController>(toggle);
			}
		}

		// Token: 0x060053A9 RID: 21417 RVA: 0x0025C72F File Offset: 0x0025A92F
		public void OnExitButtonSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseLarge", false, false);
			this.CloseInfoScreen(false);
		}

		// Token: 0x060053AA RID: 21418 RVA: 0x0025C744 File Offset: 0x0025A944
		public void OnCloseAndPlayClicked()
		{
			this.OnExitButtonSelected();
			base.gameTime.Play();
		}

		// Token: 0x060053AB RID: 21419 RVA: 0x0025C757 File Offset: 0x0025A957
		private void OnObjectiveComplete(ObjectiveComplete e)
		{
			this.UpdateObjectivesList(base.activePlayer);
		}

		// Token: 0x060053AC RID: 21420 RVA: 0x0025C768 File Offset: 0x0025A968
		private void UpdateObjectivesList(TIFactionState faction)
		{
			List<TIObjectiveTemplate> objectivesByStatus = faction.GetObjectivesByStatus(ObjectiveStatus.Unlocked);
			List<TIObjectiveTemplate> list = faction.GetObjectivesByType(ObjectiveType.Tutorial).Intersect<TIObjectiveTemplate>(objectivesByStatus).ToList<TIObjectiveTemplate>();
			List<TIObjectiveTemplate> objectivesByStatus2 = faction.GetObjectivesByStatus(ObjectiveStatus.Unlocked);
			List<TIObjectiveTemplate> list2 = faction.GetObjectivesByType(ObjectiveType.Victory).Intersect<TIObjectiveTemplate>(objectivesByStatus2).ToList<TIObjectiveTemplate>();
			List<TIObjectiveTemplate> list3 = faction.GetObjectivesByType(ObjectiveType.Campaign).Intersect<TIObjectiveTemplate>(objectivesByStatus2).ToList<TIObjectiveTemplate>();
			List<TIObjectiveTemplate> list4 = faction.GetObjectivesByType(ObjectiveType.General).Intersect<TIObjectiveTemplate>(objectivesByStatus2).ToList<TIObjectiveTemplate>();
			List<TIObjectiveTemplate> objectivesByStatus3 = faction.GetObjectivesByStatus(ObjectiveStatus.Completed);
			List<TIObjectiveTemplate> list5 = faction.GetObjectivesByType(ObjectiveType.Campaign).Union<TIObjectiveTemplate>(faction.GetObjectivesByType(ObjectiveType.Tutorial)).Intersect<TIObjectiveTemplate>(objectivesByStatus3)
				.ToList<TIObjectiveTemplate>();
			int num = ((list.Count > 0) ? (list.Count + 1) : 0);
			int num2 = ((list2.Count > 0) ? (list2.Count + 1) : 0);
			int num3 = ((list3.Count > 0) ? (list3.Count + 1) : 0);
			int num4 = ((list4.Count > 0) ? (list4.Count + 1) : 0);
			int num5 = ((list5.Count > 0) ? (list5.Count + 1) : 0);
			this.objectivesList.SetListSize<ObjectivesListItemController>(num + num2 + num3 + num4 + num5, false, false);
			int num6 = ((list2.Count > 0) ? 0 : (-1));
			int num7 = ((list.Count > 0) ? num2 : (-1));
			int num8 = ((list3.Count > 0) ? (num + num2) : (-1));
			int num9 = ((list4.Count > 0) ? (num + num2 + num3) : (-1));
			int num10 = ((list5.Count > 0) ? (num + num2 + num3 + num4) : (-1));
			int num11 = 0;
			using (IEnumerator<object> enumerator = this.objectivesList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (ObjectivesScreenController.<>o__28.<>p__0 == null)
					{
						ObjectivesScreenController.<>o__28.<>p__0 = CallSite<Func<CallSite, object, ObjectivesListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ObjectivesListItemController), typeof(ObjectivesScreenController)));
					}
					ObjectivesListItemController objectivesListItemController = ObjectivesScreenController.<>o__28.<>p__0.Target(ObjectivesScreenController.<>o__28.<>p__0, enumerator.Current);
					objectivesListItemController.Init(this);
					if (num11 > num10 && list5.Count > 0)
					{
						objectivesListItemController.UpdateObjectivesListItem(list5[num11 - num10 - 1], base.activePlayer, true, num11 != this.objectivesList.size - 1);
					}
					else if (num11 == num10)
					{
						objectivesListItemController.UpdateHeaderListItem(ObjectiveType.Campaign, true);
					}
					else if (num11 > num9 && list4.Count > 0)
					{
						objectivesListItemController.UpdateObjectivesListItem(list4[num11 - num9 - 1], base.activePlayer, false, true);
					}
					else if (num11 == num9)
					{
						objectivesListItemController.UpdateHeaderListItem(ObjectiveType.General, false);
					}
					else if (num11 > num8 && list3.Count > 0)
					{
						objectivesListItemController.UpdateObjectivesListItem(list3[num11 - num8 - 1], base.activePlayer, false, true);
					}
					else if (num11 == num8)
					{
						objectivesListItemController.UpdateHeaderListItem(ObjectiveType.Campaign, false);
					}
					else if (num11 > num7 && list.Count > 0)
					{
						objectivesListItemController.UpdateObjectivesListItem(list[num11 - num7 - 1], base.activePlayer, false, true);
					}
					else if (num11 == num7)
					{
						objectivesListItemController.UpdateHeaderListItem(ObjectiveType.Tutorial, false);
					}
					else if (num11 > num6 && list2.Count > 0)
					{
						objectivesListItemController.UpdateObjectivesListItem(list2[num11 - num6 - 1], base.activePlayer, false, true);
					}
					else if (num11 == num6)
					{
						objectivesListItemController.UpdateHeaderListItem(ObjectiveType.Victory, false);
					}
					num11++;
				}
			}
		}

		// Token: 0x060053AD RID: 21421 RVA: 0x0025CAF0 File Offset: 0x0025ACF0
		public void SetSelectedObjectiveEntry(TIObjectiveTemplate objective, string heldDataName, TIFactionState faction)
		{
			if (objective == null)
			{
				this.factionIconPanel.SetActive(true);
				this.detailImageContainer.SetActive(false);
				if (!string.IsNullOrEmpty(heldDataName))
				{
					this.detailHeader.SetText(Loc.T(new StringBuilder("UI.Objectives.").Append(heldDataName).ToString()));
					this.detailCategory.SetText(string.Empty);
					this.detailCategory.gameObject.SetActive(false);
					this.detailBodyText.SetText(Loc.T(new StringBuilder("UI.Objectives.Detail.").Append(heldDataName).ToString()));
					return;
				}
				this.detailHeader.SetText(string.Empty);
				this.detailCategory.SetText(string.Empty);
				this.detailCategory.gameObject.SetActive(false);
				this.detailBodyText.SetText(string.Empty);
				return;
			}
			else
			{
				this.detailHeader.SetText(objective.displayName(base.activePlayer));
				this.detailCategory.SetText(Loc.T(new StringBuilder("UI.Objectives.").Append(Enum.GetName(typeof(ObjectiveType), objective.objectiveType)).ToString()));
				this.detailCategory.gameObject.SetActive(true);
				if (faction.GetObjectiveStatus(objective) == ObjectiveStatus.Completed)
				{
					this.detailBodyText.SetText(objective.resolution(base.activePlayer));
					if (!string.IsNullOrEmpty(objective.completedIllustrationResource))
					{
						GameControl.assetLoader.LoadAssetForImageAssignment(objective.completedIllustrationResource, this.detailImage);
						this.factionIconPanel.SetActive(false);
						this.detailImageContainer.SetActive(true);
						return;
					}
					this.factionIconPanel.SetActive(true);
					this.detailImageContainer.SetActive(false);
					return;
				}
				else
				{
					if (TIObjectiveTemplate.HasChildMilestone(faction, objective))
					{
						this.detailBodyText.SetText(objective.fullParentMilestoneDescription(base.activePlayer));
					}
					else
					{
						this.detailBodyText.SetText(objective.fullDescription(base.activePlayer, true));
					}
					if (!string.IsNullOrEmpty(objective.assignedIllustrationResource))
					{
						GameControl.assetLoader.LoadAssetForImageAssignment(objective.assignedIllustrationResource, this.detailImage);
						this.factionIconPanel.SetActive(false);
						this.detailImageContainer.SetActive(true);
						return;
					}
					this.factionIconPanel.SetActive(true);
					this.detailImageContainer.SetActive(false);
					return;
				}
			}
		}

		// Token: 0x040039D6 RID: 14806
		public TMP_Text objectivesPanelHeader;

		// Token: 0x040039D7 RID: 14807
		public TMP_Text listContainerHeader;

		// Token: 0x040039D8 RID: 14808
		public TMP_Text detailContainerHeader;

		// Token: 0x040039D9 RID: 14809
		public GameObject factionIconPanel;

		// Token: 0x040039DA RID: 14810
		public Image factionIcon;

		// Token: 0x040039DB RID: 14811
		public Image factionGradient;

		// Token: 0x040039DC RID: 14812
		public GameObject detailImageContainer;

		// Token: 0x040039DD RID: 14813
		public Image detailImage;

		// Token: 0x040039DE RID: 14814
		public TMP_Text detailHeader;

		// Token: 0x040039DF RID: 14815
		public TMP_Text detailCategory;

		// Token: 0x040039E0 RID: 14816
		public TMP_Text detailBodyText;

		// Token: 0x040039E1 RID: 14817
		public RectTransform objectiveDetailPanel;

		// Token: 0x040039E2 RID: 14818
		public VerticalLayoutGroup objectiveDetailPanelVLG;

		// Token: 0x040039E3 RID: 14819
		public RectTransform headerGradient;

		// Token: 0x040039E4 RID: 14820
		public RectTransform detailContainer;

		// Token: 0x040039E5 RID: 14821
		public Canvas primaryCanvas;

		// Token: 0x040039E6 RID: 14822
		public ListManagerBase objectivesList;

		// Token: 0x040039E7 RID: 14823
		public UITutorialController objectivesTutorialController;
	}
}
