using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009ED RID: 2541
	public class WaypointController
	{
		// Token: 0x06006065 RID: 24677 RVA: 0x002CC87A File Offset: 0x002CAA7A
		private float WaypointRotationSnap()
		{
			return (float)TIPlayerProfileManager.waypointAngleSnap;
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06006066 RID: 24678 RVA: 0x002CC884 File Offset: 0x002CAA84
		// (remove) Token: 0x06006067 RID: 24679 RVA: 0x002CC8BC File Offset: 0x002CAABC
		public event Action<WaypointController> OnWaypointReadyForInput;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06006068 RID: 24680 RVA: 0x002CC8F4 File Offset: 0x002CAAF4
		// (remove) Token: 0x06006069 RID: 24681 RVA: 0x002CC92C File Offset: 0x002CAB2C
		public event Action<WaypointController> OnWaypointEndingInput;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x0600606A RID: 24682 RVA: 0x002CC964 File Offset: 0x002CAB64
		// (remove) Token: 0x0600606B RID: 24683 RVA: 0x002CC99C File Offset: 0x002CAB9C
		public event Action<AdjustableWaypoint> OnWaypointRemovalRequested;

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x0600606C RID: 24684 RVA: 0x002CC9D1 File Offset: 0x002CABD1
		public int BaseColorIndex
		{
			get
			{
				return this._visual.BaseColorIndex;
			}
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x0600606D RID: 24685 RVA: 0x002CC9DE File Offset: 0x002CABDE
		// (set) Token: 0x0600606E RID: 24686 RVA: 0x002CC9EB File Offset: 0x002CABEB
		private bool IsInputLocked
		{
			get
			{
				return this._waypoint.IsInputLocked;
			}
			set
			{
				if (this._waypoint.IsInputLocked == value)
				{
					return;
				}
				this._waypoint.IsInputLocked = value;
				this.RefreshVisualColor();
			}
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x0600606F RID: 24687 RVA: 0x002CCA0E File Offset: 0x002CAC0E
		private bool IsPositionallyLocked
		{
			get
			{
				return this.BaseColorIndex <= 1;
			}
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06006070 RID: 24688 RVA: 0x002CCA1C File Offset: 0x002CAC1C
		// (set) Token: 0x06006071 RID: 24689 RVA: 0x002CCA24 File Offset: 0x002CAC24
		public bool IsDvLocked
		{
			get
			{
				return this._isDvLocked;
			}
			set
			{
				if (this._isDvLocked == value)
				{
					return;
				}
				this._isDvLocked = value;
				this.RefreshVisualColor();
			}
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06006072 RID: 24690 RVA: 0x002CCA3D File Offset: 0x002CAC3D
		// (set) Token: 0x06006073 RID: 24691 RVA: 0x002CCA45 File Offset: 0x002CAC45
		public bool IsSystemFailureLocked
		{
			get
			{
				return this._isSystemFailureLocked;
			}
			set
			{
				if (this._isSystemFailureLocked == value)
				{
					return;
				}
				this._isSystemFailureLocked = value;
				this.RefreshVisualColor();
			}
		}

		// Token: 0x1700108F RID: 4239
		// (set) Token: 0x06006074 RID: 24692 RVA: 0x002CCA5E File Offset: 0x002CAC5E
		public float ColorInterpolationRatio
		{
			set
			{
				this._visual.ColorInterpolationRatio = value;
			}
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x06006075 RID: 24693 RVA: 0x002CCA6C File Offset: 0x002CAC6C
		public bool IsHandlingRotationInput
		{
			get
			{
				return this._isHandlingYawInput || this._isHandlingPitchInput || this._isHandlingRollInput;
			}
		}

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x06006076 RID: 24694 RVA: 0x002CCA86 File Offset: 0x002CAC86
		public bool IsHandlingMovementInput
		{
			get
			{
				return this._isHandlingBurnInput || this._isHandlingAltitudeInput || this._isHandlingLateralInput || this._isHandlingDragInput;
			}
		}

		// Token: 0x06006077 RID: 24695 RVA: 0x002CCAA8 File Offset: 0x002CACA8
		public WaypointController(AdjustableWaypoint waypoint, int index, WaypointSharedData waypointSharedData, Transform parent, Vector3 initialForward, bool isCoreWaypoint, TISpaceShipState shipState)
		{
			this._waypointSharedData = waypointSharedData;
			this._shipState = shipState;
			this._combatCamera = GameControl.control.mainCamera.GetComponent<SpaceCombatCameraController>();
			this._combatCameraTransform = this._combatCamera.transform;
			this._waypoint = waypoint;
			this.AddListeners();
			this._visual = WaypointVisual.Create(waypoint, this._waypointSharedData.WaypointPrefab, index, parent, initialForward, isCoreWaypoint, this._shipState);
			this.AddVisualListeners();
			this.IsInputLocked = this.IsPositionallyLocked;
			this._cachedState = new WaypointController.WaypointState
			{
				Position = this._waypoint.Position,
				Rotation = this._waypoint.Rotation,
				Normal = this._waypoint.Rotation * Vector3.up
			};
			this.waypointProjectionPlane = new Plane(Vector3.up, Vector3.zero);
		}

		// Token: 0x06006078 RID: 24696 RVA: 0x002CCBA9 File Offset: 0x002CADA9
		private void SetWaypointState(Vector3 worldPosition, Quaternion worldRotation)
		{
			this._cachedState.WorldPosition = worldPosition;
			this._cachedState.WorldRotation = worldRotation;
			this.SetWaypointState();
		}

		// Token: 0x06006079 RID: 24697 RVA: 0x002CCBCC File Offset: 0x002CADCC
		private void SetWaypointState()
		{
			this._cachedState.Position = this._waypoint.Position;
			this._cachedState.Rotation = this._waypoint.Rotation;
			this._cachedState.Normal = this._waypoint.Rotation * Vector3.up;
		}

		// Token: 0x0600607A RID: 24698 RVA: 0x002CCC25 File Offset: 0x002CAE25
		private void RefreshVisualColor()
		{
			if (this.IsInputLocked)
			{
				this._visual.ShowLockedColor();
				return;
			}
			if (this.IsSystemFailureLocked)
			{
				this._visual.ShowSystemFailureLockedColor();
				return;
			}
			this._visual.ShowBaseColor();
		}

		// Token: 0x0600607B RID: 24699 RVA: 0x002CCC5A File Offset: 0x002CAE5A
		private void AddListeners()
		{
			this._waypoint.OnPositionRotationChange += this.UpdateVisualPositionRotation;
			this._combatCamera.OnCameraMovementFinished += this.SetWaypointState;
		}

		// Token: 0x0600607C RID: 24700 RVA: 0x002CCC8A File Offset: 0x002CAE8A
		private void RemoveListeners()
		{
			this._waypoint.OnPositionRotationChange -= this.UpdateVisualPositionRotation;
			this._combatCamera.OnCameraMovementFinished -= this.SetWaypointState;
		}

		// Token: 0x0600607D RID: 24701 RVA: 0x002CCCBA File Offset: 0x002CAEBA
		public void UpdateVisualPositionRotation()
		{
			this._visual.SetPositionRotation(this._waypoint.Position, this._waypoint.Rotation);
			this._shouldUpdateWaypointScale = true;
			this.RefreshVisualColor();
		}

		// Token: 0x0600607E RID: 24702 RVA: 0x002CCCEA File Offset: 0x002CAEEA
		private void AddVisualListeners()
		{
			this._visual.OnWaypointMouseOverBegin += this.HandleOnWaypointMouseOverBegin;
			this._visual.OnWaypointMouseOverEnd += this.HandleOnWaypointMouseOverEnd;
		}

		// Token: 0x0600607F RID: 24703 RVA: 0x002CCD1A File Offset: 0x002CAF1A
		private void RemoveVisualListeners()
		{
			this._visual.OnWaypointMouseOverBegin -= this.HandleOnWaypointMouseOverBegin;
			this._visual.OnWaypointMouseOverEnd -= this.HandleOnWaypointMouseOverEnd;
		}

		// Token: 0x06006080 RID: 24704 RVA: 0x002CCD4C File Offset: 0x002CAF4C
		private void HandleOnWaypointMouseOverBegin()
		{
			if (Input.GetMouseButton(0))
			{
				return;
			}
			if (TIStandaloneInputModule.current.IsPointerOverUIGameObject())
			{
				return;
			}
			if ((this.IsPositionallyLocked && this._visual._isPlacementWaypoint) || this.IsSystemFailureLocked)
			{
				return;
			}
			this._isMouseOverEndEventPending = false;
			Action<WaypointController> onWaypointReadyForInput = this.OnWaypointReadyForInput;
			if (onWaypointReadyForInput == null)
			{
				return;
			}
			onWaypointReadyForInput(this);
		}

		// Token: 0x06006081 RID: 24705 RVA: 0x002CCDA8 File Offset: 0x002CAFA8
		private void HandleOnWaypointMouseOverEnd()
		{
			if ((this.IsPositionallyLocked && this._visual._isPlacementWaypoint) || this.IsSystemFailureLocked)
			{
				return;
			}
			if (this._isActiveInputHandler)
			{
				this._isMouseOverEndEventPending = true;
				return;
			}
			this._isMouseOverEndEventPending = false;
			Action<WaypointController> onWaypointEndingInput = this.OnWaypointEndingInput;
			if (onWaypointEndingInput == null)
			{
				return;
			}
			onWaypointEndingInput(this);
		}

		// Token: 0x06006082 RID: 24706 RVA: 0x002CCDFB File Offset: 0x002CAFFB
		public void RotateColorIndex()
		{
			this.DecrementColorIndex();
			this.UpdateVisualPositionRotation();
		}

		// Token: 0x06006083 RID: 24707 RVA: 0x002CCE09 File Offset: 0x002CB009
		private void DecrementColorIndex()
		{
			this._visual.DecrementColorIndex();
			this.IsInputLocked |= this.IsPositionallyLocked;
		}

		// Token: 0x06006084 RID: 24708 RVA: 0x002CCE29 File Offset: 0x002CB029
		public void SetActive(bool isActive)
		{
			this._visual.gameObject.SetActive(isActive);
		}

		// Token: 0x06006085 RID: 24709 RVA: 0x002CCE3C File Offset: 0x002CB03C
		public void SetRenderer(bool isActive)
		{
			this._visual.SetRendererEnabled(isActive);
		}

		// Token: 0x06006086 RID: 24710 RVA: 0x002CCE4A File Offset: 0x002CB04A
		public void ToggleRenderer()
		{
			this._visual.ToggleRenderer();
		}

		// Token: 0x06006087 RID: 24711 RVA: 0x002CCE58 File Offset: 0x002CB058
		public void UpdateVisuals()
		{
			if (this.IsWaypointScaleUpdateRequired())
			{
				this._shouldUpdateWaypointScale = false;
				this._lastCameraPosition = this._combatCameraTransform.position;
				if (this._visual.isPlayerWaypoint)
				{
					if (this.IsHandlingRotationInput)
					{
						this._visual.ShowYawGizmoHighlight(this._isHandlingYawInput);
						this._visual.ShowPitchGizmoHighlight(this._isHandlingPitchInput);
						this._visual.ShowRollGizmoHighlight(this._isHandlingRollInput);
						this._visual.ShowBurnGizmo(false);
						this._visual.ShowAltitudeGizmo(false);
						this._visual.ShowLateralGizmo(false);
						this._visual.ShowMovementGizmo(false, false);
						return;
					}
					if (!this.IsHandlingRotationInput && this._wasDragStartedThisFrame)
					{
						if (this._isHandlingBurnInput)
						{
							this._visual.ShowBurnHighlight(true);
							return;
						}
						if (this._isHandlingAltitudeInput)
						{
							this._visual.ShowAltitudeGizmoHighlight(true);
							return;
						}
						if (this._isHandlingLateralInput)
						{
							this._visual.ShowLateralGizmoHighlight(true);
							return;
						}
						this._visual.ShowMovementGizmo(true, true);
						return;
					}
					else if (this._wasDragEndedThisFrame)
					{
						this._visual.ShowYawGizmo(false);
						this._visual.ShowYawGizmoHighlight(false);
						this._visual.ShowPitchGizmo(false);
						this._visual.ShowPitchGizmoHighlight(false);
						this._visual.ShowRollGizmo(false);
						this._visual.ShowRollGizmoHighlight(false);
						this._visual.ShowBurnGizmo(false);
						this._visual.ShowBurnHighlight(false);
						this._visual.ShowAltitudeGizmo(false);
						this._visual.ShowAltitudeGizmoHighlight(false);
						this._visual.ShowLateralGizmo(false);
						this._visual.ShowLateralGizmoHighlight(false);
						this._visual.ShowMovementGizmo(false, false);
						this._visual.LockMovementGizmoRotation(false);
						this._wasDragEndedThisFrame = false;
					}
				}
			}
		}

		// Token: 0x06006088 RID: 24712 RVA: 0x002CD020 File Offset: 0x002CB220
		private void UpdateInputVisuals(bool isYawPressed, bool isPitchPressed, bool isAltitudePressed, bool isLateralPressed, bool isBurnPressed, bool isRollPressed)
		{
			if ((this.IsPositionallyLocked && this._visual._isPlacementWaypoint) || this.IsSystemFailureLocked)
			{
				return;
			}
			bool flag = !isYawPressed && isPitchPressed;
			bool flag2 = !isYawPressed && !flag && isRollPressed;
			bool flag3 = !isYawPressed && !flag && !flag2 && isBurnPressed;
			bool flag4 = !isYawPressed && !flag && !flag2 && !flag3 && isAltitudePressed;
			bool flag5 = !isYawPressed && !flag && !flag2 && !flag3 && !isAltitudePressed && isLateralPressed;
			bool flag6 = !isYawPressed && !flag && !flag2 && !flag3 && !flag4 && !flag5;
			if (isYawPressed)
			{
				this._visual.ShowYawGizmo(true);
			}
			else
			{
				this._visual.ShowYawGizmo(false);
			}
			if (flag)
			{
				this._visual.ShowPitchGizmo(true);
			}
			else
			{
				this._visual.ShowPitchGizmo(false);
			}
			if (flag2)
			{
				this._visual.ShowRollGizmo(true);
			}
			else
			{
				this._visual.ShowRollGizmo(false);
			}
			if (flag3 && !this._isDvLocked)
			{
				this._visual.ShowBurnGizmo(true);
			}
			else
			{
				this._visual.ShowBurnGizmo(false);
			}
			if (flag4 && !this._isDvLocked)
			{
				this._visual.ShowAltitudeGizmo(true);
			}
			else
			{
				this._visual.ShowAltitudeGizmo(false);
			}
			if (flag5 && !this._isDvLocked)
			{
				this._visual.ShowLateralGizmo(true);
			}
			else
			{
				this._visual.ShowLateralGizmo(false);
			}
			if (flag6 && !this._isDvLocked)
			{
				this._visual.ShowMovementGizmo(true, this._isHandlingDragInput);
				return;
			}
			this._visual.ShowMovementGizmo(false, false);
		}

		// Token: 0x06006089 RID: 24713 RVA: 0x002CD1A8 File Offset: 0x002CB3A8
		public void ClearGizmoVisuals()
		{
			this._visual.ShowYawGizmo(false);
			this._visual.ShowPitchGizmo(false);
			this._visual.ShowRollGizmo(false);
			this._visual.ShowBurnGizmo(false);
			this._visual.ShowAltitudeGizmo(false);
			this._visual.ShowLateralGizmo(false);
			this._visual.ShowMovementGizmo(false, false);
		}

		// Token: 0x0600608A RID: 24714 RVA: 0x002CD20A File Offset: 0x002CB40A
		private bool IsWaypointScaleUpdateRequired()
		{
			return this._shouldUpdateWaypointScale || this._lastCameraPosition != this._combatCameraTransform.position;
		}

		// Token: 0x0600608B RID: 24715 RVA: 0x002CD22C File Offset: 0x002CB42C
		public void ProcessInput()
		{
			if (this._lastUpdateFrame != TIFrameCounter.FrameCount)
			{
				if (!this.IsInputLocked)
				{
					this.DetectInput();
					this.ResolveInput();
					this.ResolveInput();
				}
				this._lastUpdateFrame = TIFrameCounter.FrameCount;
			}
		}

		// Token: 0x0600608C RID: 24716 RVA: 0x002CD260 File Offset: 0x002CB460
		private void DetectInput()
		{
			if (this._waypoint.PadlockEnabled)
			{
				return;
			}
			if (this._waypoint.AllStopEnabled)
			{
				return;
			}
			if (this._waypoint.MatchVelocityEnabled)
			{
				return;
			}
			if (this._waypoint.DefensiveManueversEnabled)
			{
				return;
			}
			if (!this._visual.isPlayerWaypoint)
			{
				return;
			}
			bool mouseButton = Input.GetMouseButton(0);
			bool mouseButtonDown = Input.GetMouseButtonDown(0);
			bool mouseButtonUp = Input.GetMouseButtonUp(0);
			bool mouseButtonUp2 = Input.GetMouseButtonUp(1);
			bool flag = TIInputManager.IsHotkeyTriggered(TIInputManager.altitudeControl, TIInputManager.KeyPressMode.Continous);
			bool flag2 = TIInputManager.IsHotkeyTriggered(TIInputManager.lateralControl, TIInputManager.KeyPressMode.Continous);
			bool flag3 = TIInputManager.IsHotkeyTriggered(TIInputManager.burnControl, TIInputManager.KeyPressMode.Continous);
			bool flag4 = TIInputManager.IsHotkeyTriggered(TIInputManager.yawControl, TIInputManager.KeyPressMode.Continous);
			bool flag5 = TIInputManager.IsHotkeyTriggered(TIInputManager.pitchControl, TIInputManager.KeyPressMode.Continous);
			bool flag6 = TIInputManager.IsHotkeyTriggered(TIInputManager.rollControl, TIInputManager.KeyPressMode.Continous);
			GameControl.spaceCombat.SetWaypointDragging(mouseButton);
			if (!this._isDvLocked)
			{
				this.EvaluateForDragInput(mouseButton, mouseButtonDown, mouseButtonUp, flag, flag2, flag3);
				this.EvaluateForRotationInput(mouseButton, flag4, flag5, flag6);
			}
			this.EvaluateForResetInput(mouseButtonUp2);
			bool flag7 = false;
			if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
			{
				using (List<CombatShipController>.Enumerator enumerator = GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.ShipState == this._shipState)
						{
							flag7 = true;
							break;
						}
					}
				}
			}
			if (!flag7 && mouseButtonDown)
			{
				GameControl.spaceCombat.combatHUD.ClearGroupSelect();
			}
			this.UpdateInputVisuals(flag4, flag5, flag, flag2, flag3, flag6);
			if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0 && flag7)
			{
				foreach (CombatShipController combatShipController in GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips)
				{
					if (combatShipController.ShipState != this._shipState)
					{
						WaypointController waypointControllerByColor = combatShipController._waypointNavigationController.GetWaypointControllerByColor(this.BaseColorIndex);
						if (waypointControllerByColor != null)
						{
							waypointControllerByColor.UpdateInputVisuals(flag4, flag5, flag, flag2, flag3, flag6);
						}
					}
				}
			}
		}

		// Token: 0x0600608D RID: 24717 RVA: 0x002CD498 File Offset: 0x002CB698
		private void EvaluateForDragInput(bool isMouseLeftPressed, bool isMouseLeftPressedThisFrame, bool isMouseLeftReleased, bool isAltitudePressed, bool isLateralPressed, bool isBurnPressed)
		{
			bool flag = isAltitudePressed && isMouseLeftPressed;
			bool flag2 = isLateralPressed && isMouseLeftPressed;
			bool flag3 = isBurnPressed && isMouseLeftPressed;
			if (isMouseLeftPressed && !this._isHandlingDragInput && !this.IsHandlingRotationInput)
			{
				this._isHandlingDragInput = true;
				this._shouldUpdateWaypointScale = true;
				this.SetWaypointState();
				if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
				{
					foreach (CombatShipController combatShipController in GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips)
					{
						if (combatShipController.ShipState != this._shipState)
						{
							WaypointController waypointControllerByColor = combatShipController._waypointNavigationController.GetWaypointControllerByColor(this.BaseColorIndex);
							if (waypointControllerByColor != null)
							{
								waypointControllerByColor.SetWaypointState();
							}
						}
					}
				}
			}
			if (this._isHandlingDragInput)
			{
				if (flag && !this._isHandlingAltitudeInput)
				{
					this._isHandlingAltitudeInput = true;
				}
				else if (!flag && this._isHandlingAltitudeInput)
				{
					this._isHandlingAltitudeInput = false;
				}
				if (flag2 && !this._isHandlingLateralInput)
				{
					this._isHandlingLateralInput = true;
				}
				else if (!flag2 && this._isHandlingLateralInput)
				{
					this._isHandlingLateralInput = false;
				}
				if (flag3 && !this._isHandlingBurnInput)
				{
					this._isHandlingBurnInput = true;
				}
				else if (!flag3 && this._isHandlingBurnInput)
				{
					this._isHandlingBurnInput = false;
				}
			}
			if (!isMouseLeftPressed)
			{
				this._isTerminatingInput = true;
			}
			if (isMouseLeftPressedThisFrame || isMouseLeftReleased)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_WaypointMovement&Rotation", false, false);
			}
			if (isMouseLeftPressedThisFrame)
			{
				this.mouseStartDragPixelCoord = Input.mousePosition;
				this._wasDragStartedThisFrame = true;
			}
			else
			{
				this._wasDragStartedThisFrame = false;
			}
			if (isMouseLeftReleased)
			{
				this._wasDragEndedThisFrame = true;
				return;
			}
			this._wasDragEndedThisFrame = false;
		}

		// Token: 0x0600608E RID: 24718 RVA: 0x002CD63C File Offset: 0x002CB83C
		private void EvaluateForRotationInput(bool isMouseLeftPressed, bool isYawPressed, bool isPitchPressed, bool isRollPressed)
		{
			bool flag = isYawPressed && isMouseLeftPressed;
			bool flag2 = isPitchPressed && isMouseLeftPressed;
			bool flag3 = isRollPressed && isMouseLeftPressed;
			if (!flag && !flag2 && !flag3 && this.IsHandlingRotationInput)
			{
				this._isTerminatingInput = true;
			}
			if (flag && !this._isHandlingYawInput)
			{
				this._isHandlingYawInput = true;
			}
			else if (!flag && this._isHandlingYawInput)
			{
				this._isHandlingYawInput = false;
			}
			if (flag2 && !this._isHandlingPitchInput)
			{
				this._isHandlingPitchInput = true;
			}
			else if (!flag2 && this._isHandlingPitchInput)
			{
				this._isHandlingPitchInput = false;
			}
			if (flag3 && !this._isHandlingRollInput)
			{
				this._isHandlingRollInput = true;
				return;
			}
			if (!flag3 && this._isHandlingRollInput)
			{
				this._isHandlingRollInput = false;
			}
		}

		// Token: 0x0600608F RID: 24719 RVA: 0x002CD6DF File Offset: 0x002CB8DF
		private void EvaluateForResetInput(bool isMouseRightPressed)
		{
			if (isMouseRightPressed && !this.IsHandlingMovementInput && !this.IsHandlingRotationInput)
			{
				this._isHandlingResetInput = true;
			}
		}

		// Token: 0x06006090 RID: 24720 RVA: 0x002CD6FB File Offset: 0x002CB8FB
		private void ResolveInput()
		{
			if (this._isHandlingResetInput)
			{
				this.HandleResetInput();
				return;
			}
			if (this._isTerminatingInput)
			{
				this.HandleTerminateInput(false);
				return;
			}
			if (this.IsHandlingRotationInput)
			{
				this.HandleRotationInput();
				return;
			}
			if (this.IsHandlingMovementInput)
			{
				this.HandleMovementInput();
			}
		}

		// Token: 0x06006091 RID: 24721 RVA: 0x002CD73C File Offset: 0x002CB93C
		private void HandleResetInput()
		{
			this._waypoint.ResetCurrentWaypointSequence();
			this.HandleTerminateInput(false);
			if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
			{
				foreach (CombatShipController combatShipController in GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips)
				{
					if (combatShipController.ShipState != this._shipState)
					{
						WaypointController waypointControllerByColor = combatShipController._waypointNavigationController.GetWaypointControllerByColor(this.BaseColorIndex);
						if (waypointControllerByColor != null)
						{
							waypointControllerByColor._waypoint.ResetCurrentWaypointSequence();
						}
					}
				}
			}
		}

		// Token: 0x06006092 RID: 24722 RVA: 0x002CD7F0 File Offset: 0x002CB9F0
		private void HandleTerminateInput(bool forceEnd = false)
		{
			this._isHandlingDragInput = false;
			this._isHandlingYawInput = false;
			this._isHandlingPitchInput = false;
			this._isHandlingRollInput = false;
			this._isTerminatingInput = false;
			this._isHandlingResetInput = false;
			this._isHandlingAltitudeInput = false;
			this._isHandlingLateralInput = false;
			this.SetInputHandling(false);
			if (forceEnd || this._isMouseOverEndEventPending)
			{
				this.HandleOnWaypointMouseOverEnd();
			}
		}

		// Token: 0x06006093 RID: 24723 RVA: 0x002CD84D File Offset: 0x002CBA4D
		private void HandleRotationInput()
		{
			if (this._isHandlingYawInput)
			{
				this.HandleYawInput();
				return;
			}
			if (this._isHandlingPitchInput)
			{
				this.HandlePitchInput();
				return;
			}
			if (this._isHandlingRollInput)
			{
				this.HandleRollInput();
			}
		}

		// Token: 0x06006094 RID: 24724 RVA: 0x002CD87C File Offset: 0x002CBA7C
		private void HandleMovementInput()
		{
			if (this._isHandlingBurnInput)
			{
				this.HandleBurnDragInput();
				return;
			}
			if (this._isHandlingAltitudeInput)
			{
				this.HandleMovementDragInput(Vector3.right, false);
				return;
			}
			if (this._isHandlingLateralInput)
			{
				this.HandleMovementDragInput(Vector3.forward, false);
				return;
			}
			if (this._isHandlingDragInput)
			{
				this.HandleMovementDragInput(Vector3.up, false);
			}
		}

		// Token: 0x06006095 RID: 24725 RVA: 0x002CD8D8 File Offset: 0x002CBAD8
		private void HandleYawInput()
		{
			this.SetInputHandling(true);
			if (Input.GetAxis("Mouse X") != 0f)
			{
				Vector3 vector = ((this._cachedState.Rotation.eulerAngles.x < 90f || this._cachedState.Rotation.eulerAngles.x > 270f) ? (this._cachedState.Rotation * Vector3.down) : (this._cachedState.Rotation * Vector3.up));
				Vector3 vector2 = this._cachedState.Position + this._cachedState.WorldPosition;
				Vector3 vector3 = GameControl.spaceCombat.combatGrid.CursorPositionRelativeToPlaneAt(vector2, vector, Input.mousePosition);
				Vector3 vector4 = vector3 - vector2;
				float num = Vector3.SignedAngle(Vector3.ProjectOnPlane(this._cachedState.Rotation * Vector3.forward, vector), vector4, vector);
				Quaternion quaternion = ((num != 0f) ? Quaternion.AngleAxis(num, vector) : Quaternion.Euler(vector4)) * this._cachedState.Rotation;
				if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
				{
					if (TIInputManager.IsShiftKeyDown)
					{
						this._waypoint.AdjustRotation(quaternion, null);
						this._waypoint.CacheWaypointOrientationRecursively();
						Debug.DrawRay(this._cachedState.Position, this._waypoint.Rotation * Vector3.forward * 100f);
					}
					else
					{
						this._waypoint.AdjustRotation(quaternion, GameControl.spaceCombat.combatHUD.GroupConstraints);
						this._waypoint.CacheWaypointOrientationRecursively();
						Debug.DrawRay(this._cachedState.Position, this._waypoint.Rotation * Vector3.forward * 100f);
					}
				}
				else
				{
					this._waypoint.AdjustRotation(quaternion, null);
					this._waypoint.CacheWaypointOrientationRecursively();
					Debug.DrawRay(this._cachedState.Position, this._waypoint.Rotation * Vector3.forward * 100f);
				}
				if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
				{
					foreach (CombatShipController combatShipController in GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips)
					{
						if (combatShipController.ShipState != this._shipState)
						{
							WaypointController waypointControllerByColor = combatShipController._waypointNavigationController.GetWaypointControllerByColor(this.BaseColorIndex);
							if (waypointControllerByColor != null && !waypointControllerByColor.IsInputLocked && !waypointControllerByColor.IsSystemFailureLocked)
							{
								if (TIInputManager.IsControlKeyDown)
								{
									vector4 = vector3 - waypointControllerByColor._cachedState.Position + waypointControllerByColor._cachedState.WorldPosition;
									num = Vector3.SignedAngle(Vector3.ProjectOnPlane(waypointControllerByColor._cachedState.Rotation * Vector3.forward, vector), vector4, vector);
									quaternion = ((num != 0f) ? Quaternion.AngleAxis(num, vector) : Quaternion.Euler(vector4)) * waypointControllerByColor._cachedState.Rotation;
									if (TIInputManager.IsShiftKeyDown)
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, null);
									}
									else
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, GameControl.spaceCombat.combatHUD.GroupConstraints);
									}
									waypointControllerByColor._waypoint.CacheWaypointOrientation();
									Debug.DrawRay(this._cachedState.Position, waypointControllerByColor._waypoint.Rotation * Vector3.forward * 100f);
								}
								else
								{
									if (TIInputManager.IsShiftKeyDown)
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, null);
									}
									else
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, GameControl.spaceCombat.combatHUD.GroupConstraints);
									}
									waypointControllerByColor._waypoint.CacheWaypointOrientation();
									Debug.DrawRay(this._cachedState.Position, waypointControllerByColor._waypoint.Rotation * Vector3.forward * 100f);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06006096 RID: 24726 RVA: 0x002CDD28 File Offset: 0x002CBF28
		private void HandlePitchInput()
		{
			this.SetInputHandling(true);
			if (Input.GetAxis("Mouse X") != 0f)
			{
				Vector3 vector = ((this._cachedState.Rotation.eulerAngles.y < 90f || this._cachedState.Rotation.eulerAngles.y > 270f) ? (this._cachedState.Rotation * Vector3.left) : (this._cachedState.Rotation * Vector3.right));
				Vector3 vector2 = this._cachedState.Position + this._cachedState.WorldPosition;
				Vector3 vector3 = GameControl.spaceCombat.combatGrid.CursorPositionRelativeToPlaneAt(vector2, vector, Input.mousePosition);
				Vector3 vector4 = vector3 - vector2;
				float num = Vector3.SignedAngle(Vector3.ProjectOnPlane(this._cachedState.Rotation * Vector3.forward, vector), vector4, vector);
				Quaternion quaternion = ((num != 0f) ? Quaternion.AngleAxis(num, vector) : Quaternion.Euler(vector4)) * this._cachedState.Rotation;
				if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
				{
					if (TIInputManager.IsShiftKeyDown)
					{
						this._waypoint.AdjustRotation(quaternion, null);
						this._waypoint.CacheWaypointOrientationRecursively();
						Debug.DrawRay(this._cachedState.Position, this._waypoint.Rotation * Vector3.forward * 100f);
					}
					else
					{
						this._waypoint.AdjustRotation(quaternion, GameControl.spaceCombat.combatHUD.GroupConstraints);
						this._waypoint.CacheWaypointOrientationRecursively();
						Debug.DrawRay(this._cachedState.Position, this._waypoint.Rotation * Vector3.forward * 100f);
					}
				}
				else
				{
					this._waypoint.AdjustRotation(quaternion, null);
					this._waypoint.CacheWaypointOrientationRecursively();
					Debug.DrawRay(this._cachedState.Position, this._waypoint.Rotation * Vector3.forward * 100f);
				}
				if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
				{
					foreach (CombatShipController combatShipController in GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips)
					{
						if (combatShipController.ShipState != this._shipState)
						{
							WaypointController waypointControllerByColor = combatShipController._waypointNavigationController.GetWaypointControllerByColor(this.BaseColorIndex);
							if (waypointControllerByColor != null && !waypointControllerByColor.IsInputLocked && !waypointControllerByColor.IsSystemFailureLocked)
							{
								if (TIInputManager.IsControlKeyDown)
								{
									vector4 = vector3 - waypointControllerByColor._cachedState.Position + waypointControllerByColor._cachedState.WorldPosition;
									num = Vector3.SignedAngle(Vector3.ProjectOnPlane(waypointControllerByColor._cachedState.Rotation * Vector3.forward, vector), vector4, vector);
									quaternion = ((num != 0f) ? Quaternion.AngleAxis(num, vector) : Quaternion.Euler(vector4)) * waypointControllerByColor._cachedState.Rotation;
									if (TIInputManager.IsShiftKeyDown)
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, null);
									}
									else
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, GameControl.spaceCombat.combatHUD.GroupConstraints);
									}
									waypointControllerByColor._waypoint.CacheWaypointOrientation();
									Debug.DrawRay(this._cachedState.Position, waypointControllerByColor._waypoint.Rotation * Vector3.forward * 100f);
								}
								else
								{
									if (TIInputManager.IsShiftKeyDown)
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, null);
									}
									else
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, GameControl.spaceCombat.combatHUD.GroupConstraints);
									}
									waypointControllerByColor._waypoint.CacheWaypointOrientation();
									Debug.DrawRay(this._cachedState.Position, waypointControllerByColor._waypoint.Rotation * Vector3.forward * 100f);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06006097 RID: 24727 RVA: 0x002CE178 File Offset: 0x002CC378
		private void HandleRollInput()
		{
			this.SetInputHandling(true);
			if (Input.GetAxis("Mouse X") != 0f)
			{
				Vector3 vector = this._cachedState.Rotation * ((this._cachedState.Rotation.eulerAngles.z < 90f || this._cachedState.Rotation.eulerAngles.z > 270f) ? Vector3.back : Vector3.forward);
				Vector3 vector2 = this._cachedState.Position + this._cachedState.WorldPosition;
				Vector3 vector3 = GameControl.spaceCombat.combatGrid.CursorPositionRelativeToPlaneAt(vector2, vector, Input.mousePosition);
				Vector3 vector4 = vector3 - vector2;
				float num = Vector3.SignedAngle(Vector3.ProjectOnPlane(this._cachedState.Rotation * Vector3.right, vector), vector4, vector);
				Quaternion quaternion = ((num != 0f) ? Quaternion.AngleAxis(num, vector) : Quaternion.Euler(vector4)) * this._cachedState.Rotation;
				if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
				{
					if (TIInputManager.IsShiftKeyDown)
					{
						this._waypoint.AdjustRotation(quaternion, null);
					}
					else
					{
						this._waypoint.AdjustRotation(quaternion, GameControl.spaceCombat.combatHUD.GroupConstraints);
					}
				}
				else
				{
					this._waypoint.AdjustRotation(quaternion, null);
				}
				this._waypoint.CacheWaypointOrientationRecursively();
				if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
				{
					foreach (CombatShipController combatShipController in GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips)
					{
						if (combatShipController.ShipState != this._shipState)
						{
							WaypointController waypointControllerByColor = combatShipController._waypointNavigationController.GetWaypointControllerByColor(this.BaseColorIndex);
							if (waypointControllerByColor != null && !waypointControllerByColor.IsInputLocked && !waypointControllerByColor.IsSystemFailureLocked)
							{
								if (TIInputManager.IsControlKeyDown)
								{
									vector4 = vector3 - waypointControllerByColor._cachedState.Position + waypointControllerByColor._cachedState.WorldPosition;
									num = Vector3.SignedAngle(Vector3.ProjectOnPlane(waypointControllerByColor._cachedState.Rotation * Vector3.right, vector), vector4, vector);
									quaternion = ((num != 0f) ? Quaternion.AngleAxis(num, vector) : Quaternion.Euler(vector4)) * waypointControllerByColor._cachedState.Rotation;
									if (TIInputManager.IsShiftKeyDown)
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, null);
									}
									else
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, GameControl.spaceCombat.combatHUD.GroupConstraints);
									}
									waypointControllerByColor._waypoint.CacheWaypointOrientation();
								}
								else
								{
									if (TIInputManager.IsShiftKeyDown)
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, null);
									}
									else
									{
										waypointControllerByColor._waypoint.AdjustRotation(quaternion, GameControl.spaceCombat.combatHUD.GroupConstraints);
									}
									waypointControllerByColor._waypoint.CacheWaypointOrientation();
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06006098 RID: 24728 RVA: 0x002CE4B0 File Offset: 0x002CC6B0
		private void HandleMovementDragInput(Vector3 dragPlaneNormal, bool isRelativeMovment = false)
		{
			this.SetInputHandling(true);
			Vector3 vector = this._cachedState.Position + this._cachedState.WorldPosition;
			Vector3 vector2 = GameControl.spaceCombat.combatGrid.CursorPositionRelativeToPlaneAt(vector, dragPlaneNormal, this.mouseStartDragPixelCoord);
			Vector3 vector3 = GameControl.spaceCombat.combatGrid.CursorPositionRelativeToPlaneAt(vector, dragPlaneNormal, Input.mousePosition);
			Vector3 vector4 = vector3 - vector2;
			Vector3 vector5 = this._cachedState.Position + vector4 * this._dragInputScaler;
			if (TIInputManager.IsControlKeyDown)
			{
				vector5 = vector3;
			}
			else if (TIInputManager.IsAltKeyDown)
			{
				vector5 = this._cachedState.Position - vector4;
			}
			if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
			{
				if (TIInputManager.IsShiftKeyDown)
				{
					this._waypoint.ProposePlacement(vector5, null, false, -1f);
				}
				else
				{
					this._waypoint.ProposePlacement(vector5, GameControl.spaceCombat.combatHUD.GroupConstraints, false, -1f);
				}
			}
			else
			{
				this._waypoint.ProposePlacement(vector5, null, false, -1f);
			}
			this._waypoint.CacheWaypointOrientationRecursively();
			Utilities.DebugDrawPlane(this._cachedState.Position, dragPlaneNormal, Color.green, 1f);
			Utilities.DebugDrawPoint(vector2, 0.5f, Color.red, 0f);
			Utilities.DebugDrawPoint(vector5, 0.5f, Color.green, 0f);
			Debug.DrawLine(vector2, vector5, Color.white);
			if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
			{
				foreach (CombatShipController combatShipController in GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips)
				{
					if (combatShipController.ShipState != this._shipState)
					{
						WaypointController waypointControllerByColor = combatShipController._waypointNavigationController.GetWaypointControllerByColor(this.BaseColorIndex);
						if (waypointControllerByColor != null && !waypointControllerByColor.IsInputLocked && !waypointControllerByColor.IsSystemFailureLocked && !waypointControllerByColor.IsDvLocked)
						{
							if (TIInputManager.IsControlKeyDown)
							{
								this.waypointProjectionPlane.SetNormalAndPosition(dragPlaneNormal, waypointControllerByColor._cachedState.Position);
								vector5 = this.waypointProjectionPlane.ClosestPointOnPlane(vector3);
								if (TIInputManager.IsShiftKeyDown)
								{
									waypointControllerByColor._waypoint.ProposePlacement(vector5, null, false, -1f);
								}
								else
								{
									waypointControllerByColor._waypoint.ProposePlacement(vector5, GameControl.spaceCombat.combatHUD.GroupConstraints, false, -1f);
								}
								waypointControllerByColor._waypoint.CacheWaypointOrientationRecursively();
								Utilities.DebugDrawPlane(waypointControllerByColor._cachedState.Position, dragPlaneNormal, Color.green, 1f);
								Utilities.DebugDrawPoint(vector5, 0.5f, Color.green, 0f);
								Debug.DrawLine(waypointControllerByColor._cachedState.Position, vector5, Color.white);
							}
							else if (TIInputManager.IsAltKeyDown)
							{
								this.waypointProjectionPlane.SetNormalAndPosition(dragPlaneNormal, waypointControllerByColor._cachedState.Position);
								Vector3 vector6 = this.waypointProjectionPlane.ClosestPointOnPlane(vector3);
								vector5 = waypointControllerByColor._cachedState.Position + (waypointControllerByColor._cachedState.Position - vector6);
								if (TIInputManager.IsShiftKeyDown)
								{
									waypointControllerByColor._waypoint.ProposePlacement(vector5, null, false, -1f);
								}
								else
								{
									waypointControllerByColor._waypoint.ProposePlacement(vector5, GameControl.spaceCombat.combatHUD.GroupConstraints, false, -1f);
								}
								waypointControllerByColor._waypoint.CacheWaypointOrientationRecursively();
								Utilities.DebugDrawPlane(waypointControllerByColor._cachedState.Position, dragPlaneNormal, Color.green, 1f);
								Utilities.DebugDrawPoint(vector5, 0.5f, Color.green, 0f);
								Debug.DrawLine(waypointControllerByColor._cachedState.Position, vector5, Color.white);
							}
							else
							{
								vector5 = waypointControllerByColor._cachedState.Position + vector4 * this._dragInputScaler;
								if (TIInputManager.IsShiftKeyDown)
								{
									waypointControllerByColor._waypoint.ProposePlacement(vector5, null, false, -1f);
								}
								else
								{
									waypointControllerByColor._waypoint.ProposePlacement(vector5, GameControl.spaceCombat.combatHUD.GroupConstraints, false, -1f);
								}
								waypointControllerByColor._waypoint.CacheWaypointOrientationRecursively();
								Utilities.DebugDrawPlane(waypointControllerByColor._cachedState.Position, dragPlaneNormal, Color.green, 1f);
								Utilities.DebugDrawPoint(waypointControllerByColor._cachedState.Position + vector4 * this._dragInputScaler, 0.5f, Color.green, 0f);
								Debug.DrawLine(waypointControllerByColor._cachedState.Position, waypointControllerByColor._cachedState.Position + vector4 * this._dragInputScaler, Color.white);
							}
						}
					}
				}
			}
		}

		// Token: 0x06006099 RID: 24729 RVA: 0x002CE9A4 File Offset: 0x002CCBA4
		private void HandleBurnDragInput()
		{
			this.SetInputHandling(true);
			Vector3 vector = this._cachedState.Rotation * Vector3.up;
			Vector3 vector2 = this._cachedState.Rotation * Vector3.forward;
			Vector3 vector3 = this._cachedState.Position + this._cachedState.WorldPosition;
			Vector3 vector4 = GameControl.spaceCombat.combatGrid.CursorPositionRelativeToPlaneAt(vector3, vector, this.mouseStartDragPixelCoord);
			float num = Vector3.Dot(GameControl.spaceCombat.combatGrid.CursorPositionRelativeToPlaneAt(vector3, vector, Input.mousePosition) - vector4, vector2);
			Vector3 vector5 = vector2 * num;
			Vector3 vector6 = this._cachedState.Position + vector5 * this._dragInputScaler;
			this._visual.LockMovementGizmoRotation(true);
			if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
			{
				if (TIInputManager.IsShiftKeyDown)
				{
					this._waypoint.ProposePlacement(vector6, null, true, -1f);
				}
				else
				{
					this._waypoint.ProposePlacement(vector6, GameControl.spaceCombat.combatHUD.GroupConstraints, true, -1f);
				}
			}
			else
			{
				this._waypoint.ProposePlacement(vector6, null, true, -1f);
			}
			this._waypoint.CacheWaypointOrientationRecursively();
			if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
			{
				foreach (CombatShipController combatShipController in GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips)
				{
					if (combatShipController.ShipState != this._shipState)
					{
						WaypointController waypointControllerByColor = combatShipController._waypointNavigationController.GetWaypointControllerByColor(this.BaseColorIndex);
						if (waypointControllerByColor != null && !waypointControllerByColor.IsInputLocked && !waypointControllerByColor.IsSystemFailureLocked && !waypointControllerByColor.IsDvLocked)
						{
							vector2 = waypointControllerByColor._cachedState.Rotation * Vector3.forward;
							vector5 = vector2 * num;
							vector6 = waypointControllerByColor._cachedState.Position + vector5 * this._dragInputScaler;
							if (TIInputManager.IsShiftKeyDown)
							{
								waypointControllerByColor._waypoint.ProposePlacement(vector6, null, true, -1f);
							}
							else
							{
								waypointControllerByColor._waypoint.ProposePlacement(vector6, GameControl.spaceCombat.combatHUD.GroupConstraints, true, -1f);
							}
							waypointControllerByColor._waypoint.CacheWaypointOrientationRecursively();
						}
					}
				}
			}
		}

		// Token: 0x0600609A RID: 24730 RVA: 0x002CEC48 File Offset: 0x002CCE48
		public void BeginHandleInput()
		{
			this.SetWaypointState();
			this.ToggleHighlight();
		}

		// Token: 0x0600609B RID: 24731 RVA: 0x002CEC58 File Offset: 0x002CCE58
		public void EndHandleInput()
		{
			this.ToggleHighlight();
			this.ClearGizmoVisuals();
			if (GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips.Count > 0)
			{
				foreach (CombatShipController combatShipController in GameControl.spaceCombat.combatHUD.groupSelectedFriendlyShips)
				{
					if (combatShipController.ShipState != this._shipState)
					{
						WaypointController waypointControllerByColor = combatShipController._waypointNavigationController.GetWaypointControllerByColor(this.BaseColorIndex);
						if (waypointControllerByColor != null)
						{
							waypointControllerByColor.ClearGizmoVisuals();
						}
					}
				}
			}
			GameControl.spaceCombat.SetWaypointDragging(false);
			this.HandleTerminateInput(false);
		}

		// Token: 0x0600609C RID: 24732 RVA: 0x002CED14 File Offset: 0x002CCF14
		private void ToggleHighlight()
		{
			if (!this.IsInputLocked)
			{
				this._visual.ToggleHighlight();
			}
		}

		// Token: 0x0600609D RID: 24733 RVA: 0x002CED29 File Offset: 0x002CCF29
		public void SetInputHandling(bool isActiveInputHandler)
		{
			if (this._isActiveInputHandler == isActiveInputHandler)
			{
				return;
			}
			this._isActiveInputHandler = isActiveInputHandler;
			this._visual.SetInputHandling(this._isActiveInputHandler);
			this._shouldUpdateWaypointScale = true;
		}

		// Token: 0x0600609E RID: 24734 RVA: 0x002CED54 File Offset: 0x002CCF54
		public void Destroy()
		{
			this.OnWaypointReadyForInput = null;
			this.OnWaypointEndingInput = null;
			this.OnWaypointRemovalRequested = null;
			this.RemoveListeners();
			this.RemoveVisualListeners();
			global::UnityEngine.Object.Destroy(this._visual.gameObject);
			this._visual = null;
		}

		// Token: 0x0600609F RID: 24735 RVA: 0x002CED8E File Offset: 0x002CCF8E
		public void ToggleHeightLine(bool shouldRenderHeightLine)
		{
			this._visual.ToggleHeightLine(shouldRenderHeightLine);
		}

		// Token: 0x060060A0 RID: 24736 RVA: 0x002CED9C File Offset: 0x002CCF9C
		public void ToggleWaypointDVCost(bool shouldShowDVCost)
		{
			this._visual.ToggleWaypointDVCost(shouldShowDVCost);
		}

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x060060A1 RID: 24737 RVA: 0x002CEDAA File Offset: 0x002CCFAA
		public bool showingDVText
		{
			get
			{
				return this._visual.waypointUI.showingDVText;
			}
		}

		// Token: 0x040043A2 RID: 17314
		private readonly WaypointSharedData _waypointSharedData;

		// Token: 0x040043A3 RID: 17315
		private AdjustableWaypoint _waypoint;

		// Token: 0x040043A4 RID: 17316
		private TISpaceShipState _shipState;

		// Token: 0x040043A5 RID: 17317
		public WaypointVisual _visual;

		// Token: 0x040043A6 RID: 17318
		private SpaceCombatCameraController _combatCamera;

		// Token: 0x040043A7 RID: 17319
		private Transform _combatCameraTransform;

		// Token: 0x040043A8 RID: 17320
		private Vector3 mouseStartDragPixelCoord;

		// Token: 0x040043A9 RID: 17321
		private Vector3 _lastCameraPosition;

		// Token: 0x040043AA RID: 17322
		private bool _shouldUpdateWaypointScale;

		// Token: 0x040043AB RID: 17323
		private WaypointController.WaypointState _cachedState;

		// Token: 0x040043AC RID: 17324
		private bool _isHandlingAltitudeInput;

		// Token: 0x040043AD RID: 17325
		private bool _isHandlingLateralInput;

		// Token: 0x040043AE RID: 17326
		private bool _isHandlingDragInput;

		// Token: 0x040043AF RID: 17327
		private bool _isHandlingYawInput;

		// Token: 0x040043B0 RID: 17328
		private bool _isHandlingPitchInput;

		// Token: 0x040043B1 RID: 17329
		private bool _isHandlingRollInput;

		// Token: 0x040043B2 RID: 17330
		private bool _isTerminatingInput;

		// Token: 0x040043B3 RID: 17331
		private bool _isHandlingResetInput;

		// Token: 0x040043B4 RID: 17332
		private bool _isHandlingBurnInput;

		// Token: 0x040043B5 RID: 17333
		private bool _wasDragStartedThisFrame;

		// Token: 0x040043B6 RID: 17334
		private bool _wasDragEndedThisFrame;

		// Token: 0x040043B7 RID: 17335
		private bool _isActiveInputHandler;

		// Token: 0x040043B8 RID: 17336
		private bool _isMouseOverEndEventPending;

		// Token: 0x040043B9 RID: 17337
		private int _lastUpdateFrame = -1;

		// Token: 0x040043BA RID: 17338
		private bool _isSystemFailureLocked;

		// Token: 0x040043BB RID: 17339
		private bool _isDvLocked;

		// Token: 0x040043BC RID: 17340
		private readonly float _dragInputScaler = 0.38f;

		// Token: 0x040043BD RID: 17341
		private Plane waypointProjectionPlane;

		// Token: 0x0200135C RID: 4956
		private struct WaypointState
		{
			// Token: 0x0400706C RID: 28780
			public Vector3 Position;

			// Token: 0x0400706D RID: 28781
			public Quaternion Rotation;

			// Token: 0x0400706E RID: 28782
			public Vector3 Normal;

			// Token: 0x0400706F RID: 28783
			public Vector3 WorldPosition;

			// Token: 0x04007070 RID: 28784
			public Quaternion WorldRotation;
		}
	}
}
