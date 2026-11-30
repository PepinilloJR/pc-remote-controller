using System.Diagnostics;
using System.Globalization;
using Controller;
using static System.Globalization.CultureInfo;
using static System.Globalization.CultureInfo;

namespace Controller
{
    public class LinuxControllerY : IControllerBase
    {

        public Process ydotool;
        public Process ydotoold;

        public KernelKeyMapper keyCodeMapper;

        String lastInputClick = string.Empty;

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

        public void JoyStickMoveMouse(String direction)
        {
            float dx = float.Parse(direction.Split(":")[1], CultureInfo.InvariantCulture);
            float dy = float.Parse(direction.Split(":")[2], CultureInfo.InvariantCulture);

            float Xaceleration = 0.2f;
            float Yaceleration = 0.1f;

            String ydotoolcmd = "mousemove";

            float vx = dx * Xaceleration;
            float vy = dy * Yaceleration;

            string[] inputArray = { "-x", vx.ToString(), "-y", vy.ToString() };
            ydotoolCommand(ydotoolcmd, inputArray);
        }

        public void WriteTextSpecial(String KEY)
        {
            int keyCode = 0;
            if (keyCodeMapper.TryGetCode(KEY, out keyCode))
            {
                Console.WriteLine("se encontro el keycode: " + keyCode);
                string[] keyCodes = { $"{keyCode}:1", $"{keyCode}:0" };
                ydotoolCommand("key", keyCodes);
                //ydotoolCommand("key",  $"{keyCode}:0");
            }
            else
            {
                Console.WriteLine("No existe " + KEY + " keycode para el mapeo actual: " + keyCode);
            }

        }
        public void ClickMouse(String input)
        {
            if (input.Equals("left_click"))
            {
                //mouse_event(MOUSEEVENTF_LEFTDOWN, (uint)pt.x, (uint)pt.y, 0, 0);
                //input.Write("mousedown 1\n");

                String[] buttons = ["40"];
                ydotoolCommand("click", buttons);

            }
            else if (input.Equals("right_click"))
            {
                String[] buttons = ["41"];
                ydotoolCommand("click", buttons);
                //mouse_event(MOUSEEVENTF_RIGHTDOWN, (uint)pt.x, (uint)pt.y, 0, 0);
                //input.Write("mousedown 3\n");
            }
            else if (input.Equals("right_click_up") && !lastInputClick.Equals("right_click_up"))
            {
                String[] buttons = ["81"];
                ydotoolCommand("click", buttons);
                //mouse_event(MOUSEEVENTF_RIGHTUP, (uint)pt.x, (uint)pt.y, 0, 0);
                //input.Write("mouseup 3\n");
            }
            else if (input.Equals("left_click_up") && !lastInputClick.Equals("left_click_up"))
            {
                String[] buttons = ["80"];
                ydotoolCommand("click", buttons);
                //input.Write("mouseup 1\n");
                //mouse_event(MOUSEEVENTF_LEFTUP, (uint)pt.x, (uint)pt.y, 0, 0);

            }
            else if (input.Contains("wheel_up"))
            {
                //input.Write("click 4\n");
                //mouse_event(MOUSEEVENTF_WHEEL, 0, 0, 50, 0);
                String[] buttons = ["-w", "0", "1"];
                ydotoolCommand("mousemove", buttons);
            }
            else if (input.Contains("wheel_down"))
            {
                String[] buttons = ["-w", "--", "0", "-1"];
                ydotoolCommand("mousemove", buttons);
                //input.Write("click 5\n");
                //mouse_event(MOUSEEVENTF_WHEEL, 0, 0, (unchecked((uint)(-120))), 0);
            }
            lastInputClick = input;

        }

        public void VolumenChange(String volDir)
        {
            if (volDir == "vol_up")
            {
                WriteTextSpecial("VOLUMEUP");

            }
            else if (volDir == "vol_down")
            {
                WriteTextSpecial("VOLUMEDOWN");
            }
        }

        public void WriteText(String input)
        {
            String command = input;
            string[] inputArray = { input };

            ydotoolCommand("type", inputArray);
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
        public void ydotoolCommand(String parameter, String[] input)
        {
            ProcessStartInfo ydotoolInfo = new ProcessStartInfo
            {
                FileName = "ydotool",
                RedirectStandardInput = true
            };
            ydotoolInfo.ArgumentList.Add(parameter);

            foreach (string item in input)
            {
                ydotoolInfo.ArgumentList.Add(item);
            }

            ydotool = new Process
            {
                StartInfo = ydotoolInfo
            };
            ydotool.Start();
        }

    }
}