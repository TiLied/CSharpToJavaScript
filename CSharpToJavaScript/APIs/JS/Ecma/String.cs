//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;
using System.Text.RegularExpressions;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-string-objects
[To(ToAttribute.Default)]
public partial class String : StringPrototype
{
	public dynamic? Value { get; set; }

	public static implicit operator String(string value) { return new String(value) { Value = value }; }
	public static implicit operator string(String value) { return new String(value) { Value = value }; }
	
	[Value("prototype")]
	public static StringPrototype Prototype { get; } = new();

	[Value("length")]
	public int Length { get; } = 0;

	[To(ToAttribute.Default)]
	public String(string value = "") { }

	[Value("fromCharCode")]
	public static string FromCharCode(params Number[] codeUnits) 
	{
		throw new System.NotImplementedException();
	}
	[Value("fromCodePoint")]
	public static string FromCodePoint(params Number[] codePoints)
	{
		throw new System.NotImplementedException();
	}
	//TODO template

	[Value("raw")]
	public static string Raw(dynamic template, params string[] substitutions)
	{
		throw new System.NotImplementedException();
	}

}
	
public partial class StringPrototype : FunctionPrototype
{
	public StringPrototype() { }

	[Value("at")]
	public int At(int index) 
	{
		throw new System.NotImplementedException();
	}
	[Value("charAt")]
	public string CharAt(int pos)
	{
		throw new System.NotImplementedException();
	}
	[Value("charCodeAt")]
	public int CharCodeAt(int pos)
	{
		throw new System.NotImplementedException();
	}
	[Value("codePointAt")]
	public int CodePointAt(int pos)
	{
		throw new System.NotImplementedException();
	}
	[Value("concat")]
	public string Concat(params string[] args )
	{
		throw new System.NotImplementedException();
	}
	[Value("endsWith")]
	public bool EndsWith(string searchString, int endPosition = 0 )
	{
		throw new System.NotImplementedException();
	}
	[Value("includes")]
	public bool Includes(string searchString, int position = 0 )
	{
		throw new System.NotImplementedException();
	}
	[Value("indexOf")]
	public bool IndexOf(string searchString, int position = 0 )
	{
		throw new System.NotImplementedException();
	}
	[Value("lastIndexOf")]
	public bool LastIndexOf(string searchString, int position = 0 )
	{
		throw new System.NotImplementedException();
	}
	[Value("localeCompare")]
	public int LocaleCompare(string that, dynamic? reserved1 = null, dynamic? reserved2 = null )
	{
		throw new System.NotImplementedException();
	}
	[Value("match")]
	public dynamic[] Match(RegExp regexp)
	{
		throw new System.NotImplementedException();
	}
	[Value("matchAll")]
	public dynamic[] MatchAll(RegExp regexp )
	{
		throw new System.NotImplementedException();
	}
	[Value("normalize")]
	public string Normalize(string form = "NFC")
	{
		throw new System.NotImplementedException();
	}
	[Value("padEnd")]
	public string PadEnd(int maxLength, string fillString = "" )
	{
		throw new System.NotImplementedException();
	}
	[Value("padStart")]
	public string PadStart(int maxLength, string fillString = "")
	{
		throw new System.NotImplementedException();
	}
	[Value("repeat")]
	public string Repeat(int count )
	{
		throw new System.NotImplementedException();
	}
	[Value("replace")]
	public string Replace(string searchValue, string replaceValue )
	{
		throw new System.NotImplementedException();
	}
	[Value("replaceAll")]
	public string ReplaceAll(string searchValue, string replaceValue )
	{
		throw new System.NotImplementedException();
	}
	[Value("search")]
	public int Search(Regex regexp )
	{
		throw new System.NotImplementedException();
	}
	[Value("slice")]
	public string Slice(int start,int end )
	{
		throw new System.NotImplementedException();
	}
	[Value("split")]
	public string[] Split(string separator, int limit = 0)
	{
		throw new System.NotImplementedException();
	}
	[Value("startsWith")]
	public bool StartsWith(string searchString, int position = 0 )
	{
		throw new System.NotImplementedException();
	}
	[Value("substring")]
	public string Substring(int start,int end = 0)
	{
		throw new System.NotImplementedException();
	}
	[Value("toLocaleLowerCase")]
	public string ToLocaleLowerCase(dynamic? reserved1 = null, dynamic? reserved2 = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("toLocaleUpperCase")]
	public string ToLocaleUpperCase(dynamic? reserved1 = null, dynamic? reserved2 = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("toLowerCase")]
	public string ToLowerCase()
	{
		throw new System.NotImplementedException();
	}
	[Value("toString")]
	public new string ToString()
	{
		throw new System.NotImplementedException();
	}
	[Value("toUpperCase")]
	public string ToUpperCase()
	{
		throw new System.NotImplementedException();
	}
	[Value("trim")]
	public string Trim()
	{
		throw new System.NotImplementedException();
	}
	[Value("trimEnd")]
	public string TrimEnd()
	{
		throw new System.NotImplementedException();
	}
	[Value("trimStart")]
	public string TrimStart()
	{
		throw new System.NotImplementedException();
	}
	[Value("valueOf")]
	public new String ValueOf()
	{
		throw new System.NotImplementedException();
	}

	//https://262.ecma-international.org/5.1/index.html#sec-B.2.3

	[Value("substr")]
	public string Substr(int start, int length)
	{
		throw new System.NotImplementedException();
	}
}
