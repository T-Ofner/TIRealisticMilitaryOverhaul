using System;

namespace UnityModManagerNet
{
	/// <summary>
	/// Sets options for rendering. [0.19.0]
	/// </summary>
	// Token: 0x02000015 RID: 21
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class DrawAttribute : Attribute
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00006E77 File Offset: 0x00005077
		public DrawAttribute()
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00006EAF File Offset: 0x000050AF
		public DrawAttribute(string Label)
		{
			this.Label = Label;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00006EF0 File Offset: 0x000050F0
		public DrawAttribute(string Label, DrawType Type)
		{
			this.Label = Label;
			this.Type = Type;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00006F41 File Offset: 0x00005141
		public DrawAttribute(DrawType Type)
		{
			this.Type = Type;
		}

		/// <summary>
		/// Specifies which GUI element to render with. By default Auto.
		/// </summary>
		// Token: 0x04000050 RID: 80
		public DrawType Type;

		/// <summary>
		/// Either this or the field name is displayed.
		/// </summary>
		// Token: 0x04000051 RID: 81
		public string Label;

		/// <summary>
		/// Applies to elements such as sliders, text fields, etc.
		/// </summary>
		// Token: 0x04000052 RID: 82
		public int Width;

		/// <summary>
		/// Applies to elements such as sliders, text fields, etc.
		/// </summary>
		// Token: 0x04000053 RID: 83
		public int Height;

		/// <summary>
		/// Minimum allowed number for sliders and fields.
		/// </summary>
		// Token: 0x04000054 RID: 84
		public double Min = double.MinValue;

		/// <summary>
		/// Maximum allowed number for sliders and fields.
		/// </summary>
		// Token: 0x04000055 RID: 85
		public double Max = double.MaxValue;

		/// <summary>
		/// Rounds a double-precision floating-point value to a specified number of fractional digits, and rounds midpoint values to the nearest even number. 
		/// Default 2
		/// </summary>
		// Token: 0x04000056 RID: 86
		public int Precision = 2;

		/// <summary>
		/// Maximum text length.
		/// </summary>
		// Token: 0x04000057 RID: 87
		public int MaxLength = int.MaxValue;

		/// <summary>
		/// Becomes visible if the field value matches. Use format "FieldName|Value". Supports only string, primitive and enum types.
		/// </summary>
		// Token: 0x04000058 RID: 88
		public string VisibleOn;

		/// <summary>
		/// Becomes invisible if the field value matches. Use format "FieldName|Value". Supports only string, primitive and enum types.
		/// </summary>
		// Token: 0x04000059 RID: 89
		public string InvisibleOn;

		/// <summary>
		/// Applies vertical box style to the container.
		/// </summary>
		// Token: 0x0400005A RID: 90
		public bool Box;

		/// <summary>
		/// Applies spoiler style to the container.
		/// </summary>
		// Token: 0x0400005B RID: 91
		public bool Collapsible;

		/// <summary>
		/// Applies vertical or horizontal style to the field.
		/// </summary>
		// Token: 0x0400005C RID: 92
		public bool Vertical;

		/// <summary>
		/// (RichText) [0.25.0]
		/// </summary>
		// Token: 0x0400005D RID: 93
		public string Tooltip;

		/// <summary>
		/// Only for string field [0.27.2]
		/// </summary>
		// Token: 0x0400005E RID: 94
		public bool TextArea;

		/// <summary>
		/// Some elements use FlexibleSpace for alignment. This option will disable it. [0.29.0]
		/// </summary>
		// Token: 0x0400005F RID: 95
		public bool NoFlexibleSpace;

		/// <summary>
		/// Set random number if the popup field takes control of similar others. [0.32.2]
		/// </summary>
		// Token: 0x04000060 RID: 96
		public int Unique;
	}
}
