using System;

namespace UnityEngine
{
	// Token: 0x020000F9 RID: 249
	public interface IExposedPropertyTable
	{
		// Token: 0x060005FD RID: 1533
		void SetReferenceValue(PropertyName id, Object value);

		// Token: 0x060005FE RID: 1534
		Object GetReferenceValue(PropertyName id, out bool idValid);

		// Token: 0x060005FF RID: 1535
		void ClearReferenceValue(PropertyName id);
	}
}
