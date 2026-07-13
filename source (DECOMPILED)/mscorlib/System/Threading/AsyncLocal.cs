using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x0200046B RID: 1131
	public sealed class AsyncLocal<T> : IAsyncLocal
	{
		// Token: 0x060035BB RID: 13755 RVA: 0x00002111 File Offset: 0x00000311
		public AsyncLocal()
		{
		}

		// Token: 0x060035BC RID: 13756 RVA: 0x000C6F52 File Offset: 0x000C5152
		[SecurityCritical]
		public AsyncLocal(Action<AsyncLocalValueChangedArgs<T>> valueChangedHandler)
		{
			this.m_valueChangedHandler = valueChangedHandler;
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x060035BD RID: 13757 RVA: 0x000C6F64 File Offset: 0x000C5164
		// (set) Token: 0x060035BE RID: 13758 RVA: 0x000C6F8B File Offset: 0x000C518B
		public T Value
		{
			[SecuritySafeCritical]
			get
			{
				object localValue = ExecutionContext.GetLocalValue(this);
				if (localValue != null)
				{
					return (T)((object)localValue);
				}
				return default(T);
			}
			[SecuritySafeCritical]
			set
			{
				ExecutionContext.SetLocalValue(this, value, this.m_valueChangedHandler != null);
			}
		}

		// Token: 0x060035BF RID: 13759 RVA: 0x000C6FA4 File Offset: 0x000C51A4
		[SecurityCritical]
		void IAsyncLocal.OnValueChanged(object previousValueObj, object currentValueObj, bool contextChanged)
		{
			T t = ((previousValueObj == null) ? default(T) : ((T)((object)previousValueObj)));
			T t2 = ((currentValueObj == null) ? default(T) : ((T)((object)currentValueObj)));
			this.m_valueChangedHandler(new AsyncLocalValueChangedArgs<T>(t, t2, contextChanged));
		}

		// Token: 0x04001CA8 RID: 7336
		[SecurityCritical]
		private readonly Action<AsyncLocalValueChangedArgs<T>> m_valueChangedHandler;
	}
}
