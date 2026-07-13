using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Vectrosity;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009F2 RID: 2546
	public class WaypointVisual : MonoBehaviour
	{
		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x0600613B RID: 24891 RVA: 0x002D3118 File Offset: 0x002D1318
		private float PlayerScaleModifier
		{
			get
			{
				if (!this.isPlayerWaypoint)
				{
					return 0.5f;
				}
				return 1f;
			}
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x0600613C RID: 24892 RVA: 0x002D312D File Offset: 0x002D132D
		private float CoreWaypointScaleModifier
		{
			get
			{
				if (!this._isCoreWaypoint)
				{
					return 0.8f;
				}
				return 1f;
			}
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x0600613D RID: 24893 RVA: 0x002D3144 File Offset: 0x002D1344
		// (remove) Token: 0x0600613E RID: 24894 RVA: 0x002D317C File Offset: 0x002D137C
		public event Action OnWaypointMouseOverBegin;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x0600613F RID: 24895 RVA: 0x002D31B4 File Offset: 0x002D13B4
		// (remove) Token: 0x06006140 RID: 24896 RVA: 0x002D31EC File Offset: 0x002D13EC
		public event Action OnWaypointMouseOverEnd;

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06006141 RID: 24897 RVA: 0x002D3221 File Offset: 0x002D1421
		public bool IsOverlapping
		{
			get
			{
				return this._isOverlapping;
			}
		}

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x06006142 RID: 24898 RVA: 0x002D3229 File Offset: 0x002D1429
		public bool IsVisible
		{
			get
			{
				return this._renderer.isVisible;
			}
		}

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x06006143 RID: 24899 RVA: 0x002D3236 File Offset: 0x002D1436
		public GameObject GizmoRoot
		{
			get
			{
				return this.gizmoRoot;
			}
		}

		// Token: 0x170010AD RID: 4269
		// (set) Token: 0x06006144 RID: 24900 RVA: 0x002D323E File Offset: 0x002D143E
		public float ColorInterpolationRatio
		{
			set
			{
				this._colorInterpolationRatio = Mathf.Clamp01(value);
				this.SelectBaseColor();
				this.ShowBaseColor();
			}
		}

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x06006145 RID: 24901 RVA: 0x002D3258 File Offset: 0x002D1458
		// (set) Token: 0x06006146 RID: 24902 RVA: 0x002D3260 File Offset: 0x002D1460
		public int BaseColorIndex
		{
			get
			{
				return this._baseColorIndex;
			}
			private set
			{
				this._baseColorIndex = Mathf.Clamp(value, 1, this.colors.Count - 1);
			}
		}

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06006147 RID: 24903 RVA: 0x002D327C File Offset: 0x002D147C
		public Color BaseColor
		{
			get
			{
				return this._baseColor;
			}
		}

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06006148 RID: 24904 RVA: 0x002D3284 File Offset: 0x002D1484
		public float BaseColorAlpha
		{
			get
			{
				return this._baseColor.a;
			}
		}

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06006149 RID: 24905 RVA: 0x002D3294 File Offset: 0x002D1494
		public float ScaledRadius
		{
			get
			{
				return base.transform.localScale.magnitude;
			}
		}

		// Token: 0x0600614A RID: 24906 RVA: 0x002D32B4 File Offset: 0x002D14B4
		public static WaypointVisual Create(Transform waypointVisualPrefab, int colorIndex, Transform parent, TISpaceShipState shipState)
		{
			WaypointVisual component = global::UnityEngine.Object.Instantiate<Transform>(waypointVisualPrefab, Vector3.zero, Quaternion.identity).GetComponent<WaypointVisual>();
			component.Initialize(colorIndex, true, shipState);
			component.transform.SetParent(parent, false);
			component.transform.SetLayer(16, true);
			component.isPlayerWaypoint = true;
			component._isPlacementWaypoint = true;
			component.name = "WaypointPlacementVisual";
			return component;
		}

		// Token: 0x0600614B RID: 24907 RVA: 0x002D3314 File Offset: 0x002D1514
		public static WaypointVisual Create(IMovableWaypoint waypoint, Transform waypointVisualPrefab, int colorIndex, Transform parent, Vector3 initialForward, bool isCoreWaypoint, TISpaceShipState shipState)
		{
			WaypointVisual component = global::UnityEngine.Object.Instantiate<Transform>(waypointVisualPrefab, waypoint.Position, Quaternion.identity).GetComponent<WaypointVisual>();
			component.Initialize(colorIndex, isCoreWaypoint, shipState);
			component.transform.SetParent(parent, false);
			component.transform.SetLayer(16, true);
			component.transform.forward = initialForward;
			component.name = "WaypointPlacementVisual";
			return component;
		}

		// Token: 0x0600614C RID: 24908 RVA: 0x002D3378 File Offset: 0x002D1578
		private void Initialize(int baseColorIndex, bool isCoreWaypoint, TISpaceShipState shipState)
		{
			this._spaceCombatUiLayerMask = LayerMask.GetMask(new string[] { "Space Combat UI" });
			base.name = "WaypointPlacementVisual";
			this._heightLineRenderer = new WaypointVisual.HeightLineRenderer(base.name);
			this._renderer = base.GetComponent<Renderer>();
			base.StartCoroutine(this.SetHeightlineParent());
			this._camera = GameControl.spaceCombat.mainCamera;
			this._cameraTransform = this._camera.transform;
			this._spaceCombatCameraController = this._camera.GetComponent<SpaceCombatCameraController>();
			this.BaseColorIndex = baseColorIndex;
			this._isCoreWaypoint = isCoreWaypoint;
			this._shipState = shipState;
			this.adjustedMaxScale = this.maxScale * GameControl.spaceCombat.modelScalingFactor;
			this.SelectBaseColor();
			this.InitializeWaypointScale();
			this.InitializeWaypointColors();
			if (this.waypointUI != null)
			{
				this.waypointUI.Initialize(this, shipState);
			}
			if (baseColorIndex == 0)
			{
				base.gameObject.SetActive(false);
			}
		}

		// Token: 0x0600614D RID: 24909 RVA: 0x002D346D File Offset: 0x002D166D
		public Vector3 GetShipPosition()
		{
			if (this._shipTransform == null)
			{
				this._shipTransform = GameControl.spaceCombat.combatantLookup[this._shipState].ref_shipController.transform;
			}
			return this._shipTransform.position;
		}

		// Token: 0x0600614E RID: 24910 RVA: 0x002D34AD File Offset: 0x002D16AD
		private IEnumerator SetHeightlineParent()
		{
			yield return null;
			this._heightLineRenderer.thisT.SetParent(base.transform.parent);
			yield break;
		}

		// Token: 0x0600614F RID: 24911 RVA: 0x002D34BC File Offset: 0x002D16BC
		public void DecrementColorIndex()
		{
			this.BaseColorIndex = ((this._baseColorIndex == 1) ? (this.colors.Count - 1) : (this._baseColorIndex - 1));
			this.SelectBaseColor();
		}

		// Token: 0x06006150 RID: 24912 RVA: 0x002D34EA File Offset: 0x002D16EA
		public void SetColorIndex(int index, float colorInterpolationRatio)
		{
			this.BaseColorIndex = index;
			this.ColorInterpolationRatio = colorInterpolationRatio;
		}

		// Token: 0x06006151 RID: 24913 RVA: 0x002D34FC File Offset: 0x002D16FC
		private void SelectBaseColor()
		{
			if ((this._isCoreWaypoint && !this._isPlacementWaypoint) || this._baseColorIndex == 1)
			{
				this._baseColor = this.colors[this._baseColorIndex];
				return;
			}
			this._baseColor = Color.Lerp(this.colors[this._baseColorIndex - 1], this.colors[this._baseColorIndex], this._colorInterpolationRatio);
		}

		// Token: 0x06006152 RID: 24914 RVA: 0x002D3570 File Offset: 0x002D1770
		private void InitializeWaypointScale()
		{
			float num = this.CoreWaypointScaleModifier * this.PlayerScaleModifier;
			float num2 = 0.00875f * num;
			this._initialScale = base.transform.localScale * num2;
			this.SetInputHandling(false);
			this.UpdateWaypointScale();
		}

		// Token: 0x06006153 RID: 24915 RVA: 0x002D35B8 File Offset: 0x002D17B8
		public void UpdateWaypointScale()
		{
			Vector3 vector = this._initialScale * new Plane(this._cameraTransform.forward, this._cameraTransform.position).GetDistanceToPoint(base.transform.position);
			vector.x = Mathf.Clamp(vector.x, this.minScale, this.adjustedMaxScale);
			vector.y = Mathf.Clamp(vector.y, this.minScale, this.adjustedMaxScale);
			vector.z = Mathf.Clamp(vector.z, this.minScale, this.adjustedMaxScale);
			base.transform.localScale = vector * this._inputHandlingScaleFactor;
		}

		// Token: 0x06006154 RID: 24916 RVA: 0x002D3670 File Offset: 0x002D1870
		private void Update()
		{
			this.UpdateWaypointScale();
		}

		// Token: 0x06006155 RID: 24917 RVA: 0x002D3678 File Offset: 0x002D1878
		private void LateUpdate()
		{
			if (this._isLockRotationSet)
			{
				this.BurnGizmo.transform.rotation = this._lockRotation;
			}
			else if (this.isPlayerWaypoint)
			{
				this.MovementGizmo.transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
				this.LateralGizmo.transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
				this.AltitudeGizmo.transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
			}
			this._isOverlapping = false;
			if (this.isPlayerWaypoint && this.BaseColorIndex != 1)
			{
				foreach (Collider collider in Physics.OverlapSphere(base.transform.position, base.transform.localScale.x * this.capsuleCollider.radius * (1f - this._overlappingPercentage), this.waypointOcclusionLayermask, QueryTriggerInteraction.Collide))
				{
					ProjectileController component = collider.GetComponent<ProjectileController>();
					if (collider != this.capsuleCollider && component == null)
					{
						this._isOverlapping = true;
						return;
					}
				}
			}
		}

		// Token: 0x06006156 RID: 24918 RVA: 0x002D37A4 File Offset: 0x002D19A4
		private void InitializeWaypointColors()
		{
			this._hoverEmissionColor = this.waypointHoverColor * Mathf.LinearToGammaSpace(1f);
			this._lockedEmissionColor = this.waypointLockedColor * Mathf.LinearToGammaSpace(1f);
			if (Error.IsNull<Renderer>(this._renderer, "No Renderer Found", Array.Empty<object>()))
			{
				return;
			}
			this._emissionColorId = Shader.PropertyToID("_EmissionColor");
			this.ShowBaseColor();
		}

		// Token: 0x06006157 RID: 24919 RVA: 0x002D3818 File Offset: 0x002D1A18
		public void ShowBaseColor()
		{
			Material[] materials = this._renderer.materials;
			if (this._renderer.materials.Length == 2)
			{
				materials[1].color = this._baseColor;
				materials[0].color = this._baseColor;
				materials[0].SetColor("_Color", Color.white * this._baseColor.a * Mathf.LinearToGammaSpace(1f));
				materials[0].SetColor(this._emissionColorId, this._baseColor * Mathf.LinearToGammaSpace(1f));
			}
			else
			{
				materials[0].SetColor("_Color", Color.white * this._baseColor.a * Mathf.LinearToGammaSpace(1f));
				materials[0].SetColor(this._emissionColorId, this._baseColor * Mathf.LinearToGammaSpace(1f));
			}
			if (this.rotationAxisRenderer.Length != 0)
			{
				for (int i = 0; i < this.rotationAxisRenderer.Length; i++)
				{
					this.rotationAxisRenderer[i].material.color = this._baseColor;
				}
			}
		}

		// Token: 0x06006158 RID: 24920 RVA: 0x002D393C File Offset: 0x002D1B3C
		public void ShowHighlightColor()
		{
			Material[] materials = this._renderer.materials;
			if (this._renderer.materials.Length == 2)
			{
				materials[1].color = this.waypointHoverColor;
				materials[0].color = this.waypointHoverColor;
				materials[0].SetColor(this._emissionColorId, this._hoverEmissionColor);
				return;
			}
			materials[0].SetColor(this._emissionColorId, this._hoverEmissionColor);
		}

		// Token: 0x06006159 RID: 24921 RVA: 0x002D39AC File Offset: 0x002D1BAC
		public void ShowLockedColor()
		{
			Material[] materials = this._renderer.materials;
			if (materials.Length == 2)
			{
				materials[1].color = this.waypointLockedColor;
				materials[0].color = this.waypointLockedColor;
				materials[0].SetColor(this._emissionColorId, this.waypointLockedColor);
			}
			else
			{
				materials[0].SetColor(this._emissionColorId, this.waypointLockedColor);
			}
			if (this.rotationAxisRenderer.Length != 0)
			{
				for (int i = 0; i < this.rotationAxisRenderer.Length; i++)
				{
					this.rotationAxisRenderer[i].material.color = this.waypointLockedColor;
				}
			}
		}

		// Token: 0x0600615A RID: 24922 RVA: 0x002D3A48 File Offset: 0x002D1C48
		public void ShowSystemFailureLockedColor()
		{
			Material[] materials = this._renderer.materials;
			if (materials.Length == 2)
			{
				materials[1].color = this.waypointSystemLockedColor;
				materials[0].color = this.waypointSystemLockedColor;
				materials[0].SetColor(this._emissionColorId, this.waypointSystemLockedColor);
				return;
			}
			materials[0].SetColor(this._emissionColorId, this.waypointSystemLockedColor);
		}

		// Token: 0x0600615B RID: 24923 RVA: 0x002D3AAC File Offset: 0x002D1CAC
		public void SetInputHandling(bool isActive)
		{
			this._inputHandlingScaleFactor = this.CoreWaypointScaleModifier * this.InputScaleModifier(isActive);
		}

		// Token: 0x0600615C RID: 24924 RVA: 0x002D3AC2 File Offset: 0x002D1CC2
		private float InputScaleModifier(bool isActive)
		{
			if (!isActive)
			{
				return 1f;
			}
			return 1.5f;
		}

		// Token: 0x0600615D RID: 24925 RVA: 0x002D3AD2 File Offset: 0x002D1CD2
		public void SetRendererEnabled(bool setActive)
		{
			this._renderer.enabled = setActive;
			if (this.waypointUI != null)
			{
				this.waypointUI.ToggleVisibility(this._renderer.enabled);
			}
		}

		// Token: 0x0600615E RID: 24926 RVA: 0x002D3B04 File Offset: 0x002D1D04
		public void ToggleRenderer()
		{
			this._renderer.enabled = !this._renderer.enabled;
			if (this.waypointUI != null)
			{
				this.waypointUI.ToggleVisibility(this._renderer.enabled);
			}
		}

		// Token: 0x0600615F RID: 24927 RVA: 0x002D3B43 File Offset: 0x002D1D43
		public void ToggleHighlight()
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this._isHighlighted = !this._isHighlighted;
			if (this._isHighlighted)
			{
				this.ShowHighlightColor();
				return;
			}
			this.ShowBaseColor();
		}

		// Token: 0x06006160 RID: 24928 RVA: 0x002D3B72 File Offset: 0x002D1D72
		private void OnMouseEnter()
		{
			this.HandleMouseEnter();
		}

		// Token: 0x06006161 RID: 24929 RVA: 0x002D3B7A File Offset: 0x002D1D7A
		private void OnMouseExit()
		{
			this.HandleMouseExit();
		}

		// Token: 0x06006162 RID: 24930 RVA: 0x002D3B84 File Offset: 0x002D1D84
		public void HandleMouseEnter()
		{
			if (GameControl.spaceCombat.IsHandlingWaypointInput || GameControl.spaceCombat.IsDragSelecting || GameControl.spaceCombat.combatEnded || !TIInputManager.acceptingInput || TIInputManager.IsCameraMovementKeyPressed || !this._renderer.enabled)
			{
				return;
			}
			if (this._spaceCombatCameraController.IsDragging)
			{
				this._isInputHandlingDelayedForCameraDrag = true;
				return;
			}
			Action onWaypointMouseOverBegin = this.OnWaypointMouseOverBegin;
			if (onWaypointMouseOverBegin == null)
			{
				return;
			}
			onWaypointMouseOverBegin();
		}

		// Token: 0x06006163 RID: 24931 RVA: 0x002D3BF6 File Offset: 0x002D1DF6
		public void HandleMouseExit()
		{
			if (!this._isInputHandlingDelayedForCameraDrag)
			{
				Action onWaypointMouseOverEnd = this.OnWaypointMouseOverEnd;
				if (onWaypointMouseOverEnd != null)
				{
					onWaypointMouseOverEnd();
				}
			}
			this._isInputHandlingDelayedForCameraDrag = false;
		}

		// Token: 0x06006164 RID: 24932 RVA: 0x002D3C18 File Offset: 0x002D1E18
		public void SetPositionRotation(Vector3 position, Quaternion rotation)
		{
			base.transform.localPosition = position;
			base.transform.rotation = rotation;
			this._heightLineRenderer.SetRenderPosition(position);
		}

		// Token: 0x06006165 RID: 24933 RVA: 0x002D3C3E File Offset: 0x002D1E3E
		public void ToggleHeightLine(bool shouldRenderLine)
		{
			this._heightLineRenderer.ToggleRenderState(shouldRenderLine);
			if (this.isPlayerWaypoint)
			{
				this.ToggleWaypointDVCost(shouldRenderLine);
			}
		}

		// Token: 0x06006166 RID: 24934 RVA: 0x002D3C5B File Offset: 0x002D1E5B
		public void ToggleWaypointDVCost(bool shouldShow)
		{
			this.waypointUI.ToggleDVText(shouldShow);
		}

		// Token: 0x06006167 RID: 24935 RVA: 0x002D3C69 File Offset: 0x002D1E69
		public void ToggleWaypointCollisionWarning(bool shouldShow)
		{
			this.waypointUI.ToggleCollisionWarning(shouldShow);
		}

		// Token: 0x06006168 RID: 24936 RVA: 0x002D3C77 File Offset: 0x002D1E77
		public void ShowYawGizmo(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.YawRotationGizmo.gameObject.SetActive(value);
		}

		// Token: 0x06006169 RID: 24937 RVA: 0x002D3C93 File Offset: 0x002D1E93
		public void ShowYawGizmoHighlight(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.YawRotationGizmo.SetGizmoHighlight(value);
		}

		// Token: 0x0600616A RID: 24938 RVA: 0x002D3CAA File Offset: 0x002D1EAA
		public void ShowPitchGizmo(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.PitchRotationGizmo.gameObject.SetActive(value);
		}

		// Token: 0x0600616B RID: 24939 RVA: 0x002D3CC6 File Offset: 0x002D1EC6
		public void ShowPitchGizmoHighlight(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.PitchRotationGizmo.SetGizmoHighlight(value);
		}

		// Token: 0x0600616C RID: 24940 RVA: 0x002D3CDD File Offset: 0x002D1EDD
		public void ShowRollGizmo(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.RollRotationGizmo.gameObject.SetActive(value);
		}

		// Token: 0x0600616D RID: 24941 RVA: 0x002D3CF9 File Offset: 0x002D1EF9
		public void ShowRollGizmoHighlight(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.RollRotationGizmo.SetGizmoHighlight(value);
		}

		// Token: 0x0600616E RID: 24942 RVA: 0x002D3D10 File Offset: 0x002D1F10
		public void ShowMovementGizmo(bool value, bool highlight = false)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.MovementGizmo.gameObject.SetActive(value);
			this.MovementGizmo.SetGizmoHighlight(highlight);
		}

		// Token: 0x0600616F RID: 24943 RVA: 0x002D3D38 File Offset: 0x002D1F38
		public void ShowMovementInvalid(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.MovementGizmo.SetGizmoInvalid(value);
		}

		// Token: 0x06006170 RID: 24944 RVA: 0x002D3D4F File Offset: 0x002D1F4F
		public void ShowAltitudeGizmo(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.AltitudeGizmo.gameObject.SetActive(value);
		}

		// Token: 0x06006171 RID: 24945 RVA: 0x002D3D6B File Offset: 0x002D1F6B
		public void ShowAltitudeGizmoHighlight(bool highlight)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.AltitudeGizmo.SetGizmoHighlight(highlight);
		}

		// Token: 0x06006172 RID: 24946 RVA: 0x002D3D82 File Offset: 0x002D1F82
		public void ShowAltitudeInvalid(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.AltitudeGizmo.SetGizmoInvalid(value);
		}

		// Token: 0x06006173 RID: 24947 RVA: 0x002D3D99 File Offset: 0x002D1F99
		public void ShowLateralGizmo(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.LateralGizmo.gameObject.SetActive(value);
		}

		// Token: 0x06006174 RID: 24948 RVA: 0x002D3DB5 File Offset: 0x002D1FB5
		public void ShowLateralGizmoHighlight(bool highlight)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.LateralGizmo.SetGizmoHighlight(highlight);
		}

		// Token: 0x06006175 RID: 24949 RVA: 0x002D3DCC File Offset: 0x002D1FCC
		public void ShowLateralInvalid(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.LateralGizmo.SetGizmoInvalid(value);
		}

		// Token: 0x06006176 RID: 24950 RVA: 0x002D3DE3 File Offset: 0x002D1FE3
		public void ShowBurnGizmo(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.LockMovementGizmoRotation(value);
			this.BurnGizmo.gameObject.SetActive(value);
		}

		// Token: 0x06006177 RID: 24951 RVA: 0x002D3E06 File Offset: 0x002D2006
		public void ShowBurnHighlight(bool highlight)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.LockMovementGizmoRotation(highlight);
			this.BurnGizmo.SetGizmoHighlight(highlight);
		}

		// Token: 0x06006178 RID: 24952 RVA: 0x002D3E24 File Offset: 0x002D2024
		public void ShowBurnInvalid(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			this.LockMovementGizmoRotation(value);
			this.BurnGizmo.SetGizmoInvalid(value);
		}

		// Token: 0x06006179 RID: 24953 RVA: 0x002D3E44 File Offset: 0x002D2044
		public void LockMovementGizmoRotation(bool value)
		{
			if (!this.isPlayerWaypoint)
			{
				return;
			}
			if (!this._isLockRotationSet && value)
			{
				this._lockRotation = base.transform.rotation;
				this._isLockRotationSet = true;
			}
			if (!value)
			{
				this._isLockRotationSet = false;
				this.MovementGizmo.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
				this.LateralGizmo.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
				this.AltitudeGizmo.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
			}
		}

		// Token: 0x0600617A RID: 24954 RVA: 0x002D3F05 File Offset: 0x002D2105
		public void OnDestroy()
		{
			this._heightLineRenderer.Destroy();
			this._heightLineRenderer = null;
		}

		// Token: 0x04004405 RID: 17413
		[SerializeField]
		private List<Color> colors = new List<Color>();

		// Token: 0x04004406 RID: 17414
		[SerializeField]
		private Color waypointHoverColor = Color.white;

		// Token: 0x04004407 RID: 17415
		[SerializeField]
		private Color waypointLockedColor = Color.white;

		// Token: 0x04004408 RID: 17416
		[SerializeField]
		private Color waypointSystemLockedColor = Color.white;

		// Token: 0x04004409 RID: 17417
		[SerializeField]
		private float minScale;

		// Token: 0x0400440A RID: 17418
		[SerializeField]
		private float maxScale;

		// Token: 0x0400440B RID: 17419
		private float adjustedMaxScale;

		// Token: 0x0400440C RID: 17420
		public bool isPlayerWaypoint;

		// Token: 0x0400440D RID: 17421
		[SerializeField]
		private GameObject gizmoRoot;

		// Token: 0x0400440E RID: 17422
		[SerializeField]
		private Renderer[] rotationAxisRenderer;

		// Token: 0x0400440F RID: 17423
		[SerializeField]
		private CapsuleCollider capsuleCollider;

		// Token: 0x04004410 RID: 17424
		[SerializeField]
		private LayerMask waypointOcclusionLayermask;

		// Token: 0x04004411 RID: 17425
		public WaypointUIController waypointUI;

		// Token: 0x04004412 RID: 17426
		private const string ALBEDO_COLOR = "_Color";

		// Token: 0x04004413 RID: 17427
		private const string EMISSION_COLOR = "_EmissionColor";

		// Token: 0x04004414 RID: 17428
		private const string NAME = "WaypointPlacementVisual";

		// Token: 0x04004415 RID: 17429
		private const float BASE_INITIAL_SCALING_FACTOR = 0.00875f;

		// Token: 0x04004416 RID: 17430
		private const float ACTIVE_INPUT_SCALE_MODIFIER = 1.5f;

		// Token: 0x04004417 RID: 17431
		private const float NO_INPUT_SCALE_MODIFIER = 1f;

		// Token: 0x04004418 RID: 17432
		private const float PLAYER_SCALE_MODIFIER = 1f;

		// Token: 0x04004419 RID: 17433
		private const float NON_PLAYER_SCALE_MODIFIER = 0.5f;

		// Token: 0x0400441A RID: 17434
		private const float CORE_WAYPOINT_SCALE_MODIFER = 1f;

		// Token: 0x0400441B RID: 17435
		private const float NON_CORE_WAYPOINT_SCALE_MODIFIER = 0.8f;

		// Token: 0x0400441E RID: 17438
		private Renderer _renderer;

		// Token: 0x0400441F RID: 17439
		private Camera _camera;

		// Token: 0x04004420 RID: 17440
		private Transform _cameraTransform;

		// Token: 0x04004421 RID: 17441
		private SpaceCombatCameraController _spaceCombatCameraController;

		// Token: 0x04004422 RID: 17442
		private WaypointVisual.HeightLineRenderer _heightLineRenderer;

		// Token: 0x04004423 RID: 17443
		private Vector3 _initialScale;

		// Token: 0x04004424 RID: 17444
		private int _emissionColorId;

		// Token: 0x04004425 RID: 17445
		private Color _hoverEmissionColor;

		// Token: 0x04004426 RID: 17446
		private Color _lockedEmissionColor;

		// Token: 0x04004427 RID: 17447
		private bool _isHighlighted;

		// Token: 0x04004428 RID: 17448
		private bool _isInputHandlingDelayedForCameraDrag;

		// Token: 0x04004429 RID: 17449
		private float _scalingFactor;

		// Token: 0x0400442A RID: 17450
		private float _inputHandlingScaleFactor;

		// Token: 0x0400442B RID: 17451
		private bool _isCoreWaypoint;

		// Token: 0x0400442C RID: 17452
		public bool _isPlacementWaypoint;

		// Token: 0x0400442D RID: 17453
		private bool _containsPartialWaypoint;

		// Token: 0x0400442E RID: 17454
		private TISpaceShipState _shipState;

		// Token: 0x0400442F RID: 17455
		private Transform _shipTransform;

		// Token: 0x04004430 RID: 17456
		private float _overlappingPercentage = 0.6f;

		// Token: 0x04004431 RID: 17457
		private bool _isOverlapping;

		// Token: 0x04004432 RID: 17458
		[Header("Gizmo Visuals")]
		public WaypointGizmoVisual PitchRotationGizmo;

		// Token: 0x04004433 RID: 17459
		public WaypointGizmoVisual YawRotationGizmo;

		// Token: 0x04004434 RID: 17460
		public WaypointGizmoVisual RollRotationGizmo;

		// Token: 0x04004435 RID: 17461
		public WaypointGizmoVisual MovementGizmo;

		// Token: 0x04004436 RID: 17462
		public WaypointGizmoVisual AltitudeGizmo;

		// Token: 0x04004437 RID: 17463
		public WaypointGizmoVisual LateralGizmo;

		// Token: 0x04004438 RID: 17464
		public WaypointGizmoVisual BurnGizmo;

		// Token: 0x04004439 RID: 17465
		private Quaternion _lockRotation;

		// Token: 0x0400443A RID: 17466
		private bool _isLockRotationSet;

		// Token: 0x0400443B RID: 17467
		private float _colorInterpolationRatio = 0.5f;

		// Token: 0x0400443C RID: 17468
		private int _baseColorIndex;

		// Token: 0x0400443D RID: 17469
		private Color _baseColor;

		// Token: 0x0400443E RID: 17470
		private int _spaceCombatUiLayerMask;

		// Token: 0x02001361 RID: 4961
		private class HeightLineRenderer
		{
			// Token: 0x0600902A RID: 36906 RVA: 0x0033FA20 File Offset: 0x0033DC20
			public HeightLineRenderer(string name)
			{
				WaypointVisual.HeightLineRenderer.s_lineCount++;
				string text = string.Format("{0}_{1}_{2}", name, "HeightLine", WaypointVisual.HeightLineRenderer.s_lineCount);
				this._line = new VectorLine(text, new List<Vector3>(), 1f, LineType.Continuous)
				{
					layer = LayerMask.NameToLayer("Space Combat UI"),
					color = this._defaultColor
				};
				this._line.SetWidth(0.3f);
				this._line.Draw3DAuto();
				this._line.active = false;
				this.thisT = this._line.rectTransform.transform;
				MeshRenderer component = this._line.rectTransform.gameObject.GetComponent<MeshRenderer>();
				component.receiveShadows = false;
				component.shadowCastingMode = ShadowCastingMode.Off;
				GameControl.spaceCombat.container.Add(text, this._line.rectTransform.gameObject, false, false);
			}

			// Token: 0x0600902B RID: 36907 RVA: 0x0033FB30 File Offset: 0x0033DD30
			public void SetRenderPosition(Vector3 waypointPosition)
			{
				this._line.points3.Clear();
				if (waypointPosition.y == 0f)
				{
					return;
				}
				this._line.points3.Add(waypointPosition);
				this._line.points3.Add(new Vector3(waypointPosition.x, 0f, waypointPosition.z));
				this._line.Draw3DAuto();
			}

			// Token: 0x0600902C RID: 36908 RVA: 0x0033FB9D File Offset: 0x0033DD9D
			public void ToggleRenderState(bool shouldRender)
			{
				this._line.active = shouldRender;
			}

			// Token: 0x0600902D RID: 36909 RVA: 0x0033FBAB File Offset: 0x0033DDAB
			public void Destroy()
			{
				VectorLine.Destroy(ref this._line);
			}

			// Token: 0x04007081 RID: 28801
			private const string SPACE_COMBAT_UI = "Space Combat UI";

			// Token: 0x04007082 RID: 28802
			private const string HEIGHT_LINE_RENDERER = "HeightLine";

			// Token: 0x04007083 RID: 28803
			private static int s_lineCount;

			// Token: 0x04007084 RID: 28804
			private readonly Color _defaultColor = new Color(91f, 109f, 113f, 255f);

			// Token: 0x04007085 RID: 28805
			private VectorLine _line;

			// Token: 0x04007086 RID: 28806
			public Transform thisT;
		}
	}
}
