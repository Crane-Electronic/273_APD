#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Round Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDRound.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2019
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion

using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace APDPCCommsDLL
{
    public class APDRound
    {
        #region Properties
        /// <summary>
        /// UUID for Round
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// Round's Name
        /// </summary>
        public string RoundName { get; set; }

        /// <summary>
        /// Round's Description
        /// </summary>
        public string RoundDescription
        {
            get
            {
                // Join the 3 parts together
                return RoundDescriptionPart1 +
                       RoundDescriptionPart2 +
                       RoundDescriptionPart3;
            }
            set
            {
                // Split Description into three parts
                RoundDescriptionPart1 = string.Empty;
                RoundDescriptionPart2 = string.Empty;
                RoundDescriptionPart3 = string.Empty;
                string L_strDescription = value;
                if (L_strDescription.Length <= DESCRIPTION_PART_1_LENGTH)
                {
                    // Only Part 1 field needed
                    RoundDescriptionPart1 = L_strDescription;
                    return;
                }
                if (L_strDescription.Length <= (DESCRIPTION_PART_1_LENGTH + DESCRIPTION_PART_2_LENGTH))
                {
                    // Only Part 1 & 2 fields needed
                    RoundDescriptionPart1 = L_strDescription.Substring(0, DESCRIPTION_PART_1_LENGTH);
                    RoundDescriptionPart2 = L_strDescription.Substring(DESCRIPTION_PART_1_LENGTH);
                    return;
                }

                // Check that the Description is not too long
                if (L_strDescription.Length > DESCRIPTION_MAXIMUM_LENGTH)
                {
                    // Truncate the Description to maximum permitted length
                    L_strDescription = L_strDescription.Substring(0, DESCRIPTION_MAXIMUM_LENGTH);
                }

                // All Part fields needed
                RoundDescriptionPart1 = L_strDescription.Substring(0, DESCRIPTION_PART_1_LENGTH);
                RoundDescriptionPart2 = L_strDescription.Substring(DESCRIPTION_PART_1_LENGTH, DESCRIPTION_PART_2_LENGTH);
                RoundDescriptionPart3 = L_strDescription.Substring(DESCRIPTION_PART_1_LENGTH + DESCRIPTION_PART_2_LENGTH);
            }
        }

        /// <summary>
        /// Round's Description Part 1
        /// </summary>
        public string RoundDescriptionPart1 { get; set; }

        /// <summary>
        /// Round's Description Part 2
        /// </summary>
        public string RoundDescriptionPart2 { get; set; }

        /// <summary>
        /// Round's Description Part 3
        /// </summary>
        public string RoundDescriptionPart3 { get; set; }

        /// <summary>
        /// Number of Jobs in the Round
        /// </summary>
        public int NumberOfJobs { get; set; }

        /// <summary>
        /// Round Direction
        /// </summary>
        public ROUND_DIRECTION RoundDirection { get; set; }

        /// <summary>
        /// Certification Round
        /// </summary>
        public bool CertificationRound { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Round Direction options
        /// </summary>
        public enum ROUND_DIRECTION
        {
            ANY_ORDER = 0,
            VERTICAL,
            HORIZONTAL,
            VERTICAL_WITH_PROMPT,
            HORIZONTAL_WITH_PROMPT
        }

        /// <summary>
        /// Extract Round Details Field List
        /// </summary>
        public enum ROUND_DETAILS_FIELD
        {
            ROUND_NAME = 0,
            ROUND_DESCRIPTION,
            NUMBER_OF_JOBS,
            ROUND_DIRECTION
        }

        /// <summary>
        /// Handle changing 
        /// </summary>
        public enum ROUND_DETAILS_FIELD_LATER
        {
            ROUND_NAME = 0,
            ROUND_DESCRIPTION_1,
            ROUND_DESCRIPTION_2,
            ROUND_DESCRIPTION_3,
            NUMBER_OF_JOBS,
            ROUND_DIRECTION,
            ONLINE_CERTIFICATION,
            OFFLINE_CERTIFICATION
        }
        private const byte DESCRIPTION_PART_1_LENGTH = 35;
        private const byte DESCRIPTION_PART_2_LENGTH = 35;
        private const byte DESCRIPTION_PART_3_LENGTH = 30;
        private const byte DESCRIPTION_MAXIMUM_LENGTH = DESCRIPTION_PART_1_LENGTH +
                                                        DESCRIPTION_PART_2_LENGTH +
                                                        DESCRIPTION_PART_3_LENGTH;
        #endregion

        #region Variables
        private readonly ILogger<APDRound> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDRound(ILogger<APDRound> logging = null)
        {
            // Assign default values
            UUID = Guid.NewGuid().ToString();
            RoundName = string.Empty;
            RoundDescription = string.Empty;
            NumberOfJobs = 0;
            RoundDirection = ROUND_DIRECTION.ANY_ORDER;
            CertificationRound = false;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Build List of Details for Round Header for sending to APD
        /// </summary>
        /// <returns>List of Fields for adding to APD Comms Message</returns>
        public List<string> GetDetails()
        {
            //Build List
            List<string> L_lstRoundHeaderDetails = new List<string>();

            // Description split into three fields
            L_lstRoundHeaderDetails.Add(UUID);
            L_lstRoundHeaderDetails.Add(APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(RoundName));
            L_lstRoundHeaderDetails.Add(APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(RoundDescriptionPart1));
            L_lstRoundHeaderDetails.Add(APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(RoundDescriptionPart2));
            L_lstRoundHeaderDetails.Add(APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(RoundDescriptionPart3));
            L_lstRoundHeaderDetails.Add(NumberOfJobs.ToString());
            L_lstRoundHeaderDetails.Add(((byte)RoundDirection).ToString());
            L_lstRoundHeaderDetails.Add("0");   // Certification Rounds will always be for Offline Certifications
            L_lstRoundHeaderDetails.Add(CertificationRound ? "1" : "0");
            return L_lstRoundHeaderDetails;
        }

        /// <summary>
        /// Extract Details for Round Header from list of fields received from APD
        /// </summary>
        /// <param name="P_lstRoundHeaderDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstRoundHeaderDetails)
        {
            try
            {
                //List of fields will not include UUID
                RoundName = APDPCCommsConnectDLL.ConvertASCIIHexToUnicode(P_lstRoundHeaderDetails[(int)ROUND_DETAILS_FIELD.ROUND_NAME]);
                if (P_lstRoundHeaderDetails.Count > Enum.GetNames(typeof(ROUND_DETAILS_FIELD)).Length)
                {
                    RoundDescriptionPart1 = APDPCCommsConnectDLL.ConvertASCIIHexToUnicode(P_lstRoundHeaderDetails[(int)ROUND_DETAILS_FIELD_LATER.ROUND_DESCRIPTION_1]);
                    RoundDescriptionPart2 = APDPCCommsConnectDLL.ConvertASCIIHexToUnicode(P_lstRoundHeaderDetails[(int)ROUND_DETAILS_FIELD_LATER.ROUND_DESCRIPTION_2]);
                    RoundDescriptionPart3 = APDPCCommsConnectDLL.ConvertASCIIHexToUnicode(P_lstRoundHeaderDetails[(int)ROUND_DETAILS_FIELD_LATER.ROUND_DESCRIPTION_3]);
                    NumberOfJobs = Convert.ToInt32(P_lstRoundHeaderDetails[(int)ROUND_DETAILS_FIELD_LATER.NUMBER_OF_JOBS]);
                    RoundDirection = (ROUND_DIRECTION)Convert.ToByte(P_lstRoundHeaderDetails[(int)ROUND_DETAILS_FIELD_LATER.ROUND_DIRECTION]);
                    if (Convert.ToByte(P_lstRoundHeaderDetails[(int)ROUND_DETAILS_FIELD_LATER.OFFLINE_CERTIFICATION]) != 0)
                    {
                        CertificationRound = true;
                    }
                }
                else
                {
                    RoundDescription = APDPCCommsConnectDLL.ConvertASCIIHexToUnicode(P_lstRoundHeaderDetails[(int)ROUND_DETAILS_FIELD.ROUND_DESCRIPTION]);
                    NumberOfJobs = Convert.ToInt32(P_lstRoundHeaderDetails[(int)ROUND_DETAILS_FIELD.NUMBER_OF_JOBS]);
                    RoundDirection = (ROUND_DIRECTION)Convert.ToByte(P_lstRoundHeaderDetails[(int)ROUND_DETAILS_FIELD.ROUND_DIRECTION]);
                }
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach (string L_strEntry in P_lstRoundHeaderDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Round details from " + L_strListEntries, L_exError.Message);
            }
        }
        #endregion
    }
}
