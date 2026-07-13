using System;

namespace FullSerializer
{
	// Token: 0x02000462 RID: 1122
	public interface fsISerializationCallbacks
	{
		// Token: 0x060017AB RID: 6059
		void OnBeforeSerialize(Type storageType);

		// Token: 0x060017AC RID: 6060
		void OnAfterSerialize(Type storageType, ref fsData data);

		// Token: 0x060017AD RID: 6061
		void OnBeforeDeserialize(Type storageType, ref fsData data);

		// Token: 0x060017AE RID: 6062
		void OnAfterDeserialize(Type storageType);
	}
}
