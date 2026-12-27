using System;

namespace CSharpToJavaScript.Utils;

/// <summary>
/// Ignore methods, fields etc. Useful for basic interop for calling JS code. Can be combined with ImportAttribute/ValueAttribute.
/// </summary>
[AttributeUsage(AttributeTargets.All)]
public class IgnoreAttribute : Attribute { }

/// <summary>
/// Add a custom import to the file. Useful for basic interop for calling JS code. Can be combined with IgnoreAttribute/ValueAttribute.
/// </summary>
/// <remarks>
/// <blockquote class="IMPORTANT"><h5>IMPORTANT</h5>
/// <para>
/// Only <see href="https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/import#named_import"><em>named imports</em></see> supported with this attribute.
/// </para>
/// </blockquote>
/// </remarks>
[AttributeUsage(AttributeTargets.All)]
public class ImportAttribute : Attribute 
{
	private string _ImportWhat = string.Empty;
	private string _ImportFrom = string.Empty;
	
	public ImportAttribute(string importWhat, string importFrom)
	{
		_ImportWhat = importWhat;
		_ImportFrom = importFrom;
	}
}
/// <summary>
/// Translates class/method to a specified value.
/// </summary>
[AttributeUsage(AttributeTargets.All)]
public class ValueAttribute : Attribute
{
	private string _Value = string.Empty;
	public ValueAttribute(string value)
	{
		_Value = value;
	}
}

/// <summary>
/// Changes class/method based on options.
/// </summary>
/// <remarks>
/// Default: do nothing.<br />
/// None: convert to empty.<br />
/// NoneWithLeadingDotRemoved: convert to empty with the leading dot removed.<br />
/// NoneWithTrailingDotRemoved: convert to empty with the trailing dot removed.<br />
/// </remarks>
[AttributeUsage(AttributeTargets.All)]
public class ToAttribute : Attribute
{
	public const string None = "None";
	public const string NoneWithLeadingDotRemoved = "NoneWithLeadingDotRemoved";
	public const string NoneWithTrailingDotRemoved = "NoneWithTrailingDotRemoved";
	public const string Default = "Default";

	public string To { get; set; } = string.Empty;
	public ToAttribute(string to)
	{
		To = to;
	}

	public string Convert(string str)
	{
		switch (To)
		{
			case NoneWithLeadingDotRemoved:
			case NoneWithTrailingDotRemoved:
			case None:
				return "";
			case Default:
			default:
				return str;
		}
	}
}

/// <summary>
/// Translates a method into a binary operator.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class BinaryAttribute : Attribute
{
	private string _Value = string.Empty;
	public BinaryAttribute(string value)
	{
		_Value = value;
	}
}
/// <summary>
/// Translates a method into a binary operator. Generic as a second argument.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class GenericBinaryAttribute : Attribute
{
	private string _Value = string.Empty;
	public GenericBinaryAttribute(string value)
	{
		_Value = value;
	}
}
/// <summary>
/// Translates a method into an unary operator.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class UnaryAttribute : Attribute
{
	private string _Value = string.Empty;
	public UnaryAttribute(string value)
	{
		_Value = value;
	}
}

/// <summary>
/// Translates a method into an unary operator. Generic as an argument
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class GenericUnaryAttribute : Attribute
{
	private string _Value = string.Empty;
	public GenericUnaryAttribute(string value)
	{
		_Value = value;
	}
}
/// <summary>
/// Translates a class into a JS object.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class ToObjectAttribute : Attribute { }

/// <summary>
/// Translates generic as argument.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class GenericAsArgumentAttribute : Attribute { }
