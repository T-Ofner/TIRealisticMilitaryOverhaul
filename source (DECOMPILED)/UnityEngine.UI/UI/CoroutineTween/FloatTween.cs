using System;
using UnityEngine.Events;

namespace UnityEngine.UI.CoroutineTween
{
	// Token: 0x0200004A RID: 74
	internal struct FloatTween : ITweenValue
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0001705D File Offset: 0x0001525D
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x00017065 File Offset: 0x00015265
		public float startValue
		{
			get
			{
				return this.m_StartValue;
			}
			set
			{
				this.m_StartValue = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0001706E File Offset: 0x0001526E
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x00017076 File Offset: 0x00015276
		public float targetValue
		{
			get
			{
				return this.m_TargetValue;
			}
			set
			{
				this.m_TargetValue = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0001707F File Offset: 0x0001527F
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x00017087 File Offset: 0x00015287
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

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00017090 File Offset: 0x00015290
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x00017098 File Offset: 0x00015298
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

		// Token: 0x060004F5 RID: 1269 RVA: 0x000170A4 File Offset: 0x000152A4
		public void TweenValue(float floatPercentage)
		{
			if (!this.ValidTarget())
			{
				return;
			}
			float num = Mathf.Lerp(this.m_StartValue, this.m_TargetValue, floatPercentage);
			this.m_Target.Invoke(num);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x000170D9 File Offset: 0x000152D9
		public void AddOnChangedCallback(UnityAction<float> callback)
		{
			if (this.m_Target == null)
			{
				this.m_Target = new FloatTween.FloatTweenCallback();
			}
			this.m_Target.AddListener(callback);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000170FA File Offset: 0x000152FA
		public bool GetIgnoreTimescale()
		{
			return this.m_IgnoreTimeScale;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00017102 File Offset: 0x00015302
		public float GetDuration()
		{
			return this.m_Duration;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001710A File Offset: 0x0001530A
		public bool ValidTarget()
		{
			return this.m_Target != null;
		}

		// Token: 0x040001A2 RID: 418
		private FloatTween.FloatTweenCallback m_Target;

		// Token: 0x040001A3 RID: 419
		private float m_StartValue;

		// Token: 0x040001A4 RID: 420
		private float m_TargetValue;

		// Token: 0x040001A5 RID: 421
		private float m_Duration;

		// Token: 0x040001A6 RID: 422
		private bool m_IgnoreTimeScale;

		// Token: 0x020000B7 RID: 183
		public class FloatTweenCallback : UnityEvent<float>
		{
		}
	}
}
