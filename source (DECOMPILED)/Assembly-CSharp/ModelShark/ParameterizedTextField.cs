using System;

namespace ModelShark
{
	// Token: 0x020004B3 RID: 1203
	[Serializable]
	public class ParameterizedTextField
	{
		// Token: 0x040016C5 RID: 5829
		public string name;

		// Token: 0x040016C6 RID: 5830
		public string placeholder;

		// Token: 0x040016C7 RID: 5831
		public string value;

		// Token: 0x040016C8 RID: 5832
		public bool valueOnDemand;

		// Token: 0x040016C9 RID: 5833
		public ParameterizedTextField.BuildStringOnTooltipHover del;

		// Token: 0x02000C5B RID: 3163
		// (Invoke) Token: 0x06006C1E RID: 27678
		public delegate string BuildStringOnTooltipHover();
	}
}
