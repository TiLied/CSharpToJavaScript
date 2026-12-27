using CSharpToJavaScript.APIs.JS.Ecma;
using CSharpToJavaScript.Utils;
using System;

namespace CSharpToJavaScript.APIs.JS;

public partial class CustomElementRegistry
{
	[Value("define")]
	[GenericAsArgument]
	public GlobalObject.Undefined Define<C>(string name) { throw new NotImplementedException(); }
}