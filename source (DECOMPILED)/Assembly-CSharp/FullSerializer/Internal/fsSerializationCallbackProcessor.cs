using System;

namespace FullSerializer.Internal
{
	// Token: 0x02000482 RID: 1154
	public class fsSerializationCallbackProcessor : fsObjectProcessor
	{
		// Token: 0x060018BB RID: 6331 RVA: 0x0007FA40 File Offset: 0x0007DC40
		public override bool CanProcess(Type type)
		{
			return typeof(fsISerializationCallbacks).IsAssignableFrom(type);
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x0007FA52 File Offset: 0x0007DC52
		public override void OnBeforeSerialize(Type storageType, object instance)
		{
			if (instance == null)
			{
				return;
			}
			((fsISerializationCallbacks)instance).OnBeforeSerialize(storageType);
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x0007FA64 File Offset: 0x0007DC64
		public override void OnAfterSerialize(Type storageType, object instance, ref fsData data)
		{
			if (instance == null)
			{
				return;
			}
			((fsISerializationCallbacks)instance).OnAfterSerialize(storageType, ref data);
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x0007FA78 File Offset: 0x0007DC78
		public override void OnBeforeDeserializeAfterInstanceCreation(Type storageType, object instance, ref fsData data)
		{
			if (!(instance is fsISerializationCallbacks))
			{
				string text = "Please ensure the converter for ";
				string text2 = ((storageType != null) ? storageType.ToString() : null);
				string text3 = " actually returns an instance of it, not an instance of ";
				Type type = instance.GetType();
				throw new InvalidCastException(text + text2 + text3 + ((type != null) ? type.ToString() : null));
			}
			((fsISerializationCallbacks)instance).OnBeforeDeserialize(storageType, ref data);
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x0007FACE File Offset: 0x0007DCCE
		public override void OnAfterDeserialize(Type storageType, object instance)
		{
			if (instance == null)
			{
				return;
			}
			((fsISerializationCallbacks)instance).OnAfterDeserialize(storageType);
		}
	}
}
