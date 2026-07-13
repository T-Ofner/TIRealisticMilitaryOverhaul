using System;

namespace UnityEngine.Playables
{
	// Token: 0x020003EC RID: 1004
	public struct FrameData
	{
		// Token: 0x0600227B RID: 8827 RVA: 0x0003A2BC File Offset: 0x000384BC
		private bool HasFlags(FrameData.Flags flag)
		{
			return (this.m_Flags & flag) == flag;
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x0600227C RID: 8828 RVA: 0x0003A2DC File Offset: 0x000384DC
		public ulong frameId
		{
			get
			{
				return this.m_FrameID;
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x0600227D RID: 8829 RVA: 0x0003A2F4 File Offset: 0x000384F4
		public float deltaTime
		{
			get
			{
				return (float)this.m_DeltaTime;
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x0600227E RID: 8830 RVA: 0x0003A310 File Offset: 0x00038510
		public float weight
		{
			get
			{
				return this.m_Weight;
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x0600227F RID: 8831 RVA: 0x0003A328 File Offset: 0x00038528
		public float effectiveWeight
		{
			get
			{
				return this.m_EffectiveWeight;
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06002280 RID: 8832 RVA: 0x0003A340 File Offset: 0x00038540
		[Obsolete("effectiveParentDelay is obsolete; use a custom ScriptPlayable to implement this feature", false)]
		public double effectiveParentDelay
		{
			get
			{
				return this.m_EffectiveParentDelay;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06002281 RID: 8833 RVA: 0x0003A358 File Offset: 0x00038558
		public float effectiveParentSpeed
		{
			get
			{
				return this.m_EffectiveParentSpeed;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06002282 RID: 8834 RVA: 0x0003A370 File Offset: 0x00038570
		public float effectiveSpeed
		{
			get
			{
				return this.m_EffectiveSpeed;
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06002283 RID: 8835 RVA: 0x0003A388 File Offset: 0x00038588
		public FrameData.EvaluationType evaluationType
		{
			get
			{
				return this.HasFlags(FrameData.Flags.Evaluate) ? FrameData.EvaluationType.Evaluate : FrameData.EvaluationType.Playback;
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06002284 RID: 8836 RVA: 0x0003A3A8 File Offset: 0x000385A8
		public bool seekOccurred
		{
			get
			{
				return this.HasFlags(FrameData.Flags.SeekOccured);
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06002285 RID: 8837 RVA: 0x0003A3C4 File Offset: 0x000385C4
		public bool timeLooped
		{
			get
			{
				return this.HasFlags(FrameData.Flags.Loop);
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06002286 RID: 8838 RVA: 0x0003A3E0 File Offset: 0x000385E0
		public bool timeHeld
		{
			get
			{
				return this.HasFlags(FrameData.Flags.Hold);
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06002287 RID: 8839 RVA: 0x0003A3FC File Offset: 0x000385FC
		public PlayableOutput output
		{
			get
			{
				return this.m_Output;
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06002288 RID: 8840 RVA: 0x0003A414 File Offset: 0x00038614
		public PlayState effectivePlayState
		{
			get
			{
				bool flag = this.HasFlags(FrameData.Flags.EffectivePlayStateDelayed);
				PlayState playState;
				if (flag)
				{
					playState = PlayState.Delayed;
				}
				else
				{
					bool flag2 = this.HasFlags(FrameData.Flags.EffectivePlayStatePlaying);
					if (flag2)
					{
						playState = PlayState.Playing;
					}
					else
					{
						playState = PlayState.Paused;
					}
				}
				return playState;
			}
		}

		// Token: 0x04000CD0 RID: 3280
		internal ulong m_FrameID;

		// Token: 0x04000CD1 RID: 3281
		internal double m_DeltaTime;

		// Token: 0x04000CD2 RID: 3282
		internal float m_Weight;

		// Token: 0x04000CD3 RID: 3283
		internal float m_EffectiveWeight;

		// Token: 0x04000CD4 RID: 3284
		internal double m_EffectiveParentDelay;

		// Token: 0x04000CD5 RID: 3285
		internal float m_EffectiveParentSpeed;

		// Token: 0x04000CD6 RID: 3286
		internal float m_EffectiveSpeed;

		// Token: 0x04000CD7 RID: 3287
		internal FrameData.Flags m_Flags;

		// Token: 0x04000CD8 RID: 3288
		internal PlayableOutput m_Output;

		// Token: 0x020003ED RID: 1005
		[Flags]
		internal enum Flags
		{
			// Token: 0x04000CDA RID: 3290
			Evaluate = 1,
			// Token: 0x04000CDB RID: 3291
			SeekOccured = 2,
			// Token: 0x04000CDC RID: 3292
			Loop = 4,
			// Token: 0x04000CDD RID: 3293
			Hold = 8,
			// Token: 0x04000CDE RID: 3294
			EffectivePlayStateDelayed = 16,
			// Token: 0x04000CDF RID: 3295
			EffectivePlayStatePlaying = 32
		}

		// Token: 0x020003EE RID: 1006
		public enum EvaluationType
		{
			// Token: 0x04000CE1 RID: 3297
			Evaluate,
			// Token: 0x04000CE2 RID: 3298
			Playback
		}
	}
}
