using DotJEM.StructureQL.Rules;
using NUnit.Framework;
// ReSharper disable InconsistentNaming

namespace DotJEM.StructureQL.Test
{
    [TestFixture]
    public class StructureQLTests
    {
        [TestCaseSource(nameof(Parse_QueryInput_ReturnsExpected_Sources))]
        public void Parse_QueryInput_ReturnsExpected(string query, string expected)
        {
            Assert.That(new StructureQL().Parse(query)!.Explain(),
                Is.EqualTo(expected));
        }

        [TestCase("{arr:[2147483648..]*}", "lower", "2147483648")]
        [TestCase("{arr:[..2147483648]*}", "upper", "2147483648")]
        [TestCase("{arr:[999999999999999999999999999999..]*}", "lower", "999999999999999999999999999999")]
        public void Parse_ArrayBoundOutsideSupportedRange_ThrowsArgumentException(string query, string bound, string value)
        {
            ArgumentException error = Assert.Throws<ArgumentException>(() => new StructureQL().Parse(query))!;
            Assert.That(error.Message, Does.Contain(bound).And.Contain(value).And.Contain("2147483647"));
        }

        [TestCase("{arr:[9..1]*}")]
        [TestCase("{arr:[2147483647..0]*}")]
        public void Parse_ReversedArrayRange_ThrowsArgumentException(string query)
        {
            ArgumentException error = Assert.Throws<ArgumentException>(() => new StructureQL().Parse(query))!;
            Assert.That(error.Message, Does.Contain("lower bound").And.Contain("upper bound"));
        }

        [TestCase("{arr:[1..2]*}", 1, 2)]
        [TestCase("{arr:[..2]*}", 0, 2)]
        [TestCase("{arr:[1..]*}", 1, int.MaxValue)]
        [TestCase("{arr:[..]*}", 0, int.MaxValue)]
        [TestCase("{arr:[2147483647..2147483647]*}", int.MaxValue, int.MaxValue)]
        public void Parse_ArrayRange_IncludesBothBounds(string query, int lower, int upper)
        {
            IStructureQuery array = new StructureQL().Parse(query).For("arr", false);
            Assert.That(array.IncludeIndex(lower), Is.True);
            Assert.That(array.IncludeIndex(upper), Is.True);
            if (lower > 0)
                Assert.That(array.IncludeIndex(lower - 1), Is.False);
            if (upper < int.MaxValue)
                Assert.That(array.IncludeIndex(upper + 1), Is.False);
        }

        static IEnumerable<string[]> Parse_QueryInput_ReturnsExpected_Sources {
            get
            {
                yield return Case(
                    "*",
                    "OBJECT(SIMPLE(*))");

                yield return Case(
                    "**", 
                    "OBJECT(RECURSIVE(*))");

                yield return Case(
                    "{ * }", "OBJECT(SIMPLE(*))");

                yield return Case(
                    "{ ** }", "OBJECT(RECURSIVE(*))");

                yield return Case(
                    "{name}",
                    "OBJECT(name=INCLUDE())");

                yield return Case(
                    "{ name }",
                    "OBJECT(name=INCLUDE())");

                yield return Case(
                    "{ name, age, val }",
                    "OBJECT(name=INCLUDE(),age=INCLUDE(),val=INCLUDE())");
                
                yield return Case(
                    "{ name, age, arr:[1..9]* }",
                    "OBJECT(name=INCLUDE(),age=INCLUDE(),arr=ARRAY(1,9,OBJECT(SIMPLE(*))))");
                
                yield return Case(
                    "{ name, age, arr:[..9]* }",
                    "OBJECT(name=INCLUDE(),age=INCLUDE(),arr=ARRAY(0,9,OBJECT(SIMPLE(*))))");
                
                yield return Case(
                    "{ name, age, arr:[1..]* }",
                    "OBJECT(name=INCLUDE(),age=INCLUDE(),arr=ARRAY(1,2147483647,OBJECT(SIMPLE(*))))");

                yield return Case(
                    "{ name, age, arr:[ 1 .. 9 ]* }", 
                    "OBJECT(name=INCLUDE(),age=INCLUDE(),arr=ARRAY(1,9,OBJECT(SIMPLE(*))))");

                yield return Case(
                    "{ name, age, arr:[100..900]** }", 
                    "OBJECT(name=INCLUDE(),age=INCLUDE(),arr=ARRAY(100,900,OBJECT(RECURSIVE(*))))");
                

                yield return Case(
                    "{ name, age, arr:[0..5]{ property } }", 
                    "OBJECT(name=INCLUDE(),age=INCLUDE(),arr=ARRAY(0,5,OBJECT(property=INCLUDE())))");

                string[] Case(string query, string expected) {
                    return new[] {query, expected};
                }
            }
        }

    }
}