using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200058D RID: 1421
	public abstract class CometTailController<T> : CometParticleController where T : CometTailSample
	{
		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060025CF RID: 9679 RVA: 0x000CD37D File Offset: 0x000CB57D
		public float NearParticleRadius_m
		{
			get
			{
				return this.BaseNearParticleRadius_m;
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060025D0 RID: 9680 RVA: 0x000CD385 File Offset: 0x000CB585
		public float FarParticleRadius_m
		{
			get
			{
				return this.TailLengthModifier * this.BaseFarParticleRadius_m;
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060025D1 RID: 9681 RVA: 0x000CD394 File Offset: 0x000CB594
		public override float TargetOpacityFactor
		{
			get
			{
				return base.TargetOpacityFactor * Mathf.Pow(this.CometController.DistanceBasedProductivity, 0.4f);
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060025D2 RID: 9682 RVA: 0x000CD3B2 File Offset: 0x000CB5B2
		public float DesiredTailLength_m
		{
			get
			{
				return this.BaseTailLength_m * this.CometController.DistanceBasedProductivity;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060025D3 RID: 9683 RVA: 0x000CD3C6 File Offset: 0x000CB5C6
		public float TailLengthModifier
		{
			get
			{
				return this.DesiredTailLength_m / this.BaseTailLength_m;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060025D4 RID: 9684 RVA: 0x000CD3D5 File Offset: 0x000CB5D5
		public override bool DoNotDisplay
		{
			get
			{
				return base.DoNotDisplay || this.VisualSizeEstimate_deg < 0.9f || this.Path.Segments.Count == 0;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060025D5 RID: 9685 RVA: 0x000CD404 File Offset: 0x000CB604
		protected CometTailPath Path
		{
			get
			{
				if (this.pathCachedFrame != TIFrameCounter.FrameCount)
				{
					this.cachedPath = new CometTailPath(this.GetCometTailSamples());
					if (this.cachedPath.Segments.Count == 0)
					{
						return this.cachedPath;
					}
					Vector3 position = CameraManager.Singleton.unityCamera.transform.position;
					if (this.VisualSize_deg < 4f)
					{
						this.bakedVisualTFunction = (double t) => t;
					}
					else
					{
						this.bakedVisualTFunction = this.cachedPath.GetBakedVisualTFunction(position, (Vector3d p) => base.GetUnityPosition(p), 10);
					}
					this.pathCachedFrame = TIFrameCounter.FrameCount;
				}
				return this.cachedPath;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x000CD4CC File Offset: 0x000CB6CC
		public float VisualSizeEstimate_deg
		{
			get
			{
				double desiredTailLength_m = (double)this.DesiredTailLength_m;
				Vector3d position = CameraManager.Singleton.Position;
				Vector3d globalPosition = base.Comet.GetGlobalPosition();
				float num = (float)Vector3d.Distance(in position, in globalPosition);
				return (float)Mathd.AngularDiameterOfPlane(desiredTailLength_m, (double)num);
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x060025D7 RID: 9687 RVA: 0x000CD50A File Offset: 0x000CB70A
		public float VisualSize_deg
		{
			get
			{
				return (float)this.cachedPath.GetVisualLength(CameraManager.Singleton.unityCamera.transform.position, (Vector3d p) => base.GetUnityPosition(p), 1);
			}
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x000CD53E File Offset: 0x000CB73E
		public override void LateUpdate()
		{
			base.LateUpdate();
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x000CD548 File Offset: 0x000CB748
		public override ParticleSystem.EmitParams SpawnParticle(float t)
		{
			ParticleSystem.EmitParams emitParams = base.SpawnParticle(t);
			float visualT = this.GetVisualT(t);
			emitParams.startLifetime = (1f - t) * base.ParticleLifetime_s;
			emitParams.startColor = new Color32(0, 0, 0, 0);
			Vector3d position = this.Path.GetPosition((double)visualT);
			emitParams.position = base.GetUnityPosition(position);
			emitParams.velocity = global::UnityEngine.Random.insideUnitSphere;
			return emitParams;
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x000CD5B4 File Offset: 0x000CB7B4
		public override void UpdateParticle(int particleIndex, ParticleSystem.Particle[] particles, List<Vector4> customParticleData0, List<Vector4> customParticleData1)
		{
			base.UpdateParticle(particleIndex, particles, customParticleData0, customParticleData1);
			ParticleSystem.Particle particle = particles[particleIndex];
			float num = 1f - particle.startLifetime / base.ParticleLifetime_s;
			float num2 = num + (1f - num) * (1f - particle.remainingLifetime / particle.startLifetime);
			float visualT = this.GetVisualT(num2);
			Vector3d vector3d = this.Path.GetPosition((double)visualT) + particle.velocity * (visualT * this.ExpansionVelocity_mps + this.InitialExpansion_m);
			particle.position = base.GetUnityPosition(vector3d);
			float num3 = Mathf.Lerp(this.NearParticleRadius_m, this.FarParticleRadius_m, visualT);
			particle.startSize = TIUtilities.GetUnityRadius_Plane(vector3d, num3);
			particles[particleIndex] = particle;
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x000CD680 File Offset: 0x000CB880
		protected float GetVisualT(float t)
		{
			Vector3 position = CameraManager.Singleton.unityCamera.transform.position;
			return (float)this.bakedVisualTFunction((double)t);
		}

		// Token: 0x060025DC RID: 9692
		protected abstract T CreateParticleSample(TIDateTime date);

		// Token: 0x060025DD RID: 9693 RVA: 0x000CD6A8 File Offset: 0x000CB8A8
		protected float GetTailLength_days()
		{
			Vector3d cometPosition = base.Comet.GetGlobalPosition();
			if ((in this.tailLengthCachedPosition) == (in cometPosition) || TIFrameCounter.FrameCount == this.tailLengthCachedFrame)
			{
				return this.cachedTailLength_days;
			}
			float desiredTailLength_m = this.DesiredTailLength_m;
			if (desiredTailLength_m == 0f)
			{
				return 0f;
			}
			TIDateTime tidateTime = TITimeState.Now();
			float num = ((this is CometGasTailController) ? 0.1f : 1f);
			T sample = default(T);
			Func<double> func = () => (sample.Position_m - cometPosition).magnitude;
			do
			{
				tidateTime = new TIDateTime(tidateTime);
				tidateTime.AddDays(-num);
				sample = this.CreateParticleSample(tidateTime);
			}
			while (func() < (double)desiredTailLength_m);
			bool flag = false;
			int num2 = 6;
			for (int i = 0; i < num2; i++)
			{
				float num3 = num / Mathf.Pow(2f, (float)(i + 1));
				if (flag)
				{
					num3 *= -1f;
				}
				tidateTime = new TIDateTime(tidateTime);
				tidateTime.AddDays(num3);
				sample = this.CreateParticleSample(tidateTime);
				flag = func() < (double)desiredTailLength_m;
			}
			this.cachedTailLength_days = (float)(TITimeState.Now() - sample.SpawnDate).TotalDays;
			this.tailLengthCachedPosition = cometPosition;
			this.tailLengthCachedFrame = TIFrameCounter.FrameCount;
			return this.cachedTailLength_days;
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x000CD80C File Offset: 0x000CBA0C
		protected List<CometTailSample> GetCometTailSamples()
		{
			List<CometTailSample> list = new List<CometTailSample>();
			float tailLength_days = this.GetTailLength_days();
			if (tailLength_days == 0f)
			{
				return list;
			}
			int sampleResolution = this.SampleResolution;
			for (int i = 0; i <= sampleResolution; i++)
			{
				TIDateTime tidateTime = TITimeState.Now();
				tidateTime.AddDays((float)(-(float)i) * tailLength_days / (float)sampleResolution);
				list.Add(this.CreateParticleSample(tidateTime));
			}
			return list;
		}

		// Token: 0x04001BE3 RID: 7139
		public float BaseNearParticleRadius_m;

		// Token: 0x04001BE4 RID: 7140
		public float BaseFarParticleRadius_m;

		// Token: 0x04001BE5 RID: 7141
		public float ExpansionVelocity_mps;

		// Token: 0x04001BE6 RID: 7142
		public float InitialExpansion_m;

		// Token: 0x04001BE7 RID: 7143
		public float BaseTailLength_m;

		// Token: 0x04001BE8 RID: 7144
		public int SampleResolution;

		// Token: 0x04001BE9 RID: 7145
		private CometTailPath cachedPath;

		// Token: 0x04001BEA RID: 7146
		private Func<double, double> bakedVisualTFunction;

		// Token: 0x04001BEB RID: 7147
		private int pathCachedFrame = -1;

		// Token: 0x04001BEC RID: 7148
		private float cachedTailLength_days;

		// Token: 0x04001BED RID: 7149
		private Vector3d tailLengthCachedPosition;

		// Token: 0x04001BEE RID: 7150
		private int tailLengthCachedFrame = -1;
	}
}
