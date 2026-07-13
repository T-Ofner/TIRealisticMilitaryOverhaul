using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008AD RID: 2221
	public class TargetSelectionTool : MonoBehaviour
	{
		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06005482 RID: 21634 RVA: 0x0026582F File Offset: 0x00263A2F
		// (set) Token: 0x06005483 RID: 21635 RVA: 0x00265838 File Offset: 0x00263A38
		public IEnumerable<TIGameState> Targets
		{
			get
			{
				return this.targets;
			}
			set
			{
				if (this.targets.Count<TIGameState>() == value.Count<TIGameState>() && this.targets.All<TIGameState>((TIGameState x) => value.Contains(x)))
				{
					return;
				}
				this.targets = value;
				this.UpdateListUI();
			}
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06005484 RID: 21636 RVA: 0x00265896 File Offset: 0x00263A96
		// (set) Token: 0x06005485 RID: 21637 RVA: 0x002658A0 File Offset: 0x00263AA0
		public TIGameState Filter
		{
			get
			{
				return this.filter;
			}
			set
			{
				if (this.filter == value)
				{
					return;
				}
				this.filter = value;
				if (this.onFilterSelected != null)
				{
					this.onFilterSelected(this.filter);
				}
				if (this.onTargetSelected != null && this.newTargetOnFilterChange && this.FilteredTargets.Count<TIGameState>() > 0)
				{
					this.onTargetSelected(this.GetArbitraryTarget());
				}
				this.UpdateListUI();
			}
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06005486 RID: 21638 RVA: 0x00265911 File Offset: 0x00263B11
		// (set) Token: 0x06005487 RID: 21639 RVA: 0x00265919 File Offset: 0x00263B19
		public IOperation Operation { get; set; }

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06005488 RID: 21640 RVA: 0x00265922 File Offset: 0x00263B22
		public bool IsInOrbitSelectionMode
		{
			get
			{
				return this.Targets.Any<TIGameState>((TIGameState x) => x is TIOrbitState);
			}
		}

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06005489 RID: 21641 RVA: 0x0026594E File Offset: 0x00263B4E
		public bool IsinHabSiteSelectionMode
		{
			get
			{
				return this.Targets.Any<TIGameState>((TIGameState x) => x is TIHabSiteState);
			}
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x0600548A RID: 21642 RVA: 0x0026597A File Offset: 0x00263B7A
		public bool IsInNavigatorMode
		{
			get
			{
				return this.navigatorListObject.activeSelf;
			}
		}

		// Token: 0x0600548B RID: 21643 RVA: 0x00265987 File Offset: 0x00263B87
		private void Awake()
		{
			this.InitializeNavigator();
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x0600548C RID: 21644 RVA: 0x00265990 File Offset: 0x00263B90
		public IEnumerable<TIGameState> FilteredTargets
		{
			get
			{
				if (this.Filter == null)
				{
					return this.Targets;
				}
				IEnumerable<TIGameState> enumerable = this.Targets;
				if (this.Filter.isNaturalSpaceObjectState)
				{
					if (this.IsInNavigatorMode)
					{
						enumerable = enumerable.Where<TIGameState>(delegate(TIGameState x)
						{
							if (!TIGameState.Valid(x) || !(x.ref_naturalSpaceObject == this.Filter))
							{
								TISpaceFleetState tispaceFleetState = x as TISpaceFleetState;
								return tispaceFleetState != null && TIGameState.Valid(x) && tispaceFleetState.transferAssigned && tispaceFleetState.GetSphereOfInfluence(true) == this.Filter;
							}
							return true;
						});
					}
					else
					{
						enumerable = enumerable.Where<TIGameState>((TIGameState x) => x.ref_naturalSpaceObject == this.Filter);
					}
				}
				return enumerable;
			}
		}

		// Token: 0x0600548D RID: 21645 RVA: 0x002659F8 File Offset: 0x00263BF8
		public void UpdateListUI()
		{
			if (!base.gameObject.activeSelf || this.Filter == null)
			{
				return;
			}
			if (this.Operation != null)
			{
				OperationTargetingUIType operationTargetingUIType = this.Operation.GetOperationTargeting().UIType();
				if (operationTargetingUIType == OperationTargetingUIType.Transfer)
				{
					this.navigatorListObject.SetActive(true);
				}
				else if (operationTargetingUIType == OperationTargetingUIType.TwoStage)
				{
					this.navigatorListObject.SetActive(false);
				}
			}
			List<TIGameState> list = this.FilteredTargets.ToList<TIGameState>();
			if (this.inIntelScreen)
			{
				list.RemoveAll((TIGameState x) => x.ref_spaceAsset != null && !x.ref_spaceAsset.VisibleToFaction(GameControl.control.activePlayer));
			}
			if (this.IsInNavigatorMode)
			{
				TINaturalSpaceObjectState ref_naturalSpaceObject = this.Filter.ref_naturalSpaceObject;
				if (ref_naturalSpaceObject != null)
				{
					list.AddRange(TINaturalSpaceObjectState.GetFilteredSolarSystemGroupObjects(ref_naturalSpaceObject.ref_spaceBody, false));
				}
			}
			this.targetListManager.SetListSize<OperationTargetListItemController>(list.Count, false, false);
			if (list.Count > 0)
			{
				int num = 0;
				using (IEnumerator<object> enumerator = this.targetListManager.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (TargetSelectionTool.<>o__30.<>p__0 == null)
						{
							TargetSelectionTool.<>o__30.<>p__0 = CallSite<Func<CallSite, object, OperationTargetListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OperationTargetListItemController), typeof(TargetSelectionTool)));
						}
						TargetSelectionTool.<>o__30.<>p__0.Target(TargetSelectionTool.<>o__30.<>p__0, enumerator.Current).SetListItem(this.Operation, list[num++], this.inIntelScreen);
					}
				}
				LayoutElement component = this.targetScrollView.transform.GetComponent<LayoutElement>();
				component.minHeight = Mathf.Clamp((float)(num * 25), 25f, 25f + component.flexibleHeight);
				RectTransform component2 = this.targetScrollViewContentObject.GetComponent<RectTransform>();
				component2.sizeDelta = new Vector2(component2.sizeDelta.x, (float)(num * 25));
			}
			this.UpdateLabels();
		}

		// Token: 0x0600548E RID: 21646 RVA: 0x00265BE0 File Offset: 0x00263DE0
		public void Open(IEnumerable<TIGameState> targets, TIGameState filter, IOperation operation = null)
		{
			base.gameObject.SetActive(false);
			this.Targets = targets;
			this.Filter = filter;
			this.Operation = operation;
			base.gameObject.SetActive(true);
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, 257f, base.transform.localPosition.z);
			this.UpdateListUI();
		}

		// Token: 0x0600548F RID: 21647 RVA: 0x00265C55 File Offset: 0x00263E55
		public void Open()
		{
			base.gameObject.SetActive(true);
			this.UpdateListUI();
		}

		// Token: 0x06005490 RID: 21648 RVA: 0x00265C69 File Offset: 0x00263E69
		public void Close()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x06005491 RID: 21649 RVA: 0x00265C77 File Offset: 0x00263E77
		public TIGameState GetArbitraryTarget()
		{
			return this.FilteredTargets.First<TIGameState>();
		}

		// Token: 0x06005492 RID: 21650 RVA: 0x00265C84 File Offset: 0x00263E84
		public void SetTargetsToAllOrbitsAndSpaceAssets()
		{
			this.Targets = (from x in GameStateManager.IterateByClass<TIHabState>(false)
				where x.habType != HabType.Base
				select x).AsEnumerable<TIGameState>().Union<TIGameState>(GameStateManager.IterateByClass<TISpaceFleetState>(false).AsEnumerable<TIGameState>()).Union<TIGameState>(GameStateManager.IterateByClass<TIOrbitState>(false).AsEnumerable<TIGameState>());
		}

		// Token: 0x06005493 RID: 21651 RVA: 0x00265CE6 File Offset: 0x00263EE6
		public void UpdateLabels()
		{
			if (this.GetHeaderString != null)
			{
				this.targetDetailPanelHeader.text = this.GetHeaderString(this);
			}
		}

		// Token: 0x06005494 RID: 21652 RVA: 0x00265D07 File Offset: 0x00263F07
		public void OnElementClicked(TIGameState gameState)
		{
			if (gameState.isNaturalSpaceObjectState)
			{
				this.Filter = gameState;
				return;
			}
			if (this.onTargetSelected != null)
			{
				this.onTargetSelected(gameState);
			}
		}

		// Token: 0x06005495 RID: 21653 RVA: 0x00265D30 File Offset: 0x00263F30
		public void InitializeNavigator()
		{
			if (this.navigatorBodies.Count == 0)
			{
				foreach (string text in TargetSelectionTool.primaryNavigatorBodyTemplateNames)
				{
					TINaturalSpaceObjectState tinaturalSpaceObjectState = GameStateManager.FindByTemplate<TINaturalSpaceObjectState>(text, true);
					if (tinaturalSpaceObjectState != null)
					{
						this.navigatorBodies.Add(tinaturalSpaceObjectState);
					}
				}
				this.navigatorButtonListManager.SetListSize<NavPanelListItemController>(this.navigatorBodies.Count, false, false);
				int num = 0;
				using (IEnumerator<object> enumerator2 = this.navigatorButtonListManager.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (TargetSelectionTool.<>o__43.<>p__0 == null)
						{
							TargetSelectionTool.<>o__43.<>p__0 = CallSite<Func<CallSite, object, NavPanelListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(NavPanelListItemController), typeof(TargetSelectionTool)));
						}
						TargetSelectionTool.<>o__43.<>p__0.Target(TargetSelectionTool.<>o__43.<>p__0, enumerator2.Current).SetListItem(this.navigatorBodies[num++]);
					}
				}
			}
		}

		// Token: 0x06005496 RID: 21654 RVA: 0x00265E4C File Offset: 0x0026404C
		public void OnNavigatorListButtonClicked(TINaturalSpaceObjectState naturalSpaceObject)
		{
			this.Filter = naturalSpaceObject;
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
		}

		// Token: 0x04003AA7 RID: 15015
		public bool inIntelScreen;

		// Token: 0x04003AA8 RID: 15016
		public TMP_Text targetDetailPanelHeader;

		// Token: 0x04003AA9 RID: 15017
		public Button targetDetailCloseButton;

		// Token: 0x04003AAA RID: 15018
		public ListManagerBase targetListManager;

		// Token: 0x04003AAB RID: 15019
		public ScrollRect targetScrollView;

		// Token: 0x04003AAC RID: 15020
		public GameObject targetScrollViewContentObject;

		// Token: 0x04003AAD RID: 15021
		public Image highlightImage;

		// Token: 0x04003AAE RID: 15022
		public bool newTargetOnFilterChange;

		// Token: 0x04003AAF RID: 15023
		private IEnumerable<TIGameState> targets = Enumerable.Empty<TIGameState>();

		// Token: 0x04003AB0 RID: 15024
		private TIGameState filter;

		// Token: 0x04003AB2 RID: 15026
		public Func<TargetSelectionTool, string> GetHeaderString;

		// Token: 0x04003AB3 RID: 15027
		public TargetSelectionTool.OnTargetSelected onTargetSelected;

		// Token: 0x04003AB4 RID: 15028
		public GameObject navigatorListObject;

		// Token: 0x04003AB5 RID: 15029
		public ListManagerBase navigatorButtonListManager;

		// Token: 0x04003AB6 RID: 15030
		private List<TINaturalSpaceObjectState> navigatorBodies = new List<TINaturalSpaceObjectState>();

		// Token: 0x04003AB7 RID: 15031
		public TargetSelectionTool.OnFilterSelected onFilterSelected;

		// Token: 0x04003AB8 RID: 15032
		public static readonly List<string> primaryNavigatorBodyTemplateNames = new List<string>
		{
			"Sol", "Mercury", "Venus", "Earth", "Luna", "433Eros", "Mars", "4Vesta", "Ceres", "10Hygiea",
			"Jupiter", "Saturn", "10199Chariklo", "Uranus", "Neptune", "Pluto"
		};

		// Token: 0x02001163 RID: 4451
		// (Invoke) Token: 0x060086C2 RID: 34498
		public delegate void OnTargetSelected(TIGameState gameState);

		// Token: 0x02001164 RID: 4452
		// (Invoke) Token: 0x060086C6 RID: 34502
		public delegate void OnFilterSelected(TIGameState gameState);
	}
}
