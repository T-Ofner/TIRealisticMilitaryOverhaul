using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000F8 RID: 248
	[UsedByNativeCode(Name = "ExposedReference")]
	[Serializable]
	public struct ExposedReference<T> where T : Object
	{
		// Token: 0x060005FC RID: 1532 RVA: 0x00008608 File Offset: 0x00006808
		public T Resolve(IExposedPropertyTable resolver)
		{
			bool flag = resolver != null;
			if (flag)
			{
				bool flag2;
				Object referenceValue = resolver.GetReferenceValue(this.exposedName, out flag2);
				bool flag3 = flag2;
				if (flag3)
				{
					return referenceValue as T;
				}
			}
			return this.defaultValue as T;
		}

		// Token: 0x0400032C RID: 812
		[SerializeField]
		public PropertyName exposedName;

		// Token: 0x0400032D RID: 813
		[SerializeField]
		public Object defaultValue;
	}
}
