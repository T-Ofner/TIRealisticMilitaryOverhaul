using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008F2 RID: 2290
	public class GraphUI : MonoBehaviour
	{
		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06005784 RID: 22404 RVA: 0x00280C93 File Offset: 0x0027EE93
		private IEnumerable<TIGameState> OrderedTargets
		{
			get
			{
				return TIHistoricalData.States;
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06005785 RID: 22405 RVA: 0x00280C9A File Offset: 0x0027EE9A
		private IEnumerable<string> OrderedAttributes
		{
			get
			{
				if (!(this.Target != null))
				{
					return Enumerable.Empty<string>();
				}
				return TIHistoricalData.GetAttributes(this.Target);
			}
		}

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06005786 RID: 22406 RVA: 0x00280CBB File Offset: 0x0027EEBB
		public TIGameState Target
		{
			get
			{
				return this.OrderedTargets.ToList<TIGameState>().ElementAtOrDefault<TIGameState>(this.TargetDropDown.value);
			}
		}

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06005787 RID: 22407 RVA: 0x00280CD8 File Offset: 0x0027EED8
		public string Attribute
		{
			get
			{
				return this.OrderedAttributes.ToList<string>()[this.AttributeDropdown.value];
			}
		}

		// Token: 0x06005788 RID: 22408 RVA: 0x00280CF8 File Offset: 0x0027EEF8
		private void Start()
		{
			this.XMarks = new List<GameObject>();
			for (int i = 0; i < this.XMarkResolution; i++)
			{
				if (i == 0)
				{
					this.XMarks.Add(this.XMark0);
				}
				else
				{
					this.XMarks.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.XMark0));
				}
				this.XMarks[i].transform.SetParent(this.XMark0.transform.parent, false);
			}
			this.YMarks = new List<GameObject>();
			for (int j = 0; j < this.YMarkResolution; j++)
			{
				if (j == 0)
				{
					this.YMarks.Add(this.YMark0);
				}
				else
				{
					this.YMarks.Add(global::UnityEngine.Object.Instantiate<GameObject>(this.YMark0));
				}
				this.YMarks[j].transform.SetParent(this.YMark0.transform.parent, false);
			}
			foreach (GameObject gameObject in this.XMarks)
			{
				gameObject.transform.localPosition = new Vector3(this.XMarks[0].transform.localPosition.x + (float)(this.XStride * this.XMarks.IndexOf(gameObject)), this.XMarks[0].transform.localPosition.y);
			}
			foreach (GameObject gameObject2 in this.YMarks)
			{
				gameObject2.transform.localPosition = new Vector3(this.YMarks[0].transform.localPosition.x, this.YMarks[0].transform.localPosition.y + (float)(this.YStride * this.YMarks.IndexOf(gameObject2)));
			}
			this.SetLabels();
			this.Lines = new List<GameObject> { this.LinePrefab };
			for (int k = 1; k < this.Resolution - 1; k++)
			{
				GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.LinePrefab);
				gameObject3.transform.SetParent(this.LinePrefab.transform.parent, false);
				this.Lines.Add(gameObject3);
			}
		}

		// Token: 0x06005789 RID: 22409 RVA: 0x00280F84 File Offset: 0x0027F184
		private void FillTargetDropdown()
		{
			this.TargetDropDown.ClearOptions();
			this.TargetDropDown.AddOptions(this.OrderedTargets.Select<TIGameState, TMP_Dropdown.OptionData>((TIGameState x) => new TMP_Dropdown.OptionData(x.displayName)).ToList<TMP_Dropdown.OptionData>());
		}

		// Token: 0x0600578A RID: 22410 RVA: 0x00280FD8 File Offset: 0x0027F1D8
		private void FillAttributeDropdown()
		{
			this.AttributeDropdown.ClearOptions();
			this.AttributeDropdown.AddOptions(this.OrderedAttributes.Select<string, TMP_Dropdown.OptionData>((string x) => new TMP_Dropdown.OptionData(x)).ToList<TMP_Dropdown.OptionData>());
		}

		// Token: 0x0600578B RID: 22411 RVA: 0x0028102C File Offset: 0x0027F22C
		private void SetLabels()
		{
			if (this.Target == null)
			{
				return;
			}
			this.YLabel.text = this.Attribute;
			foreach (GameObject gameObject in this.XMarks)
			{
				gameObject.GetComponentInChildren<TMP_Text>().text = TIHistoricalData.GetLerpDate(this.Target, this.Attribute, (float)this.XMarks.IndexOf(gameObject) / (float)(this.XMarks.Count - 1)).ToShortDateString();
			}
			ValueTuple<float, float> valueRange_Tight = TIHistoricalData.GetValueRange_Tight(this.Target, this.Attribute);
			float item = valueRange_Tight.Item1;
			float item2 = valueRange_Tight.Item2;
			foreach (GameObject gameObject2 in this.YMarks)
			{
				gameObject2.GetComponentInChildren<TMP_Text>().text = Mathf.Lerp(item, item2, (float)this.YMarks.IndexOf(gameObject2) / (float)(this.YMarks.Count - 1)).ToString("N2");
			}
		}

		// Token: 0x0600578C RID: 22412 RVA: 0x00281170 File Offset: 0x0027F370
		private void Update()
		{
			if (this.OrderedTargets.Count<TIGameState>() != this.TargetDropDown.options.Count)
			{
				this.FillTargetDropdown();
			}
			if (this.OrderedAttributes.Count<string>() != this.AttributeDropdown.options.Count)
			{
				this.FillAttributeDropdown();
			}
			TIGameState target = this.Target;
			if (target == null)
			{
				return;
			}
			string attribute = this.Attribute;
			ValueTuple<float, float> valueRange_Tight = TIHistoricalData.GetValueRange_Tight(target, attribute);
			float item = valueRange_Tight.Item1;
			float item2 = valueRange_Tight.Item2;
			float num = -1f;
			float num2 = -1f;
			int i = 0;
			while (i < this.Resolution)
			{
				float num3 = (float)i / (float)this.Lines.Count;
				float num4 = (TIHistoricalData.Sample(target, attribute, num3) - item) / (item2 - item);
				if (i <= 0)
				{
					goto IL_02C3;
				}
				GameObject gameObject = this.Lines[i - 1];
				RectTransform rectTransform = gameObject.transform as RectTransform;
				Vector2 vector = new Vector2(this.XMarks.First<GameObject>().transform.localPosition.x + (float)((this.XMarks.Count - 1) * this.XStride) * num, this.YMarks.First<GameObject>().transform.localPosition.y + (float)((this.YMarks.Count - 1) * this.YStride) * num2);
				Vector2 vector2 = new Vector2(this.XMarks.First<GameObject>().transform.localPosition.x + (float)((this.XMarks.Count - 1) * this.XStride) * num3, this.YMarks.First<GameObject>().transform.localPosition.y + (float)((this.YMarks.Count - 1) * this.YStride) * num4);
				if (!float.IsNaN(vector.x) && !float.IsNaN(vector.y) && !float.IsNaN(vector2.x) && !float.IsNaN(vector2.y))
				{
					gameObject.transform.localPosition = Vector2.Lerp(gameObject.transform.localPosition, vector, Time.deltaTime * this.AnimationSpeed);
					float num5 = Vector3.SignedAngle(Vector2.right, vector2 - vector, Vector3.forward);
					gameObject.transform.rotation = Quaternion.Lerp(gameObject.transform.rotation, Quaternion.Euler(0f, 0f, num5), Time.deltaTime * this.AnimationSpeed);
					float num6 = Vector2.Distance(vector, vector2);
					Vector2 vector3 = new Vector2(num6, this.LineThickness);
					rectTransform.sizeDelta = Vector2.Lerp(rectTransform.sizeDelta, vector3, Time.deltaTime * this.AnimationSpeed);
					goto IL_02C3;
				}
				rectTransform.sizeDelta = Vector2.zero;
				IL_02CB:
				i++;
				continue;
				IL_02C3:
				num = num3;
				num2 = num4;
				goto IL_02CB;
			}
		}

		// Token: 0x0600578D RID: 22413 RVA: 0x0028145B File Offset: 0x0027F65B
		public void OnTargetChanged()
		{
			this.FillAttributeDropdown();
			this.AttributeDropdown.SetValueWithoutNotify(0);
			this.SetLabels();
		}

		// Token: 0x0600578E RID: 22414 RVA: 0x00281475 File Offset: 0x0027F675
		public void OnAttributeChanged()
		{
			this.SetLabels();
		}

		// Token: 0x04003EEA RID: 16106
		public TMP_Dropdown TargetDropDown;

		// Token: 0x04003EEB RID: 16107
		public TMP_Dropdown AttributeDropdown;

		// Token: 0x04003EEC RID: 16108
		public TMP_Text YLabel;

		// Token: 0x04003EED RID: 16109
		public GameObject XMark0;

		// Token: 0x04003EEE RID: 16110
		public GameObject YMark0;

		// Token: 0x04003EEF RID: 16111
		public int XMarkResolution;

		// Token: 0x04003EF0 RID: 16112
		public int XStride;

		// Token: 0x04003EF1 RID: 16113
		public int YMarkResolution;

		// Token: 0x04003EF2 RID: 16114
		public int YStride;

		// Token: 0x04003EF3 RID: 16115
		public int Resolution;

		// Token: 0x04003EF4 RID: 16116
		public float LineThickness = 2f;

		// Token: 0x04003EF5 RID: 16117
		public float AnimationSpeed = 4f;

		// Token: 0x04003EF6 RID: 16118
		private List<GameObject> XMarks;

		// Token: 0x04003EF7 RID: 16119
		private List<GameObject> YMarks;

		// Token: 0x04003EF8 RID: 16120
		public GameObject LinePrefab;

		// Token: 0x04003EF9 RID: 16121
		private List<GameObject> Lines;
	}
}
