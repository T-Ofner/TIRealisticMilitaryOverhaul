using System;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000862 RID: 2146
	public class HabListItem : MonoBehaviour
	{
		// Token: 0x06004F77 RID: 20343 RVA: 0x00223A66 File Offset: 0x00221C66
		private void Awake()
		{
			this.Init();
		}

		// Token: 0x06004F78 RID: 20344 RVA: 0x00223A6E File Offset: 0x00221C6E
		private void Start()
		{
			this.Init();
		}

		// Token: 0x06004F79 RID: 20345 RVA: 0x00223A78 File Offset: 0x00221C78
		private void Init()
		{
			if (this.hasInit)
			{
				return;
			}
			this.button.onClick.AddListener(new UnityAction(this.OnSelect));
			this.hasInit = true;
			this.defendedExpiration.SetDelegate("BodyText", () => this.defendedTip());
		}

		// Token: 0x06004F7A RID: 20346 RVA: 0x00223AD0 File Offset: 0x00221CD0
		private void AddListeners()
		{
			GameControl.eventManager.AddListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.UpdateData), null, this.habState, true, false);
			GameControl.eventManager.AddListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.UpdateData), null, this.habState, true, false);
			GameControl.eventManager.AddListener<HabPowerManagementUpdated>(new EventManager.EventDelegate<HabPowerManagementUpdated>(this.UpdateData), null, this.habState, true, false);
			GameControl.eventManager.AddListener<HabModuleDestroyed>(new EventManager.EventDelegate<HabModuleDestroyed>(this.UpdateData), null, this.habState, true, false);
			GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.UpdateData), null, this.habState, true, false);
			GameControl.eventManager.AddListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.UpdateData), null, this.habState, true, false);
			GameControl.eventManager.AddListener<HabDefendInterestsUpdated>(new EventManager.EventDelegate<HabDefendInterestsUpdated>(this.UpdateData), null, this.habState, true, false);
			GameControl.eventManager.AddListener<BeginBombardment>(new EventManager.EventDelegate<BeginBombardment>(this.UpdateData), null, this.habState, true, false);
			GameControl.eventManager.AddListener<EndBombardment>(new EventManager.EventDelegate<EndBombardment>(this.UpdateData), null, this.habState, true, false);
			GameControl.eventManager.AddListener<BeginHabAssault>(new EventManager.EventDelegate<BeginHabAssault>(this.UpdateData), null, this.habState, true, false);
			GameControl.eventManager.AddListener<EndHabAssault>(new EventManager.EventDelegate<EndHabAssault>(this.UpdateData), null, this.habState, true, false);
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x00223C34 File Offset: 0x00221E34
		private void RemoveListeners()
		{
			GameControl.eventManager.RemoveListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.UpdateData), null);
			GameControl.eventManager.RemoveListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.UpdateData), null);
			GameControl.eventManager.RemoveListener<HabPowerManagementUpdated>(new EventManager.EventDelegate<HabPowerManagementUpdated>(this.UpdateData), null);
			GameControl.eventManager.RemoveListener<HabModuleDestroyed>(new EventManager.EventDelegate<HabModuleDestroyed>(this.UpdateData), null);
			GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.UpdateData), null);
			GameControl.eventManager.RemoveListener<FleetUndocks>(new EventManager.EventDelegate<FleetUndocks>(this.UpdateData), null);
			GameControl.eventManager.RemoveListener<HabDefendInterestsUpdated>(new EventManager.EventDelegate<HabDefendInterestsUpdated>(this.UpdateData), null);
			GameControl.eventManager.RemoveListener<BeginBombardment>(new EventManager.EventDelegate<BeginBombardment>(this.UpdateData), null);
			GameControl.eventManager.RemoveListener<EndBombardment>(new EventManager.EventDelegate<EndBombardment>(this.UpdateData), null);
			GameControl.eventManager.RemoveListener<BeginHabAssault>(new EventManager.EventDelegate<BeginHabAssault>(this.UpdateData), null);
			GameControl.eventManager.RemoveListener<EndHabAssault>(new EventManager.EventDelegate<EndHabAssault>(this.UpdateData), null);
		}

		// Token: 0x06004F7C RID: 20348 RVA: 0x00223D40 File Offset: 0x00221F40
		private void OnSelect()
		{
			HabitatsScreenController habitatsScreenController = this.Previewer as HabitatsScreenController;
			if (habitatsScreenController != null && habitatsScreenController.applyingMassTemplates)
			{
				habitatsScreenController.SetSelectedStatus(this.habState, !habitatsScreenController.selectedHabList.Contains(this.habState), false);
				habitatsScreenController.MassHabTemplateUpdateManagementQuery();
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				return;
			}
			this.Previewer.SelectHabFromMenu(this.habState);
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x00223DA9 File Offset: 0x00221FA9
		public void SetHabState(TIHabState habState, HabitatsScreenController controller, IHabitatsPreviewer previewer)
		{
			this.RemoveListeners();
			this.habState = habState;
			this.controller = controller;
			this.Previewer = previewer;
			this.AddListeners();
			this.UpdateItem();
		}

		// Token: 0x06004F7E RID: 20350 RVA: 0x00223DD2 File Offset: 0x00221FD2
		public void SetTextColor(Color color)
		{
			this.habName.color = color;
			this.habLocation.color = color;
		}

		// Token: 0x06004F7F RID: 20351 RVA: 0x00223DEC File Offset: 0x00221FEC
		public void SetHighlight(bool highlight)
		{
			this.button.image.sprite = (highlight ? this.buttonSelectedBackground : this.buttonDefaultBackground);
		}

		// Token: 0x06004F80 RID: 20352 RVA: 0x00223E0F File Offset: 0x0022200F
		public void UpdateData(HabModuleConstructionStatusChange e)
		{
			this.UpdateItem();
		}

		// Token: 0x06004F81 RID: 20353 RVA: 0x00223E17 File Offset: 0x00222017
		public void UpdateData(HabPowerManagementUpdated e)
		{
			this.UpdateItem();
		}

		// Token: 0x06004F82 RID: 20354 RVA: 0x00223E1F File Offset: 0x0022201F
		public void UpdateData(HabModuleDestroyed e)
		{
			this.UpdateItem();
		}

		// Token: 0x06004F83 RID: 20355 RVA: 0x00223E27 File Offset: 0x00222027
		public void UpdateData(FleetArrivesAtDestination e)
		{
			this.UpdateItem();
		}

		// Token: 0x06004F84 RID: 20356 RVA: 0x00223E2F File Offset: 0x0022202F
		public void UpdateData(FleetUndocks e)
		{
			this.UpdateItem();
		}

		// Token: 0x06004F85 RID: 20357 RVA: 0x00223E37 File Offset: 0x00222037
		public void UpdateData(HabDefendInterestsUpdated e)
		{
			this.UpdateItem();
		}

		// Token: 0x06004F86 RID: 20358 RVA: 0x00223E3F File Offset: 0x0022203F
		public void UpdateData(SectorAssignedToFaction e)
		{
			this.UpdateItem();
		}

		// Token: 0x06004F87 RID: 20359 RVA: 0x00223E47 File Offset: 0x00222047
		public void UpdateData(BeginBombardment e)
		{
			this.UpdateItem();
		}

		// Token: 0x06004F88 RID: 20360 RVA: 0x00223E4F File Offset: 0x0022204F
		public void UpdateData(EndBombardment e)
		{
			this.UpdateItem();
		}

		// Token: 0x06004F89 RID: 20361 RVA: 0x00223E57 File Offset: 0x00222057
		public void UpdateData(BeginHabAssault e)
		{
			this.UpdateItem();
		}

		// Token: 0x06004F8A RID: 20362 RVA: 0x00223E5F File Offset: 0x0022205F
		public void UpdateData(EndHabAssault e)
		{
			this.UpdateItem();
		}

		// Token: 0x06004F8B RID: 20363 RVA: 0x00223E67 File Offset: 0x00222067
		public string defendedTip()
		{
			return Loc.T("UI.Habs.DefendTip", new object[]
			{
				this.habState.displayName,
				this.habState.coreDefendExpiration.ToCustomDateString()
			});
		}

		// Token: 0x06004F8C RID: 20364 RVA: 0x00223E9C File Offset: 0x0022209C
		public void UpdateItem()
		{
			if (this.habState == null || this.habState.deleted || this.habState.archived)
			{
				return;
			}
			base.gameObject.name = this.habState.displayName;
			bool flag = GameControl.control.activePlayer.victoryTemplate.GetConditionBlockingSpaceAssets(GameControl.control.activePlayer).Contains(this.habState);
			StringBuilder stringBuilder = new StringBuilder(this.habState.displayName);
			if (flag)
			{
				stringBuilder.Append(TIGlobalConfig.globalConfig.victoryItemInlineSpritePath);
			}
			if (this.habState.underAssault || this.habState.underBombardment || (this.habState.IsStation && this.habState.dockedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => !x.faction.permanentAlly(this.habState.faction))))
			{
				stringBuilder.Append(TIGlobalConfig.globalConfig.armyBattleInlineSpritePath);
			}
			this.habName.SetText(stringBuilder.ToString());
			this.habLocation.SetText(this.habState.LocationName);
			this.habIcon.sprite = this.habState.icon;
			this.defendedObjectIcon.SetActive(this.habState.coreDefended);
			this.habPowerAlertIcon.SetActive(this.habState.FunctionalModules().Any<TIHabModuleState>((TIHabModuleState x) => !x.powered));
			this.underConstructionIcon.SetActive(this.habState.AllModules().Any<TIHabModuleState>((TIHabModuleState x) => x.underConstruction));
			GameControl.assetLoader.LoadAssetForImageAssignment(string.Format("icons_2d/ICO_MaxTier{0}", this.habState.tier), this.tierIcon);
			if (this.habState.dockedFleets.Count > 0)
			{
				this.dockedFleetIconObject.SetActive(true);
				this.dockedFleetIcon.sprite = this.habState.dockedFleets[0].icon;
			}
			else
			{
				this.dockedFleetIconObject.SetActive(false);
			}
			if (GameControl.control.activePlayer == this.habState.faction)
			{
				if (this.habState.AvailableSlots().Count > 0 || this.habState.OkayModules().Any<TIHabModuleState>((TIHabModuleState x) => x.CanUpgrade(this.habState.faction)))
				{
					this.availableBuildSlotsObject.SetActive(true);
				}
				else
				{
					this.availableBuildSlotsObject.SetActive(false);
				}
			}
			else
			{
				this.availableBuildSlotsObject.SetActive(false);
			}
			if (this.habState.customHabIconResource != "")
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(this.habState.customHabIconResource, this.customHabIcon);
				this.customHabIcon.gameObject.SetActive(true);
			}
			else
			{
				this.customHabIcon.gameObject.SetActive(false);
			}
			if (this.habState.IsStation)
			{
				for (int i = 1; i <= 4; i++)
				{
					if (this.habState.sectors[i].active)
					{
						this.SectorIcon[i - 1].enabled = true;
						GameControl.assetLoader.LoadAssetForImageAssignment(this.habState.sectors[i].iconResource, this.SectorIcon[i - 1]);
					}
					else
					{
						this.SectorIcon[i - 1].enabled = false;
					}
				}
			}
			else
			{
				for (int j = 1; j <= 4; j++)
				{
					switch (j)
					{
					case 1:
						this.SectorIcon[0].enabled = this.habState.sectors[4].active;
						if (this.habState.sectors[4].active)
						{
							GameControl.assetLoader.LoadAssetForImageAssignment(this.habState.sectors[4].iconResource, this.SectorIcon[0]);
						}
						break;
					case 2:
						this.SectorIcon[1].enabled = this.habState.sectors[2].active;
						if (this.habState.sectors[2].active)
						{
							GameControl.assetLoader.LoadAssetForImageAssignment(this.habState.sectors[2].iconResource, this.SectorIcon[1]);
						}
						break;
					case 3:
						this.SectorIcon[2].enabled = this.habState.sectors[3].active;
						if (this.habState.sectors[3].active)
						{
							GameControl.assetLoader.LoadAssetForImageAssignment(this.habState.sectors[3].iconResource, this.SectorIcon[2]);
						}
						break;
					case 4:
						this.SectorIcon[3].enabled = this.habState.sectors[1].active;
						if (this.habState.sectors[1].active)
						{
							GameControl.assetLoader.LoadAssetForImageAssignment(this.habState.sectors[1].iconResource, this.SectorIcon[3]);
						}
						break;
					}
				}
			}
			TISpaceBodyState ref_spaceBody = this.habState.ref_spaceBody;
			if (ref_spaceBody != null && ref_spaceBody.isaMoon)
			{
				this.locationSortValue = this.habState.ref_spaceBody.semiMajorAxis_AU + this.habState.ref_spaceBody.barycenter.semiMajorAxis_AU;
			}
			else
			{
				this.locationSortValue = this.habState.ref_naturalSpaceObject.semiMajorAxis_AU;
			}
			this.MCSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.MissionControl, false, false);
			this.WaterSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Water, false, false);
			this.VolatilesSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Volatiles, false, false);
			this.MetalsSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Metals, false, false);
			this.NobleMetalsSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.NobleMetals, false, false);
			this.FissilesSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Fissiles, false, false);
			this.AntimatterSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Antimatter, false, false);
			this.ExoticsSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Exotics, false, false);
			this.ResupplySortValue = this.habState.AllowsResupply(this.habState.coreFaction, false, false);
			this.ShipyardSortValue = this.habState.AllowsShipConstruction(this.habState.coreFaction, false, false);
			this.ConstructionSortValue = this.habState.AllModules().Any<TIHabModuleState>((TIHabModuleState x) => x.underConstruction);
			this.TierSortValue = this.habState.tier;
			this.PopulationSortValue = this.habState.crew;
			this.PowerSortValue = this.habState.FunctionalModules().Any<TIHabModuleState>((TIHabModuleState x) => !x.powered);
			this.ModuleConstructionSortValue = this.habState.GetModuleConstructionTimeModifier(false, null) < 1f;
			this.MoneySortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Money, false, false);
			this.InfluenceSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Influence, false, false);
			this.OpsSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Operations, false, false);
			this.ResearchSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Research, false, false);
			this.ProjectsSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Projects, false, false);
			this.BoostSortValue = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, FactionResource.Boost, false, false);
			this.SetHighlight(this.controller.selectedHabList.Contains(this.habState));
			this.UpdateHabData();
		}

		// Token: 0x06004F8D RID: 20365 RVA: 0x00224700 File Offset: 0x00222900
		private void UpdateHabData()
		{
			if (!this.habState.IsAlien())
			{
				this.populationText.SetText(this.PopulationSortValue.ToString("N0"));
				int num = 0;
				foreach (FactionResource factionResource in Enums.FactionResources)
				{
					StringBuilder stringBuilder = new StringBuilder();
					float netCurrentMonthlyIncome = this.habState.GetNetCurrentMonthlyIncome(this.habState.coreFaction, factionResource, false, false);
					if (netCurrentMonthlyIncome != 0f)
					{
						stringBuilder.Append(TIUtilities.InlineResourceStr(factionResource)).Append(TIUtilities.FormatSmallNumber(netCurrentMonthlyIncome, 1, 0, true, false));
					}
					else
					{
						stringBuilder.Append(string.Empty);
					}
					if ((factionResource == FactionResource.Exotics && (!GameControl.control.activePlayer.ref_faction.UnlockedExotics || GameControl.control.activePlayer.ref_faction.GetCurrentResourceAmount(FactionResource.Exotics) <= 0f)) || (factionResource == FactionResource.Antimatter && (!GameControl.control.activePlayer.ref_faction.UnlockedAntimatter || GameControl.control.activePlayer.ref_faction.GetDailyIncome(FactionResource.Antimatter, false, false) <= 0f)))
					{
						this.resourcesText[num].SetText(string.Empty);
					}
					else
					{
						this.resourcesText[num].SetText(stringBuilder);
					}
					num++;
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				foreach (TechCategory techCategory in Enums.TechCategories)
				{
					float netTechBonusByFaction = this.habState.GetNetTechBonusByFaction(techCategory, this.habState.coreFaction, false);
					if (netTechBonusByFaction != 0f)
					{
						stringBuilder2.Append(TIGenericTechTemplate.categoryInlineSprite(techCategory)).Append(netTechBonusByFaction.ToPercent("P0")).Append(" ");
					}
				}
				this.techText.SetText(stringBuilder2);
				this.resupplyImage.enabled = this.ResupplySortValue;
				this.shipConstructionImage.enabled = this.ShipyardSortValue;
				this.moduleConstructionTimeImage.enabled = this.ModuleConstructionSortValue;
				this.defenseText.SetText(this.habState.SpaceCombatValue().ToString("N0"));
				this.assaultText.SetText(this.habState.AssaultCombatValue(true).ToString("N0"));
				return;
			}
			this.populationText.SetText(string.Empty);
			for (int j = 0; j < this.resourcesText.Length; j++)
			{
				this.resourcesText[j].SetText(string.Empty);
			}
			this.techText.SetText(string.Empty);
			this.resupplyImage.enabled = false;
			this.shipConstructionImage.enabled = false;
			this.moduleConstructionTimeImage.enabled = false;
			this.defenseText.SetText(string.Empty);
			this.assaultText.SetText(string.Empty);
		}

		// Token: 0x06004F8E RID: 20366 RVA: 0x002249D4 File Offset: 0x00222BD4
		private void OnDestroy()
		{
			this.RemoveListeners();
			this.RemoveButtonListeners();
		}

		// Token: 0x06004F8F RID: 20367 RVA: 0x002249E2 File Offset: 0x00222BE2
		private void RemoveButtonListeners()
		{
			this.button.onClick.RemoveListener(new UnityAction(this.OnSelect));
		}

		// Token: 0x040032C6 RID: 12998
		public IHabitatsPreviewer Previewer;

		// Token: 0x040032C7 RID: 12999
		private bool hasInit;

		// Token: 0x040032C8 RID: 13000
		public HabitatsScreenController controller;

		// Token: 0x040032C9 RID: 13001
		public Image habIcon;

		// Token: 0x040032CA RID: 13002
		public Image[] SectorIcon = new Image[4];

		// Token: 0x040032CB RID: 13003
		public TMP_Text habName;

		// Token: 0x040032CC RID: 13004
		public TMP_Text habLocation;

		// Token: 0x040032CD RID: 13005
		public Button button;

		// Token: 0x040032CE RID: 13006
		public Sprite buttonDefaultBackground;

		// Token: 0x040032CF RID: 13007
		public Sprite buttonSelectedBackground;

		// Token: 0x040032D0 RID: 13008
		public TIHabState habState;

		// Token: 0x040032D1 RID: 13009
		public TooltipTrigger defendedExpiration;

		// Token: 0x040032D2 RID: 13010
		[Header("Icon Container")]
		public Image tierIcon;

		// Token: 0x040032D3 RID: 13011
		public GameObject availableBuildSlotsObject;

		// Token: 0x040032D4 RID: 13012
		public GameObject dockedFleetIconObject;

		// Token: 0x040032D5 RID: 13013
		public Image dockedFleetIcon;

		// Token: 0x040032D6 RID: 13014
		public GameObject habPowerAlertIcon;

		// Token: 0x040032D7 RID: 13015
		public GameObject underConstructionIcon;

		// Token: 0x040032D8 RID: 13016
		public GameObject defendedObjectIcon;

		// Token: 0x040032D9 RID: 13017
		public Image customHabIcon;

		// Token: 0x040032DA RID: 13018
		[Header("Data Container")]
		public TMP_Text populationText;

		// Token: 0x040032DB RID: 13019
		public TMP_Text[] resourcesText;

		// Token: 0x040032DC RID: 13020
		public TMP_Text techText;

		// Token: 0x040032DD RID: 13021
		public Image resupplyImage;

		// Token: 0x040032DE RID: 13022
		public Image shipConstructionImage;

		// Token: 0x040032DF RID: 13023
		public Image moduleConstructionTimeImage;

		// Token: 0x040032E0 RID: 13024
		public TMP_Text defenseText;

		// Token: 0x040032E1 RID: 13025
		public TMP_Text assaultText;

		// Token: 0x040032E2 RID: 13026
		public double locationSortValue;

		// Token: 0x040032E3 RID: 13027
		public float MCSortValue;

		// Token: 0x040032E4 RID: 13028
		public float WaterSortValue;

		// Token: 0x040032E5 RID: 13029
		public float VolatilesSortValue;

		// Token: 0x040032E6 RID: 13030
		public float MetalsSortValue;

		// Token: 0x040032E7 RID: 13031
		public float NobleMetalsSortValue;

		// Token: 0x040032E8 RID: 13032
		public float FissilesSortValue;

		// Token: 0x040032E9 RID: 13033
		public float AntimatterSortValue;

		// Token: 0x040032EA RID: 13034
		public float ExoticsSortValue;

		// Token: 0x040032EB RID: 13035
		public bool ResupplySortValue;

		// Token: 0x040032EC RID: 13036
		public bool ShipyardSortValue;

		// Token: 0x040032ED RID: 13037
		public bool ConstructionSortValue;

		// Token: 0x040032EE RID: 13038
		public int TierSortValue;

		// Token: 0x040032EF RID: 13039
		public int PopulationSortValue;

		// Token: 0x040032F0 RID: 13040
		public bool PowerSortValue;

		// Token: 0x040032F1 RID: 13041
		public bool ModuleConstructionSortValue;

		// Token: 0x040032F2 RID: 13042
		public float MoneySortValue;

		// Token: 0x040032F3 RID: 13043
		public float InfluenceSortValue;

		// Token: 0x040032F4 RID: 13044
		public float OpsSortValue;

		// Token: 0x040032F5 RID: 13045
		public float ResearchSortValue;

		// Token: 0x040032F6 RID: 13046
		public float ProjectsSortValue;

		// Token: 0x040032F7 RID: 13047
		public float BoostSortValue;
	}
}
