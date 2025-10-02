#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Date/Time Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDDateTime.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2024
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace APDPCCommsDLL
{
    public class APDDateTime
    {
        #region Properties
        /// <summary>
        /// Date
        /// </summary>
        public DateTime DateTime { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Extract Date/Time Field List
        /// </summary>
        public enum DATETIME
        {
            TIME = 0,
            DATE
        }

        private string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        #endregion

        #region Variables
        private readonly ILogger<APDDateTime> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDDateTime(ILogger<APDDateTime> logging = null)
        {
            // Assign default values
            DateTime = new DateTime(2024, 01, 01, 0, 0, 0);
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Build List of Details for Date/Time for sending to APD
        /// </summary>
        /// <returns>List of Fields for adding to APD Comms Message</returns>
        public List<string> GetDetails()
        {
            //Build List
            List<string> L_lstDateTimeDetails = new List<string>
            {
                DateTime.ToString("HH:mm:ss"),
                DateTime.ToString("yyyy:MM:dd")
            };
            return L_lstDateTimeDetails;
        }

        /// <summary>
        /// Extract Details for Date Time from list of fields received from APD
        /// </summary>
        /// <param name="P_lstDateTimeDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstDateTimeDetails)
        {
            try
            {
                //List of fields will not include UUID
                P_lstDateTimeDetails[(int)DATETIME.DATE] = P_lstDateTimeDetails[(int)DATETIME.DATE].Replace(':', '-');
                CultureInfo provider = CultureInfo.InvariantCulture;
                DateTime = DateTime.ParseExact(P_lstDateTimeDetails[(int)DATETIME.DATE] + " " + P_lstDateTimeDetails[(int)DATETIME.TIME], 
                           DATE_TIME_FORMAT, provider);
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach (string L_strEntry in P_lstDateTimeDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Date/Time details from " + L_strListEntries, L_exError.Message);
            }
        }
        #endregion
    }
}
