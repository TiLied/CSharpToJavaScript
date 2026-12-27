//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;
using System.Diagnostics.CodeAnalysis;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-regexp-regular-expression-objects
[To(ToAttribute.Default)]
public partial class RegExp : RegExpPrototype
{
	[Value("prototype")]
	public static RegExpPrototype Prototype { get; } = new();

	public RegExp([StringSyntax(StringSyntaxAttribute.Regex)] string pattern) { }
	public RegExp([StringSyntax(StringSyntaxAttribute.Regex)] string pattern, string flags) { }
}

//TODO! match etc.!!!! How? Extension methods?
public class RegExpPrototype : FunctionPrototype
{
	[Value("dotAll")]
	public bool DotAll { get; }
	[Value("flags")]
	public string Flags { get; } = string.Empty;
	[Value("global")]
	public bool Global { get; }
	[Value("hasIndices")]
	public bool HasIndices { get; }
	[Value("ignoreCase")]
	public bool IgnoreCase { get; }
	[Value("multiline")]
	public bool Multiline { get; }
	[Value("source")]
	public string Source { get; } = string.Empty;
	[Value("sticky")]
	public bool Sticky { get; }
	[Value("unicode")]
	public bool Unicode { get; }

	public RegExpPrototype() { }

	[Value("exec")]
	public string[] Exec(string str)
	{
		throw new System.NotImplementedException();
	}

	[Value("test")]
	public bool Test(string S)
	{
		throw new System.NotImplementedException();
	}

	[Value("toString")]
	public new string ToString()
	{
		throw new System.NotImplementedException();
	}
}

