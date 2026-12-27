using CSharpToJavaScript.Utils;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace CSharpToJavaScript;

internal class WithSemanticWalker : CSharpSyntaxWalker
{
	private readonly ProcessBuiltIns _ProcessBuiltIns = new();
	private readonly SemanticModel _Model;
	private readonly CSTOJSOptions _Options;

	private readonly Dictionary<string, List<string>> _ExportedClasses;

	private ITypeSymbol? _CurrentClassSymbol = null;

	private bool _NoneWithTrailingDotRemoved = false;

	public OrderedDictionary<SyntaxNode, SyntaxNode> ReplaceNodes = new();
	public OrderedDictionary<SyntaxToken, SyntaxToken> ReplaceTokens = new();
	
	public Dictionary<string, List<string>> ImportClasses = new();
	public Dictionary<string, List<string>> ImportFromAttribute = new();

	public WithSemanticWalker(SemanticModel semanticModel, CSTOJSOptions options, Dictionary<string, List<string>> exportedClasses)
	{
		_Model = semanticModel;
		_Options = options;
		_ExportedClasses = exportedClasses;
	}

#if DEBUG
	public override void Visit(SyntaxNode? node)
	{
		if (node != null)
			Log.InfoLine($"kind: {node.Kind()} \n\t{node.ToString()}");

		base.Visit(node);
	}
#endif
	public override void VisitUsingDirective(UsingDirectiveSyntax node)
	{
		return;
	}
	public override void VisitExternAliasDirective(ExternAliasDirectiveSyntax node)
	{
		return;
	}
	public override void VisitClassDeclaration(ClassDeclarationSyntax node)
	{
		_CurrentClassSymbol = _Model.GetDeclaredSymbol(node);

		if (_CurrentClassSymbol != null)
		{
			ImmutableArray<AttributeData> _attributeData = _CurrentClassSymbol.GetAttributes();
			ProcessAttributesForDecl<ClassDeclarationSyntax>(_attributeData, node, node.Identifier);
		}

		//Process class after storing symbol.
		base.VisitClassDeclaration(node);
	}
	public override void VisitMethodDeclaration(MethodDeclarationSyntax node)
	{
		base.VisitMethodDeclaration(node);

		IMethodSymbol? symbol = _Model.GetDeclaredSymbol(node);

		if (symbol != null)
		{
			ImmutableArray<AttributeData> _attributeData = symbol.GetAttributes();
			ProcessAttributesForDecl<TypeSyntax>(_attributeData, node.ReturnType, node.Identifier);
		}
	}

	public override void VisitFieldDeclaration(FieldDeclarationSyntax node)
	{
		base.VisitFieldDeclaration(node);

		//TODO?
		IFieldSymbol? symbol = _Model.GetDeclaredSymbol(node.Declaration.Variables[0]) as IFieldSymbol;

		if (symbol != null)
		{
			ImmutableArray<AttributeData> _attributeData = symbol.GetAttributes();
			ProcessAttributesForDecl<VariableDeclarationSyntax>(_attributeData, node.Declaration, node.Declaration.Variables[0].Identifier);
		}
	}

	public override void VisitPropertyDeclaration(PropertyDeclarationSyntax node)
	{
		base.VisitPropertyDeclaration(node);

		IPropertySymbol? symbol = _Model.GetDeclaredSymbol(node);

		if (symbol != null)
		{
			ImmutableArray<AttributeData> _attributeData = symbol.GetAttributes();
			ProcessAttributesForDecl<TypeSyntax>(_attributeData, node.Type, node.Identifier);
		}
	}

	public override void VisitMemberAccessExpression(MemberAccessExpressionSyntax node)
	{
		base.VisitMemberAccessExpression(node);

		if (_NoneWithTrailingDotRemoved)
		{
			SyntaxNode _node = node.Name;
			if (ReplaceNodes.ContainsKey(_node))
				_node = ReplaceNodes[_node];

			ReplaceNodes.Add(node, _node);
			_NoneWithTrailingDotRemoved = false;
		}

		if (node.Expression is IdentifierNameSyntax syntax)
		{
			if (TryReplaceIdentifierWithThis(syntax))
				return;
		}
	}
	public override void VisitEqualsValueClause(EqualsValueClauseSyntax node)
	{
		base.VisitEqualsValueClause(node);

		if (node.Value is IdentifierNameSyntax syntax)
		{
			if (TryReplaceIdentifierWithThis(syntax))
				return;
		}
	}
	public override void VisitConditionalExpression(ConditionalExpressionSyntax node)
	{
		if (node.WhenTrue is IdentifierNameSyntax syntax)
		{
			TryReplaceIdentifierWithThis(syntax);
		}
		if (node.WhenFalse is IdentifierNameSyntax syntax1)
		{
			TryReplaceIdentifierWithThis(syntax1);
		}
		base.VisitConditionalExpression(node);
	}
	public override void VisitConditionalAccessExpression(ConditionalAccessExpressionSyntax node)
	{
		if (node.Expression is IdentifierNameSyntax syntax)
			TryReplaceIdentifierWithThis(syntax);
			
		base.VisitConditionalAccessExpression(node);
	}
	public override void VisitSwitchStatement(SwitchStatementSyntax node)
	{
		base.VisitSwitchStatement(node);

		if (node.Expression is IdentifierNameSyntax syntax)
		{
			if (TryReplaceIdentifierWithThis(syntax))
				return;
		}
	}
	public override void VisitPostfixUnaryExpression(PostfixUnaryExpressionSyntax node)
	{
		if (node.Operand is IdentifierNameSyntax syntax)
		{
			TryReplaceIdentifierWithThis(syntax);
		}
		base.VisitPostfixUnaryExpression(node);
	}
	public override void VisitElementAccessExpression(ElementAccessExpressionSyntax node)
	{
		base.VisitElementAccessExpression(node);

		if (node.Expression is IdentifierNameSyntax syntax)
		{
			if (TryReplaceIdentifierWithThis(syntax))
				return;
		}
	}
	public override void VisitInterpolation(InterpolationSyntax node)
	{
		if (node.Expression is IdentifierNameSyntax syntax)
		{
			if (TryReplaceIdentifierWithThis(syntax))
				return;
		}
		base.VisitInterpolation(node);
	}
	public override void VisitArgument(ArgumentSyntax node)
	{
		if (node.Expression is IdentifierNameSyntax syntax)
		{
			if (TryReplaceIdentifierWithThis(syntax))
				return;
		}
		base.VisitArgument(node);
	}
	public override void VisitInvocationExpression(InvocationExpressionSyntax node)
	{
		//With an early return, we won't process the nameof expression.
		if (_Options.DisableNameOfProcessing)
		{
			if (node.Expression is IdentifierNameSyntax identifier)
			{
				if (identifier.Identifier.Text == "nameof")
				{
					return;
				}
			}
		}

		base.VisitInvocationExpression(node);

		if (node.Expression is IdentifierNameSyntax ||
			node.Expression is GenericNameSyntax)
		{
			ISymbol? symbol = TryGetISymbol(node.Expression);

			if (symbol != null)
			{
				if (TryReplaceIdentifierWithThis((SimpleNameSyntax)node.Expression))
					return;

				ImmutableArray<AttributeData> _attributeData = symbol.GetAttributes();
				for (int i = 0; i < _attributeData.Length; i++)
				{
					if (_attributeData[i].AttributeClass != null)
					{
						if (_attributeData[i].AttributeClass!.Name == nameof(BinaryAttribute))
						{
							IdentifierNameSyntax _identifier = SyntaxFactory.IdentifierName(_attributeData[i].ConstructorArguments[0].Value.ToString())
							.WithAdditionalAnnotations(PredefinedAnnotations.BinaryAttribute)
							.WithLeadingTrivia(node.Expression.GetLeadingTrivia())
							.WithTrailingTrivia(node.Expression.GetTrailingTrivia());

							if (ReplaceNodes.ContainsKey(node.Expression))
								ReplaceNodes[node.Expression] = _identifier;
							else
								ReplaceNodes.Add(node.Expression, _identifier);

							return;
						}
						if (_attributeData[i].AttributeClass!.Name == nameof(UnaryAttribute))
						{
							IdentifierNameSyntax _identifier = SyntaxFactory.IdentifierName(_attributeData[i].ConstructorArguments[0].Value.ToString())
							.WithAdditionalAnnotations(PredefinedAnnotations.UnaryAttribute)
							.WithLeadingTrivia(node.Expression.GetLeadingTrivia())
							.WithTrailingTrivia(node.Expression.GetTrailingTrivia());

							if (ReplaceNodes.ContainsKey(node.Expression))
								ReplaceNodes[node.Expression] = _identifier;
							else
								ReplaceNodes.Add(node.Expression, _identifier);

							return;
						}
						if (_attributeData[i].AttributeClass!.Name == nameof(GenericUnaryAttribute))
						{
							TypeSyntax _arg = ((GenericNameSyntax)node.Expression).TypeArgumentList.Arguments[0];

							//Check if the generic is contained in ReplaceNodes.
							//If yes, then use the replaced node.
							//The same applies to GenericBinaryAttribute.
							if (ReplaceNodes.ContainsKey(_arg))
								_arg = (TypeSyntax)ReplaceNodes[_arg];

							//Replace GenericName with IdentifierName from an attribute.
							IdentifierNameSyntax _identifier = SyntaxFactory.IdentifierName(SyntaxFactory.Identifier(_attributeData[i].ConstructorArguments[0].Value.ToString()))
							.WithAdditionalAnnotations(PredefinedAnnotations.UnaryAttribute)
							.WithLeadingTrivia(node.Expression.GetLeadingTrivia())
							.WithTrailingTrivia(node.Expression.GetTrailingTrivia());

							if (ReplaceNodes.ContainsKey(node.Expression))
								ReplaceNodes[node.Expression] = _identifier;
							else
								ReplaceNodes.Add(node.Expression, _identifier);

							ReplaceNodes.Add(node.ArgumentList, node.ArgumentList
							.AddArguments(SyntaxFactory.Argument(SyntaxFactory.IdentifierName(_arg.ToString()))));

							return;
						}
						if (_attributeData[i].AttributeClass!.Name == nameof(GenericBinaryAttribute))
						{
							TypeSyntax _arg = ((GenericNameSyntax)node.Expression).TypeArgumentList.Arguments[0];

							if (ReplaceNodes.ContainsKey(_arg))
								_arg = (TypeSyntax)ReplaceNodes[_arg];

							IdentifierNameSyntax _identifier = SyntaxFactory.IdentifierName(_attributeData[i].ConstructorArguments[0].Value.ToString())
							.WithAdditionalAnnotations(PredefinedAnnotations.BinaryAttribute)
							.WithLeadingTrivia(node.Expression.GetLeadingTrivia())
							.WithTrailingTrivia(node.Expression.GetTrailingTrivia());

							if (ReplaceNodes.ContainsKey(node.Expression))
								ReplaceNodes[node.Expression] = _identifier;
							else
								ReplaceNodes.Add(node.Expression, _identifier);

							ReplaceNodes.Add(node.ArgumentList, node.ArgumentList
							.AddArguments(SyntaxFactory.Argument(SyntaxFactory.IdentifierName(_arg.ToString())))
							.NormalizeWhitespace());

							return;
						}
					}
				}
			}
		}

		if (node.Expression is MemberAccessExpressionSyntax member)
		{
			ISymbol? symbol = TryGetISymbol(member);

			if (symbol != null)
			{
				ImmutableArray<AttributeData> _attributeData = symbol.GetAttributes();
				for (int i = 0; i < _attributeData.Length; i++)
				{
					if (_attributeData[i].AttributeClass != null)
					{
						if (_attributeData[i].AttributeClass!.Name == nameof(GenericAsArgumentAttribute))
						{
							TypeSyntax _arg = ((GenericNameSyntax)member.Name).TypeArgumentList.Arguments[0];

							if (ReplaceNodes.ContainsKey(_arg))
								_arg = (TypeSyntax)ReplaceNodes[_arg];

							ReplaceNodes.Add(node.ArgumentList, node.ArgumentList
							.AddArguments(SyntaxFactory.Argument(SyntaxFactory.IdentifierName(_arg.ToString())))
							.NormalizeWhitespace());

							return;
						}
					}
				}
			}
		}
	}
	public override void VisitBinaryExpression(BinaryExpressionSyntax node)
	{
		if (node.Left is IdentifierNameSyntax syntax)
		{
			TryReplaceIdentifierWithThis(syntax);
		}
		if (node.Right is IdentifierNameSyntax syntax1)
		{
			TryReplaceIdentifierWithThis(syntax1);
		}

		base.VisitBinaryExpression(node);

		//Transfer to WithoutSemanticRewriter?
		//This may conflict with already replaced nodes...
		IMethodSymbol? symbol = TryGetISymbol(node) as IMethodSymbol;
		if (symbol != null && symbol.MethodKind == MethodKind.UserDefinedOperator)
		{
			string _typeName = symbol.ContainingType.Name;
			string _methodName = "Operator";
			
			switch (node.OperatorToken.Kind())
			{
				case SyntaxKind.PlusToken:
					_methodName += "Plus";
					break;
				case SyntaxKind.MinusToken:
					_methodName += "Minus";
					break;
				case SyntaxKind.AsteriskToken:
					_methodName += "Asterisk";
					break;
				case SyntaxKind.SlashToken:
					_methodName += "Slash";
					break;
			}
			
			List<ArgumentSyntax> _args = new();
			_args.Add(SyntaxFactory.Argument(node.Left.WithoutTrailingTrivia()));
			_args.Add(SyntaxFactory.Argument(node.Right.WithLeadingTrivia(node.OperatorToken.TrailingTrivia)));

			InvocationExpressionSyntax _invocation = SyntaxFactory.InvocationExpression(
				SyntaxFactory.MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, SyntaxFactory.IdentifierName(_typeName), SyntaxFactory.IdentifierName(_methodName)),
				SyntaxFactory.ArgumentList().AddArguments(_args.ToArray()));
			
			ReplaceNodes.Add(node, _invocation);
		}
	
	}
	public override void VisitAssignmentExpression(AssignmentExpressionSyntax node)
	{
		if (node.Left is IdentifierNameSyntax syntax)
		{
			TryReplaceIdentifierWithThis(syntax);
		}
		if (node.Right is IdentifierNameSyntax syntax1)
		{
			TryReplaceIdentifierWithThis(syntax1);
		}
		base.VisitAssignmentExpression(node);
	}
	public override void VisitReturnStatement(ReturnStatementSyntax node)
	{
		if (node.Expression is IdentifierNameSyntax syntax)
		{
			TryReplaceIdentifierWithThis(syntax);
		}
		base.VisitReturnStatement(node);
	}
	public override void VisitPrefixUnaryExpression(PrefixUnaryExpressionSyntax node)
	{
		if (node.Operand is IdentifierNameSyntax syntax)
		{
			TryReplaceIdentifierWithThis(syntax);
		}
		base.VisitPrefixUnaryExpression(node);
	}
	public override void VisitIfStatement(IfStatementSyntax node)
	{
		if (node.Condition is IdentifierNameSyntax syntax)
		{
			TryReplaceIdentifierWithThis(syntax);
		}
		base.VisitIfStatement(node);
	}
	public override void VisitCastExpression(CastExpressionSyntax node)
	{
		if (node.Expression is IdentifierNameSyntax syntax)
		{
			TryReplaceIdentifierWithThis(syntax);
		}
		base.VisitCastExpression(node);
	}
	public override void VisitObjectCreationExpression(ObjectCreationExpressionSyntax node)
	{
		base.VisitObjectCreationExpression(node);

		ISymbol? symbol = TryGetISymbol(node.Type);

		if (symbol != null)
		{
			ImmutableArray<AttributeData> _attributeData = symbol.GetAttributes();
			for (int i = 0; i < _attributeData.Length; i++)
			{
				if (_attributeData[i].AttributeClass != null)
				{
					if (_attributeData[i].AttributeClass!.Name == nameof(ToObjectAttribute))
					{
						ReplaceNodes.Add(node.Type, node.Type.WithAdditionalAnnotations(PredefinedAnnotations.ToObjectAttribute));
						break;
					}
				}
			}
		}
	}
	public override void VisitImplicitObjectCreationExpression(ImplicitObjectCreationExpressionSyntax node)
	{
		base.VisitImplicitObjectCreationExpression(node);

		ISymbol? symbol = TryGetISymbol(node);

		if (symbol != null)
		{
			ArgumentListSyntax _args = node.ArgumentList;
			InitializerExpressionSyntax? _initializer = node.Initializer;

			if (ReplaceNodes.ContainsKey(_args))
				_args = (ArgumentListSyntax)ReplaceNodes[_args];
			if (_initializer != null && ReplaceNodes.ContainsKey(_initializer))
				_initializer = (InitializerExpressionSyntax)ReplaceNodes[_initializer];


			SimpleNameSyntax _type = SyntaxFactory.IdentifierName(symbol.ContainingType.Name).WithLeadingTrivia(SyntaxFactory.Whitespace(" "));
			//Check if type needs to be replaced
			VisitSimpleName(_type, symbol);
			//if yes, use replaced node!			
			if (ReplaceNodes.ContainsKey(_type))
				_type = (SimpleNameSyntax)ReplaceNodes[_type];

			ReplaceNodes.Add(node, SyntaxFactory.ObjectCreationExpression(node.NewKeyword,
			_type,
			_args,
			_initializer));
		}
	}
	public override void VisitIdentifierName(IdentifierNameSyntax node)
	{
		ISymbol? symbol = TryGetISymbol(node);

		if (_Options.EnableModules >= 2)
		{
			if (symbol != null)
				AddImportModule(symbol);
		}

		VisitSimpleName(node, symbol);
	}
	public override void VisitGenericName(GenericNameSyntax node)
	{
		base.VisitGenericName(node);
		VisitSimpleName(node, TryGetISymbol(node));
	}
	public override void VisitPredefinedType(PredefinedTypeSyntax node)
	{
		BuiltInTypesGenerics(node, TryGetISymbol(node));
	}

	private void AddImportModule(ISymbol symbol)
	{
		if (symbol.Kind == SymbolKind.NamedType &&
		symbol.DeclaredAccessibility == Accessibility.Public)
		{
			//Return it if it is not in the source files.
			if (symbol.Locations[0].IsInMetadata)
				return;

			if (symbol.Locations[0].SourceTree != null)
			{
				string _filename = symbol.Locations[0].SourceTree!.FilePath;

				if (_filename != _CurrentClassSymbol.Locations[0].SourceTree.FilePath)
				{
					//If the symbol location is empty, 
					//return, the import requires a file path/filename.
					//Warning printed in "ExportClassesWalker.VisitClassDeclaration"
					if (_filename == string.Empty)
						return;

					if (_ExportedClasses.TryGetValue(_filename, out List<string>? _classes))
					{
						if (_classes.Contains(symbol.Name))
						{
							if (ImportClasses.ContainsKey(_filename))
							{
								if (!ImportClasses[_filename].Contains(symbol.Name))
									ImportClasses[_filename].Add(symbol.Name);
							}
							else
								ImportClasses.Add(_filename, new() { symbol.Name });
						}
					}
				}
			}
		}

	}
	private bool TryReplaceIdentifierWithThis(SimpleNameSyntax identifier)
	{
		ISymbol? symbol = TryGetISymbol(identifier);

		if (symbol != null && !symbol.IsStatic)
		{
			if (((symbol.Kind == SymbolKind.Method &&
				((IMethodSymbol)symbol).MethodKind == MethodKind.Ordinary)) ||
				symbol.Kind == SymbolKind.Property ||
				symbol.Kind == SymbolKind.Field)
			{
				//Check for the Ignore attribute before continuing.
				ImmutableArray<AttributeData> _attributeData = symbol.GetAttributes();
				for (int i = 0; i < _attributeData.Length; i++)
				{
					if (_attributeData[i].AttributeClass != null)
					{
						if (_attributeData[i].AttributeClass!.Name == nameof(IgnoreAttribute))
						{
							return false;
						}
					}

				}

				ITypeSymbol? _base = _CurrentClassSymbol;

				while (_base != null)
				{
					ImmutableArray<ISymbol> _members = _base.GetMembers();

					for (int i = 0; i < _members.Length; i++)
					{
						if (_members[i].Name == identifier.Identifier.Text)
						{
							//Check if an identifier exists before creating a member.
							SimpleNameSyntax _temp = identifier;
							if (ReplaceNodes.ContainsKey(identifier))
								_temp = (SimpleNameSyntax)ReplaceNodes[identifier];

							MemberAccessExpressionSyntax _member = SyntaxFactory.MemberAccessExpression(
								SyntaxKind.SimpleMemberAccessExpression,
								SyntaxFactory.ThisExpression(), _temp.WithoutTrivia())
								.WithLeadingTrivia(_temp.GetLeadingTrivia())
								.WithTrailingTrivia(_temp.GetTrailingTrivia());

							if (ReplaceNodes.ContainsKey(identifier))
								ReplaceNodes[identifier] = _member;
							else
								ReplaceNodes.Add(identifier, _member);

							return true;
						}
					}
					_base = _base.BaseType;
				}

			}
		}

		return false;
	}
	private void VisitSimpleName(SimpleNameSyntax identifier, ISymbol? symbol)
	{
		ISymbol? oldSymbol = symbol;

		if (symbol != null)
		{
		CheckParentAttributes:

			ImmutableArray<AttributeData> _attributeData = symbol.GetAttributes();
			for (int i = 0; i < _attributeData.Length; i++)
			{
				if (_attributeData[i].AttributeClass != null)
				{
					if (_attributeData[i].AttributeClass!.Name == nameof(ValueAttribute))
					{
						string _v = _attributeData[i].ConstructorArguments[0].Value.ToString();

						ReplaceNodes.Add(identifier, SyntaxFactory.IdentifierName(_v).WithLeadingTrivia(identifier.Identifier.LeadingTrivia).WithTrailingTrivia(identifier.Identifier.TrailingTrivia));
						return;
					}

					if (_attributeData[i].AttributeClass!.Name == nameof(ToAttribute))
					{
						ToAttribute _toAttr = new(_attributeData[i].ConstructorArguments[0].Value.ToString());

						if (_toAttr.To == ToAttribute.NoneWithLeadingDotRemoved)
						{
							SyntaxNode? _mae = identifier.Parent;
							if (_mae == null)
							{
								Log.ErrorLine($"Parent of {identifier} is null");
								return;
							}
							if (_mae is not MemberAccessExpressionSyntax)
							{
								Log.ErrorLine($"Parent of {identifier} is {_mae.GetType()}. Should be MemberAccessExpressionSyntax");
								return;
							}

							//Check if node is in ReplaceNodes.
							//If yes, then use replaced node.
							SyntaxNode _node = ((MemberAccessExpressionSyntax)_mae).Expression;
							if (ReplaceNodes.ContainsKey(_node))
								_node = ReplaceNodes[_node];

							ReplaceNodes.Add(identifier.Parent, _node);
							return;
						}

						if (_toAttr.To == ToAttribute.NoneWithTrailingDotRemoved)
						{
							SyntaxNode? _mae = identifier.Parent;
							if (_mae == null)
							{
								Log.ErrorLine($"Parent of {identifier} is null");
								return;
							}
							if (_mae is not MemberAccessExpressionSyntax)
							{
								Log.ErrorLine($"Parent of {identifier} is {_mae.GetType()}. Should be MemberAccessExpressionSyntax");
								return;
							}

							//Delay adding to ReplaceNodes until the full MemberAccessExpressionSyntax is processed.
							_NoneWithTrailingDotRemoved = true;
							return;
						}

						ReplaceNodes.Add(identifier, SyntaxFactory.IdentifierName(_toAttr.Convert(identifier.Identifier.Text)).WithLeadingTrivia(identifier.Identifier.LeadingTrivia).WithTrailingTrivia(identifier.Identifier.TrailingTrivia));
						return;
					}
				}
			}
			if (symbol.ContainingType != null)
			{
				symbol = symbol.ContainingType;
				goto CheckParentAttributes;
			}
		}

		symbol = oldSymbol;

		if (_Options.CustomCSNamesToJS.TryGetValue(identifier.Identifier.Text, out string? _value))
		{
			ReplaceNodes.Add(identifier, SyntaxFactory.IdentifierName(_value).WithLeadingTrivia(identifier.GetLeadingTrivia()).WithTrailingTrivia(identifier.GetTrailingTrivia()));
			return;
		}
		
		BuiltInTypesGenerics(identifier, symbol);
	}

	private void BuiltInTypesGenerics(TypeSyntax node, ISymbol? symbol)
	{
		//We need a symbol, if it is null, return.
		if (symbol == null)
			return;

		//If symbol locations are zero, return. Treat as symbol null.
		//Also, if symbol in a source return, it is not a built-in type.
		if (symbol.Locations.Length == 0 || symbol.Locations[0].IsInSource)
			return;

		//If symbol is a namespace, return.
		//We do not translate namespaces as they are completely ignored later in the WithoutSemanticRewriter.
		if (symbol.Kind == SymbolKind.Namespace)
			return;

		//If the assembly name does not start with "System", it is unlikely to be built-in, return.
		if (symbol.ContainingAssembly != null && (symbol.ContainingAssembly.Name.StartsWith("System") == false))
			return;

		//If the node is a var, keep it(return) for extra safety, most likely, it will be replaced later in the WithoutSemanticRewriter.
		if (node.IsVar)
			return;

		//If the parent is an attribute, return, the attributelist is ignored later in the WithoutSemanticRewriter.
		if (node.Parent != null && node.Parent is AttributeSyntax)
			return; 
		
		ISymbol typeSymbol = symbol;

		if (typeSymbol.Kind != SymbolKind.NamedType)
		{
			typeSymbol = symbol.ContainingSymbol;
			if (typeSymbol == null)
			{
				Log.WarningLine($"node: \"{node}\", symbol: \"{symbol}\", typeSymbol is null. USE \"CustomCSNamesToJS\"!");
				return;
			}

			if (typeSymbol.Kind != SymbolKind.NamedType)
			{
				Log.WarningLine($"node: \"{node}\", symbol: \"{symbol}\", symbol kind: \"{symbol.Kind}\", typeSymbol kind: \"{typeSymbol.Kind}\". USE \"CustomCSNamesToJS\"!");
				return;
			}
		}
		string typeName = typeSymbol.Name;

		if (!_ProcessBuiltIns.BuiltIns.ContainsKey(typeName))
		{
			Log.WarningLine($"typeName: \"{typeName}\", typeSymbol: \"{typeSymbol}\" Is not supported! USE \"CustomCSNamesToJS\"");
			return;
		}
		else
		{
			//return early if the type name is the same as a symbol.
			if (typeName == symbol.Name)
			{
				ReplaceNodes.Add(node, node.WithAdditionalAnnotations(new SyntaxAnnotation(PredefinedAnnotations.GlobalBuiltIn_Kind, typeName)));
				return;
			}

			if (!_ProcessBuiltIns.BuiltIns.ContainsKey(typeName + symbol.Name))
			{
				Log.WarningLine($"node: \"{node}\", typeName: \"{typeName}\", typeSymbol: \"{typeSymbol}\", symbol: \"{symbol}\", symbolName: \"{symbol.Name}\", Is not supported! USE \"CustomCSNamesToJS\"");
				return;
			}
			else
			{
				ReplaceNodes.Add(node, node.WithAdditionalAnnotations(new SyntaxAnnotation(PredefinedAnnotations.GlobalBuiltIn_Kind, typeName + symbol.Name)));
				return;
			}
		}
	}
	private ISymbol? TryGetISymbol(SyntaxNode node)
	{
		ISymbol? symbol = null;

		SymbolInfo? symbolInfo = _Model.GetSymbolInfo(node);

		if (symbolInfo == null)
			return symbol;

		if (symbolInfo?.CandidateSymbols.Length >= 1)
			symbol = symbolInfo?.CandidateSymbols[0];
		else
			symbol = symbolInfo?.Symbol;

		return symbol;
	}

	//Only Ignore/Import/Value. The rest is not needed, I think...
	private void ProcessAttributesForDecl<T>(ImmutableArray<AttributeData> attributes, T nodeToReplace, SyntaxToken identifier) where T : SyntaxNode
	{
		for (int i = 0; i < attributes.Length; i++)
		{
			if (attributes[i].AttributeClass != null)
			{
				if (attributes[i].AttributeClass!.Name == nameof(IgnoreAttribute))
				{
					if (ReplaceNodes.ContainsKey(nodeToReplace))
					{
						T _node = (T)ReplaceNodes[nodeToReplace];
						
						ReplaceNodes[nodeToReplace] = _node.WithAdditionalAnnotations(PredefinedAnnotations.IgnoreAttribute);
						continue;
					}
					
					ReplaceNodes.Add(nodeToReplace, nodeToReplace.WithAdditionalAnnotations(PredefinedAnnotations.IgnoreAttribute));
					continue;
				}
				if (attributes[i].AttributeClass!.Name == nameof(ImportAttribute))
				{
					string _importWhat = attributes[i].ConstructorArguments[0].Value.ToString();
					string _importFrom = attributes[i].ConstructorArguments[1].Value.ToString();

					if (ImportFromAttribute.ContainsKey(_importFrom))
					{
						if (!ImportFromAttribute[_importFrom].Contains(_importWhat))
							ImportFromAttribute[_importFrom].Add(_importWhat);
					}
					else
						ImportFromAttribute.Add(_importFrom, new() { _importWhat });
					continue;
				}
				if (attributes[i].AttributeClass!.Name == nameof(ValueAttribute))
				{
					string? _v = attributes[i].ConstructorArguments[0].Value.ToString();

					ReplaceTokens.Add(identifier, SyntaxFactory.Identifier(_v).WithLeadingTrivia(identifier.LeadingTrivia).WithTrailingTrivia(identifier.TrailingTrivia));
					continue;
				}
			}
		}
	}
}
