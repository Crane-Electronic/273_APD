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

namespace APDPCCommsDLL
{
    public class APDJobTransducer
    {
        #region Properties
        /// <summary>
        /// UUID for Job
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// Transducer Type
        /// </summary>
        public TRANSDUCER_TYPE TransducerType { get; set; }

        /// <summary>
        /// Transducer Span
        /// </summary>
        public float TransducerSpan { get; set; }

        /// <summary>
        /// Transducer Units
        /// </summary>
        public APDJobParameters.TORQUE_FORCE_UNITS TransducerSpanUnits { get; set; }

        /// <summary>
        /// Transducer PPR (Pulses Per Rev)
        /// </summary>
        public int TransducerPPR { get; set; }

        /// <summary>
        /// Transducer Bridge Resistance
        /// </summary>
        public int TransducerBridgeResistance { get; set; }

        /// <summary>
        /// Transducer Millivolts Per Volt
        /// </summary>
        public float TransducerMillivoltsPerVolt { get; set; }

        /// <summary>
        /// Transducer Torque at 2mV/V
        /// </summary>
        public float TransducerTorqueAt2mVV { get; set; }

        /// <summary>
        /// Transducer Serial Number
        /// </summary>
        public int TransducerSerialNumber { get; set; }

        /// <summary>
        /// Adapter Selection Mode
        /// </summary>
        public ADAPTER_SELECTION_MODE AdapterSelectionMode { get; set; }

        /// <summary>
        /// Adapter ID Number
        /// </summary>
        public int AdapterIDNumber { get; set; }

        /// <summary>
        /// Adapter Length
        /// </summary>
        public int AdapterLength { get; set; }

        /// <summary>
        /// Adapter Length
        /// </summary>
        public int AdapterMultiplier { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Transducer Type
        /// </summary>
        public enum TRANSDUCER_TYPE
        {
            UTA = 1,
            INDUSTRIAL_STANDARD,
            CHECKSTAR_MULTI,
            WRENCHSTAR_MULTI,
            FORCE
        }

        //UTA Transducer values
        private const int UTA_BRIDGE_RESISTANCE = 300;
        private const float UTA_MILLVOLTS_PER_VOLT = 2;

        /// <summary>
        /// Extract Job Transducer Details Field List
        /// </summary>
        public enum JOB_TRANSDUCER_DETAILS_FIELD
        {
            TRANSDUCER_TYPE = 0,
            TRANSDUCER_SPAN,
            TRANSDUCER_SPAN_UNITS,
            TRANSDUCER_PPR,
            TRANSDUCER_BRIDGE_RESISTANCE,
            TRANSDUCER_MILLIVOLTS_PER_VOLT,
            TRANSDUCER_TORQUE_AT_2MVV,
            TRANSDUCER_SERIAL_NUMBER,
            ADAPTER_SELECTION_MODE,
            ADAPTER_ID_NUMBER,
            ADAPTER_LENGTH,
            ADAPTER_MULTIPLIER
        }

        /// <summary>
        /// Adapter Selection Mode
        /// </summary>
        public enum ADAPTER_SELECTION_MODE
        {
            NONE = 0,
            ID_NUMBER,
            LENGTH,
            MULTIPLIER
        }
        #endregion

        #region Variables
        private readonly ILogger<APDJobTransducer> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDJobTransducer(ILogger<APDJobTransducer> logging = null)
        {
            // Assign default values
            UUID = string.Empty;
            TransducerType = TRANSDUCER_TYPE.UTA;
            TransducerSpan = 0;
            TransducerSpanUnits = APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM;
            TransducerPPR = 0;
            TransducerBridgeResistance = UTA_BRIDGE_RESISTANCE;
            TransducerMillivoltsPerVolt = UTA_MILLVOLTS_PER_VOLT;
            TransducerTorqueAt2mVV = 0;
            TransducerSerialNumber = 0;
            AdapterSelectionMode = ADAPTER_SELECTION_MODE.NONE;
            AdapterIDNumber = 0;
            AdapterLength = 0;
            AdapterMultiplier = 0;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Build List of Details for Job Transducer for sending to APD
        /// </summary>
        /// <returns>List of Fields for adding to APD Comms Message</returns>
        public List<string> GetDetails()
        {
            //Build List
            List<string> L_lstJobTransducerDetails = new List<string>
            {
                UUID,
                ((byte)TransducerType).ToString(),
                TransducerSpan.ToString(),
                ((byte)TransducerSpanUnits).ToString(),
                TransducerPPR.ToString(),
                TransducerBridgeResistance.ToString(),
                TransducerMillivoltsPerVolt.ToString(),
                TransducerTorqueAt2mVV.ToString(),
                TransducerSerialNumber.ToString(),
                ((byte)AdapterSelectionMode).ToString(),
                AdapterIDNumber.ToString(),
                AdapterLength.ToString(),
                AdapterMultiplier.ToString()
            };
            return L_lstJobTransducerDetails;
        }

        /// <summary>
        /// Extract Details for Job Transducer from list of fields received from APD
        /// </summary>
        /// <param name="P_lstJobTransducerDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstJobTransducerDetails)
        {
            try
            {
                //List of fields will not include UUID
                TransducerType = (TRANSDUCER_TYPE)Convert.ToByte(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_TYPE]);
                TransducerSpan = Convert.ToSingle(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_SPAN], CultureInfo.InvariantCulture.NumberFormat);
                TransducerSpanUnits = (APDJobParameters.TORQUE_FORCE_UNITS)Convert.ToByte(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_SPAN_UNITS]);
                TransducerPPR = Convert.ToInt32(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_PPR]);
                TransducerBridgeResistance = Convert.ToInt32(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_BRIDGE_RESISTANCE]);
                TransducerMillivoltsPerVolt = Convert.ToSingle(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_MILLIVOLTS_PER_VOLT], CultureInfo.InvariantCulture.NumberFormat);
                TransducerTorqueAt2mVV = Convert.ToSingle(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_TORQUE_AT_2MVV], CultureInfo.InvariantCulture.NumberFormat);
                TransducerSerialNumber = Convert.ToInt32(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_SERIAL_NUMBER]);
                AdapterSelectionMode = (ADAPTER_SELECTION_MODE)Convert.ToByte(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.ADAPTER_SELECTION_MODE]);
                AdapterIDNumber = Convert.ToInt32(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.ADAPTER_ID_NUMBER]);
                AdapterLength = Convert.ToInt32(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.ADAPTER_LENGTH]);
                if (P_lstJobTransducerDetails.Count == Enum.GetNames(typeof(JOB_TRANSDUCER_DETAILS_FIELD)).Length)
                {
                    AdapterMultiplier = Convert.ToInt32(P_lstJobTransducerDetails[(int)JOB_TRANSDUCER_DETAILS_FIELD.ADAPTER_MULTIPLIER]);
                }
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach (string L_strEntry in P_lstJobTransducerDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Job Transducer details from " + L_strListEntries, L_exError.Message);
            }
        }
        #endregion
    }
}
