#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Reading Count Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDReadingCount.cs" >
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
    public class APDJobReadingCount
    {
        #region Properties
        /// <summary>
        /// UUID for Job
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// Reading Count Total
        /// </summary>
        public List<APDReadingCount> SubgroupCounts { get; set; }

        /// <summary>
        /// Total of all the Reading Counts
        /// </summary>
        public int Total
        {
            get
            {
                int L_intTotal = 0;
                foreach (APDReadingCount L_udtReadingCount in SubgroupCounts)
                {
                    L_intTotal += L_udtReadingCount.Total;
                }
                return L_intTotal;
            }
        }
        #endregion

        #region Variables
        private readonly ILoggerFactory _loggingFactory;
        private readonly ILogger<APDJobReadingCount> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDJobReadingCount(ILoggerFactory loggingFactory = null)
        {
            // Assign default values
            _loggingFactory = loggingFactory;
            if (loggingFactory != null) _logging = loggingFactory.CreateLogger<APDJobReadingCount>();
            UUID = string.Empty;
            SubgroupCounts = new List<APDReadingCount>();
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Extract Details for Subgroup Reading Counts from list of fields received from APD
        /// </summary>
        /// <param name="P_lstSubgroupCountDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstSubgroupCountDetails)
        {
            // List of Subgroup Details
            foreach (string L_strSubgroup in P_lstSubgroupCountDetails)
            {
                string[] L_strSubgroupValues = L_strSubgroup.Split(new char[] { ';' });
                APDReadingCount L_udtReadingCount = new APDReadingCount(_loggingFactory?.CreateLogger<APDReadingCount>());
                L_udtReadingCount.ExtractDetails(L_strSubgroupValues);
                SubgroupCounts.Add(L_udtReadingCount);
            }
        }
        #endregion
    }

    public class APDReadingCount
    {
        #region Properties
        /// <summary>
        /// Reading Count Total
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// Subgroup Comment
        /// </summary>
        public SUBGROUP_COMMENT SubgroupComments { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Subgroup Comment Flags
        /// </summary>
        public enum SUBGROUP_COMMENT
        {
            NONE = 0,
            COMMENT_ONLY,
            REFERENCE_ONLY,
            BOTH
        }

        /// <summary>
        /// Reading Count Field List
        /// </summary>
        public enum READ_COUNT_FIELD
        {
            TOTAL = 0,
            SUBGROUP_COMMENT
        }
        #endregion

        #region Variables
        private readonly ILogger<APDReadingCount> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDReadingCount(ILogger<APDReadingCount> logging = null)
        {
            // Assign default values
            Total = 0;
            SubgroupComments = SUBGROUP_COMMENT.NONE;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Extract Details for Reading Count from list of fields received from APD
        /// </summary>
        /// <param name="P_lstReadingCountDetails">List of Field values</param>
        public void ExtractDetails(string[] P_lstReadingCountDetails)
        {
            try
            {
                //List of fields
                Total = Convert.ToInt32(P_lstReadingCountDetails[(int)READ_COUNT_FIELD.TOTAL]);
                SubgroupComments = (SUBGROUP_COMMENT)Convert.ToByte(P_lstReadingCountDetails[(int)READ_COUNT_FIELD.SUBGROUP_COMMENT]);
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach (string L_strEntry in P_lstReadingCountDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Reading Count details from " + L_strListEntries, L_exError.Message);
            }
        }
        #endregion
    }
}
