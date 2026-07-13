using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000A8 RID: 168
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class NotifyPropertyChangedInvocatorAttribute : Attribute
	{
		// Token: 0x060002DC RID: 732 RVA: 0x00002059 File Offset: 0x00000259
		public NotifyPropertyChangedInvocatorAttribute()
		{
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00005658 File Offset: 0x00003858
		public NotifyPropertyChangedInvocatorAttribute([NotNull] string parameterName)
		{
			this.ParameterName = parameterName;
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002DE RID: 734 RVA: 0x00005669 File Offset: 0x00003869
		[CanBeNull]
		public string ParameterName { get; }
	}
}
