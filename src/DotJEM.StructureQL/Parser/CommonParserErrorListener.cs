using System.IO;
using Antlr4.Runtime;
using Antlr4.Runtime.Misc;
using DotJEM.StructureQL.Generated.Parser;

namespace DotJEM.StructureQL.Parser;

public class CommonParserErrorListener : BaseErrorListener, IAntlrErrorListener<int>
{
    public bool IsValid { get; private set; } = true;
    public int ErrorLocation { get; private set; } = -1;
    public int ErrorLine { get; private set; } = -1;
    public string OffendingToken { get; private set; }
    public string ErrorMessage { get; private set; }

    private void RecordError(int line, int column, string token, string message)
    {
        if (!IsValid && (line > ErrorLine || (line == ErrorLine && column >= ErrorLocation)))
            return;

        IsValid = false;
        ErrorLine = line;
        ErrorLocation = column;
        OffendingToken = token;
        ErrorMessage = message;
    }

    public override void SyntaxError(TextWriter output, IRecognizer recognizer, IToken offendingSymbol, int line, int charPositionInLine, string msg, RecognitionException e)
    {
        if (recognizer is StructureQLParser parser && parser.Context is StructureQLParser.PartContext)
            msg = "expected a projection (*, **, an object, or an array); " + msg;
        RecordError(line, charPositionInLine, offendingSymbol?.Text ?? "<unknown>", msg);
    }

    public void SyntaxError(TextWriter output, IRecognizer recognizer, int offendingSymbol, int line, int charPositionInLine, string msg, RecognitionException e)
    {
        var lexer = (Lexer)recognizer;
        int start = lexer.TokenStartCharIndex;
        string token = ((ICharStream)lexer.InputStream).GetText(Interval.Of(start, start));
        RecordError(line, charPositionInLine, token, "unexpected character; expected a valid token");
    }
}