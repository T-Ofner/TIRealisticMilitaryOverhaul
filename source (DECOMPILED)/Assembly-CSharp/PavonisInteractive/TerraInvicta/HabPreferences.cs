using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200079E RID: 1950
	public class HabPreferences : Dictionary<HabMetric, float>
	{
		// Token: 0x06004053 RID: 16467 RVA: 0x0019F0CC File Offset: 0x0019D2CC
		public HabPreferences()
		{
			foreach (HabMetric habMetric in TIHabState.HabMetrics)
			{
				base[habMetric] = 1f;
			}
		}

		// Token: 0x17000BB1 RID: 2993
		public float this[FactionResource resource]
		{
			get
			{
				switch (resource)
				{
				case FactionResource.Money:
					return base[HabMetric.Money];
				case FactionResource.Influence:
					return base[HabMetric.Influence];
				case FactionResource.Operations:
					return base[HabMetric.Operations];
				case FactionResource.Research:
					return base[HabMetric.Research];
				case FactionResource.Boost:
					return base[HabMetric.Boost];
				case FactionResource.MissionControl:
					return base[HabMetric.MissionControl];
				case FactionResource.Water:
				case FactionResource.Volatiles:
				case FactionResource.Metals:
				case FactionResource.NobleMetals:
				case FactionResource.Fissiles:
					return base[HabMetric.SpaceResources];
				}
				return 1f;
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06004055 RID: 16469 RVA: 0x0019F188 File Offset: 0x0019D388
		// (set) Token: 0x06004056 RID: 16470 RVA: 0x0019F1C3 File Offset: 0x0019D3C3
		public float Weight
		{
			get
			{
				float num = Mathf.Sqrt((float)TIHabState.HabMetrics.Count<HabMetric>());
				return Mathf.Sqrt(TIHabState.HabMetrics.Sum<HabMetric>((HabMetric x) => Mathf.Pow(base[x], 2f))) / num;
			}
			set
			{
				this.Scale(value / this.Weight);
			}
		}

		// Token: 0x06004057 RID: 16471 RVA: 0x0019F1D3 File Offset: 0x0019D3D3
		public HabPreferences Normalized()
		{
			return this.Scaled(1f / this.Weight);
		}

		// Token: 0x06004058 RID: 16472 RVA: 0x0019F1E8 File Offset: 0x0019D3E8
		public void Scale(float scalar)
		{
			foreach (HabMetric habMetric in TIHabState.HabMetrics)
			{
				base[habMetric] *= scalar;
			}
		}

		// Token: 0x06004059 RID: 16473 RVA: 0x0019F21D File Offset: 0x0019D41D
		public HabPreferences Scaled(float scalar)
		{
			HabPreferences habPreferences = this.Copy();
			habPreferences.Scale(scalar);
			return habPreferences;
		}

		// Token: 0x0600405A RID: 16474 RVA: 0x0019F22C File Offset: 0x0019D42C
		public HabPreferences Multiplied(HabPreferences other)
		{
			HabPreferences habPreferences = new HabPreferences();
			foreach (HabMetric habMetric in TIHabState.HabMetrics)
			{
				habPreferences[habMetric] = base[habMetric] * other[habMetric];
			}
			return habPreferences;
		}

		// Token: 0x0600405B RID: 16475 RVA: 0x0019F270 File Offset: 0x0019D470
		public HabPreferences Copy()
		{
			HabPreferences habPreferences = new HabPreferences();
			foreach (HabMetric habMetric in TIHabState.HabMetrics)
			{
				habPreferences[habMetric] = base[habMetric];
			}
			return habPreferences;
		}
	}
}
