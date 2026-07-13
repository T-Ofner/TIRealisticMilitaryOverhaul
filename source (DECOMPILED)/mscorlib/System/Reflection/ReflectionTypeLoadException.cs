using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Reflection
{
	// Token: 0x020002FE RID: 766
	[ComVisible(true)]
	[Serializable]
	public sealed class ReflectionTypeLoadException : SystemException, ISerializable
	{
		// Token: 0x0600210E RID: 8462 RVA: 0x0007F22D File Offset: 0x0007D42D
		private ReflectionTypeLoadException()
			: base(Environment.GetResourceString("Unable to load one or more of the requested types. Retrieve the LoaderExceptions property for more information."))
		{
			base.SetErrorCode(-2146232830);
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x0007F24A File Offset: 0x0007D44A
		private ReflectionTypeLoadException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146232830);
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x0007F25E File Offset: 0x0007D45E
		public ReflectionTypeLoadException(Type[] classes, Exception[] exceptions)
			: base(null)
		{
			this._classes = classes;
			this._exceptions = exceptions;
			base.SetErrorCode(-2146232830);
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x0007F280 File Offset: 0x0007D480
		public ReflectionTypeLoadException(Type[] classes, Exception[] exceptions, string message)
			: base(message)
		{
			this._classes = classes;
			this._exceptions = exceptions;
			base.SetErrorCode(-2146232830);
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x0007F2A4 File Offset: 0x0007D4A4
		internal ReflectionTypeLoadException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._classes = (Type[])info.GetValue("Types", typeof(Type[]));
			this._exceptions = (Exception[])info.GetValue("Exceptions", typeof(Exception[]));
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06002113 RID: 8467 RVA: 0x0007F2F9 File Offset: 0x0007D4F9
		public Type[] Types
		{
			get
			{
				return this._classes;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06002114 RID: 8468 RVA: 0x0007F301 File Offset: 0x0007D501
		public Exception[] LoaderExceptions
		{
			get
			{
				return this._exceptions;
			}
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x0007F30C File Offset: 0x0007D50C
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("Types", this._classes, typeof(Type[]));
			info.AddValue("Exceptions", this._exceptions, typeof(Exception[]));
		}

		// Token: 0x040012AC RID: 4780
		private Type[] _classes;

		// Token: 0x040012AD RID: 4781
		private Exception[] _exceptions;
	}
}
