using System;
using Antlr4.Runtime;
using DotJEM.StructureQL.Generated.Parser;
using DotJEM.StructureQL.Parser;
using DotJEM.StructureQL.Rules;

namespace DotJEM.StructureQL
{
    public interface IStructureQL
    {
        IStructureQuery Parse(string selector);
    }

    public class StructureQL : IStructureQL
    {
        public IStructureQuery Parse(string selector)
        {
            if (selector == null) throw new ArgumentNullException(nameof(selector));

            ICharStream inputStream = new AntlrInputStream(selector);
            StructureQLLexer lexer = new StructureQLLexer(inputStream);
            CommonTokenStream tokenStream = new CommonTokenStream(lexer);
            StructureQLParser parser = new StructureQLParser(tokenStream);

            CommonParserErrorListener errorCollector = new CommonParserErrorListener();
            lexer.RemoveErrorListeners();
            lexer.AddErrorListener(errorCollector);

            parser.RemoveErrorListeners();
            parser.AddErrorListener(errorCollector);

            tokenStream.Fill();
            var tree = parser.query();
            if (!errorCollector.IsValid)
                throw new StructureQLSyntaxException(errorCollector.ErrorLine, errorCollector.ErrorLocation,
                    errorCollector.OffendingToken, errorCollector.ErrorMessage);

            return tree.Accept(new StructureQlVisitor());
        }
    }
}