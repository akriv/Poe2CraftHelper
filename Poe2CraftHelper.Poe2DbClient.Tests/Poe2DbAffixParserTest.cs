using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Microsoft.Playwright;
using Moq;
using Poe2CraftHelper.Core.Affix;
using Poe2CraftHelper.Poe2DbClient;
using Xunit;

namespace Poe2CraftHelper.Poe2DbClient.Tests;

[TestSubject(typeof(Poe2DbAffixParser))]
public class Poe2DbAffixParserTest
{

    [Fact]
    public void Poe2DbAffixParser_ShouldReturnEmptyOnNotJson()
    {
        var testee = new Poe2DbAffixParser();
        var sampleJson = """"
                            Not JSON
                         """";
        var output = testee.Parse(sampleJson,"testSubtype");
        Assert.Empty(output);
    }

    [Fact]
    public void Poe2DbAffixParser_ShouldReturnEmptyOnEmptyInput()
    {
        var testee = new Poe2DbAffixParser();
        var sampleJson = """"
                         {
                             "baseitem": {
                             },
                             
                             "config": {
                             },
                             "gen": {
                                 "1": "Prefix",
                                 "2": "Suffix"
                             },
                             "opt": {
                                 "ModDomainsID": 1,
                                 "ids": [
                                     0,
                                     23,
                                     37
                                 ],
                                 "attr": [
                                 ],
                                 "ItemClassesCode": "Sceptre",
                                 "ItemClassesID": 32,
                                 "tags": null
                             },
                             "corrupted": [
                             ]
                         }
                         """";
        var output = testee.Parse(sampleJson,"testSubtype");
        Assert.Empty(output);
    }
    
    [Fact]
    public void Poe2DbAffixParser_ShouldReturnEmptyOnBadInput()
    {
        var testee = new Poe2DbAffixParser();
        var sampleJson = """"
                         {
                             "normal": [
                                {
                                    "captain": "It appears we have some bad input"
                                }
                             ],
                             "corrupted": [
                             ]
                         }
                         """";
        var output = testee.Parse(sampleJson,"testSubtype");
        Assert.Empty(output);
    }
    
    [Fact]
    public void Poe2DbAffixParser_ShouldOnlyParsePrefixesAndSuffixes()
    {
        var testee = new Poe2DbAffixParser();
        var sampleJson = """"
                         {
                             "normal": [
                                {
                                     "Name": "of the Brute",
                                     "Code": "Strength1",
                                     "Level": "1",
                                     "ModGenerationTypeID": "4",
                                     "ModFamilyList": [
                                         "Strength"
                                     ],
                                     "DropChance": "250",
                                     "str": "<span class='mod-value'>+(5&ndash;8)</span> to <a data-keyword=\"Strength\" href=\"Strength\" class=\"KeywordPopups\" data-hover=\"?s=Data%5CKeywordPopups%2FStrength\">Strength</a>",
                                     "fossil_no": [
                                         "attribute"
                                     ],
                                     "mod_no": [
                                         "<span class='badge bg-primary ' data-tag='attribute'>attribute</span>"
                                     ],
                                     "mod_fossil_item": [
                                     ],
                                     "CorrectGroup": "Strength"
                                }
                             ]
                         }
                         """";
        var output = testee.Parse(sampleJson,"testSubtype");
        Assert.Empty(output);
    }
    
    [Fact]
    public void Poe2DbAffixParser_ShouldCorrectlyParseASingleValueCorrectly()
    {
        var testee = new Poe2DbAffixParser();
        var sampleJson = """"
                         {
                             "normal": [
                                 {
                                     "Name": "ExpectedName",
                                     "Code": "ExpectedCode",
                                     "Level": "1",
                                     "ModGenerationTypeID": "2",
                                     "ModFamilyList": [
                                         "ExpectedFamilyName"
                                     ],
                                     "DropChance": "250",
                                     "str": "<span class='mod-value'>+(5&ndash;8)</span> to <a data-keyword=\"Strength\" href=\"Strength\" class=\"KeywordPopups\" data-hover=\"?s=Data%5CKeywordPopups%2FStrength\">Strength</a>",
                                     "fossil_no": [
                                         "attribute", "something else"
                                     ],
                                     "mod_no": [
                                         "<span class='badge bg-primary ' data-tag='expectedKeyword'>attribute</span>"
                                     ],
                                     "mod_fossil_item": [
                                     ],
                                     "CorrectGroup": "Strength"
                                 },
                                 {
                                     "Name": "of the Wrestler",
                                     "Code": "Strength2",
                                     "Level": "11",
                                     "ModGenerationTypeID": "5",
                                     "ModFamilyList": [
                                         "Strength"
                                     ],
                                     "DropChance": "250",
                                     "str": "<span class='mod-value'>+(9&ndash;12)</span> to <a data-keyword=\"Strength\" href=\"Strength\" class=\"KeywordPopups\" data-hover=\"?s=Data%5CKeywordPopups%2FStrength\">Strength</a>",
                                     "fossil_no": [
                                         "attribute"
                                     ],
                                     "mod_no": [
                                         "<span class='badge bg-primary ' data-tag='attribute'>attribute</span>"
                                     ],
                                     "mod_fossil_item": [
                                     ],
                                     "CorrectGroup": "Strength"
                                 }
                             ]
                         }
                         """";
        const string expectedSubtypeName = "testSubtype";
        const string expectedAffixFamily = "ExpectedFamilyName";
        var expectedKeyword = "expectedKeyword";
        var output = testee.Parse(sampleJson,expectedSubtypeName);
        Assert.Single(output);
        var testResult = output.First();
        Assert.Single(testResult.Tiers);
        Assert.Equal(expectedSubtypeName, testResult.AffixForType);
        Assert.Equal(expectedAffixFamily, testResult.Name);
        Assert.Single(testResult.Keywords);
        Assert.Equal(expectedKeyword, testResult.Keywords.First());
        Assert.Equal(AffixType.Suffix, testResult.Type);
        Assert.Single(testResult.Tiers);
    }
    
    [Fact]
    public void Poe2DbAffixParser_ShouldCorrectlyParseSeveralTiers()
    {

    }
    
    [Fact]
    public void Poe2DbAffixParser_ShouldCorrectlyCorrectlyParseBigInputs()
    {

    }
}