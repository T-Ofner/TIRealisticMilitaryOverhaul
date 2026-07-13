using System;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Systems;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using TMPro;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.UI.Debug
{
	// Token: 0x02000924 RID: 2340
	public class CameraDebugging : MonoBehaviour
	{
		// Token: 0x0600593C RID: 22844 RVA: 0x0028D77C File Offset: 0x0028B97C
		private void Awake()
		{
			this.cameraManager = World.Active.GetExistingManager<CameraManager>();
			this.selection = World.Active.GetExistingManager<SpaceObjectSelection>();
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
		}

		// Token: 0x0600593D RID: 22845 RVA: 0x0028D7B0 File Offset: 0x0028B9B0
		private void Update()
		{
			this.LOD.SetText("LOD: " + this.LODText());
			this.Position.SetText("POS: " + this.cameraManager.Position.ToString());
			this.Focus.SetText("FOC: " + this.FocusName());
			this.Spherical.SetText("SPH: " + this.SVectorText(this.cameraManager.Spherical));
			this.FocusRotation.SetText("FROT: " + this.FocusRotationText());
			this.WorldScale.SetText(string.Format("SCALE: {0:e2}", this.cameraManager.WorldScale));
			this.SurfacePosition.SetText("SURF: " + this.SurfacePositionText());
		}

		// Token: 0x0600593E RID: 22846 RVA: 0x0028D8A4 File Offset: 0x0028BAA4
		private string SurfacePositionText()
		{
			SurfacePosition surfacePosition = this.cameraManager.SurfacePosition;
			return string.Format("Lat: {0}, Lng: {1}", surfacePosition.Lat, surfacePosition.Lng);
		}

		// Token: 0x0600593F RID: 22847 RVA: 0x0028D8E0 File Offset: 0x0028BAE0
		private string LODText()
		{
			switch (this.cameraManager.LOD)
			{
			case CameraManagerLOD.Vessel:
				return "Vessel";
			case CameraManagerLOD.Surface:
				return "Surface";
			case CameraManagerLOD.PlanetSystem:
				return "PlanetSystem";
			case CameraManagerLOD.SolarSystem:
				return "SolarSystem";
			default:
				return string.Empty;
			}
		}

		// Token: 0x06005940 RID: 22848 RVA: 0x0028D930 File Offset: 0x0028BB30
		private string FocusName()
		{
			if (this.selection.HasSelection)
			{
				return this.selection.ObjectSelected.GetComponent<SpaceObjectController>().spaceObjectState.displayName;
			}
			return "No Focus";
		}

		// Token: 0x06005941 RID: 22849 RVA: 0x0028D960 File Offset: 0x0028BB60
		private string FocusRotationText()
		{
			if (!this.selection.HasSelection)
			{
				return string.Empty;
			}
			if (this.selection.ObjectSelected.Has<SpaceBodyRotationComponent>())
			{
				SpaceObject value = this.selection.ObjectSelected.GetComponent<SpaceObjectComponent>().Value;
				SpaceBodyRotation value2 = this.selection.ObjectSelected.GetComponent<SpaceBodyRotationComponent>().Value;
				return (SpaceBodyRotating.GetSurfaceRotation(ref value, ref value2, this.gameTime.currentTime.ExportTime()) * 57.29577951308232).ToString();
			}
			return string.Empty;
		}

		// Token: 0x06005942 RID: 22850 RVA: 0x0028D9F0 File Offset: 0x0028BBF0
		private string SVectorText(SVector3d v)
		{
			return string.Format("A: {0}, P: {1}, R: {2:e2}", v.azimuth * 57.29577951308232, v.polar * 57.29577951308232, v.radius);
		}

		// Token: 0x04004037 RID: 16439
		public TMP_Text LOD;

		// Token: 0x04004038 RID: 16440
		public TMP_Text Focus;

		// Token: 0x04004039 RID: 16441
		public TMP_Text Position;

		// Token: 0x0400403A RID: 16442
		public TMP_Text Spherical;

		// Token: 0x0400403B RID: 16443
		public TMP_Text FocusRotation;

		// Token: 0x0400403C RID: 16444
		public TMP_Text WorldScale;

		// Token: 0x0400403D RID: 16445
		public TMP_Text SurfacePosition;

		// Token: 0x0400403E RID: 16446
		private CameraManager cameraManager;

		// Token: 0x0400403F RID: 16447
		private SpaceObjectSelection selection;

		// Token: 0x04004040 RID: 16448
		private GameTimeManager gameTime;
	}
}
