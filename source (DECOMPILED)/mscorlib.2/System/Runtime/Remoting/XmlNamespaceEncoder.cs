using System;
using System.Reflection;
using System.Text;

namespace System.Runtime.Remoting
{
	// Token: 0x02000777 RID: 1911
	internal static class XmlNamespaceEncoder
	{
		// Token: 0x0600442F RID: 17455 RVA: 0x000E9770 File Offset: 0x000E8770
		internal static string GetXmlNamespaceForType(Type type, string dynamicUrl)
		{
			string fullName = type.FullName;
			Assembly assembly = type.Module.Assembly;
			StringBuilder stringBuilder = new StringBuilder(256);
			Assembly assembly2 = typeof(string).Module.Assembly;
			if (assembly == assembly2)
			{
				stringBuilder.Append(SoapServices.namespaceNS);
				stringBuilder.Append(fullName);
			}
			else
			{
				stringBuilder.Append(SoapServices.fullNS);
				stringBuilder.Append(fullName);
				stringBuilder.Append('/');
				stringBuilder.Append(assembly.nGetSimpleName());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004430 RID: 17456 RVA: 0x000E97FC File Offset: 0x000E87FC
		internal static string GetXmlNamespaceForTypeNamespace(Type type, string dynamicUrl)
		{
			string @namespace = type.Namespace;
			Assembly assembly = type.Module.Assembly;
			StringBuilder stringBuilder = new StringBuilder(256);
			Assembly assembly2 = typeof(string).Module.Assembly;
			if (assembly == assembly2)
			{
				stringBuilder.Append(SoapServices.namespaceNS);
				stringBuilder.Append(@namespace);
			}
			else
			{
				stringBuilder.Append(SoapServices.fullNS);
				stringBuilder.Append(@namespace);
				stringBuilder.Append('/');
				stringBuilder.Append(assembly.nGetSimpleName());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004431 RID: 17457 RVA: 0x000E9888 File Offset: 0x000E8888
		internal static string GetTypeNameForSoapActionNamespace(string uri, out bool assemblyIncluded)
		{
			assemblyIncluded = false;
			string fullNS = SoapServices.fullNS;
			string namespaceNS = SoapServices.namespaceNS;
			if (uri.StartsWith(fullNS, StringComparison.Ordinal))
			{
				uri = uri.Substring(fullNS.Length);
				char[] array = new char[] { '/' };
				string[] array2 = uri.Split(array);
				if (array2.Length != 2)
				{
					return null;
				}
				assemblyIncluded = true;
				return array2[0] + ", " + array2[1];
			}
			else
			{
				if (uri.StartsWith(namespaceNS, StringComparison.Ordinal))
				{
					string text = typeof(string).Module.Assembly.nGetSimpleName();
					assemblyIncluded = true;
					return uri.Substring(namespaceNS.Length) + ", " + text;
				}
				return null;
			}
		}
	}
}
