using MainUI.CurrencyHelper;
using Report;

namespace MainUI.Procedure.Test
{
    public class OfflineTest(CancellationToken cancellationToken) : BaseTest
    {
        public override Task<bool> Execute()
        {
            TestStatus(true);
            TxtTips("试验开始");
            //TODO:需要修改
            NlogHelper.Default.Info($"离线试验开始：{DateTime.Now}");
            Debug.WriteLine("-------离线试验开始-------");
            var TaskState = cancellationToken.IsCancellationRequested;
            Task.Delay(1000).Wait();
            Delay(90, 100, cancellationToken, () => OPCHelper.DIgrp[26].ToBool());
            //TODO：暂时修改处传感器釆值 VD204,原是耐压机釆值 PUBgrp[65]VD750
            ucGrid.Write("sydy" + CheckCount, Math.Round(OPCHelper.AIgrp[1].ToDouble(), 1).ToString());
            ucGrid.Write("sydl" + CheckCount, Math.Round(OPCHelper.PUBgrp[65].ToDouble(), 1).ToString());
            if (OPCHelper.PUBgrp[65].ToDouble() > OPCHelper.PUBgrp[1].ToDouble())
            {
                ucGrid.Write("result" + CheckCount, "不合格");
            }
            else
            {
                ucGrid.Write("result" + CheckCount, "合格");
            }
            Debug.WriteLine("-------离线试验结束-------");
            TxtTips("试验结束");
            TestStatus(false);
            return Task.FromResult(true);
        }
    }
}
