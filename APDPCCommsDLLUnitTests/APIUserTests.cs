using NUnit.Framework;
using APDPCCommsDLL;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace APDPCCommsDLL_Unit_Tests
{
    public partial class Tests
    {
        #region API User Tests
        [Test]
        public void TestClearUsers()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));
            _boolResult = ApdComms.Command_Clear_Users();
            Assert.That(_boolResult, Is.EqualTo(true));
            _boolResult = ApdComms.Command_Clear_Users(ZeroUuid);
            Assert.That(_boolResult, Is.EqualTo(true));
        }

        [Test]
        public void TestSendUser()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            APDUser user = new APDUser();
            user.UUID = ZeroUuid;
            user.FirstName = "Fred";
            user.LastName = "Smith";
            user.UserPrivilege = APDUser.USER_PRIVILEGE.ADMIN;
            user.AuditDeviceUsername = "Fred Smith";
            user.AuditDevicePassword = "a";
            _boolResult = ApdComms.Command_Send_User(user);
            Assert.That(_boolResult, Is.EqualTo(true));
        }

        [Test]
        public void TestGetUserList()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            List<string> userList = new List<string>();
            _boolResult = ApdComms.Command_Request_User_List(ref userList);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(userList.Count, Is.EqualTo(1));
        }

        [Test]
        public void TestGetUser()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            APDUser user = new APDUser();
            _boolResult = ApdComms.Command_Request_User_Details("3221b21f-ba2b-4447-88a2-2c762c444fa1", ref user);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(user.FirstName, Is.EqualTo("Fred"));
            Assert.That(user.LastName, Is.EqualTo("Smith"));
        }
        #endregion
    }
}