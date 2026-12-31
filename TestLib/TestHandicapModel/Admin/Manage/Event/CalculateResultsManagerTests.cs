namespace TestLib.TestHandicapModel.Admin.Manage.Event
{
    using CommonHandicapLib.Messages;
    using CommonHandicapLib.Types;
    using CommonLib.Types;
    using HandicapModel.Admin.Manage;
    using HandicapModel.Admin.Manage.Event;
    using HandicapModel.AthletesModel;
    using HandicapModel.ClubsModel;
    using HandicapModel.Common;
    using HandicapModel.Interfaces;
    using HandicapModel.Interfaces.Admin.IO;
    using HandicapModel.Interfaces.Admin.IO.TXT;
    using HandicapModel.Interfaces.Admin.IO.XML;
    using HandicapModel.Interfaces.SeasonModel;
    using HandicapModel.Interfaces.SeasonModel.EventModel;
    using HandicapModel.SeasonModel;
    using HandicapModel.SeasonModel.EventModel;
    using jHcLib.Enums;
    using jHcLib.Interfaces;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using NSubstitute;
    using Shouldly;
    using System.Collections.Generic;
    using static Azure.Core.HttpHeader;
    using CommonMessenger = NynaeveLib.Messenger.Messenger;

    /// <summary>
    /// Test class for the <see cref="CalculateResultsManager"/>.
    /// </summary>
    [TestClass]
    public class CalculateResultsManagerTests
    {
        /// <summary>
        /// The name of the event being calcuated. 
        /// </summary>
        private const string EventName = "Current Event Name";

        /// <summary>
        /// The name of the current event.
        /// </summary>
        private const string SeasonName = "Current Season Name";

        /// <summary>
        /// The date of the event being calculated.
        /// </summary>
        private DateType eventDate;
        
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
        /// A mock of the <see cref="IEventData"/> interface.
        /// </summary>
        private IEventData mockEventData;

        /// <summary>
        /// A mock of the <see cref="ISummaryData"/> interface.
        /// </summary>
        private ISummaryData mockSummaryData;

        /// <summary>
        /// I mock of the <see cref="IResultsTableReader"/> interface.
        /// </summary>
        private IResultsTableReader mockResultsTableReader;

        /// <summary>
        /// A mock of the <see cref="IRawEventIo"/> interface.
        /// </summary>
        private IRawEventIo mockRawEventIo;

        /// <summary>
        /// A mock of the <see cref="ISeason"/> interface
        /// </summary>
        private ISeason mockCurrentSeason;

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
            this.eventDate = new DateType(5, 6, 2017);

            ISeriesConfigMngr mockSeriesConfigMngr = Substitute.For<ISeriesConfigMngr>();
            INormalisationConfigMngr mockNormalisationConfigMngr = Substitute.For<INormalisationConfigMngr>();

            this.mockModel = Substitute.For<IModel>();

            this.mockResultsConfigurationManager = Substitute.For<IResultsConfigMngr>();
            this.mockSeriesConfigurationManager = Substitute.For<ISeriesConfigMngr>();
            this.mockResultsTableGenerator = Substitute.For<IResultsTableGenerator>();
            this.mockLogger = Substitute.For<IJHcLogger>();

            this.mockEventData = Substitute.For<IEventData>();
            this.mockSummaryData = Substitute.For<ISummaryData>();
            this.mockResultsTableReader = Substitute.For<IResultsTableReader>();
            this.mockRawEventIo = Substitute.For<IRawEventIo>();

            DateType dt = new DateType();
            RaceTimeType EightMins = new RaceTimeType(8, 0);
            RaceTimeType NineMins = new RaceTimeType(9, 0);
            RaceTimeType TenMins = new RaceTimeType(10, 0);
            RaceTimeType FourteenMins = new RaceTimeType(14, 0);

            List<Appearances> appearancesFirstTime = new List<Appearances>();
            List<Appearances> appearances1MinHc = new List<Appearances>() { new Appearances(FourteenMins, dt) };
            List<Appearances> appearances5MinHc = new List<Appearances>() { new Appearances(TenMins, dt) };
            List<Appearances> appearances6MinHc = new List<Appearances>() { new Appearances(NineMins, dt) };
            List<Appearances> appearances7MinHc = new List<Appearances>() { new Appearances(EightMins, dt) };

            AthleteDetails athlete01 = new AthleteDetails(1, "Name01", "Surname01", "Club1", new TimeType(5, 0), SexType.Male, true, true, appearancesFirstTime, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete02 = new AthleteDetails(2, "Name02", "Surname02", "Club1", new TimeType(5, 0), SexType.Male, true, true, appearances1MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete03 = new AthleteDetails(3, "Name03", "Surname03", "Club1", new TimeType(5, 0), SexType.Male, true, true, appearances5MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete04 = new AthleteDetails(4, "Name04", "Surname04", "Club1", new TimeType(5, 0), SexType.Female, true, true, appearances6MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete05 = new AthleteDetails(5, "Name05", "Surname05", "Club1", new TimeType(5, 0), SexType.Female, true, true, appearances7MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete06 = new AthleteDetails(6, "Name06", "Surname06", "Club2", new TimeType(5, 0), SexType.Male, true, true, appearancesFirstTime, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete07 = new AthleteDetails(7, "Name07", "Surname07", "Club2", new TimeType(5, 0), SexType.Male, true, true, appearances1MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete08 = new AthleteDetails(8, "Name08", "Surname08", "Club2", new TimeType(5, 0), SexType.Male, true, true, appearances5MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete09 = new AthleteDetails(9, "Name09", "Surname09", "Club2", new TimeType(5, 0), SexType.Female, true, true, appearances6MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete10 = new AthleteDetails(10, "Name10", "Surname10", "Club2", new TimeType(5, 0), SexType.Female, true, true, appearances7MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete11 = new AthleteDetails(11, "Name11", "Surname11", "Club3", new TimeType(5, 0), SexType.Male, true, true, appearancesFirstTime, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete12 = new AthleteDetails(12, "Name12", "Surname12", "Club3", new TimeType(5, 0), SexType.Male, true, true, appearances1MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete13 = new AthleteDetails(13, "Name13", "Surname13", "Club3", new TimeType(5, 0), SexType.Male, true, true, appearances5MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete14 = new AthleteDetails(14, "Name14", "Surname14", "Club3", new TimeType(5, 0), SexType.Female, true, true, appearances6MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete15 = new AthleteDetails(15, "Name15", "Surname15", "Club3", new TimeType(5, 0), SexType.Female, true, true, appearances7MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete16 = new AthleteDetails(16, "Name16", "Surname16", string.Empty, new TimeType(5, 0), SexType.Male, true, true, appearancesFirstTime, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete17 = new AthleteDetails(17, "Name17", "Surname17", string.Empty, new TimeType(5, 0), SexType.Male, true, true, appearances1MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete18 = new AthleteDetails(18, "Name18", "Surname18", string.Empty, new TimeType(5, 0), SexType.Male, true, true, appearances5MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete19 = new AthleteDetails(19, "Name19", "Surname19", string.Empty, new TimeType(5, 0), SexType.Female, true, true, appearances6MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            AthleteDetails athlete20 = new AthleteDetails(20, "Name10", "Surname20", string.Empty, new TimeType(5, 0), SexType.Female, true, true, appearances7MinHc, "2000", "10", "20", mockNormalisationConfigMngr);
            Athletes athletes = new Athletes(mockSeriesConfigMngr);
            athletes.SetNewAthlete(athlete01);
            athletes.SetNewAthlete(athlete02);
            athletes.SetNewAthlete(athlete03);
            athletes.SetNewAthlete(athlete04);
            athletes.SetNewAthlete(athlete05);
            athletes.SetNewAthlete(athlete06);
            athletes.SetNewAthlete(athlete07);
            athletes.SetNewAthlete(athlete08);
            athletes.SetNewAthlete(athlete09);
            athletes.SetNewAthlete(athlete10);
            athletes.SetNewAthlete(athlete11);
            athletes.SetNewAthlete(athlete12);
            athletes.SetNewAthlete(athlete13);
            athletes.SetNewAthlete(athlete14);
            athletes.SetNewAthlete(athlete15);
            athletes.SetNewAthlete(athlete16);
            athletes.SetNewAthlete(athlete17);
            athletes.SetNewAthlete(athlete18);
            athletes.SetNewAthlete(athlete19);
            athletes.SetNewAthlete(athlete20);

            Clubs clubs = new Clubs();
            clubs.AddNewClub("Club1");
            clubs.AddNewClub("Club2");
            clubs.AddNewClub("Club3");

            LoadNewEventMessage loadEventMessage = new LoadNewEventMessage(EventName);
            EventMiscData eventMiscData = new EventMiscData() { EventDate = this.eventDate };
            this.mockEventData.LoadEventData(SeasonName, EventName).Returns(eventMiscData);
            this.mockResultsTableReader.LoadResultsTable(SeasonName, EventName, this.eventDate).Returns(new EventResults());
            this.mockSummaryData.LoadSummaryData(SeasonName, EventName).Returns(new Summary());

            IHandicapEvent currentEvent = new EventHC(this.mockEventData, this.mockSummaryData, this.mockResultsTableReader, this.mockRawEventIo, this.mockLogger);
            CommonMessenger.Default.Send(loadEventMessage);

            List<string> seasons = new List<string>() { "2001", "2002" };
            Appearances appearance = new Appearances(new RaceTimeType("10:00"), new DateType("1-1-2000"));
            Appearances appearanceDnf = new Appearances(new RaceTimeType("DNF"), new DateType("1-1-2000"));
            Appearances appearanceUnknown = new Appearances(new RaceTimeType("UNK"), new DateType("1-1-2000"));
            Appearances appearanceRelay = new Appearances(new RaceTimeType("Relay"), new DateType("1-1-2000"));

            IAthleteSeasonDetails seasonAthlete02 = new AthleteSeasonDetails(2, "Name02 Surname02");
            IAthleteSeasonDetails seasonAthlete03 = new AthleteSeasonDetails(3, "Name03 Surname03");
            IAthleteSeasonDetails seasonAthlete04 = new AthleteSeasonDetails(4, "Name04 Surname04");
            IAthleteSeasonDetails seasonAthlete07 = new AthleteSeasonDetails(7, "Name07 Surname07");
            IAthleteSeasonDetails seasonAthlete08 = new AthleteSeasonDetails(8, "Name08 Surname08");
            IAthleteSeasonDetails seasonAthlete09 = new AthleteSeasonDetails(9, "Name09 Surname09");
            IAthleteSeasonDetails seasonAthlete12 = new AthleteSeasonDetails(12, "Name12 Surname12");
            IAthleteSeasonDetails seasonAthlete13 = new AthleteSeasonDetails(13, "Name13 Surname13");
            IAthleteSeasonDetails seasonAthlete14 = new AthleteSeasonDetails(14, "Name14 Surname14");
            IAthleteSeasonDetails seasonAthlete17 = new AthleteSeasonDetails(17, "Name17 Surname17");
            IAthleteSeasonDetails seasonAthlete18 = new AthleteSeasonDetails(18, "Name18 Surname18");
            IAthleteSeasonDetails seasonAthlete19 = new AthleteSeasonDetails(19, "Name19 Surname19");

            seasonAthlete02.Times.Add(appearance);
            seasonAthlete03.Times.Add(appearanceDnf);
            seasonAthlete04.Times.Add(appearance);
            seasonAthlete07.Times.Add(appearance);
            seasonAthlete08.Times.Add(appearanceUnknown);
            seasonAthlete09.Times.Add(appearance);
            seasonAthlete12.Times.Add(appearance);
            seasonAthlete13.Times.Add(appearanceRelay);
            seasonAthlete14.Times.Add(appearance);
            seasonAthlete17.Times.Add(appearance);
            seasonAthlete18.Times.Add(appearance);
            seasonAthlete19.Times.Add(appearance);

            List<IAthleteSeasonDetails> athleteSeasonDetails =
                new List<IAthleteSeasonDetails>() 
                {
                    seasonAthlete02,
                    seasonAthlete03,
                    seasonAthlete04,
                    seasonAthlete07,
                    seasonAthlete08,
                    seasonAthlete09,
                    seasonAthlete12,
                    seasonAthlete13,
                    seasonAthlete14,
                    seasonAthlete17,
                    seasonAthlete18,
                    seasonAthlete19
                };

            List<IClubSeasonDetails> clubSeasonDetails =
                new List<IClubSeasonDetails>()
                {
                    Substitute.For<IClubSeasonDetails>(),
                    Substitute.For<IClubSeasonDetails>(),
                    Substitute.For<IClubSeasonDetails>()
                };
            clubSeasonDetails[0].Name.Returns("Club1");
            clubSeasonDetails[1].Name.Returns("Club2");
            clubSeasonDetails[2].Name.Returns("Club3");

            this.mockCurrentSeason = Substitute.For<ISeason>();
            this.mockCurrentSeason.Athletes.Returns(athleteSeasonDetails);
            this.mockCurrentSeason.Clubs.Returns(clubSeasonDetails);

            this.mockModel.Athletes.Returns(athletes);
            this.mockModel.Clubs.Returns(clubs);
            this.mockModel.CurrentEvent.Returns(currentEvent);
            this.mockModel.Seasons.Returns(seasons);
            this.mockModel.CurrentSeason.Returns(this.mockCurrentSeason);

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

            this.sut.ShouldNotBeNull();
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
