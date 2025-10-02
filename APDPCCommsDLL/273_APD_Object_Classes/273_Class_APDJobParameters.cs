#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Job Header Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDJobHeader.cs" >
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
    public class APDJobParameters
    {
        #region Properties
        /// <summary>
        /// UUID for Job
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// Measurement Mode
        /// </summary>
        public MEASUREMENT_MODE MeasurementMode { get; set; }

        /// <summary>
        /// Dipslay Units
        /// </summary>
        public TORQUE_FORCE_UNITS DisplayUnits { get; set; }

        /// <summary>
        /// Cyce End Time
        /// </summary>
        public int CycleEndTme { get; set; }

        /// <summary>
        /// Measurement Direction
        /// </summary>
        public MEASUREMENT_DIRECTION MeasurementDirection { get; set; }

        /// <summary>
        /// Frequency Response
        /// </summary>
        public int FrequencyResponse { get; set; }

        /// <summary>
        /// Secondary Parameter
        /// </summary>
        public SECONDARY_PARAMETER SecondaryParameter { get; set; }

        /// <summary>
        /// Control Limits
        /// </summary>
        public CONTROL_LIMITS ControlLimits { get; set; }

        /// <summary>
        /// Number Of Pulses To Ignore
        /// </summary>
        public byte NumberOfPulsesToIgnore { get; set; }

        /// <summary>
        /// Number Of Move On Features
        /// </summary>
        public byte NumberOfMoveOnFeatures { get; set; }

        /// <summary>
        /// Click Dip Threshold
        /// </summary>
        public float ClickDipThreshold { get; set; }

        /// <summary>
        /// Audit Angle
        /// </summary>
        public float AuditAngle { get; set; }

        /// <summary>
        /// Primary Threshold
        /// </summary>
        public float PrimaryThreshold { get; set; }

        /// <summary>
        /// Primary LSL (Lower Spec Limit)
        /// </summary>
        public float PrimaryLSL { get; set; }

        /// <summary>
        /// Primary LCL (Lower Control Limit)
        /// </summary>
        public float PrimaryLCL { get; set; }

        /// <summary>
        /// Primary Target
        /// </summary>
        public float PrimaryTarget { get; set; }

        /// <summary>
        /// Primary UCL (Upper Control Limit)
        /// </summary>
        public float PrimaryUCL { get; set; }

        /// <summary>
        /// Primary USL (Upper Spec Limit)
        /// </summary>
        public float PrimaryUSL { get; set; }

        /// <summary>
        /// Secondary Threshold
        /// </summary>
        public float SecondaryThreshold { get; set; }

        /// <summary>
        /// Secondary LSL (Lower Spec Limit)
        /// </summary>
        public float SecondaryLSL { get; set; }

        /// <summary>
        /// Secondary LCL (Lower Control Limit)
        /// </summary>
        public float SecondaryLCL { get; set; }

        /// <summary>
        /// Secondary Target
        /// </summary>
        public float SecondaryTarget { get; set; }

        /// <summary>
        /// Secondary UCL (Upper Control Limit)
        /// </summary>
        public float SecondaryUCL { get; set; }

        /// <summary>
        /// Secondary USL (Upper Spec Limit)
        /// </summary>
        public float SecondaryUSL { get; set; }

        /// <summary>
        /// Transducer Details Present
        /// </summary>
        public TRANSDUCER_DETAILS TransducerDetailsPresent { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Measurement Mode
        /// </summary>
        public enum MEASUREMENT_MODE
        {
            CLICK = 0,
            PEAK,
            PULSE,
            TRACE,
            YIELD,
            MOVE_ON,
            TRACK,
            PEAK_ANGLE_CONTROL,
            AUDIT,
            FORCE,
            RETIGHTEN,
            MOVE_ON_ADVANCED
        }

        /// <summary>
        /// Torque/Force Units
        /// </summary>
        public enum TORQUE_FORCE_UNITS
        {
            TORQUE_NM = 0,
            TORQUE_LBFT,
            TORQUE_LBIN,
            TORQUE_MNM,
            TORQUE_NCM,
            TORQUE_KGCM,
            TORQUE_KGM,
            TORQUE_KNM,
            TORQUE_KLBFT,
            TORQUE_NMM,
            TORQUE_OZIN,
            FORCE_KB,
            FORCE_KKG,
            FORCE_LB,
            FORCE_KLB,
            FORCE_N,
            FORCE_KN
        }

        /// <summary>
        /// Measurement Direction
        /// </summary>
        public enum MEASUREMENT_DIRECTION
        {
            CLOCKWISE = 0,
            COUNTERCLOCKWISE,
            AUTO
        }

        /// <summary>
        /// Secondary Parameter
        /// </summary>
        public enum SECONDARY_PARAMETER
        {
            NONE = 0,
            ANGLE,
            PULSE_COUNT
        }

        /// <summary>
        /// Control Limits
        /// </summary>
        public enum CONTROL_LIMITS
        {
            SAME_AS_SPEC_LIMITS,
            INSIDE_AS_SPEC_LIMITS
        }

        /// <summary>
        /// Control Limits
        /// </summary>
        public enum TRANSDUCER_DETAILS
        {
            ABSENT,
            PRESENT
        }

        /// <summary>
        /// Extract Job Parameters Details Field List
        /// </summary>
        public enum JOB_PARAMETERS_DETAILS_FIELD
        {
            MEASUREMENT_MODE = 0,
            DISPLAY_UNITS,
            CYCLE_END_TIME,
            MEASUREMENT_DIRECTION,
            FREQUENCY_RESPONSE,
            SECONDARY_PARAMETER,
            USE_CONTROL_LIMITS,
            NUMBER_OF_PULSES_TO_IGNORE,
            NUMBER_OF_MOVE_ON_FEATURES,
            CLICK_DIP_THRESHOLD,
            AUDIT_ANGLE,
            PRIMARY_THRESHOLD,
            PRIMARY_LSL,
            PRIMARY_LCL,
            PRIMARY_TARGET,
            PRIMARY_UCL,
            PRIMARY_USL,
            SECONDARY_THRESHOLD,
            SECONDARY_LSL,
            SECONDARY_LCL,
            SECONDARY_TARGET,
            SECONDARY_UCL,
            SECONDARY_USL,
            TRANSDUCER_DETAILS
        }
        #endregion

        #region Variables
        private readonly ILogger<APDJobParameters> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDJobParameters(ILogger<APDJobParameters> logging = null)
        {
            // Assign default values
            UUID = string.Empty;
            MeasurementMode = MEASUREMENT_MODE.PEAK;
            DisplayUnits = TORQUE_FORCE_UNITS.TORQUE_NM;
            CycleEndTme = 0;
            MeasurementDirection = MEASUREMENT_DIRECTION.CLOCKWISE;
            FrequencyResponse = 0;
            NumberOfPulsesToIgnore = 0;
            NumberOfMoveOnFeatures = 0;
            SecondaryParameter = SECONDARY_PARAMETER.NONE;
            ControlLimits = CONTROL_LIMITS.SAME_AS_SPEC_LIMITS;
            ClickDipThreshold = 0;
            AuditAngle = 0;
            PrimaryThreshold = 0;
            PrimaryLSL = 0;
            PrimaryLCL = 0;
            PrimaryTarget = 0;
            PrimaryUCL = 0;
            PrimaryUSL = 0;
            SecondaryThreshold = 0;
            SecondaryLSL = 0;
            SecondaryLCL = 0;
            SecondaryTarget = 0;
            SecondaryUCL = 0;
            SecondaryUSL = 0;
            TransducerDetailsPresent = TRANSDUCER_DETAILS.ABSENT;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Build List of Details for Job Parameters for sending to APD
        /// </summary>
        /// <returns>List of Fields for adding to APD Comms Message</returns>
        public List<string> GetDetails()
        {
            //Build List
            List<string> L_lstJobHeaderDetails = new List<string>
            {
                UUID,
                ((byte)MeasurementMode).ToString(),
                ((byte)DisplayUnits).ToString("D2"),
                CycleEndTme.ToString(),
                ((byte)MeasurementDirection).ToString(),
                FrequencyResponse.ToString("D4"),
                ((byte)SecondaryParameter).ToString(),
                ((byte)ControlLimits).ToString(),
                NumberOfPulsesToIgnore.ToString(),
                NumberOfMoveOnFeatures.ToString(),
                ClickDipThreshold.ToString(),
                AuditAngle.ToString(),
                PrimaryThreshold.ToString(),
                PrimaryLSL.ToString(),
                PrimaryLCL.ToString(),
                PrimaryTarget.ToString(),
                PrimaryUCL.ToString(),
                PrimaryUSL.ToString(),
                SecondaryThreshold.ToString(),
                SecondaryLSL.ToString(),
                SecondaryLCL.ToString(),
                SecondaryTarget.ToString(),
                SecondaryUCL.ToString(),
                SecondaryUSL.ToString(),
                ((byte)TransducerDetailsPresent).ToString()
            };
            return L_lstJobHeaderDetails;
        }

        /// <summary>
        /// Extract Details for Job Parameters from list of fields received from APD
        /// </summary>
        /// <param name="P_lstJobParameterDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstJobParameterDetails)
        {
            try
            {
                //List of fields will not include UUID
                MeasurementMode = (MEASUREMENT_MODE)Convert.ToByte(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.MEASUREMENT_MODE]);
                DisplayUnits = (TORQUE_FORCE_UNITS)Convert.ToByte(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.DISPLAY_UNITS]);
                CycleEndTme = Convert.ToInt32(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.CYCLE_END_TIME]);
                MeasurementDirection = (MEASUREMENT_DIRECTION)Convert.ToByte(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.MEASUREMENT_DIRECTION]);
                FrequencyResponse = Convert.ToInt32(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.FREQUENCY_RESPONSE]);
                SecondaryParameter = (SECONDARY_PARAMETER)Convert.ToByte(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_PARAMETER]);
                ControlLimits = (CONTROL_LIMITS)Convert.ToByte(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.USE_CONTROL_LIMITS]);
                NumberOfPulsesToIgnore = Convert.ToByte(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.NUMBER_OF_PULSES_TO_IGNORE]);
                NumberOfMoveOnFeatures = Convert.ToByte(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.NUMBER_OF_MOVE_ON_FEATURES]);
                ClickDipThreshold = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.CLICK_DIP_THRESHOLD], CultureInfo.InvariantCulture.NumberFormat);
                AuditAngle = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.AUDIT_ANGLE], CultureInfo.InvariantCulture.NumberFormat);
                PrimaryThreshold = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_THRESHOLD], CultureInfo.InvariantCulture.NumberFormat);
                PrimaryLSL = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_LSL], CultureInfo.InvariantCulture.NumberFormat);
                PrimaryLCL = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_LCL], CultureInfo.InvariantCulture.NumberFormat);
                PrimaryTarget = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_TARGET], CultureInfo.InvariantCulture.NumberFormat);
                PrimaryUCL = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_UCL], CultureInfo.InvariantCulture.NumberFormat);
                PrimaryUSL = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_USL], CultureInfo.InvariantCulture.NumberFormat);
                SecondaryThreshold = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_THRESHOLD], CultureInfo.InvariantCulture.NumberFormat);
                SecondaryLSL = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_LSL], CultureInfo.InvariantCulture.NumberFormat);
                SecondaryLCL = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_LCL], CultureInfo.InvariantCulture.NumberFormat);
                SecondaryTarget = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_TARGET], CultureInfo.InvariantCulture.NumberFormat);
                SecondaryUCL = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_UCL], CultureInfo.InvariantCulture.NumberFormat);
                SecondaryUSL = Convert.ToSingle(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_USL], CultureInfo.InvariantCulture.NumberFormat);
                TransducerDetailsPresent = (TRANSDUCER_DETAILS)Convert.ToByte(P_lstJobParameterDetails[(int)JOB_PARAMETERS_DETAILS_FIELD.TRANSDUCER_DETAILS]);
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach (string L_strEntry in P_lstJobParameterDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Job Parameters details from " + L_strListEntries, L_exError.Message);
            }
        }
        #endregion
    }
}
