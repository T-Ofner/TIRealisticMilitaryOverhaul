using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000CD RID: 205
	public class CachedProvider : IProvider
	{
		// Token: 0x06000556 RID: 1366 RVA: 0x0000EA8C File Offset: 0x0000CC8C
		public CachedProvider(IProvider creator)
		{
			this._creator = creator;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0000EA9B File Offset: 0x0000CC9B
		public Type GetInstanceType(InjectContext context)
		{
			return this._creator.GetInstanceType(context);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0000EAA9 File Offset: 0x0000CCA9
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsNotNull(context);
			if (this._instances != null)
			{
				yield return this._instances;
				yield break;
			}
			if (this._isCreatingInstance)
			{
				throw Assert.CreateException("Found circular dependency when creating type '{0}'. Object graph: {1}", new object[]
				{
					this._creator.GetInstanceType(context),
					context.GetObjectGraphString()
				});
			}
			this._isCreatingInstance = true;
			IEnumerator<List<object>> runner = this._creator.GetAllInstancesWithInjectSplit(context, args);
			bool hasMore = runner.MoveNext();
			this._instances = runner.Current;
			Assert.IsNotNull(this._instances);
			this._isCreatingInstance = false;
			yield return this._instances;
			while (hasMore)
			{
				hasMore = runner.MoveNext();
			}
			yield break;
		}

		// Token: 0x040000D3 RID: 211
		private readonly IProvider _creator;

		// Token: 0x040000D4 RID: 212
		private List<object> _instances;

		// Token: 0x040000D5 RID: 213
		private bool _isCreatingInstance;
	}
}
