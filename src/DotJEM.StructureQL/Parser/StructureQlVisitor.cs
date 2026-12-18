using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Antlr4.Runtime.Tree;
using DotJEM.StructureQL.Generated.Parser;
using DotJEM.StructureQL.Rules;

namespace DotJEM.StructureQL.Parser;

public class StructureQlVisitor : StructureQLBaseVisitor<IStructureQuery>
{
    public override IStructureQuery VisitQuery(StructureQLParser.QueryContext context)
    {
        IStructureQuery structureQuery = context.match()?.Accept(this) ?? context.@object().Accept(this);
        if (structureQuery is not ObjectStructureQuery)
            structureQuery = new ObjectStructureQuery(structureQuery);
        return structureQuery;
    }

    public override IStructureQuery VisitObject(StructureQLParser.ObjectContext context)
    {
        return new ObjectStructureQuery(Visit(context.children));
    }

    public override IStructureQuery VisitArray(StructureQLParser.ArrayContext context)
    {
        int lower = context.lower != null ? int.Parse(context.lower.GetText()) : 0;
        int upper = context.upper != null ? int.Parse(context.upper.GetText()) : int.MaxValue;
        IStructureQuery structureQuery = context.elementQuery.Accept(this);
        
        if (ShouldWrap(structureQuery))
            structureQuery = new ObjectStructureQuery(structureQuery);

        return new ArrayStructureQuery(lower, upper, structureQuery);
    }

    private static bool ShouldWrap(IStructureQuery query) 
        => query is not ObjectStructureQuery && query is not ArrayStructureQuery;

    public override IStructureQuery VisitProperty(StructureQLParser.PropertyContext context)
    {
        string name = context.Start.Text;
        if (context.QUOTED_STRING() != null)
            name = DecodeQuotedName(name);
        IStructureQuery structureQuery = base.VisitProperty(context);
        if (structureQuery is null)
            structureQuery = IncludeRule.SharedInstance;
        else if (ShouldWrap(structureQuery))
            structureQuery = new ObjectStructureQuery(structureQuery);

        return new PropertyStructureQuery(name, structureQuery);
    }

    private static string DecodeQuotedName(string text)
    {
        StringBuilder result = new StringBuilder();
        for (int i = 1; i < text.Length - 1; i++)
        {
            char c = text[i];
            if (c != '\\')
            {
                result.Append(c);
                continue;
            }

            switch (text[++i])
            {
                case '"': result.Append('"'); break;
                case '\\': result.Append('\\'); break;
                case '/': result.Append('/'); break;
                case 'b': result.Append('\b'); break;
                case 'f': result.Append('\f'); break;
                case 'n': result.Append('\n'); break;
                case 'r': result.Append('\r'); break;
                case 't': result.Append('\t'); break;
                case 'u':
                    result.Append((char)int.Parse(text.Substring(i + 1, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                    i += 4;
                    break;
            }
        }
        return result.ToString();
    }

    public override IStructureQuery VisitRecursiveMatchAll(StructureQLParser.RecursiveMatchAllContext context) => RecursiveIncludeAllRule.SharedInstance;
    public override IStructureQuery VisitSimpleMatchAll(StructureQLParser.SimpleMatchAllContext context) => IncludeAllPrimitivesRule.SharedInstance;
    
    private IStructureQuery[] Visit(IList<IParseTree> items) => items
        .Select(Visit)
        .Where(ast => ast != null)
        .ToArray();
}