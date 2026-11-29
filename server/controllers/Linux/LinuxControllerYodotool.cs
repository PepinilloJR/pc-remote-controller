using System.Diagnostics;
using Controller;

namespace Controller
{
    public class LinuxControllerY : IControllerBase
    {

        public Process ydotool;
        public Process ydotoold;

        public KernelKeyMapper keyCodeMapper;

        public LinuxControllerY()
        {
            keyCodeMapper = new KernelKeyMapper();
            keyCodeMapper.LoadFromKernelHeader();

            ydotoold = new Process();
            RunDependencyServices();
        }

        public string getType()
        {
            return "LinuxController";
        }


        public void MoveMouse(String direction)
        {

        }

        public void WriteTextSpecial(String KEY)
        {
            int keyCode = 0;
            if (keyCodeMapper.TryGetCode(KEY, out keyCode))
            {
                Console.WriteLine("se encontro el keycode: " + keyCode);

                ydotoolCommand("key", $"{keyCode}:1");
                ydotoolCommand("key",  $"{keyCode}:0");
            }
            else
            {
                Console.WriteLine("No existe "+ KEY + " keycode para el mapeo actual: " + keyCode);
            }

        }
        public void ClickMouse(String input)
        {

        }

        public void VolumenChange(String volDir)
        {

        }

        public void WriteText(String input)
        {
            String command = input;
            ydotoolCommand("type", input);
        }


        public void RunDependencyServices()
        {

            // ydotool requires a deamon ydotoold to work
            ProcessStartInfo ydotooldInfo = new ProcessStartInfo
            {
                FileName = "systemctl"
            };

            ydotooldInfo.ArgumentList.Add("--user");
            ydotooldInfo.ArgumentList.Add("enable");
            ydotooldInfo.ArgumentList.Add("--now");
            ydotooldInfo.ArgumentList.Add("ydotool");
            //ydotooldInfo.ArgumentList.Add("--user enable --now ydotool");
            ydotoold.StartInfo = ydotooldInfo;
            ydotoold.Start();
        }

        // TODO:
        // ydotool daemon allows to quick use ydotool without significative cpu stress
        // still the creation and deletion of procceses creates an overhead
        public void ydotoolCommand(String parameter, String input)
        {
            ProcessStartInfo ydotoolInfo = new ProcessStartInfo
            {
                FileName = "ydotool",
                RedirectStandardInput = true
            };
            ydotoolInfo.ArgumentList.Add(parameter);
            ydotoolInfo.ArgumentList.Add(input);
            ydotool = new Process
            {
                StartInfo = ydotoolInfo
            };
            ydotool.Start();
        }


    }
}