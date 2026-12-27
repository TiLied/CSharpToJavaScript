//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-symbol-objects
[To(ToAttribute.Default)]
public partial class Symbol : SymbolPrototype
{
	//TODO! How?
	//https://262.ecma-international.org/14.0/#sec-symbol.asynciterator
	//https://262.ecma-international.org/14.0/#sec-symbol.hasinstance
	//https://262.ecma-international.org/14.0/#sec-symbol.iterator
	//https://262.ecma-international.org/14.0/#sec-symbol.match
	//https://262.ecma-international.org/14.0/#sec-symbol.matchall
	//https://262.ecma-international.org/14.0/#sec-symbol.replace
	//https://262.ecma-international.org/14.0/#sec-symbol.search
	//https://262.ecma-international.org/14.0/#sec-symbol.species
	//https://262.ecma-international.org/14.0/#sec-symbol.split
	//https://262.ecma-international.org/14.0/#sec-symbol.toprimitive
	//https://262.ecma-international.org/14.0/#sec-symbol.tostringtag
	//https://262.ecma-international.org/14.0/#sec-symbol.unscopables
	
	[Value("prototype")]
	public SymbolPrototype Prototype { get; } = new();

	[Value("for")]
	public static Symbol For(string key) 
	{
		throw new System.NotImplementedException();
	}

	[Value("keyFor")]
	public static string KeyFor(Symbol sym)
	{
		throw new System.NotImplementedException();
	}
}
public partial class SymbolPrototype : FunctionPrototype
{
	[Value("description")]
	public string Description { get; } = string.Empty;
	public SymbolPrototype() { }
	[Value("toString")]
	public string ToString(dynamic? radix = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("valueOf")]
	public new Symbol ValueOf()
	{
		throw new System.NotImplementedException();
	}

}
