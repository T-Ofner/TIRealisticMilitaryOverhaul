using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000A92 RID: 2706
	[EventData]
	internal class EventCounterPayload : IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06006298 RID: 25240 RVA: 0x00141BF1 File Offset: 0x0013FDF1
		// (set) Token: 0x06006299 RID: 25241 RVA: 0x00141BF9 File Offset: 0x0013FDF9
		public string Name { get; set; }

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x0600629A RID: 25242 RVA: 0x00141C02 File Offset: 0x0013FE02
		// (set) Token: 0x0600629B RID: 25243 RVA: 0x00141C0A File Offset: 0x0013FE0A
		public float Mean { get; set; }

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x0600629C RID: 25244 RVA: 0x00141C13 File Offset: 0x0013FE13
		// (set) Token: 0x0600629D RID: 25245 RVA: 0x00141C1B File Offset: 0x0013FE1B
		public float StandardDeviation { get; set; }

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x0600629E RID: 25246 RVA: 0x00141C24 File Offset: 0x0013FE24
		// (set) Token: 0x0600629F RID: 25247 RVA: 0x00141C2C File Offset: 0x0013FE2C
		public int Count { get; set; }

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x060062A0 RID: 25248 RVA: 0x00141C35 File Offset: 0x0013FE35
		// (set) Token: 0x060062A1 RID: 25249 RVA: 0x00141C3D File Offset: 0x0013FE3D
		public float Min { get; set; }

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x060062A2 RID: 25250 RVA: 0x00141C46 File Offset: 0x0013FE46
		// (set) Token: 0x060062A3 RID: 25251 RVA: 0x00141C4E File Offset: 0x0013FE4E
		public float Max { get; set; }

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x060062A4 RID: 25252 RVA: 0x00141C57 File Offset: 0x0013FE57
		// (set) Token: 0x060062A5 RID: 25253 RVA: 0x00141C5F File Offset: 0x0013FE5F
		public float IntervalSec { get; internal set; }

		// Token: 0x060062A6 RID: 25254 RVA: 0x00141C68 File Offset: 0x0013FE68
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return this.ForEnumeration.GetEnumerator();
		}

		// Token: 0x060062A7 RID: 25255 RVA: 0x00141C68 File Offset: 0x0013FE68
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.ForEnumeration.GetEnumerator();
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x060062A8 RID: 25256 RVA: 0x00141C75 File Offset: 0x0013FE75
		private IEnumerable<KeyValuePair<string, object>> ForEnumeration
		{
			get
			{
				yield return new KeyValuePair<string, object>("Name", this.Name);
				yield return new KeyValuePair<string, object>("Mean", this.Mean);
				yield return new KeyValuePair<string, object>("StandardDeviation", this.StandardDeviation);
				yield return new KeyValuePair<string, object>("Count", this.Count);
				yield return new KeyValuePair<string, object>("Min", this.Min);
				yield return new KeyValuePair<string, object>("Max", this.Max);
				yield break;
			}
		}
	}
}
