using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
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
        var output = testee.Parse(sampleJson, "testSubtype");
        Assert.Empty(output);
    }

    [Fact]
    public void Poe2DbAffixParser_ShouldReturnEmptyOnEmptyInput()
    {
        var testee = new Poe2DbAffixParser();

        #region TestJson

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

        #endregion

        var output = testee.Parse(sampleJson, "testSubtype");
        Assert.Empty(output);
    }

    [Fact]
    public void Poe2DbAffixParser_ShouldReturnEmptyOnBadInput()
    {
        var testee = new Poe2DbAffixParser();

        #region TestJson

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

        #endregion

        var output = testee.Parse(sampleJson, "testSubtype");
        Assert.Empty(output);
    }

    [Fact]
    public void Poe2DbAffixParser_ShouldOnlyParsePrefixesAndSuffixes()
    {
        var testee = new Poe2DbAffixParser();

        #region TestJson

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

        #endregion

        var output = testee.Parse(sampleJson, "testSubtype");
        Assert.Empty(output);
    }

    [Fact]
    public void Poe2DbAffixParser_ShouldCorrectlyParseASingleValueCorrectly()
    {
        var testee = new Poe2DbAffixParser();

        #region TestJson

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

        #endregion

        const string expectedSubtypeName = "testSubtype";
        const string expectedAffixFamily = "ExpectedFamilyName";
        const string expectedTierName = "ExpectedName";
        const string expectedTierCode = "ExpectedCode";
        const int expectedTierLevel = 1;
        const int expectedTierNumber = 1;
        const int expectedWeight = 250;
        const string expectedDescription = "+(5&ndash;8) to Strength";
        var expectedKeyword = "expectedKeyword";
        var output = testee.Parse(sampleJson, expectedSubtypeName);
        Assert.Single(output);
        var testResult = output.First();

        Assert.Equal(expectedSubtypeName, testResult.AffixForType);
        Assert.Equal(expectedAffixFamily, testResult.Name);
        Assert.Single(testResult.Keywords);
        Assert.Equal(expectedKeyword, testResult.Keywords.First());
        Assert.Equal(AffixType.Suffix, testResult.Type);
        Assert.Single(testResult.Tiers);
        var testTierResult = testResult.Tiers.First();
        AssertTierCorrect(testTierResult, expectedTierCode, expectedTierName, expectedTierLevel, expectedWeight,
            expectedDescription, expectedTierNumber);
    }

    private static void AssertTierCorrect(AffixTier testTierResult, string expectedTierCode, string expectedTierName,
        int expectedTierLevel,
        int expectedWeight, string expectedDescription, int expectedTierNumber)
    {
        Assert.Equal(expectedTierCode, testTierResult.Code);
        Assert.Equal(expectedTierName, testTierResult.TierName);
        Assert.Equal(expectedTierLevel, testTierResult.Level);
        Assert.Equal(expectedWeight, testTierResult.Weight);
        Assert.Equal(expectedDescription, testTierResult.Description);
        Assert.Equal(expectedTierNumber, testTierResult.TierNumber);
    }

    [Fact]
    public void Poe2DbAffixParser_ShouldCorrectlyParseSeveralTiers()
    {
        var testee = new Poe2DbAffixParser();

        #region TestJson

        var sampleJson = """"
                         {
                         "normal": [
                            {
                                 "Name": "of the Brute",
                                 "Code": "Strength1",
                                 "Level": "1",
                                 "ModGenerationTypeID": "2",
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
                            },
                            {
                                 "Name": "of the Wrestler",
                                 "Code": "Strength2",
                                 "Level": "11",
                                 "ModGenerationTypeID": "2",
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

        #endregion

        const string expectedSubtypeName = "testSubtype";
        const string expectedAffixFamily = "Strength";
        const string expectedTier1Name = "of the Brute";
        const string expectedTier2Name = "of the Wrestler";
        const string expectedTier1Code = "Strength1";
        const string expectedTier2Code = "Strength2";
        const int expectedTier1Level = 1;
        const int expectedTier2Level = 11;
        const int expectedT1Weight = 250;
        const int expectedT2Weight = 250;
        const int expectedT1TierNumber = 2;
        const int expectedT2TierNumber = 1;
        const string expectedT1Description = "+(5–8) to Strength";
        const string expectedT2Description = "+(9–12) to Strength";
        var expectedKeyword = "attribute";
        var output = testee.Parse(sampleJson, expectedSubtypeName);
        Assert.Single(output);
        var testResult = output.First();
        Assert.Equal(expectedSubtypeName, testResult.AffixForType);
        Assert.Equal(expectedAffixFamily, testResult.Name);
        Assert.Single(testResult.Keywords);
        Assert.Equal(expectedKeyword, testResult.Keywords.First());
        Assert.Equal(AffixType.Suffix, testResult.Type);
        Assert.Equal(2, testResult.Tiers.Count);
        var testTier1Result = testResult.Tiers.First();
        AssertTierCorrect(testTier1Result, expectedTier1Code, expectedTier1Name, expectedTier1Level, expectedT1Weight,
            expectedT1Description, expectedT1TierNumber);
        var testTier2Result = testResult.Tiers.Last();
        AssertTierCorrect(testTier2Result, expectedTier2Code, expectedTier2Name, expectedTier2Level, expectedT2Weight,
            expectedT2Description, expectedT2TierNumber);
    }

    [Fact]
    public void Poe2DbAffixParser_ShouldCorrectlyCorrectlyParseBigInputs()
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "testPayload.json");
        var json = File.ReadAllText(path);
        Assert.NotNull(json);
        Assert.True(json.Length > 0);
        var testee = new Poe2DbAffixParser();
        var expectedSubtypeName = "testSubtype";
        var output = testee.Parse(json, expectedSubtypeName);

        #region DefineExpectedResults

        var expectedIntFamily = new AffixFamily
        ("testSubtype", "Intelligence", AffixType.Suffix, new List<string> { "attribute" }.ToArray(),
            new List<AffixTier>
            {
                new AffixTier("Intelligence1", "of the Pupil", 1, 750, "+(5–8) to Intelligence", 8),
                new AffixTier("Intelligence2", "of the Student", 11, 750, "+(9–12) to Intelligence", 7),
                new AffixTier("Intelligence3", "of the Prodigy", 22, 750, "+(13–16) to Intelligence", 6),
                new AffixTier("Intelligence4", "of the Augur", 33, 750, "+(17–20) to Intelligence", 5),
                new AffixTier("Intelligence5", "of the Philosopher", 44, 750, "+(21–24) to Intelligence", 4),
                new AffixTier("Intelligence6", "of the Sage", 55, 750, "+(25–27) to Intelligence", 3),
                new AffixTier("Intelligence7", "of the Savant", 66, 750, "+(28–30) to Intelligence", 2),
                new AffixTier("Intelligence8", "of the Virtuoso", 74, 750, "+(31–33) to Intelligence", 1)
            }.ToArray());
        var expectedStrFamily = new AffixFamily
        ("testSubtype", "Strength", AffixType.Suffix, new List<string>() { "attribute" }.ToArray(),
            new List<AffixTier>
            {
                new AffixTier("Strength1", "of the Brute", 1, 250, "+(5–8) to Strength", 8),
                new AffixTier("Strength2", "of the Wrestler", 11, 250, "+(9–12) to Strength", 7),
                new AffixTier("Strength3", "of the Bear", 22, 250, "+(13–16) to Strength", 6),
                new AffixTier("Strength4", "of the Lion", 33, 250, "+(17–20) to Strength", 5),
                new AffixTier("Strength5", "of the Gorilla", 44, 250, "+(21–24) to Strength", 4),
                new AffixTier("Strength6", "of the Goliath", 55, 250, "+(25–27) to Strength", 3),
                new AffixTier("Strength7", "of the Leviathan", 66, 250, "+(28–30) to Strength", 2),
                new AffixTier("Strength8", "of the Titan", 74, 250, "+(31–33) to Strength", 1)
            }.ToArray());

        #endregion
        output.Should().BeEquivalentTo([expectedStrFamily, expectedIntFamily]);
    }
}