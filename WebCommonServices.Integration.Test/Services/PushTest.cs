using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.WebApi.Services;
using Cocoma.ClawApp.Business.CoreBusiness.CommServerBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Service;

namespace WebCommonServices.Integration.Test.Services
{
    [TestClass]
    public class PushTest
    {

        [TestMethod]
        public void Test_Send_Game_Result_Push_To_Member()
        {
            PushService servant = new PushService();
            var id = "fSGR55MIE_Y:APA91bEfEh66kDoGZ7i1bBGKopzVfUh3gPL18tBkO_7M8Gxk2bSCfFHZv8C2umEo4FqonVjViIFFjm1pWShrJFr01lVmEu_QkpESjq9qXCWtDVleMkJQpBIAdFCoaVz8lzS5agFqaczr";
            var title = "遊戲結果";
            var text = "恭喜獲得 3 號球";
            GameResultPushViewModel vm = new GameResultPushViewModel();
            vm.gameresult = "恭喜獲得 3 號球";
            vm.Type = "Game";
            var result = servant.SendPushNotification(id, title, text, vm);

            Assert.AreEqual(true, result);
        }
    }
}
