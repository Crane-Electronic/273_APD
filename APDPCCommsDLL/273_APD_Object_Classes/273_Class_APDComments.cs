#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Job Comments Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDJobComments.cs" >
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
    public class APDJobComments
    {
        #region Properties
        /// <summary>
        /// UUID for Job
        /// </summary>
        public string JobUUID { get; set; }

        /// <summary>
        /// Subgroup Number
        /// </summary>
        public int SubgroupNumber { get; set; }
		
        /// <summary>
        /// Job/Subgroup Comment
        /// </summary>
        public string JobOrSubgroupComment { get; set; }
		
        /// <summary>
        /// Subgroup Reference
        /// </summary>
        public string SubgroupReference { get; set; }
        #endregion

        #region Variables
        private readonly ILogger<APDJobComments> _logging;
        #endregion

        #region Constants
        /// <summary>
        /// Extract Job Comments Field List
        /// </summary>
        public enum JOB_COMMENTS_FIELD
        {
            JOB_UUID = 0,
            SUBGROUP_NUMBER,
            JOB_OR_SUBGROUP_COMMENT,
            SUBGROUP_REFERENCE
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDJobComments(ILogger<APDJobComments> logging = null)
        {
            // Assign default values
            JobUUID = string.Empty;
            SubgroupNumber = 0;
            JobOrSubgroupComment = string.Empty;
            SubgroupReference = string.Empty;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Extract Details for Job Comments from list of fields received from APD
        /// </summary>
        /// <param name="P_lstJobCommentsDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstJobCommentsDetails)
        {
            int L_intCounter = 0;
            try
            {
                //List of fields
                JobUUID = P_lstJobCommentsDetails[(int)JOB_COMMENTS_FIELD.JOB_UUID];
                L_intCounter++;
                SubgroupNumber = Convert.ToInt32(P_lstJobCommentsDetails[(int)JOB_COMMENTS_FIELD.SUBGROUP_NUMBER]);
                L_intCounter++;
                JobOrSubgroupComment = APDPCCommsConnectDLL.ConvertASCIIHexToUnicode(P_lstJobCommentsDetails[(int)JOB_COMMENTS_FIELD.JOB_OR_SUBGROUP_COMMENT]);
                L_intCounter++;
                SubgroupReference = APDPCCommsConnectDLL.ConvertASCIIHexToUnicode(P_lstJobCommentsDetails[(int)JOB_COMMENTS_FIELD.SUBGROUP_REFERENCE]);
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach (string L_strEntry in P_lstJobCommentsDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Job Comments details from " +
                                    L_strListEntries +
                                   " (" + (JOB_COMMENTS_FIELD)L_intCounter + ": " +
                                    P_lstJobCommentsDetails[L_intCounter] + ")", L_exError.Message);
            }
        }
        #endregion
    }
}
