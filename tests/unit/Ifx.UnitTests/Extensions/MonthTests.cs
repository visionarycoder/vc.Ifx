using vc.Ifx.Temporal;

namespace vc.Ifx.UnitTests.Extensions;

/// <summary>
/// Unit tests for the Month class to ensure 100% code coverage.
/// </summary>
[TestClass]
public class MonthTests
{
    #region Constructor Tests

    [TestMethod]
    public void Unknown_ShouldHaveZeroOrdinal()
    {
        // Arrange & Act
        var month = Months.Unknown;

        // Assert
        month.Name.Should().Be("Unknown");
        month.Ordinal.Should().Be(0);
        month.Index.Should().Be(-1);
        month.Abbrv.Should().Be("Unk");
        Months.Empty.Should().BeSameAs(month);
    }

    [TestMethod]
    [DataRow(0, "Unknown")]
    [DataRow(1, "January")]
    [DataRow(2, "February")]
    [DataRow(3, "March")]
    [DataRow(4, "April")]
    [DataRow(5, "May")]
    [DataRow(6, "June")]
    [DataRow(7, "July")]
    [DataRow(8, "August")]
    [DataRow(9, "September")]
    [DataRow(10, "October")]
    [DataRow(11, "November")]
    [DataRow(12, "December")]
    public void ConstructorWithValidOrdinal_ShouldCreateCorrectMonth(int ordinal, string expectedName)
    {
        // Arrange & Act
        var month = new Month(ordinal);

        // Assert
        month.Ordinal.Should().Be(ordinal);
        month.Name.Should().Be(expectedName);
        month.Index.Should().Be(ordinal - 1);
        month.Abbrv.Should().Be(expectedName[..3]);
    }

    [TestMethod]
    [DataRow(-1)]
    [DataRow(13)]
    [DataRow(100)]
    public void ConstructorWithInvalidOrdinal_ShouldThrowArgumentOutOfRangeException(int invalidOrdinal)
    {
        // Arrange & Act & Assert
        Func<Month> action = () => new Month(invalidOrdinal);
        action.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("ordinal")
            .WithMessage("Ordinal must be between 0 and 13*");
    }

    [TestMethod]
    [DataRow("Unknown", 0)]
    [DataRow("January", 1)]
    [DataRow("February", 2)]
    [DataRow("March", 3)]
    [DataRow("April", 4)]
    [DataRow("May", 5)]
    [DataRow("June", 6)]
    [DataRow("July", 7)]
    [DataRow("August", 8)]
    [DataRow("September", 9)]
    [DataRow("October", 10)]
    [DataRow("November", 11)]
    [DataRow("December", 12)]
    public void FromNameWithValidLongName_ShouldGetCorrectMonth(string name, int expectedOrdinal)
    {
        // Arrange & Act
        var month = Months.FromName(name);

        // Assert
        month.Name.Should().Be(name);
        month.Ordinal.Should().Be(expectedOrdinal);
        month.Index.Should().Be(expectedOrdinal - 1);
    }

    [TestMethod]
    [DataRow("Unk", "Unknown", 0)]
    [DataRow("Jan", "January", 1)]
    [DataRow("Feb", "February", 2)]
    [DataRow("Mar", "March", 3)]
    [DataRow("Apr", "April", 4)]
    [DataRow("May", "May", 5)] // May is same in short and long form
    [DataRow("Jun", "June", 6)]
    [DataRow("Jul", "July", 7)]
    [DataRow("Aug", "August", 8)]
    [DataRow("Sep", "September", 9)]
    [DataRow("Oct", "October", 10)]
    [DataRow("Nov", "November", 11)]
    [DataRow("Dec", "December", 12)]
    public void FromNameWithValidShortName_ShouldGetCorrectMonth(string shortName, string expectedLongName, int expectedOrdinal)
    {
        // Arrange & Act
        var month = Months.FromName(shortName);

        // Assert
        month.Name.Should().Be(expectedLongName);
        month.Ordinal.Should().Be(expectedOrdinal);
        month.Index.Should().Be(expectedOrdinal - 1);
    }

    [TestMethod]
    public void FromNameWithNullName_ShouldThrowArgumentNullException()
    {
        // Arrange & Act & Assert
        Func<Month> action = () => Months.FromName(null!);
        action.Should().Throw<ArgumentNullException>()
            .WithParameterName("name");
    }

    [TestMethod]
    [DataRow("InvalidMonth")]
    [DataRow("")]
    [DataRow("13th")]
    [DataRow("NotAMonth")]
    public void FromNameWithInvalidName_ShouldThrowArgumentOutOfRangeException(string invalidName)
    {
        // Arrange & Act & Assert
        Func<Month> action = () => Months.FromName(invalidName);
        action.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("name")
            .WithMessage($"Name is not a valid month name: {invalidName}*");
    }

    #endregion

    #region Property Tests

    [TestMethod]
    public void Name_ShouldReturnCorrectValue()
    {
        // Arrange
        var month = Months.January;

        // Act & Assert
        month.Name.Should().Be(Months.January.Name);
    }

    [TestMethod]
    public void Ordinal_ShouldReturnCorrectValue()
    {
        // Arrange
        var month = new Month(5);

        // Act & Assert
        month.Ordinal.Should().Be(5);
    }

    [TestMethod]
    public void Index_ShouldReturnOrdinalMinusOne()
    {
        // Arrange
        var month = new Month(5);

        // Act & Assert
        month.Index.Should().Be(4);
    }

    [TestMethod]
    public void Abbrv_ShouldReturnFirstThreeCharacters()
    {
        // Arrange
        var month = Months.January;

        // Act & Assert
        month.Abbrv.Should().Be("Jan");
    }

    [TestMethod]
    public void Abbrv_ForUnknown_ShouldReturnFirstThreeCharacters()
    {
        // Arrange
        var month = Months.Unknown;

        // Act & Assert
        month.Abbrv.Should().Be("Unk");
    }

    #endregion

    #region Method Tests

    [TestMethod]
    public void ToString_ShouldReturnName()
    {
        // Arrange
        var month = Months.March;

        // Act
        string result = month.ToString();

        // Assert
        result.Should().Be(Months.March.Name);
    }

    [TestMethod]
    public void ToString_ForUnknown_ShouldReturnUnknown()
    {
        // Arrange
        var month = Months.Unknown;

        // Act
        string result = month.ToString();

        // Assert
        result.Should().Be(Months.Unknown.Name);
    }

    #endregion

    #region Constant Tests

    [TestMethod]
    public void FullAndAbbreviatedNamesShareEachCalendarMonth()
    {
        Month[] full = [Months.January, Months.February, Months.March, Months.April, Months.May, Months.June, Months.July, Months.August, Months.September, Months.October, Months.November, Months.December];
        Month[] abbreviated = [Months.Jan, Months.Feb, Months.Mar, Months.Apr, Months.May, Months.Jun, Months.Jul, Months.Aug, Months.Sep, Months.Oct, Months.Nov, Months.Dec];

        for (int index = 0; index < full.Length; index++)
        {
            abbreviated[index].Should().BeSameAs(full[index]);
            full[index].Ordinal.Should().Be(index + 1);
            full[index].Abbreviation.Should().Be(full[index].Name[..3]);
            full[index].Abbrv.Should().Be(full[index].Abbreviation);
        }
    }

    [TestMethod]
    public void Constants_ShouldHaveCorrectValues()
    {
        // Assert - Test all month constants
        Months.Unknown.Name.Should().Be("Unknown");
        Months.January.Name.Should().Be("January");
        Months.February.Name.Should().Be("February");
        Months.March.Name.Should().Be("March");
        Months.April.Name.Should().Be("April");
        Months.May.Name.Should().Be("May");
        Months.June.Name.Should().Be("June");
        Months.July.Name.Should().Be("July");
        Months.August.Name.Should().Be("August");
        Months.September.Name.Should().Be("September");
        Months.October.Name.Should().Be("October");
        Months.November.Name.Should().Be("November");
        Months.December.Name.Should().Be("December");

        // Short month constants
        Months.Jan.Abbrv.Should().Be("Jan");
        Months.Feb.Abbrv.Should().Be("Feb");
        Months.Mar.Abbrv.Should().Be("Mar");
        Months.Apr.Abbrv.Should().Be("Apr");
        Months.Jun.Abbrv.Should().Be("Jun");
        Months.Jul.Abbrv.Should().Be("Jul");
        Months.Aug.Abbrv.Should().Be("Aug");
        Months.Sep.Abbrv.Should().Be("Sep");
        Months.Oct.Abbrv.Should().Be("Oct");
        Months.Nov.Abbrv.Should().Be("Nov");
        Months.Dec.Abbrv.Should().Be("Dec");
    }

    #endregion

    #region Edge Case Tests

    [TestMethod]
    public void Constructor_WithBoundaryValues_ShouldWorkCorrectly()
    {
        // Test first valid value
        var firstMonth = new Month(0);
        firstMonth.Name.Should().Be(Months.Unknown.Name);
        firstMonth.Ordinal.Should().Be(0);

        // Test last valid value
        var lastMonth = new Month(12);
        lastMonth.Name.Should().Be(Months.December.Name);
        lastMonth.Ordinal.Should().Be(12);
    }

    [TestMethod]
    public void FromName_WithCaseSensitiveNames_ShouldThrowForIncorrectCase()
    {
        // Arrange & Act & Assert
        Func<Month> action = () => Months.FromName("january"); // lowercase
        action.Should().Throw<ArgumentOutOfRangeException>();

        Func<Month> action2 = () => Months.FromName("JANUARY"); // uppercase
        action2.Should().Throw<ArgumentOutOfRangeException>();
    }

    #endregion
}
