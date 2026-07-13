using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000442 RID: 1090
public class UILineRenderer : Graphic
{
	// Token: 0x17000331 RID: 817
	// (get) Token: 0x060016D5 RID: 5845 RVA: 0x00076085 File Offset: 0x00074285
	public override Texture mainTexture
	{
		get
		{
			if (!(this.m_Texture == null))
			{
				return this.m_Texture;
			}
			return Graphic.s_WhiteTexture;
		}
	}

	// Token: 0x17000332 RID: 818
	// (get) Token: 0x060016D6 RID: 5846 RVA: 0x000760A1 File Offset: 0x000742A1
	// (set) Token: 0x060016D7 RID: 5847 RVA: 0x000760A9 File Offset: 0x000742A9
	public Texture texture
	{
		get
		{
			return this.m_Texture;
		}
		set
		{
			if (this.m_Texture == value)
			{
				return;
			}
			this.m_Texture = value;
			this.SetVerticesDirty();
			this.SetMaterialDirty();
		}
	}

	// Token: 0x17000333 RID: 819
	// (get) Token: 0x060016D8 RID: 5848 RVA: 0x000760CD File Offset: 0x000742CD
	// (set) Token: 0x060016D9 RID: 5849 RVA: 0x000760D5 File Offset: 0x000742D5
	public Rect uvRect
	{
		get
		{
			return this.m_UVRect;
		}
		set
		{
			if (this.m_UVRect == value)
			{
				return;
			}
			this.m_UVRect = value;
			this.SetVerticesDirty();
		}
	}

	// Token: 0x060016DA RID: 5850 RVA: 0x000760F4 File Offset: 0x000742F4
	protected new void OnPopulateMesh(Mesh toFill)
	{
		if (this.Points == null || this.Points.Length < 2)
		{
			this.Points = new Vector2[]
			{
				new Vector2(0f, 0f),
				new Vector2(1f, 1f)
			};
		}
		int num = 24;
		float num2 = base.rectTransform.rect.width;
		float num3 = base.rectTransform.rect.height;
		float num4 = -base.rectTransform.pivot.x * base.rectTransform.rect.width;
		float num5 = -base.rectTransform.pivot.y * base.rectTransform.rect.height;
		if (!this.relativeSize)
		{
			num2 = 1f;
			num3 = 1f;
		}
		List<Vector2> list = new List<Vector2>();
		list.Add(this.Points[0]);
		Vector2 vector = this.Points[0] + (this.Points[1] - this.Points[0]).normalized * (float)num;
		list.Add(vector);
		for (int i = 1; i < this.Points.Length - 1; i++)
		{
			list.Add(this.Points[i]);
		}
		vector = this.Points[this.Points.Length - 1] - (this.Points[this.Points.Length - 1] - this.Points[this.Points.Length - 2]).normalized * (float)num;
		list.Add(vector);
		list.Add(this.Points[this.Points.Length - 1]);
		Vector2[] array = list.ToArray();
		if (this.UseMargins)
		{
			num2 -= this.Margin.x;
			num3 -= this.Margin.y;
			num4 += this.Margin.x / 2f;
			num5 += this.Margin.y / 2f;
		}
		toFill.Clear();
		VertexHelper vertexHelper = new VertexHelper(toFill);
		Vector2 vector2 = Vector2.zero;
		Vector2 vector3 = Vector2.zero;
		for (int j = 1; j < array.Length; j++)
		{
			Vector2 vector4 = array[j - 1];
			Vector2 vector5 = array[j];
			vector4 = new Vector2(vector4.x * num2 + num4, vector4.y * num3 + num5);
			vector5 = new Vector2(vector5.x * num2 + num4, vector5.y * num3 + num5);
			float num6 = Mathf.Atan2(vector5.y - vector4.y, vector5.x - vector4.x) * 180f / 3.1415927f;
			Vector2 vector6 = vector4 + new Vector2(0f, -this.LineThickness / 2f);
			Vector2 vector7 = vector4 + new Vector2(0f, this.LineThickness / 2f);
			Vector2 vector8 = vector5 + new Vector2(0f, this.LineThickness / 2f);
			Vector2 vector9 = vector5 + new Vector2(0f, -this.LineThickness / 2f);
			vector6 = this.RotatePointAroundPivot(vector6, vector4, new Vector3(0f, 0f, num6));
			vector7 = this.RotatePointAroundPivot(vector7, vector4, new Vector3(0f, 0f, num6));
			vector8 = this.RotatePointAroundPivot(vector8, vector5, new Vector3(0f, 0f, num6));
			vector9 = this.RotatePointAroundPivot(vector9, vector5, new Vector3(0f, 0f, num6));
			Vector2 zero = Vector2.zero;
			Vector2 vector10 = new Vector2(0f, 1f);
			Vector2 vector11 = new Vector2(0.5f, 0f);
			Vector2 vector12 = new Vector2(0.5f, 1f);
			Vector2 vector13 = new Vector2(1f, 0f);
			Vector2 vector14 = new Vector2(1f, 1f);
			Vector2[] array2 = new Vector2[] { vector11, vector12, vector12, vector11 };
			if (j > 1)
			{
				this.SetVbo(vertexHelper, new Vector2[] { vector2, vector3, vector6, vector7 }, array2);
			}
			if (j == 1)
			{
				array2 = new Vector2[] { zero, vector10, vector12, vector11 };
			}
			else if (j == array.Length - 1)
			{
				array2 = new Vector2[] { vector11, vector12, vector14, vector13 };
			}
			vertexHelper.AddUIVertexQuad(this.SetVbo(vertexHelper, new Vector2[] { vector6, vector7, vector8, vector9 }, array2));
			vertexHelper.FillMesh(toFill);
			vector2 = vector8;
			vector3 = vector9;
		}
	}

	// Token: 0x060016DB RID: 5851 RVA: 0x000766A4 File Offset: 0x000748A4
	protected UIVertex[] SetVbo(VertexHelper vbo, Vector2[] vertices, Vector2[] uvs)
	{
		UIVertex[] array = new UIVertex[4];
		for (int i = 0; i < vertices.Length; i++)
		{
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.color = this.color;
			simpleVert.position = vertices[i];
			simpleVert.uv0 = uvs[i];
			array[i] = simpleVert;
		}
		return array;
	}

	// Token: 0x060016DC RID: 5852 RVA: 0x00076710 File Offset: 0x00074910
	public Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, Vector3 angles)
	{
		Vector3 vector = point - pivot;
		vector = Quaternion.Euler(angles) * vector;
		point = vector + pivot;
		return point;
	}

	// Token: 0x04001513 RID: 5395
	[SerializeField]
	private Texture m_Texture;

	// Token: 0x04001514 RID: 5396
	[SerializeField]
	private Rect m_UVRect = new Rect(0f, 0f, 1f, 1f);

	// Token: 0x04001515 RID: 5397
	public float LineThickness = 2f;

	// Token: 0x04001516 RID: 5398
	public bool UseMargins;

	// Token: 0x04001517 RID: 5399
	public Vector2 Margin;

	// Token: 0x04001518 RID: 5400
	public Vector2[] Points;

	// Token: 0x04001519 RID: 5401
	public bool relativeSize;
}
