#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Versions Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDVersions.cs" >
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
    public class APDVersions
    {
        #region Properties
        /// <summary>
        /// TM Version
        /// </summary>
        public string TMVersion { get; set; }

        /// <summary>
        /// HMI Version
        /// </summary>
        public string HMIVersion { get; set; }

        /// <summary>
        /// KB Version
        /// </summary>
        public string KBVersion { get; set; }

        /// <summary>
        /// Serial Number
        /// </summary>
        public string SerialNumber { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Extract Versions Details Field List
        /// </summary>
        public enum VERSIONS_DETAILS_FIELD
        {
            TM_VERSION = 0,
            HMI_VERSION,
            KB_VERSION,
            SERIAL_NUMBER
        }
        #endregion

        #region Variables
        private readonly ILogger<APDVersions> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDVersions(ILogger<APDVersions> logging = null)
        {
            // Assign default values
            TMVersion = string.Empty;
            HMIVersion = string.Empty;
            KBVersion = string.Empty;
            SerialNumber = string.Empty;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Extract Details for Versions from list of fields received from APD
        /// </summary>
        /// <param name="P_lstVersionsDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstVersionsDetails)
        {
            try
            {
                //List of fields
                TMVersion = P_lstVersionsDetails[(int)VERSIONS_DETAILS_FIELD.TM_VERSION];
                HMIVersion = P_lstVersionsDetails[(int)VERSIONS_DETAILS_FIELD.HMI_VERSION];
                KBVersion = P_lstVersionsDetails[(int)VERSIONS_DETAILS_FIELD.KB_VERSION];
                if (P_lstVersionsDetails.Count > 3)
                {
                    // Allow for older APD HMI software not having this field
                    SerialNumber = P_lstVersionsDetails[(int)VERSIONS_DETAILS_FIELD.SERIAL_NUMBER];
                }
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach(string L_strEntry in P_lstVersionsDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Versions details from " + L_strListEntries, L_exError.Message);
            }
        }
        #endregion
    }
}
