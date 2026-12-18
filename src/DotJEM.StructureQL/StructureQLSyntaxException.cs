using System;

namespace DotJEM.StructureQL
{
    public class StructureQLSyntaxException : ArgumentException
    {
        public int Line { get; }
        public int Column { get; }
        public string OffendingToken { get; }
        public string Explanation { get; }

        public StructureQLSyntaxException(int line, int column, string offendingToken, string explanation)
            : base($"Syntax error at line {line}, column {column}, offending token '{offendingToken}': {explanation}")
        {
            Line = line;
            Column = column;
            OffendingToken = offendingToken;
            Explanation = explanation;
        }
    }
}
