using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

namespace DG.Tweening
{
	// Token: 0x0200053F RID: 1343
	public static class ShortcutExtensionsTextMeshPro
	{
		// Token: 0x06002270 RID: 8816 RVA: 0x000B2C5C File Offset: 0x000B0E5C
		public static Tweener DOColor(this TextMeshPro target, Color endValue, float duration)
		{
			return DOTween.To(() => target.color, delegate(Color x)
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x000B2CA0 File Offset: 0x000B0EA0
		public static Tweener DOFaceColor(this TextMeshPro target, Color32 endValue, float duration)
		{
			return DOTween.To(() => target.faceColor, delegate(Color x)
			{
				target.faceColor = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x000B2CEC File Offset: 0x000B0EEC
		public static Tweener DOOutlineColor(this TextMeshPro target, Color32 endValue, float duration)
		{
			return DOTween.To(() => target.outlineColor, delegate(Color x)
			{
				target.outlineColor = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x000B2D35 File Offset: 0x000B0F35
		public static Tweener DOGlowColor(this TextMeshPro target, Color endValue, float duration, bool useSharedMaterial = false)
		{
			if (!useSharedMaterial)
			{
				return target.fontMaterial.DOColor(endValue, "_GlowColor", duration).SetTarget(target);
			}
			return target.fontSharedMaterial.DOColor(endValue, "_GlowColor", duration).SetTarget(target);
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x000B2D6C File Offset: 0x000B0F6C
		public static Tweener DOFade(this TextMeshPro target, float endValue, float duration)
		{
			return DOTween.ToAlpha(() => target.color, delegate(Color x)
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x000B2DB0 File Offset: 0x000B0FB0
		public static Tweener DOFaceFade(this TextMeshPro target, float endValue, float duration)
		{
			return DOTween.ToAlpha(() => target.faceColor, delegate(Color x)
			{
				target.faceColor = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x000B2DF4 File Offset: 0x000B0FF4
		public static Tweener DOScale(this TextMeshPro target, float endValue, float duration)
		{
			Transform t = target.transform;
			Vector3 vector = new Vector3(endValue, endValue, endValue);
			return DOTween.To(() => t.localScale, delegate(Vector3 x)
			{
				t.localScale = x;
			}, vector, duration).SetTarget(target);
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x000B2E44 File Offset: 0x000B1044
		public static Tweener DOFontSize(this TextMeshPro target, float endValue, float duration)
		{
			return DOTween.To(() => target.fontSize, delegate(float x)
			{
				target.fontSize = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002278 RID: 8824 RVA: 0x000B2E88 File Offset: 0x000B1088
		public static Tweener DOMaxVisibleCharacters(this TextMeshPro target, int endValue, float duration)
		{
			return DOTween.To(() => target.maxVisibleCharacters, delegate(int x)
			{
				target.maxVisibleCharacters = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002279 RID: 8825 RVA: 0x000B2ECC File Offset: 0x000B10CC
		public static Tweener DOText(this TextMeshPro target, string endValue, float duration, bool richTextEnabled = true, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = null)
		{
			return DOTween.To(() => target.text, delegate(string x)
			{
				target.text = x;
			}, endValue, duration).SetOptions(richTextEnabled, scrambleMode, scrambleChars).SetTarget(target);
		}
	}
}
