#region Copyright
//*********************************[BEGIN]********************************
//<Job>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Round Job Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDRoundJob.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Job>
//**********************************[END]*********************************
#endregion
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace APDPCCommsDLL
{
    public class APDRoundJob
    {
        #region Properties
        /// <summary>
        /// UUID for Round
        /// </summary>
        public string RoundUUID { get; set; }

        /// <summary>
        /// Job Index
        /// </summary>
        public int JobIndex { get; set; }

        /// <summary>
        /// Job UUID
        /// </summary>
        public string JobUUID { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Extract Round Job Details Field List
        /// </summary>
        public enum ROUND_JOB_DETAILS_FIELD
        {
            ROUND_UUID = 0,
            JOB_INDEX,
            JOB_UUID
        }
        #endregion

        #region Variables
        private readonly ILogger<APDRoundJob> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDRoundJob(ILogger<APDRoundJob> logging = null)
        {
            // Assign default values
            RoundUUID = string.Empty;
            JobIndex = 0;
            JobUUID = string.Empty;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Build List of Details for Round Job for sending to APD
        /// </summary>
        /// <returns>List of Fields for adding to APD Comms Message</returns>
        public List<string> GetDetails()
        {
            //Build List
            List<string> L_lstRoundJobDetails = new List<string>
            {
                RoundUUID,
                JobIndex.ToString(),
                JobUUID
            };
            return L_lstRoundJobDetails;
        }

        /// <summary>
        /// Extract Details for Round Job from list of fields received from APD
        /// </summary>
        /// <param name="P_lstRoundJobDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstRoundJobDetails)
        {
            try
            {
                //List of fields will not include UUID
                RoundUUID = P_lstRoundJobDetails[(int)ROUND_JOB_DETAILS_FIELD.ROUND_UUID];
                JobIndex = Convert.ToInt32(P_lstRoundJobDetails[(int)ROUND_JOB_DETAILS_FIELD.JOB_INDEX]);
                JobUUID = P_lstRoundJobDetails[(int)ROUND_JOB_DETAILS_FIELD.JOB_UUID];
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach (string L_strEntry in P_lstRoundJobDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Round Job details from " + L_strListEntries, L_exError.Message);
            }
        }
        #endregion
    }
}
