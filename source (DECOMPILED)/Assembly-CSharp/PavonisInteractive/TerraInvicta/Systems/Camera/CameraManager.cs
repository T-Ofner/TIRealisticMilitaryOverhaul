using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Settings;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Systems.Camera
{
	// Token: 0x020009A6 RID: 2470
	[UpdateInGroup(typeof(PipelineStages.RenderStage))]
	[UpdateAfter(typeof(SpaceObjectPositioning))]
	public class CameraManager : ComponentSystem
	{
		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06005CFB RID: 23803 RVA: 0x002BD242 File Offset: 0x002BB442
		public GameObject GameObject
		{
			get
			{
				return this.unityCamera.gameObject;
			}
		}

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x06005CFC RID: 23804 RVA: 0x002BD24F File Offset: 0x002BB44F
		public Transform Transform
		{
			get
			{
				return this.GameObject.transform;
			}
		}

		// Token: 0x06005CFD RID: 23805 RVA: 0x002BD25C File Offset: 0x002BB45C
		private void CacheFocalPoint()
		{
			this.cachedFocalPoint = this.selection.spaceObjectStateSelected.controller.SpaceObject.Position;
			this.focalPointCachedFrame = TIFrameCounter.FrameCount;
			this.focalPointCachedSpaceObjectController = this.selection.SpaceObjectController;
		}

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x06005CFE RID: 23806 RVA: 0x002BD29C File Offset: 0x002BB49C
		public Vector3d FocalPoint
		{
			get
			{
				if (GameControl.loadcycle100)
				{
					TISpaceObjectState spaceObjectStateSelected = this.selection.spaceObjectStateSelected;
					if (!(((spaceObjectStateSelected != null) ? spaceObjectStateSelected.controller : null) == null))
					{
						if (this.focalPointCachedFrame != TIFrameCounter.FrameCount || this.focalPointCachedSpaceObjectController != this.selection.SpaceObjectController)
						{
							this.CacheFocalPoint();
						}
						return this.cachedFocalPoint;
					}
				}
				return Vector3d.zero;
			}
		}

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x06005CFF RID: 23807 RVA: 0x002BD306 File Offset: 0x002BB506
		// (set) Token: 0x06005D00 RID: 23808 RVA: 0x002BD330 File Offset: 0x002BB530
		public SVector3d TargetSpherical
		{
			get
			{
				if (this.UseSurfaceRotation)
				{
					return this.targetSpherical;
				}
				return CameraManager.ComputeSphericalCoordinates(this.TargetPosition, this.FocalPoint, this.SurfaceRotation);
			}
			set
			{
				if (this.UseSurfaceRotation)
				{
					this.targetSpherical = value;
					return;
				}
				Vector3d vector3d = CameraManager.ComputePosition(value, this.FocalPoint, this.SurfaceRotation);
				this.targetSpherical = CameraManager.ComputeSphericalCoordinates(vector3d, this.FocalPoint, this.SurfaceRotation);
			}
		}

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x06005D01 RID: 23809 RVA: 0x002BD378 File Offset: 0x002BB578
		// (set) Token: 0x06005D02 RID: 23810 RVA: 0x002BD380 File Offset: 0x002BB580
		public SVector3d Spherical
		{
			get
			{
				return this.spherical;
			}
			set
			{
				this.spherical = value;
				this.CachePosition();
			}
		}

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x06005D03 RID: 23811 RVA: 0x002BD38F File Offset: 0x002BB58F
		public Vector3d TargetPosition
		{
			get
			{
				return CameraManager.ComputePosition(this.targetSpherical, this.FocalPoint, this.SurfaceRotation);
			}
		}

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x06005D04 RID: 23812 RVA: 0x002BD3A8 File Offset: 0x002BB5A8
		public Vector3d Position
		{
			get
			{
				return this.cachedPosition;
			}
		}

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06005D05 RID: 23813 RVA: 0x002BD3B0 File Offset: 0x002BB5B0
		public SurfacePosition SurfacePosition
		{
			get
			{
				return new SurfacePosition
				{
					Lat = 90.0 - this.Spherical.polar * 57.29577951308232,
					Lng = this.Spherical.azimuth
				};
			}
		}

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06005D06 RID: 23814 RVA: 0x002BD400 File Offset: 0x002BB600
		public Vector3 WorldForward
		{
			get
			{
				return (Vector3)(this.FocalPoint - this.Position).normalized;
			}
		}

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x06005D07 RID: 23815 RVA: 0x002BD42B File Offset: 0x002BB62B
		// (set) Token: 0x06005D08 RID: 23816 RVA: 0x002BD433 File Offset: 0x002BB633
		public Vector3 WorldUp { get; private set; }

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x06005D09 RID: 23817 RVA: 0x002BD43C File Offset: 0x002BB63C
		public Vector3 Forward
		{
			get
			{
				return Quaternion.Inverse(this.SurfaceRotation) * this.WorldForward.XZY();
			}
		}

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x06005D0A RID: 23818 RVA: 0x002BD459 File Offset: 0x002BB659
		private bool IsTransitioningUp
		{
			get
			{
				return this.UpTransitionTimeElapsed < this.UpTransitionDuration;
			}
		}

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x06005D0B RID: 23819 RVA: 0x002BD469 File Offset: 0x002BB669
		public Vector3 Up
		{
			get
			{
				return Quaternion.Inverse(this.SurfaceRotation) * this.WorldUp.XZY();
			}
		}

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06005D0C RID: 23820 RVA: 0x002BD486 File Offset: 0x002BB686
		public Quaternion TargetLookRotation
		{
			get
			{
				return (Quaternion)Quaterniond.LookRotation(this.Forward, this.Up);
			}
		}

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06005D0D RID: 23821 RVA: 0x002BD4A8 File Offset: 0x002BB6A8
		public Quaternion BillboardRotation
		{
			get
			{
				return this.Transform.rotation;
			}
		}

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06005D0E RID: 23822 RVA: 0x002BD4B8 File Offset: 0x002BB6B8
		public bool UseSurfaceRotation
		{
			get
			{
				return (!(this.selection.spaceObjectStateSelected != null) || !(this.selection.spaceObjectStateSelected.ref_spaceBody != null) || this.selection.spaceObjectStateSelected.ref_spaceBody.isEarth || this.selection.spaceObjectStateSelected.ref_spaceBody.habSites.Any<TIHabSiteState>()) && this.LOD == CameraManagerLOD.Surface;
			}
		}

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x06005D0F RID: 23823 RVA: 0x002BD52E File Offset: 0x002BB72E
		// (set) Token: 0x06005D10 RID: 23824 RVA: 0x002BD536 File Offset: 0x002BB736
		public bool IsAnimating { get; private set; }

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x06005D11 RID: 23825 RVA: 0x002BD53F File Offset: 0x002BB73F
		public double WorldScale
		{
			get
			{
				return this.Spherical.radius / this.config.MinDistanceFromCamera;
			}
		}

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06005D12 RID: 23826 RVA: 0x002BD558 File Offset: 0x002BB758
		public Camera unityCamera
		{
			get
			{
				if (this._unityCamera == null)
				{
					this._unityCamera = Camera.main;
				}
				return this._unityCamera;
			}
		}

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06005D13 RID: 23827 RVA: 0x002BD579 File Offset: 0x002BB779
		public Transform unityCameraTransform
		{
			get
			{
				if (this._unityCameraTransform == null)
				{
					this._unityCameraTransform = this._unityCamera.transform;
				}
				return this._unityCameraTransform;
			}
		}

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x06005D14 RID: 23828 RVA: 0x002BD5A0 File Offset: 0x002BB7A0
		// (set) Token: 0x06005D15 RID: 23829 RVA: 0x002BD5A8 File Offset: 0x002BB7A8
		public bool ForceVisualizationUpdate { get; private set; }

		// Token: 0x06005D16 RID: 23830 RVA: 0x002BD5B4 File Offset: 0x002BB7B4
		protected override void OnStartRunning()
		{
			base.OnStartRunning();
			this.firstUpdateCompleted = false;
			this.lastObjectSelected = this.selection.SpaceObjectController;
			this.lastPosition = this.Position;
			this.usedSurfaceRotationLastFrame = this.UseSurfaceRotation;
			this.ForceVisualizationUpdate = true;
			CameraManager.Singleton = this;
		}

		// Token: 0x06005D17 RID: 23831 RVA: 0x002BD604 File Offset: 0x002BB804
		protected override void OnUpdate()
		{
			if (!GameControl.loadcycle100 || TIUtilities.IsInCombatMode)
			{
				return;
			}
			if (this.SelectedState == null)
			{
				this.selection.SelectObject(GameStateManager.Earth().gameObjectLink, false, false);
				return;
			}
			SpaceObjectController spaceObjectController = this.selection.SpaceObjectController;
			bool flag = ((spaceObjectController != null) ? spaceObjectController.modelLink : null) != null && (this.LOD == CameraManagerLOD.Surface || this.LOD == CameraManagerLOD.PlanetSystem) && !this.selection.SpaceObjectController.modelLink.activeSelf;
			this.ForceVisualizationUpdate = !this.firstUpdateCompleted || this.lastObjectSelected != this.selection.SpaceObjectController || flag;
			if (!this.UseSurfaceRotation && TIUtilities.IsTimeFlowing)
			{
				double num = this.targetSpherical.radius;
				double num2 = this.spherical.radius;
				if (this.lastObjectSelected != this.selection.SpaceObjectController)
				{
					num = this.lastTargetSpherical.radius;
					num2 = this.lastSpherical.radius;
				}
				Vector3d globalPositionAtTime = this.lastObjectSelected.spaceObjectState.GetGlobalPositionAtTime(TITimeState.Now());
				Vector3d vector3d = globalPositionAtTime - this.lastTargetWorldForward.normalized * num;
				this.targetSpherical = CameraManager.ComputeSphericalCoordinates(vector3d, this.FocalPoint, this.SurfaceRotation);
				Vector3d vector3d2 = globalPositionAtTime - this.lastWorldForward.normalized * num2;
				this.spherical = CameraManager.ComputeSphericalCoordinates(vector3d2, this.FocalPoint, this.SurfaceRotation);
			}
			this.HandleInput();
			this.HandleAnimations();
			this.IsAltitudeChanging = this.lastSpherical.radius != this.spherical.radius;
			if (this.IsAltitudeChanging)
			{
				this.IsAnimating = true;
			}
			this.lastObjectSelected = this.selection.SpaceObjectController;
			this.lastPosition = this.Position;
			this.lastTargetSpherical = this.targetSpherical;
			this.lastSpherical = this.spherical;
			this.lastWorldForward = this.WorldForward;
			this.lastTargetWorldForward = (Vector3)(this.FocalPoint - this.TargetPosition).normalized;
			this.lastWorldUp = ((this.UseSurfaceRotation ? this.SurfaceRotation : Quaternion.identity) * new Vector3(0f, 1f, 0f)).XZY();
			this.usedSurfaceRotationLastFrame = this.UseSurfaceRotation;
			Mood.UpdateVisualizationState(!(this.SelectedState != null) || !this.SelectedState.isEarth || this.targetSpherical.radius >= this.spherical.radius || this.LOD != CameraManagerLOD.Surface);
			this.Skybox.transform.rotation = this.SurfaceRotation * this.Transform.rotation;
			this.firstUpdateCompleted = true;
		}

		// Token: 0x06005D18 RID: 23832 RVA: 0x002BD8FC File Offset: 0x002BBAFC
		private void HandleInput()
		{
			if (!TIInputManager.IsMouseHoveringApplication || TIStandaloneInputModule.current.IsPointerOverUIGameObject())
			{
				return;
			}
			bool key = Input.GetKey(KeyCode.LeftControl);
			float num = Input.GetAxis("Mouse ScrollWheel");
			if (Input.GetKey(TIInputManager.cameraZoomIn))
			{
				num = 0.08f;
			}
			else if (Input.GetKey(TIInputManager.cameraZoomOut))
			{
				num = -0.08f;
			}
			if (UIMagnifier.IsMagnifierActive)
			{
				num = 0f;
			}
			if (num != 0f)
			{
				if (key)
				{
					num *= (float)this.config.ZoomRateSlow;
				}
				else
				{
					num *= (float)this.config.ZoomRateNormal;
				}
				num = Mathf.Clamp(num, -0.9f, 0.9f);
				if (num > 0f)
				{
					num = 1f - num;
				}
				else
				{
					num = 1f / (1f + num);
				}
				float num2 = 4f;
				if (this.LOD == CameraManagerLOD.SolarSystem)
				{
					float num3 = (float)Mathd.AngularDiameterOfPlane(this.OutermostSpaceBody.apoapsis_AU * 149597870700.0, this.Spherical.radius);
					if (num > 1f || num3 < 170f || this.LOD == CameraManagerLOD.PlanetSystem)
					{
						num2 = 7f;
					}
					else
					{
						num2 = 20f;
					}
				}
				num = Mathf.Pow(num, num2);
				double num4 = this.spherical.radius;
				if (this.selection.spaceObjectStateSelected != null)
				{
					double num5 = this.Spherical.radius - this.selection.spaceObjectStateSelected.meanRadius_m;
					num4 = this.selection.spaceObjectStateSelected.meanRadius_m + (double)num * num5;
				}
				else
				{
					num4 *= (double)num;
				}
				this.Zoom(num4, false);
				Mood.UpdateVisualizationState(false);
				if (GameControl.control.viewMgr.currentView == ViewType.PoliticalMap && this.LOD != CameraManagerLOD.Surface)
				{
					GameControl.control.viewMgr.currentView = ViewType.SolarSystem;
				}
			}
			float num6 = 0f;
			float num7 = 0f;
			if (Input.GetKey(TIInputManager.cameraUp))
			{
				num6 = -1f;
			}
			if (Input.GetKey(TIInputManager.cameraDown))
			{
				num6 = 1f;
			}
			if (Input.GetKey(TIInputManager.cameraLeft))
			{
				num7 = -1f;
			}
			if (Input.GetKey(TIInputManager.cameraRight))
			{
				num7 = 1f;
			}
			if (TIInputManager.IsRightMouseButtonDown)
			{
				num6 = -Input.GetAxis("Mouse Y");
				num7 = Input.GetAxis("Mouse X");
			}
			if (num6 != 0f || num7 != 0f)
			{
				float num8;
				if (key)
				{
					num8 = (float)this.config.DragRateSlow;
				}
				else
				{
					num8 = (float)this.config.DragRateNormal;
				}
				if (this.selection.HasSelection && this.selection.ObjectSelected.HasComponent<SpaceObjectController>())
				{
					SpaceObjectController component = this.selection.ObjectSelected.GetComponent<SpaceObjectController>();
					float num9 = 0.9599311f;
					float num10 = 2.0943952f;
					Vector3d position = this.Position;
					Vector3d focalPoint = this.FocalPoint;
					double num11 = Vector3d.Distance(in position, in focalPoint);
					float num12 = (float)(component.spaceObjectState.meanRadius_m / num11);
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					float num13 = 2f * Mathf.Asin(num12);
					float num14 = 1f - (num13 - num9) / (num10 - num9);
					num14 = Mathf.Clamp(num14, 0.1f, 1f);
					num8 *= num14;
				}
				num6 *= num8 / 50f;
				num7 *= num8 / 50f;
				this.Rotate((double)num6, (double)num7);
				Mood.UpdateVisualizationState(false);
			}
		}

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06005D19 RID: 23833 RVA: 0x002BDC4F File Offset: 0x002BBE4F
		private bool shouldBeginSelectionChangeAnimation
		{
			get
			{
				return this.lastObjectSelected != this.selection.SpaceObjectController;
			}
		}

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06005D1A RID: 23834 RVA: 0x002BDC67 File Offset: 0x002BBE67
		private bool isSelectionChangeAnimationComplete
		{
			get
			{
				return this.selectionChangeAnimationTimeElapsed >= 1f;
			}
		}

		// Token: 0x06005D1B RID: 23835 RVA: 0x002BDC7C File Offset: 0x002BBE7C
		private void HandleAnimations()
		{
			float num = Mathf.Min(Time.deltaTime, 0.1f);
			bool flag = false;
			this.ClampTargetRadius();
			float num2;
			if (this.LOD == CameraManagerLOD.SolarSystem || this.LOD == CameraManagerLOD.Surface)
			{
				num2 = 4.5f;
			}
			else
			{
				num2 = 2.5f;
			}
			double radius = this.TargetSpherical.radius;
			double num3 = 100.0;
			if (radius > 14959787292.918198)
			{
				num3 = 50000000.0;
			}
			else if (this.selection.spaceObjectStateSelected != null)
			{
				num3 = this.selection.spaceObjectStateSelected.meanRadius_m * 100.0 / GameStateManager.Earth().meanRadius_m;
				num3 = Mathd.Clamp(num3, 1.0, 100.0);
			}
			if (Mathd.Abs(this.spherical.radius - radius) > num3)
			{
				this.spherical.radius = Mathd.Lerp(this.spherical.radius, radius, (double)(num2 * num));
				flag = true;
			}
			else
			{
				Mood.UpdateVisualizationState(false);
			}
			SVector3d svector3d = this.TargetSpherical;
			while (Mathd.Abs(svector3d.azimuth - this.spherical.azimuth) > 3.141592653589793)
			{
				if (svector3d.azimuth > this.spherical.azimuth)
				{
					svector3d.azimuth -= 6.283185307179586;
				}
				else
				{
					svector3d.azimuth += 6.283185307179586;
				}
			}
			if (Mathd.Max(Mathd.Abs(this.spherical.polar - svector3d.polar), Mathd.Abs(this.spherical.azimuth - svector3d.azimuth)) > 0.0004363323129985824)
			{
				this.spherical.polar = Mathd.Lerp(this.spherical.polar, svector3d.polar, 3.5 * (double)num);
				this.spherical.azimuth = Mathd.Lerp(this.spherical.azimuth, svector3d.azimuth, 3.5 * (double)num);
				flag = true;
			}
			this.CachePosition();
			this.Transform.position = this.ScaledPosition(this.Position);
			if (this.shouldBeginSelectionChangeAnimation)
			{
				this.selectionChangeAnimationTimeElapsed = 0f;
				this.selectionChangeWorldForward = this.lastWorldForward;
				this.selectionChangeWorldUp = this.lastWorldUp;
			}
			this.selectionChangeAnimationTimeElapsed += num;
			if (this.isSelectionChangeAnimationComplete)
			{
				this.Transform.rotation = this.TargetLookRotation;
			}
			else
			{
				float num4 = Mathf.SmoothStep(0f, 1f, this.selectionChangeAnimationTimeElapsed / 1f);
				Quaternion quaternion = Quaternion.Inverse(this.SurfaceRotation);
				Vector3 vector = this.selectionChangeWorldForward.XZY();
				if (vector.magnitude == 0f)
				{
					vector = Vector3.up;
				}
				Vector3 vector2 = this.selectionChangeWorldUp.XZY();
				Quaternion quaternion2 = Quaternion.LookRotation(quaternion * vector, quaternion * vector2);
				this.Transform.rotation = Quaternion.Lerp(quaternion2, this.TargetLookRotation, num4);
				flag = true;
			}
			Vector3 vector3 = ((this.UseSurfaceRotation ? this.SurfaceRotation : Quaternion.identity) * new Vector3(0f, 1f, 0f)).XZY();
			if (this.usedSurfaceRotationLastFrame != this.UseSurfaceRotation || (!this.playTiltChangeAnimation && this.WorldUp != vector3))
			{
				this.tiltAnimationStartingWorldUp = this.WorldUp;
				this.tiltChangeAnimationTimeElapsed = 0f;
				this.playTiltChangeAnimation = true;
			}
			this.tiltChangeAnimationTimeElapsed += Time.deltaTime;
			if (this.playTiltChangeAnimation)
			{
				float num5 = Mathf.SmoothStep(0f, 1f, this.tiltChangeAnimationTimeElapsed / this.tiltChangeAnimationDuration);
				if (num5 >= 1f)
				{
					this.playTiltChangeAnimation = false;
				}
				this.WorldUp = Vector3.Lerp(this.tiltAnimationStartingWorldUp, vector3, num5);
				flag = true;
			}
			this.IsAnimating = flag;
		}

		// Token: 0x06005D1C RID: 23836 RVA: 0x002BE074 File Offset: 0x002BC274
		private void Transition(Vector3d transitionFocalPoint, Quaternion transitionRotation, bool setTargetSpherical, bool maintainTargetRadius)
		{
			Vector3d vector3d = this.lastPosition;
			this.Spherical = CameraManager.ComputeSphericalCoordinates(vector3d, this.FocalPoint, this.SurfaceRotation);
			if (setTargetSpherical)
			{
				double radius = this.targetSpherical.radius;
				this.TargetSpherical = this.Spherical;
				if (maintainTargetRadius)
				{
					this.targetSpherical.radius = radius;
				}
			}
		}

		// Token: 0x06005D1D RID: 23837 RVA: 0x002BE0CC File Offset: 0x002BC2CC
		public void OnSelectionChanged()
		{
			Vector3d vector3d = Vector3d.zero;
			Quaternion quaternion = Quaternion.identity;
			if (this.lastObjectSelected != null)
			{
				vector3d = this.lastObjectSelected.SpaceObject.Position;
				quaternion = CameraManager.ComputeSurfaceRotation(this.lastObjectSelected);
			}
			this.Transition(vector3d, quaternion, true, false);
			this.usedSurfaceRotationLastFrame = this.UseSurfaceRotation;
		}

		// Token: 0x06005D1E RID: 23838 RVA: 0x002BE128 File Offset: 0x002BC328
		public void RotateToPolarAzimuth(double polar, double azimuth)
		{
			if (Mathd.Abs(azimuth + 6.283185307179586 - this.spherical.azimuth) < Mathd.Abs(azimuth - this.spherical.azimuth))
			{
				azimuth += 6.283185307179586;
			}
			if (Mathd.Abs(azimuth - 6.283185307179586 - this.spherical.azimuth) < Mathd.Abs(azimuth - this.spherical.azimuth))
			{
				azimuth -= 6.283185307179586;
			}
			this.targetSpherical.polar = polar;
			this.targetSpherical.azimuth = azimuth;
		}

		// Token: 0x06005D1F RID: 23839 RVA: 0x002BE1C7 File Offset: 0x002BC3C7
		public void RotateToLatitudeLongitude(double latitude, double longitude)
		{
			this.RotateToPolarAzimuth((90.0 - latitude) * 0.017453292519943295, longitude * 0.017453292519943295);
		}

		// Token: 0x06005D20 RID: 23840 RVA: 0x002BE1F0 File Offset: 0x002BC3F0
		public void Rotate(double polarDelta, double azimuthDelta)
		{
			SVector3d svector3d = this.TargetSpherical;
			if (!this.UseSurfaceRotation)
			{
				svector3d = CameraManager.ComputeSphericalCoordinates(this.TargetPosition, this.FocalPoint, Quaternion.identity);
			}
			svector3d.polar += polarDelta;
			svector3d.polar = Mathd.Clamp(svector3d.polar, 0.017453292519943295, 3.12413936106985);
			svector3d.azimuth += azimuthDelta;
			SVector3d svector3d2 = svector3d;
			if (!this.UseSurfaceRotation)
			{
				svector3d2 = CameraManager.ComputeSphericalCoordinates(CameraManager.ComputePosition(svector3d2, this.FocalPoint, Quaternion.identity), this.FocalPoint, this.SurfaceRotation);
			}
			this.TargetSpherical = new SVector3d(this.TargetSpherical.radius, svector3d2.polar, svector3d2.azimuth);
		}

		// Token: 0x06005D21 RID: 23841 RVA: 0x002BE2AE File Offset: 0x002BC4AE
		public void Rotate_Degrees(double polarDelta, double azimuthDelta)
		{
			this.Rotate(polarDelta * 0.017453292519943295, azimuthDelta * 0.017453292519943295);
		}

		// Token: 0x06005D22 RID: 23842 RVA: 0x002BE2CC File Offset: 0x002BC4CC
		public void Zoom(double distance, bool isGoto = true)
		{
			if (this.targetSpherical.radius == distance)
			{
				return;
			}
			if (isGoto)
			{
				Mood.SetState(Mood.State.SDKL_Zoom);
			}
			this.targetSpherical.radius = distance;
			this.ClampTargetRadius();
		}

		// Token: 0x06005D23 RID: 23843 RVA: 0x002BE2FC File Offset: 0x002BC4FC
		private void ClampTargetRadius()
		{
			double num = 2.094395160675049;
			double num2 = 0.6108652353286743;
			double num3 = 0.0;
			if (this.selection.spaceObjectStateSelected != null)
			{
				num3 = this.selection.spaceObjectStateSelected.meanRadius_m / Mathd.Sin(num / 2.0);
			}
			double num4 = 1495978707000.0;
			if (this.OutermostSpaceBody != null)
			{
				num4 = this.OutermostSpaceBody.apoapsis_AU * 149597870700.0;
			}
			double num5 = num4 / Mathd.Sin(num2 / 2.0);
			this.targetSpherical.radius = Mathd.Clamp(this.targetSpherical.radius, num3, num5);
		}

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x06005D24 RID: 23844 RVA: 0x002BE3BC File Offset: 0x002BC5BC
		public TISpaceObjectState SelectedState
		{
			get
			{
				return this.selection.spaceObjectStateSelected;
			}
		}

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x06005D25 RID: 23845 RVA: 0x002BE3CC File Offset: 0x002BC5CC
		private TISpaceBodyState OutermostSpaceBody
		{
			get
			{
				if (this.outermostSpaceBody == null)
				{
					IEnumerable<TISpaceBodyState> enumerable = GameStateManager.IterateByClass<TISpaceBodyState>(false);
					if (enumerable.Count<TISpaceBodyState>() > 0)
					{
						this.outermostSpaceBody = enumerable.MaxBy<TISpaceBodyState, double>((TISpaceBodyState x) => x.apoapsis_AU * 149597870700.0);
					}
				}
				return this.outermostSpaceBody;
			}
		}

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x06005D26 RID: 23846 RVA: 0x002BE428 File Offset: 0x002BC628
		private float SurfaceDegrees
		{
			get
			{
				if (this.selection.spaceObjectStateSelected == null)
				{
					return 0f;
				}
				return CameraManager.GetSurfaceDegrees(this.selection.SpaceObjectController);
			}
		}

		// Token: 0x06005D27 RID: 23847 RVA: 0x002BE453 File Offset: 0x002BC653
		private static float GetSurfaceDegrees(SpaceObjectController spaceObject)
		{
			if (spaceObject == null)
			{
				return 0f;
			}
			return (float)(SpaceBodyRotating.GetSurfaceRotation(spaceObject) * 57.29577951308232);
		}

		// Token: 0x06005D28 RID: 23848 RVA: 0x002BE475 File Offset: 0x002BC675
		private void CacheSurfaceRotation()
		{
			this.cachedSurfaceRotation = this.ComputeSurfaceRotation(this.SurfaceDegrees);
			this.surfaceRotationCachedFrame = TIFrameCounter.FrameCount;
			this.surfaceRotationCachedSpaceObjectController = this.selection.SpaceObjectController;
		}

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x06005D29 RID: 23849 RVA: 0x002BE4A5 File Offset: 0x002BC6A5
		public Quaternion SurfaceRotation
		{
			get
			{
				if (this.surfaceRotationCachedFrame != TIFrameCounter.FrameCount || this.surfaceRotationCachedSpaceObjectController != this.selection.SpaceObjectController)
				{
					this.CacheSurfaceRotation();
				}
				return this.cachedSurfaceRotation;
			}
		}

		// Token: 0x06005D2A RID: 23850 RVA: 0x002BE4D8 File Offset: 0x002BC6D8
		private static Quaternion ComputeSurfaceRotation(SpaceObjectController spaceObject, float surfaceDegrees)
		{
			if (spaceObject == null)
			{
				return Quaternion.identity;
			}
			Quaternion quaternion = (Quaternion)spaceObject.SpaceObject.SpatialRotation;
			Quaternion quaternion2 = Quaternion.AngleAxis(surfaceDegrees, Vector3.up);
			return quaternion * quaternion2;
		}

		// Token: 0x06005D2B RID: 23851 RVA: 0x002BE516 File Offset: 0x002BC716
		private static Quaternion ComputeSurfaceRotation(SpaceObjectController spaceObject)
		{
			return CameraManager.ComputeSurfaceRotation(spaceObject, CameraManager.GetSurfaceDegrees(spaceObject));
		}

		// Token: 0x06005D2C RID: 23852 RVA: 0x002BE524 File Offset: 0x002BC724
		private Quaternion ComputeSurfaceRotation(float surfaceDegrees)
		{
			return CameraManager.ComputeSurfaceRotation(this.selection.SpaceObjectController, surfaceDegrees);
		}

		// Token: 0x06005D2D RID: 23853 RVA: 0x002BE538 File Offset: 0x002BC738
		private static Vector3d ComputePosition(SVector3d spherical, Vector3d focalPoint, Quaternion physicalRotation)
		{
			Vector3d xzy = (physicalRotation * new Vector3d(0f, 1f, 0f)).xzy;
			Vector3d xzy2 = (physicalRotation * new Vector3d(0f, 0f, 1f)).xzy;
			Vector3d vector3d = Vector3d.Cross(xzy, xzy2);
			Vector3d vector3d2 = Quaterniond.AngleAxis(spherical.polar * 57.29577951308232, vector3d) * xzy;
			vector3d2 = Quaterniond.AngleAxis(spherical.azimuth * 57.29577951308232, xzy) * vector3d2;
			vector3d2 *= spherical.radius;
			return focalPoint + vector3d2;
		}

		// Token: 0x06005D2E RID: 23854 RVA: 0x002BE5E3 File Offset: 0x002BC7E3
		private void CachePosition()
		{
			this.cachedPosition = CameraManager.ComputePosition(this.Spherical, this.FocalPoint, this.SurfaceRotation);
		}

		// Token: 0x06005D2F RID: 23855 RVA: 0x002BE604 File Offset: 0x002BC804
		private static SVector3d ComputeSphericalCoordinates(Vector3d position, Vector3d focalPoint, Quaternion physicalRotation)
		{
			Vector3d xzy = (physicalRotation * new Vector3d(0f, 1f, 0f)).xzy;
			Vector3d xzy2 = (physicalRotation * new Vector3d(0f, 0f, 1f)).xzy;
			double num = Vector3d.Distance(in position, in focalPoint);
			Vector3d normalized = (position - focalPoint).normalized;
			double num2 = Vector3d.Angle(in normalized, in xzy) * 0.017453292519943295;
			Vector3d vector3d = Vector3d.Dot(in normalized, in xzy) * xzy;
			Vector3d normalized2 = (normalized - vector3d).normalized;
			double num3 = Vector3d.Angle(in normalized2, in xzy2) * 0.017453292519943295;
			Vector3d vector3d2 = Vector3d.Cross(xzy, xzy2);
			if (Vector3d.Dot(in normalized, in vector3d2) < 0.0)
			{
				num3 = 6.283185307179586 - num3;
			}
			return new SVector3d(num, num2, num3);
		}

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x06005D30 RID: 23856 RVA: 0x002BE6F3 File Offset: 0x002BC8F3
		public Skybox Skybox
		{
			get
			{
				if (this._skybox == null)
				{
					this._skybox = global::UnityEngine.Object.FindObjectOfType<Skybox>();
				}
				return this._skybox;
			}
		}

		// Token: 0x06005D31 RID: 23857 RVA: 0x002BE714 File Offset: 0x002BC914
		public void SetSkybox(int variant)
		{
			this.Skybox.material = GameControl.assetLoader.LoadAsset<Material>(TemplateManager.global.skyboxes[variant]);
			this.skyboxBackdropPath = "skyboxes/Primary Skybox - Flat";
			this.skyboxBackdrop = GameControl.assetLoader.LoadAsset<Sprite>(this.skyboxBackdropPath);
		}

		// Token: 0x06005D32 RID: 23858 RVA: 0x002BE768 File Offset: 0x002BC968
		public float ScaledDistance(double distance)
		{
			distance /= this.WorldScale;
			if (distance >= this.config.LogScaleDistanceFromCamera)
			{
				distance = this.config.LogScaleDistanceFromCamera * (Mathd.Log(distance) - Mathd.Log(this.config.LogScaleDistanceFromCamera) + 1.0);
			}
			return (float)distance;
		}

		// Token: 0x06005D33 RID: 23859 RVA: 0x002BE7C0 File Offset: 0x002BC9C0
		public float3 ScaledPosition_DoNotTouchCache(Vector3d worldPoint)
		{
			Vector3d position = this.selection.spaceObjectStateSelected.controller.SpaceObject.Position;
			Quaternion quaternion = this.ComputeSurfaceRotation(this.SurfaceDegrees);
			Vector3d vector3d = worldPoint - position;
			Vector3 vector = (Vector3)(Vector3d.Normalize(vector3d) * (double)this.ScaledDistance(Vector3d.Magnitude(in vector3d))).xzy;
			return Quaternion.Inverse(quaternion) * vector;
		}

		// Token: 0x06005D34 RID: 23860 RVA: 0x002BE834 File Offset: 0x002BCA34
		public float3 ScaledPosition(Vector3d worldPoint, Vector3d focalPoint, Quaternion surfaceRotation)
		{
			Vector3d vector3d = worldPoint - focalPoint;
			Vector3 vector = (Vector3)(Vector3d.Normalize(vector3d) * (double)this.ScaledDistance(Vector3d.Magnitude(in vector3d))).xzy;
			return Quaternion.Inverse(surfaceRotation) * vector;
		}

		// Token: 0x06005D35 RID: 23861 RVA: 0x002BE881 File Offset: 0x002BCA81
		public float3 ScaledPosition(Vector3d worldPoint)
		{
			return this.ScaledPosition(worldPoint, this.FocalPoint, this.SurfaceRotation);
		}

		// Token: 0x06005D36 RID: 23862 RVA: 0x002BE896 File Offset: 0x002BCA96
		public float3 FastScaledPosition(Vector3d worldPoint)
		{
			return this.ScaledPosition(worldPoint, this.cachedFocalPoint, this.cachedSurfaceRotation);
		}

		// Token: 0x06005D37 RID: 23863 RVA: 0x002BE8AC File Offset: 0x002BCAAC
		public void ScaledPositions(Orbit orbit)
		{
			SpaceObject value = orbit.Barycenter.GetComponent<SpaceObjectComponent>().Value;
			for (int i = 0; i < orbit.WorldPoints.Length; i++)
			{
				orbit.ScaledPoints[i] = this.ScaledPosition(value.Position + (value.SpatialRotation * orbit.WorldPoints[i].xzy).xzy);
			}
		}

		// Token: 0x04004243 RID: 16963
		public CameraManagerLOD LOD = CameraManagerLOD.SolarSystem;

		// Token: 0x04004244 RID: 16964
		private Vector3d cachedFocalPoint;

		// Token: 0x04004245 RID: 16965
		private int focalPointCachedFrame;

		// Token: 0x04004246 RID: 16966
		private SpaceObjectController focalPointCachedSpaceObjectController;

		// Token: 0x04004247 RID: 16967
		private SVector3d targetSpherical;

		// Token: 0x04004248 RID: 16968
		private SVector3d lastTargetSpherical;

		// Token: 0x04004249 RID: 16969
		private SVector3d spherical;

		// Token: 0x0400424A RID: 16970
		private SVector3d lastSpherical;

		// Token: 0x0400424B RID: 16971
		private Vector3 lastWorldForward;

		// Token: 0x0400424C RID: 16972
		private Vector3 lastTargetWorldForward;

		// Token: 0x0400424D RID: 16973
		private Vector3 lastWorldUp;

		// Token: 0x0400424F RID: 16975
		private float UpTransitionDuration = 1f;

		// Token: 0x04004250 RID: 16976
		private float UpTransitionTimeElapsed;

		// Token: 0x04004251 RID: 16977
		private Vector3 transitionUp;

		// Token: 0x04004253 RID: 16979
		private Skybox _skybox;

		// Token: 0x04004254 RID: 16980
		public Sprite skyboxBackdrop;

		// Token: 0x04004255 RID: 16981
		public string skyboxBackdropPath;

		// Token: 0x04004256 RID: 16982
		private Camera _unityCamera;

		// Token: 0x04004257 RID: 16983
		private Transform _unityCameraTransform;

		// Token: 0x04004258 RID: 16984
		[Unity.Entities.Inject]
		private SpaceObjectSelection selection;

		// Token: 0x04004259 RID: 16985
		[global::Zenject.Inject]
		public CameraConfig config;

		// Token: 0x0400425A RID: 16986
		public static CameraManager Singleton;

		// Token: 0x0400425B RID: 16987
		private SpaceObjectController lastObjectSelected;

		// Token: 0x0400425C RID: 16988
		private Vector3d lastPosition;

		// Token: 0x0400425D RID: 16989
		private bool usedSurfaceRotationLastFrame;

		// Token: 0x0400425E RID: 16990
		private bool firstUpdateCompleted;

		// Token: 0x04004260 RID: 16992
		private const float selectionChangeAnimationDuration = 1f;

		// Token: 0x04004261 RID: 16993
		private float selectionChangeAnimationTimeElapsed;

		// Token: 0x04004262 RID: 16994
		private Vector3 selectionChangeWorldForward;

		// Token: 0x04004263 RID: 16995
		private Vector3 selectionChangeWorldUp;

		// Token: 0x04004264 RID: 16996
		private float tiltChangeAnimationDuration = 1f;

		// Token: 0x04004265 RID: 16997
		private float tiltChangeAnimationTimeElapsed;

		// Token: 0x04004266 RID: 16998
		private bool playTiltChangeAnimation;

		// Token: 0x04004267 RID: 16999
		private Vector3 tiltAnimationStartingWorldUp;

		// Token: 0x04004268 RID: 17000
		public bool IsAltitudeChanging;

		// Token: 0x04004269 RID: 17001
		private TISpaceBodyState outermostSpaceBody;

		// Token: 0x0400426A RID: 17002
		private Quaternion cachedSurfaceRotation;

		// Token: 0x0400426B RID: 17003
		private int surfaceRotationCachedFrame;

		// Token: 0x0400426C RID: 17004
		private SpaceObjectController surfaceRotationCachedSpaceObjectController;

		// Token: 0x0400426D RID: 17005
		private Vector3d cachedPosition;
	}
}
