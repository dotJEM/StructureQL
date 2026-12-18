using System;
using System.Collections.Generic;
using System.Linq;
using Antlr4.Runtime.Tree;
using DotJEM.StructureQL.Generated.Parser;
using DotJEM.StructureQL.Rules;

namespace DotJEM.StructureQL.Parser;

public class StructureQlVisitor : StructureQLBaseVisitor<IStructureQuery>
{
    public override IStructureQuery VisitQuery(StructureQLParser.QueryContext context)
    {
        IStructureQuery structureQuery = base.VisitQuery(context);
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
        int lower = context.lower != null ? ParseBound(context.lower, "lower") : 0;
        int upper = context.upper != null ? ParseBound(context.upper, "upper") : int.MaxValue;
        if (lower > upper)
            throw new ArgumentException($"Array range lower bound {lower} cannot be greater than upper bound {upper}.");

        IStructureQuery structureQuery = context.elementQuery.Accept(this);
        
        if (ShouldWrap(structureQuery))
            structureQuery = new ObjectStructureQuery(structureQuery);

        return new ArrayStructureQuery(lower, upper, structureQuery);
    }

    private static int ParseBound(StructureQLParser.NumberContext context, string bound)
    {
        string value = context.GetText();
        if (!int.TryParse(value, out int result))
            throw new ArgumentException($"Array range {bound} bound '{value}' must be between 0 and {int.MaxValue}.");
        return result;
    }

    private static bool ShouldWrap(IStructureQuery query) 
        => query is not ObjectStructureQuery && query is not ArrayStructureQuery;

    public override IStructureQuery VisitProperty(StructureQLParser.PropertyContext context)
    {
        string name = context.STRING().GetText();
        IStructureQuery structureQuery = base.VisitProperty(context);
        if (structureQuery is null)
            structureQuery = IncludeRule.SharedInstance;
        else if (ShouldWrap(structureQuery))
            structureQuery = new ObjectStructureQuery(structureQuery);

        return new PropertyStructureQuery(name, structureQuery);
    }

    public override IStructureQuery VisitRecursiveMatchAll(StructureQLParser.RecursiveMatchAllContext context) => RecursiveIncludeAllRule.SharedInstance;
    public override IStructureQuery VisitSimpleMatchAll(StructureQLParser.SimpleMatchAllContext context) => IncludeAllPrimitivesRule.SharedInstance;
    
    private IStructureQuery[] Visit(IList<IParseTree> items) => items
        .Select(Visit)
        .Where(ast => ast != null)
        .ToArray();
}