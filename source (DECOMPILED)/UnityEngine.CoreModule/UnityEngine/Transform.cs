using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200023C RID: 572
	[NativeHeader("Configuration/UnityConfigure.h")]
	[RequiredByNativeCode]
	[NativeHeader("Runtime/Transform/Transform.h")]
	[NativeHeader("Runtime/Transform/ScriptBindings/TransformScriptBindings.h")]
	public class Transform : Component, IEnumerable
	{
		// Token: 0x06001867 RID: 6247 RVA: 0x00027A42 File Offset: 0x00025C42
		protected Transform()
		{
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06001868 RID: 6248 RVA: 0x00027A4C File Offset: 0x00025C4C
		// (set) Token: 0x06001869 RID: 6249 RVA: 0x00027A62 File Offset: 0x00025C62
		public Vector3 position
		{
			get
			{
				Vector3 vector;
				this.get_position_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_position_Injected(ref value);
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x0600186A RID: 6250 RVA: 0x00027A6C File Offset: 0x00025C6C
		// (set) Token: 0x0600186B RID: 6251 RVA: 0x00027A82 File Offset: 0x00025C82
		public Vector3 localPosition
		{
			get
			{
				Vector3 vector;
				this.get_localPosition_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_localPosition_Injected(ref value);
			}
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x00027A8C File Offset: 0x00025C8C
		internal Vector3 GetLocalEulerAngles(RotationOrder order)
		{
			Vector3 vector;
			this.GetLocalEulerAngles_Injected(order, out vector);
			return vector;
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x00027AA3 File Offset: 0x00025CA3
		internal void SetLocalEulerAngles(Vector3 euler, RotationOrder order)
		{
			this.SetLocalEulerAngles_Injected(ref euler, order);
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x00027AAE File Offset: 0x00025CAE
		[NativeConditional("UNITY_EDITOR")]
		internal void SetLocalEulerHint(Vector3 euler)
		{
			this.SetLocalEulerHint_Injected(ref euler);
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x0600186F RID: 6255 RVA: 0x00027AB8 File Offset: 0x00025CB8
		// (set) Token: 0x06001870 RID: 6256 RVA: 0x00027AD8 File Offset: 0x00025CD8
		public Vector3 eulerAngles
		{
			get
			{
				return this.rotation.eulerAngles;
			}
			set
			{
				this.rotation = Quaternion.Euler(value);
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001871 RID: 6257 RVA: 0x00027AE8 File Offset: 0x00025CE8
		// (set) Token: 0x06001872 RID: 6258 RVA: 0x00027B08 File Offset: 0x00025D08
		public Vector3 localEulerAngles
		{
			get
			{
				return this.localRotation.eulerAngles;
			}
			set
			{
				this.localRotation = Quaternion.Euler(value);
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001873 RID: 6259 RVA: 0x00027B18 File Offset: 0x00025D18
		// (set) Token: 0x06001874 RID: 6260 RVA: 0x00027B3A File Offset: 0x00025D3A
		public Vector3 right
		{
			get
			{
				return this.rotation * Vector3.right;
			}
			set
			{
				this.rotation = Quaternion.FromToRotation(Vector3.right, value);
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001875 RID: 6261 RVA: 0x00027B50 File Offset: 0x00025D50
		// (set) Token: 0x06001876 RID: 6262 RVA: 0x00027B72 File Offset: 0x00025D72
		public Vector3 up
		{
			get
			{
				return this.rotation * Vector3.up;
			}
			set
			{
				this.rotation = Quaternion.FromToRotation(Vector3.up, value);
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x00027B88 File Offset: 0x00025D88
		// (set) Token: 0x06001878 RID: 6264 RVA: 0x00027BAA File Offset: 0x00025DAA
		public Vector3 forward
		{
			get
			{
				return this.rotation * Vector3.forward;
			}
			set
			{
				this.rotation = Quaternion.LookRotation(value);
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06001879 RID: 6265 RVA: 0x00027BBC File Offset: 0x00025DBC
		// (set) Token: 0x0600187A RID: 6266 RVA: 0x00027BD2 File Offset: 0x00025DD2
		public Quaternion rotation
		{
			get
			{
				Quaternion quaternion;
				this.get_rotation_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_rotation_Injected(ref value);
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600187B RID: 6267 RVA: 0x00027BDC File Offset: 0x00025DDC
		// (set) Token: 0x0600187C RID: 6268 RVA: 0x00027BF2 File Offset: 0x00025DF2
		public Quaternion localRotation
		{
			get
			{
				Quaternion quaternion;
				this.get_localRotation_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_localRotation_Injected(ref value);
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x0600187D RID: 6269 RVA: 0x00027BFC File Offset: 0x00025DFC
		// (set) Token: 0x0600187E RID: 6270 RVA: 0x00027C14 File Offset: 0x00025E14
		[NativeConditional("UNITY_EDITOR")]
		internal RotationOrder rotationOrder
		{
			get
			{
				return (RotationOrder)this.GetRotationOrderInternal();
			}
			set
			{
				this.SetRotationOrderInternal(value);
			}
		}

		// Token: 0x0600187F RID: 6271
		[NativeMethod("GetRotationOrder")]
		[NativeConditional("UNITY_EDITOR")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern int GetRotationOrderInternal();

		// Token: 0x06001880 RID: 6272
		[NativeMethod("SetRotationOrder")]
		[NativeConditional("UNITY_EDITOR")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern void SetRotationOrderInternal(RotationOrder rotationOrder);

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001881 RID: 6273 RVA: 0x00027C20 File Offset: 0x00025E20
		// (set) Token: 0x06001882 RID: 6274 RVA: 0x00027C36 File Offset: 0x00025E36
		public Vector3 localScale
		{
			get
			{
				Vector3 vector;
				this.get_localScale_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_localScale_Injected(ref value);
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x00027C40 File Offset: 0x00025E40
		// (set) Token: 0x06001884 RID: 6276 RVA: 0x00027C58 File Offset: 0x00025E58
		public Transform parent
		{
			get
			{
				return this.parentInternal;
			}
			set
			{
				bool flag = this is RectTransform;
				if (flag)
				{
					Debug.LogWarning("Parent of RectTransform is being set with parent property. Consider using the SetParent method instead, with the worldPositionStays argument set to false. This will retain local orientation and scale rather than world orientation and scale, which can prevent common UI scaling issues.", this);
				}
				this.parentInternal = value;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001885 RID: 6277 RVA: 0x00027C88 File Offset: 0x00025E88
		// (set) Token: 0x06001886 RID: 6278 RVA: 0x00027CA0 File Offset: 0x00025EA0
		internal Transform parentInternal
		{
			get
			{
				return this.GetParent();
			}
			set
			{
				this.SetParent(value);
			}
		}

		// Token: 0x06001887 RID: 6279
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern Transform GetParent();

		// Token: 0x06001888 RID: 6280 RVA: 0x00027CAB File Offset: 0x00025EAB
		public void SetParent(Transform p)
		{
			this.SetParent(p, true);
		}

		// Token: 0x06001889 RID: 6281
		[FreeFunction("SetParent", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void SetParent(Transform parent, bool worldPositionStays);

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x00027CB8 File Offset: 0x00025EB8
		public Matrix4x4 worldToLocalMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_worldToLocalMatrix_Injected(out matrix4x);
				return matrix4x;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x0600188B RID: 6283 RVA: 0x00027CD0 File Offset: 0x00025ED0
		public Matrix4x4 localToWorldMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_localToWorldMatrix_Injected(out matrix4x);
				return matrix4x;
			}
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x00027CE6 File Offset: 0x00025EE6
		public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
		{
			this.SetPositionAndRotation_Injected(ref position, ref rotation);
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x00027CF4 File Offset: 0x00025EF4
		public void Translate(Vector3 translation, [DefaultValue("Space.Self")] Space relativeTo)
		{
			bool flag = relativeTo == Space.World;
			if (flag)
			{
				this.position += translation;
			}
			else
			{
				this.position += this.TransformDirection(translation);
			}
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x00027D38 File Offset: 0x00025F38
		public void Translate(Vector3 translation)
		{
			this.Translate(translation, Space.Self);
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x00027D44 File Offset: 0x00025F44
		public void Translate(float x, float y, float z, [DefaultValue("Space.Self")] Space relativeTo)
		{
			this.Translate(new Vector3(x, y, z), relativeTo);
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x00027D58 File Offset: 0x00025F58
		public void Translate(float x, float y, float z)
		{
			this.Translate(new Vector3(x, y, z), Space.Self);
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x00027D6C File Offset: 0x00025F6C
		public void Translate(Vector3 translation, Transform relativeTo)
		{
			bool flag = relativeTo;
			if (flag)
			{
				this.position += relativeTo.TransformDirection(translation);
			}
			else
			{
				this.position += translation;
			}
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x00027DB2 File Offset: 0x00025FB2
		public void Translate(float x, float y, float z, Transform relativeTo)
		{
			this.Translate(new Vector3(x, y, z), relativeTo);
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x00027DC8 File Offset: 0x00025FC8
		public void Rotate(Vector3 eulers, [DefaultValue("Space.Self")] Space relativeTo)
		{
			Quaternion quaternion = Quaternion.Euler(eulers.x, eulers.y, eulers.z);
			bool flag = relativeTo == Space.Self;
			if (flag)
			{
				this.localRotation *= quaternion;
			}
			else
			{
				this.rotation *= Quaternion.Inverse(this.rotation) * quaternion * this.rotation;
			}
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x00027E3B File Offset: 0x0002603B
		public void Rotate(Vector3 eulers)
		{
			this.Rotate(eulers, Space.Self);
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x00027E47 File Offset: 0x00026047
		public void Rotate(float xAngle, float yAngle, float zAngle, [DefaultValue("Space.Self")] Space relativeTo)
		{
			this.Rotate(new Vector3(xAngle, yAngle, zAngle), relativeTo);
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x00027E5B File Offset: 0x0002605B
		public void Rotate(float xAngle, float yAngle, float zAngle)
		{
			this.Rotate(new Vector3(xAngle, yAngle, zAngle), Space.Self);
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x00027E6E File Offset: 0x0002606E
		[NativeMethod("RotateAround")]
		internal void RotateAroundInternal(Vector3 axis, float angle)
		{
			this.RotateAroundInternal_Injected(ref axis, angle);
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x00027E7C File Offset: 0x0002607C
		public void Rotate(Vector3 axis, float angle, [DefaultValue("Space.Self")] Space relativeTo)
		{
			bool flag = relativeTo == Space.Self;
			if (flag)
			{
				this.RotateAroundInternal(base.transform.TransformDirection(axis), angle * 0.017453292f);
			}
			else
			{
				this.RotateAroundInternal(axis, angle * 0.017453292f);
			}
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x00027EBD File Offset: 0x000260BD
		public void Rotate(Vector3 axis, float angle)
		{
			this.Rotate(axis, angle, Space.Self);
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x00027ECC File Offset: 0x000260CC
		public void RotateAround(Vector3 point, Vector3 axis, float angle)
		{
			Vector3 vector = this.position;
			Quaternion quaternion = Quaternion.AngleAxis(angle, axis);
			Vector3 vector2 = vector - point;
			vector2 = quaternion * vector2;
			vector = point + vector2;
			this.position = vector;
			this.RotateAroundInternal(axis, angle * 0.017453292f);
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x00027F18 File Offset: 0x00026118
		public void LookAt(Transform target, [DefaultValue("Vector3.up")] Vector3 worldUp)
		{
			bool flag = target;
			if (flag)
			{
				this.LookAt(target.position, worldUp);
			}
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00027F40 File Offset: 0x00026140
		public void LookAt(Transform target)
		{
			bool flag = target;
			if (flag)
			{
				this.LookAt(target.position, Vector3.up);
			}
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x00027F6A File Offset: 0x0002616A
		public void LookAt(Vector3 worldPosition, [DefaultValue("Vector3.up")] Vector3 worldUp)
		{
			this.Internal_LookAt(worldPosition, worldUp);
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x00027F76 File Offset: 0x00026176
		public void LookAt(Vector3 worldPosition)
		{
			this.Internal_LookAt(worldPosition, Vector3.up);
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00027F86 File Offset: 0x00026186
		[FreeFunction("Internal_LookAt", HasExplicitThis = true)]
		private void Internal_LookAt(Vector3 worldPosition, Vector3 worldUp)
		{
			this.Internal_LookAt_Injected(ref worldPosition, ref worldUp);
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x00027F94 File Offset: 0x00026194
		public Vector3 TransformDirection(Vector3 direction)
		{
			Vector3 vector;
			this.TransformDirection_Injected(ref direction, out vector);
			return vector;
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x00027FAC File Offset: 0x000261AC
		public Vector3 TransformDirection(float x, float y, float z)
		{
			return this.TransformDirection(new Vector3(x, y, z));
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x00027FCC File Offset: 0x000261CC
		public Vector3 InverseTransformDirection(Vector3 direction)
		{
			Vector3 vector;
			this.InverseTransformDirection_Injected(ref direction, out vector);
			return vector;
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x00027FE4 File Offset: 0x000261E4
		public Vector3 InverseTransformDirection(float x, float y, float z)
		{
			return this.InverseTransformDirection(new Vector3(x, y, z));
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x00028004 File Offset: 0x00026204
		public Vector3 TransformVector(Vector3 vector)
		{
			Vector3 vector2;
			this.TransformVector_Injected(ref vector, out vector2);
			return vector2;
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x0002801C File Offset: 0x0002621C
		public Vector3 TransformVector(float x, float y, float z)
		{
			return this.TransformVector(new Vector3(x, y, z));
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x0002803C File Offset: 0x0002623C
		public Vector3 InverseTransformVector(Vector3 vector)
		{
			Vector3 vector2;
			this.InverseTransformVector_Injected(ref vector, out vector2);
			return vector2;
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x00028054 File Offset: 0x00026254
		public Vector3 InverseTransformVector(float x, float y, float z)
		{
			return this.InverseTransformVector(new Vector3(x, y, z));
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x00028074 File Offset: 0x00026274
		public Vector3 TransformPoint(Vector3 position)
		{
			Vector3 vector;
			this.TransformPoint_Injected(ref position, out vector);
			return vector;
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x0002808C File Offset: 0x0002628C
		public Vector3 TransformPoint(float x, float y, float z)
		{
			return this.TransformPoint(new Vector3(x, y, z));
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x000280AC File Offset: 0x000262AC
		public Vector3 InverseTransformPoint(Vector3 position)
		{
			Vector3 vector;
			this.InverseTransformPoint_Injected(ref position, out vector);
			return vector;
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x000280C4 File Offset: 0x000262C4
		public Vector3 InverseTransformPoint(float x, float y, float z)
		{
			return this.InverseTransformPoint(new Vector3(x, y, z));
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x000280E4 File Offset: 0x000262E4
		public Transform root
		{
			get
			{
				return this.GetRoot();
			}
		}

		// Token: 0x060018AD RID: 6317
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern Transform GetRoot();

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x060018AE RID: 6318
		public extern int childCount
		{
			[NativeMethod("GetChildrenCount")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060018AF RID: 6319
		[FreeFunction("DetachChildren", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void DetachChildren();

		// Token: 0x060018B0 RID: 6320
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void SetAsFirstSibling();

		// Token: 0x060018B1 RID: 6321
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void SetAsLastSibling();

		// Token: 0x060018B2 RID: 6322
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void SetSiblingIndex(int index);

		// Token: 0x060018B3 RID: 6323
		[NativeMethod("MoveAfterSiblingInternal")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern void MoveAfterSibling(Transform transform, bool notifyEditorAndMarkDirty);

		// Token: 0x060018B4 RID: 6324
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern int GetSiblingIndex();

		// Token: 0x060018B5 RID: 6325
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Transform FindRelativeTransformWithPath([NotNull("NullExceptionObject")] Transform transform, string path, [DefaultValue("false")] bool isActiveOnly);

		// Token: 0x060018B6 RID: 6326 RVA: 0x000280FC File Offset: 0x000262FC
		public Transform Find(string n)
		{
			bool flag = n == null;
			if (flag)
			{
				throw new ArgumentNullException("Name cannot be null");
			}
			return Transform.FindRelativeTransformWithPath(this, n, false);
		}

		// Token: 0x060018B7 RID: 6327
		[NativeConditional("UNITY_EDITOR")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern void SendTransformChangedScale();

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x0002812C File Offset: 0x0002632C
		public Vector3 lossyScale
		{
			[NativeMethod("GetWorldScaleLossy")]
			get
			{
				Vector3 vector;
				this.get_lossyScale_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x060018B9 RID: 6329
		[FreeFunction("Internal_IsChildOrSameTransform", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern bool IsChildOf([NotNull("ArgumentNullException")] Transform parent);

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x060018BA RID: 6330
		// (set) Token: 0x060018BB RID: 6331
		[NativeProperty("HasChangedDeprecated")]
		public extern bool hasChanged
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x00028144 File Offset: 0x00026344
		[Obsolete("FindChild has been deprecated. Use Find instead (UnityUpgradable) -> Find([mscorlib] System.String)", false)]
		public Transform FindChild(string n)
		{
			return this.Find(n);
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x00028160 File Offset: 0x00026360
		public IEnumerator GetEnumerator()
		{
			return new Transform.Enumerator(this);
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x00028178 File Offset: 0x00026378
		[Obsolete("warning use Transform.Rotate instead.")]
		public void RotateAround(Vector3 axis, float angle)
		{
			this.RotateAround_Injected(ref axis, angle);
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x00028183 File Offset: 0x00026383
		[Obsolete("warning use Transform.Rotate instead.")]
		public void RotateAroundLocal(Vector3 axis, float angle)
		{
			this.RotateAroundLocal_Injected(ref axis, angle);
		}

		// Token: 0x060018C0 RID: 6336
		[FreeFunction("GetChild", HasExplicitThis = true)]
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Transform GetChild(int index);

		// Token: 0x060018C1 RID: 6337
		[Obsolete("warning use Transform.childCount instead (UnityUpgradable) -> Transform.childCount", false)]
		[NativeMethod("GetChildrenCount")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern int GetChildCount();

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x00028190 File Offset: 0x00026390
		// (set) Token: 0x060018C3 RID: 6339 RVA: 0x000281A8 File Offset: 0x000263A8
		public int hierarchyCapacity
		{
			get
			{
				return this.internal_getHierarchyCapacity();
			}
			set
			{
				this.internal_setHierarchyCapacity(value);
			}
		}

		// Token: 0x060018C4 RID: 6340
		[FreeFunction("GetHierarchyCapacity", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern int internal_getHierarchyCapacity();

		// Token: 0x060018C5 RID: 6341
		[FreeFunction("SetHierarchyCapacity", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void internal_setHierarchyCapacity(int value);

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x000281B4 File Offset: 0x000263B4
		public int hierarchyCount
		{
			get
			{
				return this.internal_getHierarchyCount();
			}
		}

		// Token: 0x060018C7 RID: 6343
		[FreeFunction("GetHierarchyCount", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern int internal_getHierarchyCount();

		// Token: 0x060018C8 RID: 6344
		[NativeConditional("UNITY_EDITOR")]
		[FreeFunction("IsNonUniformScaleTransform", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern bool IsNonUniformScaleTransform();

		// Token: 0x060018C9 RID: 6345
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_position_Injected(out Vector3 ret);

		// Token: 0x060018CA RID: 6346
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_position_Injected(ref Vector3 value);

		// Token: 0x060018CB RID: 6347
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_localPosition_Injected(out Vector3 ret);

		// Token: 0x060018CC RID: 6348
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_localPosition_Injected(ref Vector3 value);

		// Token: 0x060018CD RID: 6349
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void GetLocalEulerAngles_Injected(RotationOrder order, out Vector3 ret);

		// Token: 0x060018CE RID: 6350
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void SetLocalEulerAngles_Injected(ref Vector3 euler, RotationOrder order);

		// Token: 0x060018CF RID: 6351
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void SetLocalEulerHint_Injected(ref Vector3 euler);

		// Token: 0x060018D0 RID: 6352
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_rotation_Injected(out Quaternion ret);

		// Token: 0x060018D1 RID: 6353
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_rotation_Injected(ref Quaternion value);

		// Token: 0x060018D2 RID: 6354
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_localRotation_Injected(out Quaternion ret);

		// Token: 0x060018D3 RID: 6355
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_localRotation_Injected(ref Quaternion value);

		// Token: 0x060018D4 RID: 6356
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_localScale_Injected(out Vector3 ret);

		// Token: 0x060018D5 RID: 6357
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_localScale_Injected(ref Vector3 value);

		// Token: 0x060018D6 RID: 6358
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_worldToLocalMatrix_Injected(out Matrix4x4 ret);

		// Token: 0x060018D7 RID: 6359
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_localToWorldMatrix_Injected(out Matrix4x4 ret);

		// Token: 0x060018D8 RID: 6360
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void SetPositionAndRotation_Injected(ref Vector3 position, ref Quaternion rotation);

		// Token: 0x060018D9 RID: 6361
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void RotateAroundInternal_Injected(ref Vector3 axis, float angle);

		// Token: 0x060018DA RID: 6362
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Internal_LookAt_Injected(ref Vector3 worldPosition, ref Vector3 worldUp);

		// Token: 0x060018DB RID: 6363
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void TransformDirection_Injected(ref Vector3 direction, out Vector3 ret);

		// Token: 0x060018DC RID: 6364
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void InverseTransformDirection_Injected(ref Vector3 direction, out Vector3 ret);

		// Token: 0x060018DD RID: 6365
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void TransformVector_Injected(ref Vector3 vector, out Vector3 ret);

		// Token: 0x060018DE RID: 6366
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void InverseTransformVector_Injected(ref Vector3 vector, out Vector3 ret);

		// Token: 0x060018DF RID: 6367
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void TransformPoint_Injected(ref Vector3 position, out Vector3 ret);

		// Token: 0x060018E0 RID: 6368
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void InverseTransformPoint_Injected(ref Vector3 position, out Vector3 ret);

		// Token: 0x060018E1 RID: 6369
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_lossyScale_Injected(out Vector3 ret);

		// Token: 0x060018E2 RID: 6370
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void RotateAround_Injected(ref Vector3 axis, float angle);

		// Token: 0x060018E3 RID: 6371
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void RotateAroundLocal_Injected(ref Vector3 axis, float angle);

		// Token: 0x0200023D RID: 573
		private class Enumerator : IEnumerator
		{
			// Token: 0x060018E4 RID: 6372 RVA: 0x000281CC File Offset: 0x000263CC
			internal Enumerator(Transform outer)
			{
				this.outer = outer;
			}

			// Token: 0x1700050B RID: 1291
			// (get) Token: 0x060018E5 RID: 6373 RVA: 0x000281E4 File Offset: 0x000263E4
			public object Current
			{
				get
				{
					return this.outer.GetChild(this.currentIndex);
				}
			}

			// Token: 0x060018E6 RID: 6374 RVA: 0x00028208 File Offset: 0x00026408
			public bool MoveNext()
			{
				int childCount = this.outer.childCount;
				int num = this.currentIndex + 1;
				this.currentIndex = num;
				return num < childCount;
			}

			// Token: 0x060018E7 RID: 6375 RVA: 0x0002823A File Offset: 0x0002643A
			public void Reset()
			{
				this.currentIndex = -1;
			}

			// Token: 0x0400081E RID: 2078
			private Transform outer;

			// Token: 0x0400081F RID: 2079
			private int currentIndex = -1;
		}
	}
}
