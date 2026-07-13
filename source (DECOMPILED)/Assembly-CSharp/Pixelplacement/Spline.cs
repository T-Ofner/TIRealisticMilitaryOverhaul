using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pixelplacement
{
	// Token: 0x02000511 RID: 1297
	[ExecuteInEditMode]
	public class Spline : MonoBehaviour
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06001FEE RID: 8174 RVA: 0x000A5FE8 File Offset: 0x000A41E8
		// (remove) Token: 0x06001FEF RID: 8175 RVA: 0x000A6020 File Offset: 0x000A4220
		public event Action OnSplineChanged;

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001FF0 RID: 8176 RVA: 0x000A6055 File Offset: 0x000A4255
		// (set) Token: 0x06001FF1 RID: 8177 RVA: 0x000A605D File Offset: 0x000A425D
		public float Length { get; private set; }

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001FF2 RID: 8178 RVA: 0x000A6068 File Offset: 0x000A4268
		public SplineAnchor[] Anchors
		{
			get
			{
				if (this.loop != this._wasLooping)
				{
					this._previousAnchorCount = -1;
					this._wasLooping = this.loop;
				}
				if (!this.loop)
				{
					if (base.transform.childCount != this._previousAnchorCount || base.transform.childCount == 0)
					{
						this._anchors = base.GetComponentsInChildren<SplineAnchor>();
						this._previousAnchorCount = base.transform.childCount;
					}
					return this._anchors;
				}
				if (base.transform.childCount != this._previousAnchorCount || base.transform.childCount == 0)
				{
					this._anchors = base.GetComponentsInChildren<SplineAnchor>();
					Array.Resize<SplineAnchor>(ref this._anchors, this._anchors.Length + 1);
					this._anchors[this._anchors.Length - 1] = this._anchors[0];
					this._previousAnchorCount = base.transform.childCount;
				}
				return this._anchors;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001FF3 RID: 8179 RVA: 0x000A6153 File Offset: 0x000A4353
		public Color SecondaryColor
		{
			get
			{
				return Color.Lerp(this.color, Color.black, 0.2f);
			}
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x000A616A File Offset: 0x000A436A
		private void Reset()
		{
			if (this.Anchors.Length < 2)
			{
				this.AddAnchors(2 - this.Anchors.Length);
			}
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x000A6188 File Offset: 0x000A4388
		private void Update()
		{
			if (this.followers != null && this.followers.Length != 0 && this.Anchors.Length >= 2)
			{
				bool flag = false;
				if (this._anchorsChanged || this._previousChildCount != base.transform.childCount || this.direction != this._previousDirection || this.loop != this._previousLoopChoice)
				{
					this._previousChildCount = base.transform.childCount;
					this._previousLoopChoice = this.loop;
					this._previousDirection = this.direction;
					this._anchorsChanged = false;
					flag = true;
				}
				for (int i = 0; i < this.followers.Length; i++)
				{
					if (this.followers[i].WasMoved || flag)
					{
						this.followers[i].UpdateOrientation(this);
					}
				}
			}
			bool flag2 = false;
			if (this.Anchors.Length > 1)
			{
				for (int j = 0; j < this.Anchors.Length; j++)
				{
					if (this.Anchors[j].Changed)
					{
						flag2 = true;
						this.Anchors[j].Changed = false;
						this._anchorsChanged = true;
					}
					if (!this.loop)
					{
						if (j == 0)
						{
							this.Anchors[j].SetTangentStatus(false, true);
						}
						else if (j == this.Anchors.Length - 1)
						{
							this.Anchors[j].SetTangentStatus(true, false);
						}
						else
						{
							this.Anchors[j].SetTangentStatus(true, true);
						}
					}
					else
					{
						this.Anchors[j].SetTangentStatus(true, true);
					}
				}
			}
			if (this._previousLength != this.Anchors.Length || flag2)
			{
				this.HangleLengthChange();
				this._previousLength = this.Anchors.Length;
			}
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x000A632B File Offset: 0x000A452B
		private void HangleLengthChange()
		{
			this._lengthDirty = true;
			Action onSplineChanged = this.OnSplineChanged;
			if (onSplineChanged == null)
			{
				return;
			}
			onSplineChanged();
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x000A6344 File Offset: 0x000A4544
		private float Reparam(float percent)
		{
			if (this._lengthDirty)
			{
				this.CalculateLength();
			}
			for (int i = 0; i < this._splineReparams.Count; i++)
			{
				float num = this._splineReparams[i].length / this.Length;
				if (num == percent)
				{
					return this._splineReparams[i].percentage;
				}
				if (num > percent)
				{
					float num2 = this._splineReparams[i - 1].length / this.Length;
					float num3 = num - num2;
					float num4 = (percent - num2) / num3;
					return Mathf.Lerp(this._splineReparams[i - 1].percentage, this._splineReparams[i].percentage, num4);
				}
			}
			return 0f;
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x000A6408 File Offset: 0x000A4608
		public void CalculateLength()
		{
			int num = (this.Anchors.Length - 1) * this._slicesPerCurve;
			this.Length = 0f;
			this._splineReparams.Clear();
			this._splineReparams.Add(new Spline.SplineReparam(0f, 0f));
			for (int i = 1; i < num + 1; i++)
			{
				float num2 = (float)i / (float)num;
				float num3 = (float)(i - 1) / (float)num;
				Vector3 position = this.GetPosition(num3, false);
				Vector3 position2 = this.GetPosition(num2, false);
				float num4 = Vector3.Distance(position, position2);
				this.Length += num4;
				this._splineReparams.Add(new Spline.SplineReparam(this.Length, num2));
			}
			this._lengthDirty = false;
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x000A64BB File Offset: 0x000A46BB
		public Vector3 Up(float percentage, bool normalized = true)
		{
			return Quaternion.LookRotation(this.GetDirection(percentage, normalized)) * Vector3.up;
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x000A64D4 File Offset: 0x000A46D4
		public Vector3 Right(float percentage, bool normalized = true)
		{
			return Quaternion.LookRotation(this.GetDirection(percentage, normalized)) * Vector3.right;
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x000A64ED File Offset: 0x000A46ED
		public Vector3 Forward(float percentage, bool normalized = true)
		{
			return this.GetDirection(percentage, normalized);
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x000A64F8 File Offset: 0x000A46F8
		public Vector3 GetDirection(float percentage, bool normalized = true)
		{
			if (normalized)
			{
				percentage = this.Reparam(percentage);
			}
			CurveDetail curve = this.GetCurve(percentage);
			if (curve.currentCurve < 0)
			{
				return Vector3.zero;
			}
			SplineAnchor splineAnchor = this.Anchors[curve.currentCurve];
			SplineAnchor splineAnchor2 = this.Anchors[curve.currentCurve + 1];
			return BezierCurves.GetFirstDerivative(splineAnchor.Anchor.position, splineAnchor2.Anchor.position, splineAnchor.OutTangent.position, splineAnchor2.InTangent.position, curve.currentCurvePercentage).normalized;
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x000A6588 File Offset: 0x000A4788
		public Vector3 GetPosition(float percentage, bool normalized = true)
		{
			if (normalized)
			{
				percentage = this.Reparam(percentage);
			}
			CurveDetail curve = this.GetCurve(percentage);
			if (curve.currentCurve < 0)
			{
				return Vector3.zero;
			}
			SplineAnchor splineAnchor = this.Anchors[curve.currentCurve];
			SplineAnchor splineAnchor2 = this.Anchors[curve.currentCurve + 1];
			return BezierCurves.GetPoint(splineAnchor.Anchor.position, splineAnchor2.Anchor.position, splineAnchor.OutTangent.position, splineAnchor2.InTangent.position, curve.currentCurvePercentage, true, 100);
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x000A6610 File Offset: 0x000A4810
		public Vector3 GetPosition(float percentage, Vector3 relativeOffset, bool normalized = true)
		{
			if (normalized)
			{
				percentage = this.Reparam(percentage);
			}
			Vector3 position = this.GetPosition(percentage, true);
			Quaternion quaternion = Quaternion.LookRotation(this.GetDirection(percentage, true));
			Vector3 vector = quaternion * Vector3.up;
			Vector3 vector2 = quaternion * Vector3.right;
			Vector3 vector3 = quaternion * Vector3.forward;
			return position + vector2 * relativeOffset.x + vector * relativeOffset.y + vector3 * relativeOffset.z;
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x000A6694 File Offset: 0x000A4894
		public float ClosestPoint(Vector3 point, int divisions = 100)
		{
			if (divisions <= 0)
			{
				divisions = 1;
			}
			float num = float.MaxValue;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			float num2 = 0f;
			for (float num3 = 0f; num3 < (float)(divisions + 1); num3 += 1f)
			{
				float num4 = num3 / (float)divisions;
				float sqrMagnitude = (this.GetPosition(num4, true) - point).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					num2 = num4;
				}
			}
			return num2;
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x000A6714 File Offset: 0x000A4914
		public GameObject[] AddAnchors(int count)
		{
			GameObject gameObject = Resources.Load("Anchor") as GameObject;
			GameObject[] array = new GameObject[count];
			for (int i = 0; i < count; i++)
			{
				Transform transform = null;
				Transform transform2 = null;
				if (this.Anchors.Length == 1)
				{
					transform = base.transform;
					transform2 = this.Anchors[0].transform;
				}
				else if (this.Anchors.Length > 1)
				{
					transform = this.Anchors[this.Anchors.Length - 2].transform;
					transform2 = this.Anchors[this.Anchors.Length - 1].transform;
				}
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject);
				gameObject2.name = gameObject2.name.Replace("(Clone)", "");
				SplineAnchor component = gameObject2.GetComponent<SplineAnchor>();
				component.tangentMode = this.defaultTangentMode;
				gameObject2.transform.parent = base.transform;
				gameObject2.transform.rotation = Quaternion.LookRotation(base.transform.forward);
				component.InTangent.Translate(Vector3.up * 0.5f);
				component.OutTangent.Translate(Vector3.up * -0.5f);
				if (transform != null && transform2 != null)
				{
					Vector3 vector = (transform2.position - transform.position).normalized;
					if (vector == Vector3.zero)
					{
						vector = base.transform.forward;
					}
					gameObject2.transform.position = transform2.transform.position + vector * 1.5f;
				}
				else
				{
					gameObject2.transform.localPosition = Vector3.zero;
				}
				array[i] = gameObject2;
			}
			return array;
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x000A68D4 File Offset: 0x000A4AD4
		public CurveDetail GetCurve(float percentage)
		{
			if (this.loop)
			{
				percentage = Mathf.Repeat(percentage, 1f);
			}
			else
			{
				percentage = Mathf.Clamp01(percentage);
			}
			if (this.Anchors.Length == 2)
			{
				if (this.direction == SplineDirection.Backwards)
				{
					percentage = 1f - percentage;
				}
				return new CurveDetail(0, percentage);
			}
			this._curveCount = this.Anchors.Length - 1;
			this._currentCurve = (float)this._curveCount * percentage;
			if ((int)this._currentCurve == this._curveCount)
			{
				this._currentCurve = (float)(this._curveCount - 1);
				this._curvePercentage = 1f;
			}
			else
			{
				this._curvePercentage = this._currentCurve - (float)((int)this._currentCurve);
			}
			this._currentCurve = (float)((int)this._currentCurve);
			this._operatingCurve = (int)this._currentCurve;
			if (this.direction == SplineDirection.Backwards)
			{
				this._curvePercentage = 1f - this._curvePercentage;
				this._operatingCurve = this._curveCount - 1 - this._operatingCurve;
			}
			return new CurveDetail(this._operatingCurve, this._curvePercentage);
		}

		// Token: 0x04001863 RID: 6243
		public Color color = Color.yellow;

		// Token: 0x04001864 RID: 6244
		[Range(0f, 1f)]
		public float toolScale = 0.1f;

		// Token: 0x04001865 RID: 6245
		public TangentMode defaultTangentMode;

		// Token: 0x04001866 RID: 6246
		public SplineDirection direction;

		// Token: 0x04001867 RID: 6247
		public bool loop;

		// Token: 0x04001868 RID: 6248
		public SplineFollower[] followers;

		// Token: 0x04001869 RID: 6249
		private SplineAnchor[] _anchors;

		// Token: 0x0400186A RID: 6250
		private int _curveCount;

		// Token: 0x0400186B RID: 6251
		private int _previousAnchorCount;

		// Token: 0x0400186C RID: 6252
		private int _previousChildCount;

		// Token: 0x0400186D RID: 6253
		private bool _wasLooping;

		// Token: 0x0400186E RID: 6254
		private bool _previousLoopChoice;

		// Token: 0x0400186F RID: 6255
		private bool _anchorsChanged;

		// Token: 0x04001870 RID: 6256
		private SplineDirection _previousDirection;

		// Token: 0x04001871 RID: 6257
		private float _curvePercentage;

		// Token: 0x04001872 RID: 6258
		private int _operatingCurve;

		// Token: 0x04001873 RID: 6259
		private float _currentCurve;

		// Token: 0x04001874 RID: 6260
		private int _previousLength;

		// Token: 0x04001875 RID: 6261
		private int _slicesPerCurve = 10;

		// Token: 0x04001876 RID: 6262
		private List<Spline.SplineReparam> _splineReparams = new List<Spline.SplineReparam>();

		// Token: 0x04001877 RID: 6263
		private bool _lengthDirty = true;

		// Token: 0x02000C7D RID: 3197
		private class SplineReparam
		{
			// Token: 0x06006C8F RID: 27791 RVA: 0x002FEB2D File Offset: 0x002FCD2D
			public SplineReparam(float length, float percentage)
			{
				this.length = length;
				this.percentage = percentage;
			}

			// Token: 0x04004E3B RID: 20027
			public float length;

			// Token: 0x04004E3C RID: 20028
			public float percentage;
		}
	}
}
