namespace HandicapModel.Admin.IO.XML
{
    using CommonHandicapLib.Types;
    using CommonLib.Types;
    using HandicapModel.Interfaces.Admin.IO.XML;
    using HandicapModel.Interfaces.SeasonModel;
    using jHcLib.Interfaces;
    using jHcLib.XML;
    using jHcLib.XML.AthleteData;
    using jHcLib.XML.ClubSeasonData;
    using jHcLib.XML.EventsData;
    using NynaeveLib.XML;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// The event data reader
    /// </summary>
    internal class EventDataReader : IEventDataReader
    {
        /// <summary>
        /// The instance of the logger.
        /// </summary>
        private readonly IJHcLogger logger;

        /// <summary>
        /// Initialises a new instance of the <see cref="EventDataReader"/> class.
        /// </summary>
        /// <param name="logger"></param>
        public EventDataReader(IJHcLogger logger)
        {
            this.logger = logger;
        }

        /// ---------- ---------- ---------- ---------- ---------- ---------- ---------- ---------- ----------
        /// <name>SaveEventData</name>
        /// <date>04/03/15</date>
        /// <summary>
        /// Save the event data.
        /// </summary>
        /// <param name="fileName">file name</param>
        /// <param name="date">event date</param>
        /// ---------- ---------- ---------- ---------- ---------- ---------- ---------- ---------- ----------
        public bool SaveEventData(
            string fileName,
            EventMiscData eventData)
        {
            bool success = true;
            EventDetailsRoot saveEvent = new EventDetailsRoot();

            try
            {
                saveEvent.Date = eventData.EventDate.ToString();

                Serialise.Run<EventDetailsRoot>(
                    fileName,
                    saveEvent,
                    this.logger,
                    "Athlete Details");
            }
            catch (Exception ex)
            {
                this.logger.WriteLog("Error saving event file: " + ex.ToString());
                success = false;
            }

            return success;
        }

        /// ---------- ---------- ---------- ---------- ---------- ---------- ---------- ---------- ----------
        /// <name>LoadResultsTable</name>
        /// <date>04/03/15</date>
        /// <summary>
        /// Reads the event details xml from file and decodes it.
        /// </summary>
        /// <param name="fileName">name of xml file</param>
        /// <returns>decoded event data</returns>
        /// ---------- ---------- ---------- ---------- ---------- ---------- ---------- ---------- ----------
        public EventMiscData LoadEventData(string fileName)
        {
            EventMiscData eventData = new EventMiscData();

            EventDetailsRoot eventDetailsRoot =
                Deserialise.Run<EventDetailsRoot>(
                    fileName,
                    this.logger,
                    "Event Data");

            if (eventDetailsRoot == default)
            {
                return new EventMiscData();
            }

            try
            {
                eventData.EventDate =
                    new DateType(
                        eventDetailsRoot.Date);
            }
            catch (Exception ex)
            {
                this.logger.WriteLog("Error reading event data: " + ex.ToString());

                eventData = new EventMiscData();
            }

            return eventData;
        }
    }
}