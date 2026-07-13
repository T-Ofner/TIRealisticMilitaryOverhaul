using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000FA RID: 250
	public class ResourceProvider : IProvider
	{
		// Token: 0x060005E9 RID: 1513 RVA: 0x0000F5AF File Offset: 0x0000D7AF
		public ResourceProvider(string resourcePath, Type resourceType)
		{
			this._resourceType = resourceType;
			this._resourcePath = resourcePath;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0000F5C5 File Offset: 0x0000D7C5
		public Type GetInstanceType(InjectContext context)
		{
			return this._resourceType;
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0000F5CD File Offset: 0x0000D7CD
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			Assert.IsNotNull(context);
			List<object> list = Resources.LoadAll(this._resourcePath, this._resourceType).Cast<object>().ToList<object>();
			Assert.That(!list.IsEmpty<object>(), "Could not find resource at path '{0}' with type '{1}'", this._resourcePath, this._resourceType);
			yield return list;
			yield break;
		}

		// Token: 0x04000118 RID: 280
		private readonly Type _resourceType;

		// Token: 0x04000119 RID: 281
		private readonly string _resourcePath;
	}
}
