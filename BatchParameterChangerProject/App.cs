using Autodesk.Revit.UI;
using System;
using System.IO;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace BatchParameterChanger
{
    public class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication app)
        {
            string tabName = "BIMCraftWorks";
            try { app.CreateRibbonTab(tabName); } catch { }

            RibbonPanel panel = app.CreateRibbonPanel(tabName, "Batch Change");

            string assemblyPath = Assembly.GetExecutingAssembly().Location;
            PushButtonData buttonData = new PushButtonData(
                "BatchChanger",
                "パラメータ一括変更",
                assemblyPath,
                "BatchParameterChanger.Command"
            );

            PushButton pushButton = panel.AddItem(buttonData) as PushButton;
            pushButton.ToolTip = "条件付きでパラメータを一括変更";



            Assembly assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream("BatchParameterChanger.icon.png"))
            {
                if (stream != null)
                {
                    BitmapImage bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.StreamSource = stream;
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();
                    bmp.Freeze();

                    pushButton.LargeImage = bmp;
                    pushButton.Image = bmp;
                }
            }



            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication app) => Result.Succeeded;
    }
}
