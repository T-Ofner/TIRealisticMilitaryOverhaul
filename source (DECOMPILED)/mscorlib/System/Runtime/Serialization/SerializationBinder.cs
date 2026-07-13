using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x020006EA RID: 1770
	[ComVisible(true)]
	[Serializable]
	public abstract class SerializationBinder
	{
		// Token: 0x06004A9B RID: 19099 RVA: 0x0010B3EC File Offset: 0x001095EC
		public virtual void BindToName(Type serializedType, out string assemblyName, out string typeName)
		{
			assemblyName = null;
			typeName = null;
		}

		// Token: 0x06004A9C RID: 19100
		public abstract Type BindToType(string assemblyName, string typeName);
	}
}
