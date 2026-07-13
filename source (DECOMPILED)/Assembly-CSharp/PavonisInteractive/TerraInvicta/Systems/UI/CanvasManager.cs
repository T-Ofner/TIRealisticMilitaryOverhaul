using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.UI
{
	// Token: 0x020009B4 RID: 2484
	public class CanvasManager : ManagerSystem
	{
		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06005D69 RID: 23913 RVA: 0x002BF445 File Offset: 0x002BD645
		// (set) Token: 0x06005D6A RID: 23914 RVA: 0x002BF44D File Offset: 0x002BD64D
		public bool initted { get; private set; }

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06005D6B RID: 23915 RVA: 0x002BF456 File Offset: 0x002BD656
		public IInfoScreen ActiveInfoScreen
		{
			get
			{
				return this.activeInfoScreen;
			}
		}

		// Token: 0x06005D6C RID: 23916 RVA: 0x002BF460 File Offset: 0x002BD660
		public void Initialize()
		{
			this.canvasGOs.Clear();
			this.canvases.Clear();
			this.canvasesByType.Clear();
			this.infoScreens.Clear();
			this.disableInfoPanelOrders.Clear();
			this.disableAssetPanelOrders.Clear();
			this.activeAssetPanel = AssetPanel.None;
			this.activeInfoPanel = InfoPanel.None;
			Log.Time("<color=#00cc00>LoadTime:</color> LoadAllCanvases", delegate
			{
				foreach (Camera camera in Camera.allCameras)
				{
					if (camera.gameObject.name == "UICamera")
					{
						this.UICamera = camera;
						break;
					}
				}
				string[] array = (GameControl.control.skirmishMode ? TemplateManager.global.skirmishCanvasesToLoad : TemplateManager.global.canvasesToLoad);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i];
					GameObject gameObject = GameControl.assetLoader.InstantiatePrefab("ui/" + text);
					if (gameObject == null)
					{
						throw new Exception("No Canvas " + text);
					}
					ICanvas canvas = gameObject.GetComponent<ICanvas>();
					if (canvas == null)
					{
						Log.Warn("No ICanvas found on " + text, Array.Empty<object>());
					}
					else
					{
						Log.Time("<color=#00cc00>LoadTime:</color> Init Canvas " + text, delegate
						{
							canvas.Initialize();
						}, true, true);
						if (canvas.Canvas == null)
						{
							Log.Debug("No Canvas component on " + text, Array.Empty<object>());
						}
						else
						{
							canvas.Canvas.gameObject.SetActive(false);
							canvas.Canvas.gameObject.SetActive(true);
							if (canvas is ResearchScreenController)
							{
								canvas.HideNoCache();
							}
							else
							{
								canvas.Hide();
							}
							canvas.Canvas.worldCamera = this.UICamera;
							gameObject.name = text;
							this.canvasGOs[gameObject.name] = gameObject;
							this.canvases[gameObject.name] = canvas;
							this.canvasesByType[canvas.GetType()] = canvas;
							if (canvas is OptionsScreenController)
							{
								this.OptionsScreen = canvas;
							}
							else if (canvas is CodexController)
							{
								this.Codex = canvas;
							}
							else if (canvas is IInfoScreen)
							{
								this.infoScreens.Add(canvas.GetType(), (IInfoScreen)canvas);
							}
							else if (canvas is GeneralControlsController)
							{
								this.StrategyHud = (IHud)canvas;
							}
							else if (canvas is SpaceCombatCanvasController)
							{
								this.CombatHud = (IHud)canvas;
							}
							else if (canvas is NationInfoController)
							{
								this.NationInfo = canvas;
							}
							else if (canvas is NotificationScreenController)
							{
								this.Notifications = canvas;
							}
							else if (canvas is CouncilorMissionCanvasController)
							{
								this.CouncilorMissionController = canvas;
							}
							else if (canvas is OperationCanvasController)
							{
								this.OperationCanvasController = canvas;
							}
							else if (canvas is SpaceObjectDetailController)
							{
								this.SpaceObjectDetail = canvas;
							}
							else if (canvas is ArmyDetailController)
							{
								this.ArmyDetail = canvas;
							}
							else if (canvas is PrecombatController)
							{
								this.PrecombatControllerCanvas = canvas;
							}
						}
					}
				}
				GameControl.eventManager.AddListener<InfoPanelOpened>(new EventManager.EventDelegate<InfoPanelOpened>(this.OnInfoPanelOpened), null, null, true, false);
				GameControl.eventManager.AddListener<MyAssetPanelOpened>(new EventManager.EventDelegate<MyAssetPanelOpened>(this.OnAssetPanelOpened), null, null, true, false);
				IHud strategyHud = this.StrategyHud;
				if (strategyHud != null)
				{
					strategyHud.Show();
				}
				ICanvas notifications = this.Notifications;
				if (notifications == null)
				{
					return;
				}
				notifications.Show();
			}, true, true);
		}

		// Token: 0x06005D6D RID: 23917 RVA: 0x002BF4D8 File Offset: 0x002BD6D8
		protected override void OnUpdate()
		{
			foreach (ICanvas canvas in this.canvases.Values)
			{
				if (canvas.Canvas.enabled)
				{
					canvas.Refresh();
				}
			}
		}

		// Token: 0x06005D6E RID: 23918 RVA: 0x002BF53C File Offset: 0x002BD73C
		public void RefreshUIScaling()
		{
			foreach (ICanvas canvas in this.canvases.Values)
			{
				canvas.RefreshScaling();
			}
		}

		// Token: 0x06005D6F RID: 23919 RVA: 0x002BF594 File Offset: 0x002BD794
		public void RefreshUltraWideScaling()
		{
			foreach (ICanvas canvas in this.canvases.Values)
			{
				canvas.SetUltraWideScaling();
			}
		}

		// Token: 0x06005D70 RID: 23920 RVA: 0x002BF5EC File Offset: 0x002BD7EC
		public T Canvas<T>() where T : ICanvas
		{
			return (T)((object)this.canvasesByType[typeof(T)]);
		}

		// Token: 0x06005D71 RID: 23921 RVA: 0x002BF608 File Offset: 0x002BD808
		public void HideStrategyLayerUIs()
		{
			this.CloseActiveInfoScreen();
			this.SetActiveAssetPanel(AssetPanel.None, 0f);
			this.SetActiveInfoPanel(InfoPanel.None, 0f);
			IHud strategyHud = this.StrategyHud;
			if (strategyHud != null)
			{
				strategyHud.Hide();
			}
			ICanvas spaceObjectDetail = this.SpaceObjectDetail;
			if (spaceObjectDetail != null)
			{
				spaceObjectDetail.Hide();
			}
			ICanvas armyDetail = this.ArmyDetail;
			if (armyDetail != null)
			{
				armyDetail.Hide();
			}
			ICanvas councilorMissionController = this.CouncilorMissionController;
			if (councilorMissionController != null)
			{
				councilorMissionController.Hide();
			}
			ICanvas operationCanvasController = this.OperationCanvasController;
			if (operationCanvasController != null)
			{
				operationCanvasController.Hide();
			}
			ICanvas notifications = this.Notifications;
			if (notifications != null)
			{
				notifications.Hide();
			}
			ICanvas nationInfo = this.NationInfo;
			if (nationInfo != null)
			{
				nationInfo.Hide();
			}
			GeneralControlsController.SetUISelectedAssetState(null);
			GeneralControlsController.SetUIOtherSelectedState(null);
		}

		// Token: 0x06005D72 RID: 23922 RVA: 0x002BF6B8 File Offset: 0x002BD8B8
		public void RestoreStrategyLayerUIs()
		{
			IHud strategyHud = this.StrategyHud;
			if (strategyHud != null)
			{
				strategyHud.Show();
			}
			ICanvas notifications = this.Notifications;
			if (notifications != null)
			{
				notifications.Show();
			}
			if (TIMissionPhaseState.InMissionPhase())
			{
				ICanvas councilorMissionController = this.CouncilorMissionController;
				if (councilorMissionController != null)
				{
					councilorMissionController.Show();
				}
				GameControl.eventManager.TriggerEvent(new MissionPhaseRestart(), null, Array.Empty<object>());
			}
			ICanvas operationCanvasController = this.OperationCanvasController;
			if (operationCanvasController == null)
			{
				return;
			}
			operationCanvasController.Show();
		}

		// Token: 0x06005D73 RID: 23923 RVA: 0x002BF724 File Offset: 0x002BD924
		public void ResetActivePlayerDuringRunTime()
		{
			foreach (ICanvas canvas in this.canvases.Values)
			{
				(canvas as CanvasControllerBase).SetActivePlayer(false);
			}
		}

		// Token: 0x06005D74 RID: 23924 RVA: 0x002BF780 File Offset: 0x002BD980
		public bool IsShowingInfoScreen()
		{
			return this.activeInfoScreen != null;
		}

		// Token: 0x06005D75 RID: 23925 RVA: 0x002BF78B File Offset: 0x002BD98B
		public bool IsShowingInfoScreen<T>() where T : IInfoScreen
		{
			return this.activeInfoScreen != null && this.activeInfoScreen.GetType() == typeof(T);
		}

		// Token: 0x06005D76 RID: 23926 RVA: 0x002BF7B4 File Offset: 0x002BD9B4
		public void ToggleInfoScreen<T>() where T : IInfoScreen
		{
			bool flag = !this.IsShowingInfoScreen<T>();
			if (this.activeInfoScreen != null)
			{
				this.activeInfoScreen.CloseInfoScreen(flag);
				this.activeInfoScreen = null;
			}
			if (flag)
			{
				this.ShowInfoScreen<T>();
			}
		}

		// Token: 0x06005D77 RID: 23927 RVA: 0x002BF7F0 File Offset: 0x002BD9F0
		public IInfoScreen ShowInfoScreen<T>() where T : IInfoScreen
		{
			if (this.IsShowingInfoScreen<T>())
			{
				return this.infoScreens[typeof(T)];
			}
			IInfoScreen infoScreen = this.activeInfoScreen;
			if (infoScreen != null)
			{
				infoScreen.CloseInfoScreen(false);
			}
			this.activeInfoScreen = this.infoScreens[typeof(T)];
			this.activeInfoScreen.Show();
			GameControl.eventManager.TriggerEvent(new InfoScreenOpened(), null, Array.Empty<object>());
			return this.activeInfoScreen;
		}

		// Token: 0x06005D78 RID: 23928 RVA: 0x002BF86E File Offset: 0x002BDA6E
		public T GetInfoScreen<T>() where T : class, IInfoScreen
		{
			return this.infoScreens[typeof(T)] as T;
		}

		// Token: 0x06005D79 RID: 23929 RVA: 0x002BF890 File Offset: 0x002BDA90
		public void HideInfoScreen<T>(bool toggle = false) where T : IInfoScreen
		{
			if (this.activeInfoScreen == null)
			{
				if (this.infoScreens.ContainsKey(typeof(T)))
				{
					this.infoScreens[typeof(T)].Hide();
				}
				return;
			}
			if (this.activeInfoScreen is T)
			{
				this.activeInfoScreen.Hide();
				this.activeInfoScreen = null;
				if (!toggle)
				{
					GameControl.eventManager.TriggerEvent(new InfoScreenClosed(), null, Array.Empty<object>());
				}
			}
		}

		// Token: 0x06005D7A RID: 23930 RVA: 0x002BF90E File Offset: 0x002BDB0E
		public void OnInfoPanelOpened(InfoPanelOpened e)
		{
			if (this.activeInfoScreen != null)
			{
				this.activeInfoScreen.CloseInfoScreen(false);
			}
		}

		// Token: 0x06005D7B RID: 23931 RVA: 0x002BF924 File Offset: 0x002BDB24
		public void OnAssetPanelOpened(MyAssetPanelOpened e)
		{
			if (this.activeInfoScreen != null)
			{
				this.activeInfoScreen.CloseInfoScreen(false);
			}
		}

		// Token: 0x06005D7C RID: 23932 RVA: 0x002BF93A File Offset: 0x002BDB3A
		public void CloseActiveInfoScreen()
		{
			if (this.activeInfoScreen != null)
			{
				this.activeInfoScreen.CloseInfoScreen(false);
			}
		}

		// Token: 0x06005D7D RID: 23933 RVA: 0x002BF950 File Offset: 0x002BDB50
		public void ClearCanvas(ICanvas canvas)
		{
			GameObject gameObject = canvas.GameObject;
			this.canvasGOs.Remove(gameObject.name);
			this.canvases.Remove(gameObject.name);
			this.canvasesByType.Remove(canvas.GetType());
			if (canvas is OptionsScreenController)
			{
				this.OptionsScreen = null;
				return;
			}
			if (canvas is IInfoScreen)
			{
				this.infoScreens.Remove(canvas.GetType());
				return;
			}
			if (canvas is GeneralControlsController)
			{
				this.StrategyHud = null;
				return;
			}
			if (canvas is SpaceCombatCanvasController)
			{
				this.CombatHud = null;
				return;
			}
			if (canvas is NationInfoController)
			{
				this.NationInfo = null;
				return;
			}
			if (canvas is NotificationScreenController)
			{
				this.Notifications = null;
				return;
			}
			if (canvas is CouncilorMissionCanvasController)
			{
				this.CouncilorMissionController = null;
				return;
			}
			if (canvas is OperationCanvasController)
			{
				this.OperationCanvasController = null;
				return;
			}
			if (canvas is SpaceObjectDetailController)
			{
				this.SpaceObjectDetail = null;
				return;
			}
			if (canvas is ArmyDetailController)
			{
				this.ArmyDetail = null;
				return;
			}
			if (canvas is PrecombatController)
			{
				this.PrecombatControllerCanvas = null;
			}
		}

		// Token: 0x06005D7E RID: 23934 RVA: 0x002BFA54 File Offset: 0x002BDC54
		public void RegisterInfoPanelDisableOrder(InfoPanel infoPanel, Action disableOrder)
		{
			if (!this.disableInfoPanelOrders.ContainsKey(infoPanel))
			{
				this.disableInfoPanelOrders.Add(infoPanel, new List<Action>());
			}
			this.disableInfoPanelOrders[infoPanel].Add(disableOrder);
		}

		// Token: 0x06005D7F RID: 23935 RVA: 0x002BFA87 File Offset: 0x002BDC87
		public void RegisterAssetPanelDisableOrder(AssetPanel assetPanel, Action disableOrder)
		{
			if (!this.disableAssetPanelOrders.ContainsKey(assetPanel))
			{
				this.disableAssetPanelOrders.Add(assetPanel, new List<Action>());
			}
			this.disableAssetPanelOrders[assetPanel].Add(disableOrder);
		}

		// Token: 0x06005D80 RID: 23936 RVA: 0x002BFABC File Offset: 0x002BDCBC
		public void SetActiveInfoPanel(InfoPanel infoPanel, float panelHeight = 0f)
		{
			InfoPanel infoPanel2 = this.activeInfoPanel;
			this.activeInfoPanel = infoPanel;
			if (this.activeInfoPanel != infoPanel2)
			{
				if (this.disableInfoPanelOrders.ContainsKey(infoPanel2))
				{
					foreach (Action action in this.disableInfoPanelOrders[infoPanel2])
					{
						action();
					}
				}
				if (this.activeInfoPanel == InfoPanel.None)
				{
					GeneralControlsController.SetUIOtherSelectedState(null);
					GameControl.eventManager.TriggerEvent(new InfoWindowEntirelyClosed(), null, Array.Empty<object>());
				}
				else
				{
					GameControl.eventManager.TriggerEvent(new InfoPanelOpened(infoPanel, panelHeight), null, Array.Empty<object>());
				}
				if (infoPanel2 != InfoPanel.None)
				{
					GameControl.eventManager.TriggerEvent(new InfoPanelClosed(infoPanel2), null, Array.Empty<object>());
				}
			}
		}

		// Token: 0x06005D81 RID: 23937 RVA: 0x002BFB90 File Offset: 0x002BDD90
		public void ActiveInfoPanelResized(float floatPanelHeight)
		{
			GameControl.eventManager.TriggerEvent(new MyActiveInfoPanelResized(floatPanelHeight), null, Array.Empty<object>());
		}

		// Token: 0x06005D82 RID: 23938 RVA: 0x002BFBA8 File Offset: 0x002BDDA8
		public InfoPanel GetActiveInfoPanel()
		{
			return this.activeInfoPanel;
		}

		// Token: 0x06005D83 RID: 23939 RVA: 0x002BFBB0 File Offset: 0x002BDDB0
		public void SetActiveAssetPanel(AssetPanel assetPanel, float panelHeight)
		{
			AssetPanel assetPanel2 = this.activeAssetPanel;
			this.activeAssetPanel = assetPanel;
			if (this.activeAssetPanel != assetPanel2)
			{
				if (this.disableAssetPanelOrders.ContainsKey(assetPanel2))
				{
					foreach (Action action in this.disableAssetPanelOrders[assetPanel2])
					{
						action();
					}
				}
				if (this.activeAssetPanel == AssetPanel.None)
				{
					GeneralControlsController.SetUISelectedAssetState(null);
					GameControl.eventManager.TriggerEvent(new MyAssetPanelEntirelyClosed(), null, Array.Empty<object>());
				}
				else
				{
					GameControl.eventManager.TriggerEvent(new MyAssetPanelOpened(assetPanel, panelHeight), null, Array.Empty<object>());
					this.ActiveAssetPanelResized(panelHeight);
				}
				if (assetPanel2 != AssetPanel.None)
				{
					GameControl.eventManager.TriggerEvent(new MyAssetPanelClosed(assetPanel2), null, Array.Empty<object>());
				}
			}
		}

		// Token: 0x06005D84 RID: 23940 RVA: 0x002BFC8C File Offset: 0x002BDE8C
		public void ActiveAssetPanelResized(float floatPanelHeight)
		{
			GameControl.eventManager.TriggerEvent(new MyActiveAssetPanelResized(floatPanelHeight), null, Array.Empty<object>());
		}

		// Token: 0x06005D85 RID: 23941 RVA: 0x002BFCA4 File Offset: 0x002BDEA4
		public AssetPanel GetActiveAssetPanel()
		{
			return this.activeAssetPanel;
		}

		// Token: 0x06005D86 RID: 23942 RVA: 0x002BFCAC File Offset: 0x002BDEAC
		public void HideAll()
		{
			foreach (ICanvas canvas in this.canvases.Values)
			{
				if (canvas.Visible())
				{
					canvas.Hide();
				}
			}
		}

		// Token: 0x06005D87 RID: 23943 RVA: 0x002BFD0C File Offset: 0x002BDF0C
		public void Show(GameObject canvasObject)
		{
			this.canvases[canvasObject.name].Canvas.enabled = true;
		}

		// Token: 0x06005D88 RID: 23944 RVA: 0x002BFD2A File Offset: 0x002BDF2A
		public void Hide(string name)
		{
			this.canvases[name].Canvas.enabled = false;
		}

		// Token: 0x06005D89 RID: 23945 RVA: 0x002BFD43 File Offset: 0x002BDF43
		public bool IsVisible(string name)
		{
			return this.canvases[name].Canvas.enabled;
		}

		// Token: 0x04004287 RID: 17031
		private Camera UICamera;

		// Token: 0x04004289 RID: 17033
		public ICanvas OptionsScreen;

		// Token: 0x0400428A RID: 17034
		public ICanvas NationInfo;

		// Token: 0x0400428B RID: 17035
		public ICanvas Notifications;

		// Token: 0x0400428C RID: 17036
		public ICanvas Codex;

		// Token: 0x0400428D RID: 17037
		public ICanvas SpaceObjectDetail;

		// Token: 0x0400428E RID: 17038
		public IHud StrategyHud;

		// Token: 0x0400428F RID: 17039
		public IHud CombatHud;

		// Token: 0x04004290 RID: 17040
		public ICanvas CouncilorMissionController;

		// Token: 0x04004291 RID: 17041
		public ICanvas OperationCanvasController;

		// Token: 0x04004292 RID: 17042
		public ICanvas ArmyDetail;

		// Token: 0x04004293 RID: 17043
		public ICanvas PrecombatControllerCanvas;

		// Token: 0x04004294 RID: 17044
		private readonly Dictionary<string, GameObject> canvasGOs = new Dictionary<string, GameObject>();

		// Token: 0x04004295 RID: 17045
		private readonly Dictionary<string, ICanvas> canvases = new Dictionary<string, ICanvas>();

		// Token: 0x04004296 RID: 17046
		private readonly Dictionary<Type, ICanvas> canvasesByType = new Dictionary<Type, ICanvas>();

		// Token: 0x04004297 RID: 17047
		private readonly Dictionary<Type, IInfoScreen> infoScreens = new Dictionary<Type, IInfoScreen>();

		// Token: 0x04004298 RID: 17048
		private IInfoScreen activeInfoScreen;

		// Token: 0x04004299 RID: 17049
		private AssetPanel activeAssetPanel;

		// Token: 0x0400429A RID: 17050
		private InfoPanel activeInfoPanel;

		// Token: 0x0400429B RID: 17051
		public Dictionary<InfoPanel, List<Action>> disableInfoPanelOrders = new Dictionary<InfoPanel, List<Action>>();

		// Token: 0x0400429C RID: 17052
		public Dictionary<AssetPanel, List<Action>> disableAssetPanelOrders = new Dictionary<AssetPanel, List<Action>>();
	}
}
