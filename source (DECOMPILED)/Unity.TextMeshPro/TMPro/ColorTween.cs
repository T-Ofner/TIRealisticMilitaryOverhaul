using System;
using UnityEngine;
using UnityEngine.Events;

namespace TMPro
{
	// Token: 0x0200001D RID: 29
	internal struct ColorTween : ITweenValue
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002E27 File Offset: 0x00001027
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002E2F File Offset: 0x0000102F
		public Color startColor
		{
			get
			{
				return this.m_StartColor;
			}
			set
			{
				this.m_StartColor = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00002E38 File Offset: 0x00001038
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00002E40 File Offset: 0x00001040
		public Color targetColor
		{
			get
			{
				return this.m_TargetColor;
			}
			set
			{
				this.m_TargetColor = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00002E49 File Offset: 0x00001049
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00002E51 File Offset: 0x00001051
		public ColorTween.ColorTweenMode tweenMode
		{
			get
			{
				return this.m_TweenMode;
			}
			set
			{
				this.m_TweenMode = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002E5A File Offset: 0x0000105A
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00002E62 File Offset: 0x00001062
		public float duration
		{
			get
			{
				return this.m_Duration;
			}
			set
			{
				this.m_Duration = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002E6B File Offset: 0x0000106B
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002E73 File Offset: 0x00001073
		public bool ignoreTimeScale
		{
			get
			{
				return this.m_IgnoreTimeScale;
			}
			set
			{
				this.m_IgnoreTimeScale = value;
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00002E7C File Offset: 0x0000107C
		public void TweenValue(float floatPercentage)
		{
			if (!this.ValidTarget())
			{
				return;
			}
			Color color = Color.Lerp(this.m_StartColor, this.m_TargetColor, floatPercentage);
			if (this.m_TweenMode == ColorTween.ColorTweenMode.Alpha)
			{
				color.r = this.m_StartColor.r;
				color.g = this.m_StartColor.g;
				color.b = this.m_StartColor.b;
			}
			else if (this.m_TweenMode == ColorTween.ColorTweenMode.RGB)
			{
				color.a = this.m_StartColor.a;
			}
			this.m_Target.Invoke(color);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002F0D File Offset: 0x0000110D
		public void AddOnChangedCallback(UnityAction<Color> callback)
		{
			if (this.m_Target == null)
			{
				this.m_Target = new ColorTween.ColorTweenCallback();
			}
			this.m_Target.AddListener(callback);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002F2E File Offset: 0x0000112E
		public bool GetIgnoreTimescale()
		{
			return this.m_IgnoreTimeScale;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002F36 File Offset: 0x00001136
		public float GetDuration()
		{
			return this.m_Duration;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002F3E File Offset: 0x0000113E
		public bool ValidTarget()
		{
			return this.m_Target != null;
		}

		// Token: 0x04000075 RID: 117
		private ColorTween.ColorTweenCallback m_Target;

		// Token: 0x04000076 RID: 118
		private Color m_StartColor;

		// Token: 0x04000077 RID: 119
		private Color m_TargetColor;

		// Token: 0x04000078 RID: 120
		private ColorTween.ColorTweenMode m_TweenMode;

		// Token: 0x04000079 RID: 121
		private float m_Duration;

		// Token: 0x0400007A RID: 122
		private bool m_IgnoreTimeScale;

		// Token: 0x02000087 RID: 135
		public enum ColorTweenMode
		{
			// Token: 0x040005F3 RID: 1523
			All,
			// Token: 0x040005F4 RID: 1524
			RGB,
			// Token: 0x040005F5 RID: 1525
			Alpha
		}

		// Token: 0x02000088 RID: 136
		public class ColorTweenCallback : UnityEvent<Color>
		{
		}
	}
}
