using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000878 RID: 2168
	public class IntelScreenController : CanvasControllerBase, IInfoScreen, ICanvas
	{
		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x060050CB RID: 20683 RVA: 0x002342B5 File Offset: 0x002324B5
		public static IntelScreenController Singleton
		{
			get
			{
				return World.Active.GetExistingManager<CanvasManager>().GetInfoScreen<IntelScreenController>();
			}
		}

		// Token: 0x060050CC RID: 20684 RVA: 0x002342C8 File Offset: 0x002324C8
		public override void Initialize()
		{
			base.Initialize();
			this.headerText.SetText(Loc.T("UI.Intel.Header"));
			this.globalPublicOpinionHeader.SetText(Loc.T("UI.Intel.PublicOpinionHeader"));
			this.globalCommodityPricesHeader.SetText(Loc.T("UI.Intel.CommodityPricesHeader"));
			this.globalCommodityPricesHeaderDescription.SetText(Loc.T("UI.Intel.Prices"));
			this.globalEnvironmentalDamageHeader.SetText(Loc.T("UI.Intel.EnvironmentHeader"));
			this.globalDataHeader.SetText(Loc.T("UI.Intel.GlobalDataHeader"));
			this.alienTabText.SetText(Loc.T("UI.Intel.AlienTabText"));
			this.factionTabText.SetText(Loc.T("UI.Intel.FactionTabText"));
			this.globalTabText.SetText(Loc.T("UI.Intel.GlobalTabText"));
			this.spaceBodyTabText.SetText(Loc.T("UI.Intel.SpaceBodies"));
			this.habSiteTabText.SetText(Loc.T("UI.Intel.HabSiteTabText"));
			this.transferPlannerTabText.SetText(Loc.T("UI.Intel.TransferPlannerHeader"));
			this.filterProspectedText.SetText(Loc.T("UI.Intel.FilterProspected"));
			this.globalWarsHeader.SetText(Loc.T("UI.Intel.WarsHeader"));
			this.alienCouncilorsHeaderText.SetText(Loc.T("UI.Intel.AlienCouncilorsHeader"));
			this.alienEventsHeaderText.SetText(Loc.T("UI.Intel.AlienEventsHeader"));
			this.alienSitesHeaderText.SetText(Loc.T("UI.Intel.AlienAssetsHeader"));
			this.alienFleetsHeaderText.SetText(Loc.T("UI.Intel.AlienFleetsHeader"));
			this.alienHabsHeaderText.SetText(Loc.T("UI.Intel.AlienHabsHeader"));
			this.spacebodyHeaderName.SetText(Loc.T("UI.Nations.Name"));
			this.spacebodyHeaderDescription.SetText(Loc.T("UI.Intel.Spacebody.Description"));
			this.spacebodyHeaderMiningDescription.SetText(Loc.T("UI.Intel.Spacebody.MiningDescription"));
			this.spacebodyHeaderOrbit.SetText(Loc.T("UI.Intel.Spacebody.Orbit"));
			this.spacebodyHeaderDimensions.SetText(Loc.T("UI.Intel.Spacebody.Dimensions"));
			this.spacebodyLaunchWindowHeader.SetText(Loc.T("UI.Intel.EarthLaunchWindow"));
			this.spaceBodyTagWindowHeader.SetText(Loc.T("UI.Intel.SpaceBody.TagWindowHeader"));
			this.habSiteLaunchWindowHeader.SetText(Loc.T("UI.Intel.EarthLaunchWindow"));
			this.habSiteHeaderName.SetText(Loc.T("UI.Nations.Name"));
			this.basesHeaderName.SetText(Loc.T("UI.Habs.BasesHeader"));
			this.stationsHeaderName.SetText(Loc.T("UI.Habs.StationsHeader"));
			this.habSiteHeaderDescription.SetText(Loc.T("UI.Intel.Spacebody.MiningDescription"));
			this.habSiteHeaderSpacebodyName.SetText(Loc.T("UI.Intel.HabSite.Spacebody"));
			this.habSiteHeaderHabName.SetText(Loc.T("UI.Intel.HabSite.HabName"));
			this.globalIdeologyPortions[0].fillAmount = 1f;
			this.globalIdeologyPortions[0].color = new Color(0.14117648f, 0.19215687f, 0.23137255f);
			this.globalIdeologyPortions[0].enabled = true;
			for (int i = 1; i < this.globalIdeologyPortions.Count; i++)
			{
				this.globalIdeologyPortions[i].enabled = false;
			}
			this.globalAtrocitiesHeader.SetText(Loc.T("UI.Intel.AtrocitiesHeader"));
			TIFactionState[] array = GameStateManager.AllHumanFactions();
			this.atrocitiesGrid.SetListSize<IntelAtrocitiesGridItemController>(array.Length, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.atrocitiesGrid.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__134.<>p__0 == null)
					{
						IntelScreenController.<>o__134.<>p__0 = CallSite<Func<CallSite, object, IntelAtrocitiesGridItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelAtrocitiesGridItemController), typeof(IntelScreenController)));
					}
					IntelScreenController.<>o__134.<>p__0.Target(IntelScreenController.<>o__134.<>p__0, enumerator.Current).InitListItem(array[num++]);
				}
			}
			Func<IntelAtrocitiesGridItemController, IComparable> func = (IntelAtrocitiesGridItemController gridItem) => gridItem.faction.atrocities;
			this.atrocitiesGrid.transform.SortChildren<IntelAtrocitiesGridItemController>(func, false);
			int num2 = 0;
			this.globalPublicOpinionList.SetListSize<PublicOpinionListItemController>(array.Length + 1, false, false);
			this.enviroTip.SetDelegate("BodyText", () => Loc.T("UI.Nation.GHGChangeHeader"));
			NationInfoController.SetGHGTableTipDelegates(this.enviroTip);
			using (IEnumerator<object> enumerator = this.globalPublicOpinionList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__134.<>p__1 == null)
					{
						IntelScreenController.<>o__134.<>p__1 = CallSite<Func<CallSite, object, PublicOpinionListItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PublicOpinionListItemController), typeof(IntelScreenController)));
					}
					PublicOpinionListItemController publicOpinionListItemController = IntelScreenController.<>o__134.<>p__1.Target(IntelScreenController.<>o__134.<>p__1, enumerator.Current);
					if (num2 < array.Length)
					{
						publicOpinionListItemController.InitListItem(array[num2], array[num2].ideology.ideology);
					}
					else
					{
						publicOpinionListItemController.InitListItem(null, FactionIdeology.Undecided);
					}
					num2++;
				}
			}
			this.PopulatePermanentDropdowns();
			this.factionTab.gameObject.SetActive(true);
			this.alienTab.gameObject.SetActive(true);
			this.globalTab.gameObject.SetActive(true);
			this.spaceBodyTab.gameObject.SetActive(true);
			this.transferTab.gameObject.SetActive(true);
			this.leaderBioPanelObject.SetActive(false);
			this.leaderBioDimmerObject.SetActive(false);
			this.UpdateActivePlayerUIElements(true);
			this.sitesTabButtonObject.SetActive(false);
		}

		// Token: 0x060050CD RID: 20685 RVA: 0x00234870 File Offset: 0x00232A70
		public void SetSpacebodyListModelData()
		{
			this.spacebodyModels.Clear();
			for (int i = 0; i < this.allSpacebodies.Count; i++)
			{
				IntelScreenSpacebodyListItemModel intelScreenSpacebodyListItemModel = new IntelScreenSpacebodyListItemModel();
				IntelScreenSpacebodyListItem_Data intelScreenSpacebodyListItem_Data = new IntelScreenSpacebodyListItem_Data
				{
					controller = this,
					showInList = true
				};
				intelScreenSpacebodyListItem_Data.SetData(this.allSpacebodies[i]);
				intelScreenSpacebodyListItemModel.IntelScreenSpacebodyListItemData = intelScreenSpacebodyListItem_Data;
				this.spacebodyModels.Add(intelScreenSpacebodyListItemModel);
			}
		}

		// Token: 0x060050CE RID: 20686 RVA: 0x002348DD File Offset: 0x00232ADD
		public void UpdateSpaceBodyListModelData()
		{
			this.spacebodyListAdapter.SetItems(this.spacebodyModels);
		}

		// Token: 0x060050CF RID: 20687 RVA: 0x002348F0 File Offset: 0x00232AF0
		public void UpdateSpaceBodyListSortTag()
		{
			if (this.currentSpaceSort == SortSpaceDataBy.Tag)
			{
				this.sortAscend = !this.sortAscend;
				this.UpdateSpaceBodySort();
				this.sortAscend = !this.sortAscend;
			}
		}

		// Token: 0x060050D0 RID: 20688 RVA: 0x00234920 File Offset: 0x00232B20
		public void SetHabSiteListModelData()
		{
			this.habSiteModels.Clear();
			List<TIHabSiteState> list = new List<TIHabSiteState>();
			list = GameControl.control.activePlayer.ProspectedSpaceBodies().SelectMany<TISpaceBodyState, TIHabSiteState>((TISpaceBodyState x) => x.habSites).ToList<TIHabSiteState>();
			for (int i = 0; i < list.Count; i++)
			{
				IntelScreenHabSiteListItemModel intelScreenHabSiteListItemModel = new IntelScreenHabSiteListItemModel();
				IntelScreenHabSiteListItem_Data intelScreenHabSiteListItem_Data = new IntelScreenHabSiteListItem_Data();
				intelScreenHabSiteListItem_Data.controller = this;
				intelScreenHabSiteListItem_Data.showInList = true;
				intelScreenHabSiteListItem_Data.SetData(list[i]);
				intelScreenHabSiteListItemModel.IntelScreenHabSiteListItemData = intelScreenHabSiteListItem_Data;
				this.habSiteModels.Add(intelScreenHabSiteListItemModel);
			}
		}

		// Token: 0x060050D1 RID: 20689 RVA: 0x002349C2 File Offset: 0x00232BC2
		public void UpdateHabSiteListModelData()
		{
			this.habSiteListAdapter.SetItems(this.habSiteModels);
		}

		// Token: 0x060050D2 RID: 20690 RVA: 0x002349D5 File Offset: 0x00232BD5
		public void UpdateHabSiteListSortTag()
		{
			if (this.currentHabSiteSort == SortSpaceDataBy.Tag)
			{
				this.UpdateHabSiteSort();
			}
		}

		// Token: 0x060050D3 RID: 20691 RVA: 0x002349E8 File Offset: 0x00232BE8
		public override void UpdateActivePlayerUIElements(bool startup)
		{
			List<TIFactionState> list = (from x in GameStateManager.AllHumanFactions()
				where x != base.activePlayer
				select x).ToList<TIFactionState>();
			this.habSiteTab.gameObject.SetActive(base.activePlayer.ProspectedSpaceBodies().Count > 0);
			this.factionsList.SetListSize<IntelFactionGridItemController>(list.Count, false, false);
			this.factionListControllers.Clear();
			int num = 0;
			using (IEnumerator<object> enumerator = this.factionsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__141.<>p__0 == null)
					{
						IntelScreenController.<>o__141.<>p__0 = CallSite<Func<CallSite, object, IntelFactionGridItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelFactionGridItemController), typeof(IntelScreenController)));
					}
					IntelFactionGridItemController intelFactionGridItemController = IntelScreenController.<>o__141.<>p__0.Target(IntelScreenController.<>o__141.<>p__0, enumerator.Current);
					intelFactionGridItemController.Initialize(list[num++], this);
					this.factionListControllers.Add(intelFactionGridItemController);
					intelFactionGridItemController.Refresh();
				}
			}
			if (!startup)
			{
				using (IEnumerator<object> enumerator = this.factionsList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (IntelScreenController.<>o__141.<>p__1 == null)
						{
							IntelScreenController.<>o__141.<>p__1 = CallSite<Func<CallSite, object, IntelFactionGridItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelFactionGridItemController), typeof(IntelScreenController)));
						}
						IntelScreenController.<>o__141.<>p__1.Target(IntelScreenController.<>o__141.<>p__1, enumerator.Current).factionTabbedPaneManager.ClearActiveTab();
					}
				}
			}
		}

		// Token: 0x060050D4 RID: 20692 RVA: 0x00234B74 File Offset: 0x00232D74
		private void PopulatePermanentDropdowns()
		{
			this.OverrideDropdownMultiselectLabels();
			List<TIFactionState> list = (from x in GameStateManager.AllFactions()
				orderby x == GameControl.control.activePlayer descending, x.IsAlienFaction
				select x).ToList<TIFactionState>();
			this.factionsDropdowns[0].captionText.SetText(Loc.T("UI.Habs.SelectFaction"));
			this.factionsDropdowns[1].captionText.SetText(Loc.T("UI.Habs.SelectFaction"));
			this.factionsDropdowns[0].ClearOptions();
			this.factionsDropdowns[1].ClearOptions();
			this.factionDropdownLookup = new Dictionary<int, TIFactionState>();
			TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData
			{
				text = Loc.T("UI.Habs.AllFactions")
			};
			this.factionsDropdowns[0].options.Add(optionData);
			this.factionsDropdowns[1].options.Add(optionData);
			this.factionDropdownLookup.Add(0, null);
			TMP_Dropdown.OptionData optionData2 = new TMP_Dropdown.OptionData
			{
				text = Loc.T("UI.Habs.AllHumanFactions")
			};
			this.factionsDropdowns[0].options.Add(optionData2);
			this.factionsDropdowns[1].options.Add(optionData2);
			this.factionDropdownLookup.Add(1, null);
			TMP_Dropdown.OptionData optionData3 = new TMP_Dropdown.OptionData
			{
				text = Loc.T("UI.Intel.NoFactionPresence")
			};
			this.factionsDropdowns[0].options.Add(optionData3);
			this.factionsDropdowns[1].options.Add(optionData3);
			this.factionDropdownLookup.Add(2, null);
			TMP_Dropdown.OptionData optionData4 = new TMP_Dropdown.OptionData
			{
				text = base.activePlayer.displayNameCapitalizedWithColor,
				image = base.activePlayer.factionIcon64UI
			};
			this.factionsDropdowns[0].options.Add(optionData4);
			this.factionsDropdowns[1].options.Add(optionData4);
			this.factionDropdownLookup.Add(3, base.activePlayer);
			int num = 4;
			foreach (TIFactionState tifactionState in list)
			{
				if (tifactionState != base.activePlayer)
				{
					TMP_Dropdown.OptionData optionData5 = new TMP_Dropdown.OptionData
					{
						text = tifactionState.displayNameCapitalizedWithColor,
						image = tifactionState.factionIcon64UI
					};
					this.factionsDropdowns[0].options.Add(optionData5);
					this.factionsDropdowns[1].options.Add(optionData5);
					this.factionDropdownLookup.Add(num++, tifactionState);
				}
			}
			this.locationDropdowns_High[0].captionText.SetText(Loc.T("UI.Habs.SelectLocation"));
			this.locationDropdowns_High[1].captionText.SetText(Loc.T("UI.Habs.SelectLocation"));
			this.locationDropdowns_High[0].ClearOptions();
			this.locationDropdowns_High[1].ClearOptions();
			num = 0;
			this.highLocationDropdownLookup = new Dictionary<int, TISpaceBodyState>();
			foreach (string text in TargetSelectionTool.primaryNavigatorBodyTemplateNames)
			{
				TISpaceBodyState tispaceBodyState = GameStateManager.FindByTemplate<TISpaceBodyState>(text, false);
				if (tispaceBodyState != null)
				{
					TMP_Dropdown.OptionData optionData6 = new TMP_Dropdown.OptionData();
					switch (tispaceBodyState.objectType)
					{
					case SpaceObjectType.Star:
						continue;
					default:
						optionData6.text = tispaceBodyState.displayName;
						break;
					case SpaceObjectType.DwarfPlanet:
					case SpaceObjectType.Asteroid:
					case SpaceObjectType.Comet:
						if (GameStateManager.InnerSystemAsteroids(true).Contains(tispaceBodyState))
						{
							optionData6.text = Loc.T("UI.Habs.InnerSystemAsteroids");
						}
						else if (GameStateManager.InnerAsteroidBelt(true).Contains(tispaceBodyState))
						{
							optionData6.text = Loc.T("UI.Habs.InnerBelt");
						}
						else if (GameStateManager.MidAsteroidBelt(true).Contains(tispaceBodyState))
						{
							optionData6.text = Loc.T("UI.Habs.MidBelt");
						}
						else if (GameStateManager.OuterAsteroidBelt(true).Contains(tispaceBodyState))
						{
							optionData6.text = Loc.T("UI.Habs.FarBelt");
						}
						else if (GameStateManager.Centaurs(true).Contains(tispaceBodyState))
						{
							optionData6.text = Loc.T("UI.Habs.Centaurs");
						}
						else if (GameStateManager.KuiperBeltObjects(true).Contains(tispaceBodyState))
						{
							optionData6.text = Loc.T("UI.Habs.KBO");
						}
						else
						{
							optionData6.text = Loc.T("UI.Habs.Other");
						}
						break;
					}
					optionData6.image = tispaceBodyState.icon;
					this.locationDropdowns_High[0].options.Add(optionData6);
					this.locationDropdowns_High[1].options.Add(optionData6);
					this.highLocationDropdownLookup.Add(num++, tispaceBodyState);
				}
			}
		}

		// Token: 0x060050D5 RID: 20693 RVA: 0x002350B0 File Offset: 0x002332B0
		private void OverrideDropdownMultiselectLabels()
		{
			Type typeFromHandle = typeof(TMP_Dropdown);
			FieldInfo field = typeFromHandle.GetField("k_NothingOption", BindingFlags.Static | BindingFlags.NonPublic);
			FieldInfo field2 = typeFromHandle.GetField("k_EverythingOption", BindingFlags.Static | BindingFlags.NonPublic);
			FieldInfo field3 = typeFromHandle.GetField("k_MixedOption", BindingFlags.Static | BindingFlags.NonPublic);
			TMP_Dropdown.OptionData optionData = ((field != null) ? field.GetValue(null) : null) as TMP_Dropdown.OptionData;
			if (optionData != null)
			{
				optionData.text = Loc.T("UI.Habs.NoLocations");
			}
			TMP_Dropdown.OptionData optionData2 = ((field2 != null) ? field2.GetValue(null) : null) as TMP_Dropdown.OptionData;
			if (optionData2 != null)
			{
				optionData2.text = Loc.T("UI.Habs.AllLocations");
			}
			TMP_Dropdown.OptionData optionData3 = ((field3 != null) ? field3.GetValue(null) : null) as TMP_Dropdown.OptionData;
			if (optionData3 != null)
			{
				optionData3.text = Loc.T("UI.Habs.MixedLocations");
			}
		}

		// Token: 0x060050D6 RID: 20694 RVA: 0x00235164 File Offset: 0x00233364
		public override void Show()
		{
			base.Show();
			if (!GameControl.control.skirmishMode)
			{
				this.allSpacebodies = (from n in GameStateManager.AllSpaceBodies()
					where n.objectType != SpaceObjectType.Star
					select n).ToList<TISpaceBodyState>();
				this.SetSpacebodyListModelData();
			}
			this.tabManager.Toggle(this.factionTab);
			this.ShowFactionTabUITutorial();
			this.RefreshAll();
		}

		// Token: 0x060050D7 RID: 20695 RVA: 0x002351DC File Offset: 0x002333DC
		public override void Hide()
		{
			this.CleanUpDisplay();
			this.TransferPlanner.OnNextClose = null;
			this.alienTabUITutorialController.HideTutorial();
			this.factionTabUITutorialController.HideTutorial();
			this.globalTabUITutorialController.HideTutorial();
			this.spaceTabUITutorialController.HideTutorial();
			this.transferPlannerUITutorialController.HideTutorial();
			this.prospectingUITutorialController.HideTutorial();
			base.Hide();
		}

		// Token: 0x060050D8 RID: 20696 RVA: 0x00235244 File Offset: 0x00233444
		public void RefreshAll()
		{
			this.cachedKnownStationsList = base.activePlayer.KnownHabs;
			this.cachedKnownHabsList = base.activePlayer.KnownHabs;
			if (base.activePlayer.ProspectedSpaceBodies().Count > 0)
			{
				this.habSiteTab.gameObject.SetActive(true);
				this.sitesTabButtonObject.SetActive(true);
			}
			else
			{
				this.habSiteTab.gameObject.SetActive(false);
				this.sitesTabButtonObject.SetActive(false);
			}
			this.RefreshActiveTab(true);
		}

		// Token: 0x060050D9 RID: 20697 RVA: 0x002352C9 File Offset: 0x002334C9
		public override void Refresh()
		{
			if (!base.Paused && TIFrameCounter.FrameCount % 2999 == 0)
			{
				this.RefreshActiveTab(false);
			}
		}

		// Token: 0x060050DA RID: 20698 RVA: 0x002352E7 File Offset: 0x002334E7
		public void CloseInfoScreen(bool toggle = false)
		{
			this.CleanUpDisplay();
			base.canvasManager.HideInfoScreen<IntelScreenController>(toggle);
		}

		// Token: 0x060050DB RID: 20699 RVA: 0x002352FB File Offset: 0x002334FB
		public override void UpdateUIScaling()
		{
			base.UpdateUIScaling();
			this.primaryPanelTransform.anchoredPosition = new Vector2(0f, (float)((base.VerticalScaleValueLimit() >= 940f) ? (-100) : (-85)));
		}

		// Token: 0x060050DC RID: 20700 RVA: 0x0023532C File Offset: 0x0023352C
		public void RefreshActiveTab(bool includingSpaceBodies)
		{
			if (this.tabManager.activeTab == this.alienTab)
			{
				this.RefreshAlienTab();
				return;
			}
			if (this.tabManager.activeTab == this.factionTab)
			{
				this.RefreshFactionTab();
				return;
			}
			if (this.tabManager.activeTab == this.globalTab)
			{
				this.RefreshGlobalTab();
				return;
			}
			if (this.tabManager.activeTab == this.spaceBodyTab && includingSpaceBodies)
			{
				this.RefreshSpaceBodies();
				return;
			}
			if (this.tabManager.activeTab == this.habSiteTab)
			{
				this.RefreshHabSites();
			}
		}

		// Token: 0x060050DD RID: 20701 RVA: 0x002353D8 File Offset: 0x002335D8
		public void ForceActiveTab(TIGameState stateForTab)
		{
			if (stateForTab is TIGlobalValuesState)
			{
				if (this.tabManager.activeTab != this.globalTab)
				{
					this.tabManager.Toggle(this.globalTab);
				}
				this.RefreshActiveTab(false);
				return;
			}
			if (!stateForTab.isFactionState)
			{
				if (stateForTab.isSpaceObjectState)
				{
					if (this.tabManager.activeTab != this.spaceBodyTab)
					{
						this.tabManager.Toggle(this.spaceBodyTab);
					}
					this.RefreshActiveTab(true);
				}
				return;
			}
			if (stateForTab.ref_faction.IsAlienFaction)
			{
				if (this.tabManager.activeTab != this.alienTab)
				{
					this.tabManager.Toggle(this.alienTab);
				}
				this.RefreshActiveTab(false);
				return;
			}
			if (this.tabManager.activeTab != this.factionTab)
			{
				this.tabManager.Toggle(this.factionTab);
			}
			this.RefreshActiveTab(false);
		}

		// Token: 0x060050DE RID: 20702 RVA: 0x002354CD File Offset: 0x002336CD
		public void Close()
		{
			this.HideTutorials();
			if (this.OnExit != null)
			{
				this.OnExit();
			}
			this.CloseInfoScreen(false);
		}

		// Token: 0x060050DF RID: 20703 RVA: 0x002354EF File Offset: 0x002336EF
		public void OnExitButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseLarge", false, false);
			this.Close();
		}

		// Token: 0x060050E0 RID: 20704 RVA: 0x00235503 File Offset: 0x00233703
		public void OnCloseAndPlayButtonSelected()
		{
			this.OnExitButtonClicked();
			base.gameTime.Play();
		}

		// Token: 0x060050E1 RID: 20705 RVA: 0x00235518 File Offset: 0x00233718
		public void CleanUpDisplay()
		{
			if (this.tabManager != null && this.tabManager.activeTab != null)
			{
				this.tabManager.Toggle(this.tabManager.activeTab);
			}
			if (this.leaderBioPanelObject.activeSelf)
			{
				this.leaderBioPanelObject.SetActive(false);
				this.leaderBioDimmerObject.SetActive(false);
			}
		}

		// Token: 0x060050E2 RID: 20706 RVA: 0x00235584 File Offset: 0x00233784
		public void RefreshFactionTab()
		{
			using (IEnumerator<object> enumerator = this.factionsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__158.<>p__0 == null)
					{
						IntelScreenController.<>o__158.<>p__0 = CallSite<Func<CallSite, object, IntelFactionGridItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelFactionGridItemController), typeof(IntelScreenController)));
					}
					IntelScreenController.<>o__158.<>p__0.Target(IntelScreenController.<>o__158.<>p__0, enumerator.Current).Refresh();
				}
			}
		}

		// Token: 0x060050E3 RID: 20707 RVA: 0x00235610 File Offset: 0x00233810
		public void RefreshGlobalTab()
		{
			Dictionary<FactionIdeology, float> globalPublicOpinionProportions = TIGlobalValuesState.GlobalValues.GetGlobalPublicOpinionProportions();
			float num = globalPublicOpinionProportions[FactionIdeology.Undecided];
			int num2 = 1;
			foreach (FactionIdeology factionIdeology in from x in globalPublicOpinionProportions.Keys
				where x != FactionIdeology.Undecided
				select x into y
				orderby TIFactionIdeologyTemplate.GetIdeologyTemplate(y).sortOrder descending
				select y)
			{
				this.globalIdeologyPortions[num2].color = TIFactionIdeologyTemplate.GetFactionByIdeology(factionIdeology).template.color;
				this.globalIdeologyPortions[num2].fillAmount = 1f - num;
				this.globalIdeologyPortions[num2++].enabled = true;
				num += globalPublicOpinionProportions[factionIdeology];
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (TIFactionIdeologyTemplate tifactionIdeologyTemplate in GameStateManager.ActiveHumanIdeologies())
			{
				if (tifactionIdeologyTemplate.undecided)
				{
					stringBuilder.AppendLine(Loc.T("UI.Nation.PublicOpinionLineNoFaction", new object[]
					{
						GameStateManager.UndecidedIdeology().ideologyStrPublicOpinion,
						globalPublicOpinionProportions[tifactionIdeologyTemplate.ideology].ToPercent("P0"),
						string.Empty
					}));
				}
				else
				{
					TIFactionState factionByIdeologyTemplate = TIFactionIdeologyTemplate.GetFactionByIdeologyTemplate(tifactionIdeologyTemplate);
					stringBuilder.AppendLine(Loc.T("UI.Nation.PublicOpinionLineFaction", new object[]
					{
						factionByIdeologyTemplate.ideology.ideologyStrPublicOpinion,
						factionByIdeologyTemplate.template.inlineColorString,
						factionByIdeologyTemplate.displayName,
						globalPublicOpinionProportions[tifactionIdeologyTemplate.ideology].ToPercent("P0"),
						string.Empty
					}));
				}
			}
			this.globalPublicOpinionBreakdown.SetText(stringBuilder.ToString());
			stringBuilder.Clear();
			using (IEnumerator<object> enumerator3 = this.globalPublicOpinionList.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					if (IntelScreenController.<>o__159.<>p__0 == null)
					{
						IntelScreenController.<>o__159.<>p__0 = CallSite<Func<CallSite, object, PublicOpinionListItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PublicOpinionListItemController), typeof(IntelScreenController)));
					}
					PublicOpinionListItemController publicOpinionListItemController = IntelScreenController.<>o__159.<>p__0.Target(IntelScreenController.<>o__159.<>p__0, enumerator3.Current);
					publicOpinionListItemController.UpdateListItem(globalPublicOpinionProportions[publicOpinionListItemController.ideology].ToPercent("P0"));
				}
			}
			TIGlobalValuesState tiglobalValuesState = GameStateManager.GlobalValues();
			int num3 = base.gameTime.currentTime.month - 1;
			this.globalEnvironmentalDamage_GTA.SetText(Loc.T("UI.Intel.GlobalTemperatureAnomaly", new object[]
			{
				TIUtilities.ForceValueSign(tiglobalValuesState.temperatureAnomaly_C, false, false, ""),
				TIUtilities.ForceValueSign(tiglobalValuesState.temperatureAnomaly_F, false, false, "")
			}));
			this.globalEnvironmentalDamage_GSLA.SetText(Loc.T("UI.Intel.GlobalSeaLevelAnomaly", new object[] { TIUtilities.ForceValueSign(tiglobalValuesState.globalSeaLevelAnomaly_cm, false, false, "") }));
			TMP_Text tmp_Text = this.globalEnvironmentalDamage_MAGDPI;
			string text = "UI.Intel.MeanAnnualGDPImpact";
			object[] array = new object[1];
			array[0] = TINationState.MeanAnnualGDPDamage(tiglobalValuesState.temperatureAnomaly_C, GameStateManager.AllExtantNations().Average<TINationState>((TINationState x) => x.inequality)).ToPercent("P2").Replace(" ", "");
			tmp_Text.SetText(Loc.T(text, array));
			this.globalEnvironmentalDamage_ACD.SetText(Loc.T("UI.Intel.GlobalCarbonDioxide"));
			this.globalEnvironmentalDamage_ACDC.SetText(Loc.T("UI.Intel.CurrentTemperatureImpact", new object[]
			{
				tiglobalValuesState.earthAtmosphericCO2_ppm.ToString("N2"),
				TIUtilities.ForceValueSign(tiglobalValuesState.temperatureAnomalyCO2_C, false, false, "")
			}));
			this.globalEnvironmentalDamage_ACDS.SetText(Loc.T("UI.Intel.SafeGreenhouseGasLevel", new object[] { 325.68f.ToString("N2") }));
			this.globalEnvironmentalDamage_ACDY.transform.parent.gameObject.SetActive(tiglobalValuesState.pastEarthAtmosphericCO2_ppm[num3] > 0f);
			if (tiglobalValuesState.pastEarthAtmosphericCO2_ppm[num3] > 0f)
			{
				this.globalEnvironmentalDamage_ACDY.SetText(Loc.T("UI.Intel.PreviousTemperatureImpact", new object[] { tiglobalValuesState.pastEarthAtmosphericCO2_ppm[num3].ToString("N2") }));
			}
			this.globalEnvironmentalDamage_AM.SetText(Loc.T("UI.Intel.GlobalMethane"));
			this.globalEnvironmentalDamage_AMC.SetText(Loc.T("UI.Intel.CurrentTemperatureImpact", new object[]
			{
				tiglobalValuesState.earthAtmosphericCH4_ppm.ToString("N2"),
				TIUtilities.ForceValueSign(tiglobalValuesState.temperatureAnomalyCH4_C, false, false, "")
			}));
			this.globalEnvironmentalDamage_AMS.SetText(Loc.T("UI.Intel.SafeGreenhouseGasLevel", new object[] { 1.3f.ToString("N2") }));
			this.globalEnvironmentalDamage_AMY.transform.parent.gameObject.SetActive(tiglobalValuesState.pastEarthAtmosphericCH4_ppm[num3] > 0f);
			if (tiglobalValuesState.pastEarthAtmosphericCH4_ppm[num3] > 0f)
			{
				this.globalEnvironmentalDamage_AMY.SetText(Loc.T("UI.Intel.PreviousTemperatureImpact", new object[] { tiglobalValuesState.pastEarthAtmosphericCH4_ppm[num3].ToString("N2") }));
			}
			this.globalEnvironmentalDamage_ANO.SetText(Loc.T("UI.Intel.GlobalNitrousOxide"));
			this.globalEnvironmentalDamage_ANOC.SetText(Loc.T("UI.Intel.CurrentTemperatureImpact", new object[]
			{
				tiglobalValuesState.earthAtmosphericN2O_ppm.ToString("N2"),
				TIUtilities.ForceValueSign(tiglobalValuesState.temperatureAnomalyN2O_C, false, false, "")
			}));
			this.globalEnvironmentalDamage_ANOS.SetText(Loc.T("UI.Intel.SafeGreenhouseGasLevel", new object[] { 0.29f.ToString("N2") }));
			this.globalEnvironmentalDamage_ANOY.transform.parent.gameObject.SetActive(tiglobalValuesState.pastEarthAtmosphericN2O_ppm[num3] > 0f);
			if (tiglobalValuesState.pastEarthAtmosphericN2O_ppm[num3] > 0f)
			{
				this.globalEnvironmentalDamage_ANOY.SetText(Loc.T("UI.Intel.PreviousTemperatureImpact", new object[] { tiglobalValuesState.pastEarthAtmosphericN2O_ppm[num3].ToString("N2") }));
			}
			this.globalEnvironmentalDamage_ESA.SetText(Loc.T("UI.Intel.StratosphericAerosols"));
			this.globalEnvironmentalDamage_ESAC.SetText(Loc.T("UI.Intel.CurrentTemperatureImpact", new object[]
			{
				TIUtilities.FormatSmallNumber(tiglobalValuesState.stratosphericAerosols_ppm, 7, 2, true, false),
				TIUtilities.ForceValueSign(tiglobalValuesState.temperatureAnomalyStratosphericAerosols_C, false, false, "")
			}));
			this.globalCommodityPricesText_Water.SetText(Loc.T("UI.Intel.NonSellableResource", new object[]
			{
				TemplateManager.global.waterInlineSpritePath,
				Loc.T("UI.Global.Water"),
				TemplateManager.global.moneyInlineSpritePath,
				TIUtilities.FormatBigOrSmallNumber(tiglobalValuesState.GetPurchaseResourceMarketValue(FactionResource.Water), 1, 7, 0, false, false)
			}));
			this.globalCommodityPricesText_Volatiles.SetText(Loc.T("UI.Intel.NonSellableResource", new object[]
			{
				TemplateManager.global.volatilesInlineSpritePath,
				Loc.T("UI.Global.Volatiles"),
				TemplateManager.global.moneyInlineSpritePath,
				TIUtilities.FormatBigOrSmallNumber(tiglobalValuesState.GetPurchaseResourceMarketValue(FactionResource.Volatiles), 1, 7, 0, false, false)
			}));
			this.globalCommodityPricesText_Metals.SetText(Loc.T("UI.Intel.SellableResource", new object[]
			{
				TemplateManager.global.metalsInlineSpritePath,
				Loc.T("UI.Global.Metals"),
				TemplateManager.global.moneyInlineSpritePath,
				TIUtilities.FormatBigOrSmallNumber(tiglobalValuesState.GetPurchaseResourceMarketValue(FactionResource.Metals), 1, 7, 0, false, false),
				TIUtilities.FormatBigOrSmallNumber(tiglobalValuesState.GetModifiedResourceMarketValueForSelling(base.activePlayer, FactionResource.Metals), 1, 7, 0, false, false)
			}));
			this.globalCommodityPricesText_NobleMetals.SetText(Loc.T("UI.Intel.SellableResource", new object[]
			{
				TemplateManager.global.noblesInlineSpritePath,
				Loc.T("UI.Global.NobleMetals"),
				TemplateManager.global.moneyInlineSpritePath,
				TIUtilities.FormatBigOrSmallNumber(tiglobalValuesState.GetPurchaseResourceMarketValue(FactionResource.NobleMetals), 1, 7, 0, false, false),
				TIUtilities.FormatBigOrSmallNumber(tiglobalValuesState.GetModifiedResourceMarketValueForSelling(base.activePlayer, FactionResource.NobleMetals), 1, 7, 0, false, false)
			}));
			this.globalCommodityPricesText_Fissiles.SetText(Loc.T("UI.Intel.SellableResource", new object[]
			{
				TemplateManager.global.fissilesInlineSpritePath,
				Loc.T("UI.Global.Fissiles"),
				TemplateManager.global.moneyInlineSpritePath,
				TIUtilities.FormatBigOrSmallNumber(tiglobalValuesState.GetPurchaseResourceMarketValue(FactionResource.Fissiles), 1, 7, 0, false, false),
				TIUtilities.FormatBigOrSmallNumber(tiglobalValuesState.GetModifiedResourceMarketValueForSelling(base.activePlayer, FactionResource.Fissiles), 1, 7, 0, false, false)
			}));
			this.globalCommodityPricesText_Antimatter.transform.parent.gameObject.SetActive(base.activePlayer.UnlockedAntimatter);
			if (base.activePlayer.UnlockedAntimatter)
			{
				this.globalCommodityPricesText_Antimatter.SetText(Loc.T("UI.Intel.NonBuyableResource", new object[]
				{
					TemplateManager.global.antimatterInlineSpritePath,
					Loc.T("UI.Global.Antimatter"),
					TemplateManager.global.moneyInlineSpritePath,
					TIUtilities.FormatBigOrSmallNumber(tiglobalValuesState.GetModifiedResourceMarketValueForSelling(base.activePlayer, FactionResource.Antimatter), 1, 7, 0, false, false)
				}));
			}
			this.globalCommodityPricesText_Exotics.transform.parent.gameObject.SetActive(base.activePlayer.UnlockedExotics);
			if (base.activePlayer.UnlockedExotics)
			{
				this.globalCommodityPricesText_Exotics.SetText(Loc.T("UI.Intel.NonBuyableResource", new object[]
				{
					TemplateManager.global.exoticsInlineSpritePath,
					Loc.T("UI.Global.Exotics"),
					TemplateManager.global.moneyInlineSpritePath,
					TIUtilities.FormatBigOrSmallNumber(tiglobalValuesState.GetModifiedResourceMarketValueForSelling(base.activePlayer, FactionResource.Exotics), 1, 7, 0, false, false)
				}));
			}
			this.globalWarsList.SetListSize<IntelWarsListItemController>(tiglobalValuesState.interstateWars.Count, false, false);
			int num4 = 0;
			using (IEnumerator<object> enumerator3 = this.globalWarsList.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					if (IntelScreenController.<>o__159.<>p__1 == null)
					{
						IntelScreenController.<>o__159.<>p__1 = CallSite<Func<CallSite, object, IntelWarsListItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelWarsListItemController), typeof(IntelScreenController)));
					}
					IntelScreenController.<>o__159.<>p__1.Target(IntelScreenController.<>o__159.<>p__1, enumerator3.Current).SetListItem(tiglobalValuesState.interstateWars[num4++]);
				}
			}
			double num5 = (double)GameStateManager.AllRegions().Sum<TIRegionState>((TIRegionState x) => x.populationInMillions) * 1000000.0;
			double num6 = GameStateManager.AllNations().Sum<TINationState>((TINationState x) => x.GDP);
			double num7 = num6 / num5;
			int num8 = (from x in GameStateManager.IterateByClass<TIHabState>(false)
				where !x.IsAlien()
				select x).Sum<TIHabState>((TIHabState x) => x.crew);
			this.globalData_EarthPop.SetText(Loc.T("UI.Intel.GlobalDataEarthPop", new object[] { num5.ToString("N0") }));
			this.globalData_SpacePop.SetText(Loc.T("UI.Intel.GlobalDataSpacePop", new object[] { num8.ToString("N0") }));
			this.globalData_GDP.SetText(Loc.T("UI.Intel.GlobalDataGDP", new object[] { TIUtilities.FormatBigNumber(num6, 1, false) }));
			this.globalData_PerCapitaGDP.SetText(Loc.T("UI.Intel.GlobalDataPerCapitaGDP", new object[] { num7.ToString("N0") }));
			using (IEnumerator<object> enumerator3 = this.atrocitiesGrid.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					if (IntelScreenController.<>o__159.<>p__2 == null)
					{
						IntelScreenController.<>o__159.<>p__2 = CallSite<Func<CallSite, object, IntelAtrocitiesGridItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelAtrocitiesGridItemController), typeof(IntelScreenController)));
					}
					IntelAtrocitiesGridItemController intelAtrocitiesGridItemController = IntelScreenController.<>o__159.<>p__2.Target(IntelScreenController.<>o__159.<>p__2, enumerator3.Current);
					intelAtrocitiesGridItemController.SetListItem(intelAtrocitiesGridItemController.faction.atrocities == 0);
				}
			}
			this.atrocitiesGrid.transform.SortChildren<IntelAtrocitiesGridItemController>(new Func<IntelAtrocitiesGridItemController, IComparable>(IntelScreenController.<RefreshGlobalTab>g__Evaluate|159_5), false);
		}

		// Token: 0x060050E4 RID: 20708 RVA: 0x00236304 File Offset: 0x00234504
		public void RefreshSpaceBodies()
		{
			this.SetSpacebodyListModelData();
			this.UpdateSpaceBodySort();
			this.SetProbeAllButton();
		}

		// Token: 0x060050E5 RID: 20709 RVA: 0x00236318 File Offset: 0x00234518
		public void RefreshHabSites()
		{
			this.SetHabSiteListModelData();
			this.UpdateHabSiteSort();
		}

		// Token: 0x060050E6 RID: 20710 RVA: 0x00236328 File Offset: 0x00234528
		public void SetProbeAllButton()
		{
			LaunchAllProbeOperation launchAllProbeOperation = new LaunchAllProbeOperation();
			List<TIGameState> possibleTargets = launchAllProbeOperation.GetPossibleTargets(base.activePlayer, null);
			if (possibleTargets.Count > 0)
			{
				if (possibleTargets.Count > 1)
				{
					this.probeAllButtonText.SetText(Loc.T("UI.Intel.ProbeAll", new object[] { possibleTargets.Count.ToString("N0") }));
				}
				else
				{
					this.probeAllButtonText.SetText(Loc.T("UI.Intel.ProbeAllSingle", new object[] { possibleTargets.Count.ToString("N0") }));
				}
				TIResourcesCost tiresourcesCost = launchAllProbeOperation.ResourceCostOptions(base.activePlayer, null, base.activePlayer, false)[0];
				this.probeAllButtonCost.SetText(Loc.T("UI.Intel.ProbeAllCost", new object[] { tiresourcesCost.ToString("Relevant", false, false, base.activePlayer, false, FactionResource.None) }));
				this.probeAllButton.interactable = tiresourcesCost.CanAfford(base.activePlayer, 1f, null, float.PositiveInfinity);
				return;
			}
			this.probeAllButton.interactable = false;
			this.probeAllButtonText.SetText(Loc.T("UI.Intel.ProbeAllNone"));
			this.probeAllButtonCost.SetText(Loc.T("UI.Intel.ProbeAllCostNone"));
		}

		// Token: 0x060050E7 RID: 20711 RVA: 0x0023646C File Offset: 0x0023466C
		public void OnProbeAllClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/Game_SFX/Guns/trig_SFX_Missile_Launch", false, false);
			LaunchAllProbeOperation launchAllProbeOperation = new LaunchAllProbeOperation();
			TIResourcesCost tiresourcesCost = launchAllProbeOperation.ResourceCostOptions(base.activePlayer, null, base.activePlayer, false)[0];
			launchAllProbeOperation.OnOperationConfirm(base.activePlayer, launchAllProbeOperation.GetPossibleTargets(base.activePlayer, null)[0], tiresourcesCost, null);
			this.RefreshSpaceBodies();
			this.SetProbeAllButton();
		}

		// Token: 0x060050E8 RID: 20712 RVA: 0x002364D4 File Offset: 0x002346D4
		public void RefreshAlienTab()
		{
			List<CouncilorView> list = base.activePlayer.EverKnownCouncilors(GameStateManager.AlienFaction());
			this.alienCouncilorsList.SetListSize<IntelAlienCouncilorListItemController>(list.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.alienCouncilorsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__175.<>p__0 == null)
					{
						IntelScreenController.<>o__175.<>p__0 = CallSite<Func<CallSite, object, IntelAlienCouncilorListItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelAlienCouncilorListItemController), typeof(IntelScreenController)));
					}
					IntelScreenController.<>o__175.<>p__0.Target(IntelScreenController.<>o__175.<>p__0, enumerator.Current).UpdateListItem(list[num++]);
				}
			}
			List<TISpaceFleetState> list2 = (from x in base.activePlayer.KnownFleets
				where x.faction == GameStateManager.AlienFaction()
				orderby x.GetDisplayName(base.activePlayer)
				select x).ToList<TISpaceFleetState>();
			num = 0;
			this.alienFleetsList.SetListSize<IntelAlienFleetListItemController>(list2.Count, false, false);
			using (IEnumerator<object> enumerator = this.alienFleetsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__175.<>p__1 == null)
					{
						IntelScreenController.<>o__175.<>p__1 = CallSite<Func<CallSite, object, IntelAlienFleetListItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelAlienFleetListItemController), typeof(IntelScreenController)));
					}
					IntelScreenController.<>o__175.<>p__1.Target(IntelScreenController.<>o__175.<>p__1, enumerator.Current).UpdateListItem(list2[num++]);
				}
			}
			List<TIHabState> list3 = (from x in base.activePlayer.KnownHabs
				where x.faction == GameStateManager.AlienFaction()
				orderby x.displayName
				select x).ToList<TIHabState>();
			num = 0;
			this.alienHabsList.SetListSize<IntelAlienHabListItemController>(list3.Count, false, false);
			using (IEnumerator<object> enumerator = this.alienHabsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__175.<>p__2 == null)
					{
						IntelScreenController.<>o__175.<>p__2 = CallSite<Func<CallSite, object, IntelAlienHabListItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelAlienHabListItemController), typeof(IntelScreenController)));
					}
					IntelScreenController.<>o__175.<>p__2.Target(IntelScreenController.<>o__175.<>p__2, enumerator.Current).UpdateListItem(list3[num++]);
				}
			}
			List<TIRegionAlienEntityState> list4 = new List<TIRegionAlienEntityState>();
			list4.AddRange(from x in GameStateManager.AllAlienEntities()
				where x.VisibleToFaction(base.activePlayer)
				select x);
			num = 0;
			this.alienEarthAssetsList.SetListSize<IntelAlienEarthAssetListItemController>(list4.Count, false, false);
			using (IEnumerator<object> enumerator = this.alienEarthAssetsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__175.<>p__3 == null)
					{
						IntelScreenController.<>o__175.<>p__3 = CallSite<Func<CallSite, object, IntelAlienEarthAssetListItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelAlienEarthAssetListItemController), typeof(IntelScreenController)));
					}
					IntelScreenController.<>o__175.<>p__3.Target(IntelScreenController.<>o__175.<>p__3, enumerator.Current).UpdateListItem(list4[num++]);
				}
			}
			this.UpdateAlienEvents();
		}

		// Token: 0x060050E9 RID: 20713 RVA: 0x0023683C File Offset: 0x00234A3C
		public void RefreshTransferTab()
		{
			this.TransferPlanner.targetSelectionTool.SetTargetsToAllOrbitsAndSpaceAssets();
			this.TransferPlanner.targetSelectionTool.UpdateListUI();
		}

		// Token: 0x060050EA RID: 20714 RVA: 0x00236860 File Offset: 0x00234A60
		public void ShowAllCouncilorTabs()
		{
			using (IEnumerator<object> enumerator = this.factionsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__177.<>p__0 == null)
					{
						IntelScreenController.<>o__177.<>p__0 = CallSite<Func<CallSite, object, IntelFactionGridItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelFactionGridItemController), typeof(IntelScreenController)));
					}
					IntelFactionGridItemController intelFactionGridItemController = IntelScreenController.<>o__177.<>p__0.Target(IntelScreenController.<>o__177.<>p__0, enumerator.Current);
					intelFactionGridItemController.factionTabbedPaneManager.Toggle(intelFactionGridItemController.councilorTab);
				}
			}
			this.RefreshActiveTab(false);
		}

		// Token: 0x060050EB RID: 20715 RVA: 0x00236900 File Offset: 0x00234B00
		public void ShowAllResourcesTabs()
		{
			using (IEnumerator<object> enumerator = this.factionsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__178.<>p__0 == null)
					{
						IntelScreenController.<>o__178.<>p__0 = CallSite<Func<CallSite, object, IntelFactionGridItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelFactionGridItemController), typeof(IntelScreenController)));
					}
					IntelFactionGridItemController intelFactionGridItemController = IntelScreenController.<>o__178.<>p__0.Target(IntelScreenController.<>o__178.<>p__0, enumerator.Current);
					intelFactionGridItemController.factionTabbedPaneManager.Toggle(intelFactionGridItemController.resourcesTab);
				}
			}
			this.RefreshActiveTab(false);
		}

		// Token: 0x060050EC RID: 20716 RVA: 0x002369A0 File Offset: 0x00234BA0
		public void ShowAllObjectivesTabs()
		{
			using (IEnumerator<object> enumerator = this.factionsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__179.<>p__0 == null)
					{
						IntelScreenController.<>o__179.<>p__0 = CallSite<Func<CallSite, object, IntelFactionGridItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelFactionGridItemController), typeof(IntelScreenController)));
					}
					IntelFactionGridItemController intelFactionGridItemController = IntelScreenController.<>o__179.<>p__0.Target(IntelScreenController.<>o__179.<>p__0, enumerator.Current);
					intelFactionGridItemController.factionTabbedPaneManager.Toggle(intelFactionGridItemController.objectivesTab);
				}
			}
			this.RefreshActiveTab(false);
		}

		// Token: 0x060050ED RID: 20717 RVA: 0x00236A40 File Offset: 0x00234C40
		public void ShowAllRelationsTabs()
		{
			using (IEnumerator<object> enumerator = this.factionsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__180.<>p__0 == null)
					{
						IntelScreenController.<>o__180.<>p__0 = CallSite<Func<CallSite, object, IntelFactionGridItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelFactionGridItemController), typeof(IntelScreenController)));
					}
					IntelFactionGridItemController intelFactionGridItemController = IntelScreenController.<>o__180.<>p__0.Target(IntelScreenController.<>o__180.<>p__0, enumerator.Current);
					intelFactionGridItemController.factionTabbedPaneManager.Toggle(intelFactionGridItemController.relationsTab);
				}
			}
			this.RefreshActiveTab(false);
		}

		// Token: 0x060050EE RID: 20718 RVA: 0x00236AE0 File Offset: 0x00234CE0
		public void ShowAllProjectsTabs()
		{
			using (IEnumerator<object> enumerator = this.factionsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__181.<>p__0 == null)
					{
						IntelScreenController.<>o__181.<>p__0 = CallSite<Func<CallSite, object, IntelFactionGridItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelFactionGridItemController), typeof(IntelScreenController)));
					}
					IntelFactionGridItemController intelFactionGridItemController = IntelScreenController.<>o__181.<>p__0.Target(IntelScreenController.<>o__181.<>p__0, enumerator.Current);
					intelFactionGridItemController.factionTabbedPaneManager.Toggle(intelFactionGridItemController.projectsTab);
				}
			}
			this.RefreshActiveTab(false);
		}

		// Token: 0x060050EF RID: 20719 RVA: 0x00236B80 File Offset: 0x00234D80
		public void UpdateAlienEvents()
		{
			List<NotificationSummaryItem> list = GameStateManager.NotificationQueue().notificationSummaryQueue.Where<NotificationSummaryItem>(delegate(NotificationSummaryItem x)
			{
				if (!x.alienRelated)
				{
					return false;
				}
				List<TIFactionState> summaryLogFactions = x.summaryLogFactions;
				if (summaryLogFactions == null || !summaryLogFactions.Contains(base.activePlayer))
				{
					List<TIFactionState> timerFactions = x.timerFactions;
					return timerFactions != null && timerFactions.Contains(base.activePlayer);
				}
				return true;
			}).Skip<NotificationSummaryItem>(this.alienSkipEventsValue).Take<NotificationSummaryItem>(30)
				.ToList<NotificationSummaryItem>();
			this.alienEventsList.SetListSize<IntelAlienEventListItemController>(list.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.alienEventsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelScreenController.<>o__182.<>p__0 == null)
					{
						IntelScreenController.<>o__182.<>p__0 = CallSite<Func<CallSite, object, IntelAlienEventListItemController>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelAlienEventListItemController), typeof(IntelScreenController)));
					}
					IntelScreenController.<>o__182.<>p__0.Target(IntelScreenController.<>o__182.<>p__0, enumerator.Current).UpdateListItem(list[num++]);
				}
			}
			this.backInTimeButton.interactable = GameStateManager.NotificationQueue().alienEvents > this.alienSkipEventsValue + 30;
			this.forwardInTimeButton.interactable = this.alienSkipEventsValue > 0;
		}

		// Token: 0x060050F0 RID: 20720 RVA: 0x00236C94 File Offset: 0x00234E94
		public void AlienEventsBackInTime()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			this.alienSkipEventsValue += 30;
			this.UpdateAlienEvents();
		}

		// Token: 0x060050F1 RID: 20721 RVA: 0x00236CB8 File Offset: 0x00234EB8
		public void AlienEventsForwardInTime()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.alienSkipEventsValue = Mathf.Max(0, this.alienSkipEventsValue - 30);
			this.backInTimeButton.interactable = GameStateManager.NotificationQueue().alienEvents > 30;
			this.UpdateAlienEvents();
		}

		// Token: 0x060050F2 RID: 20722 RVA: 0x00236D05 File Offset: 0x00234F05
		public void OnClickSpaceSortButton(int sortValue)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.OnChangeSpaceSort(sortValue);
		}

		// Token: 0x060050F3 RID: 20723 RVA: 0x00236D1C File Offset: 0x00234F1C
		public void OnChangeSpaceSort(int sortBy)
		{
			if (sortBy != this.lastSort || sortBy == -1)
			{
				this.sortAscend = false;
				if (sortBy == -1)
				{
					sortBy = this.lastSort;
				}
			}
			this.currentSpaceSort = (SortSpaceDataBy)sortBy;
			this.UpdateSpaceBodySort();
			this.lastSort = sortBy;
			this.sortAscend = !this.sortAscend;
		}

		// Token: 0x060050F4 RID: 20724 RVA: 0x00236D6C File Offset: 0x00234F6C
		public void UpdateSpaceBodySort()
		{
			switch (this.currentSpaceSort)
			{
			case SortSpaceDataBy.Orbit:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, double>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.orbitSortWeight).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, double>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.orbitSortWeight).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.Alfa:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, string>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.spacebodyState.displayName).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, string>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.spacebodyState.displayName).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.Size:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, double>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sizeValue).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, double>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sizeValue).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.Habs:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, int>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.spacebodyState.habSites.Length).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, int>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.spacebodyState.habSites.Length).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.Water:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, SiteProfileRating>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumWater).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, SiteProfileRating>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumWater).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.Volatiles:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, SiteProfileRating>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumVolatiles).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, SiteProfileRating>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumVolatiles).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.Metals:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, SiteProfileRating>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumMetals).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, SiteProfileRating>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumMetals).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.Nobles:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, SiteProfileRating>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumNobles).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, SiteProfileRating>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumNobles).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.Fertiles:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, SiteProfileRating>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumFissiles).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, SiteProfileRating>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumFissiles).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.Description:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, double>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.DescSortWeight).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, double>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.DescSortWeight).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.DescriptionMining:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, string>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.spacebodyState.GetMiningPotentialString()).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, string>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.spacebodyState.GetMiningPotentialString()).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.Solar:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, float>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumSolar).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, float>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.sumSolar).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.Tag:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, PlayerTag>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.spacebodyState.playerTag).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, PlayerTag>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.spacebodyState.playerTag).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			case SortSpaceDataBy.LaunchWindow:
				if (!this.sortAscend)
				{
					this.spacebodyModels = this.spacebodyModels.OrderByDescending<IntelScreenSpacebodyListItemModel, double>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.launchWindowSort).ToList<IntelScreenSpacebodyListItemModel>();
				}
				else
				{
					this.spacebodyModels = this.spacebodyModels.OrderBy<IntelScreenSpacebodyListItemModel, double>((IntelScreenSpacebodyListItemModel o) => o.IntelScreenSpacebodyListItemData.launchWindowSort).ToList<IntelScreenSpacebodyListItemModel>();
				}
				break;
			}
			this.UpdateSpaceBodiesListVisibility();
			this.UpdateSpaceBodyListModelData();
		}

		// Token: 0x060050F5 RID: 20725 RVA: 0x0023748C File Offset: 0x0023568C
		public void OnFactionDropdownChanged(bool spacebody)
		{
			if (spacebody)
			{
				this.spaceBody_filterForFaction = this.factionDropdownLookup[this.factionsDropdowns[0].value];
				this.spaceBody_filterHumanFactionsOnly = this.factionsDropdowns[0].value == 1;
				this.spaceBody_filterNoFactionsOnly = this.factionsDropdowns[0].value == 2;
				this.OnChangeSpaceSort(-1);
				return;
			}
			this.habSite_filterForFaction = this.factionDropdownLookup[this.factionsDropdowns[1].value];
			this.habSite_filterHumanFactionsOnly = this.factionsDropdowns[1].value == 1;
			this.habSite_filterNoFactionsOnly = this.factionsDropdowns[1].value == 2;
			this.OnChangeHabSiteSort(-1);
		}

		// Token: 0x060050F6 RID: 20726 RVA: 0x00237558 File Offset: 0x00235758
		public void OnLocationDropdownChanged(bool spacebody)
		{
			if (spacebody)
			{
				List<int> bitIndices = this.locationDropdowns_High[0].value.GetBitIndices();
				this.spaceBody_highFilterForSpaceBody = new List<TISpaceBodyState>();
				foreach (int num in bitIndices)
				{
					this.spaceBody_highFilterForSpaceBody.Add(this.highLocationDropdownLookup[num]);
				}
				this.OnChangeSpaceSort(-1);
				return;
			}
			List<int> bitIndices2 = this.locationDropdowns_High[1].value.GetBitIndices();
			this.habSite_highFilterForSpaceBody = new List<TISpaceBodyState>();
			foreach (int num2 in bitIndices2)
			{
				this.habSite_highFilterForSpaceBody.Add(this.highLocationDropdownLookup[num2]);
			}
			this.OnChangeHabSiteSort(-1);
		}

		// Token: 0x060050F7 RID: 20727 RVA: 0x00237658 File Offset: 0x00235858
		public void OnUpdateNameSortFilterToggle(bool spacebody)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.UpdateNameSortFilter(spacebody);
		}

		// Token: 0x060050F8 RID: 20728 RVA: 0x0023766D File Offset: 0x0023586D
		public void UpdateNameSortFilter(bool spacebody)
		{
			if (spacebody)
			{
				this.spaceBody_nameFilterForSpacebody = this.spaceBody_filterNameInputField.text;
				this.OnChangeSpaceSort(-1);
				return;
			}
			this.habSite_nameFilterForHabSite = this.habSite_filterNameInputField.text;
			this.OnChangeHabSiteSort(-1);
		}

		// Token: 0x060050F9 RID: 20729 RVA: 0x002376A4 File Offset: 0x002358A4
		public void UpdateSpaceBodiesListVisibility()
		{
			for (int i = 0; i < this.spacebodyModels.Count; i++)
			{
				this.spacebodyModels[i].IntelScreenSpacebodyListItemData.showInList = true;
				bool flag = true;
				IntelScreenSpacebodyListItem_Data intelScreenSpacebodyListItemData = this.spacebodyModels[i].IntelScreenSpacebodyListItemData;
				if (intelScreenSpacebodyListItemData != null)
				{
					if (this.filterProspected.isOn && !base.activePlayer.Prospected(intelScreenSpacebodyListItemData.spacebodyState))
					{
						this.spacebodyModels[i].IntelScreenSpacebodyListItemData.showInList = false;
					}
					else
					{
						if (this.factionsDropdowns[0].value != 0)
						{
							if (this.spaceBody_filterHumanFactionsOnly)
							{
								flag &= intelScreenSpacebodyListItemData.HasHumanHab();
							}
							else if (this.spaceBody_filterNoFactionsOnly)
							{
								flag &= !intelScreenSpacebodyListItemData.HasHab();
							}
							else
							{
								flag &= intelScreenSpacebodyListItemData.HasFactionHab(this.spaceBody_filterForFaction);
							}
							if (!flag)
							{
								this.spacebodyModels[i].IntelScreenSpacebodyListItemData.showInList = false;
								goto IL_02E9;
							}
						}
						if (this.spaceBody_highFilterForSpaceBody != null && this.spaceBody_highFilterForSpaceBody.Count > 0)
						{
							bool flag2 = false;
							using (List<int>.Enumerator enumerator = this.locationDropdowns_High[0].value.GetBitIndices().GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									switch (enumerator.Current)
									{
									case 0:
									case 1:
									case 2:
									case 3:
									case 5:
									case 9:
									case 10:
									case 12:
									case 13:
										flag2 |= this.spaceBody_highFilterForSpaceBody.Contains(intelScreenSpacebodyListItemData.spacebodyState) || (intelScreenSpacebodyListItemData.spacebodyState.isaMoon && this.spaceBody_highFilterForSpaceBody.Contains(intelScreenSpacebodyListItemData.spacebodyState.GetSunOrbitingRelatedObject));
										break;
									case 4:
										flag2 |= intelScreenSpacebodyListItemData.spacebodyState.innerSystemAsteroid(true);
										break;
									case 6:
										flag2 |= intelScreenSpacebodyListItemData.spacebodyState.innerMainBeltAsteroid(true);
										break;
									case 7:
										flag2 |= intelScreenSpacebodyListItemData.spacebodyState.midMainBeltAsteroid(true);
										break;
									case 8:
										flag2 |= intelScreenSpacebodyListItemData.spacebodyState.outerMainBeltAsteroid(true);
										break;
									case 11:
										flag2 |= intelScreenSpacebodyListItemData.spacebodyState.centaur(true);
										break;
									case 14:
										flag2 |= intelScreenSpacebodyListItemData.spacebodyState.kuiperBeltObject(true);
										break;
									default:
										flag2 |= true;
										break;
									}
								}
							}
							flag = flag && flag2;
							if (!flag)
							{
								this.spacebodyModels[i].IntelScreenSpacebodyListItemData.showInList = false;
								goto IL_02E9;
							}
						}
						if (!string.IsNullOrEmpty(this.spaceBody_nameFilterForSpacebody))
						{
							TISpaceBodyState spacebodyState = intelScreenSpacebodyListItemData.spacebodyState;
							flag &= spacebodyState.displayName.ToLowerInvariant().Contains(this.spaceBody_nameFilterForSpacebody.ToLowerInvariant()) || spacebodyState.GetMiningPotentialString().ToLower().Contains(this.spaceBody_nameFilterForSpacebody.ToLower()) || spacebodyState.template.descriptor1.ToLower().Contains(this.spaceBody_nameFilterForSpacebody.ToLower());
						}
						if (!flag)
						{
							this.spacebodyModels[i].IntelScreenSpacebodyListItemData.showInList = false;
						}
					}
				}
				IL_02E9:;
			}
		}

		// Token: 0x060050FA RID: 20730 RVA: 0x002379CC File Offset: 0x00235BCC
		public void UpdateHabSitesListVisibility()
		{
			for (int i = 0; i < this.habSiteModels.Count; i++)
			{
				bool flag = true;
				this.habSiteModels[i].IntelScreenHabSiteListItemData.showInList = true;
				IntelScreenHabSiteListItem_Data intelScreenHabSiteListItemData = this.habSiteModels[i].IntelScreenHabSiteListItemData;
				if (intelScreenHabSiteListItemData != null)
				{
					if (this.factionsDropdowns[1].value != 0)
					{
						if (this.habSite_filterHumanFactionsOnly)
						{
							flag &= intelScreenHabSiteListItemData.habSiteState.hab != null && !intelScreenHabSiteListItemData.habSiteState.hab.ref_faction.IsAlienFaction;
						}
						else if (this.habSite_filterNoFactionsOnly)
						{
							flag &= intelScreenHabSiteListItemData.habSiteState.hab == null;
						}
						else
						{
							flag &= intelScreenHabSiteListItemData.habSiteState.hab != null && intelScreenHabSiteListItemData.habSiteState.hab.ref_faction.Equals(this.habSite_filterForFaction);
						}
						if (!flag)
						{
							this.habSiteModels[i].IntelScreenHabSiteListItemData.showInList = false;
							goto IL_0372;
						}
					}
					if (this.habSite_highFilterForSpaceBody != null && this.habSite_highFilterForSpaceBody.Count > 0)
					{
						bool flag2 = false;
						using (List<int>.Enumerator enumerator = this.locationDropdowns_High[1].value.GetBitIndices().GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								switch (enumerator.Current)
								{
								case 0:
								case 1:
								case 2:
								case 3:
								case 5:
								case 9:
								case 10:
								case 12:
								case 13:
									flag2 |= this.habSite_highFilterForSpaceBody.Contains(intelScreenHabSiteListItemData.habSiteState.ref_spaceBody) || (intelScreenHabSiteListItemData.habSiteState.ref_spaceBody.isaMoon && this.habSite_highFilterForSpaceBody.Contains(intelScreenHabSiteListItemData.habSiteState.ref_spaceBody.GetSunOrbitingRelatedObject));
									break;
								case 4:
									flag2 |= intelScreenHabSiteListItemData.habSiteState.ref_spaceBody.innerSystemAsteroid(true);
									break;
								case 6:
									flag2 |= intelScreenHabSiteListItemData.habSiteState.ref_spaceBody.innerMainBeltAsteroid(true);
									break;
								case 7:
									flag2 |= intelScreenHabSiteListItemData.habSiteState.ref_spaceBody.midMainBeltAsteroid(true);
									break;
								case 8:
									flag2 |= intelScreenHabSiteListItemData.habSiteState.ref_spaceBody.outerMainBeltAsteroid(true);
									break;
								case 11:
									flag2 |= intelScreenHabSiteListItemData.habSiteState.ref_spaceBody.centaur(true);
									break;
								case 14:
									flag2 |= intelScreenHabSiteListItemData.habSiteState.ref_spaceBody.kuiperBeltObject(true);
									break;
								default:
									flag2 |= true;
									break;
								}
							}
						}
						flag = flag && flag2;
						if (!flag)
						{
							this.habSiteModels[i].IntelScreenHabSiteListItemData.showInList = false;
							goto IL_0372;
						}
					}
					if (!string.IsNullOrEmpty(this.habSite_nameFilterForHabSite))
					{
						TIHabSiteState habSiteState = intelScreenHabSiteListItemData.habSiteState;
						flag &= habSiteState.displayName.ToLower().Contains(this.habSite_nameFilterForHabSite.ToLower()) || habSiteState.miningProfile.description.ToLower().Contains(this.habSite_nameFilterForHabSite.ToLower()) || habSiteState.parentBody.displayName.ToLower().Contains(this.habSite_nameFilterForHabSite.ToLower()) || (habSiteState.hab != null && habSiteState.hab.displayName.ToLower().Contains(this.habSite_nameFilterForHabSite.ToLower()));
					}
					if (!flag)
					{
						this.habSiteModels[i].IntelScreenHabSiteListItemData.showInList = false;
					}
				}
				IL_0372:;
			}
		}

		// Token: 0x060050FB RID: 20731 RVA: 0x00237D7C File Offset: 0x00235F7C
		public void OnSelectInputBox()
		{
			TIInputManager.BlockKeybindings();
		}

		// Token: 0x060050FC RID: 20732 RVA: 0x00237D83 File Offset: 0x00235F83
		public void OnDeSelectInputBox(bool spacebody)
		{
			TIInputManager.RestoreKeybindings();
			if (string.IsNullOrEmpty(spacebody ? this.spaceBody_filterNameInputField.text : this.habSite_filterNameInputField.text))
			{
				this.UpdateNameSortFilter(spacebody);
			}
		}

		// Token: 0x060050FD RID: 20733 RVA: 0x00237DB3 File Offset: 0x00235FB3
		public void UpdateProspectedFilter()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.OnChangeSpaceSort(-1);
		}

		// Token: 0x060050FE RID: 20734 RVA: 0x00237DC8 File Offset: 0x00235FC8
		public void OnClickHabSortButton(int sortValue)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.OnChangeHabSiteSort(sortValue);
		}

		// Token: 0x060050FF RID: 20735 RVA: 0x00237DE0 File Offset: 0x00235FE0
		public void OnChangeHabSiteSort(int sortBy)
		{
			if (sortBy != this.lastSitesSort || sortBy == -1)
			{
				this.sortSitesAscend = false;
				if (sortBy == -1)
				{
					sortBy = this.lastSitesSort;
				}
			}
			else
			{
				this.sortSitesAscend = !this.sortSitesAscend;
			}
			this.currentHabSiteSort = (SortSpaceDataBy)sortBy;
			this.UpdateHabSiteSort();
			this.lastSitesSort = sortBy;
		}

		// Token: 0x06005100 RID: 20736 RVA: 0x00237E34 File Offset: 0x00236034
		public void UpdateHabSiteSort()
		{
			switch (this.currentHabSiteSort)
			{
			case SortSpaceDataBy.Orbit:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, double>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.orbitValue).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderByDescending<IntelScreenHabSiteListItemModel, double>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.orbitValue).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			case SortSpaceDataBy.Alfa:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderByDescending<IntelScreenHabSiteListItemModel, string>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.displayName).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, string>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.displayName).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			case SortSpaceDataBy.Size:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderByDescending<IntelScreenHabSiteListItemModel, double>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.parentBody.meanRadius_km).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, double>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.parentBody.meanRadius_km).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			case SortSpaceDataBy.Habs:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, bool>((IntelScreenHabSiteListItemModel o) => string.IsNullOrEmpty(o.IntelScreenHabSiteListItemData.habNameSortString)).ThenByDescending<IntelScreenHabSiteListItemModel, string>(delegate(IntelScreenHabSiteListItemModel o)
					{
						TIHabState hab = o.IntelScreenHabSiteListItemData.habSiteState.hab;
						return ((hab != null) ? hab.displayName : null) ?? "";
					}).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, bool>((IntelScreenHabSiteListItemModel o) => string.IsNullOrEmpty(o.IntelScreenHabSiteListItemData.habNameSortString)).ThenBy<IntelScreenHabSiteListItemModel, string>(delegate(IntelScreenHabSiteListItemModel o)
					{
						TIHabState hab2 = o.IntelScreenHabSiteListItemData.habSiteState.hab;
						return ((hab2 != null) ? hab2.displayName : null) ?? "";
					}).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			case SortSpaceDataBy.Water:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderByDescending<IntelScreenHabSiteListItemModel, float>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.GetDailyProduction(FactionResource.Water)).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, float>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.GetDailyProduction(FactionResource.Water)).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			case SortSpaceDataBy.Volatiles:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderByDescending<IntelScreenHabSiteListItemModel, float>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.GetDailyProduction(FactionResource.Volatiles)).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, float>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.GetDailyProduction(FactionResource.Volatiles)).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			case SortSpaceDataBy.Metals:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderByDescending<IntelScreenHabSiteListItemModel, float>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.GetDailyProduction(FactionResource.Metals)).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, float>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.GetDailyProduction(FactionResource.Metals)).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			case SortSpaceDataBy.Nobles:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderByDescending<IntelScreenHabSiteListItemModel, float>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.GetDailyProduction(FactionResource.NobleMetals)).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, float>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.GetDailyProduction(FactionResource.NobleMetals)).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			case SortSpaceDataBy.Fertiles:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderByDescending<IntelScreenHabSiteListItemModel, float>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.GetDailyProduction(FactionResource.Fissiles)).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, float>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.GetDailyProduction(FactionResource.Fissiles)).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			case SortSpaceDataBy.Description:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderByDescending<IntelScreenHabSiteListItemModel, string>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.miningProfile.description).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, string>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.miningProfile.description).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			case SortSpaceDataBy.Tag:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderByDescending<IntelScreenHabSiteListItemModel, PlayerTag>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.ref_spaceBody.playerTag).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, PlayerTag>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.habSiteState.ref_spaceBody.playerTag).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			case SortSpaceDataBy.LaunchWindow:
				if (!this.sortSitesAscend)
				{
					this.habSiteModels = this.habSiteModels.OrderByDescending<IntelScreenHabSiteListItemModel, double>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.launchWindowSort).ToList<IntelScreenHabSiteListItemModel>();
				}
				else
				{
					this.habSiteModels = this.habSiteModels.OrderBy<IntelScreenHabSiteListItemModel, double>((IntelScreenHabSiteListItemModel o) => o.IntelScreenHabSiteListItemData.launchWindowSort).ToList<IntelScreenHabSiteListItemModel>();
				}
				break;
			}
			this.UpdateHabSitesListVisibility();
			this.UpdateHabSiteListModelData();
		}

		// Token: 0x06005101 RID: 20737 RVA: 0x002384A4 File Offset: 0x002366A4
		public void UpdateLeaderPopup(TIFactionState faction)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.mediumFactionIcon.sprite = faction.factionIcon128UI;
			this.smallFactionIcon.sprite = faction.factionIcon64UI;
			this.leaderPanelFactionName.SetText(Loc.T("UI.Intel.LeaderBioHeader", new object[] { faction.adjective }));
			this.leaderName.SetText(faction.leaderName);
			this.leaderAddress.SetText(Loc.T("UI.Intel.LeaderAddress", new object[] { faction.leaderAddress }));
			this.leaderBirth.SetText(Loc.T("UI.Intel.LeaderBirth", new object[] { faction.template.leaderBorn }));
			this.leaderJob.SetText(Loc.T("UI.Intel.LeaderJob", new object[] { faction.template.leaderBackground }));
			this.leaderAgenda.SetText(Loc.T("UI.Intel.LeaderAgenda", new object[] { Utilities.Capitalize(faction.goal) }));
			this.leaderBackground.SetText(faction.template.leaderDescription);
			this.leaderQuote.SetText(faction.template.quote);
			if (TIPlayerProfileManager.useCouncilorVideo)
			{
				this.leaderVideo.gameObject.SetActive(true);
				this.leaderBioPortrait.gameObject.SetActive(false);
				VideoClip videoClip = GameControl.assetLoader.LoadAsset<VideoClip>(faction.pathLeaderHeadVideo);
				if (this.leaderVideo.clip != videoClip)
				{
					this.leaderVideo.clip = videoClip;
				}
				if (!this.leaderVideo.isPlaying)
				{
					TIUtilities.TryPlayVideo(this.leaderVideo);
				}
			}
			else
			{
				this.leaderVideo.gameObject.SetActive(false);
				this.leaderBioPortrait.gameObject.SetActive(true);
				this.leaderBioPortrait.sprite = GameControl.assetLoader.LoadAssetForSpriteAssignment(faction.pathLeaderHeadPortrait);
			}
			this.leaderBioDimmerObject.SetActive(true);
			this.leaderBioPanelObject.SetActive(true);
		}

		// Token: 0x06005102 RID: 20738 RVA: 0x002386A7 File Offset: 0x002368A7
		public void OnCloseLeaderPopupClicked()
		{
			this.leaderVideo.Stop();
			this.leaderBioPanelObject.SetActive(false);
			this.leaderBioDimmerObject.SetActive(false);
		}

		// Token: 0x06005103 RID: 20739 RVA: 0x002386CC File Offset: 0x002368CC
		public void ShowAlienTabUITutorial()
		{
			this.HideTutorials();
			this.alienTabUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_IntelScreenCanvas_Aliens, false, true);
		}

		// Token: 0x06005104 RID: 20740 RVA: 0x002386E6 File Offset: 0x002368E6
		public void ShowFactionTabUITutorial()
		{
			this.HideTutorials();
			this.factionTabUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_IntelScreenCanvas_Factions, false, true);
		}

		// Token: 0x06005105 RID: 20741 RVA: 0x00238700 File Offset: 0x00236900
		public void ShowGlobalTabUITutorial()
		{
			this.HideTutorials();
			this.globalTabUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_IntelScreenCanvas_Global, false, true);
		}

		// Token: 0x06005106 RID: 20742 RVA: 0x0023871A File Offset: 0x0023691A
		public void ShowSpaceTabUITutorial()
		{
			this.HideTutorials();
			this.spaceTabUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_IntelScreenCanvas_SolarSystem, false, true);
		}

		// Token: 0x06005107 RID: 20743 RVA: 0x00238734 File Offset: 0x00236934
		public void ShowTransferPlannerTabUITutorial()
		{
			this.HideTutorials();
			this.transferPlannerUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_IntelScreenCanvas_TransferPlanner, false, true);
		}

		// Token: 0x06005108 RID: 20744 RVA: 0x0023874E File Offset: 0x0023694E
		public void ShowProspectingTabUITutorial()
		{
			this.HideTutorials();
			this.prospectingUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_IntelScreenCanvas_Prospecting, false, true);
		}

		// Token: 0x06005109 RID: 20745 RVA: 0x00238768 File Offset: 0x00236968
		private void HideTutorials()
		{
			this.alienTabUITutorialController.HideTutorial();
			this.factionTabUITutorialController.HideTutorial();
			this.globalTabUITutorialController.HideTutorial();
			this.spaceTabUITutorialController.HideTutorial();
			this.transferPlannerUITutorialController.HideTutorial();
			this.prospectingUITutorialController.HideTutorial();
		}

		// Token: 0x0600510A RID: 20746 RVA: 0x002387B8 File Offset: 0x002369B8
		public void Tutorial_ConfigureExampleTransfer()
		{
			TIGameState tigameState = GameStateManager.IterateByClass<TIOrbitState>(false).AsEnumerable<TIGameState>().First<TIGameState>((TIGameState x) => x.ref_spaceBody.isEarth);
			this.TransferPlanner.originButton.SelectedLocation = tigameState as ITransferTarget;
			TIGameState tigameState2 = GameStateManager.IterateByClass<TIOrbitState>(false).AsEnumerable<TIGameState>().First<TIGameState>((TIGameState x) => x.ref_spaceBody.isLuna);
			this.TransferPlanner.destinationButton.SelectedLocation = tigameState2 as ITransferTarget;
			this.TransferPlanner.accelerationInputField.SetTextWithoutNotify("1000");
			this.TransferPlanner.dvInputField.SetTextWithoutNotify("20");
			this.TransferPlanner.UpdateThrustProfile();
		}

		// Token: 0x0600510D RID: 20749 RVA: 0x00238901 File Offset: 0x00236B01
		[CompilerGenerated]
		internal static IComparable <RefreshGlobalTab>g__Evaluate|159_5(IntelAtrocitiesGridItemController gridItem)
		{
			return gridItem.faction.atrocities;
		}

		// Token: 0x040034CF RID: 13519
		public TransferPlanner TransferPlanner;

		// Token: 0x040034D0 RID: 13520
		public TMP_Text headerText;

		// Token: 0x040034D1 RID: 13521
		public RectTransform primaryPanelTransform;

		// Token: 0x040034D2 RID: 13522
		public TabbedPaneController alienTab;

		// Token: 0x040034D3 RID: 13523
		public TabbedPaneController factionTab;

		// Token: 0x040034D4 RID: 13524
		public TabbedPaneController globalTab;

		// Token: 0x040034D5 RID: 13525
		public TabbedPaneController spaceBodyTab;

		// Token: 0x040034D6 RID: 13526
		public TabbedPaneController transferTab;

		// Token: 0x040034D7 RID: 13527
		public TabbedPaneController habSiteTab;

		// Token: 0x040034D8 RID: 13528
		public GameObject sitesTabButtonObject;

		// Token: 0x040034D9 RID: 13529
		public UITutorialController alienTabUITutorialController;

		// Token: 0x040034DA RID: 13530
		public UITutorialController factionTabUITutorialController;

		// Token: 0x040034DB RID: 13531
		public UITutorialController globalTabUITutorialController;

		// Token: 0x040034DC RID: 13532
		public UITutorialController spaceTabUITutorialController;

		// Token: 0x040034DD RID: 13533
		public UITutorialController transferPlannerUITutorialController;

		// Token: 0x040034DE RID: 13534
		public UITutorialController prospectingUITutorialController;

		// Token: 0x040034DF RID: 13535
		public ListManagerBase factionsList;

		// Token: 0x040034E0 RID: 13536
		public List<IntelFactionGridItemController> factionListControllers;

		// Token: 0x040034E1 RID: 13537
		public List<TISpaceBodyState> allSpacebodies = new List<TISpaceBodyState>();

		// Token: 0x040034E2 RID: 13538
		public List<IntelScreenSpacebodyListItemModel> spacebodyModels = new List<IntelScreenSpacebodyListItemModel>();

		// Token: 0x040034E3 RID: 13539
		public IntelScreenSpacebodyListAdapter spacebodyListAdapter;

		// Token: 0x040034E4 RID: 13540
		public List<TIHabSiteState> allHabSites = new List<TIHabSiteState>();

		// Token: 0x040034E5 RID: 13541
		public List<IntelScreenHabSiteListItemModel> habSiteModels = new List<IntelScreenHabSiteListItemModel>();

		// Token: 0x040034E6 RID: 13542
		public IntelScreenHabSiteListAdapter habSiteListAdapter;

		// Token: 0x040034E7 RID: 13543
		public Toggle filterProspected;

		// Token: 0x040034E8 RID: 13544
		public List<TMP_Dropdown> factionsDropdowns;

		// Token: 0x040034E9 RID: 13545
		public List<TMP_Dropdown> locationDropdowns_High;

		// Token: 0x040034EA RID: 13546
		private Dictionary<int, TIFactionState> factionDropdownLookup;

		// Token: 0x040034EB RID: 13547
		private Dictionary<int, TISpaceBodyState> highLocationDropdownLookup;

		// Token: 0x040034EC RID: 13548
		private TIFactionState spaceBody_filterForFaction;

		// Token: 0x040034ED RID: 13549
		private bool spaceBody_filterHumanFactionsOnly;

		// Token: 0x040034EE RID: 13550
		private bool spaceBody_filterNoFactionsOnly;

		// Token: 0x040034EF RID: 13551
		private List<TISpaceBodyState> spaceBody_highFilterForSpaceBody;

		// Token: 0x040034F0 RID: 13552
		public TMP_InputField spaceBody_filterNameInputField;

		// Token: 0x040034F1 RID: 13553
		private string spaceBody_nameFilterForSpacebody = "";

		// Token: 0x040034F2 RID: 13554
		private TIFactionState habSite_filterForFaction;

		// Token: 0x040034F3 RID: 13555
		private bool habSite_filterHumanFactionsOnly;

		// Token: 0x040034F4 RID: 13556
		private bool habSite_filterNoFactionsOnly;

		// Token: 0x040034F5 RID: 13557
		private List<TISpaceBodyState> habSite_highFilterForSpaceBody;

		// Token: 0x040034F6 RID: 13558
		public TMP_InputField habSite_filterNameInputField;

		// Token: 0x040034F7 RID: 13559
		private string habSite_nameFilterForHabSite = "";

		// Token: 0x040034F8 RID: 13560
		public TMP_Text filterProspectedText;

		// Token: 0x040034F9 RID: 13561
		public bool sortAscend;

		// Token: 0x040034FA RID: 13562
		private int lastSort;

		// Token: 0x040034FB RID: 13563
		private SortSpaceDataBy currentSpaceSort;

		// Token: 0x040034FC RID: 13564
		public List<TIHabState> cachedKnownStationsList = new List<TIHabState>();

		// Token: 0x040034FD RID: 13565
		public List<TIHabState> cachedKnownHabsList = new List<TIHabState>();

		// Token: 0x040034FE RID: 13566
		public bool sortSitesAscend;

		// Token: 0x040034FF RID: 13567
		private int lastSitesSort;

		// Token: 0x04003500 RID: 13568
		private SortSpaceDataBy currentHabSiteSort;

		// Token: 0x04003501 RID: 13569
		public TabbedPaneManager tabManager;

		// Token: 0x04003502 RID: 13570
		public TMP_Text alienTabText;

		// Token: 0x04003503 RID: 13571
		public TMP_Text factionTabText;

		// Token: 0x04003504 RID: 13572
		public TMP_Text globalTabText;

		// Token: 0x04003505 RID: 13573
		public TMP_Text spaceBodyTabText;

		// Token: 0x04003506 RID: 13574
		public TMP_Text transferPlannerTabText;

		// Token: 0x04003507 RID: 13575
		public TMP_Text habSiteTabText;

		// Token: 0x04003508 RID: 13576
		public TMP_Text globalPublicOpinionHeader;

		// Token: 0x04003509 RID: 13577
		public TMP_Text globalPublicOpinionBreakdown;

		// Token: 0x0400350A RID: 13578
		public ListManagerBase globalPublicOpinionList;

		// Token: 0x0400350B RID: 13579
		public TMP_Text globalEnvironmentalDamageHeader;

		// Token: 0x0400350C RID: 13580
		public TMP_Text globalEnvironmentalDamage_GTA;

		// Token: 0x0400350D RID: 13581
		public TMP_Text globalEnvironmentalDamage_GSLA;

		// Token: 0x0400350E RID: 13582
		public TMP_Text globalEnvironmentalDamage_MAGDPI;

		// Token: 0x0400350F RID: 13583
		public TMP_Text globalEnvironmentalDamage_ACD;

		// Token: 0x04003510 RID: 13584
		public TMP_Text globalEnvironmentalDamage_ACDC;

		// Token: 0x04003511 RID: 13585
		public TMP_Text globalEnvironmentalDamage_ACDS;

		// Token: 0x04003512 RID: 13586
		public TMP_Text globalEnvironmentalDamage_ACDY;

		// Token: 0x04003513 RID: 13587
		public TMP_Text globalEnvironmentalDamage_AM;

		// Token: 0x04003514 RID: 13588
		public TMP_Text globalEnvironmentalDamage_AMC;

		// Token: 0x04003515 RID: 13589
		public TMP_Text globalEnvironmentalDamage_AMS;

		// Token: 0x04003516 RID: 13590
		public TMP_Text globalEnvironmentalDamage_AMY;

		// Token: 0x04003517 RID: 13591
		public TMP_Text globalEnvironmentalDamage_ANO;

		// Token: 0x04003518 RID: 13592
		public TMP_Text globalEnvironmentalDamage_ANOC;

		// Token: 0x04003519 RID: 13593
		public TMP_Text globalEnvironmentalDamage_ANOS;

		// Token: 0x0400351A RID: 13594
		public TMP_Text globalEnvironmentalDamage_ANOY;

		// Token: 0x0400351B RID: 13595
		public TMP_Text globalEnvironmentalDamage_ESA;

		// Token: 0x0400351C RID: 13596
		public TMP_Text globalEnvironmentalDamage_ESAC;

		// Token: 0x0400351D RID: 13597
		public TMP_Text globalCommodityPricesHeader;

		// Token: 0x0400351E RID: 13598
		public TMP_Text globalCommodityPricesHeaderDescription;

		// Token: 0x0400351F RID: 13599
		public TMP_Text globalCommodityPricesText_Water;

		// Token: 0x04003520 RID: 13600
		public TMP_Text globalCommodityPricesText_Volatiles;

		// Token: 0x04003521 RID: 13601
		public TMP_Text globalCommodityPricesText_Metals;

		// Token: 0x04003522 RID: 13602
		public TMP_Text globalCommodityPricesText_NobleMetals;

		// Token: 0x04003523 RID: 13603
		public TMP_Text globalCommodityPricesText_Fissiles;

		// Token: 0x04003524 RID: 13604
		public TMP_Text globalCommodityPricesText_Antimatter;

		// Token: 0x04003525 RID: 13605
		public TMP_Text globalCommodityPricesText_Exotics;

		// Token: 0x04003526 RID: 13606
		public TMP_Text globalWarsHeader;

		// Token: 0x04003527 RID: 13607
		public ListManagerBase globalWarsList;

		// Token: 0x04003528 RID: 13608
		public List<Image> globalIdeologyPortions;

		// Token: 0x04003529 RID: 13609
		public TMP_Text globalAtrocitiesHeader;

		// Token: 0x0400352A RID: 13610
		public ListManagerBase atrocitiesGrid;

		// Token: 0x0400352B RID: 13611
		public TMP_Text globalDataHeader;

		// Token: 0x0400352C RID: 13612
		public TMP_Text globalDataData;

		// Token: 0x0400352D RID: 13613
		public TMP_Text globalData_EarthPop;

		// Token: 0x0400352E RID: 13614
		public TMP_Text globalData_SpacePop;

		// Token: 0x0400352F RID: 13615
		public TMP_Text globalData_GDP;

		// Token: 0x04003530 RID: 13616
		public TMP_Text globalData_PerCapitaGDP;

		// Token: 0x04003531 RID: 13617
		public TooltipTrigger enviroTip;

		// Token: 0x04003532 RID: 13618
		public TMP_Text alienCouncilorsHeaderText;

		// Token: 0x04003533 RID: 13619
		public TMP_Text alienEventsHeaderText;

		// Token: 0x04003534 RID: 13620
		public TMP_Text alienSitesHeaderText;

		// Token: 0x04003535 RID: 13621
		public TMP_Text alienFleetsHeaderText;

		// Token: 0x04003536 RID: 13622
		public TMP_Text alienHabsHeaderText;

		// Token: 0x04003537 RID: 13623
		[Header("LeaderBioPanel")]
		public GameObject leaderBioDimmerObject;

		// Token: 0x04003538 RID: 13624
		public GameObject leaderBioPanelObject;

		// Token: 0x04003539 RID: 13625
		public Image mediumFactionIcon;

		// Token: 0x0400353A RID: 13626
		public Image smallFactionIcon;

		// Token: 0x0400353B RID: 13627
		public TMP_Text leaderPanelFactionName;

		// Token: 0x0400353C RID: 13628
		public TMP_Text leaderName;

		// Token: 0x0400353D RID: 13629
		public TMP_Text leaderAddress;

		// Token: 0x0400353E RID: 13630
		public TMP_Text leaderBirth;

		// Token: 0x0400353F RID: 13631
		public TMP_Text leaderJob;

		// Token: 0x04003540 RID: 13632
		public TMP_Text leaderAgenda;

		// Token: 0x04003541 RID: 13633
		public TMP_Text leaderBackground;

		// Token: 0x04003542 RID: 13634
		public TMP_Text leaderQuote;

		// Token: 0x04003543 RID: 13635
		public VideoPlayer leaderVideo;

		// Token: 0x04003544 RID: 13636
		public Image leaderBioPortrait;

		// Token: 0x04003545 RID: 13637
		[Header("SpacebodyTab")]
		public TMP_Text spacebodyHeaderName;

		// Token: 0x04003546 RID: 13638
		public TMP_Text spacebodyHeaderDescription;

		// Token: 0x04003547 RID: 13639
		public TMP_Text spacebodyHeaderMiningDescription;

		// Token: 0x04003548 RID: 13640
		public TMP_Text spacebodyHeaderOrbit;

		// Token: 0x04003549 RID: 13641
		public TMP_Text spacebodyHeaderDimensions;

		// Token: 0x0400354A RID: 13642
		public TMP_Text habSiteHeaderName;

		// Token: 0x0400354B RID: 13643
		public TMP_Text habSiteHeaderDescription;

		// Token: 0x0400354C RID: 13644
		public TMP_Text habSiteHeaderSpacebodyName;

		// Token: 0x0400354D RID: 13645
		public TMP_Text habSiteHeaderHabName;

		// Token: 0x0400354E RID: 13646
		public TMP_Text basesHeaderName;

		// Token: 0x0400354F RID: 13647
		public TMP_Text stationsHeaderName;

		// Token: 0x04003550 RID: 13648
		public TMP_Text spacebodyLaunchWindowHeader;

		// Token: 0x04003551 RID: 13649
		public TMP_Text habSiteLaunchWindowHeader;

		// Token: 0x04003552 RID: 13650
		public TMP_Text spaceBodyTagWindowHeader;

		// Token: 0x04003553 RID: 13651
		public IntelScreenController.OnExitCallback OnExit;

		// Token: 0x04003554 RID: 13652
		public Button probeAllButton;

		// Token: 0x04003555 RID: 13653
		public TMP_Text probeAllButtonText;

		// Token: 0x04003556 RID: 13654
		public TMP_Text probeAllButtonCost;

		// Token: 0x04003557 RID: 13655
		public ListManagerBase alienCouncilorsList;

		// Token: 0x04003558 RID: 13656
		public ListManagerBase alienEarthAssetsList;

		// Token: 0x04003559 RID: 13657
		public ListManagerBase alienEventsList;

		// Token: 0x0400355A RID: 13658
		public ListManagerBase alienFleetsList;

		// Token: 0x0400355B RID: 13659
		public ListManagerBase alienHabsList;

		// Token: 0x0400355C RID: 13660
		private int alienSkipEventsValue;

		// Token: 0x0400355D RID: 13661
		public Button forwardInTimeButton;

		// Token: 0x0400355E RID: 13662
		public Button backInTimeButton;

		// Token: 0x020010AA RID: 4266
		// (Invoke) Token: 0x0600842D RID: 33837
		public delegate void OnExitCallback();
	}
}
