using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000804 RID: 2052
	public class SkirmishShipListItemController : MonoBehaviour
	{
		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06004A05 RID: 18949 RVA: 0x001EF616 File Offset: 0x001ED816
		private bool isAddShipButton
		{
			get
			{
				return this.shipIndex == -1;
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06004A06 RID: 18950 RVA: 0x001EF621 File Offset: 0x001ED821
		private TISpaceShipTemplate shipTemplate
		{
			get
			{
				if (this.isAddShipButton)
				{
					return null;
				}
				return TemplateManager.Find<TISpaceShipTemplate>(this.fleetTemplate.shipsInFleet[this.shipIndex].shipTemplateName, false);
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06004A07 RID: 18951 RVA: 0x001EF64E File Offset: 0x001ED84E
		public SkirmishMenuController skirmishMenu
		{
			get
			{
				return base.GetComponentInParent<SkirmishMenuController>();
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06004A08 RID: 18952 RVA: 0x001EF656 File Offset: 0x001ED856
		private static string importString
		{
			get
			{
				return Loc.T("UI.StartScreen.Skirmish.Import");
			}
		}

		// Token: 0x06004A09 RID: 18953 RVA: 0x001EF662 File Offset: 0x001ED862
		public void Initialize(StartMenuController masterController, TISpaceFleetTemplate fleetTemplate, int idx, int fleetIdx)
		{
			this.masterController = masterController;
			this.fleetTemplate = fleetTemplate;
			this.shipIndex = idx;
			this.fleetIdx = fleetIdx;
			this.PopulateShipDropdown();
		}

		// Token: 0x06004A0A RID: 18954 RVA: 0x001EF688 File Offset: 0x001ED888
		private void SetShipDamageImages()
		{
			if (this.isAddShipButton)
			{
				return;
			}
			TISpaceShipTemplate shipTemplate = this.shipTemplate;
			this.noseImage.sprite = TIUtilities.assetLoader.LoadAsset<Sprite>(shipTemplate.hullTemplate.combatUINosePath_OK(shipTemplate.hullAppearanceIndex));
			this.lateralImage.sprite = TIUtilities.assetLoader.LoadAsset<Sprite>(shipTemplate.hullTemplate.combatUIMidPath_OK(shipTemplate.hullAppearanceIndex));
			this.tailImage.sprite = TIUtilities.assetLoader.LoadAsset<Sprite>(shipTemplate.hullTemplate.combatUITailPath_OK(shipTemplate.hullAppearanceIndex));
			if (!shipTemplate.isAlien && !shipTemplate.hullTemplate.simpleHull)
			{
				this.radiatorImage.sprite = TIUtilities.assetLoader.LoadAsset<Sprite>(shipTemplate.radiatorTemplate.combatUIPath_On_OK(shipTemplate.hullTemplate, shipTemplate.hullAppearanceIndex));
				this.driveImage.sprite = TIUtilities.assetLoader.LoadAsset<Sprite>(shipTemplate.driveTemplate.combatUIPath_OK(shipTemplate.hullTemplate, shipTemplate.hullAppearanceIndex));
				this.radiatorImage.enabled = true;
				this.driveImage.enabled = true;
				return;
			}
			this.radiatorImage.enabled = false;
			this.driveImage.enabled = false;
		}

		// Token: 0x06004A0B RID: 18955 RVA: 0x001EF7B8 File Offset: 0x001ED9B8
		public void PopulateShipDropdown()
		{
			this.shipDropdown.ClearOptions();
			TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData();
			TISpaceShipTemplate shipTemplate = this.shipTemplate;
			foreach (TISpaceShipTemplate tispaceShipTemplate in this.masterController.ships)
			{
				if (!tispaceShipTemplate.hideInSkirmish && (this.fleetIdx == 1 || tispaceShipTemplate.factionName != "AlienCouncil"))
				{
					string text = Loc.T("UI.StartScreen.SkirmishShipDropdownLineItem", new object[]
					{
						tispaceShipTemplate.fullClassName,
						TemplateManager.global.spaceCombatScoreInlineSpritePath,
						tispaceShipTemplate.TemplateSpaceCombatValue(false, -1f, 1f, false).ToString("N0")
					});
					bool flag = !this.isAddShipButton && tispaceShipTemplate.fullClassName == shipTemplate.fullClassName;
					bool flag2 = this.masterController.ImportedShipTemplates.Contains(tispaceShipTemplate);
					if (tispaceShipTemplate.isAlien)
					{
						text = TIUtilities.PurpleLine(text);
					}
					else if (flag2)
					{
						text = TIUtilities.FactionLine(text, SkirmishShipListItemController.factions[tispaceShipTemplate.factionName]);
					}
					TMP_Dropdown.OptionData optionData2 = new TMP_Dropdown.OptionData(text);
					this.shipDropdown.options.Add(optionData2);
					if ((this.selectImportedDesign && flag2) || (!this.selectImportedDesign && flag))
					{
						optionData = optionData2;
					}
				}
			}
			this.shipDropdown.options.Add(new TMP_Dropdown.OptionData(SkirmishShipListItemController.importString));
			this.selectImportedDesign = false;
			if (!this.isAddShipButton)
			{
				this.shipDropdown.value = this.shipDropdown.options.IndexOf(optionData);
			}
			else
			{
				this.shipDropdown.SetValueWithoutNotify(this.shipDropdown.options.IndexOf(optionData));
			}
			this.shipDropdown.RefreshShownValue();
			this.SetTooltipDelegate();
			this.SetShipDamageImages();
		}

		// Token: 0x06004A0C RID: 18956 RVA: 0x001EF9BC File Offset: 0x001EDBBC
		public void OnShipDropdownChanged()
		{
			string text = this.shipDropdown.options[this.shipDropdown.value].text;
			int num = text.LastIndexOf(':');
			if (num != -1)
			{
				text = this.shipDropdown.options[this.shipDropdown.value].text.Substring(0, num);
			}
			text = new Regex("[\\uFF1A]").Split(text, 0)[0];
			if (text == SkirmishShipListItemController.importString)
			{
				this.masterController.loadMenuController.EnterImportMode(delegate(SaveStructure saveStructure)
				{
					SkirmishShipListItemController.factions = saveStructure.gamestates[typeof(TIPlayerState)].Values.Select<TIGameState, TIFactionState>((TIGameState x) => (x as TIPlayerState).faction).ToDictionary<TIFactionState, string, TIFactionState>((TIFactionState x) => x.templateName, (TIFactionState x) => x);
					SkirmishShipListItemController[] componentsInChildren = this.skirmishMenu.GetComponentsInChildren<SkirmishShipListItemController>();
					IEnumerable<TISpaceShipTemplate> enumerable = SkirmishShipListItemController.factions.Values.First<TIFactionState>((TIFactionState x) => !x.player.isAI).shipDesigns.ToList<TISpaceShipTemplate>();
					List<TISpaceShipTemplate> list = SkirmishShipListItemController.factions.Values.Where<TIFactionState>((TIFactionState x) => x.player.isAI).SelectMany<TIFactionState, TISpaceShipTemplate>(delegate(TIFactionState faction)
					{
						bool includeAllAIDesigns = TIGlobalConfig.globalConfig.importAllAIShipDesignsInSkirmish;
						IOrderedEnumerable<TISpaceShipTemplate> orderedEnumerable = (from x in faction.shipDesigns
							where includeAllAIDesigns || x.combatant
							orderby faction.ships.Count<TISpaceShipState>((TISpaceShipState y) => y.templateName == x.dataName) descending
							select x).ThenBy<TISpaceShipTemplate, int>(delegate(TISpaceShipTemplate x)
						{
							Func<ShipConstructionQueueItem, bool> <>9__15;
							return faction.nShipyardQueues.Sum<KeyValuePair<TIHabModuleState, List<ShipConstructionQueueItem>>>(delegate(KeyValuePair<TIHabModuleState, List<ShipConstructionQueueItem>> y)
							{
								IEnumerable<ShipConstructionQueueItem> value = y.Value;
								Func<ShipConstructionQueueItem, bool> func;
								if ((func = <>9__15) == null)
								{
									func = (<>9__15 = (ShipConstructionQueueItem z) => z.shipDesign == x);
								}
								return value.Count<ShipConstructionQueueItem>(func);
							});
						});
						if (includeAllAIDesigns)
						{
							return orderedEnumerable;
						}
						return (from x in orderedEnumerable
							group x by x.hullName).SelectMany<IGrouping<string, TISpaceShipTemplate>, TISpaceShipTemplate>((IGrouping<string, TISpaceShipTemplate> x) => x.Take<TISpaceShipTemplate>(1));
					}).ToList<TISpaceShipTemplate>();
					List<TISpaceShipTemplate> list2 = enumerable.Concat<TISpaceShipTemplate>(list).ToList<TISpaceShipTemplate>();
					this.masterController.ImportedShipTemplates = list2;
					SkirmishShipListItemController.suppressMasterNotify = true;
					this.selectImportedDesign = true;
					SkirmishShipListItemController[] array = componentsInChildren;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].PopulateShipDropdown();
					}
					SkirmishShipListItemController.suppressMasterNotify = false;
					this.masterController.OnShipDropdownChanged();
					this.masterController.menuManager.ShowMenu(this.skirmishMenu.menu);
				}, delegate
				{
					this.masterController.menuManager.ShowMenu(this.skirmishMenu.menu);
				});
				this.shipDropdown.SetValueWithoutNotify(this.previousShipDropdownValue);
				return;
			}
			text = Regex.Replace(text, "<[^>]+>|&nbsp;", "").Trim();
			if (!this.isAddShipButton)
			{
				this.fleetTemplate.shipsInFleet[this.shipIndex] = new TISpaceFleetTemplate.ShipFleetDefinition(this.masterController.shipDictionary[text].dataName);
			}
			else
			{
				this.AddSpecificShip(new TISpaceFleetTemplate.ShipFleetDefinition(this.masterController.shipDictionary[text].dataName));
			}
			if (!SkirmishShipListItemController.suppressMasterNotify)
			{
				this.masterController.OnShipDropdownChanged();
			}
			this.SetShipDamageImages();
			this.SetTooltipDelegate();
			this.previousShipDropdownValue = this.shipDropdown.value;
		}

		// Token: 0x06004A0D RID: 18957 RVA: 0x001EFB1B File Offset: 0x001EDD1B
		public static void InsertImportedDesigns(Dictionary<string, TISpaceShipTemplate> shipDictionary, List<TISpaceShipTemplate> ships)
		{
		}

		// Token: 0x06004A0E RID: 18958 RVA: 0x001EFB1D File Offset: 0x001EDD1D
		private void SetTooltipDelegate()
		{
			if (this.isAddShipButton)
			{
				this.SetAddShipButtonDropdownTooltipDelegates();
				return;
			}
			this.shipSummaryTip.SetDelegate("BodyText", () => this.shipTemplate.quickSummary(false, null, false, false, false));
		}

		// Token: 0x06004A0F RID: 18959 RVA: 0x001EFB4C File Offset: 0x001EDD4C
		public void SetAddShipButtonDropdownTooltipDelegates()
		{
			if (!this.isAddShipButton || !this.shipDropdown.IsExpanded)
			{
				return;
			}
			this.dropdownItems = this.shipDropdown.transform.parent.GetComponentsInChildren<SkirmishAddShipDropdownItem>();
			if (this.dropdownItems == null || this.dropdownItems.Length == 0)
			{
				return;
			}
			List<TISpaceShipTemplate> list = new List<TISpaceShipTemplate>();
			foreach (TISpaceShipTemplate tispaceShipTemplate in this.masterController.ships)
			{
				if (!tispaceShipTemplate.hideInSkirmish && (this.fleetIdx == 1 || tispaceShipTemplate.factionName != "AlienCouncil"))
				{
					list.Add(tispaceShipTemplate);
				}
			}
			for (int i = 0; i < this.dropdownItems.Length; i++)
			{
				if (i == this.dropdownItems.Length - 1)
				{
					this.dropdownItems[i].SetTooltipDelegate(SkirmishShipListItemController.importString);
				}
				else
				{
					this.dropdownItems[i].SetTooltipDelegate(list[i].quickSummary(false, null, false, false, false));
				}
			}
		}

		// Token: 0x06004A10 RID: 18960 RVA: 0x001EFC64 File Offset: 0x001EDE64
		public void OnTrashSelected()
		{
			if (this.fleetTemplate.shipsInFleet.Count > 1)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
				this.fleetTemplate.shipsInFleet.Remove(this.fleetTemplate.shipsInFleet[this.shipIndex]);
				this.masterController.PopulateSkirmishDropdowns();
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x06004A11 RID: 18961 RVA: 0x001EFCD0 File Offset: 0x001EDED0
		public void AddShipSelected()
		{
			this.fleetTemplate.shipsInFleet.Add(new TISpaceFleetTemplate.ShipFleetDefinition(this.fleetTemplate.shipsInFleet[this.fleetTemplate.shipsInFleet.Count - 1].shipTemplateName));
			this.masterController.PopulateSkirmishDropdowns();
		}

		// Token: 0x06004A12 RID: 18962 RVA: 0x001EFD24 File Offset: 0x001EDF24
		public void AddSpecificShip(TISpaceFleetTemplate.ShipFleetDefinition NewShip)
		{
			this.fleetTemplate.shipsInFleet.Add(NewShip);
			this.masterController.PopulateSkirmishDropdowns();
		}

		// Token: 0x06004A13 RID: 18963 RVA: 0x001EFD42 File Offset: 0x001EDF42
		public void DuplicateShip()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.AddSpecificShip(this.fleetTemplate.shipsInFleet[this.shipIndex]);
		}

		// Token: 0x04002AF0 RID: 10992
		public TMP_Dropdown shipDropdown;

		// Token: 0x04002AF1 RID: 10993
		private StartMenuController masterController;

		// Token: 0x04002AF2 RID: 10994
		private TISpaceFleetTemplate fleetTemplate;

		// Token: 0x04002AF3 RID: 10995
		private int shipIndex;

		// Token: 0x04002AF4 RID: 10996
		private int fleetIdx;

		// Token: 0x04002AF5 RID: 10997
		[Header("Only for Ship List")]
		public Image noseImage;

		// Token: 0x04002AF6 RID: 10998
		public Image lateralImage;

		// Token: 0x04002AF7 RID: 10999
		public Image tailImage;

		// Token: 0x04002AF8 RID: 11000
		public Image driveImage;

		// Token: 0x04002AF9 RID: 11001
		public Image radiatorImage;

		// Token: 0x04002AFA RID: 11002
		public TooltipTrigger shipSummaryTip;

		// Token: 0x04002AFB RID: 11003
		private SkirmishAddShipDropdownItem[] dropdownItems;

		// Token: 0x04002AFC RID: 11004
		private bool selectImportedDesign;

		// Token: 0x04002AFD RID: 11005
		private int previousShipDropdownValue = -1;

		// Token: 0x04002AFE RID: 11006
		private static bool suppressMasterNotify;

		// Token: 0x04002AFF RID: 11007
		private static Dictionary<string, TIFactionState> factions;
	}
}
