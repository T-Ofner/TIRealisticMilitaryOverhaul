using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009F4 RID: 2548
	public class SpaceCombatCameraController : MonoBehaviour
	{
		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060061B1 RID: 25009 RVA: 0x002D4B70 File Offset: 0x002D2D70
		// (remove) Token: 0x060061B2 RID: 25010 RVA: 0x002D4BA8 File Offset: 0x002D2DA8
		public event SpaceCombatCameraController.CameraMovement OnCameraMovementFinished;

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x060061B3 RID: 25011 RVA: 0x002D4BDD File Offset: 0x002D2DDD
		private float maxZoom
		{
			get
			{
				return TemplateManager.global.combatCamera_maxZoom;
			}
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x060061B4 RID: 25012 RVA: 0x002D4BE9 File Offset: 0x002D2DE9
		private float minZoom
		{
			get
			{
				return TemplateManager.global.combatCamera_minZoom;
			}
		}

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x060061B5 RID: 25013 RVA: 0x002D4BF5 File Offset: 0x002D2DF5
		private float maxPan
		{
			get
			{
				return TemplateManager.global.combatCamera_maxPan;
			}
		}

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x060061B6 RID: 25014 RVA: 0x002D4C01 File Offset: 0x002D2E01
		private float minPan
		{
			get
			{
				return TemplateManager.global.combatCamera_minPan;
			}
		}

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x060061B7 RID: 25015 RVA: 0x002D4C0D File Offset: 0x002D2E0D
		private float minCameraMovementSpeed
		{
			get
			{
				return TemplateManager.global.combatCamera_minCameraMovementSpeed;
			}
		}

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x060061B8 RID: 25016 RVA: 0x002D4C19 File Offset: 0x002D2E19
		private float maxCameraMovementSpeed
		{
			get
			{
				return TemplateManager.global.combatCamera_maxCameraMovementSpeed;
			}
		}

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x060061B9 RID: 25017 RVA: 0x002D4C25 File Offset: 0x002D2E25
		private float minScrollSpeedOffset
		{
			get
			{
				return TemplateManager.global.combatCamera_minScrollSpeedOffset;
			}
		}

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x060061BA RID: 25018 RVA: 0x002D4C31 File Offset: 0x002D2E31
		private float maxScrollSpeedOffset
		{
			get
			{
				return TemplateManager.global.combatCamera_maxScrollSpeedOffset;
			}
		}

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x060061BB RID: 25019 RVA: 0x002D4C3D File Offset: 0x002D2E3D
		private float mouseRotateSpeedOffset
		{
			get
			{
				return TemplateManager.global.combatCamera_mouseRotateSpeedOffset;
			}
		}

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x060061BC RID: 25020 RVA: 0x002D4C49 File Offset: 0x002D2E49
		private float keyRotateSpeedOffset
		{
			get
			{
				return TemplateManager.global.combatCamera_keyRotateSpeedOffset;
			}
		}

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x060061BD RID: 25021 RVA: 0x002D4C55 File Offset: 0x002D2E55
		private Vector3 Position
		{
			get
			{
				return this._cameraFocalPoint + (Vector3)this._polarOffset.ToCartesian();
			}
		}

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x060061BE RID: 25022 RVA: 0x002D4C72 File Offset: 0x002D2E72
		private float Scale
		{
			get
			{
				return this._scale;
			}
		}

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x060061BF RID: 25023 RVA: 0x002D4C7A File Offset: 0x002D2E7A
		public bool IsDragging
		{
			get
			{
				return this._dragging;
			}
		}

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x060061C0 RID: 25024 RVA: 0x002D4C82 File Offset: 0x002D2E82
		private float ScaledMaxZoom
		{
			get
			{
				return this.maxZoom * this.Scale;
			}
		}

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x060061C1 RID: 25025 RVA: 0x002D4C91 File Offset: 0x002D2E91
		private float ScaledMinZoom
		{
			get
			{
				return this.minZoom * this.Scale;
			}
		}

		// Token: 0x060061C2 RID: 25026 RVA: 0x002D4CA0 File Offset: 0x002D2EA0
		private void Awake()
		{
			this._spaceCombatCamera = base.GetComponent<Camera>();
			this._mainCamera = Camera.main;
			this._layersMask = LayerMask.NameToLayer("Solar System") | LayerMask.NameToLayer("Selection") | LayerMask.NameToLayer("HurtBox") | LayerMask.NameToLayer("Ignore Raycast");
			this._spaceCombatRoot = GameControl.spaceCombat.container.gameObject.transform;
		}

		// Token: 0x060061C3 RID: 25027 RVA: 0x002D4D0F File Offset: 0x002D2F0F
		private void OnEnable()
		{
			this.InitializeCamera();
		}

		// Token: 0x060061C4 RID: 25028 RVA: 0x002D4D18 File Offset: 0x002D2F18
		private void Update()
		{
			if (this._spaceCombat.combatEnded)
			{
				return;
			}
			if (this._spaceCombat.combatGrid == null)
			{
				return;
			}
			this.HandleSpecializedInput();
			if (this.IsCameraMovementBlocked)
			{
				return;
			}
			bool flag;
			bool flag2;
			bool flag3;
			bool flag4;
			bool flag5;
			bool flag6;
			float num;
			float num2;
			float num3;
			float num4;
			float num5;
			float num6;
			this.CheckInput(out flag, out flag2, out flag3, out flag4, out flag5, out flag6, out num, out num2, out num3, out num4, out num5, out num6);
			if ((this._focusedTarget == null || this._focusedTarget.isDestroyed) && this._cameraMovement == SpaceCombatCameraController.Movement.Follow)
			{
				this.SetCameraState(SpaceCombatCameraController.Movement.FreeLook);
			}
			SpaceCombatCameraController.Movement cameraMovement = this._cameraMovement;
			if (cameraMovement != SpaceCombatCameraController.Movement.FreeLook)
			{
				if (cameraMovement == SpaceCombatCameraController.Movement.Follow)
				{
					if (flag6)
					{
						this._followCameraOffset += this._cameraMovementSpeed * Input.GetAxis("Mouse Y") * this._spaceCombatCamera.transform.up;
						this._followCameraOffset += this._cameraMovementSpeed * 1.5f * Input.GetAxis("Mouse X") * this._spaceCombatCamera.transform.right;
						this._spaceCombatCamera.transform.position += this._followCameraOffset;
					}
					this.FollowTarget(num4, num5);
					this.HandleZoom(num6);
					float num7 = 0f;
					if (Input.GetKey(TIInputManager.cameraRight))
					{
						num7 += 1f;
					}
					if (Input.GetKey(TIInputManager.cameraLeft))
					{
						num7 -= 1f;
					}
					float num8 = 0f;
					if (Input.GetKey(TIInputManager.cameraUp))
					{
						num8 += 1f;
					}
					if (Input.GetKey(TIInputManager.cameraDown))
					{
						num8 -= 1f;
					}
					if (!Mathf.Approximately(num7, 0f) || !Mathf.Approximately(num8, 0f))
					{
						this.SetCameraState(SpaceCombatCameraController.Movement.FreeLook);
					}
				}
			}
			else
			{
				this.HandleMovement(num, num2, num3, flag6, flag5);
				this.HandleRotation(num4, num5);
				this.HandleZoom(num6);
			}
			if (this._cameraOrientationChanged)
			{
				SpaceCombatCameraController.CameraMovement onCameraMovementFinished = this.OnCameraMovementFinished;
				if (onCameraMovementFinished == null)
				{
					return;
				}
				onCameraMovementFinished(this._spaceCombatRoot.position, this._spaceCombatRoot.rotation);
			}
		}

		// Token: 0x060061C5 RID: 25029 RVA: 0x002D4F44 File Offset: 0x002D3144
		private void InitializeCamera()
		{
			SpaceCombatManager.SetScalingAdjustmentFactor();
			this._scale = 0.05f * SpaceCombatManager.GetScalingAdjustmentFactor();
			this._spaceCombat = GameControl.spaceCombat;
			this._activePlayerFleetControllerIdx = (this._spaceCombat.fleetControllers[0].IsActivePlayerFleet ? 0 : 1);
			int num = ((!this._spaceCombat.fleetControllers[0].IsActivePlayerFleet) ? 0 : 1);
			CombatHabModuleController combatHabModuleController = null;
			int num2 = 0;
			if (num2 < this._spaceCombat.combatHabModuleControllers.Count && this._spaceCombat.combatHabModuleControllers[num2].faction.isActivePlayer)
			{
				combatHabModuleController = this._spaceCombat.combatHabModuleControllers[num2];
			}
			if (combatHabModuleController)
			{
				this._focusedTarget = combatHabModuleController;
				this._cameraFocalPoint = combatHabModuleController.transform.parent.parent.position + new Vector3(0f, 20f * SpaceCombatManager.GetScalingAdjustmentFactor(), -40f * SpaceCombatManager.GetScalingAdjustmentFactor());
				this._polarOffset = new Polar((double)(400f * this.Scale), 68.0, (double)(this._spaceCombat.fleetControllers[num].activeShipControllers[0].rotation.eulerAngles.y + 90f));
				this._targetPolarOffset = this._polarOffset.radius;
			}
			else
			{
				CombatShipController combatShipController = this._spaceCombat.fleetControllers[this._activePlayerFleetControllerIdx].activeShipControllers[0];
				Vector3 averagePosition = this._spaceCombat.fleetControllers[this._activePlayerFleetControllerIdx].GetAveragePosition();
				this._focusedTarget = combatShipController;
				this._cameraFocalPoint = averagePosition + new Vector3(0f, 3f * SpaceCombatManager.GetScalingAdjustmentFactor(), -6f * SpaceCombatManager.GetScalingAdjustmentFactor());
				this._polarOffset = new Polar((double)(400f * this.Scale), 68.0, (double)(this._focusedTarget.transform.rotation.eulerAngles.y + 270f));
				this._targetPolarOffset = this._polarOffset.radius;
			}
			this._previousTarget = null;
			this._spaceCombatCamera.transform.position = this.Position;
			this._spaceCombatCamera.transform.LookAt(this._cameraFocalPoint);
			this._cameraEulerAngles = this._spaceCombatCamera.transform.eulerAngles;
			float num3 = (float)(1.0 - ((double)this.ScaledMaxZoom - this._polarOffset.radius) / (double)(this.ScaledMaxZoom - this.ScaledMinZoom));
			this._cameraMovementSpeed = Mathf.Lerp(this.minCameraMovementSpeed, this.maxCameraMovementSpeed, num3) * this.Scale;
			this.SetCameraState(SpaceCombatCameraController.Movement.FreeLook);
		}

		// Token: 0x060061C6 RID: 25030 RVA: 0x002D5224 File Offset: 0x002D3424
		private void SetCameraState(SpaceCombatCameraController.Movement state)
		{
			if (this._cameraMovement != state)
			{
				this._followCameraOffset = Vector3.zero;
				this._cameraMovement = state;
				SpaceCombatCameraController.CameraMovement onCameraMovementFinished = this.OnCameraMovementFinished;
				if (onCameraMovementFinished == null)
				{
					return;
				}
				onCameraMovementFinished(this._spaceCombatRoot.position, this._spaceCombatRoot.rotation);
			}
		}

		// Token: 0x060061C7 RID: 25031 RVA: 0x002D5272 File Offset: 0x002D3472
		public void OnHudEnabled()
		{
			if (this._clockController == null)
			{
				this._clockController = (GameControl.canvasStack.CombatHud as SpaceCombatCanvasController).clockController;
			}
		}

		// Token: 0x060061C8 RID: 25032 RVA: 0x002D529C File Offset: 0x002D349C
		public void LookAtCombatant(CombatantController combatant)
		{
			this._previousTarget = this._focusedTarget;
			this._focusedTarget = combatant;
			this._cameraFocalPoint = combatant.position;
			this._followCameraOffset = Vector3.zero;
			this._spaceCombatCamera.transform.LookAt(this._cameraFocalPoint);
			this._targetPolarOffset = Mathd.Clamp((double)(this.ScaledMinZoom + (this.ScaledMaxZoom - this.ScaledMinZoom) * this._spaceCombat.modelScalingFactor), (double)this.ScaledMinZoom, (double)this.ScaledMaxZoom);
			this._zoomTimeRemaining = 0.15f;
			this.SetCameraState(SpaceCombatCameraController.Movement.Follow);
		}

		// Token: 0x060061C9 RID: 25033 RVA: 0x002D5338 File Offset: 0x002D3538
		public void LookAtObject(GameObject target)
		{
			this._previousTarget = this._focusedTarget;
			this._cameraFocalPoint = target.transform.position;
			this._followCameraOffset = Vector3.zero;
			this._spaceCombatCamera.transform.LookAt(this._cameraFocalPoint);
			this._targetPolarOffset = Mathd.Clamp((double)(this.ScaledMinZoom + (this.ScaledMaxZoom - this.ScaledMinZoom) * this._spaceCombat.modelScalingFactor), (double)this.ScaledMinZoom, (double)this.ScaledMaxZoom);
			this._zoomTimeRemaining = 0.15f;
			this.ClearFocusedTarget();
			this._cameraEulerAngles = this._spaceCombatCamera.transform.eulerAngles;
		}

		// Token: 0x060061CA RID: 25034 RVA: 0x002D53E4 File Offset: 0x002D35E4
		public void ClearFocusedTarget()
		{
			this._focusedTarget = null;
			this.SetCameraState(SpaceCombatCameraController.Movement.FreeLook);
		}

		// Token: 0x060061CB RID: 25035 RVA: 0x002D53F4 File Offset: 0x002D35F4
		public void OnShipDestroyed(CombatShipController ship)
		{
			if (ship == this._focusedTarget)
			{
				this.ClearFocusedTarget();
			}
		}

		// Token: 0x060061CC RID: 25036 RVA: 0x002D540C File Offset: 0x002D360C
		private void CycleShipController(bool up)
		{
			if (!this._spaceCombat.initialized || this._spaceCombat.activeShips == null || this._spaceCombat.activeShips.Count < 1)
			{
				return;
			}
			List<CombatShipController> activeShips = this._spaceCombat.activeShips;
			CombatantController previousTarget = this._previousTarget;
			int num = activeShips.IndexOf((previousTarget != null) ? previousTarget.ref_shipController : null);
			if (num == -1)
			{
				num = 0;
			}
			else if (up)
			{
				num++;
				if (num >= this._spaceCombat.activeShips.Count)
				{
					num = 0;
				}
			}
			else
			{
				num--;
				if (num < 0)
				{
					num = this._spaceCombat.activeShips.Count - 1;
				}
			}
			this.LookAtCombatant(this._spaceCombat.activeShips[num]);
		}

		// Token: 0x060061CD RID: 25037 RVA: 0x002D54C4 File Offset: 0x002D36C4
		private void CheckInput(out bool rightDown, out bool middleDown, out bool rightUp, out bool middleUp, out bool right, out bool middle, out float xAxis, out float yAxis, out float zAxis, out float pAxis, out float aAxis, out float rAxis)
		{
			rightDown = Input.GetMouseButtonDown(1);
			middleDown = Input.GetMouseButtonDown(2);
			rightUp = Input.GetMouseButtonUp(1);
			middleUp = Input.GetMouseButtonUp(2);
			right = Input.GetMouseButton(1);
			middle = Input.GetMouseButton(2);
			if (this._dragging & middle)
			{
				xAxis = Input.GetAxis("Mouse X");
				zAxis = Input.GetAxis("Mouse Y");
			}
			else
			{
				xAxis = 0f;
				if (Input.GetKey(TIInputManager.cameraRight))
				{
					xAxis += 1f;
				}
				if (Input.GetKey(TIInputManager.cameraLeft))
				{
					xAxis -= 1f;
				}
				zAxis = 0f;
				if (Input.GetKey(TIInputManager.cameraUp))
				{
					zAxis += 1f;
				}
				if (Input.GetKey(TIInputManager.cameraDown))
				{
					zAxis -= 1f;
				}
			}
			if (this._dragging & right)
			{
				pAxis = Input.GetAxis("Mouse Y") / this.mouseRotateSpeedOffset;
				aAxis = Input.GetAxis("Mouse X") / this.mouseRotateSpeedOffset;
			}
			else
			{
				pAxis = 0f;
				aAxis = 0f;
			}
			if (this._dragging & middle)
			{
				yAxis = Input.GetAxis("Mouse Y");
			}
			else
			{
				yAxis = 0f;
			}
			rAxis = Input.GetAxis("Mouse ScrollWheel");
			if (Input.GetKey(TIInputManager.cameraZoomIn))
			{
				rAxis = TemplateManager.global.combatCamera_keyZoomSpeed;
			}
			if (Input.GetKey(TIInputManager.cameraZoomOut))
			{
				rAxis = -TemplateManager.global.combatCamera_keyZoomSpeed;
			}
			if (UIMagnifier.IsMagnifierActive)
			{
				rAxis = 0f;
			}
			if (this._gridCollider == null && !this._gridColliderFound)
			{
				this._gridCollider = GameControl.spaceCombat.combatGrid.GetComponent<Collider>();
				this._gridColliderFound = true;
			}
			if (!TIStandaloneInputModule.current.IsPointerOverUIGameObject() && !this._dragging && !TIInputManager.IsShiftKeyDown && (rightDown | middleDown))
			{
				Ray ray = this._mainCamera.ScreenPointToRay(Input.mousePosition);
				RaycastHit raycastHit;
				this._dragging = (Physics.Raycast(ray, out raycastHit, float.PositiveInfinity, this._layersMask) && raycastHit.collider == this._gridCollider) || raycastHit.collider == null;
			}
			if (this._dragging && ((rightUp | middleUp) || TIInputManager.IsShiftKeyDown))
			{
				this._dragging = false;
			}
			this._cameraOrientationChanged = rightUp | middleUp;
		}

		// Token: 0x060061CE RID: 25038 RVA: 0x002D5722 File Offset: 0x002D3922
		private void HandleDebug()
		{
			if (Input.GetKeyUp(KeyCode.F12))
			{
				this._spaceCombat.EndCombat(false);
				return;
			}
		}

		// Token: 0x060061CF RID: 25039 RVA: 0x002D5740 File Offset: 0x002D3940
		private void HandleSpecializedInput()
		{
			if (TIInputManager.acceptingInput && !GameControl.handlingException)
			{
				if (!this._spaceCombat.IsInFormationSelectionMode)
				{
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.IncreaseSpeed, TIInputManager.KeyPressMode.Up))
					{
						this._clockController.IncreaseSpeed();
					}
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.DecreaseSpeed, TIInputManager.KeyPressMode.Up))
					{
						this._clockController.DecreaseSpeed();
					}
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.PauseSpeed, TIInputManager.KeyPressMode.Up))
					{
						this._clockController.TogglePause();
					}
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.PauseSpeedNoToggle, TIInputManager.KeyPressMode.Up))
					{
						this._clockController.PauseNoToggle();
					}
					if (Input.GetKeyUp(KeyCode.F1))
					{
						this._clockController.SetSpeed(1);
					}
					if (Input.GetKeyUp(KeyCode.F2))
					{
						this._clockController.SetSpeed(2);
					}
					if (Input.GetKeyUp(KeyCode.F3))
					{
						this._clockController.SetSpeed(3);
					}
					if (Input.GetKeyUp(KeyCode.F4))
					{
						this._clockController.SetSpeed(4);
					}
					if (Input.GetKeyUp(KeyCode.F5))
					{
						this._clockController.SetSpeed(5);
					}
					if (Input.GetKeyUp(KeyCode.F6))
					{
						this._clockController.SetSpeed(6);
					}
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.cycleShipsUp, TIInputManager.KeyPressMode.Up))
					{
						this.CycleShipController(true);
					}
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.cycleShipsDown, TIInputManager.KeyPressMode.Up))
					{
						this.CycleShipController(false);
					}
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.toggleGrid, TIInputManager.KeyPressMode.Up))
				{
					this._spaceCombat.combatGrid.ToggleGrid();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.toggleCombatUI, TIInputManager.KeyPressMode.Up))
				{
					if (!TIInputManager.IsShiftKeyDown)
					{
						GameControl.canvasStack.CombatHud.Canvas.enabled = !GameControl.canvasStack.CombatHud.Canvas.enabled;
						this._spaceCombat.combatHUD.ToggleDebugHideUI();
						foreach (CombatShipController combatShipController in this._spaceCombat.activeShips)
						{
							if (!GameControl.canvasStack.CombatHud.Canvas.enabled)
							{
								combatShipController.ModelController.selectionAnimObject.SetActive(false);
								combatShipController.ModelController.groupSelectionAnimObject.SetActive(false);
								combatShipController.ModelController.padlockIconObject.SetActive(false);
							}
							else if (!combatShipController.isDestroyed)
							{
								combatShipController.ModelController.padlockIconObject.SetActive(combatShipController._waypointNavigationController.PadlockEnabled);
							}
						}
						if (!GameControl.canvasStack.CombatHud.Canvas.enabled)
						{
							goto IL_02D3;
						}
						CombatShipController selectedFriendlyShip = this._spaceCombat.combatHUD.selectedFriendlyShip;
						if (selectedFriendlyShip != null)
						{
							selectedFriendlyShip.ModelController.StartSelectionAnimation();
						}
						using (List<CombatShipController>.Enumerator enumerator = this._spaceCombat.combatHUD.groupSelectedFriendlyShips.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								CombatShipController combatShipController2 = enumerator.Current;
								combatShipController2.ModelController.groupSelectionAnimObject.SetActive(true);
							}
							goto IL_02D3;
						}
					}
					TIInputManager.ToggleCursorVisibility();
				}
				IL_02D3:
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.toggleShipWaypoints, TIInputManager.KeyPressMode.Up) && !this._spaceCombat.IsInFormationSelectionMode)
				{
					this._spaceCombat.ToggleWaypointVisibility();
					foreach (CombatShipController combatShipController3 in this._spaceCombat.activeShips)
					{
						if (combatShipController3.AlwaysShowWaypoints())
						{
							combatShipController3.SetWaypointVisualization(true);
						}
						else
						{
							combatShipController3.ToggleWaypointVisualization();
						}
					}
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.fleetCommandSelectPrimaryTarget, TIInputManager.KeyPressMode.Up))
				{
					this.TryIssueCombatCommand<SelectTargetCommand, FleetSelectTargetCommand>();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.fleetCommandLaunchMissileSalvo, TIInputManager.KeyPressMode.Up))
				{
					this.TryIssueCombatCommand<SelectSalvoTargetCommand, FleetSelectSalvoTargetCommand>();
				}
			}
		}

		// Token: 0x060061D0 RID: 25040 RVA: 0x002D5AE0 File Offset: 0x002D3CE0
		private void TryIssueCombatCommand<TShip, TFleet>() where TShip : IShipCommand where TFleet : IFleetCommand
		{
			SpaceCombatCanvasController combatHUD = GameControl.spaceCombat.combatHUD;
			if (combatHUD == null)
			{
				return;
			}
			List<TISpaceShipState> list = new List<TISpaceShipState>();
			List<CombatShipController> groupSelectedFriendlyShips = combatHUD.groupSelectedFriendlyShips;
			if (groupSelectedFriendlyShips != null && groupSelectedFriendlyShips.Count > 1)
			{
				IShipCommand shipCommand = ShipCommandsManager.shipCommands.FirstOrDefault<IShipCommand>((IShipCommand x) => x is TShip);
				list = (from x in combatHUD.groupSelectedFriendlyShips
					select x.GetCombatantState() as TISpaceShipState into y
					where y != null && !y.ShipDestroyed() && !y.hasDisengaged
					select y).ToList<TISpaceShipState>();
				this.IssueCommandToShips(list, shipCommand);
				return;
			}
			if (combatHUD.selectedFriendlyShipState != null)
			{
				IShipCommand shipCommand2 = ShipCommandsManager.shipCommands.FirstOrDefault<IShipCommand>((IShipCommand x) => x is TShip);
				this.IssueCommandToShip(combatHUD.selectedFriendlyShipState, shipCommand2);
				return;
			}
			IFleetCommand fleetCommand = ShipCommandsManager.fleetCommands.FirstOrDefault<IFleetCommand>((IFleetCommand x) => x is TFleet);
			this.IssueCommandToFleet(fleetCommand);
		}

		// Token: 0x060061D1 RID: 25041 RVA: 0x002D5C24 File Offset: 0x002D3E24
		private void IssueCommandToShip(TISpaceShipState shipToReceiveCommands, IShipCommand fleetSelectPrimaryTargetCommand)
		{
			if (fleetSelectPrimaryTargetCommand.ActorCanPerformCommand(shipToReceiveCommands))
			{
				if (fleetSelectPrimaryTargetCommand.RequiresTarget())
				{
					(fleetSelectPrimaryTargetCommand as IShipCommandWithTarget).InitiateTargeting(shipToReceiveCommands);
				}
				else
				{
					fleetSelectPrimaryTargetCommand.OnCommandExecute(shipToReceiveCommands, null);
				}
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_ExecuteShipCommand", false, false);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060061D2 RID: 25042 RVA: 0x002D5C74 File Offset: 0x002D3E74
		private void IssueCommandToShips(List<TISpaceShipState> shipsToRecieveCommands, IShipCommand fleetSelectPrimaryTargetCommand)
		{
			bool flag = false;
			foreach (TISpaceShipState tispaceShipState in shipsToRecieveCommands)
			{
				if (fleetSelectPrimaryTargetCommand.ActorCanPerformCommand(tispaceShipState))
				{
					if (fleetSelectPrimaryTargetCommand.RequiresTarget())
					{
						(fleetSelectPrimaryTargetCommand as IShipCommandWithTarget).InitiateTargeting(tispaceShipState);
					}
					else
					{
						fleetSelectPrimaryTargetCommand.OnCommandExecute(tispaceShipState, null);
					}
					flag = true;
				}
			}
			if (flag)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_ExecuteShipCommand", false, false);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060061D3 RID: 25043 RVA: 0x002D5D04 File Offset: 0x002D3F04
		private void IssueCommandToFleet(IFleetCommand fleetSelectPrimaryTargetCommand)
		{
			List<TISpaceShipState> list = (from x in GameControl.spaceCombat.activeShips
				select x.GetCombatantState() as TISpaceShipState into y
				where y.ref_faction.isActivePlayer && y != null && !y.ShipDestroyed() && !y.hasDisengaged
				select y).ToList<TISpaceShipState>();
			if (fleetSelectPrimaryTargetCommand.PlayerCanIssueCommand(list))
			{
				if (fleetSelectPrimaryTargetCommand.RequiresTarget())
				{
					(fleetSelectPrimaryTargetCommand as IFleetCommandWithTarget).InitiateTargeting(list);
				}
				else
				{
					fleetSelectPrimaryTargetCommand.OnExecuteFleetCommand(list, null);
				}
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_ExecuteFleetCommand", false, false);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060061D4 RID: 25044 RVA: 0x002D5DA9 File Offset: 0x002D3FA9
		private void HandleWaypointPlacement(bool rightUp, bool rightDown, bool altDown)
		{
			if (!this._dragging && altDown)
			{
				this._placingWaypoint = true;
				return;
			}
		}

		// Token: 0x060061D5 RID: 25045 RVA: 0x002D5DC0 File Offset: 0x002D3FC0
		private void FollowTarget(float pAxis, float aAxis)
		{
			if (this._spaceCombat.combatEnded)
			{
				return;
			}
			double num = Mathd.Clamp(this._polarOffset.inclination - (double)pAxis, 1.0, 179.0);
			double num2 = this._polarOffset.azimuth + (double)aAxis;
			this._polarOffset.inclination = num;
			this._polarOffset.azimuth = num2;
			this._cameraFocalPoint = this._focusedTarget.position;
			this._spaceCombatCamera.transform.position = this.Position + this._followCameraOffset;
			this._spaceCombatCamera.transform.LookAt(this._focusedTarget.position + this._followCameraOffset);
			this._cameraEulerAngles = this._spaceCombatCamera.transform.eulerAngles;
		}

		// Token: 0x060061D6 RID: 25046 RVA: 0x002D5E98 File Offset: 0x002D4098
		private void HandleMovement(float xAxis, float yAxis, float zAxis, bool middle, bool right)
		{
			if (this._spaceCombat.combatEnded || !TIInputManager.acceptingInput)
			{
				return;
			}
			if (this._dragging && right)
			{
				this._spaceCombatCamera.transform.position += this._cameraMovementSpeed * 1.5f * zAxis * this._spaceCombatCamera.transform.forward;
				this._spaceCombatCamera.transform.position += this._cameraMovementSpeed * 1.5f * xAxis * this._spaceCombatCamera.transform.right;
			}
			else if (this._dragging && !TIInputManager.IsControlKeyDown && middle)
			{
				Quaternion rotation = this._spaceCombatCamera.transform.rotation;
				this._spaceCombatCamera.transform.Rotate(-rotation.eulerAngles.x, 0f, 0f);
				this._spaceCombatCamera.transform.position += this._cameraMovementSpeed * 1.5f * xAxis * this._spaceCombatCamera.transform.right;
				this._spaceCombatCamera.transform.position += this._cameraMovementSpeed * 1.5f * yAxis * this._spaceCombatCamera.transform.up;
				this._spaceCombatCamera.transform.rotation = rotation;
			}
			else
			{
				Quaternion rotation2 = this._spaceCombatCamera.transform.rotation;
				this._spaceCombatCamera.transform.Rotate(-rotation2.eulerAngles.x, 0f, 0f);
				this._spaceCombatCamera.transform.position += this._cameraMovementSpeed * 1.5f * zAxis * this._spaceCombatCamera.transform.forward;
				this._spaceCombatCamera.transform.position += this._cameraMovementSpeed * 1.5f * xAxis * this._spaceCombatCamera.transform.right;
				this._spaceCombatCamera.transform.rotation = rotation2;
			}
			Ray ray = this._spaceCombatCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
			GameControl.spaceCombat.combatGrid.CursorPositionRelativeToPlaneAt(Vector3.zero, Vector3.up, Input.mousePosition);
			float num;
			GameControl.spaceCombat.combatGrid.GetDistanceToPointOfIntersection(ray, out num);
			Vector3 vector = this._spaceCombatCamera.transform.forward * num;
			vector.x = Mathf.Clamp(vector.x, this.minPan, this.maxPan);
			vector.z = Mathf.Clamp(vector.z, this.minPan, this.maxPan);
			this._cameraFocalPoint = vector;
		}

		// Token: 0x060061D7 RID: 25047 RVA: 0x002D61A0 File Offset: 0x002D43A0
		private void HandleRotation(float pAxis, float aAxis)
		{
			if ((pAxis != 0f || aAxis != 0f) && this._dragging)
			{
				Vector3 vector = Input.mousePosition - TIInputManager.lastMousePos;
				if (vector.magnitude != 0f)
				{
					float num = this.mouseRotateSpeedOffset / 6f * vector.x;
					float num2 = this.mouseRotateSpeedOffset / 6f * vector.y;
					this._cameraEulerAngles += new Vector3(-num2, num, 0f);
					this._cameraEulerAngles.x = Mathf.Clamp((this._cameraEulerAngles.x + 180f) % 360f - 180f, -89f, 89f);
					this._cameraEulerAngles.y = this._cameraEulerAngles.y % 360f;
					this._spaceCombatCamera.transform.eulerAngles = this._cameraEulerAngles;
				}
			}
		}

		// Token: 0x060061D8 RID: 25048 RVA: 0x002D6294 File Offset: 0x002D4494
		private void HandleZoom(float rAxis)
		{
			if (!TIInputManager.acceptingInput || TIInputManager.blockCombatZoom)
			{
				return;
			}
			if (!Mathf.Approximately(rAxis, 0f) && this._screenRect.Contains(Input.mousePosition))
			{
				rAxis *= this._scrollSpeedOffset;
				if ((this._zoomTimeRemaining > 0f && rAxis < 0f && this._isTargetPolarOffsetIncreasing) || (rAxis > 0f && !this._isTargetPolarOffsetIncreasing))
				{
					this._targetPolarOffset = Mathd.Clamp(this._polarOffset.radius + (double)rAxis, (double)this.ScaledMinZoom, (double)this.ScaledMaxZoom);
					this._isTargetPolarOffsetIncreasing = !this._isTargetPolarOffsetIncreasing;
				}
				else
				{
					this._targetPolarOffset = Mathd.Clamp(this._targetPolarOffset + (double)rAxis, (double)this.ScaledMinZoom, (double)this.ScaledMaxZoom);
				}
				this._zoomTimeRemaining = 0.15f;
				if (this._cameraMovement == SpaceCombatCameraController.Movement.FreeLook)
				{
					float num = this._freelookZoomMultiplier;
					if (TIInputManager.IsControlKeyDown)
					{
						num *= 0.25f;
					}
					this._targetCameraPos = this._spaceCombatCamera.transform.position + this._spaceCombatCamera.transform.forward * (-rAxis * this.maxCameraMovementSpeed * num);
					this._freelookZoomTimer = 0.1f;
				}
			}
			if (this._zoomTimeRemaining > 0f)
			{
				float num2 = Mathf.Min(Time.unscaledDeltaTime, this._zoomTimeRemaining);
				float num3 = num2 / this._zoomTimeRemaining;
				this._zoomTimeRemaining -= num2;
				if (this._zoomTimeRemaining < 0.001f)
				{
					this._polarOffset.radius = this._targetPolarOffset;
					this._zoomTimeRemaining = 0f;
				}
				else
				{
					double num4 = (this._targetPolarOffset - this._polarOffset.radius) * (double)num3;
					this._polarOffset.radius += num4;
				}
				float num5 = (float)(1.0 - ((double)this.ScaledMaxZoom - this._polarOffset.radius) / (double)(this.ScaledMaxZoom - this.ScaledMinZoom));
				this._scrollSpeedOffset = Mathf.Lerp(this.minScrollSpeedOffset, this.maxScrollSpeedOffset, num5) * this.Scale;
				this._cameraMovementSpeed = Mathf.Lerp(this.minCameraMovementSpeed, this.maxCameraMovementSpeed, num5) * this.Scale;
			}
			if (this._freelookZoomTimer > 0f)
			{
				this._freelookZoomTimer -= Time.deltaTime;
				this._spaceCombatCamera.transform.position = Vector3.Lerp(this._spaceCombatCamera.transform.position, this._targetCameraPos, Time.deltaTime * 10f);
			}
		}

		// Token: 0x0400445E RID: 17502
		private const float ZOOM_TIME = 0.15f;

		// Token: 0x0400445F RID: 17503
		private Camera _spaceCombatCamera;

		// Token: 0x04004460 RID: 17504
		private Vector3 _cameraFocalPoint;

		// Token: 0x04004461 RID: 17505
		private float _scrollSpeedOffset;

		// Token: 0x04004462 RID: 17506
		private float _cameraMovementSpeed;

		// Token: 0x04004463 RID: 17507
		private float _freelookZoomMultiplier = 0.25f;

		// Token: 0x04004464 RID: 17508
		private bool _dragging;

		// Token: 0x04004465 RID: 17509
		private bool _placingWaypoint;

		// Token: 0x04004466 RID: 17510
		private SpaceCombatManager _spaceCombat;

		// Token: 0x04004467 RID: 17511
		private int _activePlayerFleetControllerIdx;

		// Token: 0x04004468 RID: 17512
		private float _zoomTimeRemaining;

		// Token: 0x04004469 RID: 17513
		private float _freelookZoomTimer;

		// Token: 0x0400446A RID: 17514
		private Vector3 _targetCameraPos;

		// Token: 0x0400446B RID: 17515
		private double _targetPolarOffset;

		// Token: 0x0400446C RID: 17516
		private bool _isTargetPolarOffsetIncreasing;

		// Token: 0x0400446D RID: 17517
		private float _scale;

		// Token: 0x0400446E RID: 17518
		private Polar _polarOffset;

		// Token: 0x0400446F RID: 17519
		public bool IsCameraMovementBlocked;

		// Token: 0x04004470 RID: 17520
		private Camera _mainCamera;

		// Token: 0x04004471 RID: 17521
		private CombatantController _focusedTarget;

		// Token: 0x04004472 RID: 17522
		private CombatantController _previousTarget;

		// Token: 0x04004473 RID: 17523
		private SpaceCombatSpeedController _clockController;

		// Token: 0x04004474 RID: 17524
		private Vector3 _followCameraOffset = Vector3.zero;

		// Token: 0x04004475 RID: 17525
		private Vector3 _cameraEulerAngles = Vector3.zero;

		// Token: 0x04004476 RID: 17526
		private Transform _spaceCombatRoot;

		// Token: 0x04004477 RID: 17527
		private Collider _gridCollider;

		// Token: 0x04004478 RID: 17528
		private readonly Rect _screenRect = new Rect(0f, 0f, (float)Screen.width, (float)Screen.height);

		// Token: 0x04004479 RID: 17529
		private SpaceCombatCameraController.Movement _cameraMovement;

		// Token: 0x0400447A RID: 17530
		private int _layersMask;

		// Token: 0x0400447B RID: 17531
		private bool _gridColliderFound;

		// Token: 0x0400447C RID: 17532
		private bool _cameraOrientationChanged;

		// Token: 0x02001363 RID: 4963
		// (Invoke) Token: 0x06009036 RID: 36918
		public delegate void CameraMovement(Vector3 worldOffset, Quaternion worldRotation);

		// Token: 0x02001364 RID: 4964
		private enum Movement
		{
			// Token: 0x0400708B RID: 28811
			FreeLook,
			// Token: 0x0400708C RID: 28812
			Follow
		}
	}
}
