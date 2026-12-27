//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-date-objects
[To(ToAttribute.Default)]
public partial class Date : DatePrototype
{
	[Value("prototype")]
	public static DatePrototype Prototype { get; } = new();

	public Date() { }
	public Date(string value) { }
	public Date(params float[] values) { }

	[Value("now")]
	public static float Now()
	{
		throw new System.NotImplementedException();
	}

	[Value("parse")]
	public static float Parse(string str)
	{
		throw new System.NotImplementedException();
	}

	[To(ToAttribute.Default)]
	public static float UTC(float year, float month = 0, float date = 1, float hours = 0, float minutes = 0, float seconds = 0, float ms = 0)
	{
		throw new System.NotImplementedException();
	}
}

public class DatePrototype : FunctionPrototype
{
	[Value("getDate")]
	public float GetDate()
	{
		throw new System.NotImplementedException();
	}

	[Value("getDay")]
	public float GetDay()
	{
		throw new System.NotImplementedException();
	}

	[Value("getFullYear")]
	public float GetFullYear()
	{
		throw new System.NotImplementedException();
	}

	[Value("getHours")]
	public float GetHours()
	{
		throw new System.NotImplementedException();
	}

	[Value("getMilliseconds")]
	public float GetMilliseconds()
	{
		throw new System.NotImplementedException();
	}

	[Value("getMinutes")]
	public float GetMinutes()
	{
		throw new System.NotImplementedException();
	}

	[Value("getMonth")]
	public float GetMonth()
	{
		throw new System.NotImplementedException();
	}

	[Value("getSeconds")]
	public float GetSeconds()
	{
		throw new System.NotImplementedException();
	}

	[Value("getTime")]
	public float GetTime()
	{
		throw new System.NotImplementedException();
	}

	[Value("getTimezoneOffset")]
	public float GetTimezoneOffset()
	{
		throw new System.NotImplementedException();
	}

	[Value("getUTCDate")]
	public float GetUTCDate()
	{
		throw new System.NotImplementedException();
	}

	[Value("getUTCDay")]
	public float GetUTCDay()
	{
		throw new System.NotImplementedException();
	}

	[Value("getUTCFullYear")]
	public float GetUTCFullYear()
	{
		throw new System.NotImplementedException();
	}

	[Value("getUTCHours")]
	public float GetUTCHours()
	{
		throw new System.NotImplementedException();
	}

	[Value("getUTCMilliseconds")]
	public float GetUTCMilliseconds()
	{
		throw new System.NotImplementedException();
	}

	[Value("getUTCMinutes")]
	public float GetUTCMinutes()
	{
		throw new System.NotImplementedException();
	}

	[Value("getUTCMonth")]
	public float GetUTCMonth()
	{
		throw new System.NotImplementedException();
	}

	[Value("getUTCSeconds")]
	public float GetUTCSeconds()
	{
		throw new System.NotImplementedException();
	}

	[Value("setDate")]
	public float SetDate(float date)
	{
		throw new System.NotImplementedException();
	}

	[Value("setFullYear")]
	public float SetFullYear(float year, float? month = null, float? date = null)
	{
		throw new System.NotImplementedException();
	}

	[Value("setHours")]
	public float SetHours(float hour, float? min = null, float? sec = null, float? ms = null)
	{
		throw new System.NotImplementedException();
	}

	[Value("setMilliseconds")]
	public float SetMilliseconds(float ms)
	{
		throw new System.NotImplementedException();
	}

	[Value("setMinutes")]
	public float SetMinutes(float min, float? sec = null, float? ms = null)
	{
		throw new System.NotImplementedException();
	}

	[Value("setMonth")]
	public float SetMonth(float month, float? date = null)
	{
		throw new System.NotImplementedException();
	}

	[Value("setSeconds")]
	public float SetSeconds(float sec, float? ms = null)
	{
		throw new System.NotImplementedException();
	}

	[Value("setTime")]
	public float SetTime(float time)
	{
		throw new System.NotImplementedException();
	}

	[Value("setUTCDate")]
	public float SetUTCDate(float date)
	{
		throw new System.NotImplementedException();
	}

	[Value("setUTCFullYear")]
	public float SetUTCFullYear(float year, float? month = null, float? date = null)
	{
		throw new System.NotImplementedException();
	}

	[Value("setUTCHours")]
	public float SetUTCHours(float hour, float? min = null, float? sec = null, float? ms = null)
	{
		throw new System.NotImplementedException();
	}

	[Value("setUTCMilliseconds")]
	public float SetUTCMilliseconds(float ms)
	{
		throw new System.NotImplementedException();
	}

	[Value("setUTCMinutes")]
	public float SetUTCMinutes(float min, float? sec = null, float? ms = null)
	{
		throw new System.NotImplementedException();
	}

	[Value("setUTCMonth")]
	public float SetUTCMonth(float month, float? date = null)
	{
		throw new System.NotImplementedException();
	}

	[Value("setUTCSeconds")]
	public float SetUTCSeconds(float sec, float? ms = null)
	{
		throw new System.NotImplementedException();
	}

	[Value("toDateString")]
	public string ToDateString()
	{
		throw new System.NotImplementedException();
	}

	[Value("toISOString")]
	public string ToISOString()
	{
		throw new System.NotImplementedException();
	}

	[Value("toJSON")]
	public string ToJSON(dynamic key)
	{
		throw new System.NotImplementedException();
	}

	[Value("toLocaleDateString")]
	public string ToLocaleDateString(dynamic? reserved1 = null, dynamic? reserved2 = null)
	{
		throw new System.NotImplementedException();
	}
	/*
	public override string ToLocaleString(dynamic? reserved1 = null, dynamic? reserved2 = null)
	{
		throw new System.NotImplementedException();
	}
	*/
	[Value("toLocaleTimeString")]
	public string ToLocaleTimeString(dynamic? reserved1 = null, dynamic? reserved2 = null)
	{
		throw new System.NotImplementedException();
	}

	[Value("toString")]
	public new string ToString()
	{
		throw new System.NotImplementedException();
	}

	[Value("toTimeString")]
	public string ToTimeString()
	{
		throw new System.NotImplementedException();
	}

	[Value("toUTCString")]
	public string ToUTCString()
	{
		throw new System.NotImplementedException();
	}

	[Value("valueOf")]
	public new float ValueOf()
	{
		throw new System.NotImplementedException();
	}

	//https://ecma-international.org/wp-content/uploads/ECMA-262_3rd_edition_december_1999.pdf
	//B.2.4

	[Value("getYear")]
	public float GetYear()
	{
		throw new System.NotImplementedException();
	}
	//B.2.5

	[Value("setYear")]
	public float SetYear(float year)
	{
		throw new System.NotImplementedException();
	}
	//B.2.6

	[Value("toGMTString")]
	public string ToGMTString()
	{
		throw new System.NotImplementedException();
	}
}

