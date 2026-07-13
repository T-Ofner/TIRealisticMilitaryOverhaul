using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.SolarSystem
{
	// Token: 0x0200099B RID: 2459
	[UpdateInGroup(typeof(PipelineStages.RenderStage))]
	[UpdateAfter(typeof(SpaceObjectRenderingLOD))]
	[UpdateAfter(typeof(SpaceObjectRendering))]
	public class SymbolRendering : StrategyLayerComponentSystem
	{
		// Token: 0x06005C95 RID: 23701 RVA: 0x002BAB8C File Offset: 0x002B8D8C
		protected override void OnUpdate()
		{
			if (this.cameraMgr.ForceVisualizationUpdate || this.cameraMgr.IsAnimating || TIUtilities.IsTimeFlowing || TIUtilities.IsTimeFlowing != this.wasTimeFlowingLastFrame || TIFrameCounter.FrameCount == GameControl.frameFinishedLoading)
			{
				this.updatedSymbols.Clear();
				for (int i = 0; i < this.spaceObjects.Length; i++)
				{
					Transform symbolTransform = this.spaceObjects.Controller[i].symbolTransform;
					SpaceObjectSymbolController symbolController = this.spaceObjects.Controller[i].symbolController;
					SpaceObjectLOD value = this.spaceObjects.LOD[i].Value;
					if (symbolTransform.gameObject.activeSelf != value.DisplaySymbol)
					{
						symbolTransform.gameObject.SetActive(value.DisplaySymbol);
						symbolController.SetVisible(value.DisplaySymbol);
						this.updatedSymbols.Add(symbolController);
					}
					if (value.DisplaySymbol)
					{
						symbolTransform.rotation = this.cameraMgr.BillboardRotation;
						symbolTransform.localScale = Vector3.one * (Vector3.Distance(symbolTransform.position, this.cameraMgr.Transform.position) * 45f / 100000f);
						symbolController.buttonImage.transform.localScale = Vector3.one * symbolController.scaleSize;
						if (value.DisplaySymbolName && !symbolController.objectName.enabled)
						{
							symbolController.SetDisplayName();
						}
						else if (!value.DisplaySymbolName && symbolController.objectName.enabled)
						{
							symbolController.HideDisplayName();
						}
					}
					if (this.updatedSymbols.Count > 12 && TIFrameCounter.FrameCount != GameControl.frameFinishedLoading)
					{
						break;
					}
				}
				for (int j = 0; j < this.updatedSymbols.Count; j++)
				{
					this.updatedSymbols[j].VisibilityChange();
				}
			}
			this.wasTimeFlowingLastFrame = TIUtilities.IsTimeFlowing;
		}

		// Token: 0x04004204 RID: 16900
		[Inject]
		private CameraManager cameraMgr;

		// Token: 0x04004205 RID: 16901
		[Inject]
		private SymbolRendering.SpaceObjectGroup spaceObjects;

		// Token: 0x04004206 RID: 16902
		private List<SpaceObjectSymbolController> updatedSymbols = new List<SpaceObjectSymbolController>();

		// Token: 0x04004207 RID: 16903
		private bool wasTimeFlowingLastFrame;

		// Token: 0x02001328 RID: 4904
		private struct SpaceObjectGroup
		{
			// Token: 0x04006E70 RID: 28272
			public readonly int Length;

			// Token: 0x04006E71 RID: 28273
			public ComponentArray<SpaceObjectComponent> SpaceObject;

			// Token: 0x04006E72 RID: 28274
			public ComponentArray<OrbitComponent> Orbit;

			// Token: 0x04006E73 RID: 28275
			public ComponentArray<SpaceObjectLODComponent> LOD;

			// Token: 0x04006E74 RID: 28276
			public ComponentArray<SpaceObjectController> Controller;
		}
	}
}
