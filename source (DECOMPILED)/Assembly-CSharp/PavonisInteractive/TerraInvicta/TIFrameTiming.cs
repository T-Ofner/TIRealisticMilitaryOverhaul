using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006E8 RID: 1768
	public class TIFrameTiming : MonoBehaviour
	{
		// Token: 0x06002999 RID: 10649 RVA: 0x000E1A3C File Offset: 0x000DFC3C
		private void Start()
		{
			for (int i = 0; i < this.frametimeHistoryLength; i++)
			{
				this.frametimeHistory.Enqueue(0f);
			}
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x000E1A6C File Offset: 0x000DFC6C
		private void Update()
		{
			TIMutableFrameCounter.FrameCount = Time.frameCount;
			this.previousStartOfUpdateSeconds = this.startOfUpdateSeconds;
			this.startOfUpdateSeconds = this.stopwatch.GetElapsedSeconds();
			this.frametimeHistory.Enqueue(TIFrameTiming.lastFrametime);
			this.frametimeHistory.Dequeue();
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x0600299B RID: 10651 RVA: 0x000E1ABC File Offset: 0x000DFCBC
		private static TIFrameTiming singleton
		{
			get
			{
				if (TIFrameTiming.singleton_ == null)
				{
					TIFrameTiming.singleton_ = new GameObject("FirstSingleton").AddComponent<TIFrameTiming>();
					TIFrameTiming.singleton.stopwatch.Start();
				}
				return TIFrameTiming.singleton_;
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x0600299C RID: 10652 RVA: 0x000E1AF3 File Offset: 0x000DFCF3
		public static float lastFrametime
		{
			get
			{
				return (float)(TIFrameTiming.singleton.startOfUpdateSeconds - TIFrameTiming.singleton.previousStartOfUpdateSeconds);
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x0600299D RID: 10653 RVA: 0x000E1B0B File Offset: 0x000DFD0B
		public static double secondsSinceStartOfUpdate
		{
			get
			{
				return TIFrameTiming.singleton.stopwatch.GetElapsedSeconds() - TIFrameTiming.singleton.startOfUpdateSeconds;
			}
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x000E1B28 File Offset: 0x000DFD28
		public static float GetAverageFrametime(int targetFrameCount)
		{
			float num = 0f;
			int num2 = 0;
			foreach (float num3 in TIFrameTiming.singleton.frametimeHistory)
			{
				num += num3;
				if (++num2 >= targetFrameCount)
				{
					break;
				}
			}
			return num / (float)num2;
		}

		// Token: 0x04001FBF RID: 8127
		private Stopwatch stopwatch = new Stopwatch();

		// Token: 0x04001FC0 RID: 8128
		private double previousStartOfUpdateSeconds;

		// Token: 0x04001FC1 RID: 8129
		private double startOfUpdateSeconds;

		// Token: 0x04001FC2 RID: 8130
		private Queue<float> frametimeHistory = new Queue<float>();

		// Token: 0x04001FC3 RID: 8131
		private int frametimeHistoryLength = 240;

		// Token: 0x04001FC4 RID: 8132
		private static TIFrameTiming singleton_;
	}
}
