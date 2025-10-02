#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Job Transducer Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDJobTransducer.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;

namespace APDPCCommsDLL
{
    public class APDConnectedTransducer
    {
        #region Properties
        /// <summary>
        /// Transducer Serial Number
        /// </summary>
        public int TransducerSerialNumber { get; set; }

        /// <summary>
        /// Transducer Span
        /// </summary>
        public float TransducerSpan { get; set; }

        /// <summary>
        /// Transducer Re-Calibration Date
        /// </summary>
        public DateTime TransducerRecalDate { get; set; }

        /// <summary>
        /// Transducer PPR (Pulses Per Rev)
        /// </summary>
        public int TransducerPPR { get; set; }

        /// <summary>
        /// Transducer Type
        /// </summary>
        public TRANSDUCER_TYPE TransducerType { get; set; }

        /// <summary>
        /// Transducer CSM MV/V
        /// </summary>
        public float TransducerCSMMVV { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Transducer Type
        /// </summary>
        public enum TRANSDUCER_TYPE
        {
            UNKNOWN = 0,
            STATIC,
            ROTARY,
            WRENCH,
			JRS_BEAM,
			FORCE
        }

        /// <summary>
        /// Extract Connected Transducer Details Field List
        /// </summary>
        public enum CONNECTED_TRANSDUCER_DETAILS_FIELD
        {
            TRANSDUCER_SERIAL_NUMBER = 0,
            TRANSDUCER_SPAN,
            TRANSDUCER_RECAL_DATE,
            TRANSDUCER_PPR,
            TRANSDUCER_TYPE,
            TRANSDUCER_CSM_MVV
        }

        private string DATE_FORMAT = "yyyy-MM-dd";
        #endregion

        #region Variables
        private readonly ILogger<APDConnectedTransducer> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDConnectedTransducer(ILogger<APDConnectedTransducer> logging = null)
        {
            // Assign default values
            TransducerSerialNumber = 0;
            TransducerSpan = 0;
			TransducerRecalDate = DateTime.Now.Date;
            TransducerPPR = 0;
            TransducerType = TRANSDUCER_TYPE.UNKNOWN;
            TransducerCSMMVV = 0;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Extract Details for Connected Transducer from list of fields received from APD
        /// </summary>
        /// <param name="P_lstConnectedTransducerDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstConnectedTransducerDetails)
        {
            try
            {
                //List of fields
                TransducerSerialNumber = Convert.ToInt32(P_lstConnectedTransducerDetails[(int)CONNECTED_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_SERIAL_NUMBER]);
                if (TransducerSerialNumber != 0)
                {
                    // Only extract if Serial Number is not Zero
                    TransducerSpan = Convert.ToSingle(P_lstConnectedTransducerDetails[(int)CONNECTED_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_SPAN], CultureInfo.InvariantCulture.NumberFormat);
                    try
                    {
                        CultureInfo provider = CultureInfo.InvariantCulture;
                        TransducerRecalDate = DateTime.ParseExact(P_lstConnectedTransducerDetails[(int)CONNECTED_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_RECAL_DATE],
                            DATE_FORMAT, provider);
                    }
                    catch (Exception error)
                    {
                        // Exception trying to convert Recal Date
                        _logging?.LogError("Exception when attempting to parse Recal Date from " + P_lstConnectedTransducerDetails[(int)CONNECTED_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_RECAL_DATE], error.Message);
                        TransducerRecalDate = new DateTime(2000,1,1);
                    }
                    TransducerPPR = Convert.ToInt32(P_lstConnectedTransducerDetails[(int)CONNECTED_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_PPR]);
                    TransducerType = (TRANSDUCER_TYPE)Convert.ToByte(P_lstConnectedTransducerDetails[(int)CONNECTED_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_TYPE]);
                    try
                    {
                        TransducerCSMMVV = Convert.ToSingle(P_lstConnectedTransducerDetails[(int)CONNECTED_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_CSM_MVV], CultureInfo.InvariantCulture.NumberFormat);
                    }
                    catch
                    {
                        // CSM MV/V value missing
                        TransducerCSMMVV = 0;
                    }
                }
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach (string L_strEntry in P_lstConnectedTransducerDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Connected Transducer details from " + L_strListEntries, L_exError.Message);
            }
        }
        #endregion
    }
}
