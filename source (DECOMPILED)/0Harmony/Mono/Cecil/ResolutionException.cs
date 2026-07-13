using System;
using System.Runtime.Serialization;

namespace Mono.Cecil
{
	// Token: 0x02000248 RID: 584
	[Serializable]
	internal sealed class ResolutionException : Exception
	{
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x0002A89D File Offset: 0x00028A9D
		public MemberReference Member
		{
			get
			{
				return this.member;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x0002A8A8 File Offset: 0x00028AA8
		public IMetadataScope Scope
		{
			get
			{
				TypeReference typeReference = this.member as TypeReference;
				if (typeReference != null)
				{
					return typeReference.Scope;
				}
				TypeReference declaringType = this.member.DeclaringType;
				if (declaringType != null)
				{
					return declaringType.Scope;
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0002A8E6 File Offset: 0x00028AE6
		public ResolutionException(MemberReference member)
			: base("Failed to resolve " + member.FullName)
		{
			if (member == null)
			{
				throw new ArgumentNullException("member");
			}
			this.member = member;
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0002A913 File Offset: 0x00028B13
		public ResolutionException(MemberReference member, Exception innerException)
			: base("Failed to resolve " + member.FullName, innerException)
		{
			if (member == null)
			{
				throw new ArgumentNullException("member");
			}
			this.member = member;
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0002A941 File Offset: 0x00028B41
		private ResolutionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x04000387 RID: 903
		private readonly MemberReference member;
	}
}
