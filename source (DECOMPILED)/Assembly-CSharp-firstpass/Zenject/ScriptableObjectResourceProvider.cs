using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000FB RID: 251
	public class ScriptableObjectResourceProvider : IProvider
	{
		// Token: 0x060005EC RID: 1516 RVA: 0x0000F5EA File Offset: 0x0000D7EA
		public ScriptableObjectResourceProvider(string resourcePath, Type resourceType, DiContainer container, object concreteIdentifier, List<TypeValuePair> extraArguments, bool createNew)
		{
			this._container = container;
			Assert.DerivesFromOrEqual<ScriptableObject>(resourceType);
			this._concreteIdentifier = concreteIdentifier;
			this._extraArguments = extraArguments;
			this._resourceType = resourceType;
			this._resourcePath = resourcePath;
			this._createNew = createNew;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0000F625 File Offset: 0x0000D825
		public Type GetInstanceType(InjectContext context)
		{
			return this._resourceType;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0000F62D File Offset: 0x0000D82D
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsNotNull(context);
			List<object> objects;
			if (this._createNew)
			{
				objects = (from x in Resources.LoadAll(this._resourcePath, this._resourceType)
					select global::UnityEngine.Object.Instantiate(x)).Cast<object>().ToList<object>();
			}
			else
			{
				objects = Resources.LoadAll(this._resourcePath, this._resourceType).Cast<object>().ToList<object>();
			}
			Assert.That(!objects.IsEmpty<object>(), "Could not find resource at path '{0}' with type '{1}'", this._resourcePath, this._resourceType);
			yield return objects;
			InjectArgs injectArgs = new InjectArgs
			{
				ExtraArgs = this._extraArguments.Concat<TypeValuePair>(args).ToList<TypeValuePair>(),
				Context = context,
				ConcreteIdentifier = this._concreteIdentifier
			};
			using (List<object>.Enumerator enumerator = objects.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					this._container.InjectExplicit(obj, this._resourceType, injectArgs);
				}
				yield break;
			}
			yield break;
		}

		// Token: 0x0400011A RID: 282
		private readonly DiContainer _container;

		// Token: 0x0400011B RID: 283
		private readonly Type _resourceType;

		// Token: 0x0400011C RID: 284
		private readonly string _resourcePath;

		// Token: 0x0400011D RID: 285
		private readonly List<TypeValuePair> _extraArguments;

		// Token: 0x0400011E RID: 286
		private readonly object _concreteIdentifier;

		// Token: 0x0400011F RID: 287
		private readonly bool _createNew;
	}
}
