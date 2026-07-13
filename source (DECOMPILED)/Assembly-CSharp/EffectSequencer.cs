using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000017 RID: 23
public class EffectSequencer : AbstractEffectController
{
	// Token: 0x060000A1 RID: 161 RVA: 0x00005FF6 File Offset: 0x000041F6
	protected override void Start()
	{
		base.Start();
		Array.Sort<EffectSequencer.SequencedEffect>(this.m_effects, new EffectSequencer.SequencedEffectComparer());
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x0000600E File Offset: 0x0000420E
	public override void CleanUp()
	{
		this.m_playingEffects.Clear();
		this.m_curTime = 0f;
		this.m_curEffectIndex = 0;
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00006030 File Offset: 0x00004230
	private void StepSequence(float deltaTime)
	{
		this.m_curTime += deltaTime * this.m_playbackSpeed;
		for (int i = this.m_curEffectIndex; i < this.m_effects.Length; i++)
		{
			if (this.m_effects[i].time <= this.m_curTime)
			{
				AbstractEffectController curEffect = this.m_effects[i].effect;
				curEffect.OnCompleted += delegate
				{
					this.m_playingEffects.Remove(curEffect);
				};
				if (!this.m_playingEffects.Contains(curEffect))
				{
					this.m_playingEffects.Add(curEffect);
				}
				curEffect.Play();
				this.m_curEffectIndex = i + 1;
			}
		}
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x000060FC File Offset: 0x000042FC
	protected override void OnPlay()
	{
		this.StepSequence(0f);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00006109 File Offset: 0x00004309
	protected override void OnUpdate(float deltaTime)
	{
		this.StepSequence(deltaTime);
		if (this.m_curEffectIndex >= this.m_effects.Length && this.m_playingEffects.Count == 0)
		{
			base.EffectCompleted();
		}
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00006138 File Offset: 0x00004338
	protected override void OnStop()
	{
		for (int i = this.m_playingEffects.Count - 1; i >= 0; i--)
		{
			this.m_playingEffects[i].Stop();
		}
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x0000616E File Offset: 0x0000436E
	protected override void OnPause()
	{
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00006170 File Offset: 0x00004370
	protected override void OnUnPause()
	{
	}

	// Token: 0x0400008A RID: 138
	[SerializeField]
	private float m_playbackSpeed = 1f;

	// Token: 0x0400008B RID: 139
	[SerializeField]
	private EffectSequencer.SequencedEffect[] m_effects;

	// Token: 0x0400008C RID: 140
	private List<AbstractEffectController> m_playingEffects = new List<AbstractEffectController>();

	// Token: 0x0400008D RID: 141
	private int m_curEffectIndex;

	// Token: 0x0400008E RID: 142
	private float m_curTime;

	// Token: 0x02000AAE RID: 2734
	[Serializable]
	public struct SequencedEffect
	{
		// Token: 0x040047AA RID: 18346
		[SerializeField]
		private string label;

		// Token: 0x040047AB RID: 18347
		public float time;

		// Token: 0x040047AC RID: 18348
		public AbstractEffectController effect;
	}

	// Token: 0x02000AAF RID: 2735
	private class SequencedEffectComparer : IComparer<EffectSequencer.SequencedEffect>
	{
		// Token: 0x0600656A RID: 25962 RVA: 0x002F316E File Offset: 0x002F136E
		public int Compare(EffectSequencer.SequencedEffect x, EffectSequencer.SequencedEffect y)
		{
			return (int)Mathf.Sign(x.time - y.time);
		}
	}
}
