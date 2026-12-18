using NUnit.Framework;

namespace DotJEM.StructureQL.Test
{
    [TestFixture]
    public class SyntaxErrorTests
    {
        [TestCase("{id:}", 1, 4, "}", "projection")]
        [TestCase("{id:\n}", 2, 0, "}", "projection")]
        [TestCase("{id:", 1, 4, "<EOF>", "projection")]
        [TestCase("{id:.}", 1, 4, ".", "valid token")]
        [TestCase("{id:.,bad:.}", 1, 4, ".", "valid token")]
        [TestCase("{id:},bad:.", 1, 4, "}", "projection")]
        public void Parse_InvalidQuery_ReportsFirstSyntaxError(string query, int line, int column,
            string token, string explanation)
        {
            var error = Assert.Throws<StructureQLSyntaxException>(() => new StructureQL().Parse(query))!;

            Assert.That(error, Is.InstanceOf<ArgumentException>());
            Assert.That(error.Line, Is.EqualTo(line));
            Assert.That(error.Column, Is.EqualTo(column));
            Assert.That(error.OffendingToken, Is.EqualTo(token));
            Assert.That(error.Explanation, Does.Contain(explanation));
            Assert.That(error.Message, Does.Contain($"line {line}, column {column}"));
            Assert.That(error.Message, Does.Contain(token));
            Assert.That(error.Message, Does.Contain(explanation));
        }
    }
}
