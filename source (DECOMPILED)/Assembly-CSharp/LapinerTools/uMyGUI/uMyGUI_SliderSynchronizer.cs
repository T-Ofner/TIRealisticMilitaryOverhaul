using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LapinerTools.uMyGUI
{
	// Token: 0x02000525 RID: 1317
	public class uMyGUI_SliderSynchronizer : MonoBehaviour
	{
		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x000A9694 File Offset: 0x000A7894
		// (set) Token: 0x060020B7 RID: 8375 RVA: 0x000A969C File Offset: 0x000A789C
		public Slider[] Sliders
		{
			get
			{
				return this.m_sliders;
			}
			set
			{
				this.m_sliders = value;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060020B8 RID: 8376 RVA: 0x000A96A5 File Offset: 0x000A78A5
		public bool IsSynchronizeOnStart
		{
			get
			{
				return this.m_isSynchronizeOnStart;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060020B9 RID: 8377 RVA: 0x000A96AD File Offset: 0x000A78AD
		public float Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x000A96B8 File Offset: 0x000A78B8
		private void Start()
		{
			if (this.m_sliders.Length != 0)
			{
				this.m_value = this.m_sliders[0].value;
			}
			for (int i = 0; i < this.m_sliders.Length; i++)
			{
				this.m_sliders[i].onValueChanged.AddListener(new UnityAction<float>(this.OnSliderChanged));
			}
			if (this.m_isSynchronizeOnStart)
			{
				this.OnSliderChanged(this.m_value);
			}
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x000A9728 File Offset: 0x000A7928
		private void OnDestroy()
		{
			for (int i = 0; i < this.m_sliders.Length; i++)
			{
				this.m_sliders[i].onValueChanged.RemoveListener(new UnityAction<float>(this.OnSliderChanged));
			}
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x000A9768 File Offset: 0x000A7968
		private void OnSliderChanged(float p_value)
		{
			this.m_value = p_value;
			for (int i = 0; i < this.m_sliders.Length; i++)
			{
				if (this.m_sliders[i].value != this.m_value)
				{
					this.m_sliders[i].value = this.m_value;
				}
			}
		}

		// Token: 0x040018F6 RID: 6390
		[SerializeField]
		private Slider[] m_sliders = new Slider[0];

		// Token: 0x040018F7 RID: 6391
		[SerializeField]
		private bool m_isSynchronizeOnStart = true;

		// Token: 0x040018F8 RID: 6392
		[SerializeField]
		private float m_value;
	}
}
