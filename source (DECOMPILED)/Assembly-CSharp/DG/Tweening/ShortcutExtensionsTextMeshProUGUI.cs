using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

namespace DG.Tweening
{
	// Token: 0x02000540 RID: 1344
	public static class ShortcutExtensionsTextMeshProUGUI
	{
		// Token: 0x0600227A RID: 8826 RVA: 0x000B2F1C File Offset: 0x000B111C
		public static Tweener DOColor(this TextMeshProUGUI target, Color endValue, float duration)
		{
			return DOTween.To(() => target.color, delegate(Color x)
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x000B2F60 File Offset: 0x000B1160
		public static Tweener DOFaceColor(this TextMeshProUGUI target, Color32 endValue, float duration)
		{
			return DOTween.To(() => target.faceColor, delegate(Color x)
			{
				target.faceColor = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x000B2FAC File Offset: 0x000B11AC
		public static Tweener DOOutlineColor(this TextMeshProUGUI target, Color32 endValue, float duration)
		{
			return DOTween.To(() => target.outlineColor, delegate(Color x)
			{
				target.outlineColor = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x000B2FF5 File Offset: 0x000B11F5
		public static Tweener DOGlowColor(this TextMeshProUGUI target, Color endValue, float duration, bool useSharedMaterial = false)
		{
			if (!useSharedMaterial)
			{
				return target.fontMaterial.DOColor(endValue, "_GlowColor", duration).SetTarget(target);
			}
			return target.fontSharedMaterial.DOColor(endValue, "_GlowColor", duration).SetTarget(target);
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x000B302C File Offset: 0x000B122C
		public static Tweener DOFade(this TextMeshProUGUI target, float endValue, float duration)
		{
			return DOTween.ToAlpha(() => target.color, delegate(Color x)
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x000B3070 File Offset: 0x000B1270
		public static Tweener DOFaceFade(this TextMeshProUGUI target, float endValue, float duration)
		{
			return DOTween.ToAlpha(() => target.faceColor, delegate(Color x)
			{
				target.faceColor = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x000B30B4 File Offset: 0x000B12B4
		public static Tweener DOScale(this TextMeshProUGUI target, float endValue, float duration)
		{
			Transform t = target.transform;
			Vector3 vector = new Vector3(endValue, endValue, endValue);
			return DOTween.To(() => t.localScale, delegate(Vector3 x)
			{
				t.localScale = x;
			}, vector, duration).SetTarget(target);
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x000B3104 File Offset: 0x000B1304
		public static Tweener DOFontSize(this TextMeshProUGUI target, float endValue, float duration)
		{
			return DOTween.To(() => target.fontSize, delegate(float x)
			{
				target.fontSize = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x000B3148 File Offset: 0x000B1348
		public static Tweener DOMaxVisibleCharacters(this TextMeshProUGUI target, int endValue, float duration)
		{
			return DOTween.To(() => target.maxVisibleCharacters, delegate(int x)
			{
				target.maxVisibleCharacters = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x000B318C File Offset: 0x000B138C
		public static Tweener DOText(this TextMeshProUGUI target, string endValue, float duration, bool richTextEnabled = true, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = null)
		{
			return DOTween.To(() => target.text, delegate(string x)
			{
				target.text = x;
			}, endValue, duration).SetOptions(richTextEnabled, scrambleMode, scrambleChars).SetTarget(target);
		}
	}
}
