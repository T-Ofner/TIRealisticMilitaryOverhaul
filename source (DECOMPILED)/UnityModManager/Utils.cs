using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace UnityModManagerNet
{
	// Token: 0x0200000B RID: 11
	public static class Utils
	{
		/// <summary>
		/// [0.27.8]
		/// </summary>
		// Token: 0x06000045 RID: 69 RVA: 0x000048C4 File Offset: 0x00002AC4
		public static bool LoadImage(Texture2D tex, byte[] data)
		{
			bool flag;
			try
			{
				if (UnityModManager.unityVersion.Major >= 2017)
				{
					flag = (bool)Assembly.Load("UnityEngine.ImageConversionModule").GetType("UnityEngine.ImageConversion").GetMethod("LoadImage", new Type[]
					{
						typeof(Texture2D),
						typeof(byte[])
					})
						.Invoke(null, new object[] { tex, data });
				}
				else
				{
					flag = (bool)typeof(Texture2D).GetMethod("LoadImage", new Type[] { typeof(byte[]) }).Invoke(tex, new object[] { data });
				}
			}
			catch (Exception ex)
			{
				UnityModManager.Logger.NativeLog(ex.ToString());
				UnityModManager.Logger.Error("Error loading image");
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// [0.27.8] png|jpg
		/// </summary>
		// Token: 0x06000046 RID: 70 RVA: 0x000049A4 File Offset: 0x00002BA4
		public static Texture2D LoadTexture(string filepath)
		{
			try
			{
				if (filepath.EndsWith(".png") || filepath.EndsWith(".jpg"))
				{
					Texture2D texture2D = new Texture2D(2, 2, 5, true, true);
					texture2D.name = Path.GetFileNameWithoutExtension(filepath);
					if (Utils.LoadImage(texture2D, File.ReadAllBytes(filepath)))
					{
						return texture2D;
					}
				}
				else
				{
					UnityModManager.Logger.Log("Unsupported file format for '" + filepath + "'.");
				}
			}
			catch (Exception ex)
			{
				UnityModManager.Logger.NativeLog(ex.ToString());
				UnityModManager.Logger.Error("Error loading texture from '" + filepath + "'");
			}
			return null;
		}

		/// <summary>
		/// [0.18.0]
		/// </summary>
		// Token: 0x06000047 RID: 71 RVA: 0x00004A40 File Offset: 0x00002C40
		public static void CopyFields<T1, T2>(object from, object to, CopyFieldMask defaultMask) where T1 : new() where T2 : new()
		{
			CopyFieldMask copyFieldMask = defaultMask;
			object[] array = typeof(T1).GetCustomAttributes(typeof(CopyFieldsAttribute), false);
			int i;
			for (i = 0; i < array.Length; i++)
			{
				copyFieldMask = ((CopyFieldsAttribute)array[i]).Mask;
			}
			FieldInfo[] fields = typeof(T1).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			i = 0;
			while (i < fields.Length)
			{
				FieldInfo fieldInfo = fields[i];
				CopyAttribute copyAttribute = new CopyAttribute();
				object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(CopyAttribute), false);
				if (customAttributes.Length != 0)
				{
					foreach (CopyAttribute copyAttribute in customAttributes)
					{
					}
					goto IL_00ED;
				}
				if ((copyFieldMask & CopyFieldMask.OnlyCopyAttr) == CopyFieldMask.Any && ((copyFieldMask & CopyFieldMask.SkipNotSerialized) == CopyFieldMask.Any || !fieldInfo.IsNotSerialized) && (((copyFieldMask & CopyFieldMask.Public) > CopyFieldMask.Any && fieldInfo.IsPublic) || ((copyFieldMask & CopyFieldMask.Serialized) > CopyFieldMask.Any && fieldInfo.GetCustomAttributes(typeof(SerializeField), false).Length != 0) || ((copyFieldMask & CopyFieldMask.Public) == CopyFieldMask.Any && (copyFieldMask & CopyFieldMask.Serialized) == CopyFieldMask.Any)))
				{
					goto IL_00ED;
				}
				IL_020B:
				i++;
				continue;
				IL_00ED:
				if (string.IsNullOrEmpty(copyAttribute.Alias))
				{
					copyAttribute.Alias = fieldInfo.Name;
				}
				FieldInfo field = typeof(T2).GetField(copyAttribute.Alias, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field == null)
				{
					if ((copyFieldMask & CopyFieldMask.Matching) == CopyFieldMask.Any)
					{
						UnityModManager.Logger.Error(string.Concat(new string[]
						{
							"Field '",
							typeof(T2).Name,
							".",
							copyAttribute.Alias,
							"' not found"
						}));
						goto IL_020B;
					}
					goto IL_020B;
				}
				else
				{
					if (fieldInfo.FieldType != field.FieldType)
					{
						UnityModManager.Logger.Error(string.Concat(new string[]
						{
							"Fields '",
							typeof(T1).Name,
							".",
							fieldInfo.Name,
							"' and '",
							typeof(T2).Name,
							".",
							field.Name,
							"' have different types"
						}));
						goto IL_020B;
					}
					field.SetValue(to, fieldInfo.GetValue(from));
					goto IL_020B;
				}
			}
		}
	}
}
