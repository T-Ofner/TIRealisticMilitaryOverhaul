using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000A8 RID: 168
	public abstract class RunnableContext : Context
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000AB6D File Offset: 0x00008D6D
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0000AB75 File Offset: 0x00008D75
		public bool Initialized { get; private set; }

		// Token: 0x060003E0 RID: 992 RVA: 0x0000AB7E File Offset: 0x00008D7E
		protected void Initialize()
		{
			if (RunnableContext._staticAutoRun && this._autoRun)
			{
				this.Run();
				return;
			}
			RunnableContext._staticAutoRun = true;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000AB9C File Offset: 0x00008D9C
		public void Run()
		{
			Assert.That(!this.Initialized, "The context already has been initialized!");
			this.RunInternal();
			this.Initialized = true;
		}

		// Token: 0x060003E2 RID: 994
		protected abstract void RunInternal();

		// Token: 0x060003E3 RID: 995 RVA: 0x0000ABBE File Offset: 0x00008DBE
		public static T CreateComponent<T>(GameObject gameObject) where T : RunnableContext
		{
			RunnableContext._staticAutoRun = false;
			T t = gameObject.AddComponent<T>();
			Assert.That(RunnableContext._staticAutoRun);
			return t;
		}

		// Token: 0x0400009E RID: 158
		[Tooltip("When false, wait until run method is explicitly called. Otherwise run on initialize")]
		[SerializeField]
		private bool _autoRun = true;

		// Token: 0x0400009F RID: 159
		private static bool _staticAutoRun = true;
	}
}
