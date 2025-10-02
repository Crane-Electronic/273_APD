#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Job Result Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDJobResult.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Globalization;
using static APDPCCommsDLL.APDConnectedTransducer;

namespace APDPCCommsDLL
{
    public class APDJobResult
    {
        #region Properties
        /// <summary>
        /// UUID for Job
        /// </summary>
        public string JobUUID { get; set; }

        /// <summary>
        /// UUID for Job
        /// </summary>
        public string UserUUID { get; set; }

        /// <summary>
        /// Reading Number
        /// </summary>
        public int ReadingNumber { get; set; }

        /// <summary>
        /// Subgroup Number
        /// </summary>
        public int SubgroupNumber { get; set; }

        /// <summary>
        /// Duration In Milliseconds
        /// </summary>
        public int Duration { get; set; }

        /// <summary>
        /// Measurement Direction
        /// </summary>
        public APDJobParameters.MEASUREMENT_DIRECTION MeasurementDirection { get; set; }

        /// <summary>
        /// Time of Result
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// Date of Result
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Measurement Mode
        /// </summary>
        public APDJobParameters.MEASUREMENT_MODE MeasurementMode { get; set; }

        /// <summary>
        /// Transducer Serial Number
        /// </summary>
        public int TransducerSerialNumber { get; set; }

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
        /// Primary Value
        /// </summary>
        public float PrimaryValue { get; set; }

        /// <summary>
        /// Primary Value Status
        /// </summary>
        public JOB_RESULT_STATUS PrimaryValueStatus { get; set; }

        /// <summary>
        /// Secondary Value
        /// </summary>
        public float SecondaryValue { get; set; }

        /// <summary>
        /// Secondary Value Status
        /// </summary>
        public JOB_RESULT_STATUS SecondaryValueStatus { get; set; }

        /// <summary>
        /// Tertiary Value
        /// </summary>
        public float TertiaryValue { get; set; }

        /// <summary>
        /// Tertiary Value Status
        /// </summary>
        public JOB_RESULT_STATUS TertiaryValueStatus { get; set; }

        /// <summary>
        /// Result Cause/Comment
        /// </summary>
        public string CauseComment { get; set; }

        /// <summary>
        /// Primary Value Peak Sample Number
        /// </summary>
        public int PrimaryValuePeakSampleNumber { get; set; }

        /// <summary>
        /// Secondary Value Peak Sample Number
        /// </summary>
        public int SecondaryValuePeakSampleNumber { get; set; }

        /// <summary>
        /// Tertiary Value Peak Sample Number
        /// </summary>
        public int TertiaryValuePeakSampleNumber { get; set; }

        /// <summary>
        /// Transducer Type
        /// </summary>
        public APDJobTransducer.TRANSDUCER_TYPE TransducerType { get; set; }

        /// <summary>
        /// Adapter Selection Mode
        /// </summary>
        public APDJobTransducer.ADAPTER_SELECTION_MODE AdapterSelectionMode { get; set; }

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

        /// <summary>
        /// Action Comment
        /// </summary>
        public string ActionComment { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Extract Job Result Field List
        /// </summary>
        public enum JOB_RESULT_FIELD
        {
            JOB_UUID = 0,
            USER_UUID,
            READING_NUMBER,
            SUBGROUP_NUMBER,
            DURATION,
            DIRECTION,
            TIME,
            DATE,
            MEASUREMENT_MODE,
            TRANSDUCER_SERIAL_NUMBER,
            TRANSDUCER_SPAN,
            TRANSDUCER_SPAN_UNITS,
            TRANSDUCER_PPR,
            PRIMARY_VALUE,
            PRIMARY_VALUE_STATUS,
            SECONDARY_VALUE,
            SECONDARY_VALUE_STATUS,
            TERTIARY_VALUE,
            TERTIARY_VALUE_STATUS,
            CAUSE_COMMENT,
            PRIMARY_VALUE_PEAK_SAMPLE_NUMBER,
            SECONDARY_VALUE_PEAK_SAMPLE_NUMBER,
            TERTIARY_VALUE_PEAK_SAMPLE_NUMBER,
            TRANSDUCER_TYPE,
            ADAPTER_SELECTION_MODE,
            ADAPTER_ID_NUMBER,
            ADAPTER_LENGTH,
            ADAPTER_MULTIPLIER,
            ACTION_COMMENT
        }

        /// <summary>
        /// Job Result Status
        /// </summary>
        public enum JOB_RESULT_STATUS
        {
            NOT_USED = 0,
            LO,
            OK,
            HI,
            LC,
            HC
        }

        private string DATE_FORMAT = "yyyy-MM-dd";
        private string TIME_FORMAT = "HH:mm:ss";
        #endregion

        #region Variables
        private readonly ILogger<APDJobResult> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDJobResult(ILogger<APDJobResult> logging = null)
        {
            // Assign default values
            JobUUID = string.Empty;
            UserUUID = string.Empty;
            ReadingNumber = 0;
            SubgroupNumber = 0;
            Duration = 0;
            MeasurementDirection = APDJobParameters.MEASUREMENT_DIRECTION.CLOCKWISE;
            Time = DateTime.Now;
            Date = DateTime.Now;
            MeasurementMode = APDJobParameters.MEASUREMENT_MODE.PEAK;
            TransducerSerialNumber = 0;
            TransducerSpan = 0;
            TransducerSpanUnits = APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM;
            TransducerPPR = 0;
            PrimaryValue = 0;
            PrimaryValueStatus = JOB_RESULT_STATUS.NOT_USED;
            SecondaryValue = 0;
            SecondaryValueStatus = JOB_RESULT_STATUS.NOT_USED;
            TertiaryValue = 0;
            TertiaryValueStatus = JOB_RESULT_STATUS.NOT_USED;
            CauseComment = string.Empty;
            PrimaryValuePeakSampleNumber = 0;
            SecondaryValuePeakSampleNumber = 0;
            TertiaryValuePeakSampleNumber = 0;
            AdapterSelectionMode = APDJobTransducer.ADAPTER_SELECTION_MODE.NONE;
            AdapterIDNumber = 0;
            AdapterLength = 0;
            AdapterMultiplier = 0;
            ActionComment = string.Empty;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Extract Details for Job Result from list of fields received from APD
        /// </summary>
        /// <param name="P_lstJobResultDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstJobResultDetails)
        {
            int L_intCounter = 0;
            try
            {
                //List of fields
                JobUUID = P_lstJobResultDetails[(int)JOB_RESULT_FIELD.JOB_UUID];
                L_intCounter++;
                UserUUID = P_lstJobResultDetails[(int)JOB_RESULT_FIELD.USER_UUID];
                L_intCounter++;
                SubgroupNumber = Convert.ToInt32(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.SUBGROUP_NUMBER]);
                L_intCounter++;
                ReadingNumber = Convert.ToInt32(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.READING_NUMBER]);
                L_intCounter++;
                Duration = Convert.ToInt32(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.DURATION]);
                L_intCounter++;
                MeasurementDirection = (APDJobParameters.MEASUREMENT_DIRECTION)Convert.ToByte(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.DIRECTION]);
                L_intCounter++;
                CultureInfo provider = CultureInfo.InvariantCulture;
                Time = DateTime.ParseExact(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.TIME],
                       TIME_FORMAT, provider);
                L_intCounter++;
                Date = DateTime.ParseExact(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.DATE],
                       DATE_FORMAT, provider);
                L_intCounter++;
                MeasurementMode = (APDJobParameters.MEASUREMENT_MODE)Convert.ToByte(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.MEASUREMENT_MODE]);
                L_intCounter++;
                TransducerSerialNumber = Convert.ToInt32(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.TRANSDUCER_SERIAL_NUMBER]);
                L_intCounter++;
                TransducerSpan = Convert.ToSingle(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.TRANSDUCER_SPAN], CultureInfo.InvariantCulture.NumberFormat);
                L_intCounter++;
                TransducerSpanUnits = (APDJobParameters.TORQUE_FORCE_UNITS)Convert.ToByte(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.TRANSDUCER_SPAN_UNITS]);
                L_intCounter++;
                TransducerPPR = Convert.ToInt32(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.TRANSDUCER_PPR]);
                L_intCounter++;
                PrimaryValue = Convert.ToSingle(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.PRIMARY_VALUE], CultureInfo.InvariantCulture.NumberFormat);
                L_intCounter++;
                PrimaryValueStatus = (JOB_RESULT_STATUS)Convert.ToByte(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.PRIMARY_VALUE_STATUS]);
                L_intCounter++;
                SecondaryValue = Convert.ToSingle(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.SECONDARY_VALUE], CultureInfo.InvariantCulture.NumberFormat);
                L_intCounter++;
                SecondaryValueStatus = (JOB_RESULT_STATUS)Convert.ToByte(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.SECONDARY_VALUE_STATUS]);
                L_intCounter++;
                TertiaryValue = Convert.ToSingle(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.TERTIARY_VALUE], CultureInfo.InvariantCulture.NumberFormat);
                L_intCounter++;
                TertiaryValueStatus = (JOB_RESULT_STATUS)Convert.ToByte(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.TERTIARY_VALUE_STATUS]);
                L_intCounter++;
                CauseComment = APDPCCommsConnectDLL.ConvertReversedASCIIHexToUnicode(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.CAUSE_COMMENT]);
                L_intCounter++;
                PrimaryValuePeakSampleNumber = Convert.ToInt32(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.PRIMARY_VALUE_PEAK_SAMPLE_NUMBER]);
                L_intCounter++;
                SecondaryValuePeakSampleNumber = Convert.ToInt32(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.SECONDARY_VALUE_PEAK_SAMPLE_NUMBER]);
                if (P_lstJobResultDetails.Count == Enum.GetNames(typeof(JOB_RESULT_FIELD)).Length - 1)
                {
                    L_intCounter++;
                    TertiaryValuePeakSampleNumber = Convert.ToInt32(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.TERTIARY_VALUE_PEAK_SAMPLE_NUMBER]);
                    L_intCounter++;
                    TransducerType = (APDJobTransducer.TRANSDUCER_TYPE)Convert.ToByte(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.TRANSDUCER_TYPE]);
                    L_intCounter++;
                    AdapterSelectionMode = (APDJobTransducer.ADAPTER_SELECTION_MODE)Convert.ToByte(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.ADAPTER_SELECTION_MODE]);
                    L_intCounter++;
                    AdapterIDNumber = Convert.ToInt32(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.ADAPTER_ID_NUMBER]);
                    L_intCounter++;
                    AdapterLength = Convert.ToInt32(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.ADAPTER_LENGTH]);
                    L_intCounter++;
                    AdapterMultiplier = Convert.ToInt32(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.ADAPTER_MULTIPLIER]);
                }
                if (P_lstJobResultDetails.Count == Enum.GetNames(typeof(JOB_RESULT_FIELD)).Length)
                {
                    L_intCounter++;
                    ActionComment = APDPCCommsConnectDLL.ConvertReversedASCIIHexToUnicode(P_lstJobResultDetails[(int)JOB_RESULT_FIELD.ACTION_COMMENT]);
                }
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach (string L_strEntry in P_lstJobResultDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Job Result details from " + L_strListEntries + 
                                                " (" + (JOB_RESULT_FIELD)L_intCounter + ": " + P_lstJobResultDetails[L_intCounter] + ")", L_exError.Message);
            }
        }
        #endregion
    }
}
