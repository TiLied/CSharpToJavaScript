using CSharpToJavaScript.APIs.JS.Ecma;
using CSharpToJavaScript.Utils;
using System;

namespace CSharpToJavaScript.APIs.JS;

public partial class EventTarget
{
	[Value("addEventListener")]
	public GlobalObject.Undefined AddEventListener(string type, Action? callback, Union26 options) { throw new System.NotImplementedException(); }
	[Value("addEventListener")]
	public GlobalObject.Undefined AddEventListener<T>(string type, Action<T>? callback, Union26 options) where T : Event { throw new System.NotImplementedException(); }
	
	[Value("removeEventListener")]
	public GlobalObject.Undefined RemoveEventListener(string type, Action? callback, Union27 options) { throw new System.NotImplementedException(); }
	[Value("removeEventListener")]
	public GlobalObject.Undefined RemoveEventListener<T>(string type, Action<T>? callback, Union27 options) where T : Event { throw new System.NotImplementedException(); }

}

