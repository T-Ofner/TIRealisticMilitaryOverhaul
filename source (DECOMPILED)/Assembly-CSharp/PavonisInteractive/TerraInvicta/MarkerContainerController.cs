using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200054D RID: 1357
	public class MarkerContainerController : MonoBehaviour
	{
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x0600236A RID: 9066 RVA: 0x000BB73C File Offset: 0x000B993C
		public float canvasWidth
		{
			get
			{
				return this.rectTransform.rect.width;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x0600236B RID: 9067 RVA: 0x000BB75C File Offset: 0x000B995C
		public float canvasHeight
		{
			get
			{
				return this.rectTransform.rect.height;
			}
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x000BB77C File Offset: 0x000B997C
		private void Awake()
		{
			Error.IsNull<List<MarkerController>>(this.markers);
			this.cameraMgr = World.Active.GetExistingManager<CameraManager>();
			this.mainCamera = GameControl.control.mainCamera;
			this.thisCanvas = base.GetComponent<Canvas>();
			this.thisCanvas.worldCamera = this.mainCamera;
			this.adjustedScaleMultiplier = 100f / this.canvasWidth;
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x000BB7E4 File Offset: 0x000B99E4
		private void Update()
		{
			if (this.cameraMgr.ForceVisualizationUpdate)
			{
				this.forceUpdate = true;
			}
			if (this.thisCanvas != null && (this.forceUpdate || this.cameraMgr.IsAltitudeChanging))
			{
				float newScale = this.GetNewScale();
				if (newScale != this.prevScale || this.forceUpdate)
				{
					foreach (MarkerController markerController in this.markers)
					{
						this.ScaleMarker(newScale, markerController);
					}
					this.AutoArrangeMarkers();
					this.prevScale = newScale;
					this.forceUpdate = false;
				}
			}
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x000BB89C File Offset: 0x000B9A9C
		public void Refresh()
		{
			this.forceUpdate = true;
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x000BB8A8 File Offset: 0x000B9AA8
		public void InitializeWithRegionInfo(RegionController owner, TIMapGroupVisualizerTemplate template)
		{
			this.region = owner;
			this.template = template;
			if (this.region != null && this.template != null)
			{
				this.map = this.region.mapVisualizer.transform;
			}
			this.thisCanvas.sortingOrder = template.sortingValue;
			base.gameObject.SetActive(false);
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x000BB90C File Offset: 0x000B9B0C
		protected MarkerController GetMarkerByPriority(int priority)
		{
			int num = 0;
			foreach (MarkerController markerController in this.markers)
			{
				if (markerController.gameObject != null && markerController.gameObject.activeSelf)
				{
					if (num == priority)
					{
						return markerController;
					}
					num++;
				}
			}
			return null;
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x000BB984 File Offset: 0x000B9B84
		public MarkerController ManageMarkerStack(MarkerController marker, bool delete, MarkerType mType, TIGameState location, string markerName = "", int forceIndex = -1, bool forceEmptyCreation = false)
		{
			if (delete && !forceEmptyCreation)
			{
				if (marker != null)
				{
					global::UnityEngine.Object.Destroy(marker.gameObject);
					this.RemoveMarker(marker);
					this.Refresh();
				}
				return null;
			}
			if (marker == null)
			{
				marker = this.AddMarker(forceIndex, markerName);
				marker.Initialize(mType, location);
				this.Refresh();
			}
			return marker;
		}

		// Token: 0x06002372 RID: 9074 RVA: 0x000BB9E0 File Offset: 0x000B9BE0
		protected MarkerController AddMarker(int forceIndex = -1, string markerName = "")
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.markerPrefab, base.transform, false);
			MarkerController component = gameObject.GetComponent<MarkerController>();
			int numMarkers = this.GetNumMarkers();
			if (forceIndex >= 0)
			{
				if (forceIndex > numMarkers)
				{
					forceIndex = numMarkers;
				}
				this.markers.Insert(forceIndex, component);
				gameObject.transform.SetSiblingIndex(forceIndex);
			}
			else
			{
				this.markers.Add(component);
			}
			base.gameObject.SetActive(true);
			if (markerName != string.Empty)
			{
				component.name = markerName;
			}
			return component;
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x000BBA64 File Offset: 0x000B9C64
		public void ScaleMarker(float newScale, MarkerController marker)
		{
			if (marker == null || newScale <= 0f)
			{
				return;
			}
			newScale *= marker.relativeScaling;
			marker.rectTransform.localScale = Vector3.one * newScale;
			if (marker.particleEffectsContainer != null)
			{
				marker.particleEffectsContainer.transform.localScale = Vector3.one / newScale;
			}
			if ((marker.highPriority && this.region.mapVisualizer.mapTransform.localScale.magnitude < this.template.highPriorityScaleAppearanceThreshold) || (!marker.highPriority && this.region.mapVisualizer.mapTransform.localScale.magnitude < this.template.lowPriorityScaleAppearanceThreshold))
			{
				marker.SetActive(false);
				if (marker.animating)
				{
					marker.centralIconAnimator.gameObject.SetActive(false);
					return;
				}
			}
			else
			{
				if (marker.hasModel)
				{
					if (newScale <= 1.3f && !marker.hasBeenScaled)
					{
						if (!marker.modelActive)
						{
							marker.TurnOn3dElements();
						}
						switch (marker.markerType)
						{
						case MarkerType.Army:
							newScale += 1f;
							break;
						case MarkerType.HumanLaserFacility:
						case MarkerType.HumanLaunchFacility:
							newScale += 0.2f;
							break;
						}
						marker.model.transform.localScale *= newScale * 25f;
						marker.hasBeenScaled = true;
					}
					else if (newScale > 1.3f && marker.modelActive)
					{
						marker.TurnOff3dElements();
					}
				}
				marker.SetActive(true);
				if (marker.animating && !marker.modelActive)
				{
					marker.centralIconAnimator.gameObject.SetActive(true);
				}
			}
		}

		// Token: 0x06002374 RID: 9076 RVA: 0x000BBC1B File Offset: 0x000B9E1B
		public void RemoveMarker(MarkerController marker)
		{
			this.markers.Remove(marker);
			if (this.markers.Count == 0)
			{
				base.gameObject.SetActive(false);
			}
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x000BBC43 File Offset: 0x000B9E43
		public int GetNumMarkers()
		{
			return this.GetMarkers().Count;
		}

		// Token: 0x06002376 RID: 9078 RVA: 0x000BBC50 File Offset: 0x000B9E50
		public List<MarkerController> GetMarkers()
		{
			return this.markers.Where<MarkerController>((MarkerController x) => x.gameObject.activeSelf).ToList<MarkerController>();
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x000BBC84 File Offset: 0x000B9E84
		protected void AutoArrangeMarkers()
		{
			int numMarkers = this.GetNumMarkers();
			if (numMarkers > 0)
			{
				MarkerType markerType = this.markers[0].markerType;
				if (markerType - MarkerType.Councilor > 1)
				{
					if (markerType != MarkerType.Army)
					{
						switch (markerType)
						{
						case MarkerType.RegionalStatusIcon:
						case MarkerType.OccupationMarker:
						case MarkerType.Capital:
							if (this.region.region.mapRegionTemplate.verticalRegion)
							{
								this.ArrangeInColumn_FromTop(numMarkers, 1f);
								return;
							}
							if (this.region.region.mapRegionTemplate.smallRegion)
							{
								this.ArrangeInLine(numMarkers, false);
								return;
							}
							this.ArrangeInLine_FixedPositions(3);
							return;
						case MarkerType.NavalTransport:
							break;
						case MarkerType.Org:
							this.ArrangeMultipleTypes(true);
							return;
						default:
							this.ArrangeInLine(numMarkers, false);
							return;
						}
					}
					this.ArrangeInLine(numMarkers, false);
					return;
				}
				if (this.markers.Any<MarkerController>((MarkerController x) => x.markerType == MarkerType.Org))
				{
					this.ArrangeMultipleTypes(true);
					return;
				}
				this.ArrangeInLine(numMarkers, true);
				return;
			}
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x000BBD80 File Offset: 0x000B9F80
		protected void ArrangeInColumn(int numMarkers, bool exceedCanvas = false)
		{
			MarkerController markerByPriority = this.GetMarkerByPriority(0);
			if (numMarkers % 2 == 0)
			{
				float num = markerByPriority.scaledHeight / 2f;
				float scaledHeight = markerByPriority.scaledHeight;
				for (int i = 0; i < numMarkers; i++)
				{
					MarkerController markerByPriority2 = this.GetMarkerByPriority(i);
					float num2 = num + scaledHeight * (float)(i / 2);
					if (i % 2 == 0)
					{
						num2 *= -1f;
					}
					if (Mathf.Abs(num2) > this.canvasHeight && !exceedCanvas)
					{
						markerByPriority2.MoveMarker(Vector3.zero, 0.1f);
					}
					else
					{
						Vector2 vector = new Vector2(0f, num2);
						markerByPriority2.MoveMarker(vector, 0.1f);
					}
				}
				return;
			}
			markerByPriority.MoveMarker(Vector3.zero, 0.1f);
			float scaledHeight2 = markerByPriority.scaledHeight;
			for (int j = 1; j < numMarkers; j++)
			{
				MarkerController markerByPriority3 = this.GetMarkerByPriority(j);
				float num3 = scaledHeight2 * (float)((j + 1) / 2);
				if (j % 2 == 1)
				{
					num3 *= -1f;
				}
				if (Mathf.Abs(num3) > this.canvasHeight && !exceedCanvas)
				{
					markerByPriority3.MoveMarker(Vector3.zero, 0.1f);
				}
				else
				{
					Vector2 vector2 = new Vector2(0f, num3);
					markerByPriority3.MoveMarker(vector2, 0.1f);
				}
			}
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x000BBEC0 File Offset: 0x000BA0C0
		protected void ArrangeInColumn_FromTop(int numMarkers, float offsetMultiplier = 1f)
		{
			MarkerController markerByPriority = this.GetMarkerByPriority(0);
			float num = markerByPriority.scaledHeight * offsetMultiplier;
			float num2 = markerByPriority.scaledHeight / 2f - num;
			for (int i = 0; i < numMarkers; i++)
			{
				MarkerController markerByPriority2 = this.GetMarkerByPriority(i);
				float num3 = num2 + num * (float)i;
				markerByPriority2.MoveMarker(new Vector2(0f, num3), 0f);
			}
		}

		// Token: 0x0600237A RID: 9082 RVA: 0x000BBF1C File Offset: 0x000BA11C
		protected void ArrangeMultipleTypes(bool exceedCanvas = true)
		{
			int num = this.markers.Count<MarkerController>((MarkerController x) => x.markerType == MarkerType.Councilor || x.markerType == MarkerType.AlienCouncilor);
			this.ArrangeInLine(num, exceedCanvas);
			int num2 = this.markers.Where<MarkerController>((MarkerController x) => x.markerType == MarkerType.Org).Count<MarkerController>();
			MarkerController markerByPriority = this.GetMarkerByPriority(0);
			float scaledWidth = this.markers[num].scaledWidth;
			float num3 = scaledWidth / 2f;
			int num4 = num2 / 2;
			float num5 = 0f;
			float num6 = ((num > 0) ? (-markerByPriority.scaledHeight) : 0f);
			float num7 = 0f;
			float num8 = 0f;
			for (int i = num; i < num + num2; i++)
			{
				int num9 = i - num;
				switch (num9)
				{
				case 0:
					break;
				case 1:
					num7 = 1f;
					num8 = 0f;
					break;
				case 2:
					num7 = 0f;
					num8 = 1f;
					break;
				case 3:
					num7 = 1f;
					num8 = 1f;
					break;
				default:
				{
					int num10 = num9 / 2;
					if (num10 % 2 == 1)
					{
						num7 = -1f * ((float)num10 - 3f * ((float)num10 / 2f) - 0.5f);
					}
					else
					{
						num7 = (float)num10 - 3f * ((float)num10 / 2f);
					}
					num8 = (float)(num9 % 2);
					break;
				}
				}
				num7 = num5 + num7 * scaledWidth;
				num8 = num6 + num8 * scaledWidth;
				Vector2 vector = new Vector2(num7, num8);
				this.GetMarkerByPriority(i).MoveMarker(vector, 0.1f);
			}
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x000BC0C0 File Offset: 0x000BA2C0
		protected void ArrangeInLine(int numMarkers, bool exceedCanvas = false)
		{
			MarkerController markerByPriority = this.GetMarkerByPriority(0);
			if (numMarkers % 2 == 0)
			{
				float num = markerByPriority.scaledWidth / 2f;
				float scaledWidth = markerByPriority.scaledWidth;
				for (int i = 0; i < numMarkers; i++)
				{
					MarkerController markerByPriority2 = this.GetMarkerByPriority(i);
					float num2 = num + scaledWidth * (float)(i / 2);
					if (i % 2 == 0)
					{
						num2 = -num2;
					}
					if (!exceedCanvas && Mathf.Abs(num2) > this.canvasWidth)
					{
						markerByPriority2.MoveMarker(Vector3.zero, 0.1f);
					}
					else
					{
						Vector2 vector = new Vector2(num2, 0f);
						markerByPriority2.MoveMarker(vector, 0.1f);
					}
				}
				return;
			}
			markerByPriority.MoveMarker(Vector3.zero, 0.1f);
			float scaledWidth2 = markerByPriority.scaledWidth;
			for (int j = 1; j < numMarkers; j++)
			{
				MarkerController markerByPriority3 = this.GetMarkerByPriority(j);
				float num3 = scaledWidth2 * (float)((j + 1) / 2);
				if (j % 2 == 1)
				{
					num3 = -num3;
				}
				if (!exceedCanvas && Mathf.Abs(num3) > this.canvasWidth)
				{
					markerByPriority3.MoveMarker(Vector3.zero, 0.1f);
				}
				else
				{
					Vector2 vector2 = new Vector2(num3, 0f);
					markerByPriority3.MoveMarker(vector2, 0.1f);
				}
			}
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x000BC1F8 File Offset: 0x000BA3F8
		protected void ArrangeInLine_FixedPositions(int totalPossible)
		{
			float scaledWidth = this.GetMarkerByPriority(0).scaledWidth;
			float num = scaledWidth / 2f - scaledWidth;
			for (int i = 0; i < totalPossible; i++)
			{
				MarkerController markerByPriority = this.GetMarkerByPriority(i);
				if (markerByPriority != null)
				{
					float num2 = num + scaledWidth * (float)i;
					markerByPriority.MoveMarker(new Vector2(num2, 0f), 0f);
				}
			}
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x000BC258 File Offset: 0x000BA458
		protected void ArrangeInLine_FromLeft(int numMarkers, float offsetMultiplier = 1f)
		{
			MarkerController markerByPriority = this.GetMarkerByPriority(0);
			float num = markerByPriority.scaledWidth * offsetMultiplier;
			float num2 = markerByPriority.scaledWidth / 2f - num;
			for (int i = 0; i < numMarkers; i++)
			{
				MarkerController markerByPriority2 = this.GetMarkerByPriority(i);
				float num3 = num2 + num * (float)i;
				markerByPriority2.MoveMarker(new Vector2(num3, 0f), 0f);
			}
		}

		// Token: 0x0600237E RID: 9086 RVA: 0x000BC2B2 File Offset: 0x000BA4B2
		public float GetNewScale()
		{
			return Mathf.Clamp(this.adjustedScaleMultiplier * this.DistanceForCamera(), 1f, 3f);
		}

		// Token: 0x0600237F RID: 9087 RVA: 0x000BC2D0 File Offset: 0x000BA4D0
		public float DistanceForCamera()
		{
			float magnitude = (base.transform.position - this.map.position).magnitude;
			return (this.mainCamera.transform.position - this.map.position).magnitude - magnitude;
		}

		// Token: 0x06002380 RID: 9088 RVA: 0x000BC32B File Offset: 0x000BA52B
		public void InitializeGeoscapeModel(MarkerController marker, string assetPath)
		{
			if (marker != null)
			{
				marker.cachedModel = GameControl.assetLoader.LoadAsset<GameObject>(assetPath);
				marker.SetMarkerModel(null);
			}
		}

		// Token: 0x04001A50 RID: 6736
		public GameObject markerPrefab;

		// Token: 0x04001A51 RID: 6737
		public Canvas thisCanvas;

		// Token: 0x04001A52 RID: 6738
		public RectTransform rectTransform;

		// Token: 0x04001A53 RID: 6739
		private RegionController region;

		// Token: 0x04001A54 RID: 6740
		private TIMapGroupVisualizerTemplate template;

		// Token: 0x04001A55 RID: 6741
		private Camera mainCamera;

		// Token: 0x04001A56 RID: 6742
		[SerializeField]
		private Transform map;

		// Token: 0x04001A57 RID: 6743
		[SerializeField]
		private List<MarkerController> markers;

		// Token: 0x04001A58 RID: 6744
		private const float minScale = 1f;

		// Token: 0x04001A59 RID: 6745
		private const float maxScale = 3f;

		// Token: 0x04001A5A RID: 6746
		private const float iconTimeToSettle = 0.1f;

		// Token: 0x04001A5B RID: 6747
		private const float scaleMultiplier = 100f;

		// Token: 0x04001A5C RID: 6748
		public const float modelScaleFactor = 25f;

		// Token: 0x04001A5D RID: 6749
		public const float armyModelScaleAdjust = 1f;

		// Token: 0x04001A5E RID: 6750
		public const float launchFacilityScaleAdjust = 0.2f;

		// Token: 0x04001A5F RID: 6751
		public const float cameraModelLoadThreshold = 1.3f;

		// Token: 0x04001A60 RID: 6752
		private CameraManager cameraMgr;

		// Token: 0x04001A61 RID: 6753
		private float prevScale;

		// Token: 0x04001A62 RID: 6754
		private bool forceUpdate;

		// Token: 0x04001A63 RID: 6755
		public float adjustedScaleMultiplier;
	}
}
