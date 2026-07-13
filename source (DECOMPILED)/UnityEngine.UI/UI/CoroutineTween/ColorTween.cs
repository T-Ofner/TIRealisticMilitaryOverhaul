using System;
using UnityEngine.Events;

namespace UnityEngine.UI.CoroutineTween
{
	// Token: 0x02000049 RID: 73
	internal struct ColorTween : ITweenValue
	{
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00016F3B File Offset: 0x0001513B
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x00016F43 File Offset: 0x00015143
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

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00016F4C File Offset: 0x0001514C
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00016F54 File Offset: 0x00015154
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

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00016F5D File Offset: 0x0001515D
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00016F65 File Offset: 0x00015165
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

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00016F6E File Offset: 0x0001516E
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00016F76 File Offset: 0x00015176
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

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00016F7F File Offset: 0x0001517F
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00016F87 File Offset: 0x00015187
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

		// Token: 0x060004E8 RID: 1256 RVA: 0x00016F90 File Offset: 0x00015190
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

		// Token: 0x060004E9 RID: 1257 RVA: 0x00017021 File Offset: 0x00015221
		public void AddOnChangedCallback(UnityAction<Color> callback)
		{
			if (this.m_Target == null)
			{
				this.m_Target = new ColorTween.ColorTweenCallback();
			}
			this.m_Target.AddListener(callback);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00017042 File Offset: 0x00015242
		public bool GetIgnoreTimescale()
		{
			return this.m_IgnoreTimeScale;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001704A File Offset: 0x0001524A
		public float GetDuration()
		{
			return this.m_Duration;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00017052 File Offset: 0x00015252
		public bool ValidTarget()
		{
			return this.m_Target != null;
		}

		// Token: 0x0400019C RID: 412
		private ColorTween.ColorTweenCallback m_Target;

		// Token: 0x0400019D RID: 413
		private Color m_StartColor;

		// Token: 0x0400019E RID: 414
		private Color m_TargetColor;

		// Token: 0x0400019F RID: 415
		private ColorTween.ColorTweenMode m_TweenMode;

		// Token: 0x040001A0 RID: 416
		private float m_Duration;

		// Token: 0x040001A1 RID: 417
		private bool m_IgnoreTimeScale;

		// Token: 0x020000B5 RID: 181
		public enum ColorTweenMode
		{
			// Token: 0x0400030C RID: 780
			All,
			// Token: 0x0400030D RID: 781
			RGB,
			// Token: 0x0400030E RID: 782
			Alpha
		}

		// Token: 0x020000B6 RID: 182
		public class ColorTweenCallback : UnityEvent<Color>
		{
		}
	}
}
