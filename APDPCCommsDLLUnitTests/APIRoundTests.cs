using NUnit.Framework;
using APDPCCommsDLL;
using System.Collections.Generic;

namespace APDPCCommsDLL_Unit_Tests
{
    public partial class Tests
    {
        #region API Round Tests
        [Test]
        public void TestClearRounds()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            _boolResult = ApdComms.Command_Clear_All_Rounds();
            Assert.That(_boolResult, Is.EqualTo(true));
        }

        [Test]
        public void TestClearSpecificRounds()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            List<string> roundList = new List<string> {"3221b21f-ba2b-4447-88a2-2c762c444fa1"};
            _boolResult = ApdComms.Command_Clear_List_Of_Rounds(roundList);
            Assert.That(_boolResult, Is.EqualTo(true));
        }

        [Test]
        public void TestSendRound()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            APDRound round = new APDRound
            {
                UUID = ZeroUuid,
                RoundName = "Test",
                RoundDescription = "Test",
                NumberOfJobs = 1,
                RoundDirection = APDRound.ROUND_DIRECTION.ANY_ORDER
            };
            APDJob job = new APDJob
            {
                UUID = ZeroUuid,
                JobName = "Joint 1",
                ReadingsPerSubgroup = 5,
                NumberOfSubgroups = 3,
                GraphMode = APDJobHeader.GRAPH_MODE.OMS_MODE,
                MeasurementMode = APDJobParameters.MEASUREMENT_MODE.PEAK,
                CycleEndTme = 1000,
                FrequencyResponse = 527,
                NumberOfMoveOnFeatures = 4,
                PrimaryThreshold = 3,
                PrimaryLSL = 6,
                PrimaryLCL = 6,
                PrimaryTarget = (float) 7.5,
                PrimaryUCL = 9,
                PrimaryUSL = 9
            };
            List<APDJob> roundJobs = new List<APDJob> {job};

            _boolResult = ApdComms.Command_Send_Round(round, roundJobs);
            Assert.That(_boolResult, Is.EqualTo(true));
        }

        [Test]
        public void TestNumberOfRounds()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            int numberOfRounds = 0;
            _boolResult = ApdComms.Command_Request_Number_Of_Rounds_Present(ref numberOfRounds);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(numberOfRounds, Is.EqualTo(1));
        }

        [Test]
        public void TestRoundJobList()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            List<string> roundJobList = new List<string>();
            _boolResult = ApdComms.Command_Request_Round_Job_List("3221b21f-ba2b-4447-88a2-2c762c444fa1", ref roundJobList);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(roundJobList.Count, Is.EqualTo(1));
        }

        [Test]
        public void TestRoundList()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            List<string> roundList = new List<string>();
            _boolResult = ApdComms.Command_Request_Round_List(ref roundList);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(roundList.Count, Is.EqualTo(1));
        }

        [Test]
        public void TestClearRoundData()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            _boolResult = ApdComms.Command_Clear_Round_Results("3221b21f-ba2b-4447-88a2-2c762c444fa1");
            Assert.That(_boolResult, Is.EqualTo(true));
        }
        #endregion
    }
}