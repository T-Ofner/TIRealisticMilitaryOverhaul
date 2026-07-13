using System;
using System.Collections.Generic;
using System.Linq;

namespace Zenject
{
	// Token: 0x02000023 RID: 35
	public class ArgNonLazyBinder : NonLazyBinder
	{
		// Token: 0x0600012B RID: 299 RVA: 0x00003F04 File Offset: 0x00002104
		public ArgNonLazyBinder(BindInfo bindInfo)
			: base(bindInfo)
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00003F0D File Offset: 0x0000210D
		public ArgNonLazyBinder WithArguments<T>(T param)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<T>(param);
			return this;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00003F21 File Offset: 0x00002121
		public ArgNonLazyBinder WithArguments<TParam1, TParam2>(TParam1 param1, TParam2 param2)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<TParam1, TParam2>(param1, param2);
			return this;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00003F36 File Offset: 0x00002136
		public ArgNonLazyBinder WithArguments<TParam1, TParam2, TParam3>(TParam1 param1, TParam2 param2, TParam3 param3)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3>(param1, param2, param3);
			return this;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00003F4C File Offset: 0x0000214C
		public ArgNonLazyBinder WithArguments<TParam1, TParam2, TParam3, TParam4>(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4>(param1, param2, param3, param4);
			return this;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00003F64 File Offset: 0x00002164
		public ArgNonLazyBinder WithArguments<TParam1, TParam2, TParam3, TParam4, TParam5>(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4, TParam5 param5)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4, TParam5>(param1, param2, param3, param4, param5);
			return this;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00003F7E File Offset: 0x0000217E
		public ArgNonLazyBinder WithArguments<TParam1, TParam2, TParam3, TParam4, TParam5, TParam6>(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4, TParam5 param5, TParam6 param6)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4, TParam5, TParam6>(param1, param2, param3, param4, param5, param6);
			return this;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00003F9A File Offset: 0x0000219A
		public ArgNonLazyBinder WithArguments(object[] args)
		{
			base.BindInfo.Arguments = InjectUtil.CreateArgList(args);
			return this;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00003FAE File Offset: 0x000021AE
		public ArgNonLazyBinder WithArgumentsExplicit(IEnumerable<TypeValuePair> extraArgs)
		{
			base.BindInfo.Arguments = extraArgs.ToList<TypeValuePair>();
			return this;
		}
	}
}
