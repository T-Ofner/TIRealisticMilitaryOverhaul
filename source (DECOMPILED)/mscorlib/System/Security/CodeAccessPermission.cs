using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security
{
	// Token: 0x0200053B RID: 1339
	[ComVisible(true)]
	[MonoTODO("CAS support is experimental (and unsupported).")]
	[SecurityPermission(SecurityAction.InheritanceDemand, ControlEvidence = true, ControlPolicy = true)]
	[Serializable]
	public abstract class CodeAccessPermission : IPermission, ISecurityEncodable, IStackWalk
	{
		// Token: 0x06003C56 RID: 15446 RVA: 0x000D9840 File Offset: 0x000D7A40
		[SecuritySafeCritical]
		[MonoTODO("CAS support is experimental (and unsupported). Imperative mode is not implemented.")]
		public void Assert()
		{
			new PermissionSet(this).Assert();
		}

		// Token: 0x06003C57 RID: 15447
		public abstract IPermission Copy();

		// Token: 0x06003C58 RID: 15448 RVA: 0x000D984D File Offset: 0x000D7A4D
		[SecuritySafeCritical]
		public void Demand()
		{
			if (!SecurityManager.SecurityEnabled)
			{
				return;
			}
			new PermissionSet(this).CasOnlyDemand(3);
		}

		// Token: 0x06003C59 RID: 15449 RVA: 0x000D9863 File Offset: 0x000D7A63
		[Obsolete("Deny is obsolete and will be removed in a future release of the .NET Framework. See http://go.microsoft.com/fwlink/?LinkID=155570 for more information.")]
		[SecuritySafeCritical]
		[MonoTODO("CAS support is experimental (and unsupported). Imperative mode is not implemented.")]
		public void Deny()
		{
			new PermissionSet(this).Deny();
		}

		// Token: 0x06003C5A RID: 15450 RVA: 0x000D9870 File Offset: 0x000D7A70
		[ComVisible(false)]
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj.GetType() != base.GetType())
			{
				return false;
			}
			CodeAccessPermission codeAccessPermission = obj as CodeAccessPermission;
			return this.IsSubsetOf(codeAccessPermission) && codeAccessPermission.IsSubsetOf(this);
		}

		// Token: 0x06003C5B RID: 15451
		public abstract void FromXml(SecurityElement elem);

		// Token: 0x06003C5C RID: 15452 RVA: 0x0007E4E5 File Offset: 0x0007C6E5
		[ComVisible(false)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06003C5D RID: 15453
		public abstract IPermission Intersect(IPermission target);

		// Token: 0x06003C5E RID: 15454
		public abstract bool IsSubsetOf(IPermission target);

		// Token: 0x06003C5F RID: 15455 RVA: 0x000D98B0 File Offset: 0x000D7AB0
		public override string ToString()
		{
			return this.ToXml().ToString();
		}

		// Token: 0x06003C60 RID: 15456
		public abstract SecurityElement ToXml();

		// Token: 0x06003C61 RID: 15457 RVA: 0x000D98BD File Offset: 0x000D7ABD
		public virtual IPermission Union(IPermission other)
		{
			if (other != null)
			{
				throw new NotSupportedException();
			}
			return null;
		}

		// Token: 0x06003C62 RID: 15458 RVA: 0x000D98C9 File Offset: 0x000D7AC9
		[MonoTODO("CAS support is experimental (and unsupported). Imperative mode is not implemented.")]
		[SecuritySafeCritical]
		public void PermitOnly()
		{
			new PermissionSet(this).PermitOnly();
		}

		// Token: 0x06003C63 RID: 15459 RVA: 0x000D98D6 File Offset: 0x000D7AD6
		[MonoTODO("CAS support is experimental (and unsupported). Imperative mode is not implemented.")]
		public static void RevertAll()
		{
			if (!SecurityManager.SecurityEnabled)
			{
				return;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06003C64 RID: 15460 RVA: 0x000D98D6 File Offset: 0x000D7AD6
		[MonoTODO("CAS support is experimental (and unsupported). Imperative mode is not implemented.")]
		public static void RevertAssert()
		{
			if (!SecurityManager.SecurityEnabled)
			{
				return;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06003C65 RID: 15461 RVA: 0x000D98D6 File Offset: 0x000D7AD6
		[MonoTODO("CAS support is experimental (and unsupported). Imperative mode is not implemented.")]
		public static void RevertDeny()
		{
			if (!SecurityManager.SecurityEnabled)
			{
				return;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06003C66 RID: 15462 RVA: 0x000D98D6 File Offset: 0x000D7AD6
		[MonoTODO("CAS support is experimental (and unsupported). Imperative mode is not implemented.")]
		public static void RevertPermitOnly()
		{
			if (!SecurityManager.SecurityEnabled)
			{
				return;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06003C67 RID: 15463 RVA: 0x000D98E8 File Offset: 0x000D7AE8
		internal SecurityElement Element(int version)
		{
			SecurityElement securityElement = new SecurityElement("IPermission");
			Type type = base.GetType();
			securityElement.AddAttribute("class", type.FullName + ", " + type.Assembly.ToString().Replace('"', '\''));
			securityElement.AddAttribute("version", version.ToString());
			return securityElement;
		}

		// Token: 0x06003C68 RID: 15464 RVA: 0x000D9947 File Offset: 0x000D7B47
		internal static PermissionState CheckPermissionState(PermissionState state, bool allowUnrestricted)
		{
			if (state != PermissionState.None && state != PermissionState.Unrestricted)
			{
				throw new ArgumentException(string.Format(Locale.GetText("Invalid enum {0}"), state), "state");
			}
			return state;
		}

		// Token: 0x06003C69 RID: 15465 RVA: 0x000D9974 File Offset: 0x000D7B74
		internal static int CheckSecurityElement(SecurityElement se, string parameterName, int minimumVersion, int maximumVersion)
		{
			if (se == null)
			{
				throw new ArgumentNullException(parameterName);
			}
			if (se.Tag != "IPermission")
			{
				throw new ArgumentException(string.Format(Locale.GetText("Invalid tag {0}"), se.Tag), parameterName);
			}
			int num = minimumVersion;
			string text = se.Attribute("version");
			if (text != null)
			{
				try
				{
					num = int.Parse(text);
				}
				catch (Exception ex)
				{
					throw new ArgumentException(string.Format(Locale.GetText("Couldn't parse version from '{0}'."), text), parameterName, ex);
				}
			}
			if (num < minimumVersion || num > maximumVersion)
			{
				throw new ArgumentException(string.Format(Locale.GetText("Unknown version '{0}', expected versions between ['{1}','{2}']."), num, minimumVersion, maximumVersion), parameterName);
			}
			return num;
		}

		// Token: 0x06003C6A RID: 15466 RVA: 0x000D9A30 File Offset: 0x000D7C30
		internal static bool IsUnrestricted(SecurityElement se)
		{
			string text = se.Attribute("Unrestricted");
			return text != null && string.Compare(text, bool.TrueString, true, CultureInfo.InvariantCulture) == 0;
		}

		// Token: 0x06003C6B RID: 15467 RVA: 0x000D9A62 File Offset: 0x000D7C62
		internal static void ThrowInvalidPermission(IPermission target, Type expected)
		{
			throw new ArgumentException(string.Format(Locale.GetText("Invalid permission type '{0}', expected type '{1}'."), target.GetType(), expected), "target");
		}
	}
}
