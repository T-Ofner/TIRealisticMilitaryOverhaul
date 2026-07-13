using System;
using System.Threading;
using UnityEngine;

namespace UnityModManagerNet
{
	// Token: 0x0200000C RID: 12
	public static class TextureScale
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00004C65 File Offset: 0x00002E65
		public static void Point(Texture2D tex, int newWidth, int newHeight)
		{
			TextureScale.ThreadedScale(tex, newWidth, newHeight, false);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00004C70 File Offset: 0x00002E70
		public static void Bilinear(Texture2D tex, int newWidth, int newHeight)
		{
			TextureScale.ThreadedScale(tex, newWidth, newHeight, true);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00004C7C File Offset: 0x00002E7C
		private static void ThreadedScale(Texture2D tex, int newWidth, int newHeight, bool useBilinear)
		{
			TextureScale.texColors = tex.GetPixels();
			TextureScale.newColors = new Color[newWidth * newHeight];
			if (useBilinear)
			{
				TextureScale.ratioX = 1f / ((float)newWidth / (float)(tex.width - 1));
				TextureScale.ratioY = 1f / ((float)newHeight / (float)(tex.height - 1));
			}
			else
			{
				TextureScale.ratioX = (float)tex.width / (float)newWidth;
				TextureScale.ratioY = (float)tex.height / (float)newHeight;
			}
			TextureScale.w = tex.width;
			TextureScale.w2 = newWidth;
			int num = Mathf.Min(SystemInfo.processorCount, newHeight);
			int num2 = newHeight / num;
			TextureScale.finishCount = 0;
			if (TextureScale.mutex == null)
			{
				TextureScale.mutex = new Mutex(false);
			}
			if (num > 1)
			{
				int i;
				TextureScale.ThreadData threadData;
				for (i = 0; i < num - 1; i++)
				{
					threadData = new TextureScale.ThreadData(num2 * i, num2 * (i + 1));
					new Thread(useBilinear ? new ParameterizedThreadStart(TextureScale.BilinearScale) : new ParameterizedThreadStart(TextureScale.PointScale)).Start(threadData);
				}
				threadData = new TextureScale.ThreadData(num2 * i, newHeight);
				if (useBilinear)
				{
					TextureScale.BilinearScale(threadData);
				}
				else
				{
					TextureScale.PointScale(threadData);
				}
				while (TextureScale.finishCount < num)
				{
					Thread.Sleep(1);
				}
			}
			else
			{
				TextureScale.ThreadData threadData2 = new TextureScale.ThreadData(0, newHeight);
				if (useBilinear)
				{
					TextureScale.BilinearScale(threadData2);
				}
				else
				{
					TextureScale.PointScale(threadData2);
				}
			}
			tex.Resize(newWidth, newHeight);
			tex.SetPixels(TextureScale.newColors);
			tex.Apply();
			TextureScale.texColors = null;
			TextureScale.newColors = null;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00004DE4 File Offset: 0x00002FE4
		public static void BilinearScale(object obj)
		{
			TextureScale.ThreadData threadData = (TextureScale.ThreadData)obj;
			for (int i = threadData.start; i < threadData.end; i++)
			{
				int num = (int)Mathf.Floor((float)i * TextureScale.ratioY);
				int num2 = num * TextureScale.w;
				int num3 = (num + 1) * TextureScale.w;
				int num4 = i * TextureScale.w2;
				for (int j = 0; j < TextureScale.w2; j++)
				{
					int num5 = (int)Mathf.Floor((float)j * TextureScale.ratioX);
					float num6 = (float)j * TextureScale.ratioX - (float)num5;
					TextureScale.newColors[num4 + j] = TextureScale.ColorLerpUnclamped(TextureScale.ColorLerpUnclamped(TextureScale.texColors[num2 + num5], TextureScale.texColors[num2 + num5 + 1], num6), TextureScale.ColorLerpUnclamped(TextureScale.texColors[num3 + num5], TextureScale.texColors[num3 + num5 + 1], num6), (float)i * TextureScale.ratioY - (float)num);
				}
			}
			TextureScale.mutex.WaitOne();
			TextureScale.finishCount++;
			TextureScale.mutex.ReleaseMutex();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00004F08 File Offset: 0x00003108
		public static void PointScale(object obj)
		{
			TextureScale.ThreadData threadData = (TextureScale.ThreadData)obj;
			for (int i = threadData.start; i < threadData.end; i++)
			{
				int num = (int)(TextureScale.ratioY * (float)i) * TextureScale.w;
				int num2 = i * TextureScale.w2;
				for (int j = 0; j < TextureScale.w2; j++)
				{
					TextureScale.newColors[num2 + j] = TextureScale.texColors[(int)((float)num + TextureScale.ratioX * (float)j)];
				}
			}
			TextureScale.mutex.WaitOne();
			TextureScale.finishCount++;
			TextureScale.mutex.ReleaseMutex();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00004FA4 File Offset: 0x000031A4
		private static Color ColorLerpUnclamped(Color c1, Color c2, float value)
		{
			return new Color(c1.r + (c2.r - c1.r) * value, c1.g + (c2.g - c1.g) * value, c1.b + (c2.b - c1.b) * value, c1.a + (c2.a - c1.a) * value);
		}

		// Token: 0x0400001B RID: 27
		private static Color[] texColors;

		// Token: 0x0400001C RID: 28
		private static Color[] newColors;

		// Token: 0x0400001D RID: 29
		private static int w;

		// Token: 0x0400001E RID: 30
		private static float ratioX;

		// Token: 0x0400001F RID: 31
		private static float ratioY;

		// Token: 0x04000020 RID: 32
		private static int w2;

		// Token: 0x04000021 RID: 33
		private static int finishCount;

		// Token: 0x04000022 RID: 34
		private static Mutex mutex;

		// Token: 0x02000040 RID: 64
		public class ThreadData
		{
			// Token: 0x060001B1 RID: 433 RVA: 0x00010E12 File Offset: 0x0000F012
			public ThreadData(int s, int e)
			{
				this.start = s;
				this.end = e;
			}

			// Token: 0x04000149 RID: 329
			public int start;

			// Token: 0x0400014A RID: 330
			public int end;
		}
	}
}
