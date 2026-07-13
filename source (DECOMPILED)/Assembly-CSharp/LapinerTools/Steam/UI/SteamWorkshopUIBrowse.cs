using System;
using System.Collections.Generic;
using LapinerTools.Steam.Data;
using LapinerTools.uMyGUI;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Modding;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LapinerTools.Steam.UI
{
	// Token: 0x0200052E RID: 1326
	public class SteamWorkshopUIBrowse : MonoBehaviour
	{
		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06002175 RID: 8565 RVA: 0x000AF472 File Offset: 0x000AD672
		public static SteamWorkshopUIBrowse Instance
		{
			get
			{
				if (SteamWorkshopUIBrowse.s_instance == null)
				{
					SteamWorkshopUIBrowse.s_instance = global::UnityEngine.Object.FindObjectOfType<SteamWorkshopUIBrowse>();
				}
				return SteamWorkshopUIBrowse.s_instance;
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06002176 RID: 8566 RVA: 0x000AF490 File Offset: 0x000AD690
		// (remove) Token: 0x06002177 RID: 8567 RVA: 0x000AF4C8 File Offset: 0x000AD6C8
		public event Action<WorkshopSortModeEventArgs> OnSortModeChanged;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06002178 RID: 8568 RVA: 0x000AF500 File Offset: 0x000AD700
		// (remove) Token: 0x06002179 RID: 8569 RVA: 0x000AF538 File Offset: 0x000AD738
		public event Action<string> OnSearchButtonClick;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x0600217A RID: 8570 RVA: 0x000AF570 File Offset: 0x000AD770
		// (remove) Token: 0x0600217B RID: 8571 RVA: 0x000AF5A8 File Offset: 0x000AD7A8
		public event Action<int> OnPageChanged;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x0600217C RID: 8572 RVA: 0x000AF5E0 File Offset: 0x000AD7E0
		// (remove) Token: 0x0600217D RID: 8573 RVA: 0x000AF618 File Offset: 0x000AD818
		public event Action<WorkshopItemEventArgs> OnPlayButtonClick;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x0600217E RID: 8574 RVA: 0x000AF650 File Offset: 0x000AD850
		// (remove) Token: 0x0600217F RID: 8575 RVA: 0x000AF688 File Offset: 0x000AD888
		public event Action<WorkshopItemEventArgs> OnVoteUpButtonClick;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06002180 RID: 8576 RVA: 0x000AF6C0 File Offset: 0x000AD8C0
		// (remove) Token: 0x06002181 RID: 8577 RVA: 0x000AF6F8 File Offset: 0x000AD8F8
		public event Action<WorkshopItemEventArgs> OnVoteDownButtonClick;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06002182 RID: 8578 RVA: 0x000AF730 File Offset: 0x000AD930
		// (remove) Token: 0x06002183 RID: 8579 RVA: 0x000AF768 File Offset: 0x000AD968
		public event Action<WorkshopItemEventArgs> OnSubscribeButtonClick;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06002184 RID: 8580 RVA: 0x000AF7A0 File Offset: 0x000AD9A0
		// (remove) Token: 0x06002185 RID: 8581 RVA: 0x000AF7D8 File Offset: 0x000AD9D8
		public event Action<WorkshopItemEventArgs> OnUnsubscribeButtonClick;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06002186 RID: 8582 RVA: 0x000AF810 File Offset: 0x000ADA10
		// (remove) Token: 0x06002187 RID: 8583 RVA: 0x000AF848 File Offset: 0x000ADA48
		public event Action<WorkshopItemEventArgs> OnAddFavoriteButtonClick;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06002188 RID: 8584 RVA: 0x000AF880 File Offset: 0x000ADA80
		// (remove) Token: 0x06002189 RID: 8585 RVA: 0x000AF8B8 File Offset: 0x000ADAB8
		public event Action<WorkshopItemEventArgs> OnRemoveFavoriteButtonClick;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x0600218A RID: 8586 RVA: 0x000AF8F0 File Offset: 0x000ADAF0
		// (remove) Token: 0x0600218B RID: 8587 RVA: 0x000AF928 File Offset: 0x000ADB28
		public event Action<SteamWorkshopItemNode.ItemDataSetEventArgs> OnItemDataSet;

		// Token: 0x0600218C RID: 8588 RVA: 0x000AF95D File Offset: 0x000ADB5D
		public void InvokeOnPlayButtonClick(WorkshopItem p_clickedItem)
		{
			this.InvokeEventHandlerSafely<WorkshopItemEventArgs>(this.OnPlayButtonClick, new WorkshopItemEventArgs(p_clickedItem));
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x000AF971 File Offset: 0x000ADB71
		public void InvokeOnVoteUpButtonClick(WorkshopItem p_clickedItem)
		{
			this.InvokeEventHandlerSafely<WorkshopItemEventArgs>(this.OnVoteUpButtonClick, new WorkshopItemEventArgs(p_clickedItem));
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x000AF985 File Offset: 0x000ADB85
		public void InvokeOnVoteDownButtonClick(WorkshopItem p_clickedItem)
		{
			this.InvokeEventHandlerSafely<WorkshopItemEventArgs>(this.OnVoteDownButtonClick, new WorkshopItemEventArgs(p_clickedItem));
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x000AF999 File Offset: 0x000ADB99
		public void InvokeOnSubscribeButtonClick(WorkshopItem p_clickedItem)
		{
			this.InvokeEventHandlerSafely<WorkshopItemEventArgs>(this.OnSubscribeButtonClick, new WorkshopItemEventArgs(p_clickedItem));
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x000AF9AD File Offset: 0x000ADBAD
		public void InvokeOnUnsubscribeButtonClick(WorkshopItem p_clickedItem)
		{
			this.InvokeEventHandlerSafely<WorkshopItemEventArgs>(this.OnUnsubscribeButtonClick, new WorkshopItemEventArgs(p_clickedItem));
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x000AF9C1 File Offset: 0x000ADBC1
		public void InvokeOnAddFavoriteButtonClick(WorkshopItem p_clickedItem)
		{
			this.InvokeEventHandlerSafely<WorkshopItemEventArgs>(this.OnAddFavoriteButtonClick, new WorkshopItemEventArgs(p_clickedItem));
		}

		// Token: 0x06002192 RID: 8594 RVA: 0x000AF9D5 File Offset: 0x000ADBD5
		public void InvokeOnRemoveFavoriteButtonClick(WorkshopItem p_clickedItem)
		{
			this.InvokeEventHandlerSafely<WorkshopItemEventArgs>(this.OnRemoveFavoriteButtonClick, new WorkshopItemEventArgs(p_clickedItem));
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x000AF9E9 File Offset: 0x000ADBE9
		public void InvokeOnItemDataSet(WorkshopItem p_itemData, SteamWorkshopItemNode p_itemUI)
		{
			this.InvokeEventHandlerSafely<SteamWorkshopItemNode.ItemDataSetEventArgs>(this.OnItemDataSet, new SteamWorkshopItemNode.ItemDataSetEventArgs
			{
				ItemData = p_itemData,
				ItemUI = p_itemUI
			});
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x000AFA0A File Offset: 0x000ADC0A
		public void PulledPublishedItems()
		{
			this.SORTING.DROPDOWN.Select(5);
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x000AFA20 File Offset: 0x000ADC20
		public void SetItems(WorkshopItemList p_itemList)
		{
			if (this.ITEM_BROWSER != null)
			{
				this.m_uiNodeToSteamItem.Clear();
				this.ITEM_BROWSER.Clear();
				this.ITEM_BROWSER.BuildTree(this.ConvertItemsToNodes(p_itemList.Items.ToArray()));
			}
			else
			{
				Debug.LogError("SteamWorkshopUIBrowse: SetItems: ITEM_BROWSER is not set in inspector!");
			}
			if (this.PAGE_SELCTOR != null)
			{
				this.PAGE_SELCTOR.OnPageSelected -= this.SetPage;
				this.PAGE_SELCTOR.SetPageCount((int)p_itemList.PagesItems);
				this.PAGE_SELCTOR.SelectPage((int)p_itemList.Page);
				this.PAGE_SELCTOR.OnPageSelected += this.SetPage;
			}
			else
			{
				Debug.LogError("SteamWorkshopUIBrowse: SetItems: PAGE_SELCTOR is not set in inspector!");
			}
			if (this.m_improveNavigationFocus && this.ITEM_BROWSER != null && this.ITEM_BROWSER.transform.childCount > 0 && this.ITEM_BROWSER.transform.GetChild(0).GetComponent<SteamWorkshopItemNode>() != null)
			{
				this.ITEM_BROWSER.transform.GetChild(0).GetComponent<SteamWorkshopItemNode>().Select();
			}
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x000AFB48 File Offset: 0x000ADD48
		public void LoadItems(int p_page)
		{
			if (!this.initialized)
			{
				return;
			}
			uMyGUI_PopupManager.Instance.ShowPopup("loading");
			SteamMainBase<SteamWorkshopMain>.Instance.GetItemList((uint)p_page, delegate(WorkshopItemListEventArgs p_itemListArgs)
			{
				uMyGUI_PopupManager.Instance.HidePopup("loading");
				ModManager.checkedForModUpdates = true;
			});
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x000AFB9C File Offset: 0x000ADD9C
		public void Search(string p_searchText)
		{
			bool flag = p_searchText != SteamMainBase<SteamWorkshopMain>.Instance.SearchText;
			bool flag2 = SteamMainBase<SteamWorkshopMain>.Instance.SearchText != null && !string.IsNullOrEmpty(SteamMainBase<SteamWorkshopMain>.Instance.SearchText);
			bool flag3 = p_searchText != null && !string.IsNullOrEmpty(p_searchText.Trim());
			SteamMainBase<SteamWorkshopMain>.Instance.SearchText = p_searchText;
			if (flag && (flag3 || (flag2 && !flag3)))
			{
				this.InvokeEventHandlerSafely<string>(this.OnSearchButtonClick, p_searchText);
				this.LoadItems(1);
			}
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x000AFC1A File Offset: 0x000ADE1A
		protected void SetPage(int p_page)
		{
			this.InvokeEventHandlerSafely<int>(this.OnPageChanged, p_page);
			this.LoadItems(p_page);
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x000AFC30 File Offset: 0x000ADE30
		protected virtual void Start()
		{
			this.InitSorting();
			this.InitSearch();
			this.LoadLocalizedText();
			SteamMainBase<SteamWorkshopMain>.Instance.OnItemListLoaded += this.SetItems;
			SteamMainBase<SteamWorkshopMain>.Instance.OnError += this.ShowErrorMessage;
			Loc.OnLanguageChangedEvent += this.OnLanguageChangedEvent;
			this.initialized = true;
			if (this.m_loadOnStart)
			{
				this.LoadItems(1);
			}
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x000AFCA4 File Offset: 0x000ADEA4
		protected virtual void LateUpdate()
		{
			if (this.m_improveNavigationFocus)
			{
				EventSystem current = EventSystem.current;
				if (current != null && (current.currentSelectedGameObject == null || !current.currentSelectedGameObject.activeInHierarchy))
				{
					if (current.lastSelectedGameObject != null && current.lastSelectedGameObject.activeInHierarchy)
					{
						current.SetSelectedGameObject(current.lastSelectedGameObject);
						return;
					}
					if ((!(this.ITEM_BROWSER != null) || this.ITEM_BROWSER.transform.childCount <= 0 || !(this.ITEM_BROWSER.transform.GetChild(0).GetComponent<SteamWorkshopItemNode>() != null)) && this.searchInputField != null)
					{
						this.searchInputField.Select();
					}
				}
			}
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x000AFD6C File Offset: 0x000ADF6C
		private void OnLanguageChangedEvent()
		{
			this.InitSorting();
			this.LoadLocalizedText();
			Loc.SwapFonts(base.gameObject);
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x000AFD85 File Offset: 0x000ADF85
		private void LoadLocalizedText()
		{
			this.installColumnText.SetText(Loc.T("UI.StartScreen.Mods.Install"));
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x000AFD9C File Offset: 0x000ADF9C
		protected virtual void OnDestroy()
		{
			if (SteamMainBase<SteamWorkshopMain>.IsInstanceSet)
			{
				SteamMainBase<SteamWorkshopMain>.Instance.OnItemListLoaded -= this.SetItems;
				SteamMainBase<SteamWorkshopMain>.Instance.OnError -= this.ShowErrorMessage;
			}
			Loc.OnLanguageChangedEvent -= this.OnLanguageChangedEvent;
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x000AFDF0 File Offset: 0x000ADFF0
		protected virtual void ShowErrorMessage(ErrorEventArgs p_errorArgs)
		{
			uMyGUI_PopupManager.Instance.HidePopup("loading");
			((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText("Steam Error", p_errorArgs.ErrorMessage).ShowButton("ok");
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x000AFE3C File Offset: 0x000AE03C
		protected virtual void SetItems(WorkshopItemListEventArgs p_itemListArgs)
		{
			if (!p_itemListArgs.IsError)
			{
				this.SetItems(p_itemListArgs.ItemList);
				return;
			}
			Debug.LogError("SteamWorkshopUIBrowse: SetItems: Steam Error: " + p_itemListArgs.ErrorMessage);
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x000AFE68 File Offset: 0x000AE068
		protected virtual uMyGUI_TreeBrowser.Node[] ConvertItemsToNodes(WorkshopItem[] p_items)
		{
			uMyGUI_TreeBrowser.Node[] array = new uMyGUI_TreeBrowser.Node[p_items.Length];
			for (int i = 0; i < p_items.Length; i++)
			{
				if (p_items[i] != null)
				{
					uMyGUI_TreeBrowser.Node node = new uMyGUI_TreeBrowser.Node(new SteamWorkshopItemNode.SendMessageInitData
					{
						Item = p_items[i]
					}, null);
					array[i] = node;
					this.m_uiNodeToSteamItem.Add(node, p_items[i]);
				}
				else
				{
					Debug.LogError("SteamWorkshopUIBrowse: ConvertItemsToNodes: item at index '" + i.ToString() + "' is null!");
				}
			}
			return array;
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x000AFED8 File Offset: 0x000AE0D8
		protected virtual void InitSorting()
		{
			if (this.SORTING != null && this.SORTING.DROPDOWN != null)
			{
				string[] array = new string[this.SORTING.OPTIONS.Length];
				for (int i = 0; i < array.Length; i++)
				{
					if (this.SORTING.OPTIONS[i] != null)
					{
						array[i] = Loc.T(this.SORTING.OPTIONS[i].DISPLAY_TEXT);
					}
					else
					{
						array[i] = "NULL";
					}
				}
				this.SORTING.DROPDOWN.Entries = array;
				this.SORTING.DROPDOWN.Select(Mathf.Clamp(this.SORTING.DEFAULT_SORT_MODE, 0, array.Length - 1));
				this.SORTING.DROPDOWN.OnSelected += delegate(int p_selectedSortIndex)
				{
					if (p_selectedSortIndex >= 0 && p_selectedSortIndex < this.SORTING.OPTIONS.Length)
					{
						WorkshopSortMode mode = this.SORTING.OPTIONS[p_selectedSortIndex].MODE;
						bool flag = SteamMainBase<SteamWorkshopMain>.Instance.Sorting != mode;
						SteamMainBase<SteamWorkshopMain>.Instance.Sorting = mode;
						if (flag)
						{
							this.InvokeEventHandlerSafely<WorkshopSortModeEventArgs>(this.OnSortModeChanged, new WorkshopSortModeEventArgs(mode));
							this.LoadItems(1);
						}
					}
				};
				if (this.SORTING.DEFAULT_SORT_MODE >= 0 && this.SORTING.DEFAULT_SORT_MODE < this.SORTING.OPTIONS.Length)
				{
					SteamMainBase<SteamWorkshopMain>.Instance.Sorting = this.SORTING.OPTIONS[this.SORTING.DEFAULT_SORT_MODE].MODE;
					return;
				}
			}
			else
			{
				Debug.LogError("SteamWorkshopUIBrowse: SORTING.DROPDOWN is not set in inspector!");
			}
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x000B0008 File Offset: 0x000AE208
		protected virtual void InitSearch()
		{
			if (!(this.searchInputField != null))
			{
				Debug.LogError("SteamWorkshopUIBrowse: SEARCH_INPUT is not set in inspector!");
				return;
			}
			this.searchInputField.onEndEdit.AddListener(new UnityAction<string>(this.Search));
			if (this.SEARCH_BUTTON != null)
			{
				this.SEARCH_BUTTON.onClick.AddListener(delegate
				{
					if (this.searchInputField != null)
					{
						this.Search(this.searchInputField.text);
					}
				});
				return;
			}
			Debug.LogError("SteamWorkshopUIBrowse: SEARCH_BUTTON is not set in inspector!");
		}

		// Token: 0x060021A3 RID: 8611 RVA: 0x000B0080 File Offset: 0x000AE280
		protected virtual void InvokeEventHandlerSafely<T>(Action<T> p_handler, T p_data)
		{
			try
			{
				if (p_handler != null)
				{
					p_handler(p_data);
				}
			}
			catch (Exception ex)
			{
				string[] array = new string[6];
				array[0] = "SteamWorkshopUIBrowse: your event handler (";
				int num = 1;
				object target = p_handler.Target;
				array[num] = ((target != null) ? target.ToString() : null);
				array[2] = " - System.Action<";
				int num2 = 3;
				Type typeFromHandle = typeof(T);
				array[num2] = ((typeFromHandle != null) ? typeFromHandle.ToString() : null);
				array[4] = ">) has thrown an excepotion!\n";
				int num3 = 5;
				Exception ex2 = ex;
				array[num3] = ((ex2 != null) ? ex2.ToString() : null);
				Debug.LogError(string.Concat(array));
			}
		}

		// Token: 0x0400195A RID: 6490
		protected static SteamWorkshopUIBrowse s_instance;

		// Token: 0x04001966 RID: 6502
		[SerializeField]
		protected uMyGUI_TreeBrowser ITEM_BROWSER;

		// Token: 0x04001967 RID: 6503
		[SerializeField]
		protected uMyGUI_PageBox PAGE_SELCTOR;

		// Token: 0x04001968 RID: 6504
		[SerializeField]
		protected SteamWorkshopUIBrowse.SortingConfig SORTING;

		// Token: 0x04001969 RID: 6505
		[SerializeField]
		protected TMP_InputField searchInputField;

		// Token: 0x0400196A RID: 6506
		[SerializeField]
		protected Button SEARCH_BUTTON;

		// Token: 0x0400196B RID: 6507
		[SerializeField]
		protected TMP_Text installColumnText;

		// Token: 0x0400196C RID: 6508
		[SerializeField]
		[Tooltip("If true, then the first page will be loaded on MonoBehaviour.OnStart")]
		protected bool m_loadOnStart = true;

		// Token: 0x0400196D RID: 6509
		[SerializeField]
		protected bool m_improveNavigationFocus = true;

		// Token: 0x0400196E RID: 6510
		protected Dictionary<uMyGUI_TreeBrowser.Node, WorkshopItem> m_uiNodeToSteamItem = new Dictionary<uMyGUI_TreeBrowser.Node, WorkshopItem>();

		// Token: 0x0400196F RID: 6511
		private bool initialized;

		// Token: 0x02000C9E RID: 3230
		[Serializable]
		public class SortingConfig
		{
			// Token: 0x04004E90 RID: 20112
			[SerializeField]
			public uMyGUI_Dropdown DROPDOWN;

			// Token: 0x04004E91 RID: 20113
			[SerializeField]
			public int DEFAULT_SORT_MODE;

			// Token: 0x04004E92 RID: 20114
			[SerializeField]
			public SteamWorkshopUIBrowse.SortingConfig.Option[] OPTIONS = new SteamWorkshopUIBrowse.SortingConfig.Option[0];

			// Token: 0x020013BC RID: 5052
			[Serializable]
			public class Option
			{
				// Token: 0x040071CF RID: 29135
				[SerializeField]
				public WorkshopSortMode MODE = new WorkshopSortMode();

				// Token: 0x040071D0 RID: 29136
				[SerializeField]
				public string DISPLAY_TEXT = "Votes";
			}
		}
	}
}
