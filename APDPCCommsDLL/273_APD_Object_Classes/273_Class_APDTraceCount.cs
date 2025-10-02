#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Traces Count Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDTracesCount.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace APDPCCommsDLL
{
    public class APDTraceCount
    {
        #region Properties
        /// <summary>
        /// Job UUID
        /// </summary>
        public string JobUUID { get; set; }

        /// <summary>
        /// Number of Traces
        /// </summary>
        public int TracesCount { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Extract Traces Count Details Field List
        /// </summary>
        public enum TRACES_COUNT_FIELD
        {
            TRACES_COUNT = 0
        }
        #endregion

        #region Variables
        private readonly ILogger<APDTraceCount> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDTraceCount(ILogger<APDTraceCount> logging = null)
        {
            // Assign default values
            JobUUID = string.Empty;
            TracesCount = 0;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Extract Details for Traces Count from list of fields received from APD
        /// </summary>
        /// <param name="P_lstTracesCountDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstTracesCountDetails)
        {
            try
            {
                //List of fields
                TracesCount = Convert.ToInt32(P_lstTracesCountDetails[(int)TRACES_COUNT_FIELD.TRACES_COUNT]);
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                _logging?.LogError("Exception when attempting to extract Traces Count details from " + P_lstTracesCountDetails[0], L_exError.Message);
            }
        }
        #endregion
    }
}
