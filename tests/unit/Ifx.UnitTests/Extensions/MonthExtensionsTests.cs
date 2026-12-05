using vc.Ifx.Temporal;

namespace vc.Ifx.UnitTests.Extensions;

[TestClass]
public class MonthExtensionsTests
{
    #region Next Tests

    [TestMethod]
    public void Next_WithJanuary_ShouldReturnFebruary()
    {
        // Arrange
        var month = Months.January;

        // Act
        Month result = month.Next();

        // Assert
        result.Name.Should().Be(Months.February.Name);
    }

    [TestMethod]
    public void Next_WithDecember_ShouldReturnJanuary()
    {
        // Arrange
        var month = Months.December;

        // Act
        Month result = month.Next();

        // Assert
        result.Name.Should().Be(Months.January.Name);
    }

    [TestMethod]
    public void Next_WithJune_ShouldReturnJuly()
    {
        // Arrange
        var month = Months.June;

        // Act
        Month result = month.Next();

        // Assert
        result.Name.Should().Be(Months.July.Name);
    }

    [TestMethod]
    public void Next_WithUnknown_ShouldReturnUnknown()
    {
        // Arrange
        var month = Months.Unknown;

        // Act
        Month result = month.Next();

        // Assert
        result.Name.Should().Be(Months.Unknown.Name);
    }

    [TestMethod]
    public void Next_ChainedCalls_ShouldWorkCorrectly()
    {
        // Arrange
        var month = Months.January;

        // Act
        Month result = month.Next().Next().Next();

        // Assert
        result.Name.Should().Be(Months.April.Name);
    }

    #endregion

    #region Previous Tests

    [TestMethod]
    public void Previous_WithFebruary_ShouldReturnJanuary()
    {
        // Arrange
        var month = Months.February;

        // Act
        Month result = month.Previous();

        // Assert
        result.Name.Should().Be(Months.January.Name);
    }

    [TestMethod]
    public void Previous_WithJanuary_ShouldReturnDecember()
    {
        // Arrange
        var month = Months.January;

        // Act
        Month result = month.Previous();

        // Assert
        result.Name.Should().Be(Months.December.Name);
    }

    [TestMethod]
    public void Previous_WithUnknown_ShouldRemainUnknown()
    {
        // Arrange
        var month = Months.Unknown;

        // Act
        Month result = month.Previous();

        // Assert
        result.Name.Should().Be(Months.Unknown.Name);
    }

    [TestMethod]
    public void Previous_WithSeptember_ShouldReturnAugust()
    {
        // Arrange
        var month = Months.September;

        // Act
        Month result = month.Previous();

        // Assert
        result.Name.Should().Be(Months.August.Name);
    }

    [TestMethod]
    public void Previous_ChainedCalls_ShouldWorkCorrectly()
    {
        // Arrange
        var month = Months.May;

        // Act
        Month result = month.Previous().Previous().Previous();

        // Assert
        result.Name.Should().Be(Months.February.Name);
    }

    #endregion

    #region IsInQuarter Tests

    [TestMethod]
    public void IsInQuarter_WithJanuaryInQ1_ShouldReturnTrue()
    {
        // Arrange
        var month = Months.January;

        // Act
        bool result = month.IsInQuarter(1);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsInQuarter_WithMarchInQ1_ShouldReturnTrue()
    {
        // Arrange
        var month = Months.March;

        // Act
        bool result = month.IsInQuarter(1);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsInQuarter_WithAprilInQ1_ShouldReturnFalse()
    {
        // Arrange
        var month = Months.April;

        // Act
        bool result = month.IsInQuarter(1);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsInQuarter_WithJuneInQ2_ShouldReturnTrue()
    {
        // Arrange
        var month = Months.June;

        // Act
        bool result = month.IsInQuarter(2);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsInQuarter_WithSeptemberInQ3_ShouldReturnTrue()
    {
        // Arrange
        var month = Months.September;

        // Act
        bool result = month.IsInQuarter(3);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsInQuarter_WithDecemberInQ4_ShouldReturnTrue()
    {
        // Arrange
        var month = Months.December;

        // Act
        bool result = month.IsInQuarter(4);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsInQuarter_WithUnknownMonth_ShouldReturnFalse()
    {
        // Arrange
        var month = Months.Unknown;

        // Act
        bool result = month.IsInQuarter(1);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsInQuarter_WithInvalidQuarter0_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        var month = Months.January;

        // Act & Assert
        ArgumentOutOfRangeException? exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => month.IsInQuarter(0));
        exception.ParamName.Should().Be("quarter");
        exception.Message.Should().Contain("Quarter must be between 1 and 4");
    }

    [TestMethod]
    public void IsInQuarter_WithInvalidQuarter5_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        var month = Months.May;

        // Act & Assert
        ArgumentOutOfRangeException? exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => month.IsInQuarter(5));
        exception.ParamName.Should().Be("quarter");
        exception.Message.Should().Contain("Quarter must be between 1 and 4");
    }

    [TestMethod]
    public void IsInQuarter_AllMonthsInCorrectQuarters_ShouldReturnTrue()
    {
        // Q1 tests
        Months.January.IsInQuarter(1).Should().BeTrue();
        Months.February.IsInQuarter(1).Should().BeTrue();
        Months.March.IsInQuarter(1).Should().BeTrue();

        // Q2 tests
        Months.April.IsInQuarter(2).Should().BeTrue();
        Months.May.IsInQuarter(2).Should().BeTrue();
        Months.June.IsInQuarter(2).Should().BeTrue();

        // Q3 tests
        Months.July.IsInQuarter(3).Should().BeTrue();
        Months.August.IsInQuarter(3).Should().BeTrue();
        Months.September.IsInQuarter(3).Should().BeTrue();

        // Q4 tests
        Months.October.IsInQuarter(4).Should().BeTrue();
        Months.November.IsInQuarter(4).Should().BeTrue();
        Months.December.IsInQuarter(4).Should().BeTrue();
    }

    #endregion

    #region GetQuarter Tests

    [TestMethod]
    public void GetQuarter_WithJanuary_ShouldReturn1()
    {
        // Arrange
        var month = Months.January;

        // Act
        int result = month.GetQuarter();

        // Assert
        result.Should().Be(1);
    }

    [TestMethod]
    public void GetQuarter_WithMarch_ShouldReturn1()
    {
        // Arrange
        var month = Months.March;

        // Act
        int result = month.GetQuarter();

        // Assert
        result.Should().Be(1);
    }

    [TestMethod]
    public void GetQuarter_WithApril_ShouldReturn2()
    {
        // Arrange
        var month = Months.April;

        // Act
        int result = month.GetQuarter();

        // Assert
        result.Should().Be(2);
    }

    [TestMethod]
    public void GetQuarter_WithJuly_ShouldReturn3()
    {
        // Arrange
        var month = Months.July;

        // Act
        int result = month.GetQuarter();

        // Assert
        result.Should().Be(3);
    }

    [TestMethod]
    public void GetQuarter_WithOctober_ShouldReturn4()
    {
        // Arrange
        var month = Months.October;

        // Act
        int result = month.GetQuarter();

        // Assert
        result.Should().Be(4);
    }

    [TestMethod]
    public void GetQuarter_WithDecember_ShouldReturn4()
    {
        // Arrange
        var month = Months.December;

        // Act
        int result = month.GetQuarter();

        // Assert
        result.Should().Be(4);
    }

    [TestMethod]
    public void GetQuarter_WithUnknown_ShouldReturn0()
    {
        // Arrange
        var month = Months.Unknown;

        // Act
        int result = month.GetQuarter();

        // Assert
        result.Should().Be(0);
    }

    [TestMethod]
    public void GetQuarter_AllMonths_ShouldReturnCorrectQuarters()
    {
        // Q1 months
        Months.January.GetQuarter().Should().Be(1);
        Months.February.GetQuarter().Should().Be(1);
        Months.March.GetQuarter().Should().Be(1);

        // Q2 months
        Months.April.GetQuarter().Should().Be(2);
        Months.May.GetQuarter().Should().Be(2);
        Months.June.GetQuarter().Should().Be(2);

        // Q3 months
        Months.July.GetQuarter().Should().Be(3);
        Months.August.GetQuarter().Should().Be(3);
        Months.September.GetQuarter().Should().Be(3);

        // Q4 months
        Months.October.GetQuarter().Should().Be(4);
        Months.November.GetQuarter().Should().Be(4);
        Months.December.GetQuarter().Should().Be(4);

        // Unknown
        Months.Unknown.GetQuarter().Should().Be(0);
    }

    #endregion

    #region IsSummerMonth Tests

    [TestMethod]
    public void IsSummerMonth_WithJune_ShouldReturnTrue()
    {
        // Arrange
        var month = Months.June;

        // Act
        bool result = month.IsSummerMonth();

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsSummerMonth_WithJuly_ShouldReturnTrue()
    {
        // Arrange
        var month = Months.July;

        // Act
        bool result = month.IsSummerMonth();

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsSummerMonth_WithAugust_ShouldReturnTrue()
    {
        // Arrange
        var month = Months.August;

        // Act
        bool result = month.IsSummerMonth();

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsSummerMonth_WithMay_ShouldReturnFalse()
    {
        // Arrange
        var month = Months.May;

        // Act
        bool result = month.IsSummerMonth();

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsSummerMonth_WithSeptember_ShouldReturnFalse()
    {
        // Arrange
        var month = Months.September;

        // Act
        bool result = month.IsSummerMonth();

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsSummerMonth_WithJanuary_ShouldReturnFalse()
    {
        // Arrange
        var month = Months.January;

        // Act
        bool result = month.IsSummerMonth();

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsSummerMonth_WithUnknown_ShouldReturnFalse()
    {
        // Arrange
        var month = Months.Unknown;

        // Act
        bool result = month.IsSummerMonth();

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsSummerMonth_AllMonths_ShouldReturnCorrectResults()
    {
        // Non-summer months
        Months.January.IsSummerMonth().Should().BeFalse();
        Months.February.IsSummerMonth().Should().BeFalse();
        Months.March.IsSummerMonth().Should().BeFalse();
        Months.April.IsSummerMonth().Should().BeFalse();
        Months.May.IsSummerMonth().Should().BeFalse();

        // Summer months
        Months.June.IsSummerMonth().Should().BeTrue();
        Months.July.IsSummerMonth().Should().BeTrue();
        Months.August.IsSummerMonth().Should().BeTrue();

        // Non-summer months
        Months.September.IsSummerMonth().Should().BeFalse();
        Months.October.IsSummerMonth().Should().BeFalse();
        Months.November.IsSummerMonth().Should().BeFalse();
        Months.December.IsSummerMonth().Should().BeFalse();
        Months.Unknown.IsSummerMonth().Should().BeFalse();
    }

    #endregion

    #region ToMonth Tests

    [TestMethod]
    public void ToMonth_WithJanuaryDate_ShouldReturnJanuary()
    {
        // Arrange
        var date = new DateTime(2024, 1, 15);

        // Act
        var result = date.ToMonth();

        // Assert
        result.Name.Should().Be(Months.January.Name);
    }

    [TestMethod]
    public void ToMonth_WithDecemberDate_ShouldReturnDecember()
    {
        // Arrange
        var date = new DateTime(2023, 12, 31);

        // Act
        var result = date.ToMonth();

        // Assert
        result.Name.Should().Be(Months.December.Name);
    }

    [TestMethod]
    public void ToMonth_WithJuneDate_ShouldReturnJune()
    {
        // Arrange
        var date = new DateTime(2024, 6, 1);

        // Act
        var result = date.ToMonth();

        // Assert
        result.Name.Should().Be(Months.June.Name);
    }

    [TestMethod]
    public void ToMonth_WithDifferentYears_ShouldReturnSameMonth()
    {
        // Arrange
        var date1 = new DateTime(2020, 5, 10);
        var date2 = new DateTime(2025, 5, 20);

        // Act
        var result1 = date1.ToMonth();
        var result2 = date2.ToMonth();

        // Assert
        result1.Name.Should().Be(Months.May.Name);
        result2.Name.Should().Be(Months.May.Name);
        result1.Name.Should().Be(result2.Name);
    }

    [TestMethod]
    public void ToMonth_AllMonths_ShouldMapCorrectly()
    {
        new DateTime(2024, 1, 1).ToMonth().Name.Should().Be(Months.January.Name);
        new DateTime(2024, 2, 1).ToMonth().Name.Should().Be(Months.February.Name);
        new DateTime(2024, 3, 1).ToMonth().Name.Should().Be(Months.March.Name);
        new DateTime(2024, 4, 1).ToMonth().Name.Should().Be(Months.April.Name);
        new DateTime(2024, 5, 1).ToMonth().Name.Should().Be(Months.May.Name);
        new DateTime(2024, 6, 1).ToMonth().Name.Should().Be(Months.June.Name);
        new DateTime(2024, 7, 1).ToMonth().Name.Should().Be(Months.July.Name);
        new DateTime(2024, 8, 1).ToMonth().Name.Should().Be(Months.August.Name);
        new DateTime(2024, 9, 1).ToMonth().Name.Should().Be(Months.September.Name);
        new DateTime(2024, 10, 1).ToMonth().Name.Should().Be(Months.October.Name);
        new DateTime(2024, 11, 1).ToMonth().Name.Should().Be(Months.November.Name);
        new DateTime(2024, 12, 1).ToMonth().Name.Should().Be(Months.December.Name);
    }

    #endregion

    #region Integration Tests

    [TestMethod]
    public void MonthExtensions_ComplexScenario_ShouldWorkCorrectly()
    {
        // Arrange
        var currentDate = new DateTime(2024, 3, 15); // March
        var currentMonth = currentDate.ToMonth();

        // Act & Assert
        currentMonth.Name.Should().Be(Months.March.Name);
        currentMonth.GetQuarter().Should().Be(1);
        currentMonth.IsInQuarter(1).Should().BeTrue();
        currentMonth.IsSummerMonth().Should().BeFalse();

        Month nextMonth = currentMonth.Next();
        nextMonth.Name.Should().Be(Months.April.Name);
        nextMonth.GetQuarter().Should().Be(2);
        nextMonth.IsInQuarter(2).Should().BeTrue();

        Month previousMonth = currentMonth.Previous();
        previousMonth.Name.Should().Be(Months.February.Name);
        previousMonth.GetQuarter().Should().Be(1);
        previousMonth.IsInQuarter(1).Should().BeTrue();
    }

    [TestMethod]
    public void MonthExtensions_SeasonalWorkflow_ShouldWorkCorrectly()
    {
        // Start with spring month
        var march = Months.March;
        march.IsSummerMonth().Should().BeFalse();

        // Move to summer
        Month june = march.Next().Next().Next(); // March -> April -> May -> June
        june.Name.Should().Be(Months.June.Name);
        june.IsSummerMonth().Should().BeTrue();
        june.GetQuarter().Should().Be(2);

        // Continue through summer
        Month july = june.Next();
        july.IsSummerMonth().Should().BeTrue();
        july.GetQuarter().Should().Be(3);

        Month august = july.Next();
        august.IsSummerMonth().Should().BeTrue();
        august.GetQuarter().Should().Be(3);

        // Exit summer
        Month september = august.Next();
        september.IsSummerMonth().Should().BeFalse();
        september.GetQuarter().Should().Be(3);
    }

    [TestMethod]
    public void MonthExtensions_YearBoundaryNavigation_ShouldWorkCorrectly()
    {
        // Test year boundary forward
        var december = Months.December;
        december.GetQuarter().Should().Be(4);
        december.IsInQuarter(4).Should().BeTrue();

        Month january = december.Next();
        january.Name.Should().Be(Months.January.Name);
        january.GetQuarter().Should().Be(1);

        january.Previous().Name.Should().Be(Months.December.Name);
        var february = Months.February;
        Month january2 = february.Previous();
        january2.Name.Should().Be(Months.January.Name);
        january2.GetQuarter().Should().Be(1);
    }

    #endregion
}
