using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200058C RID: 1420
	public abstract class CometParticleController : MonoBehaviour
	{
		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x060025BF RID: 9663 RVA: 0x000CCCF0 File Offset: 0x000CAEF0
		public int TargetParticleCount
		{
			get
			{
				if (this.CometController.IsInOverrideRenderMode)
				{
					return this.ParticleSystem.main.maxParticles;
				}
				Vector3d globalPosition = this.Comet.GetGlobalPosition();
				Vector3d position = CameraManager.Singleton.Position;
				float num = (float)(Vector3d.Distance(in globalPosition, in position) / 149597870700.0);
				return Mathf.Max(Mathf.Min((int)((float)this.ParticleCountAtOneAU / num), this.ParticleSystem.main.maxParticles), this.MinimumParticleCount);
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x000CCD78 File Offset: 0x000CAF78
		public virtual float TargetOpacityFactor
		{
			get
			{
				if (this.ParticleSystem.particleCount == 0)
				{
					return 1f;
				}
				return (float)this.ParticleSystem.main.maxParticles / (float)this.ParticleSystem.particleCount;
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x060025C1 RID: 9665 RVA: 0x000CCDB9 File Offset: 0x000CAFB9
		// (set) Token: 0x060025C2 RID: 9666 RVA: 0x000CCDC1 File Offset: 0x000CAFC1
		public float OpacityFactor { get; private set; } = 1f;

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x000CCDCA File Offset: 0x000CAFCA
		public TISpaceBodyState Comet
		{
			get
			{
				return this.CometController.Comet;
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060025C4 RID: 9668 RVA: 0x000CCDD7 File Offset: 0x000CAFD7
		public virtual bool DoNotDisplay
		{
			get
			{
				return this.CometController.DoNotDisplay;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060025C5 RID: 9669 RVA: 0x000CCDE4 File Offset: 0x000CAFE4
		public float ParticleLifetime_s
		{
			get
			{
				return this.ParticleSystem.main.startLifetime.Evaluate(0.5f);
			}
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x000CCE14 File Offset: 0x000CB014
		public virtual ParticleSystem.EmitParams SpawnParticle(float t)
		{
			return new ParticleSystem.EmitParams
			{
				startColor = this.GetFeatheredColor(this.ParticleSystem.particleCount)
			};
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x000CCE42 File Offset: 0x000CB042
		public virtual void UpdateParticle(int particleIndex, ParticleSystem.Particle[] particles, List<Vector4> customParticleData0, List<Vector4> customParticleData1)
		{
			particles[particleIndex].startColor = this.GetFeatheredColor(particleIndex);
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x000CCE58 File Offset: 0x000CB058
		public virtual void LateUpdate()
		{
			if (this.DoNotDisplay)
			{
				this.ParticleSystem.Clear();
				return;
			}
			this.Color32 = this.Color;
			this.OpacityFactor = Mathf.Lerp(this.OpacityFactor, this.TargetOpacityFactor, this.OpacityLerpSpeed * Time.deltaTime);
			if (this.particlesArray == null || this.particlesArray.Length != this.ParticleSystem.main.maxParticles)
			{
				this.particlesArray = new ParticleSystem.Particle[this.ParticleSystem.main.maxParticles];
			}
			int particles = this.ParticleSystem.GetParticles(this.particlesArray);
			List<Vector4> list = null;
			List<Vector4> list2 = null;
			if (this.ParticleSystem.customData.enabled)
			{
				if (this.ParticleSystem.customData.GetMode(ParticleSystemCustomData.Custom1) != ParticleSystemCustomDataMode.Disabled)
				{
					this.ParticleSystem.GetCustomParticleData(list = new List<Vector4>(), ParticleSystemCustomData.Custom1);
				}
				if (this.ParticleSystem.customData.GetMode(ParticleSystemCustomData.Custom2) != ParticleSystemCustomDataMode.Disabled)
				{
					this.ParticleSystem.GetCustomParticleData(list2 = new List<Vector4>(), ParticleSystemCustomData.Custom2);
				}
			}
			for (int i = 0; i < particles; i++)
			{
				ParticleSystem.Particle[] array = this.particlesArray;
				int num = i;
				array[num].remainingLifetime = array[num].remainingLifetime - Time.deltaTime;
				this.UpdateParticle(i, this.particlesArray, list, list2);
			}
			for (int j = 0; j < particles - this.TargetParticleCount; j++)
			{
				int num2 = (int)(TIUtilities.RandomFloatValue() * 0.999999f * (float)particles);
				this.particlesArray[num2].remainingLifetime = 0f;
			}
			if (list != null)
			{
				this.ParticleSystem.SetCustomParticleData(list, ParticleSystemCustomData.Custom1);
			}
			if (list2 != null)
			{
				this.ParticleSystem.SetCustomParticleData(list2, ParticleSystemCustomData.Custom2);
			}
			this.ParticleSystem.SetParticles(this.particlesArray, particles);
			CometParticleController.ParticleSpawnBehavior particleSpawnBehavior;
			if ((float)this.ParticleSystem.particleCount / (float)this.TargetParticleCount < 0.96f)
			{
				particleSpawnBehavior = CometParticleController.ParticleSpawnBehavior.SpawnAlongPath;
			}
			else
			{
				particleSpawnBehavior = CometParticleController.ParticleSpawnBehavior.SpawnAtSource;
			}
			if (particleSpawnBehavior != CometParticleController.ParticleSpawnBehavior.SpawnAtSource)
			{
				if (particleSpawnBehavior != CometParticleController.ParticleSpawnBehavior.SpawnAlongPath)
				{
					return;
				}
				List<float> list3 = this.GetAgeSegments(10).ToList<float>();
				Dictionary<ValueTuple<float, float>, int> dictionary = new Dictionary<ValueTuple<float, float>, int>();
				for (int k = 0; k <= list3.Count; k++)
				{
					float num3 = 0f;
					if (k > 0)
					{
						num3 = list3[k - 1];
					}
					float num4 = 1f;
					if (k < list3.Count)
					{
						num4 = list3[k];
					}
					dictionary[new ValueTuple<float, float>(num3, num4)] = 0;
				}
				for (int l = 0; l < particles; l++)
				{
					float num5 = 1f - this.particlesArray[l].remainingLifetime / this.ParticleLifetime_s;
					if (num5 < 1f)
					{
						foreach (ValueTuple<float, float> valueTuple in dictionary.Keys.ToList<ValueTuple<float, float>>())
						{
							if (num5 >= valueTuple.Item1 && num5 <= valueTuple.Item2)
							{
								Dictionary<ValueTuple<float, float>, int> dictionary2 = dictionary;
								ValueTuple<float, float> valueTuple2 = valueTuple;
								int num6 = dictionary2[valueTuple2];
								dictionary2[valueTuple2] = num6 + 1;
							}
						}
					}
				}
				while (this.ParticleSystem.particleCount < this.TargetParticleCount)
				{
					ValueTuple<float, float> key = dictionary.MinBy<KeyValuePair<ValueTuple<float, float>, int>, int>((KeyValuePair<ValueTuple<float, float>, int> x) => x.Value).Key;
					float item = key.Item1;
					float item2 = key.Item2;
					float num7 = item + (item2 - item) * TIUtilities.RandomFloatValue();
					if (num7 != 1f)
					{
						this.ParticleSystem.Emit(this.SpawnParticle(num7), 1);
						Dictionary<ValueTuple<float, float>, int> dictionary3 = dictionary;
						ValueTuple<float, float> valueTuple2 = new ValueTuple<float, float>(item, item2);
						int num6 = dictionary3[valueTuple2];
						dictionary3[valueTuple2] = num6 + 1;
					}
				}
			}
			else
			{
				int num8 = ((float)this.TargetParticleCount / this.ParticleLifetime_s * Time.deltaTime).RoundUp();
				for (int m = 0; m < num8; m++)
				{
					if (this.ParticleSystem.particleCount >= this.TargetParticleCount)
					{
						return;
					}
					this.ParticleSystem.Emit(this.SpawnParticle(0f), 1);
				}
			}
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x000CD27C File Offset: 0x000CB47C
		public virtual void InitiateOverrideRenderMode(bool drawingToRenderTexture)
		{
			if (drawingToRenderTexture)
			{
				this.ParticleSystem.GetComponent<ParticleSystemRenderer>().material = this.RenderTextureParticleMaterial;
			}
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x000CD298 File Offset: 0x000CB498
		protected virtual IEnumerable<float> GetAgeSegments(int resolution = 10)
		{
			return from x in Enumerable.Range(0, resolution - 1)
				select (float)(x + 1) / (float)resolution;
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x000CD2D1 File Offset: 0x000CB4D1
		protected Vector3 GetUnityPosition(Vector3d position)
		{
			return CameraManager.Singleton.FastScaledPosition(position);
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x000CD2E4 File Offset: 0x000CB4E4
		public byte GetFeatheredAlphaByte(int index)
		{
			float num = this.Color.a * this.OpacityFactor * 255f * 0.999999f;
			int num2 = (int)num;
			if ((float)index < (num - (float)num2) * (float)this.ParticleSystem.particleCount)
			{
				num2++;
			}
			return (byte)Mathf.Clamp(num2, 0, 255);
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x000CD33C File Offset: 0x000CB53C
		public Color32 GetFeatheredColor(int index)
		{
			Color32 color = this.Color32;
			color.a = this.GetFeatheredAlphaByte(index);
			return color;
		}

		// Token: 0x04001BD9 RID: 7129
		public CometController CometController;

		// Token: 0x04001BDA RID: 7130
		public ParticleSystem ParticleSystem;

		// Token: 0x04001BDB RID: 7131
		public Material RenderTextureParticleMaterial;

		// Token: 0x04001BDC RID: 7132
		public Color Color;

		// Token: 0x04001BDD RID: 7133
		private Color32 Color32;

		// Token: 0x04001BDE RID: 7134
		public int ParticleCountAtOneAU;

		// Token: 0x04001BDF RID: 7135
		public int MinimumParticleCount;

		// Token: 0x04001BE0 RID: 7136
		public float OpacityLerpSpeed = 1f;

		// Token: 0x04001BE2 RID: 7138
		private ParticleSystem.Particle[] particlesArray;

		// Token: 0x02000CE5 RID: 3301
		public enum ParticleSpawnBehavior
		{
			// Token: 0x04004F67 RID: 20327
			None,
			// Token: 0x04004F68 RID: 20328
			SpawnAtSource,
			// Token: 0x04004F69 RID: 20329
			SpawnAlongPath
		}
	}
}
