using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Zenject
{
	// Token: 0x02000179 RID: 377
	public class ZenjectTypeInfo
	{
		// Token: 0x060007A7 RID: 1959 RVA: 0x0001478D File Offset: 0x0001298D
		public ZenjectTypeInfo(Type typeAnalyzed, List<PostInjectableInfo> postInjectMethods, ConstructorInfo injectConstructor, List<InjectableInfo> fieldInjectables, List<InjectableInfo> propertyInjectables, List<InjectableInfo> constructorInjectables)
		{
			this._postInjectMethods = postInjectMethods;
			this._fieldInjectables = fieldInjectables;
			this._propertyInjectables = propertyInjectables;
			this._constructorInjectables = constructorInjectables;
			this._injectConstructor = injectConstructor;
			this._typeAnalyzed = typeAnalyzed;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x000147C2 File Offset: 0x000129C2
		public Type Type
		{
			get
			{
				return this._typeAnalyzed;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x000147CA File Offset: 0x000129CA
		public IEnumerable<PostInjectableInfo> PostInjectMethods
		{
			get
			{
				return this._postInjectMethods;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x000147D4 File Offset: 0x000129D4
		public IEnumerable<InjectableInfo> AllInjectables
		{
			get
			{
				return this._constructorInjectables.Concat<InjectableInfo>(this._fieldInjectables).Concat<InjectableInfo>(this._propertyInjectables).Concat<InjectableInfo>(this._postInjectMethods.SelectMany<PostInjectableInfo, InjectableInfo>((PostInjectableInfo x) => x.InjectableInfo));
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x0001482C File Offset: 0x00012A2C
		public IEnumerable<InjectableInfo> FieldInjectables
		{
			get
			{
				return this._fieldInjectables;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x00014834 File Offset: 0x00012A34
		public IEnumerable<InjectableInfo> PropertyInjectables
		{
			get
			{
				return this._propertyInjectables;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x0001483C File Offset: 0x00012A3C
		public IEnumerable<InjectableInfo> ConstructorInjectables
		{
			get
			{
				return this._constructorInjectables;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x00014844 File Offset: 0x00012A44
		public ConstructorInfo InjectConstructor
		{
			get
			{
				return this._injectConstructor;
			}
		}

		// Token: 0x040001F7 RID: 503
		private readonly List<PostInjectableInfo> _postInjectMethods;

		// Token: 0x040001F8 RID: 504
		private readonly List<InjectableInfo> _constructorInjectables;

		// Token: 0x040001F9 RID: 505
		private readonly List<InjectableInfo> _fieldInjectables;

		// Token: 0x040001FA RID: 506
		private readonly List<InjectableInfo> _propertyInjectables;

		// Token: 0x040001FB RID: 507
		private readonly ConstructorInfo _injectConstructor;

		// Token: 0x040001FC RID: 508
		private readonly Type _typeAnalyzed;
	}
}
