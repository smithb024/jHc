namespace TestLib.TestHandicapModel.Admin.Manage.Event
{
    using System.Collections.Generic;
    using CommonLib.Types;
    using FluentAssertions;
    using HandicapModel.Admin.Manage;
    using HandicapModel.Admin.Manage.Event;
    using HandicapModel.AthletesModel;
    using HandicapModel.ClubsModel;
    using HandicapModel.Common;
    using HandicapModel.Interfaces;
    using jHcLib.Enums;
    using jHcLib.Interfaces;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using NSubstitute;

    /// <summary>
    /// Test class for the <see cref="CalculateResultsManager"/>.
    /// </summary>
    [TestClass]
    public class CalculateResultsManagerTests
    {
        /// <summary>
        /// The object to test.
        /// </summary>
        private CalculateResultsMngr sut;

        /// <summary>
        /// A mock of the <see cref="IModel"/> interface.
        /// </summary>
        private IModel mockModel;

        /// <summary>
        /// A mock of the <see cref="IResultsConfigMngr"/> interface.
        /// </summary>
        private IResultsConfigMngr mockResultsConfigurationManager;

        /// <summary>
        /// A mock of the <see cref="ISeriesConfigMngr"/> interface.
        /// </summary>
        private ISeriesConfigMngr mockSeriesConfigurationManager;

        /// <summary>
        /// A mock of the <see cref="IResultsTableGenerator"/> interface.
        /// </summary>
        private IResultsTableGenerator mockResultsTableGenerator;

        /// <summary>
        /// A mock of the <see cref="IJHcLogger"/> interface.
        /// </summary>
        private IJHcLogger mockLogger;

        /// <summary>
        /// Method which runs once prior to any tests being run.
        /// </summary>
        /// <param name="testContext">The test context</param>
        [ClassInitialize]
        public static void ClassInitialise(TestContext testContext)
        {
        }

        /// <summary>
        /// Method which runs once all tests have completed.
        /// </summary>
        [ClassCleanup]
        public static void ClassCleanup()
        {
        }

        /// <summary>
        /// Method which is run before each test is run.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            ISeriesConfigMngr mockSeriesConfigMngr = Substitute.For<ISeriesConfigMngr>();
            INormalisationConfigMngr mockNormalisationConfigMngr = Substitute.For<INormalisationConfigMngr>();

            this.mockModel = Substitute.For<IModel>();

            AthleteDetails athlete1 = new AthleteDetails(1, "Name1", "Surname1", "Club1", new TimeType(5, 0), SexType.Male, true, true, new List<Appearances>(), "0", "0", "0", mockNormalisationConfigMngr);
            Athletes athletes = new Athletes(mockSeriesConfigMngr);
            athletes.SetNewAthlete(athlete1);

            Clubs clubs = new Clubs();
            clubs.AddNewClub("Club1");
            clubs.AddNewClub("Club2");
            clubs.AddNewClub("Club3");

            this.mockModel.Athletes.Returns(athletes);
            this.mockModel.Clubs.Returns(clubs);

            this.mockResultsConfigurationManager = Substitute.For<IResultsConfigMngr>();
            this.mockSeriesConfigurationManager = Substitute.For<ISeriesConfigMngr>();
            this.mockResultsTableGenerator = Substitute.For<IResultsTableGenerator>();
            this.mockLogger = Substitute.For<IJHcLogger>();
        }

        /// <summary>
        /// Method which is run after each test has completed.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
        }

        /// <summary>
        /// Test that it is possible to initialise <see cref="CalculateResultsMngr"/>.
        /// </summary>
        [TestMethod]
        public void CanInitialiseTest()
        {
            this.CreateSut();

            this.sut.Should().NotBeNull();
        }

        /// <summary>
        /// Test that the SUT can calculate the results in normal circumstances. 
        /// </summary>
        public void CalculateResultsTest()
        {
            // Arrange
            this.CreateSut();

            // Act
            this.sut.CalculateResults();

            // Assert

        }

        /// <summary>
        /// Create an object to test. 
        /// </summary>
        private void CreateSut()
        {
            this.sut =
                new CalculateResultsMngr(
                    this.mockModel,
                    this.mockResultsConfigurationManager,
                    this.mockSeriesConfigurationManager,
                    this.mockResultsTableGenerator,
                    this.mockLogger);

        }
    }
}
