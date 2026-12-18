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

        [TestCase("{123}", "OBJECT(123=INCLUDE())")]
        [TestCase("{123abc}", "OBJECT(123abc=INCLUDE())")]
        [TestCase("{123:[1..9]*}", "OBJECT(123=ARRAY(1,9,OBJECT(SIMPLE(*))))")]
        [TestCase("{\"first name\"}", "OBJECT(first name=INCLUDE())")]
        [TestCase("{\"config.version\":{name}}", "OBJECT(config.version=OBJECT(name=INCLUDE()))")]
        [TestCase("{\"quote\\\"and\\\\slash\"}", "OBJECT(quote\"and\\slash=INCLUDE())")]
        [TestCase("{\"\\u0061\\n\\t\\/\\b\\f\\r\"}", "OBJECT(a\n\t/\b\f\r=INCLUDE())")]
        [TestCase("{\"\"}", "OBJECT(=INCLUDE())")]
        public void Parse_PropertyNames_ReturnsDecodedName(string query, string expected)
        {
            Assert.That(new StructureQL().Parse(query).Explain(), Is.EqualTo(expected));
        }

        [TestCase("{first name}")]
        [TestCase("{config.version}")]
        [TestCase("{\"bad\\q\"}")]
        [TestCase("{\"bad\\u12x4\"}")]
        [TestCase("{\"unterminated}")]
        [TestCase("{\"line\nbreak\"}")]
        [TestCase("{name} trailing")]
        public void Parse_InvalidPropertyNames_Throws(string query)
        {
            Assert.That(() => new StructureQL().Parse(query), Throws.ArgumentException);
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