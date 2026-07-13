using System;
using System.Collections.Generic;

namespace FullSerializer
{
	// Token: 0x0200045A RID: 1114
	public sealed class fsContext
	{
		// Token: 0x06001778 RID: 6008 RVA: 0x0007A469 File Offset: 0x00078669
		public void Reset()
		{
			this._contextObjects.Clear();
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x0007A476 File Offset: 0x00078676
		public void Set<T>(T obj)
		{
			this._contextObjects[typeof(T)] = obj;
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x0007A493 File Offset: 0x00078693
		public bool Has<T>()
		{
			return this._contextObjects.ContainsKey(typeof(T));
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x0007A4AC File Offset: 0x000786AC
		public T Get<T>()
		{
			object obj;
			if (this._contextObjects.TryGetValue(typeof(T), out obj))
			{
				return (T)((object)obj);
			}
			string text = "There is no context object of type ";
			Type typeFromHandle = typeof(T);
			throw new InvalidOperationException(text + ((typeFromHandle != null) ? typeFromHandle.ToString() : null));
		}

		// Token: 0x04001570 RID: 5488
		private readonly Dictionary<Type, object> _contextObjects = new Dictionary<Type, object>();
	}
}
