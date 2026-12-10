using DumyWPF.Models;
using DumyWPF.ViewModels;

namespace DumyWPF.Tests
{
    /// <summary>
    /// Тести крайових (граничних) ситуацій: межі чисел і дат, порожні й дивні значення.
    /// Бази даних не потрібно, тож тести швидкі й не залежать від файлів.
    /// </summary>
    public class HistoryItemEdgeCaseTests
    {
        private static MoodEntry Entry(string state, int intensity = 5, string? notes = null, DateTime? date = null) =>
            new() { EmotionState = state, Intensity = intensity, Notes = notes, Date = date ?? DateTime.Now };

        // ---------- Межі шкали інтенсивності (1 і 10) ----------

        [Theory]
        [InlineData(1, "Настрій: Тривога (1/10)")]
        [InlineData(10, "Настрій: Тривога (10/10)")]
        public void Intensity_AtScaleBoundaries_IsShownAsIs(int intensity, string expectedTitle)
        {
            var vm = new HistoryItemViewModel(Entry(MoodStates.Anxious, intensity));

            Assert.Equal(expectedTitle, vm.Title);
        }

        [Fact]
        public void Sos_IgnoresIntensity_TitleStaysFixed()
        {
            var low = new HistoryItemViewModel(Entry(MoodStates.Sos, 0));
            var high = new HistoryItemViewModel(Entry(MoodStates.Sos, 10));

            Assert.Equal("SOS Заземлення", low.Title);
            Assert.Equal("SOS Заземлення", high.Title);
        }

        // ---------- Невідомий стан ----------

        [Fact]
        public void UnknownState_StillBuildsTitle_AndUsesDefaultEmoji()
        {
            var vm = new HistoryItemViewModel(Entry("Невідомий стан", 5));

            Assert.Equal("Настрій: Невідомий стан (5/10)", vm.Title);
            Assert.Equal("📝", vm.Emoji);
        }

        // ---------- Нотатки: порожнє, пробіли, дивні символи ----------

        [Theory]
        [InlineData("\t")]
        [InlineData("\n")]
        [InlineData(" \t \n ")]
        public void Notes_WithOnlyWhitespaceCharacters_AreTreatedAsNoNotes(string notes)
        {
            var vm = new HistoryItemViewModel(Entry(MoodStates.Calm, 5, notes));

            Assert.Null(vm.Notes);
            Assert.DoesNotContain("📝", vm.Title);
        }

        [Fact]
        public void Notes_WithSpacesAroundText_AreKeptAsTyped()
        {
            var vm = new HistoryItemViewModel(Entry(MoodStates.Calm, 5, "  Гарний день  "));

            Assert.Equal("  Гарний день  ", vm.Notes);
            Assert.EndsWith(" 📝", vm.Title);
        }

        [Fact]
        public void Notes_VeryLongText_DoesNotBreakTitle()
        {
            string longNotes = new('а', 5000);

            var vm = new HistoryItemViewModel(Entry(MoodStates.Calm, 5, longNotes));

            Assert.Equal(5000, vm.Notes!.Length);
            Assert.EndsWith(" 📝", vm.Title);
        }

        // ---------- Межі дат: опівночі ----------

        [Fact]
        public void DateText_TodayAtMidnight_IsStillToday()
        {
            var vm = new HistoryItemViewModel(Entry(MoodStates.Calm, date: DateTime.Today));

            Assert.Equal("Сьогодні, 00:00", vm.DateText);
        }

        [Fact]
        public void DateText_OneSecondBeforeMidnight_IsYesterday()
        {
            var vm = new HistoryItemViewModel(Entry(MoodStates.Calm, date: DateTime.Today.AddSeconds(-1)));

            Assert.Equal("Вчора, 23:59", vm.DateText);
        }

        [Fact]
        public void DateText_TwoDaysAgo_ShowsDateNotYesterday()
        {
            var vm = new HistoryItemViewModel(Entry(MoodStates.Calm, date: DateTime.Today.AddDays(-2)));

            Assert.DoesNotContain("Вчора", vm.DateText);
            Assert.DoesNotContain("Сьогодні", vm.DateText);
        }

        // ---------- Межа року ----------

        [Theory]
        [InlineData(2023, 12, 31, "31 грудня")]
        [InlineData(2024, 1, 1, "1 січня")]
        public void DateText_AroundNewYear_UsesCorrectUkrainianMonth(int year, int month, int day, string expected)
        {
            var vm = new HistoryItemViewModel(Entry(MoodStates.Calm, date: new DateTime(year, month, day, 12, 0, 0)));

            Assert.Equal(expected, vm.DateText);
        }
    }

    public class RelayCommandEdgeCaseTests
    {
        [Fact]
        public void Execute_WithNullParameter_PassesNullToAction()
        {
            object? received = "не null";
            var cmd = new RelayCommand(p => received = p);

            cmd.Execute(null);

            Assert.Null(received);
        }

        [Fact]
        public void CanExecute_PassesParameterToPredicate()
        {
            var cmd = new RelayCommand(_ => { }, p => p is string s && s.Length > 0);

            Assert.True(cmd.CanExecute("текст"));
            Assert.False(cmd.CanExecute(""));
            Assert.False(cmd.CanExecute(null));
        }

        [Fact]
        public void Execute_WhenActionThrows_ExceptionIsNotSwallowed()
        {
            var cmd = new RelayCommand(_ => throw new InvalidOperationException("помилка в дії"));

            Assert.Throws<InvalidOperationException>(() => cmd.Execute(null));
        }

        [Fact]
        public void Execute_CalledManyTimes_CallsActionEachTime()
        {
            int calls = 0;
            var cmd = new RelayCommand(_ => calls++);

            for (int i = 0; i < 1000; i++) cmd.Execute(null);

            Assert.Equal(1000, calls);
        }
    }

    public class MoodStatesEdgeCaseTests
    {
        [Theory]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("😊")]
        public void EmojiFor_StrangeInput_ReturnsDefaultNote(string state)
        {
            Assert.Equal("📝", MoodStates.EmojiFor(state));
        }
    }
}
