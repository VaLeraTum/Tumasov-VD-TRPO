using System;
using Microsoft.VisualStudio.TestTools.UITesting;
using CodedUITumasov;
class PlayTumasov
{
    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            Playback.Initialize();
            Playback.PlaybackSettings.SearchTimeout = 4000;
            Playback.PlaybackSettings.WaitForReadyTimeout = 5000;
            var test = new CodedTestsTumasov();
            try
            {
                test.StartTumasov();
                Console.WriteLine("Tumasov Playback: window found");
                if (args.Length == 3) {
                    test.VerifyRowTumasov(args[0],args[1],args[2]);
                    return 0;
                }
                test.SumAndClearTumasov();
                Console.WriteLine("Tumasov SumAndClear PASS");
                var data = new System.Data.DataSet();
                data.ReadXml("UiDataTumasov.xml");
                foreach(System.Data.DataRow row in data.Tables[0].Rows)
                    test.VerifyRowTumasov((string)row[0], (string)row[1], (string)row[2]);
                Console.WriteLine("Tumasov UiFromXml PASS");
            }
            finally
            {
                test.CloseTumasov();
                Playback.Cleanup();
            }
            return 0;
        }
        catch(Exception error)
        {
            Console.WriteLine(error);
            return 1;
        }
    }
}
