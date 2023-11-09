using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

	// {{ AOT assemblies
	public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
	{
		"UnityEngine.CoreModule.dll",
		"XFramework.dll",
		"mscorlib.dll",
	};
	// }}

	// {{ constraint implement type
	// }} 

	// {{ AOT generic types
	// System.Action<int,int>
	// System.Action<object,UnityEngine.Vector2Int>
	// System.Action<object>
	// System.Collections.Generic.Dictionary.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.ValueCollection<int,object>
	// System.Collections.Generic.Dictionary<int,object>
	// System.Collections.Generic.Dictionary<object,object>
	// System.Collections.Generic.KeyValuePair<object,object>
	// System.Collections.Generic.List.Enumerator<object>
	// System.Collections.Generic.List<object>
	// System.Collections.Generic.Stack<object>
	// System.Func<object,object>
	// UnityEngine.Events.UnityEvent<byte>
	// XFramework.Manager<object>
	// XFramework.SafeDictionary<int,object>
	// XFramework.Singleton<object>
	// }}

	public void RefMethods()
	{
		// object System.Reflection.CustomAttributeExtensions.GetCustomAttribute<object>(System.Reflection.MemberInfo)
		// object UnityEngine.Component.GetComponent<object>()
		// object UnityEngine.GameObject.GetComponent<object>()
		// object UnityEngine.Object.Instantiate<object>(object)
		// object XFramework.GameObjectExt.GetOrAddComponent<object>(UnityEngine.GameObject)
		// System.Void XFramework.GlobalEvent.Publish<int,int>(string,int,int)
		// System.Void XFramework.GlobalEvent.Publish<int>(string,int)
		// System.Void XFramework.GlobalEvent.Subscribe<int,int>(string,System.Action<int,int>,int)
		// System.Void XFramework.GlobalEvent.UnSubscribe<int,int>(string,System.Action<int,int>)
		// object XFramework.IResLoader.Load<object>(string)
		// System.Void XFramework.IResLoader.LoadAsync<object>(string,System.Action<object>)
		// object XFramework.TransformExt.GetOrAddComponent<object>(UnityEngine.Transform)
		// object XFramework.XJsonUtil.ToObject<object>(string)
	}
}