using System;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.SolarSystem
{
	// Token: 0x02000998 RID: 2456
	[UpdateInGroup(typeof(PipelineStages.RenderStage))]
	[UpdateAfter(typeof(CameraManager))]
	public class SpaceObjectRenderingLOD : StrategyLayerComponentSystem
	{
		// Token: 0x06005C7E RID: 23678 RVA: 0x002B9CE0 File Offset: 0x002B7EE0
		protected override void OnUpdate()
		{
			this.politicalView = GameControl.control.viewMgr.currentView == ViewType.PoliticalMap;
			if (this.camera.ForceVisualizationUpdate || this.camera.IsAnimating || TIUtilities.IsTimeFlowing || TIUtilities.IsTimeFlowing != this.wasTimeFlowingLastFrame)
			{
				for (int i = 0; i < this.spaceObjects.Length; i++)
				{
					this.DetermineLOD(ref this.spaceObjects.Orbit[i].Value, ref this.spaceObjects.SpaceObject[i].Value, ref this.spaceObjects.LOD[i].Value, this.spaceObjects.Controller[i], this.spaceObjects.GameObject[i], this.politicalView);
				}
			}
			this.wasTimeFlowingLastFrame = TIUtilities.IsTimeFlowing;
			if (!this.selection.HasSelection)
			{
				for (int j = 0; j < this.spaceObjects.Length; j++)
				{
					this.spaceObjects.LOD[j].Value.DisplayModel = false;
					this.spaceObjects.LOD[j].Value.DisplaySurface = false;
					this.spaceObjects.LOD[j].Value.DisplaySymbol = false;
					this.spaceObjects.LOD[j].Value.DisplayOrbitTrail = false;
					this.spaceObjects.LOD[j].Value.JustPoppedIn = false;
				}
				return;
			}
			SpaceObjectLOD value = this.selection.ObjectSelected.GetComponent<SpaceObjectLODComponent>().Value;
			if (this.selection.ObjectSelected.GetComponent<SpaceObjectComponent>().Value.ObjectType == SpaceObjectType.Star)
			{
				this.camera.LOD = CameraManagerLOD.SolarSystem;
				return;
			}
			if (value.DisplaySymbol)
			{
				this.camera.LOD = CameraManagerLOD.SolarSystem;
				return;
			}
			if (value.DisplaySurface)
			{
				this.camera.LOD = (this.selection.ObjectSelected.Has<SpaceBodyRotationComponent>() ? CameraManagerLOD.Surface : CameraManagerLOD.Vessel);
				return;
			}
			if (value.DisplayModel)
			{
				this.camera.LOD = CameraManagerLOD.PlanetSystem;
				return;
			}
			this.camera.LOD = CameraManagerLOD.SolarSystem;
		}

		// Token: 0x06005C7F RID: 23679 RVA: 0x002B9F24 File Offset: 0x002B8124
		private void DetermineLOD(ref Orbit orbit, ref SpaceObject spaceObject, ref SpaceObjectLOD LOD, SpaceObjectController controller, GameObject gameObject, bool politicalView)
		{
			SpaceObjectLOD spaceObjectLOD = LOD;
			LOD.DisplayModel = this.ShouldDisplayModel(ref spaceObject, controller);
			LOD.DisplaySurface = LOD.DisplayModel && this.ShouldDisplaySurface(ref spaceObject, gameObject);
			LOD.DisplaySymbol = !LOD.DisplayModel && this.ShouldDisplaySymbol(ref spaceObject, ref orbit, controller, gameObject, false, ref LOD.DisplaySymbolName);
			LOD.DisplayOrbitTrail = this.ShouldDisplayOrbitTrail(ref spaceObject, ref LOD, ref orbit, gameObject, controller, politicalView);
			LOD.JustPoppedIn = LOD.DisplayModel && !spaceObjectLOD.DisplayModel;
		}

		// Token: 0x06005C80 RID: 23680 RVA: 0x002B9FB4 File Offset: 0x002B81B4
		private bool ShouldDisplayModel(ref SpaceObject spaceObject, SpaceObjectController controller)
		{
			switch (spaceObject.ObjectType)
			{
			case SpaceObjectType.Fleet:
			{
				if (controller.spaceObjectState.ref_fleet.landed)
				{
					return false;
				}
				Vector3d vector3d = this.camera.Position;
				return Vector3d.Distance(in vector3d, in spaceObject.Position) / controller.spaceObjectState.meanRadius_m < SpaceObjectRenderingLOD.ModelRadiusRatio;
			}
			case SpaceObjectType.Hab:
			{
				Vector3d vector3d = this.camera.Position;
				return Vector3d.Distance(in vector3d, in spaceObject.Position) / controller.spaceObjectState.meanRadius_m < SpaceObjectRenderingLOD.ModelRadiusRatio;
			}
			case SpaceObjectType.LagrangePoint:
				return false;
			default:
			{
				Vector3d vector3d = this.camera.Position;
				double num = Vector3d.Distance(in vector3d, in spaceObject.Position);
				double num2 = controller.spaceObjectState.GetAngularDiameter(num);
				if (controller.spaceObjectState.isSpaceBodyState)
				{
					num2 *= (double)controller.spaceObjectState.ref_spaceBody.template.angularDiameterMultiplier;
				}
				if (num2 < 0.10000000149011612)
				{
					return false;
				}
				double num3 = (double)(Vector3.Distance(controller.symbolController.transform.position, this.camera.Transform.position) * 45f / 100000f);
				float scaleSize = controller.symbolController.scaleSize;
				double num4 = num3 * (double)scaleSize * (double)0.85f * (double)controller.symbolController.buttonImage.rectTransform.rect.height / (double)2f;
				float num5 = Vector3.Distance(this.camera.unityCamera.transform.position, controller.symbolController.transform.position);
				float num6 = (float)Mathd.AngularDiameterOfPlane(num4, (double)num5);
				return num2 > (double)num6;
			}
			}
		}

		// Token: 0x06005C81 RID: 23681 RVA: 0x002BA154 File Offset: 0x002B8354
		private bool ShouldDisplaySurface(ref SpaceObject spaceObject, GameObject gameObject)
		{
			if (this.selection.ObjectSelected != gameObject)
			{
				return false;
			}
			if (this.camera.IsAnimating && this.camera.TargetSpherical.radius / spaceObject.MeanRadius > SpaceObjectRenderingLOD.MapRadiusRatio)
			{
				return false;
			}
			Vector3d vector3d = this.camera.Position - spaceObject.Position;
			return Vector3d.Magnitude(in vector3d) / spaceObject.MeanRadius < SpaceObjectRenderingLOD.MapRadiusRatio || (GeneralControlsController.UIPlayerInTargetingMode && GeneralControlsController.UITargetingMode.forceMap);
		}

		// Token: 0x06005C82 RID: 23682 RVA: 0x002BA1E4 File Offset: 0x002B83E4
		private bool ShouldDisplaySymbol(ref SpaceObject spaceObject, ref Orbit orbit, SpaceObjectController controller, GameObject gameObject, bool fullSpeedCheck, ref bool ShouldDisplaySymbolName)
		{
			if (!fullSpeedCheck)
			{
				SpaceObjectType objectType = spaceObject.ObjectType;
				if (objectType != SpaceObjectType.Fleet)
				{
					if (objectType == SpaceObjectType.Hab)
					{
						if (this.gameTime.currentSpeed >= 3600f && !controller.spaceObjectState.barycenter.isLagrangePointState)
						{
							return false;
						}
					}
				}
				else
				{
					if (controller.spaceObjectState.ref_fleet.landed)
					{
						return false;
					}
					if (this.gameTime.currentSpeed >= 3600f && !controller.spaceObjectState.ref_fleet.inTransfer && !controller.spaceObjectState.barycenter.isLagrangePointState && !controller.spaceObjectState.barycenter.isSun)
					{
						return false;
					}
				}
			}
			if (this.camera.LOD != CameraManagerLOD.SolarSystem && (!GameControl.solarSystem.showDistantSymbols || (this.politicalView && !controller.spaceObjectState.inEarthSystem)))
			{
				return false;
			}
			Vector3d vector3d;
			if (spaceObject.ObjectType == SpaceObjectType.LagrangePoint && (controller.spaceObjectState.ref_lagrangePoint.lagrangeValue == LagrangeValue.L1 || controller.spaceObjectState.ref_lagrangePoint.lagrangeValue == LagrangeValue.L2) && GameControl.solarSystem.showDistantSymbols && (!this.politicalView || controller.spaceObjectState.inEarthSystem))
			{
				Vector3d position = gameObject.GetComponent<LagrangePointComponent>().Value.RelatedSpaceBody.GetComponent<SpaceObjectComponent>().Value.Position;
				Vector3d position2 = spaceObject.Position;
				vector3d = position - position2;
				double num = Vector3d.Magnitude(in vector3d);
				vector3d = this.camera.Position - position;
				return Vector3d.Magnitude(in vector3d) / num < SpaceObjectRenderingLOD.SatelliteSymbolRadiusRatio_Other;
			}
			SpaceObject value = base.EntityManager.GetComponentObject<SpaceObjectComponent>(orbit.Barycenter).Value;
			vector3d = value.Position - spaceObject.Position;
			double num2 = Vector3d.Magnitude(in vector3d);
			vector3d = this.camera.Position - value.Position;
			double num3 = Vector3d.Magnitude(in vector3d) / num2;
			if (num3 < ((value.ObjectType == SpaceObjectType.Star) ? SpaceObjectRenderingLOD.SatelliteSymbolRadiusRatio_Sun : SpaceObjectRenderingLOD.SatelliteSymbolRadiusRatio_Other))
			{
				ShouldDisplaySymbolName = !fullSpeedCheck && num3 < (double)((spaceObject.ObjectType == SpaceObjectType.Asteroid) ? 10 : 18);
				return true;
			}
			ShouldDisplaySymbolName = false;
			return false;
		}

		// Token: 0x06005C83 RID: 23683 RVA: 0x002BA410 File Offset: 0x002B8610
		private bool ShouldDisplayOrbitTrail(ref SpaceObject spaceObject, ref SpaceObjectLOD LOD, ref Orbit orbit, GameObject gameObject, SpaceObjectController controller, bool politicalView)
		{
			switch (spaceObject.ObjectType)
			{
			case SpaceObjectType.Star:
			case SpaceObjectType.LagrangePoint:
				return false;
			case SpaceObjectType.Planet:
				return !politicalView && LOD.DisplaySymbol && this.camera.LOD == CameraManagerLOD.SolarSystem;
			case SpaceObjectType.PlanetaryMoon:
				return this.camera.LOD != CameraManagerLOD.Vessel && !politicalView && LOD.DisplaySymbol;
			case SpaceObjectType.Fleet:
			{
				TISpaceFleetState ref_fleet = controller.spaceObjectState.ref_fleet;
				if (!ref_fleet.dockedOrLanded)
				{
					if (!LOD.DisplaySymbol)
					{
						return TIPlayerProfileManager.showHighSpeedOrbitTrails && this.gameTime.currentSpeed >= 3600f && !ref_fleet.inTransfer && !ref_fleet.barycenter.isSun && this.ShouldDisplaySymbol(ref spaceObject, ref orbit, controller, gameObject, true, ref LOD.DisplaySymbolName);
					}
					if (this.selection.ObjectSelected == gameObject)
					{
						return true;
					}
					if (ref_fleet.inTransfer && ref_fleet.trajectory.destination != null)
					{
						if (ref_fleet.faction == GameControl.control.activePlayer || ref_fleet.alwaysShowOrbitTrailDuringTransfer || ref_fleet.trajectory.destination.ref_faction == GameControl.control.activePlayer)
						{
							return true;
						}
						if (!GameControl.control.activePlayer.fullSpaceVisibility && !ref_fleet.VisibleToFaction(GameControl.control.activePlayer))
						{
							return false;
						}
						if (!(ref_fleet.trajectory.destination == this.selection.spaceObjectStateSelected))
						{
							TINaturalSpaceObjectState ref_naturalSpaceObject = ref_fleet.trajectory.destination.ref_naturalSpaceObject;
							return ((ref_naturalSpaceObject != null) ? ref_naturalSpaceObject.GetSunOrbitingRelatedObject : null) == this.selection.spaceObjectStateSelected.GetSunOrbitingRelatedObject;
						}
						return true;
					}
				}
				return false;
			}
			case SpaceObjectType.Hab:
				return (LOD.DisplaySymbol && controller.spaceObjectState.barycenter.isLagrangePointState) || (TIPlayerProfileManager.showHighSpeedOrbitTrails && this.gameTime.currentSpeed >= 3600f && !LOD.DisplayModel && this.ShouldDisplaySymbol(ref spaceObject, ref orbit, controller, gameObject, true, ref LOD.DisplaySymbolName));
			}
			return !politicalView && LOD.DisplaySymbol && this.selection.ObjectSelected == gameObject;
		}

		// Token: 0x040041E8 RID: 16872
		private static readonly double SatelliteSymbolRadiusRatio_Sun = 40.0;

		// Token: 0x040041E9 RID: 16873
		private static readonly double SatelliteSymbolRadiusRatio_Other = 120.0;

		// Token: 0x040041EA RID: 16874
		private static readonly double ModelRadiusRatio = 30.0;

		// Token: 0x040041EB RID: 16875
		private static readonly double MapRadiusRatio = 5.0;

		// Token: 0x040041EC RID: 16876
		private const int speedToSwapToOrbitTrails = 3600;

		// Token: 0x040041ED RID: 16877
		[Inject]
		private SpaceObjectRenderingLOD.SpaceObjectGroup spaceObjects;

		// Token: 0x040041EE RID: 16878
		[Inject]
		private SpaceObjectRenderingLOD.NavigableGroup navigables;

		// Token: 0x040041EF RID: 16879
		[Inject]
		private SpaceObjectSelection selection;

		// Token: 0x040041F0 RID: 16880
		[Inject]
		private CameraManager camera;

		// Token: 0x040041F1 RID: 16881
		[Inject]
		private GameTimeManager gameTime;

		// Token: 0x040041F2 RID: 16882
		private bool politicalView;

		// Token: 0x040041F3 RID: 16883
		private bool wasTimeFlowingLastFrame;

		// Token: 0x02001325 RID: 4901
		private struct SpaceObjectGroup
		{
			// Token: 0x04006E5E RID: 28254
			public readonly int Length;

			// Token: 0x04006E5F RID: 28255
			public GameObjectArray GameObject;

			// Token: 0x04006E60 RID: 28256
			public ComponentArray<SpaceObjectLODComponent> LOD;

			// Token: 0x04006E61 RID: 28257
			[ReadOnly]
			public ComponentArray<SpaceObjectComponent> SpaceObject;

			// Token: 0x04006E62 RID: 28258
			[ReadOnly]
			public ComponentArray<SpaceObjectController> Controller;

			// Token: 0x04006E63 RID: 28259
			[ReadOnly]
			public ComponentArray<OrbitComponent> Orbit;
		}

		// Token: 0x02001326 RID: 4902
		private struct NavigableGroup
		{
			// Token: 0x04006E64 RID: 28260
			public readonly int Length;

			// Token: 0x04006E65 RID: 28261
			public GameObjectArray GameObject;

			// Token: 0x04006E66 RID: 28262
			public ComponentArray<SpaceObjectLODComponent> LOD;

			// Token: 0x04006E67 RID: 28263
			[ReadOnly]
			public ComponentArray<SpaceObjectComponent> SpaceObject;

			// Token: 0x04006E68 RID: 28264
			[ReadOnly]
			public ComponentArray<SpaceObjectController> Controller;

			// Token: 0x04006E69 RID: 28265
			[ReadOnly]
			public ComponentArray<OrbitComponent> Orbit;

			// Token: 0x04006E6A RID: 28266
			[ReadOnly]
			public ComponentArray<NavigableComponent> Navigable;

			// Token: 0x04006E6B RID: 28267
			[ReadOnly]
			public ComponentArray<LagrangePointComponent> LagrangePoint;
		}
	}
}
