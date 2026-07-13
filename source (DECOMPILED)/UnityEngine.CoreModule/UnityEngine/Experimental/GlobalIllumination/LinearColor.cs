using System;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000412 RID: 1042
	public struct LinearColor
	{
		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x060023FA RID: 9210 RVA: 0x0003BEFC File Offset: 0x0003A0FC
		// (set) Token: 0x060023FB RID: 9211 RVA: 0x0003BF14 File Offset: 0x0003A114
		public float red
		{
			get
			{
				return this.m_red;
			}
			set
			{
				bool flag = value < 0f || value > 1f;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("Red color (" + value.ToString() + ") must be in range [0;1].");
				}
				this.m_red = value;
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x060023FC RID: 9212 RVA: 0x0003BF5C File Offset: 0x0003A15C
		// (set) Token: 0x060023FD RID: 9213 RVA: 0x0003BF74 File Offset: 0x0003A174
		public float green
		{
			get
			{
				return this.m_green;
			}
			set
			{
				bool flag = value < 0f || value > 1f;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("Green color (" + value.ToString() + ") must be in range [0;1].");
				}
				this.m_green = value;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x060023FE RID: 9214 RVA: 0x0003BFBC File Offset: 0x0003A1BC
		// (set) Token: 0x060023FF RID: 9215 RVA: 0x0003BFD4 File Offset: 0x0003A1D4
		public float blue
		{
			get
			{
				return this.m_blue;
			}
			set
			{
				bool flag = value < 0f || value > 1f;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("Blue color (" + value.ToString() + ") must be in range [0;1].");
				}
				this.m_blue = value;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06002400 RID: 9216 RVA: 0x0003C01C File Offset: 0x0003A21C
		// (set) Token: 0x06002401 RID: 9217 RVA: 0x0003C034 File Offset: 0x0003A234
		public float intensity
		{
			get
			{
				return this.m_intensity;
			}
			set
			{
				bool flag = value < 0f;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("Intensity (" + value.ToString() + ") must be positive.");
				}
				this.m_intensity = value;
			}
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x0003C074 File Offset: 0x0003A274
		public static LinearColor Convert(Color color, float intensity)
		{
			Color color2 = (GraphicsSettings.lightsUseLinearIntensity ? color.linear.RGBMultiplied(intensity) : color.RGBMultiplied(intensity).linear);
			float maxColorComponent = color2.maxColorComponent;
			bool flag = color2.r < 0f || color2.g < 0f || color2.b < 0f;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new string[]
				{
					"The input color to be converted must not contain negative values (red: ",
					color2.r.ToString(),
					", green: ",
					color2.g.ToString(),
					", blue: ",
					color2.b.ToString(),
					")."
				}));
			}
			bool flag2 = maxColorComponent <= 1E-20f;
			LinearColor linearColor;
			if (flag2)
			{
				linearColor = LinearColor.Black();
			}
			else
			{
				float num = 1f / color2.maxColorComponent;
				LinearColor linearColor2;
				linearColor2.m_red = color2.r * num;
				linearColor2.m_green = color2.g * num;
				linearColor2.m_blue = color2.b * num;
				linearColor2.m_intensity = maxColorComponent;
				linearColor = linearColor2;
			}
			return linearColor;
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x0003C1A8 File Offset: 0x0003A3A8
		public static LinearColor Black()
		{
			LinearColor linearColor;
			linearColor.m_red = (linearColor.m_green = (linearColor.m_blue = (linearColor.m_intensity = 0f)));
			return linearColor;
		}

		// Token: 0x04000D39 RID: 3385
		private float m_red;

		// Token: 0x04000D3A RID: 3386
		private float m_green;

		// Token: 0x04000D3B RID: 3387
		private float m_blue;

		// Token: 0x04000D3C RID: 3388
		private float m_intensity;
	}
}
