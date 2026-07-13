using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000587 RID: 1415
	public class CometController : MonoBehaviour
	{
		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x000CC798 File Offset: 0x000CA998
		// (set) Token: 0x0600259E RID: 9630 RVA: 0x000CC7A0 File Offset: 0x000CA9A0
		public SpaceObjectController SpaceObjectController { get; private set; }

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x0600259F RID: 9631 RVA: 0x000CC7A9 File Offset: 0x000CA9A9
		public TISpaceBodyState Comet
		{
			get
			{
				if (!this.IsInOverrideRenderMode)
				{
					return this.SpaceObjectController.spaceObjectState.ref_spaceBody;
				}
				return this.OverrideComet;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060025A0 RID: 9632 RVA: 0x000CC7CA File Offset: 0x000CA9CA
		public IEnumerable<CometParticleController> ParticleControllers
		{
			get
			{
				return Enumerable.Empty<CometParticleController>().Append(this.ComaController).Append(this.DustTailController)
					.Append(this.GasTailController);
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060025A1 RID: 9633 RVA: 0x000CC7F2 File Offset: 0x000CA9F2
		public static float FrostLine_AU
		{
			get
			{
				return 3f;
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060025A2 RID: 9634 RVA: 0x000CC7FC File Offset: 0x000CA9FC
		public bool IsCometOutgassing
		{
			get
			{
				return this.Comet.GetGlobalPosition().magnitude / 149597870700.0 <= (double)CometController.FrostLine_AU;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x000CC831 File Offset: 0x000CAA31
		// (set) Token: 0x060025A4 RID: 9636 RVA: 0x000CC839 File Offset: 0x000CAA39
		public float VolatileFraction { get; private set; }

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x060025A5 RID: 9637 RVA: 0x000CC842 File Offset: 0x000CAA42
		// (set) Token: 0x060025A6 RID: 9638 RVA: 0x000CC84A File Offset: 0x000CAA4A
		public float VolatileWaterFraction { get; private set; }

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x000CC853 File Offset: 0x000CAA53
		public float Productivity
		{
			get
			{
				return this.VolatileFraction / 0.5f;
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060025A8 RID: 9640 RVA: 0x000CC864 File Offset: 0x000CAA64
		public float DistanceBasedProductivity
		{
			get
			{
				if (!this.IsCometOutgassing)
				{
					return 0f;
				}
				float num = (float)(this.Comet.GetGlobalPosition().magnitude / 149597870700.0);
				float num2 = 0.14f;
				float num3 = (num - num2) / (CometController.FrostLine_AU - num2);
				float num4 = Mathf.Pow(1f - num3, 2f);
				return this.Productivity * num4;
			}
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x000CC8CC File Offset: 0x000CAACC
		public void InitiateOverrideRenderMode(TISpaceBodyState overrideComet, Camera overrideCamera, bool drawingToRenderTexture)
		{
			this.OverrideComet = overrideComet;
			this.OverrideCamera = overrideCamera;
			foreach (CometParticleController cometParticleController in this.ParticleControllers)
			{
				cometParticleController.InitiateOverrideRenderMode(drawingToRenderTexture);
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060025AA RID: 9642 RVA: 0x000CC928 File Offset: 0x000CAB28
		// (set) Token: 0x060025AB RID: 9643 RVA: 0x000CC930 File Offset: 0x000CAB30
		public TISpaceBodyState OverrideComet { get; private set; }

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060025AC RID: 9644 RVA: 0x000CC939 File Offset: 0x000CAB39
		// (set) Token: 0x060025AD RID: 9645 RVA: 0x000CC941 File Offset: 0x000CAB41
		public Camera OverrideCamera { get; private set; }

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060025AE RID: 9646 RVA: 0x000CC94A File Offset: 0x000CAB4A
		public bool IsInOverrideRenderMode
		{
			get
			{
				return this.OverrideComet != null;
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x000CC958 File Offset: 0x000CAB58
		public float OverrideSizeFactor
		{
			get
			{
				return (float)((double)(base.transform.lossyScale.x * this.Comet.modelScale) / this.Comet.meanRadius_m);
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060025B0 RID: 9648 RVA: 0x000CC984 File Offset: 0x000CAB84
		public bool DoNotDisplay
		{
			get
			{
				return CameraManager.Singleton == null || !GameControl.loadcycle100 || TITimeState.Now() == null || GameControl.control.skirmishMode || (CameraManager.Singleton.LOD == CameraManagerLOD.Surface && CameraManager.Singleton.SelectedState != this.Comet) || !this.IsCometOutgassing;
			}
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x000CC9E8 File Offset: 0x000CABE8
		private void Start()
		{
			this.SpaceObjectController = base.GetComponentInParent<SpaceObjectController>();
			float num = this.Comet.habSites.Sum<TIHabSiteState>((TIHabSiteState x) => x.volatiles_day);
			float num2 = this.Comet.habSites.Sum<TIHabSiteState>((TIHabSiteState x) => x.water_day);
			float num3 = this.Comet.habSites.Sum<TIHabSiteState>((TIHabSiteState x) => x.metals_day + x.nobles_day + x.fissiles_day);
			float num4 = num + num2 + num3;
			this.VolatileFraction = (num + num2) / (num + num2 + num3 + num4);
			this.VolatileWaterFraction = num2 / (num + num2);
			if (this.IsInOverrideRenderMode)
			{
				this.DustTailController.gameObject.SetActive(false);
				this.GasTailController.gameObject.SetActive(false);
			}
		}

		// Token: 0x04001BD1 RID: 7121
		public CometComaController ComaController;

		// Token: 0x04001BD2 RID: 7122
		public CometDustTailController DustTailController;

		// Token: 0x04001BD3 RID: 7123
		public CometGasTailController GasTailController;
	}
}
